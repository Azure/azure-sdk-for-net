# Release History

## 1.1.0-beta.1 (Unreleased)

### Features Added

- Added support for API version `2026-11-30-preview`, including cyber recovery configuration profiles and regional resiliency goals.

### Breaking Changes

### Bugs Fixed

- Preserved the `UnifiedResilienceItemProperties.ZonalResiliency` property from version 1.0.0.
- Kept zonal and regional resiliency goal requirements independent.
- Preserved the legacy drill resource model factory overload.
- Kept omitted recovery configuration profile fields out of partial update requests.

### Other Changes

## 1.0.0 (2026-10-13)

### Features Added

- Upgraded API version to `2026-10-01`.

## 1.0.0-beta.1 (2026-06-11)

### Features Added

This is the initial release of the `Azure.ResourceManager.ResilienceManagement` client library. It provides management plane support for the Microsoft.AzureResilienceManagement resource provider.

For more information, please refer to the [README](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/azureresiliencemanagement/Azure.ResourceManager.ResilienceManagement/README.md).
