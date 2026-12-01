# Release History

## 1.0.0-beta.1 (Unreleased)

### Features Added

This is the first preview release of the Microsoft Azure Digital Assets management client library for .NET, generated from TypeSpec with API version `2025-09-01-preview`.

- Added `ZkpRollupResource` and `ZkpRollupCollection` to manage ZKP rollups.
- Added `ZkpRollupPartitionResource` and `ZkpRollupPartitionCollection` to manage rollup partitions.

### Breaking Changes

- Scope partition types as `ZkpRollupPartition*` and status types as `DigitalAssetsOperationalStatus` and `DigitalAssetsProvisioningState`. Rename `ValidUntil` to `ExpiresOn`; wire names remain unchanged.
- Replace `ZkpRollupIdentityUpdate` with the shared `ManagedServiceIdentity` for PATCH identity. Callers supply the identity type, which is serialized on update.

### Bugs Fixed

- Use `ResourceIdentifier` keys for user-assigned identity PATCH attachments while preserving null entries for attachment removal.

### Other Changes