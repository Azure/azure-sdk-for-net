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
  ArmDeploymentPropertiesExtended.outputResources: OutputResourceDetails
  ArmDeploymentPropertiesExtended.validatedResources: ValidatedResourceDetails
  ResourceReference: ArmResourceReference
  DeploymentExtensionDefinition: ArmDeploymentExtensionDefinition
  DeploymentExtensionConfigItem: ArmDeploymentExtensionConfigItem
  DeploymentExternalInput: ArmDeploymentExternalInput
  DeploymentExternalInputDefinition: ArmDeploymentExternalInputDefinition
  ContainerConfiguration: ScriptContainerConfiguration
  ContainerGroupSubnetId: ScriptContainerGroupSubnet

patch-initializer-customization:
  ArmDeploymentContent:
    Properties: 'new ArmDeploymentProperties(current.Properties.Mode.HasValue ? current.Properties.Mode.Value : ArmDeploymentMode.Incremental)'

request-path-to-parent:
  # setting these to the same parent will automatically merge these operations
  /providers/Microsoft.Resources/deployments/{deploymentName}/whatIf: /{scope}/providers/Microsoft.Resources/deployments/{deploymentName}
  /subscriptions/{subscriptionId}/providers/Microsoft.Resources/deployments/{deploymentName}/whatIf: /{scope}/providers/Microsoft.Resources/deployments/{deploymentName}
  /providers/Microsoft.Management/managementGroups/{groupId}/providers/Microsoft.Resources/deployments/{deploymentName}/whatIf: /{scope}/providers/Microsoft.Resources/deployments/{deploymentName}
  /subscriptions/{subscriptionId}/resourcegroups/{resourceGroupName}/providers/Microsoft.Resources/deployments/{deploymentName}/whatIf: /{scope}/providers/Microsoft.Resources/deployments/{deploymentName}
  /subscriptions/{subscriptionId}/resourcegroups/{resourceGroupName}/providers/Microsoft.Resources/deploymentScripts/{scriptName}/logs: /subscriptions/{subscriptionId}/resourcegroups/{resourceGroupName}/providers/Microsoft.Resources/deploymentScripts/{scriptName}
request-path-to-scope-resource-types:
  /{scope}/providers/Microsoft.Resources/deployments/{deploymentName}:
    - subscriptions
    - resourceGroups
    - managementGroups
    - tenant
  /{scope}/providers/Microsoft.Resources/deployments:
    - subscriptions
    - resourceGroups
    - managementGroups
    - tenant
override-operation-name:
  DeploymentOperations_ListAtScope: GetDeploymentOperations
  DeploymentOperations_GetAtScope: GetDeploymentOperation
  Deployments_CancelAtScope: Cancel
  Deployments_ValidateAtScope: Validate
  Deployments_ExportTemplateAtScope: ExportTemplate
  Deployments_WhatIf: WhatIf
  Deployments_WhatIfAtManagementGroupScope: WhatIf
  Deployments_WhatIfAtSubscriptionScope: WhatIf
  Deployments_WhatIfAtTenantScope: WhatIf
  Deployments_CheckExistenceAtScope: CheckExistence
  Deployments_CalculateTemplateHash: CalculateDeploymentTemplateHash
operation-groups-to-omit:
   Providers;ProviderResourceTypes;Resources;ResourceGroups;Tags;Subscriptions;Tenants

format-by-name-rules:
  'tenantId': 'uuid'
  'etag': 'etag'
  'location': 'azure-location'
  '*Uri': 'Uri'
  '*Uris': 'Uri'

keep-plural-enums:
  - ScriptCleanupOptions

acronym-mapping:
  CPU: Cpu
  CPUs: Cpus
  Os: OS
  Ip: IP
  Ips: IPs
  ID: Id
  IDs: Ids
  VM: Vm
  VMs: Vms
  Vmos: VmOS
  VMScaleSet: VmScaleSet
  DNS: Dns
  VPN: Vpn
  NAT: Nat
  WAN: Wan
  Ipv4: IPv4
  Ipv6: IPv6
  Ipsec: IPsec
  SSO: Sso
  URI: Uri
  Urls: Uris

suppress-abstract-base-class:
  - ArmDeploymentScriptData

directive:
  - remove-operation: checkResourceName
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
  # Deployment Stacks APIs moved to Azure.ResourceManager.Resources.DeploymentStacks.
  - remove-operation: DeploymentStacks_ExportTemplateAtScope
  - remove-operation: DeploymentStacks_ValidateStackAtScope
  - remove-operation: DeploymentStacks_ListAtScope
  - remove-operation: DeploymentStacks_CreateOrUpdateAtScope
  - remove-operation: DeploymentStacks_GetAtScope
  - remove-operation: DeploymentStacks_DeleteAtScope
  - remove-model: ActionOnUnmanage
  - remove-model: DeploymentStack
  - remove-model: DeploymentStackListResult
  - remove-model: DeploymentStackProperties
  - remove-model: DeploymentStackTemplateDefinition
  - remove-model: DeploymentStackValidateProperties
  - remove-model: DeploymentStackValidateResult
  - remove-model: DeploymentStacksDebugSetting
  - remove-model: DeploymentStacksDeleteDetachEnum
  - remove-model: DeploymentStacksParametersLink
  - remove-model: DeploymentStacksTemplateLink
  - remove-model: DenySettings
  - remove-model: DenySettingsMode
  - remove-model: DenyStatusMode
  - remove-model: DeploymentExtensionConfig
  - remove-model: DeploymentExtensionConfigItem
  - remove-model: DeploymentExtensionDefinition
  - remove-model: DeploymentParameter
  - remove-model: ExtensionConfigPropertyType
  - remove-model: KeyVaultParameterReference
  - remove-model: ManagedResourceReference
  - remove-model: ResourceReference
  - remove-model: ResourceReferenceExtended
  - remove-model: ResourceStatusMode
  - remove-model: UnmanageActionManagementGroupMode
  - remove-model: UnmanageActionResourceGroupMode
  - remove-model: UnmanageActionResourceMode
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
  - remove-model: SystemData
  - remove-model: TargetResource
  - remove-model: TemplateHashResult
  - remove-model: TemplateLink
  - remove-model: WhatIfChange
  - remove-model: WhatIfOperationProperties
  - remove-model: WhatIfOperationResult
  - remove-model: WhatIfPropertyChange
  - remove-model: DebugSetting
  - remove-model: HttpMessage
  # Use AtScope methods to replace the following operations
  # Keep the get method at each scope so that generator can know the possible values of container's parent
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
  - remove-operation: DeploymentStacks_ExportTemplateAtSubscription
  - remove-operation: DeploymentStacks_ExportTemplateAtResourceGroup
  - remove-operation: DeploymentStacks_ExportTemplateAtManagementGroup
  - remove-operation: DeploymentStacks_ValidateStackAtResourceGroup
  - remove-operation: DeploymentStacks_ValidateStackAtSubscription
  - remove-operation: DeploymentStacks_ValidateStackAtManagementGroup
  - remove-operation: DeploymentStacks_ListAtResourceGroup
  - remove-operation: DeploymentStacks_ListAtSubscription
  - remove-operation: DeploymentStacks_ListAtManagementGroup
  - remove-operation: DeploymentStacks_CreateOrUpdateAtResourceGroup
  - remove-operation: DeploymentStacks_GetAtResourceGroup
  - remove-operation: DeploymentStacks_DeleteAtResourceGroup
  - remove-operation: DeploymentStacks_CreateOrUpdateAtSubscription
  - remove-operation: DeploymentStacks_GetAtSubscription
  - remove-operation: DeploymentStacks_DeleteAtSubscription
  - remove-operation: DeploymentStacks_CreateOrUpdateAtManagementGroup
  - remove-operation: DeploymentStacks_GetAtManagementGroup
  - remove-operation: DeploymentStacks_DeleteAtManagementGroup
  - remove-operation: Operations_List

  - rename-operation:
      from: ListOperations
      to: Operations_ListOps
  - from: resources.json
    where: $.definitions.DeploymentOperationProperties
    transform: >
      $.properties.statusMessage['x-nullable'] = true;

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

  - from: resources.json
    where: $.definitions
    transform: >
      $.DeploymentProperties.properties.mode['x-ms-enum'].name = 'ArmDeploymentMode';
      $.DeploymentPropertiesExtended.properties.mode['x-ms-enum'].name = 'ArmDeploymentMode';
      $.DeploymentExtended['x-ms-client-name'] = 'ArmDeployment';
      $.Deployment['x-ms-client-name'] = 'ArmDeploymentContent';
      $.DeploymentExportResult['x-ms-client-name'] = 'ArmDeploymentExportResult';
      $.DeploymentExtendedFilter['x-ms-client-name'] = 'ArmDeploymentExtendedFilter';
      $.DeploymentListResult['x-ms-client-name'] = 'ArmDeploymentListResult';
      $.DeploymentOperation['x-ms-client-name'] = 'ArmDeploymentOperation';
      $.DeploymentOperationProperties['x-ms-client-name'] = 'ArmDeploymentOperationProperties';
      $.DeploymentOperationProperties.properties.provisioningOperation['x-ms-enum'].name = 'ProvisioningOperationKind';
      $.DeploymentOperationsListResult['x-ms-client-name'] = 'ArmDeploymentOperationsListResult';
      $.DeploymentValidateResult['x-ms-client-name'] = 'ArmDeploymentValidateResult';
      $.DeploymentWhatIf['x-ms-client-name'] = 'ArmDeploymentWhatIfContent';
      $.DeploymentWhatIfSettings['x-ms-client-name'] = 'ArmDeploymentWhatIfSettings';
      $.DeploymentWhatIfProperties['x-ms-client-name'] = 'ArmDeploymentWhatIfProperties';
      $.DeploymentProperties['x-ms-client-name'] = 'ArmDeploymentProperties';
      $.DeploymentPropertiesExtended['x-ms-client-name'] = 'ArmDeploymentPropertiesExtended';
      $.Dependency['x-ms-client-name'] = 'ArmDependency';
      $.BasicDependency['x-ms-client-name'] = 'BasicArmDependency';
      $.Dependency.properties.resourceType['x-ms-format'] = 'resource-type';
      $.BasicDependency.properties.resourceType['x-ms-format'] = 'resource-type';
      $.TargetResource.properties.resourceType['x-ms-format'] = 'resource-type';
      $.DeploymentPropertiesExtended.properties.provisioningState['x-ms-enum'].name = 'ResourcesProvisioningState';
      $.DeploymentPropertiesExtended.properties.duration['format'] = 'duration';
      $.DeploymentPropertiesExtended.properties.onErrorDeployment['x-ms-client-name'] = 'ErrorDeployment';
      $.DeploymentOperationProperties.properties.duration['format'] = 'duration';
      $.ExpressionEvaluationOptions.properties.scope['x-ms-enum']['name'] = 'ExpressionEvaluationScope';
      $.OnErrorDeployment['x-ms-client-name'] = 'ErrorDeployment';
      $.OnErrorDeployment.properties.type['x-ms-enum'].name = 'ErrorDeploymentType';
      $.OnErrorDeploymentExtended['x-ms-client-name'] = 'ErrorDeploymentExtended';
      $.OnErrorDeploymentExtended.properties.type['x-ms-enum'].name = 'ErrorDeploymentType';
      $.ParametersLink['x-ms-client-name'] = 'ArmDeploymentParametersLink';
      $.TemplateLink['x-ms-client-name'] = 'ArmDeploymentTemplateLink';
      $.WhatIfChange.properties.changeType['x-ms-enum'].name = 'WhatIfChangeType';
      $.WhatIfPropertyChange.properties.propertyChangeType['x-ms-enum'].name = 'WhatIfPropertyChangeType';
      $.ResourceReference.properties.id["x-ms-format"] = "arm-id";
  - from: dataBoundaries.json
    where: $.definitions
    transform: >
      $.DataBoundaryProperties.properties.provisioningState['x-ms-enum'].name = 'DataBoundaryProvisioningState';
  - from: dataBoundaries.json
    where: $.paths..parameters[?(@.name === 'default')]
    transform: >
      $['x-ms-client-name'] = 'name';
  - from: resources.json
    where: $.paths['/providers/Microsoft.Resources/deployments/{deploymentName}/whatIf'].post.parameters[1].schema
    transform: $['$ref'] = '#/definitions/DeploymentWhatIf'
  - from: resources.json
    where: $.paths['/providers/Microsoft.Management/managementGroups/{groupId}/providers/Microsoft.Resources/deployments/{deploymentName}/whatIf'].post.parameters[2].schema
    transform: $['$ref'] = '#/definitions/DeploymentWhatIf'
  - from: resources.json
    where: $.definitions.DeploymentWhatIf.properties.location
    transform: $['description'] = 'The location to store the deployment data, only required at the tenant and management group scope.'
  - from: resources.json
    where: $.definitions.Alias
    transform:
      $['x-ms-client-name'] = 'ResourceTypeAlias';
  - from: resources.json
    where: $.definitions.AliasPath
    transform:
      $['x-ms-client-name'] = 'ResourceTypeAliasPath';
  - from: resources.json
    where: $.definitions.AliasPathMetadata.properties.attributes['x-ms-enum']
    transform:
      $['name'] = 'ResourceTypeAliasPathAttributes';
  - from: resources.json
    where: $.definitions.AliasPathMetadata
    transform:
      $['x-ms-client-name'] = 'ResourceTypeAliasPathMetadata';
  - from: resources.json
    where: $.definitions.AliasPathMetadata.properties.type['x-ms-enum']
    transform:
      $['name'] = 'ResourceTypeAliasPathTokenType';
  - from: resources.json
    where: $.definitions.AliasPattern
    transform:
      $['x-ms-client-name'] = 'ResourceTypeAliasPattern';
  - from: resources.json
    where: $.definitions.AliasPattern.properties.type['x-ms-enum']
    transform:
      $['name'] = 'ResourceTypeAliasPatternType';
  - from: resources.json
    where: $.definitions.Alias.properties.type['x-ms-enum']
    transform:
      $['name'] = 'ResourceTypeAliasType';
  - from: resources.json
    where: $.definitions.DeploymentProperties.properties.expressionEvaluationOptions
    transform: >
      $['x-ms-client-name'] = 'ExpressionEvaluation'
  - from: resources.json
    where: $.definitions.DeploymentProperties.properties.onErrorDeployment
    transform: >
      $['x-ms-client-name'] = 'ErrorDeployment'
  - from: deploymentScripts.json
    where: $.definitions.DeploymentScriptPropertiesBase.properties.outputs
    transform: >
      $.additionalProperties = undefined
  # Avoid breaking change
  - from: resources.json
    where: $.definitions.DeploymentProperties
    transform:
      delete $.properties.parameters.additionalProperties
  - from: resources.json
    where: $.paths['/providers/Microsoft.Resources/deployments/{deploymentName}/whatIf'].post
    transform: >
      $['x-ms-examples'] = {
        "Predict template changes at tenant scope": {
          "$ref": "./examples/PostDeploymentWhatIfOnTenant.json"
        }
      }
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
