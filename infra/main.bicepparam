// One parameter file for every environment (azd reads a single file); per-environment values live in main.bicep.
// No secrets and no personal data here (doc 12, ADR-019): the values below come from the azd environment
// (`azd env set NAME value`, stored in the git-ignored .azure/ folder) or from the CI environment.
using 'main.bicep'

param environmentName = readEnvironmentVariable('AZURE_ENV_NAME')

param location = readEnvironmentVariable('AZURE_LOCATION', 'eastus')

var adminType = readEnvironmentVariable('ALQUIMIO_SQL_ADMIN_PRINCIPAL_TYPE', 'Group')

param sqlAdministrator = {
  objectId: readEnvironmentVariable('ALQUIMIO_SQL_ADMIN_OBJECT_ID')
  login: readEnvironmentVariable('ALQUIMIO_SQL_ADMIN_LOGIN')
  // Group (recommended), User or Application; anything else fails the deployment instead of being relabelled.
  principalType: adminType == 'Group' ? 'Group' : adminType == 'User' ? 'User' : adminType == 'Application' ? 'Application' : fail('ALQUIMIO_SQL_ADMIN_PRINCIPAL_TYPE must be Group, User or Application')
}

param budgetContactEmails = split(readEnvironmentVariable('ALQUIMIO_BUDGET_EMAILS'), ',')
