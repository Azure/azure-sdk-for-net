# Release History

## 1.12.0-beta.1 (2026-12-24)

### Features Added

- Updated the AKS API version to `2026-10-02-preview`.
- Added disconnect-tolerance settings for FlexNode agent pools and machines.
- Added upgrade gating for clusters and agent pools, and component versions grouped by Kubernetes release in agent pool upgrade profiles.
- Added upgrade insight generation and queries, including impacted-resource references.
- Added machine create/update, deletion, and bootstrap-data operations, with machine zones and hardware, operating system, and Kubernetes settings.
- Added application load balancing, Quick Attach Detach, and autoscaling for managed add-ons.
- Added linked maintenance windows, identity bindings, JWT authenticators, and regional node-image and VM SKU discovery.

### Other Changes

Beta migration notes: these changes affect callers upgrading from `1.11.0-beta.1`, not the `1.11.0` stable release:

- `BootstrapKubeletConfig.CaCertData` is now `CACertificateData`. The model factory parameter changed from `caCertData` to `caCertificateData`.
- On `AgentPoolUpgradeSettings` and `ClusterUpgradeSettings`, use `IsUpgradeGatingEnabled` instead of `IsEnabled`. The model factory parameter changed from `isEnabled` to `isUpgradeGatingEnabled`.
- On `ContainerServiceManagedClusterResource`, use `GenerateUpgradeInsights` and `GenerateUpgradeInsightsAsync` instead of `Generate` and `GenerateAsync`.
- `ManagedClusterLoadBalancerLabelSelector` and `ManagedClusterLoadBalancerLabelSelectorRequirement` are now `ManagedClusterLabelSelector` and `ManagedClusterLabelSelectorRequirement`.
- `ContainerServiceVmSku.Locations` and `ContainerServiceVmSkuRestrictionInfo.Locations` now return `IReadOnlyList<AzureLocation>` instead of `IReadOnlyList<string>`. Use `AzureLocation.Name` for the region name.
- `SoftEvictionThreshold` and `SoftEvictionGracePeriod` are now `KubeletSoftEvictionThreshold` and `KubeletSoftEvictionGracePeriod`. The property names on `KubeletConfig` are unchanged.
- Upgrade-insight impacted-resource models use the `UpgradeInsightImpactedResourceReference`, `UpgradeInsightArmImpactedResourceReference`, and `UpgradeInsightKubernetesImpactedResourceReference` names.
- `KubeletReservedResources.MemoryMB` is now `MemoryInMebibytes`, with factory parameter `memoryInMebibytes`; its `memoryMB` JSON field is unchanged.
- `ManagedClusterIdentityBindingData.ManagedBy` uses `ResourceIdentifier`. The JWT issuer URL and bootstrap ARM endpoint use `Uri`.
- Subscription discovery methods are named `GetContainerServiceVmSkus` and `GetContainerServiceNodeImageVersions`, including their async counterparts. Maintenance-window tags updates use the `containerServiceTagsObject` body parameter.
- Use `TransitEncryptionType.Mtls` for the `mTLS` wire value.

## 1.11.0 (2026-12-22)

### Features Added

- Upgraded api-version to 2026-10-01.
- Added control-plane scaling configuration with `ManagedClusterControlPlaneScalingSize` values `H2`, `H4`, `H8`, and `Disabled`.
- Added `ContainerServiceOSSku.Ubuntu2604`.

### Breaking Changes

- `ArmClient.GetManagedClusterUpgradeProfileResource` and `ArmClient.GetAgentPoolUpgradeProfileResource` now throw `ArgumentException` when an upgrade-profile resource ID has a singleton name other than `default` (compared case-insensitively). This validation is by design: these resources always send requests to `/upgradeProfiles/default`; previously, a different name such as `latest` was accepted but did not change the request target. Use the corresponding resource type's `CreateResourceIdentifier` method to construct a matching ID.

### Other Changes

- Preview-only APIs introduced in `1.11.0-beta.1` are not included in this stable release targeting API version `2026-10-01`.

## 1.11.0-beta.1 (2026-11-18)

### Features Added

- Upgraded api-version to 2026-09-02-preview.

## 1.10.0 (2026-11-17)

### Features Added

- Upgraded api-version to 2026-09-01.
- Added pagination support for listing private link resources and private endpoint connections.

## 1.10.0-beta.1 (2026-10-22)

### Features Added

- Upgraded api-version to 2026-08-02-preview.

## 1.9.0 (2026-10-19)

### Features Added

- Upgraded api-version to 2026-08-01.
- Added NVIDIA GPU management settings to agent pool GPU profiles.

## 1.8.0 (2026-10-08)

### Features Added

- Upgraded api-version to 2026-07-01.

## 1.8.0-beta.1 (2026-09-02)

### Features Added

- Upgraded api-version to 2026-06-02-preview.

## 1.7.0 (2026-08-27)

### Features Added

- Upgraded api-version to 2026-06-01.

## 1.7.0-beta.1 (2026-07-30)

### Features Added

- Upgraded api-version to 2026-05-02-preview.

## 1.6.0 (2026-07-26)

### Features Added

- Upgraded api-version to 2026-05-01.

## 1.6.0-beta.1 (2026-06-17)

### Features Added

- Upgraded api-version to 2026-04-02-preview.

## 1.5.0 (2026-06-05)

### Features Added

- Upgraded api-version to 2026-04-01.

## 1.5.0-beta.1 (2026-04-03)

### Features Added

- Upgraded api-version to 2026-01-02-preview.

## 1.4.0 (2026-03-27)

### Features Added

- Upgraded api-version to 2026-01-01.

### Other Changes

- Upgraded dependent Azure.Core to 1.51.1
- Upgraded dependent Azure.ResourceManager to 1.14.0

## 1.4.0-beta.1 (2026-03-12)

### Features Added

- Upgraded api-version to 2026-01-02-preview.

### Other Changes

- Upgraded dependent Azure.Core to 1.51.1
- Upgraded dependent Azure.ResourceManager to 1.14.0

## 1.3.1 (2026-02-28)

### Other Changes

- Removed `mgmt-debug` flag that was accidentally left in the released library, which added unnecessary `Serialized Name:` comments to XML doc comments.

## 1.3.0 (2025-12-18)

### Features Added

- Upgraded api-version tag from 'package-2023-10' to 'package-2025-10'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/18609d68cf243ee3ce35d7c005ff3c7dd2cd9477/specification/containerservice/resource-manager/Microsoft.ContainerService/aks/readme.md.

### Other Changes

- Upgraded dependent Azure.Core from 1.47.1 to 1.50.0

## 1.2.5 (2025-07-28)

### Features Added

- Make `Azure.ResourceManager.ContainerService` AOT-compatible.

## 1.2.4 (2025-06-24)

### Bugs Fixed

- Removed `[EditorBrowsable]` and `[Obsolete]` attributes on some properties that are incorrectly hidden/deprecated in previous versions.

## 1.2.3 (2025-03-05)

### Features Added

- Exposed `JsonModelWriteCore` for model serialization procedure.

## 1.2.2 (2024-06-17)

### Bugs Fixed

- Fixed issue https://github.com/Azure/azure-sdk-for-net/issues/44501.

## 1.2.1 (2024-04-29)

### Features Added

- Enabled the new model serialization by using the System.ClientModel, refer this [document](https://aka.ms/azsdk/net/mrw) for more details.
- Add `ArmOperation.Rehydrate` and `ArmOperation.Rehydrate<T>` static methods to rehydrate a long-running operation.

## 1.2.0 (2024-01-12)

### Features Added

- Upgraded api-version tag from 'package-2022-09' to 'package-2023-10'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/8e674dd2a88ae73868c6fa7593a0ba4371e45991/specification/containerservice/resource-manager/Microsoft.ContainerService/aks/readme.md.
- Enabled the new model serialization by using the System.ClientModel, refer this [document](https://aka.ms/azsdk/net/mrw) for more details.

## 1.2.0-beta.3 (2023-11-27)

### Features Added

- Enabled mocking for extension methods, refer this [document](https://aka.ms/azsdk/net/mocking) for more details.

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to 1.9.0.

## 1.2.0-beta.2 (2023-05-29)

### Features Added

- Enabled the model factory feature for model mocking, more information can be found [here](https://azure.github.io/azure-sdk/dotnet_introduction.html#dotnet-mocking-factory-builder).

### Other Changes

- Upgraded dependent Azure.Core to 1.32.0.
- Upgraded dependent Azure.ResourceManager to 1.6.0.

## 1.2.0-beta.1 (2023-02-21)

### Features Added

- Added support for fleet resources.
- Added support for managed cluster snapshot, trusted access role binding.

### Other Changes

- Upgraded managed clusters API version to `2022-11-02-preview`.
- Upgraded dependent `Azure.Core` to `1.28.0`.
- Upgraded dependent `Azure.ResourceManager` to `1.4.0`.

## 1.1.0 (2022-12-14)

### Other Changes

- Upgraded API version to 2022-09-01.
- Upgraded dependent `Azure.Core` to 1.26.0.
- Upgraded dependent `Azure.ResourceManager` to 1.3.2.

## 1.0.0 (2022-09-26)

This release is the first stable release of the Container Service Management library.

### Breaking Changes

- Changed the type of property `ClientId` in `ManagedClusterServicePrincipalProfile` from `Guid` to `string`.

### Bugs Fixed

- Fixed the interim API version issue in the LRO.

### Other Changes

- Upgraded dependent Azure.ResourceManager to 1.3.1.
- Optimized the implementation of methods related to tag operations.

## 1.0.0-beta.2 (2022-08-29)

### Breaking Changes

Polishing since last public beta release:
- Prepended `CognitiveServices` prefix to all single / simple model names.
- Corrected the format of all `Guid` type properties / parameters.
- Corrected the format of all `ResourceIdentifier` type properties / parameters.
- Corrected the format of all `ResourceType` type properties / parameters.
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

The package name has been changed from `Microsoft.Azure.Management.ContainerServicer` to `Azure.ResourceManager.ContainerServicer`.

### General New Features

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
