// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

targetScope = 'resourceGroup'

param location string
param accountPrefix string
param deploymentTimestamp string
param agentName string
param modelName string
param modelVersion string
param modelSku 'GlobalStandard' | 'Standard'
param modelCapacity int
param sharedProjectIdentityResourceId string
param sharedAccountIdentityResourceId string
param sharedSearchIdentityResourceId string
param sharedProjectPrincipalId string

module standard '../shared/infra/standard-shared-identities.bicep' = {
  name: 'standard-setup'
  params: {
    location: location
    accountPrefix: accountPrefix
    deploymentTimestamp: deploymentTimestamp
    sharedProjectIdentityResourceId: sharedProjectIdentityResourceId
    sharedAccountIdentityResourceId: sharedAccountIdentityResourceId
    sharedSearchIdentityResourceId: sharedSearchIdentityResourceId
    sharedProjectPrincipalId: sharedProjectPrincipalId
  }
}

module model './standard-model.bicep' = {
  name: 'sample-model'
  params: {
    accountName: standard.outputs.accountName
    modelName: modelName
    modelVersion: modelVersion
    modelSku: modelSku
    modelCapacity: modelCapacity
  }
}

output environment object = {
  FOUNDRY_PROJECT_ENDPOINT: standard.outputs.projectEndpoint
  FOUNDRY_MODEL_NAME: model.outputs.modelName
  FOUNDRY_AGENT_NAME: agentName
}
