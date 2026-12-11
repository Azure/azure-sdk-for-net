# Release History

## 1.2.0-beta.2 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.2.0-beta.1 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.1.1 (2026-12-08)

### Other Changes

- Updated `Microsoft.AspNetCore.WebUtilities` dependency to 2.3.14.

## 1.1.0 (2026-12-03)

### Breaking Changes

- `AddSocketToRoom` now rejects room names, namespaces, and socket IDs containing `U+FFFD` or unpaired UTF-16 surrogates to prevent ambiguous group membership. This also rejects intentionally supplied `U+FFFD` characters. Sending to and removing members from existing rooms are unchanged.

### Bugs Fixed

- Fixed OData filter operator precedence when sending to multiple rooms with `ExceptRooms`.
- Fixed Socket.IO trigger routing to match namespaces using case-sensitive ordinal comparisons. Namespaces that differ only by case now require separate trigger bindings.

## 1.0.0 (2025-11-15)

### Other Changes

- Library GA
- Updated `System.IdentityModel.Tokens.Jwt` dependency to 8.14.0
- Updated `Microsoft.IdentityModel.Tokens` dependency to 8.14.0

## 1.0.0-beta.4 (2024-09-30)

### Bugs Fixed

- Fix the issue that Python can't use return to ack message.

## 1.0.0-beta.3 (2024-09-24)

### Bugs Fixed

- Fix the bug that identity based negotiation result is not correct

## 1.0.0-beta.2 (2024-09-02)

### Features Added

- Add `UserId` parameter in `SocketIONegotiate` attribute to assign user id to sockets
- Add `userId` binding parameter in `SocketIOTrigger` attribute to get user id of sockets.

## 1.0.0-beta.1 (2024-09-01)
### Features Added
- The initial beta release of Microsoft.Azure.WebJobs.Extensions.WebPubSubForSocketIO
