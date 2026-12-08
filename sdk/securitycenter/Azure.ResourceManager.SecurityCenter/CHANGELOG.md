# Release History

## 1.2.0-beta.9 (Unreleased)

### Features Added

- Added batch-pricing operations with per-plan pricing configurations and operation results.
- Added filtered on-demand malware scans for blobs and files, malware-scan resources, and scanner resource identifiers.
- Added AWS and GCP container installation methods, security gating, anti-malware protection, image security findings, and expanded permissions-management and audit-log configurations.
- Added AWS serverless-container and agentless-serverless posture configuration.
- Added pricing security-operator identifiers and change-origin metadata, and Defender for Storage management metadata.

### Breaking Changes

- Renamed the preview `PrivateLinkResource`, its collection, and its patch model to `SecurityCenterPrivateLinkResource`, `SecurityCenterPrivateLinkResourceCollection`, and `SecurityCenterPrivateLinkResourcePatch`.
- Changed the setting-name parameters on `DefenderForStorageSettingCollection` and `DefenderForStorageSettingResource.CreateResourceIdentifier` from `SettingName` to `string`.
- Replaced the preview `MalwareScan` response model with `MalwareScanData` and `MalwareScanResource`. Use the `GetMalwareScans()` collection and `MalwareScanResource` operations to retrieve or cancel scans. `StartMalwareScan` and `StartMalwareScanAsync` now accept optional `StartMalwareScanContent` before the cancellation token; pass the token by name when omitting the content.
- Changed `MalwareScanProperties.ScanStatus` to `MalwareScanStatus?`, and replaced the string `ScanStartTime` and `ScanEndTime` properties with `DateTimeOffset?` properties `ScanStartedOn` and `ScanEndedOn`.
- Changed `OnUploadFilters.ExcludeBlobsLargerThan` from `BinaryData` to `long?`.
- Replaced `DefenderCspmAwsOfferingCiem.CiemDiscoveryCloudRoleArn` with `LogCollectionOidcCloudRoleArn` and `CloudTrailAuditLogIngestion`.
- Updated preview model-factory signatures for the new pricing, storage-scanning, and AWS/GCP configuration fields. Existing custom compatibility overloads are retained.

### Bugs Fixed

### Other Changes

- Updated pricing and batch-pricing APIs to `2026-07-01`, Defender for Storage APIs to `2026-09-01`, and security-connector APIs to `2026-08-01-preview`.
- Changed `SecurityCenterPrivateLinkResourceCollection.Exists` and `ExistsAsync` to use HEAD instead of GET.

## 1.2.0-beta.8 (2026-06-30)

### Other Changes

- Upgraded dependent Azure.Core to 1.59.0.
- Upgraded dependent Azure.ResourceManager to 1.14.0.

## 1.2.0-beta.7 (2026-04-29)

### Other Changes

- Remove VersionOverrides for IotHub and Logic in SecurityCenter tests
- Upgraded dependent `Azure.Core` to `1.54.0`.
- Upgraded dependent `Azure.ResourceManager` to `1.14.0`.

## 1.2.0-beta.6 (2025-03-11)

### Features Added

- Exposed `JsonModelWriteCore` for model serialization procedure.

## 1.2.0-beta.5 (2024-01-15)

### Features Added

- Switch to use tag `package-dotnet-sdk` for autorest generation
- Add `securityConnectorsDevOps` at `2023-09-01-preview`
- Add `apiCollections` at `2023-11-15`
- Enable the new model serialization by using the System.ClientModel, refer this [document](https://aka.ms/azsdk/net/mrw) for more details.

### Breaking Changes

- Removed IngestionSettings (deprecated)

### Other Changes

- Upgraded Azure.Core from 1.36.0 to 1.37.0
- Upgraded Azure.ResourceManager from 1.9.0 to 1.10.0

## 1.2.0-beta.4 (2023-11-30)

### Features Added

- Enable mocking for extension methods, refer this [document](https://aka.ms/azsdk/net/mocking) for more details.

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to 1.9.0.

## 1.2.0-beta.3 (2023-09-18)

### Features Added

- Bump api-version of `Pricings` to `2023-03-01`.

### Other Changes

- Upgraded Azure.Core from 1.32.0 to 1.35.0
- Upgraded Azure.ResourceManager from 1.6.0 to 1.7.0

## 1.2.0-beta.2 (2023-06-02)

### Features Added

- Bump api-version of `SqlVulnerabilityAssessmentsScanOperations` to `2023-02-01-preview`.
- Bump api-version of `SqlVulnerabilityAssessmentsScanResultsOperations` to `2023-02-01-preview`.
- Bump api-version of `SqlVulnerabilityAssessmentsBaselineRuleOperations` to `2023-02-01-preview`.

## 1.2.0-beta.1 (2023-05-31)

### Features Added

- Enable the model factory feature for model mocking, more information can be found [here](https://azure.github.io/azure-sdk/dotnet_introduction.html#dotnet-mocking-factory-builder).

### Other Changes

- Upgraded dependent Azure.Core to 1.32.0.
- Upgraded dependent Azure.ResourceManager to 1.6.0.

## 1.1.0 (2023-02-13)

### Bugs Fixed

- Fixed `AddRules` methods in `SqlVulnerabilityAssessmentBaselineRuleCollection`.
- Fixed parameter mapping in `AdaptiveNetworkHardeningResource`, `ServerVulnerabilityAssessmentResource` and `SoftwareInventoryResource`.

### Other Changes

- Upgraded dependent `Azure.Core` to `1.28.0`.
- Upgraded dependent `Azure.ResourceManager` to `1.4.0`.
- Improved polymorphic models.

## 1.0.0 (2022-11-04)

This package is the first stable release of the Microsoft Azure Security Center management client library.

### Breaking Changes

Polishing since last public beta release:
- Prepended `SecurityCenter` prefix to all single / simple model names.
- Corrected the format of all `Guid` type properties / parameters.
- Corrected the format of all `ResourceIdentifier` type properties / parameters.
- Corrected the format of all `AzureLocation` type properties / parameters.
- Corrected all acronyms that don't follow [.NET Naming Guidelines](https://learn.microsoft.com/dotnet/standard/design-guidelines/naming-guidelines).
- Corrected the suffix of `DateTimeOffset` properties / parameters.
- Optimized the name of some models and functions.

### Other Changes

- Upgraded dependent Azure.ResourceManager to 1.3.1.
- Optimized the implementation of methods related to tag operations.

## 1.0.0-beta.1 (2022-08-29)

### Breaking Changes

New design of track 2 initial commit.

### Package Name

The package name has been changed from `Microsoft.Azure.Management.SecurityCenter` to `Azure.ResourceManager.SecurityCenter`.

### General New Features

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
