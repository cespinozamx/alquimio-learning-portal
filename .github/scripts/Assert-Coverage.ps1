<#
.SYNOPSIS
  Coverage gate for .NET (ST-1.07, doc 18 §3): Domain + Application layers need >= 80 % lines and >= 70 % branches.

.DESCRIPTION
  Merges every Cobertura report under -ResultsDirectory (one per test project, from coverlet.MTP, R-6): a line counts as
  covered if any test project hit it, a branch point by the best condition coverage any project reached. Only assemblies
  named Alquimio.Modules.{Module}.Domain or .Application are gated, each one on its own, and every such project under
  src/Modules must appear in the reports.

.EXAMPLE
  dotnet test --project tests/Alquimio.IntegrationTests -- --coverlet --coverlet-output-format cobertura --results-directory coverage
  pwsh .github/scripts/Assert-Coverage.ps1 -ResultsDirectory coverage
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $ResultsDirectory,
    [double] $LineThreshold = 80,
    [double] $BranchThreshold = 70,
    [string] $GatedAssemblies = '^Alquimio\.Modules\.[^.]+\.(Domain|Application)$',
    [string] $RepositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
)

$ErrorActionPreference = 'Stop'
$reports = @(Get-ChildItem $ResultsDirectory -Recurse -Filter '*cobertura*.xml')
if ($reports.Count -eq 0) { Write-Host "FAIL: no Cobertura report under $ResultsDirectory" -ForegroundColor Red; exit 1 }

# key "assembly|file|line" -> @{ Hit; Covered; Total }  (Total = branch conditions, 0 for plain lines)
$lines = @{}
foreach ($report in $reports) {
    [xml] $xml = Get-Content $report.FullName -Raw
    foreach ($package in $xml.coverage.packages.package) {
        if ($package.name -notmatch $GatedAssemblies) { continue }
        foreach ($class in $package.classes.class) {
            # Each report makes paths relative to its own <source> roots, so the same file appears as
            # "Users/X.cs" in one report and "Modules/Iam/Alquimio.Modules.Iam.Domain/Users/X.cs" in another.
            # Key on the path inside the assembly folder (named like the assembly).
            $file = $class.filename -replace '\\', '/'
            $marker = "$($package.name)/"
            $at = $file.LastIndexOf($marker, [StringComparison]::Ordinal)
            if ($at -ge 0) { $file = $file.Substring($at + $marker.Length) }
            foreach ($line in $class.lines.line) {
                $key = "$($package.name)|$file|$($line.number)"
                $covered = 0; $total = 0
                if ($line.branch -eq 'True' -and $line.'condition-coverage' -match '\((\d+)/(\d+)\)') {
                    $covered = [int]$Matches[1]; $total = [int]$Matches[2]
                }
                $entry = $lines[$key]
                if ($null -eq $entry) {
                    $lines[$key] = @{ Assembly = $package.name; Hit = ([int]$line.hits -gt 0); Covered = $covered; Total = $total }
                } else {
                    $entry.Hit = $entry.Hit -or ([int]$line.hits -gt 0)
                    $entry.Covered = [Math]::Max($entry.Covered, $covered)
                    $entry.Total = [Math]::Max($entry.Total, $total)
                }
            }
        }
    }
}

if ($lines.Count -eq 0) { Write-Host "FAIL: no gated assembly ($GatedAssemblies) in the reports" -ForegroundColor Red; exit 1 }

function Get-Percent($part, $whole) { if ($whole -eq 0) { 100 } else { [Math]::Round(100 * $part / $whole, 1) } }

$failed = $false
$all = @($lines.Values)

# Every Domain/Application project in the repository must appear in the reports: an assembly no test loads would
# otherwise pass silently.
$expected = @(Get-ChildItem (Join-Path $RepositoryRoot 'src/Modules') -Recurse -Filter '*.csproj' |
    ForEach-Object { $_.BaseName } | Where-Object { $_ -match $GatedAssemblies } | Sort-Object -Unique)
$reported = @($all | ForEach-Object { $_.Assembly } | Sort-Object -Unique)
foreach ($missing in ($expected | Where-Object { $reported -notcontains $_ })) {
    Write-Host "FAIL: $missing has no coverage data (no test loads it)" -ForegroundColor Red
    $failed = $true
}

# The thresholds apply to each assembly, so a weak new module cannot hide behind a well-tested one.
foreach ($group in ($all | Group-Object { $_.Assembly } | Sort-Object Name)) {
    $l = Get-Percent (@($group.Group | Where-Object { $_.Hit }).Count) $group.Count
    $b = Get-Percent (($group.Group | ForEach-Object { $_.Covered } | Measure-Object -Sum).Sum) (($group.Group | ForEach-Object { $_.Total } | Measure-Object -Sum).Sum)
    Write-Host ("{0,-45} lines {1,5} %   branches {2,5} %" -f $group.Name, $l, $b)
    if ($l -lt $LineThreshold) { Write-Host "FAIL: $($group.Name) line coverage $l % < $LineThreshold %" -ForegroundColor Red; $failed = $true }
    if ($b -lt $BranchThreshold) { Write-Host "FAIL: $($group.Name) branch coverage $b % < $BranchThreshold %" -ForegroundColor Red; $failed = $true }
}

$linePercent = Get-Percent (@($all | Where-Object { $_.Hit }).Count) $all.Count
$branchPercent = Get-Percent (($all | ForEach-Object { $_.Covered } | Measure-Object -Sum).Sum) (($all | ForEach-Object { $_.Total } | Measure-Object -Sum).Sum)
Write-Host ("{0,-45} lines {1,5} %   branches {2,5} %" -f 'TOTAL (Domain + Application)', $linePercent, $branchPercent)
if ($failed) { exit 1 }
Write-Host 'Coverage gate passed.' -ForegroundColor Green
