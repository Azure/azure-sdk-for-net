# Release History

## 1.0.0-beta.3 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.0.0-beta.2 (2026-12-10)

### Features Added

- Added system-assigned managed identity support to `WorkloadSpaceData` and `WorkloadSpacePatch` through `Azure.ResourceManager.Models.ManagedServiceIdentity`. Supported identity types are `ManagedServiceIdentityType.SystemAssigned` and `ManagedServiceIdentityType.None` (leave `UserAssignedIdentities` unset).
- Added workload space readiness and aggregate dependency status through `WorkloadSpaceProperties.State` and `WorkloadSpaceProperties.OperationStatus`, including runtime binding, runtime link, and capability dependency status.
- Added runtime readiness (`RuntimeState`) and ownership (`RuntimeOwnership`) status, capability readiness (`WorkloadCapabilityState`) and diagnostic messages, and the `RuntimeEgressMode.ServiceManaged` option.
- Added `RuntimeLinkProperties.SubnetResourceId` to configure a dedicated managed virtual node pool subnet for runtime links.
- Added the `WorkloadCapabilityKind.PodSnapshotRestore` capability and capability-specific settings through `WorkloadCapabilityProperties.Settings` and `CapabilityUpdateProperties.Settings`.

### Other Changes

- `RuntimeBindingData`, `RuntimeLinkData`, and `WorkloadCapabilityData` now derive from `ResourceData` instead of `TrackedResourceData`. These child resources no longer expose `Location` or `Tags`; configure location and tags on the parent workload space instead. Their patch models no longer expose `Tags`, and their resource clients no longer expose `AddTag`, `SetTags`, or `RemoveTag` methods or their asynchronous variants.
- Replaced the location-based child-resource constructors with `RuntimeBindingData(RuntimeBindingProperties properties, RuntimeBindingKind kind)`, `RuntimeLinkData(RuntimeLinkProperties properties)`, and `WorkloadCapabilityData(WorkloadCapabilityProperties properties, WorkloadCapabilityKind kind)`. Supply the required properties and kind when creating these models.
- Replaced `WorkloadCapabilityProperties(WorkloadCapabilityVersionPolicy versionPolicy)` with a parameterless constructor. Set `VersionPolicy` through the property initializer instead; the property is now nullable.
- Removed `WorkloadCapabilityProperties.EffectiveVersion` (and its corresponding parameter from `ArmComputeWorkloadManagerModelFactory.WorkloadCapabilityProperties`).
- Moved `WorkloadSpaceData.WorkloadSpaceProvisioningState` to `WorkloadSpaceData.Properties.ProvisioningState`.
- Moved `WorkloadCapabilityPatch.CapabilityUpdateVersionPolicy` to `WorkloadCapabilityPatch.Properties.VersionPolicy`. Initialize `Properties` with a `CapabilityUpdateProperties` instance when updating the version policy or settings.
- Updated the corresponding `ArmComputeWorkloadManagerModelFactory` method signatures to match the changed resource and patch models.

## 1.0.0-beta.1 (2026-10-08)

### Features Added

- Initial release of the Azure Resource Manager Compute Workload Manager client library for .NET.
