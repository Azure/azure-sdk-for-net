# Release History

## 1.0.0-beta.2 (2026-12-17)

### Breaking Changes

- Renamed `ClusterVersionDetails.SupportExpireOn` to `SupportExpiresOn`.
- Renamed `ServiceFabricCluster.UpgradePauseStartOn` and `ServiceFabricCluster.UpgradePauseEndOn` to `UpgradePauseStartsOn` and `UpgradePauseEndsOn`.
- `ClusterVersionDetails.CodeVersion`, `ClusterVersionDetails.Environment`, and `ClusterVersionDetails.SupportExpiresOn` are now read-only (setters removed). `ClusterVersionDetails` is only used by the output-only `ServiceFabricCluster.AvailableClusterVersions` property.
- When used with `Azure.Provisioning` 1.7.0-beta.2 or later, literal `BinaryData` values of `ClusterCertificateDescription.Thumbprint`, `ClusterClientCertificateCommonName.CertificateIssuerThumbprint`, `ClusterClientCertificateThumbprint.CertificateThumbprint`, `ClusterServerCertificateCommonName.CertificateIssuerThumbprint`, and `StatelessServiceProperties.MinInstancePercentage` are now emitted as base64-encoded strings of their bytes. With that `Azure.Provisioning` version, 1.0.0-beta.1 emitted valid UTF-8 values without a media type or with `application/json` through Bicep's `json()` function, emitted valid UTF-8 `text/vnd.microsoft.bicep` values as raw Bicep expressions, and rejected other values. `Azure.Provisioning` 1.6.0 doesn't support literal `BinaryData` values.
- The constructors of `NamedPartitionSchemeDescription`, `SingletonPartitionSchemeDescription`, `UniformInt64RangePartitionSchemeDescription`, `StatefulServiceProperties`, and `StatelessServiceProperties` now initialize the model, so a derived class's `DefineProvisionableProperties` override runs before the derived constructor body.

### Bugs Fixed

- Fixed a `SingletonPartitionSchemeDescription` assigned to `ServiceResourceProperties.PartitionDescription` being omitted from the Bicep output. It is now emitted as a `partitionDescription` with `partitionScheme: 'Singleton'`.
- Assigning `null` to `Parent` on `ServiceFabricApplication`, `ServiceFabricApplicationType`, `ServiceFabricApplicationTypeVersion`, or `ServiceFabricService` now clears the reference instead of emitting `parent: null`.

### Other Changes

- `ServiceResourceProperties` now derives from the new `ServiceResourcePropertiesBase` type, which declares the `CorrelationScheme`, `DefaultMoveCost`, `PlacementConstraints`, `ServiceLoadMetrics`, and `ServicePlacementPolicies` properties. These properties remain available on `ServiceResourceProperties` and its derived types.
- Bicep output now formats literal `UpgradeReplicaSetCheckTimeout` values on `ApplicationUpgradePolicy` and `ClusterUpgradePolicy` as ISO 8601 durations (for example, `PT5M` instead of `00:05:00`). Literal values of `ServiceFabricCluster.UpgradePauseStartsOn` and `UpgradePauseEndsOn`, and of the `StatefulServiceProperties` properties `ReplicaRestartWaitDuration`, `QuorumLossWaitDuration`, and `StandByReplicaKeepDuration`, are now converted to UTC and emitted with a `Z` suffix.
- `Parent` is no longer validated as required on new (non-existing) `ServiceFabricApplication`, `ServiceFabricApplicationType`, `ServiceFabricApplicationTypeVersion`, and `ServiceFabricService` resources. When it is unset, the resource is emitted without a `parent` property instead of failing validation, so its `Name` must be the fully qualified child resource name.
- Upgraded the `Azure.Provisioning` dependency from 1.5.0 to 1.6.0.

## 1.0.0-beta.1 (2026-07-10)

### Features Added

- Initial preview of `Azure.Provisioning.ServiceFabric`.
