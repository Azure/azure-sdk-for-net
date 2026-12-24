# Cosmos V4: immediate impact of inheriting Azure.Core `ClientOptions`

**API review brief · 2026-12-23 · Gateway model · Native ABI 0.4.0**

**Recommendation: keep `CosmosClientOptions` standalone.** Changing the base class would expose HTTP controls to callers without changing how Cosmos sends requests. The first problem is silent misconfiguration, not a requirement to build an Azure.Core pipeline.

The [interop decision log](V4-RustInterop-Design.md#15-appendix--decision-log) assigns HTTP, retry and routing to Rust (D-5, D-13). That decision does not itself settle the public options design. See the [full inheritance analysis](CosmosClientOptions-Inheritance-Decision.md) and [Storage comparison](../../../storage/STORAGE_VS_COSMOS_V4_PIPELINE_COMPARISON.md#2-current-at-a-glance-comparison) for background.

## What changes on day one?

There are three distinct decisions. Only the first follows from changing the C# base class.

| Decision | What the caller sees | What actually changes on the wire |
|---|---|---|
| Inherit `ClientOptions` only | Familiar Azure.Core properties and methods appear in IntelliSense. | Nothing. Rust still sends the requests using its existing settings. |
| Translate selected settings | Some inherited values affect Cosmos operations. | Only values explicitly mapped to a supported driver feature can change native behavior. |
| Wrap each native operation in a managed retry loop | A managed policy can retry the entire operation. | The wrapper can replay work that Rust has already retried. This is **not** the current design. |

The C# fragments below are independent. **Current** examples use the APIs in this checkout. **Hypothetical** examples assume inheritance or another change under review. Assume HTTPS endpoints, an authorized `TokenCredential` named `credential`, and a `CancellationToken` named `ct`.

### Example: the customer configures a transport that never runs

Assume **only** the declaration changes to `public sealed class CosmosClientOptions : ClientOptions`. This hypothetical customer code would then be valid C#:

```csharp
CosmosClientOptions options = new();
options.Transport = new HttpClientTransport(customHttpClient);
options.AddPolicy(observer, HttpPipelinePosition.PerRetry);
options.Retry.MaxRetries = 0;

using CosmosClient client = new(endpoint, credential, options);
```

The caller expects the configured HTTP client, an observer on every attempt and no retries. **None of those expectations is met by inheritance alone.** [Blob Storage builds a managed pipeline](../../../storage/Azure.Storage.Common/src/Shared/StorageClientOptions.cs#L117-L168) that consumes those settings. [Cosmos captures options and constructs a native client](../src/CosmosClient.cs#L42-L55) instead. Rust can still retry, and the customer's proxy or HTTP handler would not govern those sends.

For comparison, **current Blob Storage** can use the same `HttpClient` and `HttpPipelinePolicy` observer:

```csharp
BlobClientOptions options = new();
options.Transport = new HttpClientTransport(customHttpClient);
options.AddPolicy(observer, HttpPipelinePosition.PerRetry);
options.Retry.MaxRetries = 0;

BlobServiceClient service = new(blobEndpoint, credential, options);
BlobClient blob = service.GetBlobContainerClient("reports").GetBlobClient("summary.txt");
await blob.GetPropertiesAsync(cancellationToken: ct);
```

```mermaid
flowchart TB
	subgraph Storage["Blob Storage: one REST request"]
		S["BlobClient"] --> P["Azure.Core HttpPipeline"]
		P --> R["RetryPolicy"]
		R --> H["Authentication and PerRetry observer"]
		H --> T["Configured HttpClientTransport"]
		T --> B["Blob service"]
	end
	subgraph Cosmos["Cosmos V4: one point read"]
		C["CosmosContainer"] --> M["Capture options and resolve container"]
		M --> F["Native item submission"]
		F --> D["Rust routing and retry decisions"]
		D --> N["Native HTTP transport"]
		N --> G["Cosmos Gateway"]
	end
```

The diagram omits discovery and response processing. The important distinction is **where an HTTP request exists**. Storage passes an `HttpMessage` through the [pipeline builder's policy chain](../../../core/Azure.Core/src/Pipeline/HttpPipelineBuilder.cs#L146-L210). Cosmos [submits an item operation](../src/CosmosItemClient.cs#L97-L124), not an `HttpMessage`. Even a wrapper around that submission would see the operation, not each Gateway send.

### Impact by inherited member

| Newly visible API | Immediate issue | What supporting it would require |
|---|---|---|
| `Transport` | The supplied `HttpPipelineTransport` never receives a Gateway request. | A real HTTP transport integration. Replacing an entire Cosmos operation is not equivalent. |
| `AddPolicy()` | No `PerCall`, `PerRetry` or `BeforeTransport` policy runs. | A managed operation hook could observe logical calls. Per-send interception requires driver participation. |
| `RetryPolicy` | A custom managed policy cannot replace the native retry loop. | A single retry owner with a contract for eligibility, delays and safe replay. |
| `Retry.MaxRetries` | One integer does not identify throttle, session or failover retries. | Define scope and precedence against each native budget and request override. |
| `Retry.Mode`, `Delay`, `MaxDelay` | The public native options do not expose the same backoff controls. A cumulative throttle wait budget is not a cap on each delay. | Equivalent driver controls or explicit rejection. |
| `Retry.NetworkTimeout` | An individual network timeout is not an operation deadline. | Keep the two concepts distinct. Cosmos item timing includes container resolution but excludes initial account discovery. |
| `Diagnostics` | Logging and tracing switches do not create managed HTTP activities or events for Rust sends. | Specify which settings control logical .NET operations and which need native instrumentation. |
| `Diagnostics.ApplicationId` | The inherited setting is per client; [Cosmos sets it on the runtime](../src/CosmosRuntime.cs#L11-L20). | Define what happens when clients sharing one runtime supply different IDs. |

## What happens on a 429 followed by success?

Assume an initialized client, one data request, one eligible 429, sufficient retry and time budgets, and then a 200. Unlike the zero-retry examples above, **retries are enabled** here. This is an illustrative sequence, not a captured trace.

```mermaid
sequenceDiagram
	participant App as Application
	participant Net as Cosmos .NET SDK
	participant Rust as Rust driver
	participant GW as Gateway
	App->>Net: ReadItemAsync(id, partitionKey)
	Net->>Rust: Submit item with effective options
	Rust->>GW: Attempt 1
	GW-->>Rust: 429 and retry delay
	Note over Rust: Check budget and wait
	Rust->>GW: Attempt 2
	GW-->>Rust: 200 and item
	Rust-->>Net: One item completion with available diagnostics
	Net->>Net: Release lease and notify item observer
	Net-->>App: CosmosItemResponse
```

| Observation point | Storage for the same simple retry pattern | Cosmos V4 today |
|---|---|---|
| Before the operation | `PerCall` runs once per REST message. | .NET captures the effective item options. There is no `PerCall` policy. |
| Before each send | `PerRetry` and `BeforeTransport` each run twice. | Rust sends both attempts. Neither send invokes a customer HTTP policy. |
| When the 429 arrives | A `PerRetry` observer can inspect the response before the retry decision. | The 429 is handled inside Rust. The caller cannot change the next send. |
| After success | The caller receives the final response. | The item observer gets one outcome. The snapshot may retain both attempts. |

**Current Cosmos example — inspect, don't intercept.** The following reads the recorded attempt timeline without adding a second retry loop:

```csharp
CosmosClientOptions options = new()
{
	DiagnosticsVerbosity = CosmosDiagnosticsVerbosity.Summary,
	DiagnosticsHandler = outcome =>
	{
		if (outcome.DiagnosticsSnapshot is not CosmosDiagnostics snapshot) return;

		Console.WriteLine($"{outcome.Operation}: {snapshot.AttemptCount} attempts, " +
			$"{snapshot.TotalRequestCharge:F2} RU, {snapshot.Elapsed.TotalMilliseconds:F0} ms");
		foreach (CosmosDiagnosticAttempt attempt in snapshot.Attempts)
			Console.WriteLine($"HTTP {attempt.StatusCode} in {attempt.Region}");
	}
};

using CosmosClient client = new(endpoint, credential, options);
CosmosContainer orders = client.GetContainer("sales", "orders");
await orders.ReadItemAsync("order-1", new CosmosPartitionKey("tenant-42"), cancellationToken: ct);
```

The [item observer](../src/CosmosItemClient.cs#L145-L166) runs after lease release. If the caller stops waiting, notification can come later and the snapshot may be absent. [Typed attempts](../src/CosmosDiagnostics.cs) are available at summary verbosity; `Detailed` also includes them in JSON. Compaction can make `Attempts.Count` smaller than `AttemptCount`. A missing record is not proof that no send occurred.

For a stable header, `CosmosOperationOptions.CustomHeaders` can carry a value into the driver. A requirement such as “change this header only after the first 429” needs an actual driver feature or per-attempt hook, not a completion observer.

## Why not just reject unsupported settings?

`ClientOptions` exposes nonvirtual members. Hiding a member on `CosmosClientOptions` does not intercept calls through a `ClientOptions` reference. A non-null `RetryPolicy` is visible, but the [policy collection](../../../core/Azure.Core/src/ClientOptions.cs#L146-L159) and [custom-transport flag](../../../core/Azure.Core/src/ClientOptions.cs#L17-L25) are internal to Azure.Core. The current public API cannot reliably detect every unsupported configuration before I/O.

**Hypothetical example — a shared application configurator.** Even if Cosmos declared a new `AddPolicy` method that threw `NotSupportedException`, this helper would still call the base implementation:

```csharp
static void ConfigureAllClients(ClientOptions options, HttpPipelinePolicy observer)
{
	options.AddPolicy(observer, HttpPipelinePosition.PerRetry);
	options.Retry.MaxRetries = 3;
}

CosmosClientOptions options = new();
ConfigureAllClients(options, observer); // Valid only if CosmosClientOptions derives from ClientOptions.
```

The helper's parameter type determines which nonvirtual method runs. Hiding the member with `new` or removing it from IntelliSense would not protect callers using this common pattern.

### The default value is not evidence of intent

There is also a defaults problem. The [base constructor](../../../core/Azure.Core/src/ClientOptions.cs#L36-L63) copies settings from `ClientOptions.Default`, including application-wide customizations. With unmodified defaults:

| Setting | [Azure.Core](../../../core/Azure.Core/src/RetryOptions.cs#L74-L97) | [Blob Storage](../../../storage/Azure.Storage.Common/src/Shared/StorageClientOptions.cs#L30-L35) | Cosmos V4 today |
|---|---|---|---|
| Maximum retries | 3 | 5 | Separate native budgets; omitted values inherit. |
| Backoff | Exponential, 800 ms initial delay, 60 s maximum delay | Same Azure.Core defaults | Native scheduling; throttle count and cumulative wait are configurable. |
| Network timeout | 100 s | 100 s | No equivalent public network timeout. `EndToEndTimeout` has a different scope. |

An untouched `Retry.MaxRetries` and an explicit assignment of `3` look identical. Copying every value into Rust could change behavior for callers who configured nothing. Ignoring values equal to the default could discard an intentional override.

## Which retry setting wins?

**Hypothetical — two sources of truth.** A shared library sets the generic Azure retry policy. The application team independently configures Cosmos for a workload that tolerates throttling but needs fast regional recovery.

```csharp
CosmosClientOptions options = new()
{
		Retry = { MaxRetries = 3, Mode = RetryMode.Exponential, Delay = TimeSpan.FromSeconds(1) },
		Operation = new CosmosOperationOptions
		{
				ThrottlingRetry = new() { MaxRetryCount = 9, MaxRetryWaitTime = TimeSpan.FromSeconds(30) },
				MaxFailoverRetryCount = 2,
				MaxSessionRetryCount = 1
		}
};
```

| Interpretation of `MaxRetries = 3` | Consequence |
|---|---|
| Replace the throttle count | The application asked for nine 429 retries and gets three. The generic delay settings still lack a mapping. |
| Apply three to each category | The failover and session limits **increase** from two and one to three each. This is not a three-retry cap. |
| Treat three as a global limit | Something must track the remaining count across categories and decide which kind of recovery gets the last attempt. No such public budget exists today. |
| Let the Cosmos values win | Generic configuration appears to work but may have no effect. A request-level override adds another precedence decision. |

### Current alternative: override one call, not the shared client

The current [native mapping](../src/Interop/NativeOptions.cs#L41-L56) preserves omitted fields and treats zero as explicit. The request can override a single category without resetting the others.

```csharp
CosmosClientOptions options = new()
{
		Operation = new CosmosOperationOptions
		{
				ThrottlingRetry = new() { MaxRetryCount = 2, MaxRetryWaitTime = TimeSpan.FromSeconds(5) },
				MaxSessionRetryCount = 1,
				EndToEndTimeout = TimeSpan.FromSeconds(10)
		}
};
using CosmosClient client = new(endpoint, credential, options);
CosmosContainer orders = client.GetContainer("sales", "orders");
CosmosPartitionKey pk = new("tenant-42");
CosmosItemOptions skipThrottleRetries = new()
{
		Operation = new() { ThrottlingRetry = new() { MaxRetryCount = 0 } }
};

// Independent calls on the same client. Each comment describes a limit, not a send count.
await orders.ReadItemAsync("order-1", pk, cancellationToken: ct); // Up to 2 throttle retries.
await orders.ReadItemAsync("order-2", pk, skipThrottleRetries, ct); // No throttle retries.
await orders.ReadItemAsync("order-3", pk, cancellationToken: ct); // Up to 2 again.
```

The calls illustrate **2 / 0 / 2** effective throttle limits. If a read fails, handle that failure before continuing to the next example. With persistent eligible 429s, one data leg per call, sufficient time and no other recovery, the expected data sends would be **3 / 1 / 3**, including each initial attempt. That is a test expectation, not a measured result.

The middle call still inherits the session limit and operation deadline. Setting `MaxRetryWaitTime = TimeSpan.Zero` instead would disable waiting, not set the retry count to zero. See [operation option semantics](../src/CosmosOperationOptions.cs#L55-L61) and [request options](../src/CosmosItemOptions.cs#L8-L12).

### Why a second retry loop can turn 10 sends into 40

**Hypothetical only.** Inheritance does not start a second retry loop. This happens only if a managed wrapper retries the entire operation after the driver exhausts its own budget.

```mermaid
flowchart TD
		A["One application call"] --> B["Managed wrapper: initial call plus up to 3 retries"]
		B --> C["Rust: initial data send plus up to 9 throttle retries"]
		C --> D{"Outcome of this native call?"}
		D -->|Success| E["Return result"]
		D -->|Failure| F{"Wrapper retries the failure and has budget?"}
		F -->|Yes| B
		F -->|No| G["Return error"]
```

| Layer | Initial attempt | Additional retries | Total in this example |
|---|---:|---:|---:|
| Managed wrapper | 1 | 3 | 4 native calls |
| Rust throttle handling per native call | 1 | 9 | 10 data sends per call |
| Combined | | | **4 × 10 = 40 data sends** |

This example assumes one native data leg per invocation, persistent eligible failures and enough time for every retry. It excludes discovery, metadata, hedging and failover. **40 is not a general Cosmos upper bound.** A separate concern for writes is an ambiguous outcome: if a create committed but its response was lost, replaying it can return a conflict rather than the original success.

## What else would need to change?

### Construction-time snapshots and lazy discovery

**Hypothetical — a mutation between construction and first use:**

```csharp
CosmosClientOptions options = new();
options.Retry.MaxRetries = 2;
using CosmosClient client = new(endpoint, credential, options);

options.Retry.MaxRetries = 8; // Change the original options before first I/O.
CosmosContainer orders = client.GetContainer("sales", "orders");
await orders.ReadItemAsync("order-1", new CosmosPartitionKey("tenant-42"), cancellationToken: ct);
```

Today, [the snapshot uses `MemberwiseClone()`](../src/CosmosClientOptions.cs#L62-L68). The existing option groups are immutable, and the runtime and observer intentionally keep their identity. With inheritance, the original and the snapshot would share mutable `Retry` and `Diagnostics` objects. If a future mapper read `Retry` at first use, it would see **8**, not **2**. With no mapper, neither value would affect Rust. A supported mapping must capture the effective values when the client is constructed.

### Diagnostics and application identity

**Current** — two clients may share one `CosmosRuntime`. Set the application ID on that runtime and choose diagnostic verbosity per client:

```csharp
using CosmosRuntime runtime = new(new CosmosRuntimeOptions { ApplicationId = "orders" });
using CosmosClient reader = new(endpoint, credential, new CosmosClientOptions
{
		Runtime = runtime,
		DiagnosticsVerbosity = CosmosDiagnosticsVerbosity.Summary
});
using CosmosClient writer = new(endpoint, credential, new CosmosClientOptions
{
		Runtime = runtime,
		DiagnosticsVerbosity = CosmosDiagnosticsVerbosity.Detailed
});
```

If inherited `Diagnostics.ApplicationId` said `reader` on one client and `writer` on the other, which value would the shared runtime send? Overwriting the runtime would affect another client. Creating a runtime per client would change resource sharing. Neither is equivalent to per-client telemetry. Use separate runtimes for different identities on the same account because [native authentication state can be shared](../src/CosmosRuntime.cs).

### Configuration and dependency injection

**Current** — the [settings binder](../src/CosmosClientSettings.cs#L54-L64) and [configuration schema](../schema/ConfigurationSchema.json) describe the options the public client understands. For example, these settings configure a managed identity and a 429 retry budget:

```json
{
	"AzureClients": {
		"CosmosClient": {
			"Endpoint": "https://example.documents.azure.com/",
			"Credential": { "CredentialSource": "ManagedIdentityCredential" },
			"Options": {
				"Operation": {
					"ThrottlingRetry": { "MaxRetryCount": 2, "MaxRetryWaitTime": "00:00:05" }
				}
			}
		}
	}
}
```

```csharp
// builder is an IHostApplicationBuilder. Choose one registration pattern.
#pragma warning disable SCME0002 // Experimental Azure client configuration.
builder.AddCosmosClient("AzureClients:CosmosClient");
// Keyed alternative: builder.AddKeyedCosmosClient("orders", "AzureClients:CosmosClient");
#pragma warning restore SCME0002
```

`Options:Operation:ThrottlingRetry:MaxRetryCount` is supported. `Options:Retry:MaxRetries` is rejected during binding. Changing the base class alone would make the latter property path available in C# but not in configuration. Updating the schema alone would advertise a setting without implementing it.

## What do we gain, and when should we reconsider?

| Customer goal | Requires `ClientOptions` inheritance? | Cosmos V4 today |
|---|---|---|
| Familiar credential constructors and local resource references | No | Supported by `CosmosClient`, `GetDatabase` and `GetContainer`. |
| Typed client defaults and request overrides | No | Supported through `CosmosOperationOptions`. |
| Configuration and [keyed or unkeyed DI](../src/CosmosClientHostExtensions.cs) | No | Experimental; the host APIs constrain `CosmosClientSettings : ClientSettings`, not `CosmosClientOptions`. |
| Pass Cosmos options to an existing `where TOptions : ClientOptions` helper | Yes, for that unchanged constraint | Not supported. Inheritance would make the helper callable, not necessarily effective. |
| Intercept and replace individual HTTP sends | Inheritance alone is insufficient | Requires integration with the component that actually sends HTTP. |

### A narrower shared base for discussion

**Proposal, not an existing Azure.Core API.** If common tooling needs a shared type, separate configuration that both clients can honor from controls that require `HttpPipeline`. Arrows below mean “specializes into,” not the request execution path.

```mermaid
flowchart TD
	A["Proposed shared options base: only common, enforceable settings"]
	A --> B["Azure.Core ClientOptions"]
	A --> C["CosmosClientOptions"]
	B --> D["Transport, RetryPolicy, AddPolicy"]
	C --> E["Throttle, session and failover budgets"]
	C --> F["Routing and operation deadlines"]
```

This approach would require Azure.Core design work. Existing helpers constrained to `ClientOptions` would also need to accept the narrower base. It would not automatically solve runtime-scoped application identity or create new driver hooks. The [central team clarification](V4-RustInterop-Design.md#13-clarifications-from-central-team) permits bypassing `HttpPipeline`; it is not approval of a particular public options hierarchy.

### Evidence needed before changing the recommendation

| Check | What must be demonstrated |
|---|---|
| Unsupported settings | A custom transport or policy is invoked at the documented point or rejected before I/O, including through a base reference and `ClientOptions.Default`. |
| Defaults and precedence | Untouched options preserve native defaults. Explicit values, zero, and per-request overrides have defined behavior. |
| Snapshot isolation | Mutating the source options after construction cannot change the first lazy call or concurrent calls. |
| Direct and host parity | Direct construction, bound settings and keyed registrations agree on supported values and failures. Start with the [settings tests](../tests/Azure.Data.Cosmos.Tests/CosmosClientSettingsTests.cs). |
| Retry ownership | Observe actual data sends at a controlled endpoint. Verify the **3 / 1 / 3** case separately from [option mapping tests](../tests/Azure.Data.Cosmos.Tests/OptionsParityTests.cs), with no outer replay loop. |

**Decision for this checkout:** keep the public options standalone. Revisit the decision when the required behavior can be implemented or reliably rejected, not just when the inherited members compile.