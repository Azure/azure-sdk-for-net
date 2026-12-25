// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

type member = {
  @minLength(3)
  @maxLength(35)
  name: string
  location: string
  access: 'readwrite' | 'read'
}

@discriminator('applicationType')
type ledgerApplication = {
  applicationType: 'ConfidentialLedger'
  administratorObjectId: string
  contributorObjectId: string
} | {
  applicationType: 'CodeTransparency'
  configuration: {
    policy: object
    authentication: object
  }
}

@description('Distinct new ledgers, in client preference order. Access controls automatic routing, not permissions.')
@minLength(1)
@maxLength(10)
param members member[]

@description('One policy boundary. Supply only non-secret object IDs or the approved SCITT configuration, never credentials.')
param application ledgerApplication

var settings = application.applicationType == 'ConfidentialLedger' ? {
  applicationType: 'ConfidentialLedger'
  ledgerType: 'Private'
  aadBasedSecurityPrincipals: [
    {
      principalId: application.administratorObjectId
      tenantId: tenant().tenantId
      ledgerRoleName: 'Administrator'
    }
    {
      principalId: application.contributorObjectId
      tenantId: tenant().tenantId
      ledgerRoleName: 'Contributor'
    }
  ]
} : {
  applicationType: 'CodeTransparency'
  ledgerType: 'Public'
  scittConfiguration: string({
    configuration: application.configuration
  })
}

resource ledgers 'Microsoft.ConfidentialLedger/ledgers@2026-02-23' = [for member in members: {
  name: member.name
  location: member.location
  properties: settings
}]

@description('Review the endpoints, permissions and issuer domains before enabling writers in application configuration.')
output destinations array = [for (member, i) in members: {
  resourceId: ledgers[i].id
  ledgerName: ledgers[i].name
  endpoint: ledgers[i].properties.ledgerUri
  identityServiceUri: ledgers[i].properties.identityServiceUri
  access: member.access
}]
