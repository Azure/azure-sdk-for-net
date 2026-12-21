# Release History

## 1.3.0-beta.1 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.2.0 (2026-12-16)

### Features Added

The following capabilities are new since the `1.1.0` GA release and were introduced across the `1.2.0-beta.*` releases:

- Added support for bulk virtual machine creation through `LocationBasedBulkCreateResource` and `LocationBasedBulkCreateCustomResource`. Bulk creation supports shared VM configuration; custom bulk creation also supports explicit VM names or generated name prefixes and per-VM overrides.
- Added availability-zone placement policies, included and excluded zones, and extended-location targeting, with per-VM placement overrides for custom bulk creation.
- Added Spot VM configuration through `BulkActionVMProperties.Priority`, `BillingMaxPrice`, and `EvictionPolicy`.
- Added get and list operations for bulk-create resources, long-running operation polling, pageable per-VM operation status, and resolved VM details for custom bulk creation.
- Added capacity and placement recommendations for bulk start operations through `BulkActionExecutionParameterDetail.CapacityRecommendationSettings`, of type `BulkActionCapacityRecommendationSettings`. When a VM fails to start due to an allocation failure, recommendations are returned in `ComputeBulkOperationDetails.CapacityRecommendation`.
- Added optional VM guest-agent health verification after a start operation through `BulkActionExecutionParameterDetail.ShouldVerifyVmAgentHealth`.
- Added `BulkActionExecutionParameterDetail.AdditionalCreateParameters` for supplying additional create configuration.

### Breaking Changes

The following changes affect preview APIs available in the `1.2.0-beta.*` releases:

- Removed scheduled-action and occurrence APIs and their associated models from this release.
- Removed `BulkReimageOperation`, `BulkListOperationErrors`, and `BulkAcknowledgeOperationErrors`, their asynchronous counterparts, and their associated models from this release.
- Removed delete and cancel operations from `LocationBasedBulkCreateResource` and `LocationBasedBulkCreateCustomResource`, and removed `Tags` from `LocationBasedBulkCreateData` and `LocationBasedBulkCreateCustomData`.
- Removed the single-argument constructors and the `Resources` setters from `ExecuteStartContent`, `ExecuteDeallocateContent`, `ExecuteHibernateContent`, and `ExecuteDeleteContent`. Supply both `executionParameters` and `resources` when constructing these models.
- Removed the `ResourcesWithContext` properties from the execute-content models and the `ResourceWithContext` and `ResourcesWithContext` models. Use `UserRequestResources` through the execute-content models' `Resources` property instead.
- Updated the corresponding `ArmComputeBulkActionsModelFactory` methods to reflect the removed models and properties.
- Replaced BulkActions-specific image, security, additional capabilities, Windows configuration, and network profile models with shared Compute models. The shared Windows configuration uses closed enums for WinRM protocol and unattended settings.
- `BulkActionVMProperties` now uses Compute's `VirtualMachineStorageProfile`, `VirtualMachineOSDisk`, `VirtualMachineDataDisk`, `VirtualMachineOSProfile`, and `CapacityReservationProfile`. Use `CapacityReservation.CapacityReservationGroupId` and `OSProfile.RequireGuestProvisionSignal` in place of the previous flattened or renamed properties. Disk caching and OS type now use Compute's closed `CachingType` and `SupportedOperatingSystemType` enums.
- Bulk-create requests also use the shared Compute priority and eviction enums, scheduled events profile, and existing NIC reference. Set `VirtualMachineNetworkInterfaceReference.Primary` directly instead of `NetworkInterfaceReference.Properties.IsPrimary`.
- Renamed local bulk-create enum types to use singular names.
- Bulk-create security profiles now use Compute's `Azure.ResourceManager.Compute.Models.UefiSettings`. Set `IsVirtualTpmEnabled` on that type instead of `IsVTpmEnabled` on the former BulkActions model.
- Renamed bulk-create per-VM operation-status methods to `GetVirtualMachineOperationStatuses` and `GetVirtualMachineOperationStatusesAsync`. The separate subscription extensions `GetAsyncOperationStatus`, `GetBulkCreateAsyncOperationStatus`, and their `Async` variants are now internal. Use the `ArmOperation` returned by create or update to track completion.
- The `Placement` property on `LocationBasedBulkCreateData`, `LocationBasedBulkCreateCustomData`, and `BulkCreateCustomOverride` now uses Compute's `VirtualMachinePlacement` instead of `BulkActionsVirtualMachinePlacement`. `ZonePlacementPolicy` is a `string` instead of `ZonePlacementPolicyType`.
- The `Identity` property on bulk-create request data and per-VM overrides now uses `Azure.ResourceManager.Models.ManagedServiceIdentity` instead of `VirtualMachineIdentity`.
- Several properties now use SDK types instead of strings. For example, `CapacityReservation.CapacityReservationGroupId` uses `ResourceIdentifier`, `WinRMListener.CertificateUri` uses `Uri`, capacity recommendation `DesiredLocations` uses `IList<AzureLocation>`, and `CapacityRecommendationPlacementScore.Region` uses `AzureLocation?`.

### Other Changes

- Updated the client to target the stable service API version `2026-10-16` instead of `2026-10-06-preview`.
- Bulk-create requests send `SystemAssigned, UserAssigned` for combined managed identities so that VMs receive both identities.
- BulkActions leaves VM-profile validation to the service. A property or enum value exposed on a shared Compute type is not necessarily supported by the BulkActions API.

## 1.2.0-beta.5 (2026-10-14)

### Features Added

- Added `BulkActionsVirtualMachinePlacement` and the `ZonePlacementPolicyType` enum, surfaced as the `Placement` property on `LocationBasedBulkCreateData` and `LocationBasedBulkCreateCustomData`. Use `ZonePlacementPolicy` together with `IncludeZones` and `ExcludeZones` to constrain which zones a bulk operation may place VMs into.
- Added `ExtendedLocation` on `LocationBasedBulkCreateData` and `LocationBasedBulkCreateCustomData`, alongside the existing `Zones`, for targeting an extended location such as an Azure Edge Zone.
- Added per-VM `Zone`, `ExtendedLocation`, and `Placement` overrides on `BulkCreateCustomOverride`, which take precedence over the operation-level values. Leaving `Zone` unset keeps the operation-level `Zones`; setting it to an empty string requests a regional (non-zonal) VM.
- Added Spot settings on `BulkActionVMProperties`: `Priority`, `BillingMaxPrice`, and `EvictionPolicy`. Priority is now configured per VM through the compute profile.

### Breaking Changes

- Removed the `PriorityProfile` and `BulkCreateCustomPriorityProfile` models, along with the `PriorityProfile` properties on `BulkCreateProperties` and `BulkCreateCustomProperties`. Set `Priority`, `BillingMaxPrice`, and `EvictionPolicy` on `ComputeProfile.VirtualMachineProfile` (`BulkActionVMProperties`) instead.
- Removed `MinCapacity` from `BulkCreateProperties` and `BulkCreateCustomProperties`.
- Removed the `PartialFulfillmentPolicy`, `PartialFulfillmentMode`, and `PartialFulfillmentReason` models, along with the `PartialFulfillmentPolicy` properties on `BulkCreateProperties` and `BulkCreateCustomProperties`.
- Updated the corresponding `ArmComputeBulkActionsModelFactory` methods to drop the parameters for the removed properties and add the new ones.

### Other Changes

- The client continues to target API version `2026-10-06-preview`.

## 1.2.0-beta.4 (2026-09-27)

### Features Added

- Added `BulkListOperationErrors` and `BulkListOperationErrorsAsync` on `ResourceGroupResource`. The operation returns a pageable list of `ComputeBulkOperationResult` describing bulk operations that failed, and accepts an optional `lookbackInMinutes` parameter to bound how far back errors are reported.
- Added `BulkActionExecutionParameterDetail.AdditionalCreateParameters` for supplying additional create parameters to a bulk operation.

### Breaking Changes

- Removed `BulkCreateProperties.VmSizesProfile` and the `BulkCreateVmSizeProfile` model, and removed `BulkCreateCustomProperties.VmSizesProfile` and the `BulkCreateCustomVmSizeProfile` model. Specify the VM size through `ComputeProfile.VirtualMachineProfile.HardwareProfile.VmSize` instead.
- Removed the `BulkCreateCustomOverrideBase` model. Use `BulkCreateCustomOverridesProfile.Overrides` with `BulkCreateCustomOverride` instead.
- Removed the `ZoneAllocationPolicy`, `ZonePreference`, `BulkCreateCustomZoneAllocationPolicy`, `DistributionStrategy`, and `BulkCreateCustomDistributionStrategy` models, along with the `ZoneAllocationPolicy` properties on `BulkCreateProperties` and `BulkCreateCustomProperties`. Zone placement is no longer configurable from the client in this API version.
- Removed the `AllocationStrategy` and `BulkCreateCustomAllocationStrategy` models, along with the `AllocationStrategy` properties on `PriorityProfile` and `BulkCreateCustomPriorityProfile`.
- Updated the corresponding `ArmComputeBulkActionsModelFactory` methods to drop the parameters for the removed properties.

### Other Changes

- Updated the client to target API version `2026-10-06-preview`.

## 1.2.0-beta.3 (2026-09-15)

### Features Added

- Added `LocationBasedBulkCreateResource`, `LocationBasedBulkCreateData`, and `LocationBasedBulkCreateCollection`, along with the `GetLocationBasedBulkCreate`, `GetLocationBasedBulkCreates`, and `GetLocationBasedBulkCreateResource` accessors.
- Added `BulkCreateProperties` and `BulkCreateVmSizeProfile` models.
- Added `GetBulkCreateAsyncOperationStatus` for polling the status of a bulk create operation.

### Other Changes

- Updated the client to target API version `2026-09-06-preview`.

## 1.2.0-beta.2 (2026-08-06)

### Features Added

- Added capacity and placement recommendations for bulk start operations.
- Added partial fulfillment controls, including minimum capacity.
- Added pageable per-VM operation status for `BulkCreateCustom`.
- Added resolved VM details to `BulkCreateCustom` results.

### Breaking Changes

- Renamed `RecurringScheduledActions*` models to `ScheduledActions*`.
- Renamed `ResourceProvisioningState` to `OccurrenceResourceProvisioningState`.

### Bugs Fixed

- Renamed the non-resource model to `BulkCreateCustomResolvedItem`.
- Corrected boolean and timestamp property names to follow .NET conventions.

### Other Changes

- Updated the client to target API version `2026-08-06-preview`.

## 1.2.0-beta.1 (2026-08-03)

### Features Added

- The `ExecuteStartContent`, `ExecuteDeallocateContent`, `ExecuteHibernateContent`, and `ExecuteDeleteContent` models now expose a settable `Resources` property and a constructor overload that accepts only `executionParameters`, in addition to the existing `(executionParameters, resources)` constructor.

## 1.1.0 (2026-07-07)

### Breaking Changes

- The bulk operation methods now require an explicit `AzureLocation` parameter instead of inferring the location from the `ResourceGroupResource`. A resource group's location can differ from the location of the resources it contains, so the location must be supplied by the caller. The following overloads that inferred the location were removed:
    - `BulkStartOperation` / `BulkStartOperationAsync`
    - `BulkDeallocateOperation` / `BulkDeallocateOperationAsync`
    - `BulkHibernateOperation` / `BulkHibernateOperationAsync`
    - `BulkDeleteOperation` / `BulkDeleteOperationAsync`
    - `BulkGetOperationsStatus` / `BulkGetOperationsStatusAsync`
    - `BulkCancelOperations` / `BulkCancelOperationsAsync`

## 1.0.0 (2026-06-23)

### Features Added

- Initial GA release of the Azure.ResourceManager.Compute.BulkActions client library, targeting the `Microsoft.Compute` `2026-06-06` stable API version.
- New endpoints were added for the following bulk operations on virtual machines:
    - `BulkStartOperation` / `BulkStartOperationAsync`
    - `BulkDeallocateOperation` / `BulkDeallocateOperationAsync`
    - `BulkHibernateOperation` / `BulkHibernateOperationAsync`
    - `BulkDeleteOperation` / `BulkDeleteOperationAsync`
    - `BulkGetOperationsStatus` / `BulkGetOperationsStatusAsync`
    - `BulkCancelOperations` / `BulkCancelOperationsAsync`

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
