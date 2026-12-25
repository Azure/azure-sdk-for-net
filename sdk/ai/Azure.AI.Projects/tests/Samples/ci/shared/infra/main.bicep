// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

targetScope = 'resourceGroup'

param location string
param accountPrefix string
param deploymentTimestamp string
param agentName string
param sampleModel object
param sharedProjectIdentityResourceId string
param sharedAccountIdentityResourceId string
param sharedSearchIdentityResourceId string
param sharedProjectPrincipalId string

module standard './standard-shared-identities.bicep' = {
  name: 'standard-setup'
  params: {
    location: location
    accountPrefix: accountPrefix
    projectPrefix: 'project'
    deploymentTimestamp: deploymentTimestamp
    sharedProjectIdentityResourceId: sharedProjectIdentityResourceId
    sharedAccountIdentityResourceId: sharedAccountIdentityResourceId
    sharedSearchIdentityResourceId: sharedSearchIdentityResourceId
    sharedProjectPrincipalId: sharedProjectPrincipalId
  }
}

module samples './sample-resources.bicep' = {
  name: 'sample-resources'
  params: {
    accountName: standard.outputs.accountName
    projectName: standard.outputs.projectName
    agentName: agentName
    sampleModel: sampleModel
  }
}

// Public, non-secret contract for the .NET smoke tests. Keep explicit keys
// so offline planning can discover supported bindings without Azure or a compiler.
output environment object = {
  FOUNDRY_PROJECT_ENDPOINT: samples.outputs.environment.FOUNDRY_PROJECT_ENDPOINT
  FOUNDRY_MODEL_NAME: samples.outputs.environment.FOUNDRY_MODEL_NAME
  FOUNDRY_AGENT_NAME: samples.outputs.environment.FOUNDRY_AGENT_NAME
}
