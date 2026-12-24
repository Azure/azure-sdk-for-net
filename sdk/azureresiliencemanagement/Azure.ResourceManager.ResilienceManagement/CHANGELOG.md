# Release History

## 1.1.0-beta.2 (2026-12-24)

### Features Added

- Added support for API version `2026-12-31-preview`, including restore, restore-readiness validation, and recovery-point selection operations with typed long-running operation results.
- Added `RecoveryResourceSelection` and `RecoveryGroupSelection` restore selectors with `Guid` identifiers and `RecoveryPointOn` timestamps, request-only recovery point policy overrides, and the latest cyber recovery restore-readiness status.
- Added full/differential and combined log backup selections, SQL database target physical paths, and additional recovery job details.

### Breaking Changes

- Replaced the preview `RecoveryPointBackupType.Streaming` and `Log` values with `FullDifferential`, `FullDifferentialAndLog`, and `SnapshotAndLog`.
- VM recovery resource group, virtual network, subnet, and storage account settings are now optional, removing their required constructor parameters.
- Model factories accepting newer preview fields use distinct `With...` names to preserve the original GA signatures and optional calls.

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
