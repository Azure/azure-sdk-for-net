# Release History

## 1.2.0-beta.2 (Unreleased)

### Features Added

- Added the `ResourceVersions.V2025_05_01_PREVIEW` and `ResourceVersions.V2026_07_01_PREVIEW` selectors to supported Service Bus resources.
- The `ServiceBusNetworkRuleSet.Name` property is now settable.

### Breaking Changes

- Changed the default API version from `2026-01-01` to `2026-07-01-preview` for resources created without an explicit `resourceVersion`. To continue targeting the stable API, select the resource type's `ResourceVersions.V2026_01_01` constant.

## 1.2.0-beta.1 (2026-08-19)

### Features Added

- Migrated the library to TypeSpec generation and updated the Service Bus API version to `2026-01-01`.

## 1.1.0 (2025-06-16)

### Features Added

- Updated to use latest API version.

## 1.0.0 (2024-10-25)

### Features Added

- The new Azure.Provisioning experience.

## 1.0.0-beta.1 (2024-10-04)

### Features Added

- Preview of the new Azure.Provisioning experience.
