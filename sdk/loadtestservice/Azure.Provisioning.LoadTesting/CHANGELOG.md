# Release History

## 1.0.0-beta.2 (Unreleased)

### Features Added

- Added support for load test mappings, load test profile mappings, and maximum monthly virtual user-hours limits using API version `2024-12-01-preview`.

### Breaking Changes

- `LoadTestingResource` and `LoadTestingQuota` now use API version `2024-12-01-preview` by default instead of `2022-12-01`. To continue using the previous API version, construct `LoadTestingResource` with `LoadTestingResource.ResourceVersions.V2022_12_01`, or call `LoadTestingQuota.FromExisting(bicepIdentifier, LoadTestingQuota.ResourceVersions.V2022_12_01)`.

### Bugs Fixed

### Other Changes

## 1.0.0-beta.1 (2026-08-17)

### Features Added

- Initial preview of `Azure.Provisioning.LoadTesting`.
