# Release History

## 1.1.0-beta.1 (Unreleased)

### Features Added

### Breaking Changes

- `UseEntraAuthentication` and `UseEntraAuthenticationAsync` now require `SSL Mode=VerifyFull`. An `InvalidOperationException` is thrown during configuration, and again before a token is released to a connection, if any other SSL mode (`Disable`, `Allow`, `Prefer`, `Require`, `VerifyCA`) is used. This prevents the Entra access token from being sent over plaintext or unverified TLS connections where it could be intercepted.

### Bugs Fixed

- Updated README and samples to use `SSL Mode=VerifyFull` instead of `SSL Mode=Require`, which does not validate the server certificate.

### Other Changes

## 1.0.0 (2026-08-26)

### Features Added

- First stable release of the Entra ID authentication extension for the Npgsql PostgreSQL driver.

## 1.0.0-beta.1 (2026-04-09)

### Features Added

- Entra ID authentication extension for Npgsql PostgreSQL driver
- Synchronous and asynchronous `UseEntraAuthentication` extension methods for `NpgsqlDataSourceBuilder`
- Automatic username extraction from JWT token claims (`upn`, `xms_mirid`, `preferred_username`, `unique_name`)
- Password provider integration with Npgsql data source builder for token-based authentication
