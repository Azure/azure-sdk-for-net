# Release History

## 1.2.0-beta.2 (Unreleased)

### Features Added

- Updated the default Event Grid API version to `2026-06-15-preview`.
- Added namespace auto-scale configuration and IP address type support.

### Breaking Changes

- Preview users should replace `AutoScaleConfiguration` with `EventGridNamespaceAutoScaleConfiguration`.
- Preview users should replace `AutoScaleConfiguration.EnableAutoScale` with `EventGridNamespaceAutoScaleConfiguration.IsAutoScaleEnabled`.
- Preview users should replace `IPAddressType` with `EventGridNamespaceIPAddressType`.

## 1.2.0-beta.1 (2026-09-09)

### Features Added

- Added support for Event Grid resources and models from API version `2025-11-15-preview`.

### Other Changes

- Migrated generation to the TypeSpec-based provisioning generator.

## 1.1.0 (2025-06-16)

### Features Added

- Updated to use latest API version.

## 1.0.0 (2024-10-25)

### Features Added

- The new Azure.Provisioning experience.

## 1.0.0-beta.1 (2024-10-04)

### Features Added

- Preview of the new Azure.Provisioning experience.
