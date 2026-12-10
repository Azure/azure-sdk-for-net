# Release History

## 1.3.0-beta.2 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.3.0-beta.1 (2026-12-07)

### Features Added

- Upgraded API version to `2026-10-15-preview`.
- Added model `MongoClusterServiceManagedFailoverMode` with `Enabled` and `Disabled` values.
- Added property `ServiceManagedFailoverMode` to `MongoClusterProperties` and `MongoClusterUpdateProperties` to configure service-managed cross-region failover.

## 1.2.0 (2026-11-20)

### Features Added

- Upgraded API version to `2026-09-01`.
- Added member `Planned` to enum `MongoClusterPromoteOption`.

### Breaking Changes

- With API version `2026-09-01`, creating a cluster without `MongoClusterStorageProperties.Type` provisions `PremiumSSDv2` storage (API version `2026-06-01` used `PremiumSSD`). Set `Type` explicitly to keep the previous storage type. Omitting `Type` in an update still leaves the storage type unchanged.

## 1.2.0-beta.1 (2026-09-20)

### Features Added

- Upgraded API version to `2026-06-15-preview`.
- Added member `Planned` to enum `MongoClusterPromoteOption`.

## 1.1.0 (2026-06-24)

### Features Added

- Upgraded API version to `2026-06-01`.
- Added model `MongoClusterNetworkBypassMode`.
- Added property `NetworkBypassMode` to `MongoClusterProperties`.
- Added property `NetworkBypassMode` to `MongoClusterUpdateProperties`.

## 1.1.0-beta.1 (2026-05-28)

### Features Added

- Upgraded API version to `2026-02-01-preview`.
- Added model `MongoClusterNetworkBypassMode`.
- Added property `NetworkBypassMode` to `MongoClusterProperties`.
- Added property `NetworkBypassMode` to `MongoClusterUpdateProperties`.

## 1.0.0 (2025-10-30)

### Features Added
- Upgraded api-version tag to 'package-2025-09-01'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/main/specification/mongocluster/resource-manager/Microsoft.DocumentDB/MongoCluster/readme.md#tag-package-2025-09-01.
  - Added DataApi support on MongoClusterProperties
  - Added AuthConfig support on MongoClusterProperties
  - Added Encryption support on MongoClusterProperties
  - Added Identity support on MongoClusterData
  - Added property type to StorageProperties
  - Added model AuthConfigProperties
  - Added model AuthenticationMode
  - Added model CustomerManagedKeyEncryptionProperties
  - Added model DataApiMode
  - Added model DataApiProperties
  - Added model DatabaseRole
  - Added model EncryptionProperties
  - Added model EntraIdentityProvider
  - Added model EntraIdentityProviderProperties
  - Added model EntraPrincipalType 
  - Added model IdentityProvider
  - Added model IdentityProviderType
  - Added model KeyEncryptionKeyIdentity
  - Added model KeyEncryptionKeyIdentityType
  - Added model StorageType
  - Added new resource User
  - Added User operations on MongoClusterResource
  - Added model UserProperties
  - Added model UserRole

## 1.0.0-beta.1 (2024-08-30)

### Features Added

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
