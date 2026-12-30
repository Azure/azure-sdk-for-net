# Release History

## 1.0.0-beta.5 (Unreleased)

### Features Added

- Updated the `Microsoft.Cdn` API version to `2026-10-01`, adding Front Door batch rule sets, mutual TLS settings, server TLS groups, and edge actions. The hybrid TLS group members are `Secp256r1MlKem768`, `Secp384r1MlKem1024`, and `X25519MlKem768`.
- Configure Front Door mutual TLS by assigning a concrete scenario settings type to `FrontDoorCustomDomain.MtlsSettings`. The abstract base settings type cannot be instantiated directly.

### Breaking Changes

### Bugs Fixed

- Preserved references when copying Front Door mutual TLS settings from an existing domain or assigning settings already bound to another domain.

### Other Changes

## 1.0.0-beta.4 (2026-10-09)

### Bugs Fixed

- Restored the beta.2 resource name requirements lost during the TypeSpec
  migration for `FrontDoorEndpoint`, `FrontDoorOriginGroup`, `FrontDoorOrigin`,
  and `FrontDoorRoute`. Generated names again allow uppercase letters, numbers,
  and hyphens, with maximum lengths of 46 for endpoints and 90 for origin
  groups, origins, and routes instead of the beta.3 inherited 24-character
  lowercase defaults. Generated resource names may therefore differ when
  upgrading from beta.3.

## 1.0.0-beta.3 (2026-06-25)

### Other Changes

- Migrated to the new TypeSpec-based provisioning generator
  (`@azure-typespec/http-client-csharp-provisioning`).

## 1.0.0-beta.2 (2026-04-30)

### Bugs Fixed

- Implemented `GetResourceNameRequirements` for `CdnProfile`,
  `FrontDoorEndpoint`, `FrontDoorOriginGroup`, `FrontDoorOrigin`, and
  `FrontDoorRoute` so generated Bicep names use each resource's actual
  Azure length limit instead of the default 24-character cap
  ([#58181](https://github.com/Azure/azure-sdk-for-net/issues/58181)).

## 1.0.0-beta.1 (2026-03-13)

### Features Added

- Initial beta release of Azure.Provisioning.Cdn with support for declarative CDN resource provisioning.
- Added support for CDN Profile, Endpoint, Origin, OriginGroup, CustomDomain, and WebApplicationFirewallPolicy resources.
- Added support for Front Door Endpoint, Origin, OriginGroup, CustomDomain, Route, Rule, RuleSet, Secret, and SecurityPolicy resources.
