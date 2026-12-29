# Release History

## 1.2.0-beta.1 (2026-09-11)

### Features Added

- Added support for Redis Enterprise migrations (including unlink states and `RollbackEligibilityExpiresOn`), firewall rules (`RedisEnterpriseCluster.FirewallRules` and `RedisEnterpriseFirewallRule`), maintenance windows, access policy assignment details, and API versions through `2026-10-01-preview` (with `2026-10-01-preview` as the default).

### Other Changes

- Migrated code generation to the TypeSpec provisioning emitter.

## 1.1.0 (2025-12-04)

### Features Added

- Update api-version to `2025-07-01`.
- Removed `ExperimentalAttribute` on the assembly.

### Breaking Changes

- Removed model `RedisEnterprisePrivateEndpointConnectionData`. Please use `RedisEnterprisePrivateEndpointConnection` instead.
- Changed the type of property `RedisEnterpriseCluster.PrivateEndpointConnections` from `BicepList<RedisEnterprisePrivateEndpointConnectionData>` to `BicepList<RedisEnterprisePrivateEndpointConnection>`.

## 1.0.0 (2025-08-26)

### Features Added

- The new Azure.Provisioning.RedisEnterprise experience.

## 1.0.0-beta.1 (2025-07-25)

### Features Added

- Initial beta release of new Azure.Provisioning.RedisEnterprise.
