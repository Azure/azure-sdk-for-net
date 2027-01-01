# Release History

## 1.2.0-beta.2 (Unreleased)

### Features Added

- Upgraded API version to `2026-12-01`.
- Added long-running operation overloads `MapsAccountResource.Update(WaitUntil, MapsAccountPatch, CancellationToken)` and `MapsAccountResource.UpdateAsync(WaitUntil, MapsAccountPatch, CancellationToken)`.

### Breaking Changes

- Removed preview-only properties `TotalStorageUnitSizeInBytes` and `ConsumedStorageUnitSizeInBytes` from `MapsCreatorProperties` and `MapsCreatorPatch` (and their corresponding `ArmMapsModelFactory` overloads) introduced in `1.2.0-beta.1`.

### Other Changes

- Marked Azure Maps Creator types and operations (`MapsCreatorResource`, `MapsCreatorCollection`, `MapsCreatorData`, `MapsCreatorProperties`, `MapsCreatorPatch`, `MapsAccountResource.GetMapsCreators`, `MapsAccountResource.GetMapsCreator`, `MapsAccountResource.GetMapsCreatorAsync`, `MapsExtensions.GetMapsCreatorResource`, `MockableMapsArmClient.GetMapsCreatorResource`, and the corresponding `ArmMapsModelFactory` methods) as `[Obsolete]` following the retirement of Azure Maps Creator on September 30, 2025; invoking Creator operations now throws `NotSupportedException`.

## 1.2.0-beta.1 (2026-04-28)

### Features Added

- Upgraded API version to `2025-10-01-preview`.
- Added support for `PrivateEndpointConnection` and `PrivateLinkResource` resource types.
- Added support for operation status and operation result queries.
- Added `CorsRules` property on `MapsAccountProperties` and `MapsAccountPatch` as the preferred way to access CORS rules.

### Other Changes

- Upgraded dependent `Azure.Core` to 1.54.0.
- Upgraded dependent `Azure.ResourceManager` to 1.14.0.

## 1.1.0 (2024-11-27)

### Features Added

- Upgrade Maps ARM API version to `2023-06-01`
- Enable the new model serialization by using the System.ClientModel, refer this [document](https://aka.ms/azsdk/net/mrw) for more details.
- Exposed `JsonModelWriteCore` for model serialization procedure.

## 1.1.0-beta.3 (2023-11-29)

### Features Added

- Enable mocking for extension methods, refer this [document](https://aka.ms/azsdk/net/mocking) for more details.

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to 1.9.0.

## 1.1.0-beta.2 (2023-06-30)

### Other Changes

- Bump API version to 2021-12-01-preview

## 1.1.0-beta.1 (2023-05-30)

### Features Added

- Enable the model factory feature for model mocking, more information can be found [here](https://azure.github.io/azure-sdk/dotnet_introduction.html#dotnet-mocking-factory-builder).

### Other Changes

- Upgraded dependent Azure.Core to 1.32.0.
- Upgraded dependent Azure.ResourceManager to 1.6.0.

## 1.0.1 (2023-02-20)

### Other Changes

- Upgraded dependent `Azure.Core` to `1.28.0`.
- Upgraded dependent `Azure.ResourceManager` to `1.4.0`.

## 1.0.0 (2022-11-24)

This package is the first stable release of the Microsoft Azure Maps management client library.

### Breaking Changes

Polishing since last public beta release:
- Prepended `Maps` prefix to all single / simple model names.
- Corrected the format of all `Guid` type properties / parameters.
- Corrected the format of all `ResourceIdentifier` type properties / parameters.
- Corrected the format of all `Uri` type properties / parameters.
- Corrected the suffix of `DateTimeOffset` properties / parameters.
- Corrected the return type and parameter name of some functions.
- Optimized the name of some models and functions.

### Other Changes

- Upgraded dependent Azure.ResourceManager to 1.3.2.
- Optimized the implementation of methods related to tag operations.

## 1.0.0-beta.1 (2022-08-29)

### Breaking Changes

New design of track 2 initial commit.

### Package Name

The package name has been changed from `Microsoft.Azure.Management.Maps` to `Azure.ResourceManager.Maps`.

### General New Features

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
