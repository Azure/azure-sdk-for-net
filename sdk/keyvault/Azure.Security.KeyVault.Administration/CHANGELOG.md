# Release History

## 4.10.0-beta.1 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 4.9.0 (2026-12-02)

### Features Added

- Added support for service version `2026-04-01`.
- (From 4.9.0-beta.1) Added `KeyVaultEkmClient` to support External Key Management operations: `GetEkmConnection`, `CreateEkmConnection`, `UpdateEkmConnection`, `DeleteEkmConnection`, `GetEkmCertificate` and `CheckEkmConnection` (and their async counterparts).
- (From 4.9.0-beta.1) Added the `KeyVaultEkmConnection`, `EkmProxyClientCertificateInfo` and `EkmProxyInfo` models supporting the EKM client.

### Breaking Changes

> These changes do not impact the API of stable versions such as 4.8.2. Only code written against a 4.9.0 beta version (4.9.0-beta.1 through 4.9.0-beta.5) may be affected.

- Removed `KeyVaultAdministrationClientOptions.ServiceVersion.V2026_01_01_Preview`; use `V2026_04_01` instead.
- Removed `KeyVaultAdministrationClientOptions.ServiceVersion.V2026_07_01_Preview`, the default service version in 4.9.0-beta.4 and 4.9.0-beta.5; use `V2026_04_01` instead.
- Removed the `KeyVaultEkmConnection(string, IEnumerable<byte[]>)` constructor; use `KeyVaultEkmConnection(string, IEnumerable<BinaryData>)` with `BinaryData.FromBytes` instead.
- Removed External Key Manager (EKM) proxy private endpoint support added in 4.9.0-beta.4, including the `CreateEkmPrivateEndpoint`, `GetEkmPrivateEndpoint`, `GetEkmPrivateEndpoints`, `DeleteEkmPrivateEndpoint`, and `GetEkmPrivateEndpointOperationStatus` methods (and their async counterparts) in `KeyVaultEkmClient`, the `KeyVaultEkmPrivateEndpoint*` models, the `KeyVaultEkmConnectivityMode` type, and the `KeyVaultEkmConnection.ConnectivityMode` property.
- Removed `IDisposable` and the `Dispose()` methods from `KeyVaultAccessControlClient`, `KeyVaultBackupClient`, `KeyVaultEkmClient`, and `KeyVaultSettingsClient`, added in 4.9.0-beta.3.
- Removed support for Proof-of-Possession (PoP) token binding in the Key Vault authentication policy, added in 4.9.0-beta.2.
- Renamed `KeyVaultEkmClientSettings.VaultBaseUrl` to `VaultUri`. The `KeyVaultEkmClient` configuration key is now `VaultUri` instead of `VaultBaseUrl`.

### Bugs Fixed

- Fixed `KeyVaultEkmClient(KeyVaultEkmClientSettings)`, added in 4.9.0-beta.1, never authenticating requests. The client ignored `KeyVaultEkmClientSettings.CredentialProvider` and was built without the Key Vault authentication policy. The constructor now uses the configured credential and throws an `ArgumentNullException` if no credential is configured.
- Fixed an issue in the challenge-based authentication policy where a cached authentication challenge accepted with challenge resource verification disabled could be reused by a separate default-strict client without revalidating the challenge resource.
- Improved authentication challenge resource validation.
- (From 4.9.0-beta.3) Fixed a `NullReferenceException` in the challenge-based authentication policy that could occur when a Continuous Access Evaluation (CAE) claims challenge was received for an authority that had not yet been cached.

### Other Changes

- The default service version is now `2026-04-01`.

## 4.9.0-beta.5 (2026-11-11)

### Other Changes

- Updated the `Azure.Core` dependency to `1.65.0`, which includes the MSAL `4.92.0` update.

## 4.8.2 (2026-10-02)

### Bugs Fixed

- Fixed handling of claims challenges when the authentication challenge cache is empty or cleared while a request is in flight.
- Fixed an issue in the challenge-based authentication policy where a cached authentication challenge accepted with challenge resource verification disabled could be reused by a separate default-strict client without revalidating the challenge resource.
- Improved authentication challenge resource validation.

## 4.9.0-beta.4 (2026-09-30)

### Features Added
- Added External Key Manager (EKM) proxy private endpoint support to `KeyVaultEkmClient`, including `CreateEkmPrivateEndpoint`, `GetEkmPrivateEndpoint`, `GetEkmPrivateEndpoints`, `DeleteEkmPrivateEndpoint`, and `GetEkmPrivateEndpointOperationStatus` operations.
- Added `KeyVaultEkmConnectivityMode` to `KeyVaultEkmConnection` to route an EKM connection through an EKM proxy private endpoint.

### Other Changes
- The default service version is now `2026-07-01-preview`.

## 4.9.0-beta.3 (2026-09-27)

### Features Added

- Added `IDisposable` to `KeyVaultAccessControlClient`, `KeyVaultBackupClient`, `KeyVaultEkmClient`, and `KeyVaultSettingsClient` to release internally owned HTTP pipelines and transports. Reuse clients and dispose them after all operations and polling have completed; caller-provided transports are not disposed.
- Added a narrowly scoped bearer-token fallback for attested managed-identity tenant eligibility denials, with the decision remembered by the Key Vault client for subsequent token acquisitions.
- Added support for Proof-of-Possession (PoP) token binding in the Key Vault authentication policy.

### Bugs Fixed

- Fixed intermittent authentication failures by retrying requests rejected because the mTLS Proof-of-Possession certificate did not match the token binding.
- Fixed a `NullReferenceException` in the challenge-based authentication policy that could occur when a Continuous Access Evaluation (CAE) claims challenge was received for an authority that had not yet been cached.
- Fixed an issue in the challenge-based authentication policy where a cached authentication challenge, and the access token acquired for it, could be reused for a request to a different Key Vault or Managed HSM endpoint. The policy now resolves the challenge per request endpoint, ensuring a token acquired for one vault is never attached to a request to another.

## 4.8.1 (2026-09-02)

### Bugs Fixed

- Fixed an issue in the challenge-based authentication policy where a cached authentication challenge, and the access token acquired for it, could be reused for a request to a different Key Vault or Managed HSM endpoint. The policy now resolves the challenge per request endpoint, ensuring a token acquired for one vault is never attached to a request to another.

## 4.9.0-beta.2 (2026-06-10)

### Features Added

- Added support for Proof-of-Possession (PoP) token binding in the Key Vault authentication policy.

## 4.9.0-beta.1 (2026-06-04)

### Features Added
- Added `KeyVaultEkmClient` to support External Key Management operations.

### Other Changes
- The default service version is now `2026-01-01-preview`.

## 4.8.0 (2026-05-05)

### Features Added

- Added `KeyVaultAccessControlClientSettings` to support creating a `KeyVaultAccessControlClient` from `IConfiguration`, including configuration-based credential resolution and dependency injection registration.
- Added `KeyVaultRestClientSettings` to support creating a `KeyVaultRestClient` from `IConfiguration`, including configuration-based credential resolution and dependency injection registration.

## 4.7.0 (2026-03-04)

### Bugs Fixed

- Fixed challenge-based authentication to correctly parse tenant ID from DSTSv2 authority URIs. 

### Other Changes

- The default service version is now `2025-07-01`.

## 4.6.0 (2025-06-16)

### Other Changes

- Service version is now `7.6`.

## 4.6.0-beta.1 (2025-04-08)

### Features Added

- Added `StartPreRestore` and `StartPreBackup` operations to the `KeyVaultBackupClient`.

### Other Changes

- The default service version is now "7.6-preview.2".

## 4.5.0 (2024-10-14)

### Features Added

- Support for Continuous Access Evaluation (CAE).

## 4.4.0 (2024-02-14)

Changes from both the last release and the last beta include:

### Features Added

- The `sasToken` parameter is now optional in `KeyVaultBackupClient.StartBackup` and `StartBackupAsync`. Managed Identity will be used instead if `sasToken` is null.
- The `sasToken` parameter is now optional in `KeyVaultBackupClient.StartRestore` and `StartRestoreAsync`. Managed Identity will be used instead if `sasToken` is null.
- The `sasToken` parameter is now optional in `KeyVaultBackupClient.StartSelectiveKeyRestore` and `StartSelectiveKeyRestoreAsync`. Managed Identity will be used instead if `sasToken` is null.

### Breaking Changes

- `KeyVaultBackupOperation`, `KeyVaultRestoreOperation`, and `KeyVaultSelectiveKeyRestoreOperation` now throw a `RequestFailedException` with a different error message - but a raw `Response` with more details - when the service returns an error response. ([#41855](https://github.com/Azure/azure-sdk-for-net/issues/41855))

### Bugs Fixed

- When a Key Vault is moved to another tenant, the client is reauthenticated.

### Other Changes

- The default service version is now "7.5".
- Distributed tracing with `ActivitySource` is stable and no longer requires the [Experimental feature-flag](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/Azure.Core/samples/Diagnostics.md).

## 4.4.0-beta.2 (2023-11-13)

### Other Changes

- Distributed tracing with `ActivitySource` is stable and no longer requires the [Experimental feature-flag](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/Azure.Core/samples/Diagnostics.md).

## 4.4.0-beta.1 (2023-11-09)

### Features Added

- The `sasToken` parameter is now optional in `KeyVaultBackupClient.StartBackup` and `StartBackupAsync`. Managed Identity will be used instead if `sasToken` is null.
- The `sasToken` parameter is now optional in `KeyVaultBackupClient.StartRestore` and `StartRestoreAsync`. Managed Identity will be used instead if `sasToken` is null.
- The `sasToken` parameter is now optional in `KeyVaultBackupClient.StartSelectiveKeyRestore` and `StartSelectiveKeyRestoreAsync`. Managed Identity will be used instead if `sasToken` is null.

### Bugs Fixed

- When a Key Vault is moved to another tenant, the client is reauthenticated.

### Other Changes

- The default service version is now "7.5-preview.1".

## 4.3.0 (2023-03-14)

### Breaking Changes

The following changes are only breaking from the previous beta. They are not breaking since version 4.4.0 when those types and members did not exist.

- Service version "7.4-preview.1" is not supported.
- Removed `KeyVaultSetting.AsBoolean` and `AsString`, and added `AsBoolean` to new `KeyVaultSetting.Value` property type, `KeyVaultSettingValue`.

### Other Changes

- The default service version is now "7.4".

## 4.3.0-beta.1 (2022-11-09)

### Features Added

- Added `KeyVaultSettingsClient` to get and update Managed HSM settings.

### Other Changes

- The default service version is now "7.4-preview.1".

## 4.2.0 (2022-09-20)

### Breaking Changes

- Verify the challenge resource matches the vault domain.
  This should affect few customers who can set `KeyVaultAdministrationClientOptions.DisableChallengeResourceVerification` to `true` to disable.
  See https://aka.ms/azsdk/blog/vault-uri for more information.

## 4.1.0 (2022-03-24)

Changes from both the last release and the last beta include:

### Features Added

- Support multi-tenant authentication against Managed HSM when using Azure.Identity 1.5.0 or newer. ([#18359](https://github.com/Azure/azure-sdk-for-net/issues/18359))

### Other Changes

- The default service version is now "7.3".

## 4.1.0-beta.3 (2022-02-08)

### Other Changes

- Updated documentation.

## 4.1.0-beta.2 (2021-10-14)

### Features Added

- Support multi-tenant authentication against Managed HSM when using Azure.Identity 1.5.0 or newer. ([#18359](https://github.com/Azure/azure-sdk-for-net/issues/18359))

## 4.1.0-beta.1 (2021-08-10)

### Fixed

- The default service version is now "7.3-preview".

## 4.0.0 (2021-06-15)

- Initial release of `KeyVaultAccessControlClient` to managed role assignments and definitions for Managed HSM.
- Initial release of `KeyVaultBackupClient` to backup and restore Managed HSM.

### Breaking Changes since 4.0.0-beta.5

- Changed `KeyVaultBackupClient.StartSelectiveRestore` and `StartSelectiveRestoreAsync` to `StartSelectiveKeyRestore` and `StartSelectiveKeyRestoreAsync`.
- Return only a `Response` from `KeyVaultAccessControlClient.DeleteRoleAssignment` and `DeleteRoleAssignmentAsync`. HTTP 404 responses no longer throw a `RequestFailedException`.
- Return only a `Response` from `KeyVaultAccessControlClient.DeleteRoleDefinition` and `DeleteRoleDefinitionAsync`. HTTP 404 responses no longer throw a `RequestFailedException`.

## 4.0.0-beta.5 (2021-05-11)

### Changed

- Updated dependency versions

### Breaking Changes

- Changed parameter order in `KeyVaultAccessControlClient.DeleteRoleDefinition` and `KeyVaultAccessControlClient.DeleteRoleDefinitionAsync`.
- Changed parameter order in `KeyVaultAccessControlClient.GetRoleDefinition` and `KeyVaultAccessControlClient.GetRoleDefinitionAsync`.
- Changed parameters for `KeyVaultAccessControlClient.CreateOrUpdateRoleDefinition` and `KeyVaultAccessControlClient.CreateOrUpdateRoleDefinitionAsync` to accept new `CreateOrUpdateRoleDefinitionOptions` class.
- Moved all classes from the `Azure.Security.KeyVault.Administration.Models` namespace to `Azure.Security.KeyVault.Administration`.
- Renamed `BackupOperation` to `KeyVaultBackupOperation`.
- Renamed `KeyVaultRoleAssignmentPropertiesWithScope` to `KeyVaultRoleAssignmentProperties`.
- Renamed `RestoreOperation` to `KeyVaultRestoreOperation`.
- Renamed `SelectiveKeyRestoreOperation` to `KeyVaultSelectiveRestoreOperation`.
- Renamed `SelectiveKeyRestoreResult` to `KeyVaultSelectiveRestoreResult`.

## 4.0.0-beta.4 (2021-02-10)

### Added

- Support in `KeyVaultAccessControlClient` to create, update, and delete custom role definitions.

### Changed

- The default service version is now "7.2" (still in preview).

## 4.0.0-beta.3 (2020-11-12)

### Changed

- Consolidated backup and RBAC client options into a single `KeyVaultAdministrationClientOptions`
- Refactored `BackupOperation` to return `BackupResult`
- Refactor `RestoreOperation` to return `RestoreResult`
- Renamed `KeyVaultPermissions` Not\* properties to Deny\*
- Renamed `KeyVaultRoleAssignment` `Type` property to `RoleAssignmentType`
- Made `KeyVaultRoleAssignmentProperties` internal and moved its properties to method parameters for `CreateRoleAssignment`

## 4.0.0-beta.2 (2020-10-06)

- Bug fixes and performance improvements.

## 4.0.0-beta.1 (2020-09-08)

### Added

- Add `KeyVaultAccessControlClient`.
- Add `KeyVaultBackupClient`.
