# Release History

## 1.0.0 (2026-12-07)

### Breaking Changes

- Updated the `Azure.AI.AgentServer.Core` dependency to `1.0.0`. See its [1.0.0 breaking changes](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/agentserver/Azure.AI.AgentServer.Core/CHANGELOG.md#100-2026-11-24).
- Removed the empty `InvocationsServerOptions` class and the optional `configure` parameter from `AddInvocationsServer`, `AddInvocations`, and `AddVoice`. Call these methods without arguments.
- Renamed the experimental Voice Boolean properties `VoiceSessionRejectedMessage.Retriable` to `IsRetriable` and `VoiceSessionStartEvent.Reconnect` to `IsReconnect`, along with their constructor parameters.
- Changed the experimental Voice millisecond `int` properties to `TimeSpan`: `VoiceResponseTimeouts.FirstOutputMs`, `IdleMs`, and `MaxDurationMs` are now `FirstOutputTimeout`, `IdleTimeout`, and `MaxDuration`; `VoiceSessionStartEvent.NoInputTimeoutMs` is now `NoInputTimeout`; and `VoiceResponseCreatedMessage.AdmissionTimeoutMs` is now `AdmissionTimeout`. Wire values remain whole milliseconds.
- Voice `agentserver.connection` spans are no longer sent to the Agent365 exporter. `Microsoft.OpenTelemetry` 1.0.4 exports only GenAI spans (spans with a supported `gen_ai.operation.name`) to Agent365. Per-turn voice spans (`invoke_agent`) are still exported to Agent365, and Azure Monitor and OTLP exports are unchanged. This matches the Python `azure-ai-agentserver-invocations` package.

### Bugs Fixed

- Malformed original-subject metadata now returns a platform `400` response even when the host does not install Core middleware.

### Other Changes

- Updated the `Microsoft.OpenTelemetry` dependency from `1.0.0-beta.1` to `1.0.4`. This fixes the `MissingMethodException` that hosted agents hit at startup when Agent365 export is enabled.
- Updated the OpenAI dependency used by tests and samples to 2.15.0.

## 1.0.0-beta.8 (2026-10-28)

### Features Added

- Added `VoiceInputDataPart`, ordered `VoiceUserMessageEvent.ContentParts`, and `VoiceResponseOutputDataDoneMessage` for application data in Bridge protocol `1.0`. The existing text-only `Content` projection and explicit silent completion remain available.
- Added a standalone `/voice_conversation_engine` WebSocket route for typed Voice
  handlers registered with `AddVoice<THandler>()`. It reuses the existing Bridge
  Protocol 1.0 relay alongside `/invocations_ws`, without new registration options
  or changes to generic Invocations handlers.
- Aligned the experimental Voice caller-interruption contract with `user.barge_in`, `VoiceUserBargeInEvent`, and `OnUserBargeInAsync`, preserving playback snapshots and application-owned cancellation/history. Voice Live senders must use the same event contract. Generic raw WebSocket handlers are unchanged.

### Other Changes

- Updated resilient task samples to call `SetResilientTasksEnabled()` explicitly; task
  registration alone no longer activates storage or recovery.
- Updated the resilient research sample to use constructor-injected task handlers and
  task-bound producer/consumer streams, while retaining registry lookup for later GET
  replay by invocation id.

## 1.0.0-beta.7 (2026-09-03)

### Features Added

- Added application-owned target-turn tracing for Voice handlers.
  `VoiceSession.StartTurn` creates a mockable `VoiceTurnTrace` parented to the
  physical Voice connection; applications activate it around model/tool work and
  complete it once with an immutable, content-free `VoiceTurnResult`. The relay
  does not infer target outcomes from sent messages or connection termination.
- Added the experimental typed Voice Live Bridge Protocol 1.0 relay. `VoiceHandler` dispatches
  immutable inbound events, `VoiceSession.SendAsync` serializes explicit outbound
  messages, and `AddVoice<THandler>()` / `VoiceServer.Run<THandler>()` reuse the
  existing `/invocations_ws` transport without owning application lifecycle state.
  Consumers acknowledge this preview surface with the `AAAS001` diagnostic.

## 1.0.0-beta.6 (2026-08-12)

### Features Added

- AsyncAPI discovery endpoints — `InvocationHandler` now exposes two new
  virtual methods, `GetAsyncApiJsonAsync` and `GetAsyncApiYamlAsync`, served
  at `GET /invocations/docs/asyncapi.json` and `GET /invocations/docs/asyncapi.yaml`
  respectively. Both default to `404`; override either or both to publish the
  AsyncAPI companion to the existing `openapi.json` endpoint for
  streaming/bidirectional surfaces (e.g. the `invocations_ws` WebSocket protocol)
  that OpenAPI cannot express. The path extension is authoritative for the
  returned content type — no `Accept` negotiation and no format conversion.

### Other Changes

- Updated the resilient research and multi-turn samples to use `FoundryStateStore`
  directly for application state with session-scoped store names and invocation tags,
  without user isolation or per-item call IDs.

## 1.0.0-beta.5 (2026-06-28)

### Features Added
- Container protocol version `2.0.0` support: reads `x-agent-user-id` and `x-agent-foundry-call-id` from inbound requests and exposes them via `InvocationContext.PlatformContext`.

### Breaking Changes
- `InvocationContext.Isolation` is now `InvocationContext.PlatformContext` (type `PlatformContext` with `UserIdKey` / `CallId`), replacing the `IsolationContext` user/chat isolation keys.

## 1.0.0-beta.4 (2026-05-21)

### Features Added

- Replaced `invoke_agent` SERVER span with baggage-only propagation. W3C trace context propagation is now handled automatically by ASP.NET Core, so handler spans are parented directly under the caller's span.
- Invocation and session IDs are propagated as Activity baggage for downstream correlation.
- Unhandled exceptions now include the `x-platform-error-source` header classifying error
  origin as `user` (invalid request), `platform` (SDK/infrastructure failure), or `upstream`
  (developer handler failure) per container-image-spec §8. Platform errors include
  `x-platform-error-detail` with diagnostic context.
- WebSocket protocol support — new public abstract `InvocationWebSocketHandler`
  base class (derived from `InvocationHandler`) declares abstract
  `HandleWebSocketAsync(WebSocket, InvocationContext, CancellationToken)`
  and defaults the inherited `HandleAsync` to HTTP `404 Not Found`. A
  WebSocket-only agent therefore implements only `HandleWebSocketAsync`;
  multi-protocol agents override both methods. Handlers that derive from
  plain `InvocationHandler` continue to short-circuit `/invocations_ws`
  to HTTP `404 Not Found`. The SDK accepts the upgrade
  (`AcceptWebSocketAsync`), maps clean handler returns to RFC 6455 close
  code `1000` (`NormalClosure`) and uncaught handler exceptions to `1011`
  (`InternalServerError`), and preserves handler-initiated close codes
  unchanged.
- WebSocket Ping/Pong keep-alive — disabled by default; enable via the
  `WS_KEEPALIVE_INTERVAL` environment variable (see
  `Azure.AI.AgentServer.Core` 1.0.0-beta.24), which is wired through to
  Kestrel's `WebSocketOptions.KeepAliveInterval`.
- WebSocket telemetry — structured close-event log line carrying
  `azure.ai.agentserver.invocations_ws.session_id`,
  `azure.ai.agentserver.invocations_ws.close_code`, and
  `azure.ai.agentserver.invocations_ws.duration_ms`.

## 1.0.0-beta.3 (2026-04-22)

### Features Added

- All endpoints now return the `x-request-id` response header for request correlation (via Core
  `RequestIdMiddleware`). Value is resolved from OTEL trace ID → incoming `x-request-id` header → GUID.

### Other Changes

- Migrated header name constants to use `PlatformHeaders` from Core package instead of
  local `private const` declarations.

## 1.0.0-beta.2 (2026-04-17)

### Features Added

- Added `x-agent-session-id` response header on GET, Cancel, and OpenAPI endpoints. The POST
  endpoint already set the header; all Invocations protocol endpoints now include it per spec §8.
- Added isolation key presence logging (`HasUserIsolationKey`, `HasChatIsolationKey`) to all
  endpoint handler logs (POST, GET, Cancel). Key values are never logged.
- Added startup configuration logging: protocol registration is logged at `Information` level
  when the host starts.

- Added inbound request logging for Tier 1 and Tier 2 setups (via `InvocationsServer.Run()` or
  `AgentHost.CreateBuilder()`). All incoming HTTP requests are logged with method, path, status
  code, duration, and correlation headers (`x-request-id`, `x-ms-client-request-id`).

### Breaking Changes

- Made `InvocationsActivitySource` internal. The activity source is managed by
  the framework; handlers do not need to create tracing activities directly.

### Other Changes

- Updated dependency on `Azure.AI.AgentServer.Core` to 1.0.0-beta.22, which adds outbound
  `HttpClient` instrumentation for distributed trace correlation.

## 1.0.0-beta.1 (2026-04-14)

### Features Added

- Initial release of the Azure.AI.AgentServer.Invocations library.
- `InvocationHandler` abstract class for implementing invocation protocol endpoints.
- `InvocationContext` providing request metadata and session information to handlers.
- Automatic session ID resolution from query parameters and environment variables for multi-turn invocation tracking.
- Automatic forwarding of `x-client-*` request headers to handlers.
- Invocation lifecycle operations: `HandleAsync`, `GetAsync`, `CancelAsync`, `GetOpenApiAsync`.
- `InvocationsActivitySource` for OpenTelemetry distributed tracing integration.
- ASP.NET Core hosting integration via `AddInvocations<THandler>()` builder extension.
- Protocol identity registration with `ServerVersionRegistry` during route mapping.
