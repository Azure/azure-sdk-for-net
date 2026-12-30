# Release History

## 1.0.0-beta.2 (Unreleased)

### Features Added

- Upgraded the resource API version from `2026-03-01-preview` to `2026-11-01`.
- Added Azure Device Registry integration details, including identity and linking status models, a strongly typed namespace UUID, and the data-plane host name.
- Added Event Stream routing endpoints with strongly typed workspace, event stream, source identifiers, and endpoint URI.

### Breaking Changes

- Replaced the `V2026_03_01_PREVIEW` resource-version constants with `V2026_11_01`.
- Renamed `IotHubProperties.IotHubDetailsGatewayVersion` to `GatewayVersion`.
- Renamed `IotHubCertificateProperties.PolicyResourceId` to `CertificateAuthorityResourceId`.
- Made Azure Device Registry details output-only: removed the `IotHubProperties.DeviceRegistry` and `IotHubDeviceRegistry.NamespaceResourceId` setters, and replaced `IotHubDeviceRegistry.IdentityResourceId` with `Identity`.
- Changed `IotHubFallbackRouteProperties.Source` from `IotHubRoutingSource` to `FallbackRouteSource`.
- Removed preview-only encryption, IP-version, root-certificate, and device-stream APIs, including `IotHubEncryptionProperties`, `IotHubKeyVaultKeyProperties`, `IotHubIPVersion`, and `IotHubRootCertificateProperties`.
- Removed the preview-only `Gen2` SKU, `Generation2` SKU tier, and `DigitalTwinChangeEvents` and `MqttBrokerMessages` routing sources.

### Bugs Fixed

### Other Changes

## 1.0.0-beta.1 (2026-08-11)

### Features Added

- Initial preview of `Azure.Provisioning.IotHub`.
