# Release History

## 1.1.0-beta.4 (Unreleased)

### Features Added

- Aligned resource types to `Microsoft.DeviceRegistry` API version `2026-11-01`.
- Added `CertificateAuthorityResource`, `CertificatePolicyResource`, and `RegistryDeviceResource` resources along with their associated collections, data, patch, and properties models.
- Added `ExecuteAction` / `ExecuteActionAsync` operations on `DeviceRegistryNamespaceAssetResource` (`NamespaceAssetExecuteActionContent`).
- Added namespace endpoint, identity, and health status models including `ManagementEndpoint`, `ProvisioningEndpoint`, `MessagingEndpointProvisioning`, `InboundCallerIdentity`, `OutboundIdentity`, `NamespaceLinkingError`, `DeviceRegistryHealthState`, and `DeviceRegistryHealthStatus`.
- Added `DeviceRegistrySchemaFormat.JsonLd1_1`, `DeviceRegistrySchemaType.ThingDescription`, and `DeviceRegistrySchemaType.ThingModel`.

### Breaking Changes

- Removed preview-only `CredentialResource`, `PolicyResource`, and related types (`CredentialData`, `CredentialPatch`, `PolicyData`, `PolicyPatch`, `PolicyProperties`, `CertificateConfiguration`, `CertificateAuthorityConfiguration`, `BringYourOwnRoot`, `ActivateBringYourOwnRootContent`, and `DeviceCredentialsRevokeContent`), `DeviceRegistryNamespaceDeviceResource.Revoke` / `RevokeAsync`, and the `ResourceId` property on `DeviceRegistryNamespaceDeviceProperties` and `NamespaceDeviceUpdateProperties`, superseded by `CertificateAuthorityResource` and `CertificatePolicyResource`.
- Replaced `SystemAssignedServiceIdentity` with `Azure.ResourceManager.Models.ManagedServiceIdentity` on `DeviceRegistryNamespaceData`, `DeviceRegistryNamespacePatch`, `DeviceRegistrySchemaRegistryData`, and `DeviceRegistrySchemaRegistryPatch`.
- Changed `MessagingEndpoint` to expose a parameterless constructor (`MessagingEndpoint()`) instead of `MessagingEndpoint(string address)`, and changed `MessagingEndpoint.ResourceId` from `string` to `ResourceIdentifier`.
- Replaced `DeviceRegistryNamespacePatch.NamespaceUpdateMessagingEndpoints` with `DeviceRegistryNamespacePatch.Properties` (`DeviceRegistryNamespaceUpdateProperties`).

## 1.1.0-beta.3 (2026-04-01)

### Features Added

- Aligned resource types to Microsoft.DeviceRegistry API version `2026-03-01-preview`.

### Breaking Changes

- `PolicyData` no longer extends `TrackedResourceData`; it now extends `ResourceData`. The `Location` property is now of type `string` instead of `AzureLocation`.

## 1.1.0-beta.2 (2025-11-19)

### Features Added

- Aligned resource types to Microsoft.DeviceRegistry API version `2025-11-01-preview`.
- Added `Credentials` and `Policies` resource types from Microsoft.DeviceRegistry OpenAPI spec version `2025-11-01-preview`.

## 1.1.0-beta.1 (2025-10-23)

### Features Added

- Aligned resource types to Microsoft.DeviceRegistry API version `2025-10-01`.
- Added `Namespaces`, `NamespaceAssets`, `NamespaceDiscoveredAssets`, `NamespaceDevices`, `NamespaceDiscoveredDevices` resource types from Microsoft.DeviceRegistry OpenAPI spec version `2025-10-01`.

### Breaking Changes

- Change `Schemas` and `SchemaVersions` DELETE operations to be asynchronous operations, returning 202 HTTP status codes.

## 1.0.0 (2025-02-28)

This release is the first stable release of the Device Registry Management client library.

### Features Added

- Aligned resource types to Microsoft.DeviceRegistry API version `2024-11-01`.

## 1.0.0-beta.2 (2025-01-24)

### Features Added

- Added `DiscoveredAssets` and `DiscoveredAssetEndpointProfiles` resource types from Microsoft.DeviceRegistry OpenAPI spec version `2024-09-01-preview`.
- Added `SchemaRegistries`, `SchemaRegistries/Schemas` and `SchemaRegistries/Schemas/SchemaVersions` resource types from Microsoft.DeviceRegistry OpenAPI spec version `2024-09-01-preview`.
- Added `BillingContainers` resource type from Microsoft.DeviceRegistry OpenAPI spec version `2024-09-01-preview`.
- Updated `Assets` and `AssetEndpointProfiles` resource types to align to Microsoft.DeviceRegistry OpenAPI spec version `2024-09-01-preview`.
- Exposed `JsonModelWriteCore` for model serialization procedure.

## 1.0.0-beta.1 (2024-03-27)

### Features Added

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
