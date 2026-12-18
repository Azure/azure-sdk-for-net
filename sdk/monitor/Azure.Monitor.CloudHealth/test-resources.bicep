@description('The location of the health model.')
param location string = resourceGroup().location

@description('The object ID of the test identity.')
param testApplicationOid string

@description('The base resource name.')
param baseName string = resourceGroup().name

var healthModelName = 'sdk-${uniqueString(resourceGroup().id, baseName)}'
var rootEntityName = 'root'
var childEntityName = 'child'
var readerRoleId = 'acdd72a7-3385-48ef-bd42-f606fba81ae7'

resource healthModel 'Microsoft.CloudHealth/healthmodels@2026-11-01' = {
  name: healthModelName
  location: location
  identity: {
    type: 'SystemAssigned'
  }
  properties: {}
}

resource rootEntity 'Microsoft.CloudHealth/healthmodels/entities@2026-11-01' = {
  parent: healthModel
  name: rootEntityName
  properties: {
    displayName: 'Root'
    canvasPosition: {
      x: 0
      y: 0
    }
    signalGroups: {
      dependencies: {
        aggregationType: 'WorstOf'
      }
    }
  }
}

resource childEntity 'Microsoft.CloudHealth/healthmodels/entities@2026-11-01' = {
  parent: healthModel
  name: childEntityName
  properties: {
    displayName: 'Child'
    canvasPosition: {
      x: 0
      y: 150
    }
  }
}

resource rootToChild 'Microsoft.CloudHealth/healthmodels/relationships@2026-11-01' = {
  parent: healthModel
  name: '${rootEntityName}-${childEntityName}'
  properties: {
    parentEntityName: rootEntityName
    childEntityName: childEntityName
  }
  dependsOn: [
    rootEntity
    childEntity
  ]
}

resource modelReader 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(healthModel.id, testApplicationOid, readerRoleId)
  scope: healthModel
  properties: {
    principalId: testApplicationOid
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', readerRoleId)
  }
}

// Earlier ARM API versions do not expose the generated data-plane URI.
resource healthModelEndpoint 'Microsoft.CloudHealth/healthmodels@2026-12-01-preview' existing = {
  name: healthModel.name
}

output CLOUDHEALTH_ENDPOINT string = healthModelEndpoint.properties.dataPlaneUri
output CLOUDHEALTH_MODEL_RESOURCE_ID string = healthModel.id
