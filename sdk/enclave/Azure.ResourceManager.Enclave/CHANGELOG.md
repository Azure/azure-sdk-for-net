# Release History

## 1.1.0-beta.1 (Unreleased)

### Features Added

- Added support for API version `2026-10-01-preview`.
- Added community endpoint synchronization through `Sync` and `SyncAsync`, automatic/manual update modes, synchronization destinations, status, and audit information.
- Added enclave address-space requests with CIDR prefix lengths or custom CIDR ranges, computed address spaces with ownership information, and top-level network and subnet configuration properties.
- Added subnet purposes for general, AKS workload, and AKS API server subnets, and community subnet-join policy enforcement modes.
- Added inbound/outbound rule direction (`VirtualEnclaveCommunityEndpointRuleDirection` and `VirtualEnclaveCommunityEndpointDestinationRule.Direction`), connection states `EnclaveConnectionState.Reconciling` and `EnclaveConnectionState.Degraded`, governed service identifier `VirtualEnclaveGovernedServiceIdentifier.AzureLocal`, and diagnostic destination `VirtualEnclaveDiagnosticDestination.Unspecified`.

### Breaking Changes

### Bugs Fixed

### Other Changes

- API version `2026-10-01-preview` and later defaults the community subnet-join policy to `Deny`, restricting subnet joins from resource groups outside the approved workload set.
- The GA networking models, members, and constructors remain available. Use `ArmClientOptions.SetApiVersion` to select `2026-04-01` when sending legacy networking payloads; the new preview API uses address-space entries instead, and legacy network inputs are not automatically translated.

## 1.0.0 (2026-08-27)

### Other Changes

- First stable (GA) release of the Azure Enclave (`Microsoft.Mission`) management library for .NET, targeting API version `2026-04-01`. The API surface is unchanged from `1.0.0-beta.1`; this release promotes the library to a stable, generally available version.

## 1.0.0-beta.1 (2026-07-22)

### Features Added

- Initial beta release of the Azure Enclave (`Microsoft.Mission`) management library for .NET, targeting API version `2026-03-01-preview`. Provides management-plane support for communities, enclaves, community/enclave endpoints and connections, dedicated and transit hubs, workloads, approvals, and monitoring settings.


This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://docs.microsoft.com//dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
