# Release History

## 1.22.0-beta.2 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.22.0-beta.1 (2026-12-24)

### Features Added

- Upgraded the default service API version from `2026-10-01` to `2026-10-15-preview`.
- `NetAppElastic*` and `NetAppActiveDirectoryConfig*` resources and collections now call the service with `2026-10-15-preview`; in `1.21.0-beta.1` and `1.21.0` they threw `NotSupportedException`.
- Added `NetAppExternalClusterResource`, `NetAppExternalSvmResource`, `NetAppClusterPeerResource`, `NetAppSvmPeerResource`, `NetAppExternalCacheResource`, and `NetAppExternalCacheConnectionResource`, along with their collections and supporting models (including `NetAppExternalCacheConnectionSetupInformation`, `NetAppExternalClusterPatchProperties`, `NetAppKeyVaultClusterPeerPassphraseProperties`, and `NetAppKeyVaultClusterPeerPassphrasePatchProperties`), for external ONTAP clusters, storage virtual machines, peering, and external caching.
- Added `NetAppApplicationType.Custom` and `WorkloadApplicationType` (`NetAppVolumeWorkloadApplicationType`) to `NetAppVolumeData` and `NetAppVolumeGroupVolume`.
- Added `GeoNamespaceOriginVolume` (`NetAppOriginVolumeState`) and `AsyncDirectoryDelete` (`AsyncDirectoryDelete`) to `NetAppVolumeData`, `NetAppVolumePatch`, and `NetAppVolumeGroupVolume`.
- Added `UserAssignedIdentity` to `CertificateKeyVaultDetails` and `CredentialsKeyVaultDetails` for user-assigned managed identity access to Key Vault-backed bucket certificates and credentials.

### Breaking Changes

- Renamed preview types shipped in `1.21.0-beta.1` to align with Azure SDK naming conventions:
  - `ExternalSvmCollection`, `ExternalSvmData`, `ExternalSvmPatch`, `ExternalSvmProperties`, and `ExternalSvmResource` → `NetAppExternalSvmCollection`, `NetAppExternalSvmData`, `NetAppExternalSvmPatch`, `NetAppExternalSvmProperties`, and `NetAppExternalSvmResource`.
  - `SvmPeerCollection`, `SvmPeerData`, `SvmPeerProperties`, `SvmPeerResource`, `SvmPeerStatus`, and `SvmPeerType` → `NetAppSvmPeerCollection`, `NetAppSvmPeerData`, `NetAppSvmPeerProperties`, `NetAppSvmPeerResource`, `NetAppSvmPeerStatus`, and `NetAppSvmPeerType`.
  - `OriginVolume` → `NetAppOriginVolumeState` (updating `GeoNamespaceOriginVolume` on `NetAppVolumeData`, `NetAppVolumePatch`, and `NetAppVolumeGroupVolume`).
  - `NetAppExternalCacheConnectionSetupInfo` → `NetAppExternalCacheConnectionSetupInformation` (updating `SetupInformation` on `NetAppExternalCacheConnectionProperties`).
  - `NetAppExternalClusterUpdateProperties` → `NetAppExternalClusterPatchProperties` (updating `Properties` on `NetAppExternalClusterPatch`).
- Renamed preview resource accessors and extension methods shipped in `1.21.0-beta.1` to match the renamed types:
  - `GetExternalSvms`, `GetExternalSvm`, and `GetExternalSvmAsync` on `NetAppExternalClusterResource` → `GetNetAppExternalSvms`, `GetNetAppExternalSvm`, and `GetNetAppExternalSvmAsync`.
  - `GetSvmPeers`, `GetSvmPeer`, and `GetSvmPeerAsync` on `NetAppClusterPeerResource` → `GetNetAppSvmPeers`, `GetNetAppSvmPeer`, and `GetNetAppSvmPeerAsync`.
  - `GetExternalSvmResource` and `GetSvmPeerResource` on `NetAppExtensions` and `MockableNetAppArmClient` → `GetNetAppExternalSvmResource` and `GetNetAppSvmPeerResource`.
  - Updated the corresponding `ArmNetAppModelFactory` factory methods to match the renamed types and parameters.
- Renamed `UserAssignedIdentityResourceId` to `UserAssignedIdentity` on `NetAppKeyVaultClusterPeerPassphraseProperties` and `NetAppKeyVaultClusterPeerPassphrasePatchProperties` (and their `ArmNetAppModelFactory` factory methods).

### Bugs Fixed

- Fixed `LargeVolumeType.ExtraLargeVolume7Dot2PiB` to serialize and deserialize with the service wire value `"PremExtraLargeVolume7Dot2PiB"` instead of `"ExtraLargeVolume7Dot2PiB"`.
- Fixed request serialization and response deserialization for `LdapServerType` and `BreakthroughMode` on volume and volume-group models.

## 1.21.0 (2026-12-24)

### Features Added

- Upgraded to Microsoft.NetApp API version 2026-10-01.

## 1.21.0-beta.1 (2026-11-30)

### Features Added

- Upgraded the default service API version from `2026-09-01` to `2026-09-15-preview`.
- Added `NetAppApplicationType.Custom` for custom volume groups containing 2 to 12 data volumes, retaining the service wire value `"CUSTOM"`.
- Added `WorkloadApplicationType` properties of type `NetAppVolumeWorkloadApplicationType` to `NetAppVolumeData` and `NetAppVolumeGroupVolume` for identifying volume workloads.

### Bugs Fixed

- Fixed `LargeVolumeType` and `Language` request serialization and response deserialization on volume and volume-group models.

## 1.20.0 (2026-11-24)

### Features Added

- Upgraded the default service API version to `2026-09-01`. Subvolume operations continue to use `2026-08-01` by default.

### Breaking Changes

- The `2026-09-01` service API no longer exposes the geographic namespace origin, asynchronous directory deletion, or bucket Key Vault user-assigned identity settings from `2026-08-15-preview`.
- The wire value of `NetAppLdapServerType.OpenLdap` is now `OpenLdap` rather than `OpenLDAP`, matching the service specification.

### Other Changes

- Marked the legacy subvolume types, operations, volume properties, and model factory overloads as obsolete. They remain callable for existing applications.
- Marked the legacy Entra ID configuration models, account properties, and model factory overloads as obsolete. They remain callable with a service API version that supports Entra ID configuration.

## 1.20.0-beta.1 (2026-10-30)

### Features Added

- Upgraded api-version to `2026-08-15-preview`.
- Added `ExternalClusterResource` and `ExternalSvmResource`, together with their collections and models, for external NetApp ONTAP clusters and storage virtual machines.
- Added `ClusterPeerResource` and `SvmPeerResource`, together with their collections and models, for cluster and storage virtual machine peering.
- Added `ExternalCacheResource` and `ExternalCacheConnectionResource`, together with their collections and models, for external caches and cache connections between external and Azure NetApp Files volumes.
- Added `GeoNamespaceOriginVolume` to `NetAppVolumeData`, `NetAppVolumePatch`, and `NetAppVolumeGroupVolume`, with the `OriginVolume` enum for geographic namespace origin settings.
- Added asynchronous directory deletion settings through `AsyncDirectoryDelete` and `AsyncDirectoryDeleteStatus` on volume and volume-group models.
- Added SMB opportunistic locking settings through `SmbOplocks` on volume, volume-group, and `NetAppSmbSettings` models.
- Added `UserAssignedIdentity` to `CertificateKeyVaultDetails` and `CredentialsKeyVaultDetails` for user-assigned managed identity access to Key Vault-backed bucket certificates and credentials.

### Bugs Fixed

- Fixed account and account-patch Entra ID configuration property forwarding and JSON serialization, including nested Key Vault settings.

## 1.19.0 (2026-10-20)

### Features Added

- Upgraded api-version to `2026-08-01`.
- Expanded `LdapConfiguration` and `LdapConfigurationPatch` with bind authentication, DNS servers, distinguished names, LDAP port, and Key Vault-backed bind password settings.
- Added `BindPasswordKeyVaultConfig` and `BindPasswordKeyVaultConfigPatch` models.
- Added `BindAuthenticationLevel` and `SecureLdapType` enums for LDAP authentication and secure LDAP configuration.
- Added the `Canceled` member to `NetAppProvisioningState`.
- Added `RefreshLdapBindPassword` and `RefreshLdapBindPasswordAsync` operations to `NetAppAccountResource`.

### Bugs Fixed

- Preserved the existing `NetAppAccountPatch.Encryption` and `NetAppAccountPatch.ActiveDirectories` property types and `NfsV4IdDomain` property name when generating from TypeSpec.
- Preserved explicit-null NFSv4 ID domain updates and their serialization round-trips.
- Restored mutable empty tags when Elastic resource model factories receive omitted or null tags.
- Restored collection interface enumeration through overridden listing methods, including cancellation-token forwarding.

## 1.19.0-beta.2 (2026-08-27)

### Features Added

- Upgraded api-version to `2026-06-15-preview`. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/main/specification/netapp/resource-manager/Microsoft.NetApp/NetApp/readme.md.
- Added `SecureLdapType` support to `LdapConfiguration` and `LdapConfigurationPatch`.

### Breaking Changes

- Changed the `ArmNetAppModelFactory.LdapConfiguration` and `ArmNetAppModelFactory.LdapConfigurationPatch` factory methods to accept `SecureLdapType` instead of `bool` for the LDAP security setting.

## 1.19.0-beta.1 (2026-08-12)

### Features Added

- Upgraded api-version to `2026-05-15-preview`. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/main/specification/netapp/resource-manager/Microsoft.NetApp/NetApp/readme.md.
- Added LDAP bind password refresh support to `NetAppAccountResource`.
- Expanded `LdapConfiguration` and `LdapConfigurationPatch` with bind authentication, Key Vault-backed bind password, DNS server, distinguished name, and LDAP port settings.
- Added user-assigned managed identity support to certificate and credential Key Vault configurations for Bucket resources.

## 1.18.0 (2026-07-15)

### Features Added

- Upgraded api-version to `2026-05-01`.
- Added `BreakThroughMode` property to `VolumeProperties`.

## 1.18.0-beta.1 (2026-06-30)

### Features Added

- Upgraded api-version to `2026-04-15-preview`. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/main/specification/netapp/resource-manager/Microsoft.NetApp/NetApp/readme.md.
- Added first-class Active Directory configuration resource support, including `NetAppActiveDirectoryConfigResource`, `NetAppActiveDirectoryConfigCollection`, and related create, update, get, and list operations.
- Added first-class Elastic resource support, including `NetAppElasticAccountResource`, `NetAppElasticCapacityPoolResource`, `NetAppElasticVolumeResource`, `NetAppElasticSnapshotPolicyResource`, `NetAppElasticSnapshotResource`, `NetAppElasticBackupVaultResource`, `NetAppElasticBackupPolicyResource`, and `NetAppElasticBackupResource`, together with their related models and operations.
- Added account-level LDAP and Entra ID configuration models, including `LdapConfiguration`, `LdapConfigurationPatch`, `BindPasswordAkvConfig`, `BindPasswordAkvConfigPatch`, `EntraIdConfig`, and `EntraIdConfigPatch`.
- Added new supporting Elastic and NetApp models and enums, including `CheckElasticResourceAvailabilityResult`, `CheckElasticVolumeFilePathAvailabilityContent`, `BreakthroughMode`, `BindAuthenticationLevel`, `LargeVolumeType`, and related Elastic policy, encryption, protocol, snapshot, and availability types.

### Breaking Changes

- Preview account configuration and patch APIs were reshaped to align with the `2026-04-15-preview` service contract. Code using preview-only `NetAppAccountPatch`, LDAP, Entra ID, Active Directory configuration, or Elastic resource types may need to be updated.

### Other Changes

- Refreshed generated models, resource operations, and samples to align with the latest preview service definitions.

## 1.17.0 (2026-06-23)

### Features Added

- Upgraded api-version to 2026-04-01. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/main/specification/netapp/resource-manager/Microsoft.NetApp/NetApp/readme.md.
- Added `FileAccessLogs` property to `CacheProperties`.

### Breaking Changes

- Cache operation return type changes: Method `NetAppCacheResource.PoolChange()` now returns `Operation<NetAppCacheResource>` instead of `Operation`
- Cache operation return type changes: Method `NetAppCacheResource.ResetSmbPassword()` now returns `Operation<NetAppCacheResource>` instead of `Operation`
- Some legacy Elastic and Active Directory compatibility APIs are now runtime compatibility stubs. These members are kept for source compatibility but throw `NotSupportedException` when invoked.
- Impacted compatibility areas include Elastic compatibility APIs, `NetAppActiveDirectoryConfig*`, `EntraId*`, `CheckElastic*`, and `LdapConfiguration` related compatibility types.

## 1.16.1 (2026-06-09)

### Features Added

- Make `Azure.ResourceManager.NetApp` AOT-compatible.

## 1.16.0 (2026-05-01)

### Features Added

- Upgraded api-version tag from 'package-2025-12-01' to 'package-2026-01-01'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/c5044e9d381c2bf1b3119011b4696e777f819f76/specification/netapp/resource-manager/Microsoft.NetApp/NetApp/readme.md.
- Added `NetAppBucketResource` and related bucket models, including credential generation and Key Vault integration support.
- Added `NetAppCacheResource` for NetApp cache scenarios.
- Added `NetAppSecretPassword` model and Key Vault-backed credential models (e.g., `CertificateKeyVaultDetails`, `CredentialsKeyVaultDetails`, `EntraIdKeyVaultConfig`, `EntraIdKeyVaultConfigPatch`).
- Added `NetAppDayOfWeek` enum and additional supporting models and enums (e.g., file system user, NFS user, SMB settings, peering passphrases, origin cluster information, change-zone content; policy/encryption/credential/breakthrough/volume-size/snapshot/Kerberos/global-file-locking/large-volume/SMB-encryption/CIFS-change-notify/write-back/LDAP/certificate-conflict/snapshot-directory-visibility/external-replication enums).

## 1.16.0-beta.2 (2026-03-26)

### Breaking Changes

- Renaming of models to align with the Azure SDK naming convention:
Added NetApp prefix to models: CacheResource, BucketResource, NetAppBucketResource, ActiveDirectoryConfigResource, SecretPassword, NetAppSecretPassword, LdapConfiguration, DayOfWeek renamed to NetAppDayOfWeek,
FileSystemUser, NfsUser, SmbSettings, PeeringPassphrases, OriginClusterInformation, ChangeZoneContent
- Added NetApp prefix to Enums: PolicyStatus, EncryptionState, CredentialsStatus, BreakthroughMode, VolumeSize, SnapshotUsage, KerberosState, GlobalFileLockingState, LargeVolumeType, SmbEncryptionState, CifsChangeNotifyState,
EnableWriteBackState, LdapServerType, LdapState, OnCertificateConflictAction, SnapshotDirectoryVisibility, ExternalReplicationSetupStatus
- Standardized AKV abbreviation in models CertificateAkvDetails renamed to CertificateKeyVaultDetails, CredentialsAkvDetails renamed to CredentialsKeyVaultDetails, EntraIdAkvConfig renamed to EntraIdKeyVaultConfig, EntraIdAkvConfigPatch renamed to EntraIdKeyVaultConfigPatch
- Renamed KeyPairExpiry to KeyPairExpiresOn in BucketGenerateCredentials

## 1.16.0-beta.1 (2026-03-23)

### Features Added

- Upgraded api-version tag from 'package-2025-12-01' to 'package-2025-12-15-preview'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/31c0f92613ba340053694ed55714a6f40f4fd7de/specification/netapp/resource-manager/Microsoft.NetApp/NetApp/readme.md.

### Other Changes

- Upgraded dependent `Azure.Core` to 1.51.1.
- Upgraded dependent `Azure.ResourceManager` to 1.14.0.

## 1.15.0 (2026-03-03)

### Features Added

- Upgraded api-version tag from 'package-2025-06-01' to 'package-2025-12-01'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/4b0af9ea3ddad4d6fc0c08572e00ee68679a213c/specification/netapp/resource-manager/Microsoft.NetApp/NetApp/readme.md.
- Added `RansomwareReport` resource support on `NetAppVolumeResource`, including `GetRansomwareReports`, `GetRansomwareReport`, and `ClearSuspects`.
- Added quota report support on `NetAppVolumeResource` with `GetQuotaReport` and `GetQuotaReportAsync`.
- Added `RansomwareProtection` to `VolumePropertiesDataProtection` and `VolumePatchPropertiesDataProtection`.
- Added models `ListQuotaReportResult`, `NetAppVolumeQuotaReport`, and `QuotaReportFilterContent`.
- Added models `RansomwareProtectionPatchSettings`, `RansomwareProtectionSettings`, `RansomwareReportProperties`, `RansomwareSuspects`, `RansomwareSuspectsClearContent`, and `SuspectFile`.
- Added enums `ActualRansomwareProtectionState`, `DesiredRansomwareProtectionState`, `RansomwareReportSeverity`, `RansomwareReportState`, `RansomwareSuspectResolution`, and `NetAppVolumeQuotaType`.

### Bugs Fixed

- Fixed debug-time quota resource validation to accept both account-scoped and location-scoped quota resource IDs.

## 1.15.0-beta.1 (2025-12-01)

### Features Added

- Upgraded api-version tag from 'package-2025-09-01' to 'package-2025-09-01-preview'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/1da0ccefea2127820defac6496bf4710c0902d78/specification/netapp/resource-manager/Microsoft.NetApp/NetApp/readme.md.
- Added `NetAppCache` resource type
- Added `ElasticAccount` resource type
- Added `ElasticPool` resource type
- Added `ElasticVolume` resource type
- Added `ElasticSnapshotPolicy` resource type
- Added `ElasticSnapshot` resource type
- Added `ElasticBackupVault` resource type
- Added `ElasticBackupPolicy` resource type
- Added `ElasticBackup` resource type
- Added `ActiveDirectory` resource type
- Added `RansomwareReport` resource type, Support for Advance AntiRansomware features
- Added `LdapConfiguration` to `NetAppAccountResource` to support LDAP configuration at account level
- Added `LargeVolumeType` to `NetAppVolumeResource` to support ExtraLargeVolumes

## 1.14.0 (2025-11-26)

### Features Added

- Upgraded api-version tag from 'package-2025-06-01' to 'package-2025-09-01'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/1da0ccefea2127820defac6496bf4710c0902d78/specification/netapp/resource-manager/Microsoft.NetApp/NetApp/readme.md.
- Added `ExcludeReplicationsFilter` to `GetReplicationsAsync` to filter out replications

## 1.13.0-beta.1 (2025-10-22)

### Features Added

- Upgraded api-version tag from 'package-2025-06-01' to 'package-2025-07-01-preview'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/c2c7ee70dea80830fe9ea94aed2cec6182c4e9e6/specification/netapp/resource-manager/readme.md.
- Added `Bucket` resource type
- Added `GetNetAppResourceQuotaLimitsAccountsAsync` to `NetAppAccountResource`

## 1.12.0 (2025-08-25)

### Features Added

- Upgraded api-version tag from 'package-2025-03-01' to 'package-2025-06-01'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/bf90cab9d5f6060ce1f7775ffac88ed8eda785ca/specification/netapp/resource-manager/readme.md.
- Added `customThroughputMibps` to `CapacityPoolData`
- Added Enum value `Flexible`  to `NetAppFileServiceLevel`
- Added `SplitCloneFromParent` to `NetAppVolumeResource` to convert clone volume to an independent volume
- Added `AcceptGrowCapacityPoolForShortTermCloneSplit` and read only property `InheritedSizeInBytes` to `NetAppVolumeData`

## 1.11.0 (2025-07-25)

### Features Added

- Upgraded api-version tag from 'package-2025-01-01' to 'package-2025-03-01'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/bf90cab9d5f6060ce1f7775ffac88ed8eda785ca/specification/netapp/resource-manager/readme.md.

## 1.10.0 (2025-05-06)

### Features Added

- Upgraded api-version tag from 'package-2024-09-01' to 'package-2025-01-01'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/d7a38bf0c0b5fbd9e893e05ad0a7dbee18ac3a8d/specification/netapp/resource-manager/readme.md.
- Added `GetNetAppResourceUsages` and `GetNetAppResourceUsage`
- Added `GetNetAppResourceUsages` and `GetNetAppResourceUsage`
- Added `FederatedClientId` to `NetAppEncryptionIdentity` to support Cross Tennant CMK
- Added `NfsV4IdDomain`, `MultiAdStatus` to `NetAppAccountData.cs`
- Added `DestinationReplications` to `NetAppReplicationObject`
- Added support for ANF Migration Assistant with operations `PeerExternalCluster`, `AuthorizeExternalReplication`, `FinalizeExternalReplication`, `PerformReplicationTransfer` on `NetAppVolumeResource`
- Added `IsLargeVolume` to  `NetAppBackupData`
- `IsRestoring` in `NetAppVolumeData` and `NetAppVolumeGroupVolume` is now a read only property indicating if volume is being resored

## 1.9.0 (2025-02-21)

### Features Added

- Upgraded api-version tag from 'package-2024-07' to 'package-2024-09-01'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/81330ee21a8300ad377eacbaaf16efabb91d56c0/specification/netapp/resource-manager/readme.md.
- Added `CoolAccessTiering` to `NetAppVolumePatch`, `NetAppVolumeData`, `NetAppVolumeGroupVolume`
- Added `TransitionToCmk` `ChangeKeyVault` and `GetKeyVaultStatus` to `NetAppAccountResource`

## 1.8.0 (2024-10-30)

### Features Added

- Upgraded api-version tag from 'package-2024-03' to 'package-2024-07'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/f37b54b187bac95237c62478a10b94e9cff236f3/specification/netapp/resource-manager/readme.md.
- Added support for external migration replication volumes with operations `PeerExternalClusterAsync`, `AuthorizeExternalReplicationAsync`, `PerformReplicationTransferAsync`, `FinalizeExternalReplicationAsync`
- Added `RemotePath` to `ReplicationObject`
- Added `AvailabilityZone` to `FilePathAvailabilityRequest`
- Added read-only property `EffectiveNetworkFeatures` to `Volume` `VolumeProperties` and `VolumeGroupVolumeProperties`
- Exposed `JsonModelWriteCore` for model serialization procedure.

## 1.7.0 (2024-08-16)

### Features Added

- Upgraded api-version tag from 'package-preview-2023-11' to 'package-2024-03'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/aa23ddc02b2b1c5a34c56a49d83b77c0a1aaa614/specification/netapp/resource-manager/readme.md.
- Added `ArmOperation.Rehydrate` and `ArmOperation.Rehydrate<T>` static methods to rehydrate a long-running operation.

### Other Changes

- Upgraded Azure.Core from 1.40.0 to 1.42.0

## 1.6.0 (2024-06-27)

### Features Added

- Upgraded api-version tag from 'package-netapp-2023-07-01' to 'package-netapp-2023-11-01'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/c54a97d08c5afd7dc04f87a5df65d9dc84c96159/specification/netapp/resource-manager/readme.md.

### Other Changes

- Upgraded Azure.Core from 1.36.0 to 1.38.0
- Upgraded Azure.ResourceManager from 1.9.0 to 1.10.2

## 1.5.0 (2024-03-15)

### Features Added

- Upgraded api-version tag from 'package-netapp-2023-05-01' to 'package-netapp-2023-07-01'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/ac74f8d5cf37351c5b26ecf2df17128d0408bd8e/specification/netapp/resource-manager/readme.md.

### Other Changes

- Upgraded Azure.Core from 1.36.0 to 1.38.0
- Upgraded Azure.ResourceManager from 1.9.0 to 1.10.2

## 1.5.0-beta.1 (2024-02-28)

### Features Added

- Enabled the new model serialization by using the System.ClientModel, refer this [document](https://aka.ms/azsdk/net/mrw) for more details.
- Upgraded api-version tag from 'package-netapp-2023-05-01' to 'package-preview-2023-05'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/f5aa38d3f04996bfab6b32dd7e61f02de0c81a7d/specification/netapp/resource-manager/readme.md.

### Other Changes

- Upgraded Azure.Core from 1.36.0 to 1.38.0
- Upgraded Azure.ResourceManager from 1.9.0 to 1.10.1

## 1.4.2 (2023-11-29)

### Features Added

- Enabled mocking for extension methods, refer this [document](https://aka.ms/azsdk/net/mocking) for more details.

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to 1.9.0.

## 1.4.1 (2023-11-07)

### Bugs Fixed

- Fixed serialization issue when VolumeSnapshotProperties.SnapshotPolicyId is empty string

## 1.4.0 (2023-10-19)

- Updated to support ANF api-version 2023-05-01

### Features Added

- Added `QueryNetworkSiblingSetNetAppResource` and `UpdateNetworkSiblingSetNetAppResource` to allow clients to query and update the Networking features for a Networking siblingset related to a ANF Volume
- Added `CoolAccessRetrievalPolicy` to `NetAppVolumePatch` and `NetAppVolumeData`, coolAccessRetrievalPolicy determines the data retrieval behavior from the cool tier to standard storage based on the read pattern for cool access enabled volumes.
- Added `SmbNonBrowsable` to `NetAppVolumePatch`, enables non browsable property for SMB Shares. Only applicable for SMB/DualProtocol volume
- Added `SmbAccessBasedEnumeration` to `NetAppVolumePatch`, Enables access based enumeration share property for SMB Shares. Only applicable for SMB/DualProtocol volume

## 1.3.0 (2023-08-15)

### Features Added

- Updated to support ANF api-version 2022-11-01
- Added `GetGetGroupIdListForLdapUser` to `NetAppVolumeResource` and `NetAppVolumeGroupVolume` to get a list of group Ids for a specific LDAP User
- Added `ActualThroughputMibps` to `NetAppVolumeData` to show actual throughput in MiB/s for auto qosType volumes calculated based on size and serviceLevel
- Added `OriginatingResourceId` to `NetAppVolumeData`, the Id of the snapshot or backup that the volume is restored from.
- Added `Identity` to `NetAppAccountPatch` the identity of the resource
- Added `IsSnapshotDirectoryVisible` to `NetAppVolumePatch`, if enabled (true) the volume will contain a read-only snapshot directory which provides access to each of the volume's snapshots
- Added `AcrossT2Value` to `NetAppVolumeStorageToNetworkProximity`, standard AcrossT2 storage to network connectivity.
- Added `AcrossT2Value`, `T1AndAcrossT2Value`, `T2AndAcrossT2Value`, `T1AndT2AndAcrossT2Value` to `RegionStorageToNetworkProximity` enum

## 1.2.0-beta.1 (2023-05-30)

### Features Added

- Enable the model factory feature for model mocking, more information can be found [here](https://azure.github.io/azure-sdk/dotnet_introduction.html#dotnet-mocking-factory-builder).

### Other Changes

- Upgraded dependent Azure.Core to 1.32.0.
- Upgraded dependent Azure.ResourceManager to 1.6.0.

## 1.1.0 (2023-04-04)

### Features Added

- Updated to support ANF api-version 2022-09-01
- Added `BackupRestoreFiles` to `NetAppVolumeResource` to restore the specified files from the specified backup to the active file system
- Added `BreakFileLocks` to `NetAppVolumeResource` to allow clients to break file locks on a volume
- Added `FileAccessLog` to `NetAppVolumeData`, a flag indicating whether file access logs are enabled for the volume, based on active diagnostic settings present on the volume.
- Added propperty `PreferredServersForLdapClient` to `NetAppAccountActiveDirectory`, a comma separated list of IPv4 addresses of preferred servers for LDAP client
- Added `VolumeRelocation` to `NetAppVolumeDataProtection`
- Added `DataStoreResourceId` to `NetAppVolumeGroupVolume`
- Added `Tags` property to NetAppVolumeQuotaRulePatch and `AddTag`, `RemoveTag` and `SetTags` to `NetAppVolumeQuotaResource`
- Added `RestoreFiles` for `NetAppVolumeBackupResource`

### Breaking Changes

- `NetAppVault` is no longer needed scheduled for deprecation
- `VaultId` is not longer needed it has been deprecated from `NetAppVolumeBackupConfiguration` in api-version 2022-09-01, but will continue to be supported in pervious api-verisons, 2022-05-01 and older

## 1.0.1 (2023-02-15)

### Other Changes

- Upgraded dependent `Azure.Core` to `1.28.0`.
- Upgraded dependent `Azure.ResourceManager` to `1.4.0`.

## 1.0.0 (2022-09-28)

This release is the first stable release of the NetApp Management client library.

### Features Added

- Upgrading to support new service api version 2022-05-01
- Added QueryRegionInfoNetAppResourceAsync
- NetAppAccount has new EncryptionKeySource
- NetAppAccount has new AccountEncryption properties, KeySource, KeyVaultProperties and Identity
- Added AccountEncryption KeySource changed to Enum
- Added RenewCredentialsAsync to NetAppAccountResource
- Added DisableShowmount and EncryptionKeySource to NetAppAccount
- Added CoolnessPeriod, CoolAccess to NetAppVolume and NetAppVolumePatch
- Added optional RelocateVolumeContent to NetAppVolume.RelocateAsync
- Added SmbAccessBasedEnumeration, smbNonBrowsable, keyVaultPrivateEndpointResourceId, deleteBaseSnapshot to NetAppVolumeData

### Breaking Changes

Polishing since last public beta release:
- Prepended `NetApp` prefix to all single / simple model names.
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
- Removed `location` from `NetAppVault`

### Other Changes

- Upgraded dependent Azure.ResourceManager to 1.3.1.
- Optimized the implementation of methods related to tag operations.

## 1.0.0-beta.1 (2022-08-18)

### Breaking Changes

New design of track 2 initial commit.

### Package Name

The package name has been changed from `Microsoft.Azure.Management.NetApp` to `Azure.ResourceManager.NetApp`.

### General New Features

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
