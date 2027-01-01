# Release History

## 1.0.0-beta.2 (Unreleased)

### Features Added

- Updated the default API version to `2026-12-01` and added corresponding `ResourceVersions.V2026_12_01` constants.

### Breaking Changes

- Removed `MapsCreator` and `MapsCreatorProperties` because the Creator resource (`Microsoft.Maps/accounts/creators`) is not part of API version `2026-12-01`.
- Removed the `ResourceVersions.V2025_10_01_PREVIEW` constants from `MapsAccount`, `MapsPrivateEndpointConnection`, and `MapsPrivateLinkResource`. Use `ResourceVersions.V2026_12_01` instead.
- Changed the type of `MapsAccountProperties.ProvisioningState` from `BicepValue<string>` to `BicepValue<ResourceProvisioningState>`.

### Bugs Fixed

### Other Changes

## 1.0.0-beta.1 (2026-08-31)

### Features Added

- Initial preview release of `Azure.Provisioning.Maps`.
