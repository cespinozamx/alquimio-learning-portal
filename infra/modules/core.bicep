// ST-1.04 core resources (NFR-SEC-02, NFR-BCK-02, ADR-020): managed identities, Key Vault, Log Analytics +
// Application Insights, Storage. Azure Verified Modules pinned to exact versions (R-7); AVM telemetry is disabled.
param location string
param namePrefix string
@description('Prefix without dashes for resources that allow only letters and digits.')
@minLength(5)
param compactPrefix string
@description('Short deterministic suffix for globally unique names (Key Vault, Storage).')
param uniqueSuffix string
param tags object
param logRetentionDays int
param logDailyQuotaGb string
param storageSku string

// One user-assigned identity per workload (doc 12 §1: separate identities); `migrate` runs the migration job (A-47).
var workloads = ['web', 'api', 'worker', 'migrate']

module identity 'br/public:avm/res/managed-identity/user-assigned-identity:0.6.0' = [
  for workload in workloads: {
    name: 'identity-${workload}'
    params: {
      name: 'id-${namePrefix}-${workload}'
      location: location
      tags: tags
      enableTelemetry: false
    }
  }
]

// Indexes into `identity`: least privilege is granted per workload below.
var web = 0
var api = 1
var worker = 2

module logAnalytics 'br/public:avm/res/operational-insights/workspace:0.16.2' = {
  name: 'log-analytics'
  params: {
    name: 'log-${namePrefix}'
    location: location
    tags: tags
    skuName: 'PerGB2018'
    dataRetention: logRetentionDays
    dailyQuotaGb: logDailyQuotaGb
    enableTelemetry: false
  }
}

// Audit trail of data-plane access, the compensating control for public endpoints without a VNet (A-63).
var auditDiagnostics = [
  {
    workspaceResourceId: logAnalytics.outputs.resourceId
    logCategoriesAndGroups: [{ categoryGroup: 'audit' }]
    metricCategories: []
  }
]

module applicationInsights 'br/public:avm/res/insights/component:0.8.0' = {
  name: 'application-insights'
  params: {
    name: 'appi-${namePrefix}'
    location: location
    tags: tags
    workspaceResourceId: logAnalytics.outputs.resourceId
    // Entra authentication only: the connection string alone cannot ingest (ST-1.27 uses the publisher role).
    disableLocalAuth: true
    retentionInDays: logRetentionDays
    enableTelemetry: false
    roleAssignments: [
      for i in [web, api, worker]: {
        principalId: identity[i].outputs.principalId
        principalType: 'ServicePrincipal'
        roleDefinitionIdOrName: 'Monitoring Metrics Publisher'
      }
    ]
  }
}

module keyVault 'br/public:avm/res/key-vault/vault:0.15.0' = {
  name: 'key-vault'
  params: {
    name: 'kv-${namePrefix}-${uniqueSuffix}'
    location: location
    tags: tags
    sku: 'standard'
    enableRbacAuthorization: true
    enablePurgeProtection: true
    enableSoftDelete: true
    softDeleteRetentionInDays: 90
    // Container Apps run without a VNet in the MVP; access is RBAC-only through managed identities and audited.
    publicNetworkAccess: 'Enabled'
    diagnosticSettings: auditDiagnostics
    enableTelemetry: false
    // Only the server-side workloads read secrets (Turnstile, Auth0, email: A-27, ST-1.14/1.22). The BFF gets its
    // secrets in ST-1.15, when they exist.
    roleAssignments: [
      for i in [api, worker]: {
        principalId: identity[i].outputs.principalId
        principalType: 'ServicePrincipal'
        roleDefinitionIdOrName: 'Key Vault Secrets User'
      }
    ]
  }
}

module storage 'br/public:avm/res/storage/storage-account:0.33.3' = {
  name: 'storage'
  params: {
    name: 'st${compactPrefix}${uniqueSuffix}'
    location: location
    tags: tags
    kind: 'StorageV2'
    skuName: storageSku
    minimumTlsVersion: 'TLS1_2'
    allowBlobPublicAccess: false
    // No account keys or SAS: managed identities only (doc 12).
    allowSharedKeyAccess: false
    defaultToOAuthAuthentication: true
    publicNetworkAccess: 'Enabled'
    networkAcls: { defaultAction: 'Allow', bypass: 'AzureServices' }
    blobServices: {
      deleteRetentionPolicyEnabled: true
      deleteRetentionPolicyDays: 14
      containerDeleteRetentionPolicyEnabled: true
      containerDeleteRetentionPolicyDays: 14
      isVersioningEnabled: true
      diagnosticSettings: auditDiagnostics
      containers: [
        {
          name: 'media'
          publicAccess: 'None'
          // Scoped to the container, not the account.
          roleAssignments: [
            for i in [api, worker]: {
              principalId: identity[i].outputs.principalId
              principalType: 'ServicePrincipal'
              roleDefinitionIdOrName: 'Storage Blob Data Contributor'
            }
          ]
        }
      ]
    }
    // Versions are kept for recovery (NFR-BCK-02) but not forever.
    managementPolicyRules: [
      {
        name: 'expire-old-versions'
        enabled: true
        type: 'Lifecycle'
        definition: {
          actions: { version: { delete: { daysAfterCreationGreaterThan: 90 } } }
          filters: { blobTypes: ['blockBlob'] }
        }
      }
    ]
    enableTelemetry: false
  }
}

@description('Per workload: resource id, client id and principal id (no secrets).')
output identities object = {
  web: identityOutputs(identity[0].outputs.resourceId, identity[0].outputs.clientId, identity[0].outputs.principalId)
  api: identityOutputs(identity[1].outputs.resourceId, identity[1].outputs.clientId, identity[1].outputs.principalId)
  worker: identityOutputs(identity[2].outputs.resourceId, identity[2].outputs.clientId, identity[2].outputs.principalId)
  migrate: identityOutputs(identity[3].outputs.resourceId, identity[3].outputs.clientId, identity[3].outputs.principalId)
}

func identityOutputs(resourceId string, clientId string, principalId string) object => {
  resourceId: resourceId
  clientId: clientId
  principalId: principalId
}

output logAnalyticsWorkspaceResourceId string = logAnalytics.outputs.resourceId
output applicationInsightsConnectionString string = applicationInsights.outputs.connectionString
output keyVaultUri string = keyVault.outputs.uri
output storageBlobEndpoint string = storage.outputs.primaryBlobEndpoint
