# Release History

## 1.0.0-beta.3 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.0.0-beta.2 (2026-12-15)

### Features Added

- Updated the default API version for `Microsoft.ManagedOps` to `2026-01-06-preview`.
- Added `ManagedOpsErrorDetails` and exposed `ErrorDetails` on service information models (`ManagedOpsAzureMonitorInformation`, `ManagedOpsChangeTrackingInformation`, `ManagedOpsUpdateManagerInformation`, `ManagedOpsGuestConfigurationInformation`, `ManagedOpsDefenderForServersInformation`, and `ManagedOpsDefenderCspmInformation`).
- Added `ManagedOpsProvisioningState.Accepted`.
- Added `ManagedOpsSkuName` and `ManagedOpsSkuTier` extensible enums, public constructor `ManagedOpsSku(ManagedOpsSkuName, ManagedOpsSkuTier)`, and setter on `ManagedOpsProperties.Sku`.
- Exposed `ManagedOpsUpdateManagerInformation`, `ManagedOpsGuestConfigurationInformation`, `ManagedOpsDefenderForServersInformation`, and `ManagedOpsDefenderCspmInformation` publicly and added corresponding factory methods on `ArmManagedOpsModelFactory`.

### Other Changes

- Changed `ManagedOpsSku.Name` and `ManagedOpsSku.Tier` from `string` to `ManagedOpsSkuName` and `ManagedOpsSkuTier`, and updated `ArmManagedOpsModelFactory.ManagedOpsSku` accordingly.
- Removed flattened enablement-status properties on `ManagedOpsServiceInformation` (`AzureUpdateManagerEnablementStatus`, `AzurePolicyAndMachineEnablementStatus`, `DefenderForServersEnablementStatus`, and `DefenderCspmEnablementStatus`) in favor of the service information properties (`AzureUpdateManager`, `AzurePolicyAndMachineConfiguration`, `DefenderForServers`, and `DefenderCspm`), and updated `ArmManagedOpsModelFactory.ManagedOpsServiceInformation`.
- Renamed `ManagedOpsDesiredConfigurationUpdate` to `ManagedOpsDesiredConfigurationPatch` and updated `ManagedOpPatch.ManagedOpUpdateDesiredConfiguration` accordingly.
- Updated `Azure.Core` dependency to `1.65.0`.

## 1.0.0-beta.1 (2026-03-02)

### Features Added

- Added Microsoft.ManagedOps resource provider SDK
