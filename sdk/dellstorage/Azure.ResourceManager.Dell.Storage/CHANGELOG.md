# Release History

## 1.1.0-beta.2 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.1.0-beta.1 (2026-12-16)

### Features Added

- Updated the default service API version for `Dell.Storage` to `2026-03-01-preview`.
- Added `DellFileSystemResource.GetLatestLinkedSaas` and `DellFileSystemResource.GetLatestLinkedSaasAsync` operations along with the `DellFileSystemLatestLinkedSaasResult` model (`SaasResourceId` and `IsHiddenSaas`).
- Added a parameterless constructor and the `SaasResourceId` (`ResourceIdentifier`) property to `DellFileSystemMarketplaceDetails`, making `PlanId`, `OfferId`, and `PlanName` optional while preserving the existing constructor overload.
- Added `ArmDellStorageModelFactory.DellFileSystemLatestLinkedSaasResult` and updated `ArmDellStorageModelFactory.DellFileSystemMarketplaceDetails` to support `saasResourceId`.

## 1.0.1 (2026-06-03)

### Other Changes

- Upgraded dependent Azure.Core to 1.57.0.
- Upgraded dependent Azure.ResourceManager to 1.14.0.

## 1.0.0 (2025-12-30)

This is the first stable release of the Dell Storage Management client library.

### Features Added

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://docs.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).


## 1.0.0-beta.1 (2025-05-09)

### Features Added

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://docs.microsoft.com//dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
