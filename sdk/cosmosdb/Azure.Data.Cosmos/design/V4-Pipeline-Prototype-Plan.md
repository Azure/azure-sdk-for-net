# Cosmos V4 pipeline prototype: pass configuration, not callbacks

**Plan for Debdatta and Michael · Validated against the 2026-12-02 meeting · Internal managed POC implemented; not API-approved or wire-validated.** Evidence: the supplied timestamped WebVTT, local screen-share frames at 22:20, 31:50, and 48:20 in the 54:41 recording, and the native sources linked below. Frame text was checked locally; the audio was not independently transcribed. Neither meeting artifact belongs in the repository.

## Implemented POC slice (2026-12-11)

> **Historical prototype, not public construction guidance.** The `GatewayPrototypeClient` and DI examples below describe the December 11 experiment. In the current SDK use `new CosmosClient(endpoint, credential, options)`; the first service operation triggers account discovery. See [the runnable sample](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/cosmosdb/Azure.Data.Cosmos/samples/CreateAndRead/Example.cs).

The internal POC lives under `src/Interop/` and is exercised by `tests/Azure.Data.Cosmos.NativePoc` and `tests/Azure.Data.Cosmos.Tests/GatewayPrototypeTests.cs`. It deliberately does not add public Azure.Data.Cosmos types or change the public API listing.

```text
IConfiguration / IHostApplicationBuilder
            │ AddAzureClient
            ▼
GatewayPrototypeClientSettings
            │ immutable snapshot
            ▼
GatewayPrototypeClient
            │ direct logical submission
            ▼
NativeCosmosClient ── P/Invoke ── azurecosmosdriver 0.2.0 ── Rust Gateway I/O
```

No `HttpPipeline`, `ClientPipeline`, `HttpPipelineTransport`, custom policy, or managed retry loop is built on this path. The test-only transport seam is behind the façade; it exists to test managed behavior without a native binary and is not an injectable customer transport.

| POC decision | Implemented state | Remaining proof |
|---|---|---|
| Framework target | `net10.0` only, inherited from the package `Directory.Build.props`; no .NET Framework or .NET Standard branches. | Architect approval for the shipping package's framework exception. |
| Client defaults | `GatewaySettings.Capture` snapshots `MaxThrottleRetries`, `MaxThrottleRetryWaitTime`, and `OperationTimeout` at client construction. Explicit zero remains distinct from unset. | Observe actual 429 attempt counts, delays, and timeout behavior at a controlled Gateway endpoint. |
| Native scope | Client values are built through `cosmos_operation_options_default`, `cosmos_driver_options_config_v2_default`, and `cosmos_driver_options_build_v2`, then passed to `cosmos_driver_get_or_create_blocking`. A null options handle is retained when every field is unset. | Run with the pinned 0.2.0 shared library and a packed consumer. |
| Operation override | A non-empty per-call snapshot is passed on `cosmos_operation_request_t.options`; an empty snapshot leaves the pointer null so other values inherit from the driver defaults. | Run the 3/1/3 wire-attempt case from the same client. |
| Configuration and DI | `GatewayPrototypeClientSettings : ClientSettings` binds endpoint, inline `ApiKeyCredential`, and typed options. The internal host extension uses `AddAzureClient`, so Azure token-credential resolution follows the central configuration contract. | Move the candidate shape to public API only after review; add and test the shipped configuration schema. |
| Authentication | API-key configuration reaches the 0.2.0 master-key ABI. A resolved `TokenCredential` is accepted by DI but fails explicitly before native load. | Bind a host token-provider callback to the newer native ABI and test acquisition/renewal; do not infer CAE support. |
| Diagnostics/lifetime | The existing callback-free completion queue remains the single completion path; the POC closes native option handles immediately after driver construction and serializes cached resource-handle creation. | Add SafeHandles, rich error/diagnostic mapping, shutdown stress, and cancellation coverage in the interop PR. |

The prototype configuration shape is:

```json
{
  "Cosmos": {
    "Endpoint": "https://account.documents.azure.com/",
    "Credential": {
      "CredentialSource": "ApiKeyCredential",
      "Key": "<configured secret>"
    },
    "Options": {
      "MaxThrottleRetries": 2,
      "MaxThrottleRetryWaitTime": "00:00:05",
      "OperationTimeout": "00:00:10"
    }
  }
}
```

Run the native runner with `Cosmos__Endpoint`, `Cosmos__Credential__CredentialSource`, and `Cosmos__Credential__Key` supplied through host configuration, plus `COSMOS_NATIVE_DRIVER_DIR` pointing to a directory containing the matching 0.2.0 shared library. The second item in runs of three or more uses an explicit zero-retry override, while the other items inherit the client default.

**POC boundary:** no native binary, endpoint fixture, or live account is part of the repository. Local unit tests validate managed behavior and ABI layout without loading the DLL. Actual 429 behavior, User-Agent propagation, token acquisition, proxy behavior, certificate trust, and native packing remain acceptance gates rather than inferred results.

## Delta from the standard client-options/pipeline shape

- Do not implement the production path by replacing `ClientOptions.Transport`. That only swaps the terminal HTTP transport while retaining managed pipeline policies around one native operation; it cannot observe intermediate Rust sends or make the native driver retry again without risk of a second ownership loop.
- Keep `GatewayPrototypeOptions` standalone and internal for the experiment. If API review requires `CosmosClientOptions : ClientOptions`, every inherited transport/retry/policy member needs enforceable behavior; unsupported members cannot be silently ignored.
- Keep `ClientSettings` and `IHostApplicationBuilder` integration because configuration is independent of how a logical request is executed. The current POC uses the modern `AddAzureClient` path, not `Microsoft.Extensions.Azure`'s legacy builder. `AddAzureClient` lives in Azure.Core and is exposed through the `Azure.Identity` namespace, so the client library does not take a dependency on a concrete Azure.Identity credential implementation.
- Keep a public `ConfigurationSchema.json`, direct-construction parity tests, and DI/keyed-DI tests as a first-public-API gate. They are intentionally not packed while the prototype settings remain internal.
- Treat token acquisition as a dedicated host credential callback. A managed authentication policy is not a substitute because Rust owns the Gateway request and there is no Azure.Core HTTP message to authorize.

## What the meeting established

| Meeting evidence (minutes:seconds) | Consequence for the prototypes |
|---|---|
| **21:05–22:42; 24:17–25:52.** Debdatta proposed forwarding settings, not .NET policy objects. Fabian explained why Cosmos must control HTTP/2, streams per connection, and the latency-sensitive transport. | Rust owns Gateway I/O. Distinguish the Cosmos wire format from the HTTP transport: the [Gateway V2 spec](https://github.com/Azure/azure-sdk-for-rust/blob/62192bf69dac1a3384505971d7deef19eb8282df/sdk/cosmos/docs/specs/0011-gateway-v2.md#L29-L35) specifies RNTBD message encoding over HTTP/2. Earlier Gateway paths also exist; a REST/HTTP/1.1 fixture alone cannot validate V2 behavior or its latency. |
| **27:02–30:27; 30:43–32:02; 46:01–47:08.** Michael asked which familiar public behaviors can survive replacing the transport, particularly identity. Kevin opposed calling arbitrary .NET code from the Rust HTTP path. | Compare customer outcomes, not just signatures. Per-attempt interception is a negative control; credential renewal is a separate positive case to investigate. CAE was proposed for the driver **with service support**, not demonstrated. Michael deferred his recommendation. |
| **32:28–34:22; 50:11–50:46.** The options bag is the familiar construction pattern; inheriting the base type would bring in controls with no effect. Fabian described client defaults and operation overrides. | Prototype a standalone Cosmos bag **and** show one operation overriding the same client's defaults. This is a proposed API exception, not sign-off on a builder or final names. |
| **47:08–49:37; 51:08–51:52.** Fabian described the captioned “SFI” layer as submitting a whole operation to Rust; metadata refresh, retries, or rerouting can produce multiple I/Os. The shared screen labels the fields **FFI**. | In this action item, demonstrate the **foreign function interface (FFI), the native C ABI**: operation/options in, native completion out. It is not a request to contact an SFI team or add a new per-HTTP callback. Do not reinterpret unrelated uses of the acronym elsewhere in the meeting. |
| **49:40–51:04; 51:54–53:48.** Michael requested “standard / exception / why” for the **public** API and a side-by-side demo. His role is advisory; the Cosmos team owns the customer contract. | Debdatta supplies the pipeline-specific API deltas; Michael investigates and recommends; Cosmos decides after reviewing both. Broader API inventory and framework support remain separate follow-ups. |

## Decision this prototype should enable

Can a .NET caller configure the **observable behavior** of Cosmos Gateway requests without giving the Rust driver a .NET policy, delegate, or HTTP transport? Test two different meanings of “preserve the pipeline”:

- **Preserve an outcome:** for example, “retry an eligible `429` at most twice.” Snapshot a typed setting, pass it through the C ABI, and let Rust enforce it. This is the recommended V4 path.
- **Preserve execution of arbitrary code:** for example, “run my .NET policy on every outgoing attempt and let it inspect the previous response.” An options bag cannot encode this contract. A pipeline around one logical native submission is not a pipeline around each HTTP exchange. Test that distinction instead of silently treating the two as equivalent.

| Work item | Owner | Deliverable |
|---|---|---|
| A. V4 pipeline prototype | Debdatta | Isolated prototype branch; consumer call sites showing client defaults and a one-call override; FFI submission/completion trace, wire-observed retry results, and public API deltas for Michael. |
| B. Pipeline feasibility | Michael | Control and transport-swap experiment against the same scripted Gateway; a table of preserved, partially preserved, and unsupported semantics; recommendation with evidence. |

**Out of scope:** .NET Framework and .NET Standard support, changes to shared `Azure.Core`, a new wire protocol, a production callback framework, broad CRUD coverage, and a release. The POC targets `net10.0` to match the V4 decision; shipping support still requires the documented Azure SDK exception. No customer callback, function pointer, or serialized policy object crosses the HTTP/retry boundary. At 00:52–01:40 the approximately 89% modern .NET figure was clarified as **requests over about five days**, not percent of customers. Neither the final customer framework schedule nor a latency SLA was validated by these probes.

## Baseline and branch isolation

1. The current .NET checkout is on `users/kundadebdatta/poc_native_create_item` at `00ffb34a967`, **with uncommitted changes**, including the interop source and runner. A worktree created from `HEAD` alone will not contain them. Before implementation, agree which POC files to carry forward; explicitly snapshot/transfer just those files to a separate worktree. Compare the selected diff and run the unchanged create-item POC there first. Do not stash, switch, clean, or copy over the developer's current worktree.
2. Suggested local branch: `users/kundadebdatta/v4-pipeline-options-prototype`. Keep A and B in distinct commits or have B branch from A's recorded baseline. Record the .NET commit, POC delta, native tag/commit, OS/process architecture, and package version in the results. Do not commit the recording, credentials, native build outputs, or raw HTTP captures. No push or external communication is part of this plan.
3. Use the existing [managed submit path](../src/Interop/NativeCosmosClient.cs) and [runner](../tests/Azure.Data.Cosmos.NativePoc/Program.cs). Start against native `azure_data_cosmos_driver_native@0.2.0` ([commit `62192bf`](https://github.com/Azure/azure-sdk-for-rust/tree/62192bf69dac1a3384505971d7deef19eb8282df/sdk/cosmos)). The POC passes a built driver-options handle when any client default is configured and null when all values are unset.

## A. Debdatta: typed options → native defaults → Rust transport

### A1. Sketch the smallest customer API

Use three typed values, not a dictionary. The example uses an **internal, prototype-only** type so Michael can review the candidate shape before it becomes a public commitment. Null means inherit Rust's default; zero retries means do not retry an eligible throttle; zero wait does not mean zero retries. The timeout covers the logical operation; the throttle wait budget applies per transport invocation.

```csharp
internal sealed class GatewayPrototypeOptions
{
    public int? MaxThrottleRetries { get; set; }
    public TimeSpan? MaxThrottleRetryWaitTime { get; set; }
    public TimeSpan? OperationTimeout { get; set; }
}

// Candidate direct construction in the internal POC; no Transport, RetryPolicy, or AddPolicy.
GatewayPrototypeClientSettings settings = configuration.GetAzureClientSettings<GatewayPrototypeClientSettings>("Cosmos");
settings.Options = new GatewayPrototypeOptions
{
    MaxThrottleRetries = 2,
    MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5),
    OperationTimeout = TimeSpan.FromSeconds(10),
};
using var client = new GatewayPrototypeClient(settings);
```

Snapshot the client bag once at construction. An operation bag, if supplied, is separately captured at submission; never mutate the client snapshot. Use integer milliseconds. In 0.2.0 the [Rust deadline constructor clamps values below one second](https://github.com/Azure/azure-sdk-for-rust/blob/62192bf69dac1a3384505971d7deef19eb8282df/sdk/cosmos/azure_data_cosmos_driver/src/options/policies.rs#L73-L93). **Proposed .NET behavior:** reject such explicit operation deadlines rather than accepting a 100 ms timeout that runs as 1 s. This minimum does not apply to the throttle wait budget. Fractional-millisecond rejection is also a proposed .NET validation choice, not a native default.

```csharp
internal readonly record struct GatewaySettings(int? Retries, long? WaitMs, long? TimeoutMs)
{
    internal static GatewaySettings Capture(GatewayPrototypeOptions options)
    {
        if (options is null)
            return default;

        int? retries = options.MaxThrottleRetries;
        if (retries is < 0)
            throw new ArgumentOutOfRangeException(nameof(options.MaxThrottleRetries));

        return new(retries,
            Milliseconds(options.MaxThrottleRetryWaitTime, 0, nameof(options.MaxThrottleRetryWaitTime)),
            Milliseconds(options.OperationTimeout, 1000, nameof(options.OperationTimeout)));
    }

    private static long? Milliseconds(TimeSpan? value, long minimumMs, string name)
    {
        if (value is not TimeSpan duration) return null;
        long ticks = duration.Ticks;
        if (ticks < minimumMs * TimeSpan.TicksPerMillisecond || ticks % TimeSpan.TicksPerMillisecond != 0)
            throw new ArgumentOutOfRangeException(name);
        return ticks / TimeSpan.TicksPerMillisecond;
    }
}
```

### A2. Map the snapshot at the correct native scope

Use **per-driver defaults** attached to the account's driver, not process environment variables or shared runtime defaults. Keep the existing native request submission single-shot on the managed side. This is a C-side sketch of the sequence the C# bindings should call, **not** a proposed new C export. The three scalar inputs below have already been validated; `-1` denotes an unset value. Use the real header, including the complete struct layouts, not a three-field P/Invoke struct.

```c
// Inputs: valid runtime/account, distinct out_driver/out_error slots, validated settings.
cosmos_operation_options_t op = cosmos_operation_options_default();
if (retries >= 0)    op.max_throttle_retry_count = retries;
if (wait_ms >= 0)    op.max_throttle_retry_wait_time_ms = wait_ms;
if (timeout_ms >= 0) op.end_to_end_timeout_ms = timeout_ms;

cosmos_driver_options_config_v2_t cfg = cosmos_driver_options_config_v2_default();
cfg.operation_options = &op;
cosmos_driver_options_t *built = NULL;
cosmos_status_code_t status = cosmos_driver_options_build_v2(account, &cfg, &built);
if (status != COSMOS_STATUS_SUCCESS) return status;

status = cosmos_driver_get_or_create_blocking(runtime, account, built, out_driver, out_error);
cosmos_driver_options_free(built);
return status;
```

The [versioned config](https://github.com/Azure/azure-sdk-for-rust/blob/62192bf69dac1a3384505971d7deef19eb8282df/sdk/cosmos/azure_data_cosmos_driver_native/include/azurecosmosdriver.h#L2053-L2074) copies pointed-to inputs during the build call. The [builder and ownership contract](https://github.com/Azure/azure-sdk-for-rust/blob/62192bf69dac1a3384505971d7deef19eb8282df/sdk/cosmos/azure_data_cosmos_driver_native/include/azurecosmosdriver.h#L2666-L2721) permits releasing the options handle after driver construction. In C#, use a short-lived owning handle or `try/finally` for the built options, and translate/free any rich construction error exactly once. Preserve all unrelated native defaults; a zero-initialized operation record is **not** all-unset. Test null-options parity and isolation between clients: despite its name, [`get_or_create_blocking` documents a fresh driver per call](https://github.com/Azure/azure-sdk-for-rust/blob/62192bf69dac1a3384505971d7deef19eb8282df/sdk/cosmos/azure_data_cosmos_driver_native/src/driver.rs#L96-L115).

**One-call override, same client.** With a client default of two retries, show an ordinary item call, the same call with an options bag specifying `MaxThrottleRetries = 0`, then another ordinary call. Expected wire sends under persistent eligible `429`s: **3, 1, 3**, isolated to one data leg. Implement the override on the operation, not by constructing a second client. Inside the submit helper, after filling the existing request and before returning its completion task:

```c
// Bind to the pinned header. `request` is a fully assembled item operation.
// For no override leave request.options NULL. Existing client defaults still apply.
cosmos_operation_options_t overrides = cosmos_operation_options_default();
overrides.max_throttle_retry_count = 0;
request.options = &overrides;      // borrowed only through synchronous submit
request.options_snapshot = NULL;  // no prebuilt snapshot masking the override
handle = cosmos_submit_singleton_operation(driver, &request, queue, user_data, &pre_error);
```

The [request ABI](https://github.com/Azure/azure-sdk-for-rust/blob/62192bf69dac1a3384505971d7deef19eb8282df/sdk/cosmos/azure_data_cosmos_driver_native/include/azurecosmosdriver.h#L1793-L1816) distinguishes pointer-null (inherit), explicit zero, and an admission snapshot that takes precedence on shared fields. Other retry fields should continue to inherit independently; Rust has a [layered throttle options test](https://github.com/Azure/azure-sdk-for-rust/blob/62192bf69dac1a3384505971d7deef19eb8282df/sdk/cosmos/azure_data_cosmos_driver/src/options/operation_options.rs#L711-L756). Drain the completion through the existing queue; do not call a managed policy on a Rust thread.

**Validation performed, not inferred:** on 2026-12-02 an offline native smoke test loaded the local Windows DLL (`cosmos_version()` = `0.2.0`), created a synthetic account reference and called `cosmos_driver_options_build_v2` with (a) inherited fields, (b) retries and wait explicitly zero, (c) two retries, 5 s wait, 10 s operation timeout. All three returned status `0` and non-null handles, which were freed. This exercised the native builder, **not** a C# binding, driver initialization, a per-request override, or any wire sends. The existing managed POC still passes null options; the three-lane experiment has not run.

### A3. Make the API delta explicit for Michael

| Central pipeline concept | V4 candidate | Customer-visible difference and reason |
|---|---|---|
| `Retry.MaxRetries`, delay/mode, `RetryPolicy` | Expose throttle **count** and **wait budget**, with Rust choosing eligible responses and delays. Keep operation timeout separate. | These are not equivalents of a generic retry count, custom backoff, or an arbitrary .NET policy. Do not retry the whole operation again in .NET. |
| `Transport`, `AddPolicy(PerCall/PerRetry)` | No such public hooks in A. Expose declarative settings only when native behavior can be demonstrated. | No .NET interception of Rust's HTTP traffic, including indirect requests for metadata. No standard test-framework recording implied. |
| `Diagnostics`, application ID, distributed tracing | Keep logical operation diagnostics on the managed side; distinguish them from attempt data produced by Rust. If demonstrating an application ID, map it to the native runtime user-agent field and inspect the wire. | A managed span is not proof of trace-header propagation. A runtime-scoped option is not automatically a per-client or per-request setting. |
| Proxy/connection management | Do not expose a customer-replaceable handler, per-client proxy, pool size, keepalive, or per-attempt transport timeout in A. Rust owns those controls; an environment setting is not a per-client ABI setting. | Proposed standalone API omits unsupported controls. If comparing inheritance in B, reject explicitly configured, detectable unsupported settings before I/O; never silently accept them. |
| Identity (`TokenCredential`) | Compare **token renewal** separately from arbitrary policies: can the same caller-supplied credential obtain a fresh token via the dedicated host credential contract? The current local client uses only account-key auth. | The pinned [token request carries an ID and scope](https://github.com/Azure/azure-sdk-for-rust/blob/62192bf69dac1a3384505971d7deef19eb8282df/sdk/cosmos/azure_data_cosmos_driver_native/include/azurecosmosdriver.h#L1157-L1190), not a claims challenge. A token refresh demo is not evidence of continuous access evaluation (CAE). Verify service signals, driver handling, and any needed claims input before promising it. |

**Slide vs release:** The slide at 22:20 also covers custom headers, user-agent metadata, endpoint-unavailability TTL, hedging, failover/session retry counts, and end-to-end timeout. The [0.2.0 option mapper](https://github.com/Azure/azure-sdk-for-rust/blob/62192bf69dac1a3384505971d7deef19eb8282df/sdk/cosmos/azure_data_cosmos_driver_native/src/op_request.rs#L530-L591) and [runtime settings](https://github.com/Azure/azure-sdk-for-rust/blob/62192bf69dac1a3384505971d7deef19eb8282df/sdk/cosmos/azure_data_cosmos_driver_native/include/azurecosmosdriver.h#L2084-L2119) substantiate data fields, **not** shipped .NET options. Start with the three settings above; report others as mapped, candidate, or unsupported. The [0.2.0 built-in budgets](https://github.com/Azure/azure-sdk-for-rust/blob/62192bf69dac1a3384505971d7deef19eb8282df/sdk/cosmos/azure_data_cosmos_driver/src/driver/pipeline/components.rs#L668-L689) are 18 retries / 270 s for data and 9 / 30 s for metadata, absent overrides. The slide's partition-key-range metadata exception is [explicit in a later revision](https://github.com/Azure/azure-sdk-for-rust/blob/7aa277fadacbc10313d8333f121e6cbad018f495/sdk/cosmos/azure_data_cosmos_driver/src/options/operation_options.rs#L256-L266); do not generalize a point-item test to every read or mix release contracts.

For production, the central [client-options rule](https://github.com/Azure/azure-sdk-for-net/blob/d1809d77f1be30e039b77e31096945613c36c0bd/.github/skills/code-review/references/repository-rules.md#client-options) normally calls for `CosmosClientOptions : ClientOptions` with a service-version constructor. An independent options type needs explicit API review; C-2 permits bypassing HTTP, not an automatic exception to the public options rules. Do not hide inherited members with `new` or accept an ignored policy. Include the alternative and its limitations in APIView. Keep `GatewayPrototypeOptions` internal until that decision. If settings become public, review configuration binding, schema/docs, and parity with direct construction together.

## B. Michael: test what survives a transport swap

Use a controlled endpoint and one repeatable, retry-eligible point operation. Provide the metadata/bootstrap responses the driver needs; count those separately from item sends. Disable hedging/failover for the baseline. Trust the fixture certificate locally; do not disable certificate validation globally. Use a single `429` followed by success with both applicable retry-after headers. Label the actual negotiated protocol and Gateway mode. For V2 evidence the fixture must support HTTP/2, endpoint discovery/probe, and the binary envelope, **or** use a verified V2 emulator/test endpoint. A simpler Gateway V1 control is useful but is not proof of V2 parity. Capture only whitelisted observations: run ID, attempt number, synthetic marker where supported, status, and timing.

| Lane | Request path | Hypothesis to test (not a result) |
|---|---|---|
| **Control: ordinary .NET** | `HttpPipeline` → normal managed HTTP transport → fixture. Enable exactly one managed retry. | A `PerCall` counter runs once; a `PerRetry` policy runs twice and can put different markers on the two requests. No Rust is involved. |
| **Swap: one native operation as the terminal transport** | Test-only `HttpPipeline` → adapter → **one** Rust submit → fixture. Set managed retries to zero; only Rust retries. | The outer managed policy can observe one logical submission and the final response. It cannot observe or modify the intermediate `429` and second send. Even copying the first marker into native custom headers would only repeat that marker. |
| **Proposed V4** | .NET options snapshot → native driver → fixture. No managed pipeline. | Two native sends and the same successful logical result, without executing any managed policy. Compare retry limits, headers, diagnostics, and failures, not just status codes. |

Use a **counter plus an observable header**; a test that merely returns `200` in both paths cannot answer the question. Illustrative comparison-only policy and setup (not a V4 API):

```csharp
internal sealed class AttemptMarkerPolicy : HttpPipelineSynchronousPolicy
{
    private int _calls;
    internal int Calls => Volatile.Read(ref _calls);

    public override void OnSendingRequest(HttpMessage message)
    {
        int n = Interlocked.Increment(ref _calls);
        message.Request.Headers.SetValue("x-prototype-attempt", n.ToString(CultureInfo.InvariantCulture));
    }
}

// Construct a fresh policy and test ClientOptions for each run.
var marker = new AttemptMarkerPolicy();
probeOptions.Retry.MaxRetries = useNativeAdapter ? 0 : 1;
probeOptions.AddPolicy(marker, HttpPipelinePosition.PerRetry);
probeOptions.Transport = useNativeAdapter ? nativeOperationAdapter : managedTransport;
HttpPipeline comparisonPipeline = HttpPipelineBuilder.Build(probeOptions);
```

The test adapter is deliberately **not a generic HTTP transport**: recognize only the fixture operation, map its known inputs and optional allowlisted marker, submit once, and translate the final native response. Reject other methods/URIs/headers explicitly. Implement the sync/async transport methods used by the probe or reject an untested mode explicitly; do not simulate success. Keep the adapter and policy out of shipping code. Capture markers at the actual endpoint, not inside the adapter. A zero-retry wrapper with a configurable public `RetryPolicy` would not enforce single ownership; the probe must not install a second retry policy.

**Positive and negative controls for Michael's question:**

- Register and count a separate `PerCall` policy on the comparison lanes. Use the per-attempt marker only where the fixture proves it is observable: the pinned driver [warns Gateway V2 may ignore custom headers](https://github.com/Azure/azure-sdk-for-rust/blob/62192bf69dac1a3384505971d7deef19eb8282df/sdk/cosmos/azure_data_cosmos_driver/src/options/operation_options.rs#L159-L167). On V2, correlate the known operation with **independent endpoint attempt counts**. A missing marker alone does not disprove policy execution; a final `200` alone does not prove it.
- Demonstrate a supported outcome as well as an unsupported hook. With a deterministic test credential and auth fixture, exercise initial token acquisition and renewal; count credential invocations and successful authenticated operations without logging tokens. Mark this *not tested* if the bounded credential bridge is not wired. CAE/revocation is a distinct example discussed at 31:29–32:02, not an accepted or implemented deliverable.
- Try registering an opaque custom policy and replacing `Transport` through the public comparison API. Distinguish **detecting registration** from **predicting what arbitrary code does**. [`ClientOptions.AddPolicy` stores registrations in an internal list](https://github.com/Azure/azure-sdk-for-net/blob/00ffb34a9679c1ef590b76e9a4b9e7859cb5b1fa/sdk/core/Azure.Core/src/ClientOptions.cs#L146-L159). Do not rely on private reflection, execute a policy to classify it, or use a blanket exception that breaks default construction. If unsupported input cannot be detected through a supported API, record the limitation and prefer the standalone bag.

## Shared acceptance criteria

| Experiment | Passing evidence |
|---|---|
| Count and replay | Always-`429`, ample budget: count `0` → one item request; count `2` → three. `429` then success → two requests and one logical completion. Include a non-retriable rejection and ensure .NET never replays it. |
| Wait and deadline | Verify observed delays separately from overall operation duration. Budget exhaustion can allow a [forced final native retry](https://github.com/Azure/azure-sdk-for-rust/blob/62192bf69dac1a3384505971d7deef19eb8282df/sdk/cosmos/azure_data_cosmos_driver/src/driver/transport/transport_pipeline.rs#L450-L484); do not infer an end-to-end deadline from throttle wait. Use controlled timing or tolerances. |
| Binding and isolation | Test omitted, explicit zero, positive, and invalid settings. An explicit 999 ms operation timeout is rejected under the proposed .NET contract; 1 s is accepted; a subsecond throttle wait is not subject to that minimum. Invalid inputs fail before I/O. Verify the 3/1/3 same-client override case, no mutation leakage, and two clients with different counts concurrently. |
| Pipeline semantics | For each lane record logical submissions, managed per-call/per-retry counters, outbound marker sequence, intermediate response visibility, and wire attempts. Use the control to falsify the conclusion. Static header propagation alone is not custom policy support. |
| Lifetime and security | Exercise driver-options build failure, driver creation failure, disposal, and cancellation/late completion. Check ownership on each path. Verify protocol trust, redaction of authorization and document bodies, and that no arbitrary managed delegate or function pointer is registered for HTTP/retries. |
| Reproducibility | Run the options path from a packed consumer with the matching native library, not just a project reference. Record observed vs expected results and native version. No live Azure account is necessary for the comparison. |

## Handoff, FFI demonstration, and decision gate

1. **Debdatta → Michael:** lead with the customer-facing constructor and operation call sites side by side: standard, proposed exception, reason, and observed behavior. Include the branch/base and a redacted result table. Keep protocol/convenience methods, response and cancellation types, and pagination on the separate public API inventory, not as implementation deliverables of these experiments.
2. **Demonstrate the FFI channel:** show one logical .NET call, the client defaults and per-request override that cross the native boundary, each native send, and the single managed completion. Share the [operation/transport pipeline spec](https://github.com/Azure/azure-sdk-for-rust/blob/62192bf69dac1a3384505971d7deef19eb8282df/sdk/cosmos/docs/specs/0005-operation-and-transport-pipelines.md) and [flat native ABI decision](https://github.com/Azure/azure-sdk-for-rust/blob/62192bf69dac1a3384505971d7deef19eb8282df/sdk/cosmos/docs/adrs/0005-flat-native-abi-data-model.md). A separate organizational SFI handoff was **not** an action item in this discussion.
3. **Michael advises; Cosmos decides:** classify each claimed semantic as **preserved**, **partial**, **not supported**, or **not tested**, with evidence. Recommend the typed bag if the required outcomes pass and per-attempt custom code is not required. If a must-have is missing, first propose a narrow native setting. If arbitrary per-attempt .NET code is mandatory, report **not feasible with the current one-submit ABI and stated constraint**. A host-driven per-exchange protocol would be a different design requiring Rust changes and a new joint review, not the agreed path. No final pipeline or framework decision was made at this meeting.
4. **Review against the [central code-review skill](https://github.com/Azure/azure-sdk-for-net/tree/d1809d77f1be30e039b77e31096945613c36c0bd/.github/skills/code-review):** treat this as the `Azure.Data.Cosmos` data-plane library; apply the design-doc rules to the proposed code, check naming and configuration, and distinguish experimental API deltas from shipped breaking changes. Review in three passes: open-ended correctness/lifetime; repo rules and documented exceptions; then attempt to disprove each finding with the control lane, source, or a failing test. Generate public API listings only for an approved public candidate; do not hand-edit them.

**References:** [reviewer's transport bridge and alternative](https://github.com/Azure/azure-sdk-for-net/pull/64393#discussion_r4621797522) · [C-2 in the V4 design](V4-RustInterop-Design.md#13-clarifications-from-central-team) · [retry ownership plan](V4-Gateway-HTTP-and-Retry-Plan.md) · [Azure.Core reference policy ordering](https://github.com/Azure/azure-sdk-for-net/blob/00ffb34a9679c1ef590b76e9a4b9e7859cb5b1fa/sdk/core/Azure.Core/src/Pipeline/HttpPipelineBuilder.cs) · [native option definitions](https://github.com/Azure/azure-sdk-for-rust/blob/62192bf69dac1a3384505971d7deef19eb8282df/sdk/cosmos/azure_data_cosmos_driver_native/include/azurecosmosdriver.h#L1520-L1655).