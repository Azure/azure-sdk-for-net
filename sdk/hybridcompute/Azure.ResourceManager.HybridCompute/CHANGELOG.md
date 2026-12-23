# Release History

## 1.3.0-beta.1 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.2.0 (2026-12-10)

### Features Added

- Upgraded api-version from `2026-07-15` to `2026-09-01`.
- Added `VmApplicationResource`, `VmApplicationCollection`, and `VmApplicationData` to manage VM applications on hybrid machines, accessible via `HybridComputeMachineResource.GetVmApplications()`.
- Added `ShouldTreatFailureAsDeploymentFailure` to `VmApplicationProperties` and `VmApplicationUpdateProperties` to control whether an application operation failure causes the deployment to fail.
- Added `ClientPublicKey` property to `HybridComputeMachinePatch`.
- Added `TpmTransition` value to `HybridComputeIdentityKeyStore`.

## 1.1.0 (2026-07-31)

### Features Added

- Added `StatusReason` property to `HybridComputeMachineData` (via `MachineProperties`) and the new `MachineStatusReason` enum, indicating the reason for the machine's status.
- Added `GatewayBypass` property to `ArcGatewayData` and `ArcGatewayPatch` for configuring domain bypass on the Arc gateway.

### Other Changes

- Migrated SDK code generation from AutoRest to TypeSpec.

## 1.1.0-beta.2 (2026-04-27)

### Other Changes

- Upgraded dependent `Azure.Core` to 1.54.0.
- Upgraded dependent `Azure.ResourceManager` to 1.14.0.

## 1.1.0-beta.1 (2024-12-02)

### Features Added

- Upgraded api-version tag from 'package-preview-2024-05' to 'package-preview-2024-07'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/0f300277e21972f20b32ffbff96180217875909b/specification/hybridcompute/resource-manager/readme.md.
    - Added license profile operations for hybrid machine
    - Added gateway and settings operations for hybrid machine

## 1.0.0 (2024-10-18)

This is the first stable release of the Hybrid Compute library.

### Features Added

- Upgraded api-version tag from 'package-preview-2024-05' to 'package-2024-07'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/15b16d1b5c3cccdecdd1cfe936f6a8005680c557/specification/hybridcompute/resource-manager/readme.md.
- Exposed `JsonModelWriteCore` for model serialization procedure.

## 1.0.0-beta.10 (2024-07-19)

### Features Added

- Upgraded api-version tag from 'package-preview-2024-03' to 'package-preview-2024-05'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/b48d5d72073a296514d3d4db77887d8711526ccc/specification/hybridcompute/resource-manager/readme.md
- Added experimental Bicep serialization.

## 1.0.0-beta.9 (2024-06-07)

### Features Added

- Upgraded api-version tag to 'package-preview-2024-03'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/5f0ca7e524c788be5f2b7e7488076dadba7b26ce/specification/hybridcompute/resource-manager/readme.md.
    - Added esu license operations for hybrid machine.
    - Added network sevurity perimeter operations for hybrid machine.

## 1.0.0-beta.8 (2024-05-07)

### Features Added

- Enabled the new model serialization by using the System.ClientModel, refer this [document](https://aka.ms/azsdk/net/mrw) for more details.
- Added `ArmOperation.Rehydrate` and `ArmOperation.Rehydrate<T>` static methods to rehydrate a long-running operation.

### Bugs Fixed

- Fixed format type of ESU license status

## 1.0.0-beta.7 (2024-01-03)

### Features Added

- Upgraded api-version tag to 'package-preview-2023-10'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/f6278b35fb38d62aadb7a4327a876544d5d7e1e4/specification/hybridcompute/resource-manager/readme.md.
    - Added run commands for hybrid machine.

## 1.0.0-beta.6 (2023-11-29)

### Features Added

- Enabled mocking for extension methods, refer this [document](https://aka.ms/azsdk/net/mocking) for more details.

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to 1.9.0.

## 1.0.0-beta.5 (2023-10-17)

### Features Added

- Added install patches for hybrid machine
- Added assess patches for hybrid machine

## 1.0.0-beta.4 (2023-05-30)

### Features Added

- Enabled the model factory feature for model mocking, more information can be found [here](https://azure.github.io/azure-sdk/dotnet_introduction.html#dotnet-mocking-factory-builder).

### Other Changes

- Upgraded dependent Azure.Core to 1.32.0.
- Upgraded dependent Azure.ResourceManager to 1.6.0.

## 1.0.0-beta.3 (2023-04-17)

### Bugs Fixed

- Fixed an issue that `System.UriFormatException` is thrown when `Uri` type field is empty during serialization of `AgentConfiguration`.

## 1.0.0-beta.2 (2023-02-17)

### Other Changes

- Upgraded dependent `Azure.Core` to `1.28.0`.
- Upgraded dependent `Azure.ResourceManager` to `1.4.0`.

## 1.0.0-beta.1 (2022-09-22)

### Features Added

New design of track 2 initial commit.

### General New Features

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
