<#
.SYNOPSIS
  Validates the infrastructure without deploying anything (ST-1.04..06, D-26: validate only).

.DESCRIPTION
  1. Lints and builds the Bicep (linter rules from infra/bicepconfig.json; warnings fail too).
  2. Scans the infrastructure files for secret-looking literals ("no secrets in parameters").
  3. For each environment, runs a subscription what-if (read-only) and checks the planned resources:
     every billable resource has the cost tags (NFR-COST-02), the API ingress is internal, SQL is Entra-only with the
     right auto-pause, Key Vault has purge protection, Storage has no shared keys and keeps versions. No SQL login or password
     appears in the sources.
  Personal data is never needed: the SQL administrator and budget email default to placeholders unless the azd/CI
  environment provides them (ALQUIMIO_SQL_ADMIN_OBJECT_ID, ALQUIMIO_SQL_ADMIN_LOGIN, ALQUIMIO_BUDGET_EMAILS).

.EXAMPLE
  pwsh infra/scripts/Test-Infrastructure.ps1                # lint + secrets + what-if for dev, staging, prod
  pwsh infra/scripts/Test-Infrastructure.ps1 -SkipWhatIf    # offline checks only
#>
[CmdletBinding()]
param(
    [string[]] $Environments = @('dev', 'staging', 'prod'),
    [string] $Location = 'eastus',
    [switch] $SkipWhatIf
)

$ErrorActionPreference = 'Stop'
$infra = Split-Path -Parent $PSScriptRoot
$failures = [System.Collections.Generic.List[string]]::new()

function Assert-True([bool] $condition, [string] $message) {
    if (-not $condition) { $failures.Add($message) }
}

# 1. Lint and build: any diagnostic (error or warning) fails.
$lint = & bicep lint (Join-Path $infra 'main.bicep') 2>&1 | Out-String
Assert-True ($LASTEXITCODE -eq 0 -and [string]::IsNullOrWhiteSpace($lint)) "bicep lint reported diagnostics:`n$lint"
$build = & bicep build (Join-Path $infra 'main.bicep') --stdout 2>&1 | Where-Object { $_ -is [System.Management.Automation.ErrorRecord] } | Out-String
Assert-True ([string]::IsNullOrWhiteSpace($build)) "bicep build reported diagnostics:`n$build"

# 2. No secret-looking literals in the infrastructure sources.
$secretPattern = '(?i)(password|secret|apikey|accountkey|sharedaccesskey|connectionstring)\s*[:=]\s*''[^'']{6,}'''
Get-ChildItem $infra -Recurse -Include *.bicep, *.bicepparam, *.json | ForEach-Object {
    $hits = Select-String -Path $_.FullName -Pattern $secretPattern
    foreach ($hit in $hits) { $failures.Add("Secret-looking literal in $($_.Name):$($hit.LineNumber)") }
}
# SQL is Entra-only (ADR-006): no SQL login or password is ever passed. what-if masks secure values, so this is checked
# in the sources rather than in the plan.
Get-ChildItem $infra -Recurse -Include *.bicep, *.bicepparam | ForEach-Object {
    foreach ($hit in (Select-String -Path $_.FullName -Pattern '\badministratorLogin(Password)?\s*:')) {
        $failures.Add("SQL login or password set in $($_.Name):$($hit.LineNumber)")
    }
}

if (-not $SkipWhatIf) {
    # Placeholders keep personal data out of the validation run; real values come from the azd environment.
    $placeholders = @{
        ALQUIMIO_SQL_ADMIN_OBJECT_ID      = '00000000-0000-0000-0000-000000000001'
        ALQUIMIO_SQL_ADMIN_LOGIN          = 'alquimio-sql-admins'
        ALQUIMIO_SQL_ADMIN_PRINCIPAL_TYPE = 'Group'
        ALQUIMIO_BUDGET_EMAILS            = 'budget-alerts@example.invalid'
    }
    foreach ($name in $placeholders.Keys) {
        if (-not [Environment]::GetEnvironmentVariable($name)) { [Environment]::SetEnvironmentVariable($name, $placeholders[$name]) }
    }

    $taglessTypes = @(
        'Microsoft.Authorization/roleAssignments', 'Microsoft.Consumption/budgets', 'Microsoft.Resources/deployments',
        'Microsoft.Insights/diagnosticSettings'   # extension resources: they cannot carry tags
    )
    $requiredTags = @('env', 'module', 'owner', 'costCenter')

    foreach ($environment in $Environments) {
        $env:AZURE_ENV_NAME = $environment
        $env:AZURE_LOCATION = $Location
        Write-Host "what-if: $environment"
        $raw = & az deployment sub what-if --location $Location --name "alq-validate-$environment" `
            --parameters (Join-Path $infra 'main.bicepparam') --result-format FullResourcePayloads --no-pretty-print --output json 2>&1
        if ($LASTEXITCODE -ne 0) { $failures.Add("[$environment] what-if failed: $($raw | Out-String)"); continue }
        $changes = ($raw | Where-Object { $_ -isnot [System.Management.Automation.ErrorRecord] } | Out-String | ConvertFrom-Json).changes
        $planned = @($changes | Where-Object { $_.after })
        Assert-True ($planned.Count -gt 0) "[$environment] what-if planned no resources"

        foreach ($change in $planned) {
            $type = $change.after.type
            $name = $change.after.name
            # Top-level resources and SQL databases are billed: they must carry the cost tags.
            $segments = ($type -split '/').Count
            if (($segments -eq 2 -or $type -eq 'Microsoft.Sql/servers/databases') -and $taglessTypes -notcontains $type) {
                foreach ($tag in $requiredTags) {
                    Assert-True ($null -ne $change.after.tags.$tag) "[$environment] $type '$name' lacks tag '$tag'"
                }
                Assert-True ($change.after.tags.env -eq $environment) "[$environment] $type '$name' has env tag '$($change.after.tags.env)'"
            }
        }

        $byType = { param($t) @($planned | Where-Object { $_.after.type -eq $t }) }
        $apps = & $byType 'Microsoft.App/containerApps'
        $api = $apps | Where-Object { $_.after.name -like '*-api' }
        Assert-True ($api.after.properties.configuration.ingress.external -eq $false) "[$environment] API ingress must be internal (ADR-014)"
        Assert-True ($apps.Count -eq 3 -and $null -ne $api) "[$environment] expected web, api and worker container apps"
        $worker = $apps | Where-Object { $_.after.name -like '*-worker' }
        Assert-True ($null -ne $worker -and $null -eq $worker.after.properties.configuration.ingress) "[$environment] worker must exist and have no ingress"

        $database = (& $byType 'Microsoft.Sql/servers/databases') | Where-Object { $_.after.name -notlike '*/master' }
        $expectedPause = if ($environment -eq 'prod') { -1 } else { 60 }
        Assert-True ($database.after.properties.autoPauseDelay -eq $expectedPause) "[$environment] SQL auto-pause should be $expectedPause"
        $adminOnly = & $byType 'Microsoft.Sql/servers/azureADOnlyAuthentications'
        $server = & $byType 'Microsoft.Sql/servers'
        Assert-True (($adminOnly.after.properties.azureADOnlyAuthentication -eq $true) -or ($server.after.properties.administrators.azureADOnlyAuthentication -eq $true)) "[$environment] SQL must be Entra-only"

        $vault = & $byType 'Microsoft.KeyVault/vaults'
        Assert-True ($vault.after.properties.enablePurgeProtection -eq $true -and $vault.after.properties.enableRbacAuthorization -eq $true) "[$environment] Key Vault needs RBAC and purge protection"

        $storage = & $byType 'Microsoft.Storage/storageAccounts'
        Assert-True ($storage.after.properties.allowSharedKeyAccess -eq $false) "[$environment] Storage must not allow shared keys"
        $blob = & $byType 'Microsoft.Storage/storageAccounts/blobServices'
        Assert-True ($blob.after.properties.isVersioningEnabled -eq $true -and $blob.after.properties.deleteRetentionPolicy.enabled -eq $true) "[$environment] Blob versioning and soft delete required"

        Assert-True ($storage.after.properties.minimumTlsVersion -eq 'TLS1_2' -and $storage.after.properties.allowBlobPublicAccess -eq $false) "[$environment] Storage needs TLS 1.2 and no public blobs"

        $budget = & $byType 'Microsoft.Consumption/budgets'
        Assert-True ($budget.after.properties.amount -eq 1000) "[$environment] monthly budget must be 1000"
        $thresholds = @($budget.after.properties.notifications.PSObject.Properties.Value | ForEach-Object { [int]$_.threshold } | Sort-Object)
        Assert-True (($thresholds -join ',') -eq '25,50,100') "[$environment] budget alerts must be at 25/50/100 % (got $($thresholds -join ','))"

        $redis = & $byType 'Microsoft.Cache/redis'
        Assert-True ($redis.Count -eq 1 -and $redis.after.properties.disableAccessKeyAuthentication -eq $true -and $redis.after.properties.enableNonSslPort -eq $false) "[$environment] Redis must use Entra auth only over TLS"

        $registry = & $byType 'Microsoft.ContainerRegistry/registries'
        Assert-True ($registry.Count -eq 1 -and $registry.after.properties.adminUserEnabled -eq $false) "[$environment] registry admin user must be disabled"

        $firewall = @(& $byType 'Microsoft.Sql/servers/firewallRules')
        Assert-True ($firewall.Count -eq 1 -and $firewall[0].after.properties.startIpAddress -eq '0.0.0.0' -and $firewall[0].after.properties.endIpAddress -eq '0.0.0.0') "[$environment] SQL firewall must hold only the Azure-services rule"

        if ($environment -eq 'prod') {
            foreach ($app in $apps) {
                Assert-True ($app.after.properties.template.scale.minReplicas -ge 1) "[prod] $($app.after.name) needs at least one replica"
            }
        }
    }
}

if ($failures.Count -gt 0) {
    $failures | ForEach-Object { Write-Host "FAIL: $_" -ForegroundColor Red }
    exit 1
}
if ($SkipWhatIf) {
    Write-Host 'Offline checks passed (lint, secrets). The what-if checks did not run: this is not a full validation.' -ForegroundColor Yellow
    exit 0
}
Write-Host 'Infrastructure validation passed.' -ForegroundColor Green
