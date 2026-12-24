# Should `CosmosClientOptions` inherit from Azure.Core `ClientOptions`?

> **Recommendation for API review:** Match Storage's .NET entry points where the behavior matches. Keep `CosmosClientOptions` standalone and pass typed settings to Rust. Inheriting `ClientOptions` also exposes executable policies and a replaceable HTTP transport that the current Gateway path cannot honor. See [the 13-row feasibility assessment](#storage-entry-point-feasibility) for what can change independently.

For a short API-review summary, see [Immediate impact of inheriting `ClientOptions`](CosmosClientOptions-Inheritance-Immediate-Impact.md). It separates the effects of changing the base type from the risks of adding a managed retry loop.

## 1. Question

`BlobClientOptions` inherits from `ClientOptions`:

```csharp
public partial class BlobClientOptions : ClientOptions
```

That works because Blob Storage sends generated REST requests through Azure.Core's `HttpPipeline`. A Blob request uses the inherited values for:

- `Transport`;
- `Retry` and `RetryPolicy`;
- `Diagnostics`;
- custom policies added with `AddPolicy`;
- telemetry/application identity.

The question is whether the V4 Cosmos options should do the same:

```csharp
public sealed class CosmosClientOptions : ClientOptions
```

The answer depends less on C# inheritance and more on whether `ClientOptions` accurately describes the behavior customers will receive.

## 2. The two execution models

### Azure Storage

```text
Blob public API
    -> convenience logic
    -> generated REST client
    -> HttpMessage
    -> HttpPipeline
    -> RetryPolicy
    -> authentication and other policies
    -> HttpPipelineTransport
    -> one physical HTTP attempt
```

`ClientOptions` is part of that execution model. A custom policy or transport is not merely configuration metadata: Azure.Core actually invokes it.

### Current Cosmos V4

```text
Cosmos public API
    -> managed validation and model conversion
    -> native operation request
    -> native setup, resolution and operation submissions as needed
    -> Rust operation pipeline
        -> metadata/routing/session logic
        -> retry/failover/hedging
        -> Gateway/Gateway V2 HTTP attempts
    -> native completion queue
    -> managed response
```

There is no Azure.Core `HttpPipeline` on this public path. One managed submission may produce zero, one, or several native HTTP attempts. For example, a point read resolves a container and submits the item separately. Repeating an entire managed operation is not equivalent to retrying a single HTTP request.

That distinction is the central reason not to inherit automatically.

## 3. What inheritance would compile

If `CosmosClientOptions` inherited from `ClientOptions`, callers would immediately see code such as:

```csharp
CosmosClientOptions options = new CosmosClientOptions();

options.Transport = new HttpClientTransport(httpClient);
options.Retry.MaxRetries = 5;
options.Retry.Mode = RetryMode.Exponential;
options.Diagnostics.IsLoggingEnabled = true;
options.AddPolicy(customPolicy, HttpPipelinePosition.PerRetry);
```

The code would compile, but the current Cosmos path would not run those values through an `HttpPipeline`.

A compiled public member therefore needs an explicit behavior:

1. it is supported and mapped to native/managed Cosmos behavior;
2. it is rejected before I/O;
3. or it should not be exposed. Documenting an ignored policy as advisory does not satisfy its contract.

## 4. Pros of inheritance

| Pro | Detailed benefit |
|---|---|
| Familiar Azure SDK shape | Experienced Azure SDK users already know how to inspect or configure retry, diagnostics, and transport settings. |
| Stronger naming consistency | The class would visually align with Blob, Key Vault, and other `ClientOptions`-based data-plane clients. |
| Potential tooling compatibility | Generic Azure SDK builders, analyzers, samples, and host tooling may assume a `ClientOptions`-derived options type. |
| Shared diagnostics vocabulary | `Diagnostics.ApplicationId`, telemetry switches, logging, and distributed-tracing terminology could be reused instead of inventing parallel names. |
| Possible reuse of validation utilities | Azure.Core already has established retry and diagnostics types, defaults, and documentation patterns. |
| Fewer duplicate types for mapped settings | If a setting has a true 1:1 mapping, reusing an Azure.Core property is preferable to creating an equivalent Cosmos-specific property. |
| Easier future managed-pipeline transition | If V4 later gains a genuine managed or per-attempt `HttpPipeline`, inherited members could become meaningful without changing the base type again. |
| Repository guideline alignment | Azure SDK design rules generally expect service client options to inherit from `ClientOptions` when the service uses the standard pipeline. |

## 5. Cons and risks

### 5.1 `Transport` would be misleading

The strongest argument against inheritance is `ClientOptions.Transport`.

In Storage, this is accurate:

```csharp
BlobClientOptions options = new BlobClientOptions
{
    Transport = new HttpClientTransport(httpClient)
};
```

The assigned transport eventually receives each managed `HttpMessage` attempt.

In current Cosmos V4, this would not be accurate:

```csharp
CosmosClientOptions options = new CosmosClientOptions
{
    Transport = new HttpClientTransport(httpClient)
};
```

Rust still owns the physical Gateway/Gateway V2 transport. The `HttpClientTransport` would not receive native HTTP attempts.

A custom Azure.Core transport is therefore not a transport swap for Cosmos; it is an unrelated object unless the architecture changes.

### 5.2 `AddPolicy` would imply per-attempt semantics that do not exist

Storage users can write:

```csharp
options.AddPolicy(policy, HttpPipelinePosition.PerRetry);
```

The policy executes for the initial attempt and every retry.

Cosmos V4 has no such execution point. The public path can notify managed code:

- before logical submission;
- after native completion;
- from narrowly designed FFI callbacks, such as token acquisition;
- through completed-attempt diagnostics.

It cannot run arbitrary `HttpPipelinePolicy` logic between native requests.

Accepting a policy and not running it at the expected boundary would break a caller's assumptions about:

- authentication;
- custom headers;
- request mutation;
- response observation;
- logging;
- fault injection;
- retry interception.

### 5.3 `RetryPolicy` cannot be translated to native behavior

A replacement `RetryPolicy` contains executable managed code. The current FFI submits a snapshot of supported scalar/structured values; it does not serialize or invoke a .NET retry policy.

```csharp
options.RetryPolicy = customRetryPolicy;
```

There is no general mapping for arbitrary code to:

```text
runtime defaults -> client defaults -> request overrides -> native retry pipeline
```

A custom policy may depend on response headers, exception types, request bodies, previous managed `HttpMessage` state, and custom side effects. Those objects do not exist in the same form inside the native pipeline.

### 5.4 Generic `RetryOptions` are semantically different

Azure.Core exposes generic REST retry settings:

```csharp
options.Retry.MaxRetries
options.Retry.Mode
options.Retry.Delay
options.Retry.MaxDelay
options.Retry.NetworkTimeout
```

Current Cosmos distinguishes several native behaviors:

```csharp
CosmosOperationOptions.ThrottlingRetry.MaxRetryCount
CosmosOperationOptions.ThrottlingRetry.MaxRetryWaitTime
CosmosOperationOptions.MaxFailoverRetryCount
CosmosOperationOptions.MaxSessionRetryCount
CosmosOperationOptions.EndpointUnavailabilityTtl
CosmosOperationOptions.HedgingEnabled
CosmosOperationOptions.AvailabilityStrategy
CosmosOperationOptions.EndToEndTimeout
```

`MaxRetries` is therefore ambiguous. It cannot safely mean all of the following:

- throttling retries;
- region failover retries;
- session retries;
- hedging attempts;
- metadata requests;
- query/fan-out transport invocations.

Mapping `MaxRetries` only to throttling would be surprising. Mapping it to every category would be incorrect.

`NetworkTimeout` is also not the same concept as Cosmos `EndToEndTimeout`:

- `NetworkTimeout` bounds an individual Azure.Core network operation;
- Cosmos `EndToEndTimeout` describes the resolved native logical-operation budget.

### 5.5 `DiagnosticsOptions` are not a 1:1 model

Some concepts can be reused conceptually, such as:

- application identity;
- telemetry;
- distributed tracing;
- diagnostics enablement.

But many inherited members have no direct current mapping:

- `IsLoggingEnabled` cannot automatically create an Azure.Core HTTP `LoggingPolicy`;
- `IsLoggingContentEnabled` does not imply that Rust bodies are copied or logged;
- `LoggedContentSizeLimit` has no native HTTP-policy equivalent;
- `LoggedHeaderNames` and `LoggedQueryParameters` do not control a native `HttpMessage` sanitizer;
- `IsDistributedTracingEnabled` does not prove W3C trace headers are injected on each native attempt.

The current Cosmos model exposes more precise concepts:

```csharp
CosmosClientOptions.DiagnosticsVerbosity
CosmosClientOptions.DiagnosticsHandler
CosmosRuntimeOptions.ApplicationId
CosmosResponse.Diagnostics
CosmosResponse.Headers
CosmosDiagnosticAttempt
```

Reusing `DiagnosticsOptions` without a precise mapping could suggest behavior that the native driver does not provide.

### 5.6 Runtime-scoped and client-scoped values can conflict

A `CosmosRuntime` may be shared by multiple attached clients. Runtime-scoped settings include:

- native runtime execution resources;
- authentication cache sharing for the same account;
- user-agent suffix/application identity;
- runtime operation defaults.

If every `CosmosClientOptions` inherited a separate `Diagnostics.ApplicationId`, the SDK would need to define what happens when multiple clients with different values attach to one runtime.

Options include:

- reject the mismatch;
- use the first value;
- make the per-client value diagnostic metadata only;
- require it to be configured on `CosmosRuntimeOptions`.

The latter is closer to the existing architecture. Inheriting a misleading per-client `ApplicationId` does not solve that ownership question.

### 5.7 Unsupported inherited settings may be silently ignored

A public SDK should not accept a custom value and silently do nothing.

The current Cosmos assembly cannot reliably use a supported public hook to inspect all pipeline configuration state inside `ClientOptions`:

- the policy registration list is internal;
- custom transport state is internal/derived from setter use;
- `Transport` and policies are not virtual extension points;
- `Retry` and `Diagnostics` are mutable nested objects without a complete “explicitly set by caller” signal.

Cosmos could reject obvious cases, but reliable rejection of every unsupported inherited setting would likely require new Azure.Core capability-detection APIs or an API refactor.

### 5.8 Snapshot semantics become harder

The current Cosmos option model snapshots owned option collections and resolves immutable runtime/client/request layers.

`ClientOptions` adds mutable reference state:

- `HttpPipelineTransport`;
- `RetryPolicy`;
- per-client policy registrations;
- nested `RetryOptions`;
- nested `DiagnosticsOptions`;
- custom classes whose state is not owned by Cosmos.

A correct snapshot policy would need to answer:

- Is a custom transport retained by identity?
- Is a policy retained by identity?
- Can options mutate after client construction begins?
- Is a shared custom policy safe for concurrent native operations?
- How are unsupported pipeline values detected before native I/O?

Inheritance would introduce more ownership questions than it solves.

### 5.9 Future Azure.Core additions become accidental Cosmos APIs

Every public member later added to `ClientOptions` would become visible on `CosmosClientOptions`.

That can create an accidental compatibility promise even when no Cosmos behavior exists yet. It also increases the chance that a future standard property is not rejected until after an API has shipped.

### 5.10 A misleading familiar API is worse than a small unfamiliar API

A standalone but precise surface is easier to learn once the caller understands:

```text
runtime defaults -> client defaults -> request overrides -> native operation
```

An inherited but partially functional surface is more dangerous because it invites familiar usage that does not have familiar execution semantics.

## 6. Pros and cons table

| Consideration | Inherit `ClientOptions` | Keep standalone |
|---|---|---|
| Caller familiarity | Stronger | Requires learning Cosmos-specific options |
| Azure SDK guideline consistency | Stronger | Requires an explicit architecture exception |
| Accurate `Transport` semantics | No, unless the native architecture changes | Yes |
| Accurate retry-policy semantics | No for arbitrary managed policies | Yes for native declarative options |
| Per-attempt custom policy support | Not available | Not falsely advertised |
| Diagnostics familiarity | Partially reusable names | Native-specific, more precise types |
| Generic tooling compatibility | Potentially better | May require service-specific hooks |
| Prevention of unsupported configuration | Hard; new Azure.Core inspection APIs are needed | Natural; only supported values are exposed |
| Future `ClientOptions` additions | Automatically widen the public Cosmos surface | Do not affect Cosmos |
| Snapshot complexity | Higher | Lower |
| Runtime/client option ownership | Ambiguous | Can be separated explicitly |
| Current implementation cost | Low code change, high semantic/API cost | Already aligned with current architecture |
| Current recommendation | Not recommended | Recommended |

## 7. Could inheritance still be made correct?

Yes, but not by changing the base type alone.

A safe inheritance design would require all of the following:

### 7.1 Supported-capability validation

Azure.Core would need a supported API that lets a service validate whether the caller configured pipeline-only state, including custom:

- transport;
- retry policy;
- per-call policies;
- per-retry policies;
- before-transport policies;
- response/logging behavior that cannot be mapped natively.

Cosmos would fail before I/O with a clear error for unsupported inherited configuration.

### 7.2 Do not map generic retry values blindly

If any `RetryOptions` fields are supported, the mapping must be narrow and explicit. For example, Cosmos could decide that a particular Azure.Core retry property maps only to native throttle retries, and document every other native retry category separately.

The SDK must also distinguish inherited defaults from explicit caller choices. Otherwise, simply constructing `CosmosClientOptions` could overwrite native retry defaults with Azure.Core defaults.

### 7.3 Define diagnostics mapping explicitly

At minimum, document whether each `DiagnosticsOptions` member:

- maps to native runtime/client options;
- maps to managed logical-operation diagnostics;
- maps to native attempt diagnostics;
- is rejected;
- is unsupported.

`IsLoggingContentEnabled`, for example, must never be accepted if there is no safe implementation.

### 7.4 Define transport behavior

One option is to support only the default/no-op state and reject any customer transport. Another is to introduce a Cosmos-specific operation transport abstraction. The latter is not an `HttpPipelineTransport`, because it needs to exchange logical operations rather than `HttpMessage` instances.

If a Cosmos-specific transport is desired, it should have an explicit public type and behavior rather than being smuggled through `ClientOptions.Transport`.

### 7.5 Add compatibility tests

Tests should prove that:

- default construction behaves as expected;
- unsupported custom transport is rejected;
- unsupported policies are rejected;
- supported mappings reach the native option snapshot;
- configuration cannot be silently ignored;
- option mutation after client construction has defined behavior;
- runtime and client diagnostics values do not conflict;
- no second retry loop is created.

## 8. Alternatives

### Alternative A: Current standalone options type — recommended

```csharp
public sealed class CosmosClientOptions
{
    public CosmosRuntime Runtime { get; init; }
    public CosmosOperationOptions Operation { get; init; }
    public CosmosRoutingStrategy Routing { get; init; }
    public bool? ResourceNameValidation { get; init; }
    public CosmosDiagnosticsVerbosity DiagnosticsVerbosity { get; init; }
    public Action<CosmosOperationDiagnostic> DiagnosticsHandler { get; init; }
}
```

Pros:

- every property is intentionally supported;
- no misleading Azure.Core transport/policy members;
- native option layering is explicit;
- runtime-scoped and client-scoped values can be separated;
- a future API addition is reviewed for Cosmos semantics first.

Cons:

- callers learn a Cosmos-specific options vocabulary;
- generic tools need service-specific awareness;
- repository/API guidance may require an explicit exception.

### Alternative B: Direct inheritance plus rejection of unsupported members

```csharp
public sealed class CosmosClientOptions : ClientOptions
```

Pros:

- familiar API shape;
- no duplicated base types;
- potential consistency with existing services.

Cons:

- requires Azure.Core inspection/validation support;
- inherited transport and policy members remain visible;
- generic retry/diagnostic mapping is complex;
- likely fails the principle that a public setter should have meaningful behavior.

### Alternative C: A shared abstract capability base without `HttpPipeline` members

A future Azure.Core or shared type could expose only concepts that all clients truly share, for example:

- application identity;
- logical operation diagnostics callbacks;
- retry intent that is transport-neutral;
- configuration snapshot behavior.

This would preserve common vocabulary without exposing `HttpPipeline`-specific state. It would require a broader cross-SDK design and should not be invented only for Cosmos.

### Alternative D: A Cosmos-specific transport abstraction

If public transport replacement is a requirement, define a purpose-built contract:

```csharp
public interface ICosmosOperationTransport
{
    // Logical Cosmos operation in; final result/streaming completion out.
}
```

This could support:

- an alternate native/managed logical-operation implementation;
- test decorators;
- diagnostics wrappers;
- a future transport implementation.

It would not automatically expose per-HTTP behavior because one logical operation can contain multiple native attempts.

A distinct transport abstraction avoids pretending that `HttpPipelineTransport` applies.

## 9. Recommendation

### Current recommendation

Keep `CosmosClientOptions` standalone.

The current implementation already has a precise design:

- `CosmosRuntimeOptions` for shared runtime execution identity and defaults;
- `CosmosClientOptions` for client defaults and diagnostics;
- `CosmosOperationOptions` for layered native operation behavior;
- operation-specific option types for item, feed, management, batch, patch, and throughput semantics;
- `CosmosDiagnostics` and `DiagnosticsHandler` for observed native outcomes.

This design matches the actual V4 boundary.

### Storage entry point feasibility

**Baseline: 2026-12-23, .NET checkout `229a467c896`, native ABI `0.4.0`.** This table tracks the 13 areas originally rated **Partially similar**. The first two are implemented in the working tree and are now **Similar** in the [comparison table](../../../storage/STORAGE_VS_COSMOS_V4_PIPELINE_COMPARISON.md#2-current-at-a-glance-comparison). Implementation does not imply API approval.

The [interop design, §13](V4-RustInterop-Design.md#13-clarifications-from-central-team) permits bypassing `HttpPipeline` (C-2); it does not approve an exception to public options conventions (C-5/C-6). [D-5 and D-13](V4-RustInterop-Design.md#15-appendix--decision-log) put HTTP and retry decisions in Rust. They do not require .NET callers to learn a different way to get a local resource reference, configure DI or catch service failures.

| Original area | Status or feasibility | Storage-like entry point or action | Reason to keep a difference |
|---|---|---|---|
| First use and eager startup | **Implemented** | `CosmosDatabase.GetContainer(id)` and `CosmosClient.GetContainer(databaseId, containerId)` validate IDs and create a [local reference](../src/CosmosClient.cs#L226-L243) without acquiring a driver lease. | `GetContainerAsync` still resolves an existing container and `CreateAsync` initializes the account eagerly. A local reference does not check existence. [Construction tests](../tests/Azure.Data.Cosmos.Tests/CosmosClientConstructionTests.cs). |
| Configuration and DI | **Implemented (experimental)** | [CosmosClientSettings](../src/CosmosClientSettings.cs) derives from `ClientSettings`. [AddCosmosClient and AddKeyedCosmosClient](../src/CosmosClientHostExtensions.cs) create lazy singletons through the settings constructor. [Tests](../tests/Azure.Data.Cosmos.Tests/CosmosClientSettingsTests.cs) cover both credential paths. | The [Azure.Core host APIs](../../../core/Azure.Core/src/Identity/ConfigurationExtensions.cs#L239-L295) constrain the **settings**, not the service options. The [configuration schema](../schema/ConfigurationSchema.json) exposes Cosmos defaults, not HTTP pipeline controls. These APIs carry `SCME0002`. |
| Configuration snapshot | **Managed change** | Keep a single validated snapshot at construction. Offer settable configuration input for host binding and a shared conversion to the existing immutable options. Test that mutating the input later cannot affect an existing client. | Match the construction guarantee, not the exact copy algorithm. [Cosmos options](../src/CosmosClientOptions.cs) deliberately retain the runtime and observer; Storage also retains object references. No need to make the request snapshot mutable. |
| Token credentials | **Already similar at entry** | Keep `new CosmosClient(uri, credential, options)` with the same `TokenCredential` abstraction. Configure the identity on the credential. | Storage's audience and tenant-discovery switches are not generic credential options. The [native token request](../src/Interop/NativeTokenAbi.cs) carries an ID and scope, not tenant or claims. Require a supported driver/service contract before promising equivalent challenges or CAE. |
| Account-key authentication | **Partial** | Keep the key-credential overload. Document that it captures the current key and use a new client with isolated authentication state when replacing it. | [Storage supports key updates](../../../storage/Azure.Storage.Common/src/StorageSharedKeyCredential.cs). V4 captures `AzureKeyCredential.Key` at construction. In-place rotation needs safe native credential/cache invalidation or coordinated client replacement and draining. |
| Service permissions | **Service-specific** | Make the supported permission matrix and errors explicit. Distinguish ARM provisioning from Entra item access. | A .NET wrapper cannot grant permissions. Current [management writes](../src/CosmosManagementClients.cs#L30-L35) and [throughput operations](../src/CosmosThroughputClients.cs) enforce account keys. Do not silently use another credential or invoke ARM inside a data operation. |
| Caller cancellation | **Partial** | Retain the final optional `CancellationToken`, consistent pre-admission checks and `OperationCanceledException`. Bound the startup wait separately from the item deadline. | The current binding can stop waiting while admitted work holds its lease. Aborting a specific native send needs driver support. Never cancel other callers' shared discovery or promise write rollback. [Item execution](../src/CosmosItemClient.cs) and [feed budgets](../src/Interop/NativeFeedBudget.cs) illustrate the distinction. |
| Diagnostics | **Partial** | Add standard .NET activities and sanitized events for logical calls, including pages and batches. Preserve `DiagnosticsHandler` timing for point items and the optional typed snapshot. | [Retained attempts](../src/CosmosDiagnostics.cs) can be compacted. They are not live policy callbacks. A managed span cannot by itself inject trace context into Rust's sends. `ApplicationId` is currently runtime-scoped. |
| Custom headers | **Partial** | Use [declarative `CustomHeaders`](../src/CosmosOperationOptions.cs) for client defaults and request overrides. Preserve `null` for inherit and an empty map for clear. Validate delivery on supported Gateway paths. | A static header can cover a stable `PerCall` use case. It cannot inspect a 429 and compute a different header for the next send. That requires an explicit native feature or a per-exchange contract. |
| Responses and headers | **Partial** | Standardize access to final status, headers and optional content. Consider a typed convenience result for reads with a defined body. Keep request charge, activity ID, session token and diagnostics available. | `Response<T>` requires an [Azure response](../../../core/Azure.Core/src/Response.cs). Adapt only if the metadata is truthful. Do not invent an HTTP exchange for local failures, aggregate pages or multi-step batches, or describe copied `BinaryData` as a network stream. |
| Error handling | **Already similar at entry** | Keep `catch (RequestFailedException)` for common status/code handling. Catch `CosmosException` first when substatus, `FromWire`, `RetryAfter` or diagnostics matter. | [CosmosException](../src/CosmosException.cs) already derives from the common type. Its `Response` is a Cosmos result; the base `GetRawResponse()` need not be populated. Keep caller cancellation and local deadlines distinguishable from service errors. |
| Feed/paging | **Partial** | Offer `await foreach` for finite queries. Consider `AsyncPageable<T>` for result sets with accurate page response metadata and supported continuations. Dispose the cursor on early exit and create a fresh one per enumeration. | [Azure pages](../../../core/Azure.Core/src/Page.cs) require a raw response. Some query checkpoints are unsupported, read-many cannot resume, and an empty change-feed poll does not end the feed. Keep the [explicit reader/pager](../src/CosmosFeedPager.cs) for these cases. |
| Lifetime and identity isolation | **Partial** | Recommend one reusable client per endpoint, identity and settings set. Let DI own clients it creates and dispose them on shutdown. Document ownership of any explicitly supplied runtime. | [Same-account native caches](../src/CosmosRuntime.cs) may include authentication state. Use separate runtimes across identities. A DI key names a registration; it does not isolate native state. V4 must drain active work and release native resources. |

### Familiar options without a second retry policy

**Use the existing options initializer first.** These are current call sites, not a proposed overload. Assume an authorized `TokenCredential credential` and the appropriate HTTPS endpoints. The counts intentionally have different meanings.

```csharp
BlobClientOptions storageOptions = new BlobClientOptions();
storageOptions.Retry.MaxRetries = 2; // Per eligible REST request.
BlobServiceClient storage = new BlobServiceClient(blobEndpoint, credential, storageOptions);

CosmosClientOptions cosmosOptions = new CosmosClientOptions
{
    Operation = new CosmosOperationOptions
    {
        ThrottlingRetry = new CosmosThrottlingRetryOptions
        {
            MaxRetryCount = 2, // 429 retries per native transport invocation only.
            MaxRetryWaitTime = TimeSpan.FromSeconds(5)
        },
        EndToEndTimeout = TimeSpan.FromSeconds(10)
    }
};
using CosmosClient cosmos = new CosmosClient(cosmosEndpoint, credential, cosmosOptions);
```

If the nested initializer is the usability problem, solve **that** problem in .NET. A possible **configuration-only** shape for review is `settings.Retry.Throttling.MaxRetryCount`, `settings.Retry.MaxSessionRetryCount` and `settings.Retry.MaxFailoverRetryCount`. Bind them into the existing `Operation` model before constructing the client. Do not expose two independently writable sources of truth. Prefer the existing shape unless usability testing justifies another one.

| Storage expectation | V4 decision | Reason |
|---|---|---|
| `Retry.MaxRetries` | Keep throttle, session and failover limits separate. | One generic value cannot express which category to limit. A hedge is not a retry. |
| `Retry.Mode`, `Delay`, `MaxDelay` | Leave the algorithm in Rust. | A cumulative 429 wait budget is not a fixed delay or a cap on each backoff. |
| `Retry.NetworkTimeout` | Retain `EndToEndTimeout` as an operation budget. | It excludes initial discovery; each feed fetch has a fresh budget. It is not a socket timeout. |
| `RetryPolicy`, `AddPolicy`, `Transport` | Do not expose as no-ops or wrap the whole operation in another retry loop. | .NET cannot intercept intermediate native responses. Two outer retries and two inner retries could send the same data operation up to nine times in a simple persistent-failure case, before other work. |

**Why not inherit and throw?** A non-null `RetryPolicy` is visible, but [ClientOptions](../../../core/Azure.Core/src/ClientOptions.cs) keeps its policy list and explicit-transport flag internal. `AddPolicy` is nonvirtual; hiding it does not prevent a call through a base reference. `ClientOptions.Default` can supply inherited settings, and the retry properties do not track whether a value was explicitly chosen. Rejecting every non-default value is not reliable, and copying defaults can silently replace Rust's own defaults. A supported Azure.Core capability check could help with rejection, not with execution.

### Design reconciliation and acceptance checks

Treat [§§6.6–6.12 of the draft](V4-RustInterop-Design.md#66-diagnostics) as a mix of historical behavior and goals. For the current binding:

- **§6.10:** “0 means inherit” is not a general rule. Omitted values inherit; a zero throttle count disables that category, zero wait disables waiting, and an explicit zero operation timeout becomes one second. [Native mapping](../src/Interop/NativeOptions.cs) starts with native defaults and overlays supplied fields. Check omitted, zero, false and empty values through direct and keyed/unkeyed configuration.
- **§§6.6, 6.8–6.9:** Completion queues do not imply an entirely callback-free ABI. Token acquisition and snapshot visitors exist. Managed telemetry and native abort are not established by the draft. Test cancellation before and after admission, late cleanup, observer isolation and credential separation.
- **§6.12:** The shipped-shape proposal for `AsyncPageable<T>` is not the current cursor contract. Test empty pages, unsupported checkpoints, resumption and early disposal before adding an adapter.
- **Retry proof:** On one public client, use a controlled endpoint with persistent eligible 429s, ample wait/deadline budgets, no hedging or failover, and a single data leg. Client default `2`, request override `0`, then inherited `2` should produce `3 / 1 / 3` data sends. Count discovery and metadata separately. This is an acceptance criterion, not a measured result.

**Next steps:** Review the new local references and experimental settings/DI surface. Then align logical diagnostics and finite query enumeration. Escalate only required wire-level gaps to the driver team.

### When to reconsider inheritance

Reconsider if one or more of these becomes true:

1. Cosmos requests use an actual Azure.Core `HttpPipeline`.
2. Native FFI exposes a supported per-attempt callback pipeline.
3. A custom `HttpPipelineTransport` can replace Rust's physical HTTP transport.
4. Azure.Core adds supported pipeline-capability validation APIs.
5. Generic `RetryOptions` and `DiagnosticsOptions` have agreed semantic mappings to native behavior.
6. API review requires standard inheritance and accepts documented rejection of unsupported members.

Until then, inheritance would optimize familiarity while sacrificing correctness.

## 10. Proposed API-review decision statement

> `CosmosClientOptions` remains a standalone options type because Azure.Core `ClientOptions` represents managed per-attempt pipeline configuration, while the Cosmos V4 client submits a logical operation to a native driver that owns transport attempts, retries, and routing. Exposing inherited `Transport`, `RetryPolicy`, and `AddPolicy` members without equivalent native semantics would create false public API contracts. A future inheritance decision will be revisited if Cosmos gains a true managed or native per-attempt policy extension point and Azure.Core can validate unsupported inherited configuration before I/O.

## 11. Relevant source locations

### Blob Storage reference

- `sdk/storage/Azure.Storage.Blobs/src/BlobClientOptions.cs`
- `sdk/storage/Azure.Storage.Common/src/Shared/StorageClientOptions.cs`
- `sdk/core/Azure.Core/src/ClientOptions.cs`
- `sdk/core/Azure.Core/src/Pipeline/HttpPipelineBuilder.cs`
- `sdk/core/Azure.Core/src/Pipeline/HttpPipelineTransport.cs`

### Current Cosmos V4

- `sdk/cosmosdb/Azure.Data.Cosmos/src/CosmosClient.cs`
- `sdk/cosmosdb/Azure.Data.Cosmos/src/CosmosClientOptions.cs`
- `sdk/cosmosdb/Azure.Data.Cosmos/src/CosmosOperationOptions.cs`
- `sdk/cosmosdb/Azure.Data.Cosmos/src/CosmosRuntime.cs`
- `sdk/cosmosdb/Azure.Data.Cosmos/src/CosmosDiagnostics.cs`
- `sdk/cosmosdb/Azure.Data.Cosmos/src/Interop/NativeOptions.cs`
- `sdk/cosmosdb/Azure.Data.Cosmos/src/Interop/NativeCosmosClient.cs`
- `sdk/cosmosdb/Azure.Data.Cosmos/src/Interop/NativeTokenProvider.cs`
- `sdk/cosmosdb/Azure.Data.Cosmos/src/Interop/NativeResponse.cs`
