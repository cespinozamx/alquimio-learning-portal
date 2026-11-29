// ST-1.06 (NFR-COST-01, Q-12): one monthly cost budget for the subscription with alerts at $250, $500 and $1,000.
targetScope = 'subscription'

param location string
param contactEmails string[]
param startDate string

var monthlyAmount = 1000

module budget 'br/public:avm/res/consumption/budget:0.3.8' = {
  name: 'budget-monthly'
  params: {
    name: 'budget-alq-monthly'
    location: location
    category: 'Cost'
    resetPeriod: 'Monthly'
    amount: monthlyAmount
    startDate: startDate
    thresholdType: 'Actual'
    // Percent of $1,000: $250, $500, $1,000.
    thresholds: [25, 50, 100]
    contactEmails: contactEmails
    enableTelemetry: false
  }
}
