// Alquimio Learning Platform — one environment (dev | staging | prod) per deployment (ADR-010, doc 17).
// ST-1.04 core resources, ST-1.05 apps and data, ST-1.06 budget and cost tags. Validate-only today (D-26).
targetScope = 'subscription'

@description('Environment name; azd passes AZURE_ENV_NAME.')
@allowed(['dev', 'staging', 'prod'])
param environmentName string

@description('Azure region (doc 17: East US).')
param location string

@description('Microsoft Entra administrator of the SQL server (a group is recommended; the migration identity must be a member). Not a secret.')
param sqlAdministrator sqlAdministratorType

@description('Emails that receive the subscription budget alerts (ST-1.06). Supplied by the environment, never committed.')
@minLength(1)
param budgetContactEmails string[]

@description('Value of the `owner` tag (doc 17 §2): a role, never a person\'s name or email.')
param ownerTag string = 'product-owner'

@description('Start of the monthly budget (first day of a month, UTC). Fixed so redeploying does not change it.')
param budgetStartDate string = '2026-12-01T00:00:00Z'

@export()
type sqlAdministratorType = {
  @description('Object id of the Entra user or group.')
  objectId: string
  @description('Display name or UPN shown as the SQL administrator login.')
  login: string
  principalType: 'User' | 'Group' | 'Application'
}

// Per-environment settings (doc 17 §1). Cost-sensitive defaults of the Azure Verified Modules are overridden here.
var settings = {
  dev: {
    sqlAutoPauseDelayMinutes: 60
    sqlUseFreeLimit: true
    sqlBackupRedundancy: 'Local'
    storageSku: 'Standard_LRS'
    logRetentionDays: 30
    logDailyQuotaGb: '1'
    replicas: { web: { min: 0, max: 1 }, api: { min: 0, max: 1 }, worker: { min: 0, max: 1 } }
    workerSchedule: 'onDemand'
  }
  staging: {
    sqlAutoPauseDelayMinutes: 60
    sqlUseFreeLimit: false
    sqlBackupRedundancy: 'Local'
    storageSku: 'Standard_LRS'
    logRetentionDays: 30
    logDailyQuotaGb: '1'
    replicas: { web: { min: 0, max: 1 }, api: { min: 0, max: 1 }, worker: { min: 0, max: 1 } }
    workerSchedule: 'workingHours'
  }
  prod: {
    sqlAutoPauseDelayMinutes: -1
    sqlUseFreeLimit: false
    sqlBackupRedundancy: 'Geo'
    storageSku: 'Standard_GRS'
    logRetentionDays: 90
    logDailyQuotaGb: '-1'
    replicas: { web: { min: 1, max: 3 }, api: { min: 1, max: 3 }, worker: { min: 1, max: 1 } }
    workerSchedule: 'always'
  }
}[environmentName]

// doc 17 §2: {type}-alq-{env}-{region}; East US is `eus`.
var regionCode = 'eus'
var namePrefix = 'alq-${environmentName}-${regionCode}'
// Globally unique names (Key Vault, Storage, registry, SQL, Redis) get a stable 5-character suffix per subscription and environment.
var uniqueSuffix = take(uniqueString(subscription().id, environmentName), 5)

// NFR-COST-02: every resource carries env, module, owner and costCenter.
var tags = {
  env: environmentName
  module: 'platform'
  owner: ownerTag
  costCenter: 'alquimio'
}

resource resourceGroup 'Microsoft.Resources/resourceGroups@2025-04-01' = {
  name: 'rg-${namePrefix}'
  location: location
  tags: tags
}

module core 'modules/core.bicep' = {
  scope: resourceGroup
  params: {
    location: location
    namePrefix: namePrefix
    compactPrefix: 'alq${environmentName}${regionCode}'
    uniqueSuffix: uniqueSuffix
    tags: tags
    logRetentionDays: settings.logRetentionDays
    logDailyQuotaGb: settings.logDailyQuotaGb
    storageSku: settings.storageSku
  }
}

module apps 'modules/apps.bicep' = {
  scope: resourceGroup
  params: {
    location: location
    namePrefix: namePrefix
    compactPrefix: 'alq${environmentName}${regionCode}'
    uniqueSuffix: uniqueSuffix
    tags: tags
    identities: core.outputs.identities
    logAnalyticsWorkspaceResourceId: core.outputs.logAnalyticsWorkspaceResourceId
    applicationInsightsConnectionString: core.outputs.applicationInsightsConnectionString
    keyVaultUri: core.outputs.keyVaultUri
    storageBlobEndpoint: core.outputs.storageBlobEndpoint
    sqlAdministrator: sqlAdministrator
    sqlAutoPauseDelayMinutes: settings.sqlAutoPauseDelayMinutes
    sqlUseFreeLimit: settings.sqlUseFreeLimit
    sqlBackupRedundancy: settings.sqlBackupRedundancy
    replicas: settings.replicas
    workerSchedule: settings.workerSchedule
  }
}

// ST-1.06: one monthly budget for the whole subscription; identical from every environment, so redeploys do not flap.
module budget 'modules/budget.bicep' = {
  params: {
    location: location
    contactEmails: budgetContactEmails
    startDate: budgetStartDate
  }
}

output AZURE_RESOURCE_GROUP string = resourceGroup.name
output AZURE_CONTAINER_REGISTRY_ENDPOINT string = apps.outputs.containerRegistryLoginServer
output AZURE_KEY_VAULT_URI string = core.outputs.keyVaultUri
output SQL_SERVER_FQDN string = apps.outputs.sqlServerFqdn
output WEB_URL string = apps.outputs.webUrl
