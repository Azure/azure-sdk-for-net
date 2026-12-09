# Release History

## 1.0.0 (2026-12-08)

### Features Added

- First generally available (GA) release of `Azure.ResourceManager.AppNetwork`.
- Updated the default `Microsoft.AppLink` API version from `2026-08-01-preview` to `2026-11-01`.
- Added the `ControlPlaneFqdn` property to `AppLinkConnectivityProfile` and the corresponding optional `controlPlaneFqdn` parameter to `ArmAppNetworkModelFactory.AppLinkConnectivityProfile`.

### Breaking Changes

- Changed `AppLinkMemberProperties.ObservabilityMetricsEndpoint` (and the corresponding `observabilityMetricsEndpoint` parameter on `ArmAppNetworkModelFactory.AppLinkMemberProperties`) from `string` to `Uri`.

## 1.0.0-beta.2 (2026-10-05)

### Features Added

- Updated to support API version `2026-08-01-preview`.
- Added the `Network` property to `AppLinkConnectivityProfile` and support for updating connectivity settings with `AppLinkConnectivityProfilePatch`.
- Added support for updating managed identities through `AppLinkPatch.Identity` and `AppNetworkManagedServiceIdentityPatch`.

### Breaking Changes

- Changed `AppLinkMemberUpdateProperties.ConnectivityProfile` from `AppLinkConnectivityProfile` to `AppLinkConnectivityProfilePatch`, and `UpgradeProfile` from `AppLinkUpgradeProfile` to `AppLinkMemberUpgradeProfilePatch`.
- Removed `AppLinkMemberUpdateProperties.ObservabilityMetricsEndpoint` and updated the corresponding `ArmAppNetworkModelFactory` methods to match the new models.

## 1.0.0-beta.1 (2026-03-26)

### Features Added

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
