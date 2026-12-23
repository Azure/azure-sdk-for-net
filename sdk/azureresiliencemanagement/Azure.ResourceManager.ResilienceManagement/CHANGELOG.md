# Release History

## 1.1.0-beta.2 (Unreleased)

### Features Added

- Added support for API version `2026-12-30-preview`.
- Added recovery plan restore and restore-validation actions, with resource and group selection and request-only recovery point policy overrides.
- Added recovery point queries with shared policies for selected recovery resources.
- Added nested child errors through `ResilienceManagementJobErrorInfo.AdditionalErrorDetails`.
- Added `AzureBackupRecoveryServices` and `AzureBackupDataProtection` values to `ResourceProtectionSolutionType`.
- Added `ResourceInclusionDisabledReason.NotRecoverableInTargetLocations` for resources that cannot be recovered in the target locations.

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.1.0-beta.1 (2026-12-21)

### Features Added

- Added support for API version `2026-11-30-preview`, including cyber recovery configuration profiles and regional resiliency goals.
- Exposed the zonal and regional resiliency requirement models on unified resilience goals.

## 1.0.0 (2026-10-13)

### Features Added

- Upgraded API version to `2026-10-01`.

## 1.0.0-beta.1 (2026-06-11)

### Features Added

This is the initial release of the `Azure.ResourceManager.ResilienceManagement` client library. It provides management plane support for the Microsoft.AzureResilienceManagement resource provider.

For more information, please refer to the [README](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/azureresiliencemanagement/Azure.ResourceManager.ResilienceManagement/README.md).
