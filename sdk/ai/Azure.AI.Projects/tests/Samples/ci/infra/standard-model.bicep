// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

param accountName string
param modelName string
param modelVersion string
param modelSku 'GlobalStandard' | 'Standard'
param modelCapacity int

resource account 'Microsoft.CognitiveServices/accounts@2025-10-01-preview' existing = {
  name: accountName
}

resource model 'Microsoft.CognitiveServices/accounts/deployments@2025-10-01-preview' = {
  parent: account
  name: modelName
  sku: {
    name: modelSku
    capacity: modelCapacity
  }
  properties: {
    model: {
      format: 'OpenAI'
      name: modelName
      version: modelVersion
    }
    versionUpgradeOption: 'NoAutoUpgrade'
  }
}

output modelName string = model.name
