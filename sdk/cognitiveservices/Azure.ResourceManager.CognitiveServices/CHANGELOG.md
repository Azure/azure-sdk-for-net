# Release History

## 1.8.0-beta.2 (2026-12-16)

### Other Changes

- Changed `Exists` and `ExistsAsync` on `CognitiveServicesAccountCostControlCollection` and `CognitiveServicesProjectCostControlCollection` to use HEAD instead of GET.
- Updated `CostControlPatch` and cost-control `Update` documentation to clarify that omitting `properties` returns HTTP 400 and that `null` or empty `properties` resets optional settings while preserving required budget properties.

## 1.8.0-beta.1 (2026-11-25)

### Features Added

- Upgraded API version to `2026-11-15-preview`.
- Added management of attached AKS clusters through `CognitiveServicesAccountResource.GetAttachedAksClusters`, `AttachedAksClusterResource`, and related status and configuration models.
- Added `CognitiveServicesProjectCostControlResource` for project-level cost controls and budget settings for cost or token usage, filters, grouping, notifications, and enforcement actions.
- Added `CognitiveServicesProjectProperties.ToolControls` to configure the default tool access policy and explicitly allowed tools.
- Added RAI ACS intervention points for agent startup and shutdown and before and after model calls, along with new policy targets.
- Added `CognitiveServicesManagedComputeUsage.ScopeId`.
- Added `ArcDeploymentModel.AssetId` and read-only `Version`, and a `force` option for deleting an Arc deployment when its extension is disconnected.

### Breaking Changes

- Changed `TargetClusterId` from `string` to `ResourceIdentifier` in the preview compute and workbench models `ContainerInstanceComputeProperties`, `CognitiveServicesWorkbenchProperties`, and `CognitiveServicesWorkbenchPatchProperties`, including their constructors and model-factory parameters.

### Bugs Fixed

- Aligned new AKS attachment status properties, Foundry agent hosting models, project tool-control models, workbench models, and the AKS attachment deletion disposition with .NET naming conventions.
- Preserved partial positional model-factory calls supported in `1.7.0` for deployment properties and RAI policy properties.

## 1.7.0 (2026-11-13)

### Features Added

- Upgraded API version to 2026-11-01.
- Added `CognitiveServicesAccountProperties.TrustedCertificateSources` to trust private CA certificate bundles stored in Azure Key Vault.
- Added RAI policy egress configuration through `RaiPolicyProperties.EgressPolicy`.
- Added `GetCognitiveServicesManagedComputeCapacities` to list managed compute capacity for a subscription, with `deploymentId` typed as `Azure.Core.ResourceIdentifier` and `location` typed as `Azure.Core.AzureLocation?` for both synchronous and asynchronous calls.
- Added the extensible `CognitiveServicesManagedComputeCapacityOfferScope` type for `CognitiveServicesManagedComputeCapacityProperties.OfferScope`, with known values `Global` and `DataZone` and support for unknown values.
- Added `CognitiveServicesAccountDeploymentProperties.ContextCacheContainerId` typed as `Azure.Core.ResourceIdentifier`, `CognitiveServicesAccountProperties.IsA365LoggingEnabled`, and `ServiceAccountUsage.Id` and `Type`.

### Breaking Changes

- Compared to `1.6.0`, the `ArmCognitiveServicesModelFactory.CognitiveServicesAccountProperties` compatibility overload accepting `aiFoundryNetworkInjection` now requires all arguments to avoid ambiguity with other overloads.

### Bugs Fixed

- Preserved optional parameters on 13 `ArmCognitiveServicesModelFactory` compatibility overloads so parameterless and partial named-argument calls supported in `1.6.0` continue to work.

## 1.7.0-beta.1 (2026-10-26)

### Features Added

- Upgraded api-version to 2026-09-15-preview.

### Breaking Changes

- Compared to `1.6.0-beta.4`, renamed `CapabilitySettings` to `CognitiveServicesAgentCapabilitySettings`, including references in account/project properties and model-factory methods.
- Compared to `1.6.0-beta.4`, changed `CognitiveServicesClusterComputeProperties.SubnetArmId` from `string` to `Azure.Core.ResourceIdentifier`.
- Compared to `1.6.0-beta.4`, changed `CognitiveServicesManagedComputeDeploymentInfo.DeploymentId` and `ProjectId` from `string` to `Azure.Core.ResourceIdentifier`.

## 1.6.0 (2026-09-10)

### Features Added

- Upgraded API version to 2026-07-01.

### Other Changes

- Upgraded dependent Azure.Core to 1.62.0.

## 1.6.0-beta.4 (2026-08-31)

### Features Added

- Upgraded api-version to 2026-07-15-preview.

### Breaking Changes

- Compared to `1.6.0-beta.3`, moved `CognitiveServicesComputeData.Location` to `CognitiveServicesComputeProperties.Location`. The `CognitiveServicesClusterComputeProperties` and `ContainerInstanceComputeProperties` constructors now require an `AzureLocation`.
- Compared to `1.6.0-beta.3`, removed the `vmPriority` parameter from the `CognitiveServicesComputePool` constructor and made the `VmPriority` property optional.
- Compared to `1.6.0-beta.3`, replaced `CognitiveServicesVmPriority.LowPriority` with `CognitiveServicesVmPriority.Spot` to match the service contract.

## 1.6.0-beta.3 (2026-07-07)

### Features Added

- Upgraded api-version to 2026-05-15-preview.

## 1.6.0-beta.2 (2026-06-12)

### Features Added

- Upgraded api-version to 2026-03-15-preview.

## 1.6.0-beta.1 (2026-04-17)

### Features Added

- Upgraded api-version to 2026-01-15-preview.

### Other Changes

- Upgraded dependent Azure.Core to 1.53.0.
- Upgraded dependent Azure.ResourceManager to 1.14.0.

## 1.5.2 (2025-11-11)

### Breaking Changes

- `CognitiveServicesAccountProperties.NetworkInjections` is now a list of `AINetworkInjection` instead of a single `AINetworkInjection` instance.

### Bugs Fixed

- Fixed mismatched property type for `CognitiveServicesAccountProperties.NetworkInjections`.  

## 1.5.1 (2025-07-28)

### Features Added

- Make `Azure.ResourceManager.CognitiveServices` AOT-compatible.

## 1.5.0 (2025-06-15)

### Other Changes

- Modified naming of Project, Connection, and CapabilityHost methods to use plural form
- Modified parameter names in Project, Connection, and CapabilityHost methods to use name of object being managed instead of "body"

## 1.5.0-beta.1 (2025-05-30)

### Features Added

- Added resource management based on the 2025-04-01-preview Management API:
  - Cognitive Services Account Connections
  - Cognitive Services Account Projects
  - Cognitive Services Account Capability Hosts
  - Cognitive Services Project Connections
  - Cognitive Services Project Capability Hosts

## 1.4.0 (2024-11-19)

### Features Added

- Upgraded api-version tag from 'package-2023-05' to 'package-2024-10'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/399cbac2de1bc0acbed4c9a0a864a9c84da3692e/specification/cognitiveservices/resource-manager/readme.md.

## 1.3.4 (2024-10-23)

### Features Added

- Exposed `JsonModelWriteCore` for model serialization procedure.

## 1.3.3 (2024-05-07)

### Features Added

- Added `ArmOperation.Rehydrate` and `ArmOperation.Rehydrate<T>` static methods to rehydrate a long-running operation.

### Bugs Fixed

- Fixed bicep serialization of flattened properties.

## 1.3.2 (2024-03-23)

### Features Added

- Enabled the new model serialization by using the System.ClientModel, refer this [document](https://aka.ms/azsdk/net/mrw) for more details.
- Added experimental Bicep serialization.

## 1.3.1 (2023-11-27)

### Features Added

- Enabled mocking for extension methods, refer this [document](https://aka.ms/azsdk/net/mocking) for more details.

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to 1.9.0.

## 1.3.0 (2023-06-26)

### Other Changes

- Upgraded API version to `2023-05-01`.
- Added API to list models for a subscription in a region.
- Added API to list usages for a subscription in a region.

## 1.3.0-beta.1 (2023-05-29)

### Features Added

- Enabled the model factory feature for model mocking, more information can be found [here](https://azure.github.io/azure-sdk/dotnet_introduction.html#dotnet-mocking-factory-builder).

### Bugs Fixed

- Reverted the flattening of `KeyVaultProperties` in `ServiceAccountEncryptionProperties` as service side does not support passing empty object for this property.

### Other Changes

- Upgraded dependent Azure.Core to 1.32.0.
- Upgraded dependent Azure.ResourceManager to 1.6.0.

## 1.2.1 (2023-02-20)

### Other Changes

- Upgraded dependent `Azure.Core` to `1.28.0`.
- Upgraded dependent `Azure.ResourceManager` to `1.4.0`.

## 1.2.0 (2023-01-30)

### Features Added

- Added `CognitiveServicesCommitmentPlanResource` and `CommitmentPlanAccountAssociationResource`.

### Other Changes

- Upgraded API version to `2022-12-01`.

## 1.1.0 (2022-11-02)

### Other Changes

- Upgraded API version to 2022-10-01

## 1.0.0 (2022-08-29)

This release is the first stable release of the Cognitive Services Management client library.

### Breaking Changes

Polishing since last public beta release:
- Prepended `CognitiveServices` prefix to all single / simple model names.
- Corrected the format of all `Guid` type properties / parameters.
- Corrected the format of all `ResourceIdentifier` type properties / parameters.
- Corrected the format of all `ResouceType` type properties / parameters.
- Corrected the format of all `ETag` type properties / parameters.
- Corrected the format of all `AzureLocation` type properties / parameters.
- Corrected the format of all binary type properties / parameters.
- Corrected all acronyms that not follow [.Net Naming Guidelines](https://learn.microsoft.com/dotnet/standard/design-guidelines/naming-guidelines).
- Corrected enumeration name by following [Naming Enumerations Rule](https://learn.microsoft.com/dotnet/standard/design-guidelines/names-of-classes-structs-and-interfaces#naming-enumerations).
- Corrected the suffix of `DateTimeOffset` properties / parameters.
- Corrected the name of interval / duration properties / parameters that end with units.
- Optimized the name of some models and functions.

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to 1.3.0

## 1.0.0-beta.1 (2022-07-12)

### Breaking Changes

New design of track 2 initial commit.

### Package Name

The package name has been changed from `Microsoft.Azure.Management.CognitiveServices` to `Azure.ResourceManager.CognitiveServices`.

### General New Features

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
