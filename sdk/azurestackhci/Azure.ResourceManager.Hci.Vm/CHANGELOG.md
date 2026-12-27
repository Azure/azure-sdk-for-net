# Release History

## 1.0.0-beta.4 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.0.0-beta.3 (2026-12-10)

### Features Added

- Upgraded API version to `2026-07-01-preview`.
- Added snapshot management support via `HciVmSnapshotResource`, `HciVmSnapshotCollection`, `HciVmSnapshotData`, `HciVmSnapshotProperties` (including `CreatedOn` and `DiskSizeInBytes`), `HciVmSnapshotPatch`, `HciVmSnapshotStatus`, `HciVmSnapshotProvisioningStatus`, `HciVmDiskCreationSource`, and `HciVmDiskCreateOption`.
- Added NAT gateway inbound rule management via `HciVmInboundRuleResource`, `HciVmInboundRuleCollection`, `HciVmInboundRuleData`, `HciVmInboundRuleProperties`, `HciVmInboundRuleProtocol`, `HciVmInboundRuleStatus`, and `HciVmInboundRuleProvisioningStatus`.
- Added `PowerOff` / `PowerOffAsync` operations to `HciVmInstanceResource` accepting `HciVmPowerOffContent` (`ShouldSkipShutdown`).
- Added `OperationDetails` (`HciVmInstanceOperationStepResult`) to `HciVmInstanceStatus`, `CreationData` (`HciVmDiskCreationSource`) to `HciVmVirtualHardDiskProperties`, `IsEnabled` to `HciVmInstanceHardwareProfileDynamicMemoryConfiguration`, and `DynamicMemoryConfiguration` to `HciVmInstanceHardwareProfilePatch`.

### Other Changes

- Replaced preview `HciVmNatGatewayProperties.InboundNatRules`, `HciVmInboundNatRule`, and `HciVmInboundNatRuleProperties` with dedicated child resources (`HciVmInboundRuleResource`, `HciVmInboundRuleCollection`, `HciVmInboundRuleData`, and `HciVmInboundRuleProperties`), and renamed `HciVmInboundNatRuleProtocol` to `HciVmInboundRuleProtocol`.
- Renamed `HciVmInstanceHardwareProfile.DynamicMemoryConfig` to `DynamicMemoryConfiguration` to align with `HciVmInstanceHardwareProfilePatch.DynamicMemoryConfiguration`.
- Updated `ArmHciVmModelFactory` signatures for modified models.

## 1.0.0-beta.2 (2026-04-23)

### Features Added

Upgraded api-version to 2025-09-01-preview.

## 1.0.0-beta.1 (2025-09-19)

### Features Added

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://docs.microsoft.com//dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
