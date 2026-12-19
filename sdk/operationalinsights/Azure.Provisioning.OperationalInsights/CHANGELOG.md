# Release History

## 1.2.0-beta.3 (Unreleased)

### Features Added

- Updated the default API version to `2026-03-01` and added corresponding `ResourceVersions.V2026_03_01` constants.
- Added summary log identity support (`OperationalInsightsSummaryLogs.Identity`, `SummaryLogsIdentity`, `SummaryLogsIdentityType`, `SummaryLogsUserIdentityProperties`).
- Added `OperationalInsightsTable.ProtectionLevel`, `OperationalInsightsWorkspaceFeatures.IsDataAuthorizationMode`, and `OperationalInsightsColumnDataTypeHint.Vector16`.

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.2.0-beta.2 (2026-08-11)

### Other Changes

- Migrated generation to the TypeSpec-based provisioning generator.
- Updated the default API version from `2025-02-01` to `2025-07-01`.
- Corrected Summary Logs enum names that incorrectly referenced Network Security Perimeter.
- Restored the setter for `OperationalInsightsLinkedStorageAccounts.DataSourceType`.

## 1.2.0-beta.1 (2026-03-02)

### Breaking Changes

- `OperationalInsightsLinkedStorageAccounts.DataSourceType` is now read-only (output property).

## 1.1.0 (2025-06-17)

### Features Added

- Updated to use latest API version.

## 1.0.0 (2024-10-25)

### Features Added

- The new Azure.Provisioning experience.

## 1.0.0-beta.1 (2024-10-04)

### Features Added

- Preview of the new Azure.Provisioning experience.
