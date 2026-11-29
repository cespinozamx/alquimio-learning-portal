// ST-1.05 apps and data (ADR-006/009/013/014, NFR-SCAL-02): container registry, Container Apps environment with web, api and
// worker, Azure SQL serverless (Entra-only), Redis (Entra auth). Front Door + WAF arrive in Phase 4 (D-15 = A).
param location string
param namePrefix string
@description('Prefix without dashes for resources that allow only letters and digits.')
@minLength(5)
param compactPrefix string
@description('Short deterministic suffix for globally unique names (registry, SQL server, Redis).')
param uniqueSuffix string
param tags object
@description('Output of core.bicep: per workload resourceId, clientId, principalId.')
param identities object
param logAnalyticsWorkspaceResourceId string
param applicationInsightsConnectionString string
param keyVaultUri string
param storageBlobEndpoint string
param sqlAdministrator { objectId: string, login: string, principalType: 'User' | 'Group' | 'Application' }
@description('-1 disables auto-pause (prod, doc 17 §1).')
param sqlAutoPauseDelayMinutes int
@description('Azure SQL free offer (one database per subscription): dev only.')
param sqlUseFreeLimit bool
param sqlBackupRedundancy 'Local' | 'Zone' | 'Geo'
param replicas { web: replicaRange, api: replicaRange, worker: replicaRange }
@description('onDemand: 0 replicas until scaled by hand (dev keeps SQL paused); workingHours: weekdays 08-20; always.')
param workerSchedule 'onDemand' | 'workingHours' | 'always'

type replicaRange = { min: int, max: int }

// Until the delivery pipeline (ST-1.08) pushes the real images (web on 3000, api on 8080, with /health probes), every app
// runs this public placeholder, which listens on port 80.
var placeholderImage = 'mcr.microsoft.com/k8se/quickstart:latest'
var placeholderPort = 80
var databaseName = 'sqldb-${namePrefix}'
var sqlServerName = 'sql-${namePrefix}-${uniqueSuffix}'

module registry 'br/public:avm/res/container-registry/registry:0.13.3' = {
  name: 'container-registry'
  params: {
    name: 'cr${compactPrefix}${uniqueSuffix}'
    location: location
    tags: tags
    acrSku: 'Basic'
    acrAdminUserEnabled: false
    zoneRedundancy: 'Disabled'
    publicNetworkAccess: 'Enabled'
    enableTelemetry: false
    // The migration job (ST-1.08) runs from the API image, so `migrate` pulls too.
    roleAssignments: [
      for workload in ['web', 'api', 'worker', 'migrate']: {
        principalId: identities[workload].principalId
        principalType: 'ServicePrincipal'
        roleDefinitionIdOrName: 'AcrPull'
      }
    ]
  }
}

module appsEnvironment 'br/public:avm/res/app/managed-environment:0.17.1' = {
  name: 'container-apps-environment'
  params: {
    name: 'cae-${namePrefix}'
    location: location
    tags: tags
    zoneRedundant: false
    // The web app is public; the API stays internal (ingress per app below, ADR-014).
    publicNetworkAccess: 'Enabled'
    appLogsConfiguration: {
      destination: 'log-analytics'
      logAnalyticsWorkspaceResourceId: logAnalyticsWorkspaceResourceId
    }
    enableTelemetry: false
  }
}

module sql 'br/public:avm/res/sql/server:0.23.2' = {
  name: 'sql'
  params: {
    name: sqlServerName
    location: location
    tags: tags
    minimalTlsVersion: '1.2'
    // ADR-006 / doc 12: Microsoft Entra authentication only, no SQL logins or passwords.
    administrators: {
      azureADOnlyAuthentication: true
      administratorType: 'ActiveDirectory'
      login: sqlAdministrator.login
      sid: sqlAdministrator.objectId
      principalType: sqlAdministrator.principalType
      tenantId: tenant().tenantId
    }
    // Container Apps (consumption, no VNet in the MVP) reach SQL through the "Azure services" rule (A-63).
    publicNetworkAccess: 'Enabled'
    firewallRules: [
      { name: 'AllowAllWindowsAzureIps', startIpAddress: '0.0.0.0', endIpAddress: '0.0.0.0' }
    ]
    // Server audit to Log Analytics (doc 12; compensating control for the public endpoint).
    auditSettings: { state: 'Enabled', isAzureMonitorTargetEnabled: true }
    masterDatabaseDiagnosticSettings: [
      {
        workspaceResourceId: logAnalyticsWorkspaceResourceId
        logCategoriesAndGroups: [{ category: 'SQLSecurityAuditEvents' }]
        metricCategories: []
      }
    ]
    databases: [
      {
        name: databaseName
        tags: tags
        sku: { name: 'GP_S_Gen5', tier: 'GeneralPurpose', family: 'Gen5', capacity: 1 }
        minCapacity: '0.5'
        autoPauseDelay: sqlAutoPauseDelayMinutes
        maxSizeBytes: 34359738368
        zoneRedundant: false
        availabilityZone: -1
        requestedBackupStorageRedundancy: sqlBackupRedundancy
        useFreeLimit: sqlUseFreeLimit
        freeLimitExhaustionBehavior: sqlUseFreeLimit ? 'AutoPause' : null
      }
    ]
    enableTelemetry: false
  }
}

module redis 'br/public:avm/res/cache/redis:0.18.1' = {
  name: 'redis'
  params: {
    name: 'redis-${namePrefix}-${uniqueSuffix}'
    location: location
    tags: tags
    // Basic: no replica, no persistence. Losing it signs users out and empties the page cache (ADR-013/014), nothing else.
    skuName: 'Basic'
    capacity: 0
    enableNonSslPort: false
    minimumTlsVersion: '1.2'
    // Entra authentication only: no access keys to store.
    disableAccessKeyAuthentication: true
    redisConfiguration: { 'aad-enabled': 'true' }
    publicNetworkAccess: 'Enabled'
    diagnosticSettings: [
      {
        workspaceResourceId: logAnalyticsWorkspaceResourceId
        logCategoriesAndGroups: [{ categoryGroup: 'allLogs' }]
        metricCategories: []
      }
    ]
    enableTelemetry: false
    // Only the web BFF uses Redis (sessions, Next cache).
    accessPolicyAssignments: [
      {
        objectId: identities.web.principalId
        objectIdAlias: 'web'
        accessPolicyName: 'Data Contributor'
      }
    ]
  }
}

var sqlConnectionPrefix = 'Server=tcp:${sqlServerName}${environment().suffixes.sqlServerHostname},1433;Database=${databaseName};Encrypt=True;Authentication=Active Directory Managed Identity'

// Settings shared by every app: no secrets (managed identity everywhere, doc 12).
func commonEnv(clientId string, appInsights string) array => [
  { name: 'AZURE_CLIENT_ID', value: clientId }
  { name: 'APPLICATIONINSIGHTS_CONNECTION_STRING', value: appInsights }
]

module api 'br/public:avm/res/app/container-app:0.23.1' = {
  name: 'container-app-api'
  params: {
    name: 'ca-${namePrefix}-api'
    location: location
    tags: tags
    environmentResourceId: appsEnvironment.outputs.resourceId
    managedIdentities: { userAssignedResourceIds: [identities.api.resourceId] }
    registries: [{ server: registry.outputs.loginServer, identity: identities.api.resourceId }]
    // ADR-014: only the web BFF calls the API, inside the environment.
    ingressExternal: false
    ingressTargetPort: placeholderPort
    ingressAllowInsecure: false
    scaleSettings: { minReplicas: replicas.api.min, maxReplicas: replicas.api.max }
    containers: [
      {
        name: 'api'
        image: placeholderImage
        resources: { cpu: json('0.5'), memory: '1Gi' }
        env: concat(commonEnv(identities.api.clientId, applicationInsightsConnectionString), [
          { name: 'KeyVault__Uri', value: keyVaultUri }
          { name: 'ConnectionStrings__Alquimio', value: '${sqlConnectionPrefix};User Id=${identities.api.clientId}' }
          { name: 'Storage__BlobEndpoint', value: storageBlobEndpoint }
        ])
      }
    ]
    enableTelemetry: false
  }
}

var workerScale = {
  onDemand: { min: 0, rules: [] }
  workingHours: {
    min: 0
    rules: [
      {
        name: 'working-hours'
        custom: {
          type: 'cron'
          metadata: {
            timezone: 'America/Mexico_City'
            start: '0 8 * * 1-5'
            end: '0 20 * * 1-5'
            desiredReplicas: '1'
          }
        }
      }
    ]
  }
  always: { min: replicas.worker.min, rules: [] }
}[workerSchedule]

module worker 'br/public:avm/res/app/container-app:0.23.1' = {
  name: 'container-app-worker'
  params: {
    name: 'ca-${namePrefix}-worker'
    location: location
    tags: tags
    environmentResourceId: appsEnvironment.outputs.resourceId
    managedIdentities: { userAssignedResourceIds: [identities.worker.resourceId] }
    registries: [{ server: registry.outputs.loginServer, identity: identities.worker.resourceId }]
    // No ingress: the worker only polls the outbox (ADR-016). Probes on /health/* arrive with the real image (ST-1.08).
    disableIngress: true
    scaleSettings: { minReplicas: workerScale.min, maxReplicas: replicas.worker.max, rules: workerScale.rules }
    containers: [
      {
        name: 'worker'
        image: placeholderImage
        resources: { cpu: json('0.25'), memory: '0.5Gi' }
        env: concat(commonEnv(identities.worker.clientId, applicationInsightsConnectionString), [
          { name: 'KeyVault__Uri', value: keyVaultUri }
          { name: 'ConnectionStrings__Alquimio', value: '${sqlConnectionPrefix};User Id=${identities.worker.clientId}' }
        ])
      }
    ]
    enableTelemetry: false
  }
}

module web 'br/public:avm/res/app/container-app:0.23.1' = {
  name: 'container-app-web'
  params: {
    name: 'ca-${namePrefix}-web'
    location: location
    tags: tags
    environmentResourceId: appsEnvironment.outputs.resourceId
    managedIdentities: { userAssignedResourceIds: [identities.web.resourceId] }
    registries: [{ server: registry.outputs.loginServer, identity: identities.web.resourceId }]
    ingressExternal: true
    ingressTargetPort: placeholderPort
    ingressAllowInsecure: false
    scaleSettings: { minReplicas: replicas.web.min, maxReplicas: replicas.web.max }
    containers: [
      {
        name: 'web'
        image: placeholderImage
        resources: { cpu: json('0.5'), memory: '1Gi' }
        env: concat(commonEnv(identities.web.clientId, applicationInsightsConnectionString), [
          { name: 'API_BASE_URL', value: 'https://${api.outputs.fqdn}' }
          { name: 'REDIS_HOST', value: redis.outputs.hostName }
        ])
      }
    ]
    enableTelemetry: false
  }
}

output containerRegistryLoginServer string = registry.outputs.loginServer
output sqlServerFqdn string = sql.outputs.fullyQualifiedDomainName
output webUrl string = 'https://${web.outputs.fqdn}'
