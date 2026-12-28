# Using independent ledgers from .NET (preview)

A ledger set distributes **new writes**, not data. Each accepted write belongs to one ledger. If that ledger stops responding, the client can use another one for later writes, but it can't move the accepted write or read its history elsewhere. There is no replication, shared ordering or exactly-once guarantee.

- [Azure Confidential Ledger: append, resume and read](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/confidentialledger/Azure.Security.ConfidentialLedger/samples/Sample6_LedgerSet.md)
- [Signing Transparency: register, resume and verify](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/confidentialledger/Azure.Security.CodeTransparency/samples/Sample5_LedgerSet.md)

## Choose a routing boundary

Use a set for independent events or statements when **every writer is an acceptable destination for every write**. For example, if two regions have different residency rules, construct two clients with separate approved lists. Pick the client before submitting; never retry across that boundary. Don't combine environments, credentials, tenants, products, privacy requirements or incompatible signing policies.

```text
Application: select the permitted set and retain the business record
    |
    +-- Long-lived set client: choose one writer at a time
    |       +-- A: pinned connection, primary cache, history A
    |       +-- B: pinned connection, primary cache, history B
    |       +-- C: historical member, history C
    |
    +-- Saved reference: select its original ledger for polls and reads
```

The client snapshots one to ten distinct canonical Azure public cloud ledger URIs in order. Use `https://<name>.confidential-ledger.azure.com`, not a node, IP address, gateway or custom alias. For private connectivity, keep the canonical names and verify DNS and network routes. Construction validates the configuration locally, **not** service readiness. Identity lookup is lazy. Share the client across threads and keep it alive while using its children and operations. Don't poll one operation concurrently.

| Placement | Behavior |
| --- | --- |
| `RoundRobin` (default) | Rotates across eligible writers on this client. Concurrent independent calls can increase aggregate throughput if the ledgers have capacity. |
| `Ordered` | Starts with the first eligible writer, returning to earlier writers after cooldown. This is a preference, not exclusive leadership. |
| Named write | Only the named, listed ledger. Ignores soft cooldown, not server delays. Use this for strict placement. |
| `Read` destination | Excluded from automatic selection. Named and native writes are still possible if authorized. An all-`Read` set rejects unnamed writes locally. |

There is no automatic affinity or merged query. For a stream with a current value or ordered dependencies, assign one origin to all its writers and serialize dependent changes in the application. Current, range, tag and paged queries are local to that ledger. Keep continuation tokens with their origin. Native transaction numbers from different ledgers can't be compared and may even be identical.

## Handling failures

1. Save a stable business identifier and the input needed for reconciliation **before** submission. Use `WaitUntil.Started` to checkpoint local acceptance before a longer wait. Save `operation.Id` and `operation.UncertainAttempts` together; the versioned ID contains the origin and native ID, not earlier attempts. Protect these records from tampering. A locator isn't proof of commitment.
2. Use `WaitForCompletionAsync` or construct an operation from the saved ID after a restart. This only polls the original ledger, even when it is now `Read`. A qualified read needs no external mapping lookup. Keep a separate, verified mapping for old bare IDs. Missing origins fail locally; don't guess or repoint them.
3. On failure inspect the product-specific `RequestFailedException` subclass. `Outcome` describes the **last** attempt. `UncertainAttempts` preserves every possibly executed submission in order, including repeated ledger names. On caller cancellation, check `OperationCanceledException.InnerException` for this context. Cancellation stops new work, not a transaction already sent.

| Outcome | Next step |
| --- | --- |
| `NotSubmitted` | Check the phase and cause. A node may have received the request and redirected it to an unreachable primary. Account for earlier uncertainty before starting a new write. |
| `Rejected` | Inspect `Status`, `ErrorCode` and `ServiceResponse` if available. For a primary redirect, check the target and whether its required delay fits the attempt budget. Otherwise correct the request, authorization or policy; don't try another ledger to avoid rejection. |
| `Uncertain` | The server may have executed the request. Reconcile before resubmitting. A timeout or a dropped connection isn't evidence that nothing was written. |
| `Accepted` | Resume using `Reference` if available. Keep the origin and native ID even on a server error. If identifiers are absent or inconsistent, investigate; don't manufacture a reference or start another write. |
| `Invalidated` | The accepted ID cannot commit. This says nothing about earlier uncertain attempts. Reconcile before deciding whether to create a new write. |

The set never resubmits after observing acceptance, including on a failed poll, malformed response or invalidation. By default it can move on after a proven pre-submission failure, such as a refused connection. A connection timeout is different: if the transport can't prove the request was never sent, the outcome is `Uncertain`. A generic 408, 429, 5xx or lost response without acceptance evidence is also ambiguous.

Set `IsAmbiguousWriteRetryEnabled` to `true` **only** if you can reconcile duplicate entries or multiple valid registrations, even on one ledger. A success on B doesn't rule out a write on A. Don't wrap the whole operation in an unconditional retry policy.

### Budgets and cooldown

| Option | Default | Scope |
| --- | --- | --- |
| `MaxAdditionalPasses` | 1 | Extra passes, not individual retries. Zero still allows one attempt per eligible destination when safe. A named call has one candidate. |
| `AttemptTimeout` | 5 seconds | One destination attempt including identity, authorization and primary redirects, or one poll. |
| `OperationTimeout` | 30 seconds | Submission, backoff and any requested wait. Each later explicit wait has its own budget. |
| `RetryMode`, `RetryDelay`, `MaxRetryDelay` | Exponential, 200 ms, 2 seconds | Jittered backoff between passes and on transient polling failures. `Fixed` is also available. |
| `FailedLedgerSkipDuration` | 30 seconds | Soft cooldown for future automatic writes after a transient submission failure or observed completion outage. |

The ceiling is the number of writers times one plus the number of extra passes. No parallel or speculative submissions are made for one write. If all writers are cooling, a pass tries only the one that failed longest ago. Server retry delays on a failed writer take precedence, including on named calls. After a transient failure of the initial identity lookup, an extra pass tries other eligible writers first or waits until a new lookup is allowed. A required delay that won't fit the remaining budget fails the call.

After a pending response, the default wait uses a 100 ms polling interval with jitter, separate from retry backoff. Server retry delays still take precedence. To reduce polling traffic, use `WaitUntil.Started` and pass a longer interval to `WaitForCompletion` or `WaitForCompletionAsync`.

Keep explicit polling intervals shorter than `OperationTimeout`. If the next poll won't fit, the wait fails without shortening the interval. Budgets use cooperative cancellation, not a hard wall-clock guarantee over blocking credentials, TLS callbacks or transports. Point reads, verification and direct `GetLedgerClient` calls use native behavior, not the set's write budget.

An outage observed while polling a named or automatic write can suppress its origin for **later** writes. Repeated pending responses exhausting a wait budget also count. A single pending response, `Started` alone, caller cancellation alone or an application rejection doesn't. There's no background polling. Direct child calls don't update routing health.

An HTTP 404 with error code `FrontendNotOpen` during submission or polling puts that ledger on cooldown for future automatic writes. It never triggers another submission for the current write. Other ledger 404s don't trigger this cooldown by themselves.

### Troubleshooting

Use [Azure SDK diagnostics](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/Azure.Core/samples/Diagnostics.md) to correlate requests with the set's routing, skip, primary redirect and poll events. Check the ledger name, phase and HTTP status. Don't log credentials, certificates, payloads, tags, locators, receipts or raw response bodies. Azure.Core HTTP logs and traces can include native transaction or entry IDs in request paths. Redact those paths before exporting diagnostics if the IDs are sensitive.

- If several cold members fail together, check connectivity to the Identity Service and the shared credential provider. Each ledger has its own TLS pin. The client coalesces identity lookups and throttles refresh after a mismatch. Signing Transparency requires a fresh lookup on the first new handshake after the five-minute pin lifetime. An authenticated connection can still be reused during an Identity Service outage, but a failed refresh never authorizes a new handshake with an expired pin or mismatched chain.
- For redirect failures, allow the configured HTTPS host and its legitimate primary nodes on the same port. The client rejects changed operations and untrusted destinations. Never disable TLS verification to restore availability.
- For a 401, 403 or policy failure, check authorization on the selected ledger and renew credentials where needed. The set doesn't automatically replay a submission on a bearer challenge. Use the set options rather than relying on process-wide custom transports, retry policies or logging allowlists.
- Initial credential acquisition counts toward `AttemptTimeout`. If it consistently takes longer, warm up the credential first or increase the attempt timeout within the total operation budget.

## Migrate from a single ledger

Start with your existing ledger. You don't need to copy entries or provision another ledger to try the set client.

1. **Upgrade the package first.** Restore and build your application with the preview before changing how it writes. If NuGet reports `NU1605` or `NU1109`, check direct references and centrally pinned versions of `Azure.Core` and `Microsoft.Identity.Client`. Update conflicting pins to meet the dependency requirements in the restore message.
2. **Update storage and readers.** Keep a distinct field for the set's `operation.Id`. A native ID such as `7.42` can occur on more than one ledger, so don't use it alone as a unique key. For older records, use the known original ledger name, not the first writer in today's configuration.

   | Workload | Qualify an existing native ID | Submit new writes |
   | --- | --- | --- |
   | Confidential Ledger | `new ConfidentialLedgerEntryReference(ledgerName, transactionId, collectionId)` | `ConfidentialLedgerSetClient.PostLedgerEntryAsync` |
   | Signing Transparency | `new CodeTransparencyEntryReference(ledgerName, entryId)` | `CodeTransparencySetClient.CreateEntryAsync` |

3. **Switch new writes to the set.** Configure the existing ledger as the only `ReadWrite` destination. Submit each event through the set, not both clients. Use `WaitUntil.Started` and save `operation.Id` and `operation.UncertainAttempts` as separate fields in the same record before waiting. Direct writes through `GetLedgerClient` retain native retries. The set doesn't retry [ambiguous submissions](#handling-failures) by default.
4. **Test recovery.** After a restart, read an older record and resume an accepted operation without another submission. If you [roll back to one writer](#onboard-drain-and-retire), keep readers that support both ID formats and every origin.

## Deploy independent ledgers

The [Bicep example](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/confidentialledger/ledger-set.bicep) creates ordinary [ledger resources](https://learn.microsoft.com/azure/templates/microsoft.confidentialledger/2026-02-23/ledgers), not a managed set. Use a resource group and unique new names. Review quota, available regions, independent failure domains, network restrictions, per-ledger costs and capacity with a writer down. Ten is the client limit, not a service quota.

Supply a `members` parameter like this, using permitted regions and names you control:

```json
[
  { "name": "audit-a", "location": "eastus", "access": "readwrite" },
  { "name": "audit-b", "location": "westus", "access": "read" }
]
```

Choose **one** `application` parameter per deployment:

- **Confidential Ledger**: set `applicationType` to `ConfidentialLedger` and supply `administratorObjectId` and `contributorObjectId` for distinct Microsoft Entra principals in the deployment tenant. The example creates private ledgers. `access` doesn't grant or revoke roles: both principals are configured on every ledger, including a `read` member.
- **Signing Transparency**: your subscription must be enabled to provision `CodeTransparency` ledgers. The template doesn't enable access. Use distinct names for these ledgers, `applicationType` set to `CodeTransparency`, and a `configuration` object containing your approved `policy` and `authentication` objects. See [SCITT configuration](https://github.com/microsoft/scitt-ccf-ledger/blob/main/docs/configuration.md). Supply the configuration itself, not a governance proposal or an encoded string. The example creates public ledgers; don't submit confidential material. Review access to published evidence, files and indexes separately.

Never include tokens, private keys or passwords. Review the template and your parameters with `az deployment group what-if` before creating resources. Inspect each `destinations` output's resource ID, name, `endpoint`, `identityServiceUri` and `access`. Confirm the endpoints and identity service match the supported cloud. For Signing Transparency, inventory the approved issuer hosts from those endpoints. Promote only reviewed descriptors to application configuration, not raw discovery results.

## Onboard, drain and retire

1. **Start with one writer.** Deploy readers and durable qualified references first. Verify application access, representative positive and negative requests, private routes, primary redirects and identity refresh on each prospective member. Check ACL permissions and data conventions, or signing policy, credentials and verifier keys. An ARM deployment isn't atomic across ledgers and doesn't establish effective access. Omitting an existing principal isn't a revocation.
2. **Enable a writer.** Add the new issuer to the appropriate verifier policy first. Construct a replacement client from the complete trusted snapshot and publish it atomically to new callers. Drain all users of the old client, including operation handles, before disposing it. Reuse a client per policy boundary, not one per write. Test outages and recovery on isolated ledgers; don't shadow-write production events.
3. **Drain or roll back.** Change the destination to `read` in every writer's snapshot. Stop explicit and child writes there too. Resolve outstanding IDs and old clients before removing write permissions. If a stream moves, coordinate the cutover and read current from its previous origin until the first new value commits. Roll back new writes to a known writer without losing other origins or the readers that understand them.
4. **Retire.** Keep historical members and approved verification keys for as long as required. Remove live issuer trust before deleting a ledger. Don't reuse deleted names or treat a new ledger at the same name as the same history. A rotating TLS certificate isn't an immutable identifier for a ledger's lifetime.
