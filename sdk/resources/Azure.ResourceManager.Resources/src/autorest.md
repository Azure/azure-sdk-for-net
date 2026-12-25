# Generated code configuration

Run `dotnet build /t:GenerateCode` to generate code.

``` yaml
azure-arm: true
library-name: Resources
namespace: Azure.ResourceManager.Resources
title: ResourceManagementClient
tag: package-resources-2025-04
output-folder: $(this-folder)/Generated
clear-output-folder: true
sample-gen:
  output-folder: $(this-folder)/../tests/Generated
  clear-output-folder: true
skip-csproj: true
model-namespace: true
public-clients: false
head-as-boolean: false
modelerfour:
  lenient-model-deduplication: true
use-model-reader-writer: true
enable-bicep-serialization: true

# mgmt-debug:
#  show-serialized-names: true

rename-mapping:
  DataBoundary: DataBoundaryRegion
  DataBoundaryDefinition: DataBoundary
  DefaultName: DataBoundaryName
  ContainerConfiguration: ScriptContainerConfiguration
  ContainerGroupSubnetId: ScriptContainerGroupSubnet

request-path-to-parent:
  /subscriptions/{subscriptionId}/resourcegroups/{resourceGroupName}/providers/Microsoft.Resources/deploymentScripts/{scriptName}/logs: /subscriptions/{subscriptionId}/resourcegroups/{resourceGroupName}/providers/Microsoft.Resources/deploymentScripts/{scriptName}
operation-groups-to-omit:
   Providers;ProviderResourceTypes;Resources;ResourceGroups;Tags

format-by-name-rules:
  'tenantId': 'uuid'
  'location': 'azure-location'
  '*Uri': 'Uri'
  '*Uris': 'Uri'

keep-plural-enums:
  - ScriptCleanupOptions

suppress-abstract-base-class:
  - ArmDeploymentScriptData

directive:
  # Deployment APIs moved to Azure.ResourceManager.Resources.Deployments.
  - remove-operation: Deployments_DeleteAtScope
  - remove-operation: Deployments_CheckExistenceAtScope
  - remove-operation: Deployments_CreateOrUpdateAtScope
  - remove-operation: Deployments_GetAtScope
  - remove-operation: Deployments_CancelAtScope
  - remove-operation: Deployments_ValidateAtScope
  - remove-operation: Deployments_ExportTemplateAtScope
  - remove-operation: Deployments_ListAtScope
  - remove-operation: Deployments_WhatIf
  - remove-operation: Deployments_WhatIfAtManagementGroupScope
  - remove-operation: Deployments_WhatIfAtSubscriptionScope
  - remove-operation: Deployments_WhatIfAtTenantScope
  - remove-operation: Deployments_CalculateTemplateHash
  - remove-operation: DeploymentOperations_GetAtScope
  - remove-operation: DeploymentOperations_ListAtScope
  - remove-model: DeploymentExtensionConfig
  - remove-model: DeploymentExtensionConfigItem
  - remove-model: DeploymentExtensionDefinition
  - remove-model: DeploymentParameter
  - remove-model: ExtensionConfigPropertyType
  - remove-model: KeyVaultParameterReference
  - remove-model: ResourceReference
  - remove-model: BasicDependency
  - remove-model: Dependency
  - remove-model: Deployment
  - remove-model: DeploymentDiagnosticsDefinition
  - remove-model: DeploymentExportResult
  - remove-model: DeploymentExtended
  - remove-model: DeploymentExtendedFilter
  - remove-model: DeploymentExternalInput
  - remove-model: DeploymentExternalInputDefinition
  - remove-model: DeploymentIdentity
  - remove-model: DeploymentListResult
  - remove-model: DeploymentOperation
  - remove-model: DeploymentOperationProperties
  - remove-model: DeploymentOperationsListResult
  - remove-model: DeploymentProperties
  - remove-model: DeploymentPropertiesExtended
  - remove-model: DeploymentValidateResult
  - remove-model: DeploymentWhatIf
  - remove-model: DeploymentWhatIfProperties
  - remove-model: DeploymentWhatIfSettings
  - remove-model: ExpressionEvaluationOptions
  - remove-model: OnErrorDeployment
  - remove-model: OnErrorDeploymentExtended
  - remove-model: ParametersLink
  - remove-model: ScopedDeployment
  - remove-model: ScopedDeploymentWhatIf
  - remove-model: StatusMessage
  - remove-model: TargetResource
  - remove-model: TemplateHashResult
  - remove-model: TemplateLink
  - remove-model: WhatIfChange
  - remove-model: WhatIfOperationProperties
  - remove-model: WhatIfOperationResult
  - remove-model: WhatIfPropertyChange
  - remove-model: DebugSetting
  - remove-model: HttpMessage
  - remove-operation: Deployments_DeleteAtTenantScope
  - remove-operation: Deployments_CheckExistenceAtTenantScope
  - remove-operation: Deployments_CreateOrUpdateAtTenantScope
  - remove-operation: Deployments_GetAtTenantScope
  - remove-operation: Deployments_CancelAtTenantScope
  - remove-operation: Deployments_ValidateAtTenantScope
  - remove-operation: Deployments_ExportTemplateAtTenantScope
  - remove-operation: Deployments_ListAtTenantScope
  - remove-operation: Deployments_DeleteAtManagementGroupScope
  - remove-operation: Deployments_CheckExistenceAtManagementGroupScope
  - remove-operation: Deployments_CreateOrUpdateAtManagementGroupScope
  - remove-operation: Deployments_GetAtManagementGroupScope
  - remove-operation: Deployments_CancelAtManagementGroupScope
  - remove-operation: Deployments_ValidateAtManagementGroupScope
  - remove-operation: Deployments_ExportTemplateAtManagementGroupScope
  - remove-operation: Deployments_ListAtManagementGroupScope
  - remove-operation: Deployments_DeleteAtSubscriptionScope
  - remove-operation: Deployments_CheckExistenceAtSubscriptionScope
  - remove-operation: Deployments_CreateOrUpdateAtSubscriptionScope
  - remove-operation: Deployments_GetAtSubscriptionScope
  - remove-operation: Deployments_CancelAtSubscriptionScope
  - remove-operation: Deployments_ValidateAtSubscriptionScope
  - remove-operation: Deployments_ExportTemplateAtSubscriptionScope
  - remove-operation: Deployments_ListAtSubscriptionScope
  - remove-operation: Deployments_Delete
  - remove-operation: Deployments_CheckExistence
  - remove-operation: Deployments_CreateOrUpdate
  - remove-operation: Deployments_Get
  - remove-operation: Deployments_Cancel
  - remove-operation: Deployments_Validate
  - remove-operation: Deployments_ExportTemplate
  - remove-operation: Deployments_ListByResourceGroup
  - remove-operation: DeploymentOperations_GetAtTenantScope
  - remove-operation: DeploymentOperations_ListAtTenantScope
  - remove-operation: DeploymentOperations_GetAtManagementGroupScope
  - remove-operation: DeploymentOperations_ListAtManagementGroupScope
  - remove-operation: DeploymentOperations_GetAtSubscriptionScope
  - remove-operation: DeploymentOperations_ListAtSubscriptionScope
  - remove-operation: DeploymentOperations_Get
  - remove-operation: DeploymentOperations_List
  - remove-operation: Operations_List

  - from: deploymentScripts.json
    where: $.definitions.ManagedServiceIdentity.properties.type['x-ms-enum']
    transform: >
      $.name = 'ArmDeploymentScriptManagedIdentityType'
  - from: deploymentScripts.json
    where: $.definitions
    transform: >
      $.ManagedServiceIdentity['x-ms-client-name'] = 'ArmDeploymentScriptManagedIdentity';
      $.AzureResourceBase['x-ms-client-name'] = 'ArmDeploymentScriptResourceBase';
      $.DeploymentScriptPropertiesBase['x-ms-client-name'] = 'ArmDeploymentScriptPropertiesBase';
      $.DeploymentScriptsError['x-ms-client-name'] = 'ArmDeploymentScriptsError';
      $.DeploymentScript['x-ms-client-name'] = 'ArmDeploymentScript';
      $.DeploymentScriptListResult['x-ms-client-name'] = 'ArmDeploymentScriptListResult';
      $.DeploymentScriptPropertiesBase.properties.cleanupPreference['x-ms-enum'].name = 'scriptCleanupOptions';
      $.EnvironmentVariable['x-ms-client-name'] = 'ScriptEnvironmentVariable';
      $.StorageAccountConfiguration['x-ms-client-name'] = 'ScriptStorageConfiguration';

  - from: dataBoundaries.json
    where: $.definitions
    transform: >
      $.DataBoundaryProperties.properties.provisioningState['x-ms-enum'].name = 'DataBoundaryProvisioningState';
  - from: dataBoundaries.json
    where: $.paths..parameters[?(@.name === 'default')]
    transform: >
      $['x-ms-client-name'] = 'name';
  - from: deploymentScripts.json
    where: $.definitions.DeploymentScriptPropertiesBase.properties.outputs
    transform: >
      $.additionalProperties = undefined
```

### Tag: package-resources-2025-04

These settings apply only when `--tag=package-resources-2025-04` is specified on the command line.


```yaml $(tag) == 'package-resources-2025-04'
input-file:
    # Managed applications and template specs are preserved in Custom/Legacy/Resources.
    - https://github.com/Azure/azure-rest-api-specs/blob/778b6f8c84f4d62e66f054e3876acff30e5bd4f9/specification/resources/resource-manager/Microsoft.Resources/stable/2023-08-01/deploymentScripts.json
    - https://github.com/Azure/azure-rest-api-specs/blob/778b6f8c84f4d62e66f054e3876acff30e5bd4f9/specification/resources/resource-manager/Microsoft.Resources/stable/2025-04-01/resources.json
    - https://github.com/Azure/azure-rest-api-specs/blob/778b6f8c84f4d62e66f054e3876acff30e5bd4f9/specification/resources/resource-manager/Microsoft.Resources/stable/2024-08-01/dataBoundaries.json
```
