# Release History

## 1.5.0-beta.3 (2026-12-11)

### Features Added

- Upgraded api-version to `2026-11-01-preview`.
- Added server protection settings support for logical servers (`ServerProtectionSettingsResource`) and managed instances (`ManagedInstanceServerProtectionSettingsResource`).
- Added recovery resources for restorable dropped managed instances (`RestorableDroppedManagedInstanceResource`), their databases (`RestorableDroppedManagedDatabaseFromDroppedManagedInstanceResource`), and dropped-instance backup short-term retention policies (`ManagedDatabaseFromDroppedManagedInstanceBackupShortTermRetentionPolicyResource`).
- Added reader endpoint management (`ReaderEndpointResource`) and database reader-endpoint listing (`SqlDatabaseResource.GetReaderEndpoints`/`GetReaderEndpointsAsync`).
- Added enable and disable operations on `SqlServerAzureADAdministratorResource` along with administrator status reporting (`SqlExternalAdministratorStatus`).
- Added database top-query, query-text, and query-statistics operations (`GetTopQueries`, `GetQueryTexts`, `GetQueryStatistics`) on `SqlDatabaseResource`, and distributed availability group database operation tracking (`DistributedAvailabilityGroupDatabaseOperationResource`).

### Other Changes

- Updated `IsGeneralPurposeV2` documentation to reflect the `2026-11-01` restriction that prevents creating a GPv1 managed instance or changing an existing managed instance to GPv1.

## 1.5.0-beta.2 (2026-11-06)

### Features Added

- Upgraded api-version to 2026-08-01-preview.

## 1.5.0-beta.1 (2026-09-23)

### Features Added

- Upgraded api-version to 2025-08-01-preview.

## 1.4.0 (2026-04-09)

### Features Added

- Upgraded api-version to 2025-01-01.

### Other Changes

- Upgraded dependent Azure.Core to 1.52.0
- Upgraded dependent Azure.ResourceManager to 1.14.0

## 1.4.0-beta.3 (2025-07-31)

### Features Added

- Upgraded api-version tag to 'package-preview-2024-11-01-preview'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/0d68729fe5000a0e7dcdccd2c5f5e6e712f901a9/specification/sql/resource-manager/readme.md.

## 1.4.0-beta.2 (2025-07-30)

### Features Added

- Make `Azure.ResourceManager.Sql` AOT-compatible.

### Other Changes

- Marked all classes and methods that are dependent on the retiring 2014-04-01 API version as obsolete. Further information at https://learn.microsoft.com/rest/api/sql/retirement.

## 1.4.0-beta.1 (2025-05-14)

### Features Added

- Upgraded api-version tag to 'package-preview-2024-05'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/8c2c4da647cc9dbe6317a5961138fd058ed78401/specification/sql/resource-manager/readme.md.

## 1.3.0 (2025-05-01)

### Features Added

- Upgraded api-version tag to 'package-2023-08'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/8c2c4da647cc9dbe6317a5961138fd058ed78401/specification/sql/resource-manager/readme.md.

## 1.3.0-beta.10 (2025-03-11)

### Features Added

- Exposed `JsonModelWriteCore` for model serialization procedure.

## 1.3.0-beta.9 (2024-07-15)

### Features Added

- Upgraded api-version tag to latest 'composite-v5'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/f45a76fc39f033947ed12faf4b6416e1e19724cd/specification/sql/resource-manager/readme.md.

### Other Changes

- Upgraded Azure.Core from 1.39.0 to 1.40.0

## 1.3.0-beta.8 (2024-05-07)

### Bugs Fixed

- Fixed bicep serialization of flattened properties.

## 1.3.0-beta.7 (2024-04-29)

### Features Added

- Added `ArmOperation.Rehydrate` and `ArmOperation.Rehydrate<T>` static methods to rehydrate a long-running operation.

## 1.3.0-beta.6 (2024-03-26)

### Features Added

- Added experimental Bicep serialization.

## 1.3.0-beta.5 (2024-02-08)

### Features Added

- Enabled the new model serialization by using the System.ClientModel, refer this [document](https://aka.ms/azsdk/net/mrw) for more details.
- Added TLS 1.3 to list of valid TLS versions. Also created custom classes needed since the type of MinimalTlsVersion was changed from String to Enum.

## 1.3.0-beta.4 (2023-11-21)

### Features Added

- Enabled mocking for extension methods, refer this [document](https://aka.ms/azsdk/net/mocking) for more details.

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to 1.9.0.

## 1.3.0-beta.3 (2023-09-25)

### Features Added

- Unhide the `IsIPv6Enabled` parameter for server creation and updating.

### Other Changes

- Upgraded API version of Servers to `2023-02-01-preview`.

## 1.3.0-beta.2 (2023-07-31)

### Features Added

- Supported Sql Elastic Pool creation and update with `PreferredEnclaveType`.

## 1.3.0-beta.1 (2023-05-31)

### Features Added

- Enabled the model factory feature for model mocking, more information can be found [here](https://azure.github.io/azure-sdk/dotnet_introduction.html#dotnet-mocking-factory-builder).
- Added support for `ManagedInstanceServerConfigurationOption`, `ManagedInstanceStartStopSchedule` and `ManagedLedgerDigestUpload` resources.
- Added `filter` and `expand` parameters to `Get` and `Exists` methods of `RestorableDroppedDatabaseCollection` and `SqlDatabaseCollection`.
- Added `filter` and `expand` parameters to `Get` methods of `RestorableDroppedDatabaseResource` and `SqlDatabaseResource`.
- Added `RevalidateDatabaseEncryptionProtector` and `RevertDatabaseEncryptionProtector` methods to `SqlDatabaseResource`.

### Other Changes

- Upgraded dependent Azure.Core to 1.32.0.
- Upgraded dependent Azure.ResourceManager to 1.6.0.
- Upgraded API version of Instance Failover Groups to `2022-05-01-preview`.
- Upgraded API version of Transparent Data Encryptions to `2022-08-01-preview`.
- Upgraded API version of Servers to `2022-08-01-preview`.
- Upgraded API version of Managed Instances to `2022-08-01-preview`.
- Upgraded API version of Restorable Dropped Databases to `2022-08-01-preview`.
- Upgraded API version of Managed Database Restore Details to `2022-05-01-preview`.
- Upgraded API version of Managed Databases to `2022-05-01-preview`.
- Upgraded API version of Databases to `2022-08-01-preview`.

## 1.2.0 (2023-01-16)

### Features Added

- Supported Sql Database creation and update with `PreferredEnclaveType`.
- Added methods `StartMove`, `CancelMove` and `CompleteMove` in ManagedDatabaseResource.
- Added method `GetSynapseLinkWorkspaces` in SqlDatabaseResource.
- Added new resources for Database SqlVulnerability Assessment related APIs.
- Added new resources for Server SqlVulnerability Assessment related APIs.

### Other Changes

- Upgraded API version of Sql Database to 2022-05-01-preview.
- Upgraded API version of Virtual Cluster to 2022-05-01-preview.
- Upgraded API version of Managed Instance Dtc to 2022-05-01-preview
- Upgraded API version of Managed Database to 2022-02-01-preview.
- Upgraded API version of Managed Database Restore Detail to 2022-02-01-preview.
- Upgraded API version of Sql Server DevOps Auditing Setting to 2022-02-01-preview.

## 1.1.0 (2022-11-11)

### Features Added

- Added new resources for Managed Instance AdvancedThreatProtection APIs.

### Other Changes

- Obsolete tag methods in `RestorableDroppedDatabaseResource` and `RestorableDroppedManagedDatabaseResource`.
- Marked some extension methods to get resources as `EditorBrowsableState.Never`, added corresponding methods that return resource data.

## 1.0.0 (2022-07-21)

This release is the first stable release of the Azure Sql management library.

### Features Added

- Added Update methods in resource classes.

### Breaking Changes

Polishing since last public beta release:
- Prepended `Sql` prefix to all single / simple model names.
- Corrected the format of all `Guid` type properties / parameters.
- Corrected the format of all `ResourceIdentifier` type properties / parameters.
- Corrected the format of all `ResouceType` type properties / parameters.
- Corrected the format of all `ETag` type properties / parameters.
- Corrected the format of all `AzureLocation` type properties / parameters.
- Corrected the format of all binary type properties / parameters.
- Corrected all acronyms that not follow [.Net Naming Guidelines](https://learn.microsoft.com/dotnet/standard/design-guidelines/naming-guidelines).
- Corrected enumeration name by following [Naming Enumerations Rule](https://learn.microsoft.com/dotnet/standard/design-guidelines/names-of-classes-structs-and-interfaces#naming-enumerations).
- Corrected the suffix of `DateTimeOffset` properties / parameters.
- Corrected the name of interval / duration properties / parameters that end with units.
- Optimized the name of some models and functions.

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to 1.2.0
- Upgraded dependent `Azure.Core` to 1.25.0

## 1.0.0-beta.5 (2022-06-08)

### Features Added

- Added Update methods in resource classes.

### Breaking Changes

- Renamed private endpoint resource names with `Sql` prefix.
- Renamed `PrivateLinkServiceConnectionState` properties to `ConnectionState`.

### Bugs Fixed

- Fixed wrong API version for Databases and ReplicationLinks operations.

## 1.0.0-beta.4 (2022-04-08)

### Breaking Changes

- Simplify `type` property names.
- Normalized the body parameter type names for PUT / POST / PATCH operations if it is only used as input.

### Other Changes

- Upgrade dependency to Azure.ResourceManager 1.0.0

## 1.0.0-beta.3 (2022-03-31)

### Breaking Changes

- Now all the resource classes would have a `Resource` suffix (if it previously does not have one).
- Renamed some models to more comprehensive names.
- `bool waitForCompletion` parameter in all long running operations were changed to `WaitUntil waitUntil`.
- All properties of the type `object` were changed to `BinaryData`.
- Removed `GetIfExists` methods from all the resource classes.

## 1.0.0-beta.2 (2021-12-28)

### Features Added

- Added `CreateResourceIdentifier` for each resource class
- Class `DeletedServerCollection`, `InstanceFailoverGroupCollection`, `SqlTimeZoneCollection`, `ServerTrustGroupCollection`, `SubscriptionUsageCollection`, `ResourceGroupLongTermRetentionBackupCollection`, `SubscriptionLongTermRetentionBackupCollection`, `ResourceGroupLongTermRetentionManagedInstanceBackupCollection` and `SubscriptionLongTermRetentionManagedInstanceBackupCollection` now implements `IEnumerable<T>` and `IAsyncEnumerable<T>`.

### Breaking Changes

- Renamed `CheckIfExists` to `Exists` for each resource collection class
- Renamed `Get{Resource}ByName` to `Get{Resource}AsGenericResources` in `SubscriptionExtensions`
- Constructor of `DeletedServerCollection`, `InstanceFailoverGroupCollection`, `SqlTimeZoneCollection`, `ServerTrustGroupCollection` and `SubscriptionUsageCollection` no longer accept `locationName` as their first parameter.
- Constructor of `ResourceGroupLongTermRetentionBackupCollection` and `SubscriptionLongTermRetentionBackupCollection` no longer accept `locationName`, `longTermRetentionServerName` and `longTermRetentionDatabaseName` as its first three parameters.
- Constructor of `ResourceGroupLongTermRetentionManagedInstanceBackupCollection` and `SubscriptionLongTermRetentionManagedInstanceBackupCollection` no longer accept `locationName`, `managedInstanceName` and `databaseName` as its first three parameters.
- Method `GetInstanceFailoverGroups` and `GetServerTrustGroups` in `ResourceGroupExtensions` now accepts an extra parameter `locationName`.
- Method `GetResourceGroupLongTermRetentionBackups` in `ResourceGroupExtensions` now accepts three extra parameters `locationName`, `longTermRetentionServerName` and `longTermRetentionDatabaseName`.
- Method `GetResourceGroupLongTermRetentionManagedInstanceBackups` in `ResourceGroupExtensions` now accepts three extra parameters `locationName`, `managedInstanceName` and `databaseName`.
- Method `GetDeletedServers`, `GetSqlTimeZones` and `GetSubscriptionUsages` now accepts an extra parameter `locationName`.
- Method `GetSubscriptionLongTermRetentionBackups` now accepts three extra parameters `locationName`, `longTermRetentionServerName` and `longTermRetentionDatabaseName`.
- Method `GetSubscriptionLongTermRetentionManagedInstanceBackups` now accepts three extra parameters `locationName`, `managedInstanceName` and `databaseName`.

### Bugs Fixed

- Fixed comments for `FirstPageFunc` of each pageable resource class

## 1.0.0-beta.1 (2021-12-03)

### Breaking Changes

New design of track 2 initial commit.

### Package Name

The package name has been changed from `Microsoft.Azure.Management.Sql` to `Azure.ResourceManager.Sql`.

### General New Features

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
