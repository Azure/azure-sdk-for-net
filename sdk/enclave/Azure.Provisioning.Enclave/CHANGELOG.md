# Release History

## 1.0.0-beta.2 (Unreleased)

### Features Added

- Added support for the `2026-04-01` and `2026-10-01-preview` service API versions.
- Added address-space, subnet-purpose, and community endpoint synchronization configuration.

### Breaking Changes

- The default `VirtualEnclave` API version changed from `2026-03-01-preview` to `2026-10-01-preview`. Callers retaining `EnclaveVirtualNetwork` must explicitly select `VirtualEnclave.ResourceVersions.V2026_03_01_PREVIEW`; callers using the new default should migrate to `AddressSpaces`, `SubnetConfigurations`, and `AllowSubnetCommunication` directly on `VirtualEnclaveProperties`.
- Removed the read-only `EnclaveAddressSpaces` property and model. Use `ComputedAddressSpaces` with `2026-10-01-preview`.

### Bugs Fixed

### Other Changes

## 1.0.0-beta.1 (2026-08-24)

### Features Added

- Initial beta release of Azure.Provisioning.Enclave.
