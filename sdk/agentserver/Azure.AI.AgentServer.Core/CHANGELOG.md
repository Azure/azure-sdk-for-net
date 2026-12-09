# Release History

## 1.0.1 (Unreleased)

### Bugs Fixed

- Promoted a valid `x-agent-session-id` request header into `azure.ai.agentserver.session_id` baggage (precedence: valid header → incoming baggage → existing fallback) and stamped `microsoft.session.id` onto the request span so pooled and header-only requests report the public session ID across spans, logs, and outbound baggage propagation.
- Persisted the ambient telemetry session ID on durable task payloads under the reserved `telemetry_session_id` key when session baggage is present (additive key; refreshed on request-driven resumed turns). Recovered executions whose session differs from the dispatching activity's now report the task's session on span and log attributes and fill missing session baggage on their spans.
- Handler-visible session IDs, response headers, task IDs, and conversation-chain IDs are unchanged.

## 1.0.0 (2026-11-24)

### Features Added

- Added experimental (`AAAS005`) [original-subject attribution](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/agentserver/Azure.AI.AgentServer.Core/ORIGINAL_SUBJECT.md) snapshots and an explicit per-call model header helper.
- Added memory-snapshot activation for resilient tasks. When
  `FOUNDRY_MEMORY_SNAPSHOT_ENABLED=true`, enabled task definitions remain registered
  during capture without constructing task storage or recovery workers. Restore
  prepares the session-bound runtime before the application callback, then starts
  automatic recovery after the callback completes.

### Breaking Changes

- `FoundryStateStore` and the `FoundryStorage*Exception` types are now experimental
  (`AAAS004`), and `AgentRestoreContext` joins the experimental snapshot lifecycle
  contract (`AAAS002`). Existing code that uses these types fails to compile until the
  corresponding diagnostic is suppressed (for example, `#pragma warning disable AAAS004`
  or `<NoWarn>$(NoWarn);AAAS004</NoWarn>`).
- `ListRequestOrder` is now an extensible string-backed struct instead of an `enum`, so
  callers can pass sort orders added by the service later. `FoundryStateStore.ListKeysAsync`
  now takes `ListRequestOrder? order`, and `null` (the default) still sorts descending.
  Its built-in values are named `Ascending` and `Descending`. Code using the previous
  `Asc`/`Desc` member names, `switch` case labels, constants, or `Enum` APIs must be updated.
  The local fallback supports only the built-in sort orders and throws
  `NotSupportedException` for custom values.
- The generated serialization context moved from
  `Azure.AI.AgentServer.Core.Storage.AzureAIAgentServerCoreStorageContext` to
  `Azure.AI.AgentServer.Core.AzureAIAgentServerCoreContext`. Code that passes
  `AzureAIAgentServerCoreStorageContext.Default` to `ModelReaderWriter` must use
  `AzureAIAgentServerCoreContext.Default`.

### Bugs Fixed

- Fixed hosted startup failing with `MissingMethodException` when Agent365 trace export
  was enabled and a stable `Microsoft.OpenTelemetry` distro was resolved.
- Ensured snapshot rollback and host disposal join owned workers before releasing
  stores, bound cleanup waits to the host shutdown timeout, and retained failed
  cleanup for safe retry without blocking disposal of unrelated services.
- Paused automatic recovery and external task admission before restored
  configuration is published, while preserving protocol scope for nested task
  calls made by already-running workers.
- Resolved implicit file-replay storage roots after restoration and compared
  effective task-provider bindings so equivalent hosted endpoints and irrelevant
  local endpoint changes do not reject a restore.

### Other Changes

- Updated the `Microsoft.OpenTelemetry` dependency from `1.0.0-beta.1` to `1.0.4`.

## 1.0.0-beta.31 (2026-11-04)

### Features Added

- Added the `microsoft.foundry = "True"` string attribute to all collected spans and log records. The default telemetry processors override conflicting marker values without changing `gen_ai.provider.name`.
- Added protocol-scoped task access for composed hosts and per-task activation
  checks, stamping the owning protocol on new task records so a disabled
  protocol cannot start or recover its tasks merely because another protocol
  enabled the shared runtime. Legacy unmarked application tasks require the
  explicit Core switch for recovery; existing Invocations chains continue under
  that opt-in. The new public protocol-scoping helpers and per-task activation
  option are experimental (`AAAS003`).

### Bugs Fixed

- Prevented a stale steering nudge from canceling a promoted turn after its pending-input queue has drained. Pending-input publication now follows the same turn as the cancellation signal.

## 1.0.0-beta.30 (2026-10-15)

### Features Added

- Added the private `POST /_agent/before-snapshot` and `POST /_agent/after-restore`
  lifecycle endpoints for memory snapshot capture and restoration, with
  `POST /_before_snapshot` and `POST /_after_restore` as aliases. Applications can register
  an `IAgentSnapshotLifecycle` singleton to release and rebuild process state; Core applies
  session environment overrides first and provides serialized, idempotent retry handling.
  Consumers acknowledge this experimental contract with the `AAAS002` diagnostic.
- Added `FoundryEnvironment.SessionInstanceId`, sourced from `FOUNDRY_AGENT_SESSION_GUID`, and
  validation of the hosted platform's 32-character lowercase hexadecimal session-incarnation ID.
- Added `TaskDefinition<TInput, TOutput>.GetStatusAsync()` for task-ID migration and compatibility
  probes without activating or reclaiming the task.
- Added the hidden `TaskDefinition<TInput, TOutput>.TryStartExistingAsync()` compatibility
  primitive, which starts a multi-turn task only if its record still exists and never enters the
  create path.
- Added host-scoped resilient-task opt-in through `SetResilientTasksEnabled()` and
  `ResilientTaskOptions.Enabled`. Task registration alone no longer initializes task storage or
  recovery; enabled hosts run startup recovery and the periodic recovery loop.
- Added constructor-injected resilient task handlers through
  `IResilientTaskHandler<TInput, TOutput>` registration overloads. The task engine creates
  and asynchronously disposes a fresh dependency-injection scope for every execution
  attempt, including retries, steered turns, and recovered attempts.
- Added deterministic event-stream backing composition and
  `IHostApplicationBuilder.AddAgentEventStreams(sectionName)`. Explicit application
  configuration now overrides protocol defaults regardless of registration order,
  identical selections are idempotent, and conflicting same-precedence selections fail
  with source diagnostics instead of silently discarding durability settings.
- Added lazy task-bound stream capabilities: handlers emit through
  `TaskContext<TInput>.Stream`, and callers subscribe through `TaskRun<TOutput>.Stream`.
  Streams use the per-turn `InputId`, remain open across retry and recovery deferral, and
  close only after the existing terminal task-store transition succeeds.
- Added `ResilientTaskSettings : ClientSettings` and configuration-bound
  `IHostApplicationBuilder.AddResilientTasks(sectionName)` overloads. Hosted task storage
  now accepts its credential and project endpoint from one settings object.
### Breaking Changes

- Resilient tasks now default to disabled. Applications that start Core tasks directly must call
  `SetResilientTasksEnabled()` before host startup. Starting a registered task while disabled
  throws `ResilientTaskException` with `ResilientTaskErrorCode.NotEnabled`.
- `UseInMemoryReplay()` now defaults to a bounded 10-minute retention window instead of
  retaining closed streams indefinitely.
- State-store optimistic-concurrency values now use the standard `Azure.ETag` type.
  This includes `StateStoreItem.Etag`, `StateStoreItemRef.Etag`,
  `StateStoreItemKey.Etag`, `FoundryStoragePreconditionException.CurrentETag`, the
  corresponding model-factory parameters, and `FoundryStateStore.SetItemAsync` /
  `DeleteItemAsync` `ifMatch` parameters.

### Bugs Fixed

- Recovered handlers and queued turns drained by their recovered chain can invoke other registered
  task definitions while the cold-start scan is still running. External callers remain gated until
  startup recovery completes.
- Graceful shutdown now closes task-start admission and signals the shutdown cause before waiting
  for the periodic recovery scan to stop, preventing recovered handlers from starting nested work
  after shutdown begins.
- Multi-turn suspension now coordinates the empty-queue decision and execution
  retirement with steering admission. Inputs waiting at that boundary are drained
  or resumed with their own identity instead of being accepted and then erased.
- Queued input acceptance now advances the last-input precondition atomically with
  persistence. Active input identity is stored separately for recovery and stream
  cleanup, and rejected appends cannot be promoted or restored by a stale queue snapshot.
- Task deletion now coordinates stream closure with confirmed storage deletion and
  producer unwind. Failed or cancelled deletes preserve recoverable streams without
  undoing cancellation, including inputs being promoted or removed from the queue.
- Concurrent first starts within one task engine now coordinate task creation before
  routing subsequent multi-turn inputs to steering, preserving each input's own handle.
  Recovery no longer mistakes an unpublished initial start for an abandoned task, and
  duplicate creation by another engine reports a task-level conflict.
- Task-bound streams now record their owning task and reject cross-task reuse of an
  explicit input id. File-backed replay persists the ownership beside the stream log so
  isolation is enforced after process restart.
- Closed replay streams are swept after their retention window, closed live streams are
  removed immediately, and ownership entries are released with the stream.
- Task-stream closure is synchronized with lazy materialization so a terminal transition
  cannot miss a concurrently created stream. Deleting a task abandoned for recovery closes
  its existing persisted turn stream without creating a stream that was never used.

### Other Changes

- Azure Monitor now uses 100% trace sampling by default while preserving explicit sampler environment settings. Azure SDK and outbound `HttpClient` dependency spans are disabled by default and can be re-enabled through `AgentHostBuilder.ConfigureTracing`.

## 1.0.0-beta.29 (2026-09-08)

### Other Changes

- Released to provide the public `Azure.AI.AgentServer.Core` dependency required by `Azure.AI.AgentServer.Invocations` 1.0.0-beta.7.

## 1.0.0-beta.28 (2026-08-12)

### Features Added

- `FoundryStateStore` item operations now accept an explicit `callId` and forward
  the ambient `FoundryAgentRequestContext.Current.CallId` by default. Resilient
  task handlers restore a top-level persisted `call_id` for every execution attempt.
- Added resilient **task** and **streaming** primitives for building durable, long-running agents (`Azure.AI.AgentServer.Core.Tasks` and `Azure.AI.AgentServer.Core.Streaming`):
  - Register one-shot and multi-turn tasks with the flat `IServiceCollection.AddResilientTask()` / `AddResilientMultiTurnTask()` extension methods, including overloads that accept a source-generated `JsonTypeInfo<TInput>` for Native-AOT / trimming-safe input serialization. The reflection-based overloads carry `[RequiresUnreferencedCode]` / `[RequiresDynamicCode]` so trimming/AOT builds get a compile-time warning steering them to the `JsonTypeInfo<TInput>` overloads. Each call self-initializes the resilient-tasks services on first use (`AddResilientTasks(credential)` or a DI-registered `TokenCredential` may supply the hosted-storage identity before or after task registrations; both forms must resolve to the same instance) and returns a typed `TaskDefinition<TInput, TOutput>` handle that binds the task name and its input/output types once, so invocation is strongly typed (a mismatched input or output is a compile error).
  - Run and resume tasks through the mockable `TaskDefinition<TInput, TOutput>` handle (`RunAsync`, `StartAsync`, `GetActiveRunAsync`) with the `TaskRun<TOutput>` handle (await its `Completion` task, or `Completion.WaitAsync(token)` to cancel only your wait) and the `TaskContext<TInput>` handler surface (entry mode, retry attempt, cooperative cancellation, shutdown, and steering signals). Each registered handle is also registered as a keyed singleton service (keyed by task name — resolution is never ambiguous even when multiple tasks share the same input/output types); resolve it in a request handler with `IServiceProvider.GetResilientTask<TInput, TOutput>(name)`. The protected constructor and virtual members support consumer unit-test substitutes.
  - Configure per-task durability with `TaskRegistrationOptions` (title, timeout, retry) and `TaskRetryPolicy` (attempt count + an `Azure.Core.DelayStrategy` for the backoff).
  - Resumable event streaming with `AgentEventStreamRegistry` / `AgentEventStream` and `AddAgentEventStreams()`, supporting in-memory live, in-memory replay, and file-backed replay backings via `AgentEventStreamOptions`. The event representation is `System.Net.ServerSentEvents.SseItem<string>`: the caller places the serialized event text in `SseItem<string>.Data` and an opaque `SseItem<string>.EventId` is the resume/reconnect token (`Subscribe(afterEventId)`, `GetLastEventIdAsync()`). Because the data is already a string, there is no payload codec — `SseFormatter` can frame a `Subscribe(...)` stream directly onto an HTTP response.
  - A single `ResilientTaskException` carrying an extensible `ResilientTaskErrorCode` (`HandlerError`, `ExhaustedRetries`, `Conflict`, `PreconditionFailed`, `QueueFull`) with code-specific data exposed as nullable properties (`CurrentStatus`, `ActualLastInputId`, `Failure`). Argument validation surfaces as `ArgumentException` and cancellation as `OperationCanceledException`; recovery deferral (`ExitForRecoveryAsync`) is an internal lifecycle handoff and never surfaces as an exception. The streaming layer keeps its `AgentEventStreamException` hierarchy.

### Bugs Fixed

- Kept the task lease renewed across retry backoff delays so a long inter-attempt backoff cannot let the lease lapse and allow a concurrent re-invocation of the same task turn.
- Hardened the resilient-task engine shutdown signalling against a benign race between a completing turn and host disposal.
- A one-shot task whose durable completion write fails, and a multi-turn task whose durable suspend write fails, now surface the failure to the caller instead of reporting success while the record remains `in_progress` (which a later recovery scan could re-run).
- The local file-backed task store now serializes its existence check and record write under the same lock as patch/delete, so two concurrent creates for the same id can no longer both succeed with the later write silently overwriting the earlier record.
- The file-backed event-stream custom serializer/deserializer are now `Func<object, string>` / `Func<string, object>` (previously `byte[]`), matching the UTF-8 JSON-string on-disk format so a custom codec cannot silently corrupt non-UTF-8 payloads.
- The local file-backed task store now writes each record through a temporary file and an atomic replace, so a crash mid-write can no longer leave a truncated record that reads back as a parse error and renders the task id permanently unusable.
- The per-task write gate is no longer disposed when its bookkeeping entry is removed, closing a race where a concurrent write could observe `ObjectDisposedException` on a gate that was torn down while still in use.
- A turn transition that replaces and disposes a handler's cancellation source concurrently with a cancel/steering signal no longer surfaces `ObjectDisposedException` from the cancel path.
- `AddResilientTasks` and `AddAgentEventStreams` are now safe against repeated registration: `AddResilientTasks` no longer registers the durability hosted service more than once (and rejects a conflicting second credential), and `AddAgentEventStreams` rejects a second configuring call instead of silently discarding its configuration.
- Steering inputs that were queued but not yet drained when a process crashed are no longer stranded: on recovery the persisted `pending_inputs` queue is rehydrated into the in-process steering FIFO, so a recovered chain drains them instead of silently dropping them. Each queued input's per-turn `InputId` is persisted alongside it so a recovered turn keeps its own identity and advances the chain head (`last_input_id`) exactly as it would without a crash.

## 1.0.0-beta.27 (2026-07-29)

### Features Added
- Added a durable key-value **state store** client under `Azure.AI.AgentServer.Core.Storage`. `FoundryStateStore.GetOrCreateAsync` binds (creating if needed) a named, Foundry-backed store; instances expose async `GetAsync`/`UpdateAsync`/`DeleteAsync` for the store and `CreateItemAsync`/`SetItemAsync`/`GetItemAsync`/`DeleteItemAsync`/`ListKeysAsync` for its items, with optimistic concurrency (`If-Match`/`ETag`), optional per-user isolation, and store-level item TTL. The .NET analogue of the Python SDK's `FoundryStateStore`.
- Added support for Microsoft Entra authentication when exporting telemetry to Azure Monitor. When `APPLICATIONINSIGHTS_AUTH_MODE` is set to `Entra`, the Azure Monitor exporter attempts to use a system-assigned managed identity credential (falling back to connection-string authentication if the credential cannot be created).

## 1.0.0-beta.26 (2026-06-28)

### Features Added
- Container protocol version `2.0.0` support: added the platform identity header constants `PlatformHeaders.UserId` (`x-agent-user-id`) and `PlatformHeaders.FoundryCallId` (`x-agent-foundry-call-id`).
- Added `FoundryEnvironment.AgentId` exposing the agent's stable GUID from the `FOUNDRY_AGENT_ID` environment variable.
- Added the request-scoped `FoundryAgentRequestContext` (`AsyncLocal`-backed, never-null `Current`) that captures the inbound `x-agent-foundry-call-id` / `x-agent-user-id` via an SDK middleware, and `FoundryCallIdHandler` (a `DelegatingHandler`) that echoes **only** the call ID on outbound Foundry-bound `HttpClient` calls (`x-agent-user-id` is never echoed). The .NET analogue of the Python SDK's `get_request_context()`.

### Breaking Changes
- Renamed `IsolationContext` to `PlatformContext`. Its members are now `UserIdKey` (from `x-agent-user-id`) and `CallId` (from `x-agent-foundry-call-id`), replacing `UserIsolationKey` / `ChatIsolationKey`.
- Replaced the `PlatformHeaders.UserIsolationKey` / `PlatformHeaders.ChatIsolationKey` constants with `PlatformHeaders.UserId` and `PlatformHeaders.FoundryCallId` per container protocol version `2.0.0`.

## 1.0.0-beta.25 (2026-05-25)

### Bugs Fixed

- Corrected `FoundryEnrichmentProcessor` to emit the Agent365 blueprint telemetry key as `microsoft.a365.agent.blueprint.id` (previously emitted as `gen_ai.agent.blueprint.id` in this code path).

## 1.0.0-beta.24 (2026-05-21)

### Features Added

- Added Agent365 tracing export support with managed identity token acquisition when `FOUNDRY_AGENT365_TRACING_ENABLED` is set.
- Added `AgentInstanceClientId`, `AgentBlueprintClientId`, `AgentTenantId`, and `IsAgent365TracingEnabled` properties to `FoundryEnvironment`.
- Added `FoundryEnrichmentProcessor` attributes: `microsoft.a365.agent.blueprint.id`, `microsoft.tenant.id`, and `microsoft.foundry.agent.type` on telemetry spans.
- Added `W3CBaggagePropagator` middleware that parses the W3C `baggage` header into `Activity.Baggage` on all target frameworks (net8.0, net9.0, net10.0).
- Configured W3C Trace Context and Baggage propagators via `Sdk.SetDefaultTextMapPropagator` for outgoing request propagation.
- Added conditional exporter registration: Azure Monitor, OTLP, and Agent365 exporters activate only when their respective environment variables are set.
- Added `PlatformHeaders.ErrorSource` (`x-platform-error-source`), `PlatformHeaders.ErrorDetail`
  (`x-platform-error-detail`), and error source value constants (`ErrorSourceUser`,
  `ErrorSourcePlatform`, `ErrorSourceUpstream`) for error classification per container-image-spec §8.
- Replaced `Azure.Monitor.OpenTelemetry.AspNetCore` with the unified `Microsoft.OpenTelemetry` distro for telemetry. The new distro auto-detects Azure Monitor and OTLP exporters from environment variables and eliminates the need for duplicate-instrumentation guards.
- Added `FoundryEnvironment.WebSocketKeepAliveInterval` (sourced from the
  `WS_KEEPALIVE_INTERVAL` environment variable) for the new
  `invocations_ws` (WebSocket) protocol. Wired through
  `AgentHostMiddlewareExtensions.UseAgentServerCore` into Kestrel's
  `WebSocketOptions.KeepAliveInterval`, so a positive value emits RFC 6455
  protocol-level Ping frames (opcode `0x9`) that keep idle WebSocket
  connections alive across upstream proxy / load-balancer idle timeouts.
  Disabled by default (`Timeout.InfiniteTimeSpan`).
- `UseAgentServerCore` now also calls `IApplicationBuilder.UseWebSockets`,
  so any protocol library that hosts WebSocket endpoints (e.g., the
  Invocations `/invocations_ws` endpoint) works out of the box without
  the consumer having to wire `UseWebSockets` themselves.

## 1.0.0-beta.23 (2026-04-22)

### Features Added

- Added `PlatformHeaders` static class centralizing all platform HTTP header name constants
  (`x-request-id`, `x-platform-server`, `x-agent-session-id`, isolation keys, `traceparent`,
  `x-ms-client-request-id`). All AgentServer packages now reference these shared constants
  instead of declaring private duplicates.
- Added `RequestIdMiddleware` that sets the `x-request-id` response header on every HTTP response.
  Value is resolved in priority order: OTEL trace ID → incoming `x-request-id` header → new GUID.
  Registered automatically by `AgentHostBuilder` and by `AddAgentServerCore()` for
  standalone (Tier 3) setups.
- Added `RequestIdBaggagePropagator` middleware that propagates incoming `x-request-id` header
  values into `Activity.Baggage` for end-to-end distributed tracing correlation.

### Breaking Changes

- Removed `IsolationContext.UserIsolationKeyHeaderName` and `IsolationContext.ChatIsolationKeyHeaderName`
  — use `PlatformHeaders.UserIsolationKey` and `PlatformHeaders.ChatIsolationKey` instead.
- Replaced `AddAgentServerRequestId()`, `AddAgentServerVersion()`, `AddAgentServerLogging()`,
  `UseAgentServerRequestId()`, `UseAgentServerVersion()`, and `UseAgentServerLogging()` with a
  single `AddAgentServerCore()` / `UseAgentServerCore()` pair. Tier 3 standalone setups now use
  two calls instead of six.

## 1.0.0-beta.22 (2026-04-17)

### Features Added

- Added `HttpClient` instrumentation (`AddHttpClientInstrumentation`) for both tracing and metrics
  in the OTLP-only telemetry path. This exports outbound HTTP client spans, enabling end-to-end
  distributed trace correlation through Foundry storage and other downstream services.
- Added inbound request logging middleware that logs all incoming HTTP requests with method, path,
  status code, duration, correlation headers (`x-request-id`, `x-ms-client-request-id`), and
  OpenTelemetry trace ID. Successful requests log at `Information` level; 4xx/5xx responses log at
  `Warning` level. Request start is logged at `Information` level.
- Added `AddAgentServerLogging()` and `UseAgentServerLogging()` extensions for Tier 3 setups to
  independently enable the inbound request logging middleware.
- Added startup configuration logging: platform environment, connectivity, host options, and
  registered protocols are logged at `Information` level when the host starts.

### Breaking Changes

- Renamed `ServerUserAgentRegistry` to `ServerVersionRegistry`.
- Renamed `AgentHostBuilder.UserAgentRegistry` property to `VersionRegistry`.
- Renamed `AddAgentServerUserAgent()` to `AddAgentServerVersion()` and
  `UseAgentServerUserAgent()` to `UseAgentServerVersion()`. The version middleware
  no longer bundles the inbound request logging registration — use the new
  `AddAgentServerLogging()` / `UseAgentServerLogging()` pair separately.
- Made `AgentHostTelemetry` internal. The telemetry source and meter name constants
  are implementation details; use the string values directly if needed for OTel filtering.

## 1.0.0-beta.21 (2026-04-14)

This is a major architectural rewrite. The package has been redesigned as a lightweight hosting
foundation. Protocol implementations that were previously bundled in this package have moved to
dedicated protocol packages (`Azure.AI.AgentServer.Responses`, `Azure.AI.AgentServer.Invocations`).
See the [Migration Guide](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/agentserver/Azure.AI.AgentServer.Core/MigrationGuide.md)
for upgrading from earlier beta versions.

### Breaking Changes

- **Package split**: All Responses API protocol types (models, invocation handlers, SSE streaming) have moved to `Azure.AI.AgentServer.Responses`. All Invocations protocol types have moved to `Azure.AI.AgentServer.Invocations`. This package now contains only the shared hosting foundation.
- **Dependency removed**: `Azure.AI.AgentServer.Contracts` is no longer required. The generated OpenAI Responses API models are now built into `Azure.AI.AgentServer.Responses`.
- **Dependencies removed**: `Azure.AI.Projects`, `Microsoft.Agents.AI.*`, and `ModelContextProtocol` packages are no longer dependencies of this package.
- **API redesigned**: The old `IAgentInvocation` / `AgentInvocationContext` / `CreateResponseRequest` API surface has been replaced with `AgentHostBuilder` and protocol-specific handler abstractions (`ResponseHandler` in Responses, `InvocationHandler` in Invocations).
- **Namespace changed**: Code that previously used `Azure.AI.AgentServer.Core.Responses.*` or `Azure.AI.AgentServer.Contracts.*` namespaces must switch to `Azure.AI.AgentServer.Responses`.

### Features Added

- Library-owned hosting foundation via `AgentHostBuilder` (composable builder pattern).
- OpenTelemetry integration with `Azure.Monitor.OpenTelemetry.AspNetCore` and OTLP exporter support.
- Health endpoint at `/readiness` for liveness and readiness probes.
- Multi-protocol composition via `AgentHostBuilder.RegisterProtocol()`. Protocol packages provide extension methods (e.g., `AddResponses<T>()`, `AddInvocations<T>()`) built on top of this API.
- Graceful shutdown with configurable drain period.
- Server user-agent `x-platform-server` header on every response with SDK version info.
- `ServerVersionRegistry` for protocol packages to register version identity segments.
- `AddAgentServerVersion()` and `UseAgentServerVersion()` extensions for standalone (Tier 3) setups.
- `AddAgentServerLogging()` and `UseAgentServerLogging()` extensions for standalone inbound request logging.
- `FoundryEnvironment` for Azure AI Foundry platform variable resolution.
- Distributed tracing context propagation via request ID baggage.

## Previous versions (prior to 1.0.0-beta.21)

Versions prior to `1.0.0-beta.21` used a monolithic architecture where `Azure.AI.AgentServer.Core`
bundled protocol logic and depended on `Azure.AI.AgentServer.Contracts` for generated models.
These versions are superseded by the new 3-package architecture. See the
[Migration Guide](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/agentserver/Azure.AI.AgentServer.Core/MigrationGuide.md)
for details.
