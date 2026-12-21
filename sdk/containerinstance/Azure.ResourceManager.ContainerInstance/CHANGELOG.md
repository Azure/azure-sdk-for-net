# Release History

## 1.5.0-beta.1 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.4.1 (2026-12-12)

### Bugs Fixed

- Fixed JSON wire serialization of `ContainerInstanceAzureFileVolume.UserAssignedIdentityClientId` to use `"userManagedIdentityClientId"` per the `2026-07-01` API specification while keeping the `UserAssignedIdentityClientId` public property name backward-compatible.
- Preserved the 1.4.0 optional parameter default values on the `[EditorBrowsable(EditorBrowsableState.Never)]` `ArmContainerInstanceModelFactory` compatibility overloads (`ContainerGroupData`, `ContainerGroupProfileData`, `NGroupData`, and `NGroupPatch`), and fixed the `ContainerGroupData` compatibility overload to forward `containerGroupProvisioningState` to `ProvisioningState`.
- Fixed `ArmContainerInstanceModelFactory.ContainerGroupData` (including the `[EditorBrowsable(EditorBrowsableState.Never)]` `osType` overload), `ContainerInstanceContainer`, and `InitContainerDefinitionContent` to populate every supplied value; several arguments were previously ignored.
- Fixed `SetTags` and `SetTagsAsync` on `ContainerGroupResource`, `NGroupResource`, `ContainerGroupProfileResource`, and `ContainerGroupSandboxResource` to replace tags with a single PUT instead of deleting the tag resource first.
- Fixed subscription-scope `GetContainerGroups`, `GetNGroups`, `GetContainerGroupProfiles`, and `GetContainerGroupSandboxes` operations to honor `ArmClientOptions.SetApiVersion` overrides instead of always sending `2026-07-01`.
- Fixed async paging to honor cancellation tokens passed via `WithCancellation` and updated `AsPages` to accept relative continuation tokens.

## 1.4.0 (2026-09-04)

### Features Added

- Upgraded API version to `2026-07-01`.

### Other Changes

- Upgraded dependent Azure.Core to 1.61.0.

## 1.3.1 (2026-06-03)

### Other Changes

- Upgraded dependent Azure.Core to 1.57.0.
- Upgraded dependent Azure.ResourceManager to 1.14.0.

## 1.3.0 (2025-09-29)

### Features Added

- Release stable version for our service based on our latest beta version.

## 1.3.0-beta.4 (2025-09-16)

### Bugs Fixed

- Added missing ContainerGroup properties: ConfigMap, ContainerGroupProfile, StandbyPoolProfile, and IsCreatedFromStandbyPool.
- Corrected required flag on properties in Container and ContainerGroup models.
- Fixed the response handling for ContainerGroupProfile DELETE operation.
- Aligned requiredness of ContainerGroupProfile properties and normalized the Revision property format with the existing codebase.

## 1.3.0-beta.3 (2025-08-11)

### Features Added

- Make `Azure.ResourceManager.ContainerInstance` AOT-compatible

## 1.3.0-beta.2 (2025-06-13)

### Features Added

- Upgraded api-version tag from 'package-preview-2024-05' to 'package-preview-2024-11'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/ff8bf88e72989f38431cecc8a2c2a7d6cff59d17/specification/containerinstance/resource-manager/readme.md.

## 1.3.0-beta.1 (2024-10-24)

### Features Added

- Upgraded api-version tag from 'package-2023-05' to 'package-preview-2024-05'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/10b3107f2eafcd428a208ec5858f3ca9261b1123/specification/containerinstance/resource-manager/readme.md.
- Exposed `JsonModelWriteCore` for model serialization procedure.

### Other Changes

- Upgraded Azure.Core from 1.39.0 to 1.44.1
- Upgraded Azure.ResourceManager from 1.11.1 to 1.13.0

## 1.2.1 (2024-04-29)

### Features Added

- Enabled the new model serialization by using the System.ClientModel, refer this [document](https://aka.ms/azsdk/net/mrw) for more details.
- Add `ArmOperation.Rehydrate` and `ArmOperation.Rehydrate<T>` static methods to rehydrate a long-running operation.

## 1.2.0 (2023-11-27)

### Features Added

- Enabled mocking for extension methods, refer this [document](https://aka.ms/azsdk/net/mocking) for more details.

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to 1.9.0.

## 1.2.0-beta.1 (2023-05-29)

### Features Added

- Enabled the model factory feature for model mocking, more information can be found [here](https://azure.github.io/azure-sdk/dotnet_introduction.html#dotnet-mocking-factory-builder).

### Other Changes

- Upgraded dependent Azure.Core to 1.32.0.
- Upgraded dependent Azure.ResourceManager to 1.6.0.

## 1.1.0 (2023-05-04)

### Other Changes

- Stable release of 1.1.0-beta.4

## 1.1.0-beta.4 (2023-05-01)

This release adds Container Security Context property for Containers with Confidential ContainerGroupSku

### Features Added

- Added Container Security Context for containers with Confidential ContainerGroupSku

## 1.1.0-beta.3 (2023-02-16)

### Other Changes

- Upgraded dependent `Azure.Core` to `1.28.0`.
- Upgraded dependent `Azure.ResourceManager` to `1.4.0`.

## 1.1.0-beta.2 (2023-02-01)

### Other Changes

- Added backward compatibility for the change of `DnsNameLabelReusePolicy` property replaced by `AutoGeneratedDnsNameLabelScope` in `ContainerGroupIPAddress`.

## 1.1.0-beta.1 (2023-01-26)

This release is a preview release for ContainerGroup Priority property and Confidential Containers.

### Features Added

- Added Priority property to ContainerGroup properties to support the public preview of Spot Containers on ACI.
- Added ConfidentialComputeProperties.CcePolicy and Confidential ContainerGroupSku to support the public preview of Confidential containers on ACI with custom confidential computing enforcement policies.

### Breaking Changes

- Added Priority property to ContainerGroup properties
- Added ConfidentialComputeProperties.CcePolicy and Confidential ContainerGroupSku

### Other Changes

- Updated ContainerGroupIPAddress to use AutoGeneratedDnsNameLabelScope in place of DnsNameLabelReusePolicy as DnsNameLabelReusePolicy is deprecated.

## 1.0.1 (2023-01-11)

### Bugs Fixed

- Allowed to construct `ContainerGroupImageRegistryCredential` only with Server as Username should not be required when Identity is present.

## 1.0.0 (2022-08-29)

This release is the first stable release of the Container Instance Management client library.

### Breaking Changes

Polishing since last public beta release:
- Prepended `ContainerInstance` prefix to all single / simple model names.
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

The package name has been changed from `Microsoft.Azure.Management.ContainerInstance` to `Azure.ResourceManager.ContainerInstance`.

### General New Features

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
