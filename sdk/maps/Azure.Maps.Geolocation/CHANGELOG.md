# Release History

## 1.0.0-beta.4 (Unreleased)

### Features Added

- Added `MapsGeolocationModelFactory` to support mocking of client output models.

### Bugs Fixed

- Fixed `GetCountryCode` and `GetCountryCodeAsync` to return a result with a `null` `IsoCode` instead of throwing when Azure Maps returns no country or region for an IP address.
- Fixed `MapsGeolocationClient` to use the default Azure Maps endpoint when a shared key or SAS credential is passed with client options, including `null` options.
- `GetCountryCode` and `GetCountryCodeAsync` now throw `ArgumentNullException` instead of `NullReferenceException` when `ipAddress` is `null`.

### Other Changes

- Migrated client generation from AutoRest to TypeSpec. The client continues to use Azure Maps Geolocation API version `1.0`.

## 1.0.0-beta.3 (2024-11-07)

### Bugs Fixed

- Various minor fixes related to AutoRest integration and code generation stability.

### Other Changes

- Updated documentation
- Removed outdated namespace analyzer for improved code quality
- Regenerated code with the latest AutoRest input file

## 1.0.0-beta.2 (2023-07-13)

### Features Added

- Support SAS authentication

## 1.0.0-beta.1 (2022-10-11)

### Features Added

- Initial release
