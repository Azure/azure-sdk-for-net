# Release History

## 1.3.0-beta.2 (Unreleased)

### Features Added

- Upgraded API version to `2026-11-27-preview`.
- Added AI Gateway support, including `AIGatewayConfiguration`, `AIGatewayConfigurationPatch`, and the `AIGatewayLogSettingsResource` child resource.
- Added Marketplace offer and plan discovery via `PaloAltoNetworksMarketplaceOfferResource` and `PaloAltoNetworksMarketplaceOfferCollection`.
- Added Strata Cloud Manager link-code resolution (`ResolveStrataCloudManager` / `ResolveStrataCloudManagerAsync`) and `StrataCloudManagerConfiguration` support on firewall create and update payloads.
- Added firewall deployment and traffic settings, including `FirewallMode`, `SessionDrainTimeoutInMinutes`, frontend `IdleTimeoutInMinutes`/`LoadDistribution`/`TcpReset`, and network profile `OutboundIdleTimeoutInMinutes`/`OutboundTcpReset`.

## 1.3.0-beta.1 (2026-09-17)

### Features Added

- Upgraded API version to `2026-07-29-preview`.
- Added custom packet capture and Azure Monitor Data Collection Rule-based log ingestion resources.

### Other Changes

- Upgraded dependent Azure.Core to 1.62.0.

## 1.2.1 (2026-06-23)

### Other Changes

- Upgraded dependent Azure.Core to 1.59.0.
- Upgraded dependent Azure.ResourceManager to 1.14.0.

## 1.2.0 (2025-11-13)

### Features Added

- Upgraded api-version tag to `package-2025-10-08`, details please check https://github.com/Azure/azure-rest-api-specs/blob/dbd27c2a6be4ecbd2a43833ab48e5046c3b8b03f/specification/paloaltonetworks/resource-manager/readme.md .

## 1.1.1 (2025-03-11)

### Features Added

- Enable the new model serialization by using the System.ClientModel, refer this [document](https://aka.ms/azsdk/net/mrw) for more details.
- Exposed `JsonModelWriteCore` for model serialization procedure.

## 1.1.0 (2023-11-24)

### Features Added

- Added support for Non-RFC 1918 prefixes as TrustedRanges
- Support for new regions Japan East and Brazil South

### Bugs Fixed

- Accessibility bug fixes

### Other Changes

- Improved validations and better error messages
- Upgraded dependent `Azure.ResourceManager` to 1.9.0.

## 1.0.0 (2023-07-14)

This release is the first stable release of the Azure PaloAltoNetworks.Ngfw Management client library.

### Breaking Changes

Polishing since last public beta release:
- Prepended `Firewall` prefix to all single / simple model names.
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

## 1.0.0-beta.1 (2023-05-04)

This is the first beta release of Azure PaloAltoNetworks.Ngfw client library.

### General New Features

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
