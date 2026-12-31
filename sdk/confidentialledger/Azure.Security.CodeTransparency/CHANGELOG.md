# Release History

## 1.1.0-beta.2 (Unreleased)

### Features Added

- Added `CodeTransparencySetClient` for registering signed statements on independent customer-managed ledgers. Use `CreateEntry` for round-robin or ordered routing and `CreateEntryOnLedger` to require a specific ledger. Retries of potentially executed registrations are opt-in.
- Added `CodeTransparencyRegistrationOperation` and `CodeTransparencyEntryReference` to checkpoint acceptance, resume receipt retrieval and read transparent statements from the original ledger. `CodeTransparencyRegistrationException` exposes the failure phase (`CodeTransparencyRegistrationPhase`), the outcome and any uncertain attempts for reconciliation.
- Configure per-set logging, tracing and application IDs through `CodeTransparencySetClientOptions.Diagnostics`. Use the public `CodeTransparencyRegistrationException` constructor to test recovery without contacting a ledger.

## 1.1.0-beta.1 (2026-10-07)

### Bugs Fixed

- Fixed `CodeTransparencyClient` permanently rejecting the service TLS connection after a ledger CCF node certificate is reissued (for example, after a node pod restart). The server certificate validation callback previously captured a single `X509Chain` with a frozen `VerificationTime` at client construction, so reissued node certificates whose `NotBefore` was later than the construction time were rejected as `NotTimeValid` until the process restarted. Validation now builds a fresh chain per TLS handshake, which also removes the concurrent use of a non-thread-safe shared `X509Chain`.

## 1.0.0 (2026-09-11)

### Breaking Changes

- Replaced the optional `CodeTransparencyClientOptions` constructor parameter with separate endpoint-only and endpoint-plus-options constructors.
- Removed the obsolete `CreateEntry(WaitUntil, BinaryData, CancellationToken)` overloads and `CreateEntryOperation`; use the `CreateEntry` overloads with the optional `waitForCommit` parameter instead. Leaving it unset omits the query parameter for compatibility with older ledger deployments.
- Removed the obsolete single-argument `RunTransparentStatementVerification` overload; use the static `VerifyTransparentStatement` method with verification options instead.
- Removed the obsolete `GetOperation` and `GetOperationAsync` aliases for the operation-status endpoint removed from the latest SCITT draft.
- Renamed the preview-generated `CreateEntryV09`, `GetEntryV09`, and `GetEntryStatementV09` method families to `CreateEntry`, `GetEntry`, and `GetEntryStatement`, respectively. `GetOperationV09` and `GetOperationV09Async` are no longer public because the operation-status endpoint is deprecated; clients should poll `GetEntry` instead.
- Replaced `CodeTransparencyClientOptions.CacheTTLSeconds` with the `TimeSpan`-valued `CacheTimeToLive` property and changed `IdentityClientEndpoint` from `string` to `Uri`.
- Renamed `ServiceIdentityResult.CreatedAt` to `CreatedOn` and changed its type from `DateTime` to `DateTimeOffset`.
- Made `CodeTransparencyVerificationOptions.AuthorizedDomains` get-only, changed `CcfReceipt` to a static class with get-only properties for its protocol values, and removed the unused `CodeTransparencyOperationStatus` enum and `CodeTransparencyClient.UnknownIssuerPrefix` field.
- Removed the public `CborUtils` wire-format parsing helper; service-specific CBOR parsing is now handled internally.
- Replaced the generated JWK/JWKS wire models with normalized, verification-oriented public types `CodeTransparencyVerificationKey` and `CodeTransparencyVerificationKeySet`, which store only public asymmetric key material. The `/jwks` (`GetPublicKeys`), COSE_Key_Set (`GetScittKeys`), and single-key (`GetScittKey`) operations now expose `CancellationToken` convenience overloads returning these normalized types, alongside the exact-wire `RequestContext` protocol overloads.
- Added `CcfReceiptVerifier.Verify` overloads that accept a `CodeTransparencyVerificationKey`, a `string` key ID plus a caller-owned `ECDsa`, or a `CodeTransparencyVerificationKeySet`.
- Replaced `CodeTransparencyOfflineKeys` and `OfflineKeysBehavior` with `CodeTransparencyTrustStore` and `CodeTransparencyKeyResolutionMode`, using an SDK-owned, versioned, public-only serialization format. `CodeTransparencyVerificationOptions.OfflineKeys`/`OfflineKeysBehavior` are now `TrustStore`/`KeyResolutionMode`.

### Bugs Fixed

- Corrected P-521 receipt verification to use the standard JOSE curve name and COSE ES512 algorithm identifier.
- Fixed public-key retrieval and `ToECDsa` on .NET Framework 4.6.2.

### Other Changes

- Removed the unnecessary dependency on `Azure.Security.KeyVault.Keys`.

## 1.0.0-beta.12 (2026-07-31)

### Bugs Fixed

- Fixed asynchronous registration and receipt retrieval against a still-pending transaction. When a
  write is routed to a backup node the service replies with a redirect whose `Location` (for example
  `/entries/{entryId}`) omits the `api-version`. `CodeTransparencyRedirectPolicy` now carries the
  originating request's `api-version` onto followed `303`/`307`/`308` redirect targets, so the
  subsequent read stays on the versioned API instead of falling back to the service's unversioned
  (legacy) behavior. On the versioned API a read of a not-yet-committed entry is answered with a
  `302 Found` whose `Location` points back at the same entry URL; the followed read now treats that
  `302` as retriable, and the client's default retry settings were raised (more, exponentially
  backed-off retries starting at 200 ms) so the pipeline polls until the committed receipt (`200`).
  All retry and delay values remain overridable through `CodeTransparencyClientOptions.Retry`.

## 1.0.0-beta.11 (2026-07-15)

### Bugs Fixed

- Hardened receipt verification to reject empty inclusion-proof collections.

## 1.0.0-beta.10 (2026-07-14)

### Features Added

- General availability release targeting REST API version `2026-03-26`
- Added a utility method `CcfReceipt.GetRegistrationTransactionId(byte[] receiptCoseSign1Bytes)` to extract the entry ID (registration transaction id) from a receipt

### Other Changes

- Removed namespace `Azure.Security.CodeTransparency.Receipt`, all classes have been moved to `Azure.Security.CodeTransparency`.
- Updated `CodeTransparencyRedirectPolicy` to also allow 303 redirects which is returned in the case of the entry create operation.

## 1.0.0-beta.9 (2026-05-26)

### Features Added

- Added `CodeTransparencyClientSettings` to support creating a `CodeTransparencyClient` from `IConfiguration`, including configuration-based credential resolution and dependency injection registration.

### Bugs Fixed

- Improved redirect performance for write operations by caching the latest primary node URL from redirect responses and reusing it for subsequent non-GET requests. The cache is lazily populated and refreshed whenever the service redirects to a different primary node.

### Other Changes

- Hardened redirect handling in the Code Transparency client. Credentials and request bodies are now only forwarded on HTTPS redirects whose target hostname matches the configured service endpoint or one of its subdomains, with the same port. Redirects to any other target are refused. Write-URL cache writes are now staged per-call and only committed after a successful trusted redirect chain.

## 1.0.0-beta.8 (2026-03-02)

### Bugs Fixed

- Fixes thread unsafe code in `VerifyTransparentStatement`. The code reused sha256 instances across multiple threads, which caused exceptions to be thrown when multiple threads were verifying statements at the same time. The fix was to create new sha256 instances for each verification operation instead of reusing them.

## 1.0.0-beta.7 (2026-02-17)

### Features Added

- Added `CodeTransparencyRedirectPolicy` to automatically follow HTTP 307/308 redirects while preserving the Authorization header. Previously, redirects between Confidential Ledger nodes could return HTTP 307/308 responses that were not automatically followed by the default pipeline, causing these requests to fail unless clients implemented redirect handling themselves.

## 1.0.0-beta.6 (2025-12-17)

### Features Added

- A new option to pass transparent statement verification key sets mapped to domain names for offline verification using `CodeTransparencyVerificationOptions.OfflineKeys`
- A new option to restrict the use of a network resolution of the ledger keys when using `OfflineKeys` with `CodeTransparencyVerificationOptions.OfflineKeysBehavior`

## 1.0.0-beta.5 (2025-10-20)

### Features Added

- Exposed `CborUtils` to extract values from CBOR maps, which would otherwise require working directly with a CBOR library
- Added new static verification method `CodeTransparencyClient.VerifyTransparentStatement` which accepts `CodeTransparencyVerificationOptions`, this allows verifying receipts from specific issuers 

### Other Changes

- Updated samples
- Fixed grammar in README files

## 1.0.0-beta.4 (2025-05-06)

### Other Changes

- Added `virtual` keyword to method `CodeTransparencyClient.RunTransparentStatementVerification`

## 1.0.0-beta.3 (2025-03-31)

### Features Added

- Aligned with the latest changes (Feb 25) of the IETF draft: https://datatracker.ietf.org/doc/draft-ietf-scitt-architecture/
- Updated receipt verification logic.
- Exposed `JsonModelWriteCore` for model serialization procedure.

## 1.0.0-beta.2 (2024-03-27)

### Bugs Fixed

- Do not fail the submission of the entry if it responds with HTTP status 202

## 1.0.0-beta.1 (2024-03-26)

Initial release of the client.
