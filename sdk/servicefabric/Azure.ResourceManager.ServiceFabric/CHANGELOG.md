# Release History

## 1.2.0-beta.5 (2026-12-16)

### Breaking Changes

- Removed the beta-only `ArmServiceFabricModelFactory` overloads `ServiceFabricApplicationData(..., ETag? eTag, ManagedServiceIdentity identity)`, the 14-parameter `ServiceFabricApplicationPatch`, and the 40-parameter `ServiceFabricClusterData` that ended in `maxUnusedVersionsToKeep, eTag`. Use the `1.1.0`-ordered signatures instead.

### Bugs Fixed

- Resolved `CS0121` overload ambiguity on `ArmServiceFabricModelFactory.ServiceFabricClusterData`, `ArmServiceFabricModelFactory.ServiceFabricApplicationData`, and `ArmServiceFabricModelFactory.ServiceFabricApplicationPatch` by consolidating to single visible GA `1.1.0`-ordered overloads with optional defaults, and fixed `ArmServiceFabricModelFactory.ServiceFabricApplicationPatch` to populate `ETag` from the `etag` parameter.
- Fixed `SetTags`/`SetTagsAsync` on `ServiceFabricClusterResource`, `ServiceFabricApplicationResource`, `ServiceFabricApplicationTypeResource`, `ServiceFabricApplicationTypeVersionResource`, and `ServiceFabricServiceResource` to replace tags in a single PUT instead of deleting and re-reading the tag resource.
- Fixed `SubscriptionResource.GetServiceFabricVmSizeResources(AzureLocation)` so it no longer caches the collection across locations.
- Fixed `SubscriptionResource.GetServiceFabricClusters` to honor `ArmClientOptions.SetApiVersion` for `Microsoft.ServiceFabric/clusters`.
- Fixed async paging to propagate `WithCancellation(cancellationToken)`.

### Other Changes

- Upgraded dependent `Azure.Core` to `1.65.1`.

## 1.2.0-beta.4 (2026-06-30)

### Other Changes

- Upgraded dependent Azure.Core to 1.59.0.
- Upgraded dependent Azure.ResourceManager to 1.14.0.

## 1.2.0-beta.3 (2026-04-29)

### Other Changes

- Upgraded dependent `Azure.Core` to `1.54.0`.
- Upgraded dependent `Azure.ResourceManager` to `1.14.0`.

## 1.2.0-beta.2 (2025-03-11)

### Features Added

- Exposed `JsonModelWriteCore` for model serialization procedure.

## 1.2.0-beta.1 (2024-02-01)

### Features Added

- Upgraded api-version tag from 'package-2021-06' to 'package-2023-11-preview'. Tag detail available athttps://github.com/Azure/azure-rest-api-specs/blob/784dcbc568c61801a33dfe197cb785ffe22a9dec/specification/servicefabric/resource-manager/readme.md
- Enable the new model serialization by using the System.ClientModel, refer this [document](https://aka.ms/azsdk/net/mrw) for more details.

### Other Changes

- Upgraded Azure.Core from 1.36.0 to 1.37.0
- Upgraded Azure.ResourceManager from 1.9.0 to 1.10.1

## 1.1.0 (2023-11-21)

### Features Added

- Enable mocking for extension methods, refer this [document](https://aka.ms/azsdk/net/mocking) for more details.

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to 1.9.0.

## 1.1.0-beta.1 (2023-05-31)

### Features Added

- Enable the model factory feature for model mocking, more information can be found [here](https://azure.github.io/azure-sdk/dotnet_introduction.html#dotnet-mocking-factory-builder).

### Other Changes

- Upgraded dependent Azure.Core to 1.32.0.
- Upgraded dependent Azure.ResourceManager to 1.6.0.

## 1.0.1 (2023-02-20)

### Other Changes

- Upgraded dependent `Azure.Core` to `1.28.0`.
- Upgraded dependent `Azure.ResourceManager` to `1.4.0`.

## 1.0.0 (2022-09-05)

This release is the first stable release of the Service Fabric Management client library.

### Other Changes

- Optimized the implementation of methods related to tag operations.

## 1.0.0-beta.2 (2022-08-29)

Polishing since last public beta release:
- Prepended `ServiceFabric` prefix to all single / simple model names.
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

The package name has been changed from `Microsoft.Azure.Management.Fabric` to `Azure.ResourceManager.Fabric`.

### General New Features

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
