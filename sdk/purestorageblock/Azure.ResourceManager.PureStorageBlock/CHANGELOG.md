# Release History

## 1.2.0-beta.1 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.1.0 (2026-12-25)

### Features Added

- Added support for API version `2026-10-01`.
- Added management resources and collections for Volume Groups (`PureStorageVolumeGroupResource`, `PureStorageVolumeGroupCollection`), Recoverable Volume Groups (`PureStorageRecoverableVolumeGroupResource`, `PureStorageRecoverableVolumeGroupCollection`), Volume Group Snapshots (`PureStorageVolumeGroupSnapshotResource`, `PureStorageVolumeGroupSnapshotCollection`), and PureStorage Volumes (`PureStorageVolumeResource`, `PureStorageVolumeCollection`), including POST-based snapshot listing (`PureStorageVolumeGroupResource.GetSnapshots` / `GetSnapshotsAsync` returning `PureStorageVolumeGroupSnapshotPostListResult`) and volume/volume group overwrite and recovery operations.
- Added Platform Console settings and authentication support (`PlatformConsoleSettings`, `PlatformConsoleAuthenticationConfiguration`, `PlatformConsoleAuthenticationResult`, and `PureStoragePoolResource.ConfigurePlatformConsoleAuthentication` / `ConfigurePlatformConsoleAuthenticationAsync`), as well as iSCSI connection parameters (`PureStorageIscsiEndpoint`, `PureStorageBlockConnectionParametersResult`, and `PureStorageVolumeGroupResource.GetConnectionParameters` / `GetConnectionParametersAsync`).
- Added SaaS resource activation and linking operations (`ActivatePureStorageSaaSResource` / `ActivatePureStorageSaaSResourceAsync`, `PureStorageReservationResource.LinkSaaS` / `LinkSaaSAsync`, and `PureStorageReservationResource.GetLatestLinkedSaaS` / `GetLatestLinkedSaaSAsync`) and associated content/result models.
- Added `PureStoragePoolPatch.Properties` (`PureStoragePoolUpdateProperties`) to support updating both provisioned bandwidth and Platform Console settings, while preserving `PureStoragePoolPatch.StoragePoolUpdateProvisionedBandwidthMbPerSec` as a hidden backward-compatibility property.

### Breaking Changes

- The sync and async AVS connection actions (`DisableAvsConnection`, `EnableAvsConnection`, `FinalizeAvsConnection`, and `RepairAvsConnection`) now use `Azure-AsyncOperation` instead of `Location` for long-running operation completion with API version `2026-10-01`. Equivalent live-service completion semantics are assumed and have not been verified.

### Other Changes

- Additional service/live/recorded scenario tests are not a prerequisite for this stable release, and the release does not wait for service-team test coverage. The SDK continues to follow the published `Azure-AsyncOperation` response contract for `LinkSaaS`; its live completion response remains unverified.
- Preserved the GA patch properties and model factory parameter names and optional defaults after the generator renamed synthesized update models. Also preserved the prefixed `PureStoragePoolPatch.PureStoragePoolUpdateProvisionedBandwidthMbPerSec` property and the `pureStorageAvs*UpdateSoftDeletion` factory parameter names from the unreleased main-branch API.
- Preserved `PureStoragePoolPatch` model factory calls with a `null` or `default` bandwidth argument by suppressing the conflicting properties-wrapper overload. Platform Console settings remain available through the returned patch's `Properties`.

## 1.0.1 (2026-04-28)

### Other Changes

- Upgraded dependent `Azure.Core` to 1.54.0.
- Upgraded dependent `Azure.ResourceManager` to 1.14.0.

## 1.0.0 (2025-06-26)

### Features Added

Stable release of api-version tag '2024-11-01'.

## 1.0.0-beta.1 (2025-05-19)

### Other Changes

This is the first beta release of PureStorageBlock client library.

### General New Features

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
