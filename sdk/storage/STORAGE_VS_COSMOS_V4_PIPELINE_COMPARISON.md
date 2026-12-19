# Azure Storage pipeline vs. Cosmos V4 native pipeline prototype

> **Scope:** This document compares the current Azure Storage .NET SDK pipeline with the current Azure.Data.Cosmos native-driver V4 implementation in this checkout. It distinguishes the managed Azure.Core request pipeline from the native Cosmos operation/transport pipeline.
>
> **Re-audited on 2026-12-14:** The earlier 2026-12-11 snapshot below is retained as history but is **not current**. The Cosmos implementation now uses native ABI `0.4.0`, has a public `CosmosClient`-based API, supports token credentials through a bounded FFI callback, exposes owned headers and native diagnostics, provides cancellation of the managed wait/admission path, and implements item, management, batch, query, read-many, and change-feed surfaces. The core one-submit/native-retry architecture remains unchanged.

## 1. Current re-audit verdict

The original central conclusion still holds:

> **Storage composes and controls each HTTP attempt in Azure.Core managed code. Cosmos submits a complete logical operation to the native driver and Rust owns the physical attempts below that boundary.**

What changed is **not the ownership boundary**, but the amount of functionality now represented on each side of it.

The updated Cosmos implementation can now:

- use account-key or `TokenCredential` authentication;
- accept declarative custom headers and a broad operation-options model;
- expose typed responses, response headers, request charge, retry-after, diagnostics, and attempt timelines;
- accept `CancellationToken` on public operations;
- provide feed paging and continuation checkpoints;
- run item CRUD, patch, batch, management, query, read-many, change-feed, and throughput operations;
- observe completed item operations through a diagnostics callback;
- share a process/default runtime or attach clients to an explicit `CosmosRuntime`.

Those additions do **not** add a managed `HttpPipeline`, `HttpPipelinePolicy`, arbitrary per-attempt interception, or a public native HTTP transport replacement hook.

## 2. Current at-a-glance comparison

| Area | Classification | Azure Storage | Current Cosmos V4 | Current interpretation |
|---|---|---|---|---|
| Typed .NET client API | **Similar outcome** | `BlobServiceClient`, `BlobContainerClient`, `BlobClient` | Public `CosmosClient`, `CosmosDatabase`, `CosmosContainer` in the V4 branch | Both expose resource-oriented typed APIs. The Cosmos types are source-visible in this POC branch; this is not a statement of API approval or release. |
| Direct construction | **Similar call pattern** | `new BlobServiceClient(endpoint, credential, options)` | `new CosmosClient(endpoint, credential, options)` accepts a `Uri` and either `TokenCredential` or `AzureKeyCredential`; options are optional. | Neither constructor contacts the service. Cosmos validates and snapshots options immediately; the first service operation starts native account discovery. |
| Configuration/DI | **Partially similar** | Client settings and host integration exist for Blob client variants. | Application code can construct and reuse the public `CosmosClient`. `GatewayPrototypeClientSettings` and its host extension configure the internal prototype. | The prototype registration is not a prerequisite for public client construction. |
| Client-level defaults | **Similar concept, different type** | `BlobClientOptions : ClientOptions` | Public standalone `CosmosClientOptions` with `Operation`, `Routing`, diagnostics, and optional `CosmosRuntime` | Both snapshot client defaults. Cosmos does not inherit Azure.Core `ClientOptions`. |
| Per-operation overrides | **Similar concept** | `BlobUploadOptions`, `BlobDownloadOptions`, request conditions | `CosmosItemOptions`, `CosmosQueryOptions`, management options, and `CosmosOperationOptions` | Both layer call-specific settings over client defaults. Cosmos also resolves runtime → client → request native option layers. |
| Token credentials | **Similar outcome, different execution** | Managed bearer-token policy gets/refreshes tokens and handles challenges | Native driver invokes managed `TokenCredential` through `NativeTokenProvider`/FFI callbacks, then Rust owns wire use | Token auth is no longer rejected. CAE/claims-challenge handling is still not demonstrated. |
| Account-key authentication | **Similar outcome, different owner** | Managed `StorageSharedKeyPipelinePolicy` signs each attempt | Key is passed into native account construction; Rust signs native requests | The caller credential shape is similar, but request signing is not managed by C#. |
| Cancellation | **Similar API, weaker native control** | `CancellationToken` propagates through managed retry/transport work | Public Cosmos APIs accept tokens; tokens stop admission or the managed wait, while admitted native work can continue and is observed until released | Cosmos cancellation is not a guarantee that an already admitted native write is aborted. |
| Diagnostics | **Similar result, different access and timing** | Managed operation spans plus per-attempt HTTP logging/tracing activities | `CosmosResponse.Diagnostics`, typed attempt timeline, headers, request charge, retry-after, and item diagnostics callback | Cosmos now exposes attempt details after native completion, but not a live per-attempt `HttpPipelinePolicy` or standard Azure.Core HTTP activity. |
| Response headers/body | **Similar observable result** | `Response<T>` plus raw response and optional streaming | `CosmosResponse`, `CosmosItemResponse`, feed metadata, and batch responses own copied data after native completion release | Native borrowed data is copied into managed types. Storage can stream; Cosmos singleton bodies are currently buffered. |
| Feed/paging | **Similar customer behavior** | `AsyncPageable<T>` and lazy page requests | `CosmosFeedReader<T>` / `CosmosFeedPager<T>` and native cursors | Both support lazy paging. Cosmos pagination is managed by the native cursor boundary and bounded/observed by managed page APIs. |
| Retry owner | **Different** | Managed `RetryPolicy` reruns the per-retry pipeline | Rust driver retries inside one logical submission | This remains the fundamental difference. |
| Retry settings | **Different but broader than before** | Generic count, delay/mode, max delay, timeout, custom retry policy | Native operation options include throttle, failover, session, endpoint TTL, availability/hedging, and end-to-end timeout | Cosmos now has a rich declarative retry/routing surface, but not a managed retry policy. |
| HTTP attempt visibility | **Different timing/intervention** | Policies/transports observe or modify each attempt before and after send | `CosmosDiagnostics.Attempts` and headers expose retained completed attempt data | Cosmos can report what happened; it cannot invoke customer C# code between attempts. |
| Managed policies | **Different** | `PerCall`, `PerRetry`, `BeforeTransport`, classifiers, and custom policies | No Azure.Core policy chain on the public Cosmos native path | Arbitrary custom .NET policy semantics are not preserved. |
| Custom headers | **More similar than before, still different mechanism** | A policy or operation can add headers in managed request construction | `CosmosOperationOptions.CustomHeaders` is marshalled as native operation options | Cosmos supports the declarative outcome, but not an arbitrary header-generating callback on each attempt. |
| Transport replacement | **Different** | Public `BlobClientOptions.Transport` accepts a custom `HttpPipelineTransport` | No public custom transport on `CosmosClient`; the old `INativeOperationTransport` seam belongs only to the internal `GatewayPrototypeClient` tests | A custom Cosmos transport can be used only inside current internal test/prototype code. It is operation-shaped, not HTTP-message-shaped. |
| Protocol/wire construction | **Different** | Generated managed REST code builds method/URI/headers/body | Rust creates native Gateway/Gateway V2 requests from `OperationRequest` | Managed Cosmos code supplies logical intent and copied option data, not an HTTP message per attempt. |
| Proxy/TLS/HTTP/2 controls | **Different** | Expose via custom `HttpClient`/handler or supported transport options | No equivalent public managed handler; runtime/driver owns transport behavior | `HttpPipelineTransportOptions` cannot be assumed to configure the Cosmos native transport. |
| Completion model | **Different** | Managed policy chain completes through `HttpPipelineTransport` | Native completion queue pumps a final result into managed `Task` objects; feed cursors have separate native queues | Cosmos FFI/lifetime state remains an explicit native bridge concern. |
| Lifetime safety | **Partially different** | Managed transport abstraction manages HttpClient resources | `CosmosRuntime` uses `SafeHandle` leases; driver/account/container/operation handles remain controlled by explicit ownership/free paths | Runtime ownership improved, but the entire native surface is not yet represented by one SafeHandle model. |
| Framework/package maturity | **Different** | Established multi-targeted package | Current V4 branch is `net10.0`; native library pin is `0.4.0` | Packaging/RID delivery and API/release approval remain separate from implementation completeness. |

## 3. Small examples using the current surfaces

| Concept | Storage | Current Cosmos V4 |
|---|---|---|
| Client construction with token | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options)` | `using var client = new CosmosClient(endpoint, new DefaultAzureCredential(), options);` |
| Client retry defaults | `options.Retry.MaxRetries = 5; options.Retry.Mode = RetryMode.Exponential;` | `var options = new CosmosClientOptions { Operation = new() { ThrottlingRetry = new() { MaxRetryCount = 2, MaxRetryWaitTime = TimeSpan.FromSeconds(5) } } };` |
| Per-operation override | `await blob.UploadAsync(content, new BlobUploadOptions { ... }, token);` | `await container.ReadItemAsync(id, key, new CosmosItemOptions { Operation = new() { ThrottlingRetry = new() { MaxRetryCount = 0 } } }, token);` |
| Custom headers | `options.AddPolicy(headerPolicy, HttpPipelinePosition.PerCall);` | `Operation = new CosmosOperationOptions { CustomHeaders = new Dictionary<string, string> { ["x-caller"] = "demo" } }` |
| Per-attempt diagnostics | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` | `CosmosDiagnostics d = response.DiagnosticsSnapshot; foreach (CosmosDiagnosticAttempt a in d.Attempts) ...` — observation occurs after native completion. |
| Diagnostics callback | `options.Diagnostics.IsDistributedTracingEnabled = true;` plus an exporter/listener | `DiagnosticsHandler = diagnostic => Console.WriteLine(diagnostic.Operation);` — currently for completed item calls; it is not an HTTP attempt policy. |
| Cancellation | `await blob.GetPropertiesAsync(cancellationToken: token);` can cancel managed retry/transport work. | `await container.ReadItemAsync(..., cancellationToken: token);` cancels admission/wait; an already admitted native operation may finish after the caller observes cancellation. |
| Transport replacement | `options.Transport = new HttpClientTransport(httpClient);` | Not public. Internal prototype only: `new GatewayPrototypeClient(settings, operationTransportFactory, tokenTransportFactory)`. |
| Response details | `Response<BlobProperties>` plus `GetRawResponse().Headers` | `CosmosItemResponse` / `CosmosResponse` expose status, headers, charge, ETag, diagnostics, and attempt count. |
| Feed/paging | `container.GetBlobsAsync(...)` / `AsyncPageable<T>` | `container.CreateQueryItemsPager(...)`, `ReadNextAsync(token)`, and `GetContinuationTokenAsync(token)` |

**Optional eager startup:** Use `await CosmosClient.CreateAsync(endpoint, credential, options, cancellationToken)` only if startup must wait for account discovery. With the constructor, await the first service operation instead and pass the token to that operation. Concurrent first calls on the same client share discovery; cancelling one wait does not cancel it for the others.

## 4. What remains unchanged

1. Storage has a managed `HttpPipeline` and each physical attempt traverses it.
2. Cosmos has no Azure.Core `HttpPipeline` on the public native path.
3. Cosmos submits one logical native operation; Rust can perform metadata work, routing, and multiple physical attempts before one completion.
4. Managed Cosmos code cannot execute arbitrary user policies between those physical attempts.
5. A custom Azure.Core transport cannot replace the Rust HTTP transport.
6. Retry classification, backoff, failover, and hedging remain native concerns.
7. Per-operation option snapshots are passed through the C ABI rather than serializing .NET policy objects or delegates.
8. FFI callbacks are now used for narrow, purpose-built contracts—token acquisition and diagnostics—not as general HTTP middleware.

## 5. What changed and is no longer correct in the old snapshot

| Earlier claim | Current status |
|---|---|
| Native ABI 0.2.0 | **Updated to 0.4.0** in `NativeMethods.ExpectedVersion`. |
| Token credentials are rejected | **Stale.** `NativeTokenProvider` and `NativeTokenAbi` bridge `TokenCredential` calls into native requests. CAE claims challenges are still not present. |
| Only create database/container/item exists | **Stale.** The public V4 source includes item CRUD/patch, batches, queries, read-many, change feed, database/container management, throughput, and feed-range APIs. |
| Only three Cosmos settings exist | **Partially stale.** The internal gateway prototype still has three settings. The public `CosmosClientOptions`/`CosmosOperationOptions` surface is substantially richer. |
| Native diagnostics and headers are discarded | **Stale.** `NativeResponse.Copy` copies headers, charge, retry-after, diagnostics, continuations, and other metadata. |
| No caller cancellation exists | **Partially stale.** Public APIs accept cancellation. It controls managed admission/wait and not necessarily an already admitted native write. |
| No public Cosmos client surface exists | **Stale for this branch.** `CosmosClient`, options, item, feed, management, response, and diagnostics types are public source types, although this remains a POC/experimental branch. |
| No managed feed/streaming behavior exists | **Partially stale.** Feed page iteration now exists. It is paged pull, not an unbuffered HTTP response stream. |
| Runtime lifetime has no SafeHandle use | **Partially stale.** `CosmosRuntime` uses SafeHandle ownership/leases; other native handles still use explicit FFI free calls. |
| No transport factory exists | The internal `GatewayPrototypeClient` still has an operation-transport factory, but the public `CosmosClient` directly owns `NativeCosmosClient`. This is not a public/custom HTTP transport. |

## 6. Current acceptance status

| Capability | Current evidence | Remaining proof |
|---|---|---|
| Token credential bridge | Callback, timeout, late-result, and credential-error tests; native 0.4.0 binding | Live/packed service behavior and any claims-challenge/CAE design |
| Diagnostics extraction | Unit and native-layout tests for headers, attempts, regions, charge, retry-after, and JSON | Standard tracing/export integration and full live diagnostics correlation |
| Cancellation | Unit tests for cancellation-before-admission and abandonment-after-admission | A native abort/cancel API if required; clear customer semantics for every operation family |
| Option layering | Runtime/client/request option snapshots and ABI parity tests | Controlled wire behavior for each option and supported native version matrix |
| Retry override | Managed/native option mapping and internal recording tests | Controlled 429 fixture proving exact physical attempt counts and delays |
| Feed paging | Extensive feed tests and native ABI layout/decoder tests | Broader live Gateway and checkpoint/resume validation |
| Transport/proxy/TLS | No public managed transport replacement | Define supported native controls and packaging/platform behavior |
| Packaging | Native loader/layout parity exists in tests | Shipping RID-specific native assets and packed-consumer validation |

## 7. Current source map

### Public V4 path

1. [`../cosmosdb/Azure.Data.Cosmos/src/CosmosClient.cs`](../cosmosdb/Azure.Data.Cosmos/src/CosmosClient.cs)
2. [`../cosmosdb/Azure.Data.Cosmos/src/CosmosClientOptions.cs`](../cosmosdb/Azure.Data.Cosmos/src/CosmosClientOptions.cs)
3. [`../cosmosdb/Azure.Data.Cosmos/src/CosmosOperationOptions.cs`](../cosmosdb/Azure.Data.Cosmos/src/CosmosOperationOptions.cs)
4. [`../cosmosdb/Azure.Data.Cosmos/src/CosmosItemClient.cs`](../cosmosdb/Azure.Data.Cosmos/src/CosmosItemClient.cs)
5. [`../cosmosdb/Azure.Data.Cosmos/src/CosmosFeedClients.cs`](../cosmosdb/Azure.Data.Cosmos/src/CosmosFeedClients.cs)
6. [`../cosmosdb/Azure.Data.Cosmos/src/CosmosManagementClients.cs`](../cosmosdb/Azure.Data.Cosmos/src/CosmosManagementClients.cs)
7. [`../cosmosdb/Azure.Data.Cosmos/src/CosmosDiagnostics.cs`](../cosmosdb/Azure.Data.Cosmos/src/CosmosDiagnostics.cs)
8. [`../cosmosdb/Azure.Data.Cosmos/src/CosmosResponse.cs`](../cosmosdb/Azure.Data.Cosmos/src/CosmosResponse.cs)

### Native bridge

1. [`../cosmosdb/Azure.Data.Cosmos/src/Interop/NativeCosmosClient.cs`](../cosmosdb/Azure.Data.Cosmos/src/Interop/NativeCosmosClient.cs)
2. [`../cosmosdb/Azure.Data.Cosmos/src/Interop/NativeMethods.cs`](../cosmosdb/Azure.Data.Cosmos/src/Interop/NativeMethods.cs)
3. [`../cosmosdb/Azure.Data.Cosmos/src/Interop/NativeTokenProvider.cs`](../cosmosdb/Azure.Data.Cosmos/src/Interop/NativeTokenProvider.cs)
4. [`../cosmosdb/Azure.Data.Cosmos/src/Interop/NativeTokenAbi.cs`](../cosmosdb/Azure.Data.Cosmos/src/Interop/NativeTokenAbi.cs)
5. [`../cosmosdb/Azure.Data.Cosmos/src/Interop/NativeResponse.cs`](../cosmosdb/Azure.Data.Cosmos/src/Interop/NativeResponse.cs)
6. [`../cosmosdb/Azure.Data.Cosmos/src/Interop/NativeDiagnostics.cs`](../cosmosdb/Azure.Data.Cosmos/src/Interop/NativeDiagnostics.cs)
7. [`../cosmosdb/Azure.Data.Cosmos/src/Interop/NativeOptions.cs`](../cosmosdb/Azure.Data.Cosmos/src/Interop/NativeOptions.cs)
8. [`../cosmosdb/Azure.Data.Cosmos/src/Interop/CompletionQueueLoop.cs`](../cosmosdb/Azure.Data.Cosmos/src/Interop/CompletionQueueLoop.cs)
9. [`../cosmosdb/Azure.Data.Cosmos/src/CosmosRuntime.cs`](../cosmosdb/Azure.Data.Cosmos/src/CosmosRuntime.cs)

## 8. Bottom line after the re-audit

The similarities and differences are still fundamentally the same at the **execution-pipeline level**:

```text
Storage: managed policy pipeline controls each HTTP attempt.
Cosmos V4: managed façade submits one logical operation; native code controls physical attempts.
```

But the earlier statements about **token auth, diagnostics, options, cancellation, operation breadth, response metadata, feed paging, and public client shape** were substantially stale and are corrected above.

---

<!--
## Appendix A: 2026-12-11 historical snapshot

> **Historical warning:** The material below records the earlier prototype state. It is retained for comparison only. In particular, statements that token credentials are rejected, diagnostics are discarded, or public cancellation/client APIs do not exist are superseded by Sections 1–8 above.

## 1. At-a-glance: similarities and differences

Read this table first. **Similar** means the customer-facing concept can be aligned; it does not mean the implementation is the same.

| Area | Classification | Azure Storage | Cosmos V4 POC | What the difference means |
|---|---|---|---|---|
| Strongly typed .NET client API | **Similar** | Public service/container/blob clients | Internal `GatewayPrototypeClient` façade | Both can expose typed C# operations and hide low-level wire details. |
| Direct construction | **Similar** | Endpoint/connection string + credential + options | Endpoint + credential/settings + native configuration | The caller construction pattern can look familiar in both systems. |
| Host configuration and DI | **Similar** | `ClientSettings` and `AddAzureClient`-style registration | `ClientSettings` and `AddCosmosPrototypeClient` | Configuration and DI are independent of how requests are executed. |
| Client-level defaults | **Similar** | Retry, transport, diagnostics, version, and service options | Endpoint, credential, and three native operation settings | Both support reusable defaults, but the kinds of supported settings differ. |
| Configuration snapshot | **Similar** | Pipeline/options are materialized when the client is created | `GatewaySettings` is captured when the client is created | Later settings mutation should not silently change an existing client. |
| Per-operation overrides | **Similar** | Typed models such as `BlobUploadOptions` | A per-operation `GatewayPrototypeOptions` snapshot | Both support call-specific behavior without rebuilding the client. |
| Convenience logic in managed code | **Similar** | Validation, public model conversion, paging, transfers | Validation and result/error mapping can remain in the façade | Native I/O ownership does not require all SDK behavior to move to native code. |
| Long-lived client reuse | **Similar goal** | Shared pipeline, transport, and child clients | One lazily-created native transport per façade/client | Both are intended to amortize setup and be reused safely. |
| Unit of managed submission | **Different** | One `HttpMessage` represents one REST operation | One `OperationRequest` represents one logical Cosmos operation | One Cosmos submission may perform metadata work and multiple HTTP attempts internally. |
| HTTP attempt visibility | **Different** | Managed code can observe each attempt | Managed code receives only the final native completion | The Cosmos caller cannot inspect an intermediate 429 or 2xx retry. |
| Pipeline owner | **Different** | Azure.Core `HttpPipeline` in managed .NET | Rust operation/transport pipeline | The central retry and interception boundary is in different runtimes. |
| Managed policies | **Different** | `PerCall`, `PerRetry`, and `BeforeTransport` policies | No managed policy chain on the native path | Arbitrary .NET code cannot run between native HTTP attempts. |
| Retry owner | **Different** | Managed `RetryPolicy` | Native Rust driver | Storage retries by re-entering managed policies; Cosmos submits the operation once. |
| Retry configuration | **Different** | Generic count, mode, delay, max delay, and custom policy | Cosmos-specific throttle count, wait budget, and operation timeout | An Azure.Core `RetryOptions` object cannot be assumed to map 1:1. |
| Transport replacement | **Different** | Public `ClientOptions.Transport` | No customer-replaceable transport | An `HttpClient`/handler or custom `HttpPipelineTransport` is not an equivalent Cosmos hook. |
| Protocol construction | **Different** | Generated managed REST code builds method, URI, headers, and body | Rust creates the Gateway protocol request from a logical operation | Cosmos wire and Gateway V2 details remain native-owned. |
| Connection, proxy, and HTTP/2 control | **Different** | Managed HttpClient/handler or custom transport | Native driver/runtime | Managed Storage transport settings cannot be assumed to apply to Cosmos. |
| Shared-key authentication | **Similar outcome, different owner** | Managed policy signs every Storage attempt | Key is passed into native account construction; Rust owns signing | The caller can select account-key auth, but the signing layer is different. |
| Token authentication | **Different / POC gap** | Managed bearer policy supports token acquisition, renewal, tenant discovery, and challenges | DI accepts a credential provider, but pinned ABI 0.2.0 rejects it | Token support needs a dedicated native host-callback ABI. |
| Per-attempt diagnostics | **Different** | Request activity, EventSource logging, retry count, status, and trace propagation | Native completion contains diagnostics, but the POC currently discards them | A managed scope around submission is not evidence of native trace propagation. |
| Custom response classification | **Different** | Managed `ResponseClassifier` and `RequestContext` | Cosmos-native classification only | Standard status-code overrides do not apply to hidden native attempts. |
| Retry-aware recording/mocking | **Different** | Mock/custom transport sees every managed attempt | `INativeOperationTransport` sees logical POC operations only | A native attempt recorder must observe the native wire or expose native diagnostics. |
| Caller cancellation | **Different / POC gap** | `CancellationToken` reaches retry, transport, and streaming | POC operations do not accept a cancellation token | Cancellation is still missing from the V4 façade contract. |
| Timeout meaning | **Different** | Per-network timeout, caller deadline, and Storage service timeout are separate | One proposed native end-to-end operation timeout plus throttle wait budget | Identically named “timeout” settings must not be treated as equivalent. |
| Response and streaming | **Different** | `Response<T>` and unbuffered `Stream` support | Internal `NativeResponse`; completion body copied to `byte[]` | A production native streaming model is not implemented. |
| Completion model | **Different** | Awaited managed HTTP send/policy chain | Native completion queue + background managed pump thread | Completion correlation and native handle lifetime become explicit bridge concerns. |
| Geo/failover behavior | **Different** | Managed Storage secondary URI and read failover policy | Native Cosmos endpoint discovery, region routing, session, and failover | Storage primary/secondary host switching is not the Cosmos routing model. |
| Packaging and frameworks | **Different / POC gap** | Multi-targeted established package | Internal `net10.0` POC with a separately supplied native library | Shipping requires platform packaging, framework, and loading decisions. |
| Public contract maturity | **Different** | Established public pipeline/options behavior | Internal prototype; no API approval or wire validation | The comparison describes architecture, not promised V4 behavior. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
| Public contract maturity | `BlobClient`, `BlobClientOptions`, `RetryOptions`, and `HttpPipelinePolicy` are public SDK surfaces. | `GatewayPrototypeClient`, `GatewayPrototypeOptions`, `INativeOperationTransport`, and `NativeResponse` are internal POC surfaces. |

## 2. One-line rule

**The systems can preserve similar customer outcomes and configuration patterns, but they do not provide the same execution extension points.** Storage lets managed code participate in every HTTP attempt; Cosmos V4 currently lets managed code configure and submit a whole logical operation, while Rust owns the attempts inside it.

### Small code examples for the differences

The V4 examples below are **POC/test examples**, not approved customer-facing APIs. Where the row says “not available,” the code comments are intentional: the POC currently has no equivalent hook.

| Difference | Storage example | V4 POC example or current behavior |
|---|---|---|
| Unit of managed submission | `await blob.GetPropertiesAsync();` — creates one REST `HttpMessage`; a large upload can create many. | `await client.CreateItemAsync(db, container, pk, json);` — submits one logical `OperationRequest`; Rust may make several native attempts. |
| HTTP attempt visibility | `options.AddPolicy(observer, HttpPipelinePosition.PerRetry);` — the observer runs for every retry attempt. | `NativeResponse response = await client.CreateItemAsync(...);` — only the final logical result is returned; no per-attempt callback. |
| Pipeline owner | `BlobServiceClient client = new BlobServiceClient(endpoint, credential, options);` — construction builds the managed `HttpPipeline`. | `GatewayPrototypeClient client = new GatewayPrototypeClient(settings);` — transport construction leads directly to the native driver, with no `HttpPipeline`. |
| Managed policies | `options.AddPolicy(policy, HttpPipelinePosition.PerRetry);` | `// Not available: the native path has no AddPolicy/PerRetry hook.` |
| Retry owner | `await blob.GetPropertiesAsync();` — Azure.Core automatically invokes `RetryPolicy` and reruns the managed chain. | `await client.CreateItemAsync(...);` — .NET submits once; the Rust driver owns and executes retries. |
| Retry configuration | `options.Retry.MaxRetries = 5;`<br>`options.Retry.Mode = RetryMode.Exponential;`<br>`options.Retry.Delay = TimeSpan.FromSeconds(1);` | `GatewayPrototypeOptions operation = new() { MaxThrottleRetries = 0, MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5) };`<br>`await client.CreateItemAsync(..., operation);` |
| Transport replacement | `options.Transport = new HttpClientTransport(new HttpClient(handler));` | `// No public transport replacement.`<br>`new GatewayPrototypeClient(settings, (_, _, defaults) => recordingTransport); // internal test seam only` |
| Protocol construction | `await blob.GetPropertiesAsync();` — generated code builds the `HEAD` request, `x-ms-version`, and headers. | `request.Kind = NativeMethods.OperationKindCreateItem;`<br>`NativeMethods.SubmitSingletonOperation(...); // internal native boundary` |
| Connection, proxy, and HTTP/2 control | `options.Transport = new HttpClientTransport(new HttpClient(new SocketsHttpHandler { Proxy = proxy }));` | `// Not available in the POC: no managed handler, proxy, pool, or HTTP/2 option.` |
| Shared-key authentication | `new BlobServiceClient(endpoint, new StorageSharedKeyCredential(account, key), options);` | Configuration: `Credential:CredentialSource=ApiKeyCredential` and `Credential:Key=...`; the native account/driver performs signing. |
| Token authentication | `new BlobServiceClient(endpoint, new DefaultAzureCredential(), options);` | `settings.CredentialProvider = tokenProvider;`<br>`client.CreateItemAsync(...); // throws NotSupportedException with pinned 0.2.0 ABI` |
| Per-attempt diagnostics | `options.Diagnostics.IsDistributedTracingEnabled = true;`<br>`options.Diagnostics.IsLoggingEnabled = true;` | `// Native diagnostics are present in the ABI completion, but the POC currently discards them.` |
| Custom response classification | `RequestContext context = new();`<br>`context.AddClassifier(404, isError: false); // protocol-level method accepting RequestContext` | `// Not available: retry/error classification of native attempts is internal to Rust.` |
| Retry-aware recording/mocking | `options.Transport = mockTransport;`<br>`await blob.GetPropertiesAsync();`<br>`// mockTransport records every attempt` | `using GatewayPrototypeClient client = new(settings, (_, _, defaults) => recordingTransport);` — records logical submissions, not native HTTP attempts. |
| Caller cancellation | `await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `await client.CreateItemAsync(db, container, pk, json); // no CancellationToken parameter in the POC` |
| Timeout meaning | `options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);`<br>`await blob.GetPropertiesAsync(cancellationToken: cts.Token);` | `new GatewayPrototypeOptions { OperationTimeout = TimeSpan.FromSeconds(10) };` — proposed end-to-end native timeout, separate from throttle wait. |
| Storage service timeout versus Cosmos timeout | `using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))`<br>`await blob.GetPropertiesAsync();` — adds the service `timeout` query parameter. | `// No Storage-style service-timeout scope; OperationTimeout is a native logical-operation setting.` |
| Response model and streaming | `Response<BlobDownloadStreamingResult> download = await blob.DownloadStreamingAsync();`<br>`Stream content = download.Value.Content;` | `NativeResponse response = await client.CreateItemAsync(...);`<br>`byte[] body = response.Body; // completion is buffered` |
| Completion model | `Response<BlobProperties> result = await blob.GetPropertiesAsync();` — managed pipeline completion returns directly. | Internal bridge: `operation.Completion.TrySetResult(new NativeResponse(...));` — a completion-queue thread settles the managed `Task`. |
| Sync/async shape | `blob.GetProperties();`<br>`await blob.GetPropertiesAsync();` | `await client.CreateItemAsync(...); // POC has no synchronous API` |
| Geo-redundancy and Cosmos failover | `options.GeoRedundantSecondaryUri = secondaryUri;` — managed GET/HEAD retries can switch hosts. | `// No secondary-URI policy in the POC; endpoint discovery/routing/failover remain native.` |
| Options base and supported surface | `BlobClientOptions options = new();` — derives from `ClientOptions`, so transport, retry, policy, and diagnostics APIs are present. | `GatewayPrototypeOptions options = new();` — standalone/internal; only native-supported fields are exposed. |
| Packaging and framework use | `dotnet add package Azure.Storage.Blobs` — established multi-targeted package. | POC test runner uses `net10.0` and `COSMOS_NATIVE_DRIVER_DIR` pointing to the matching native library. |
|