# Release History

## 1.0.0-beta.2 (Unreleased)

### Features Added

- Added support for the `2026-04-01` and `2026-10-01-preview` service API versions.
- Added address-space, subnet-purpose, and community endpoint synchronization configuration.

### Breaking Changes

- For `2026-10-01-preview`, virtual enclave networking uses `AddressSpaces`, `SubnetConfigurations`, and `AllowSubnetCommunication` directly on `VirtualEnclaveProperties`. Earlier API versions continue to use `EnclaveVirtualNetwork`.
- Removed the read-only `EnclaveAddressSpaces` property and model. Use `ComputedAddressSpaces` with `2026-10-01-preview`.

### Bugs Fixed

### Other Changes

## 1.0.0-beta.1 (2026-08-24)

### Features Added

- Initial beta release of Azure.Provisioning.Enclave.
