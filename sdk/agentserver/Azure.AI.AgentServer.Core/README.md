# Azure AI Agent Server Core library for .NET

Azure.AI.AgentServer.Core is a shared hosting foundation for Azure AI Agent Server packages. It provides a library-owned ASP.NET Core host with built-in OpenTelemetry, health checks, graceful shutdown, and multi-protocol composition — so you can go from `dotnet add package` to a running agent server in minutes.

[Source code][source] | [Package (NuGet)][nuget] | [Product documentation][product_doc]

## Getting started

### Install the package

Install the library for .NET with [NuGet](https://www.nuget.org/):

```dotnetcli
dotnet add package Azure.AI.AgentServer.Core --prerelease
```

### Prerequisites

- An [Azure subscription](https://azure.microsoft.com/free/dotnet/)
- [.NET 8](https://dotnet.microsoft.com/download) or later

> **Upgrading from a version prior to beta.21?** The package has been redesigned as a lightweight hosting
> foundation. Protocol logic has moved to [`Azure.AI.AgentServer.Responses`][responses] and
> [`Azure.AI.AgentServer.Invocations`][invocations]. See the [Migration Guide][migration] for details.

### Tier 1 — One-liner (recommended)

Each protocol package provides a one-line server that includes Core as a transitive dependency:

```csharp
// Responses protocol — install Azure.AI.AgentServer.Responses
ResponsesServer.Run<EchoHandler>();

// Invocations protocol — install Azure.AI.AgentServer.Invocations
InvocationsServer.Run<MathHandler>();
```

This starts a Kestrel server on the `PORT` environment variable (default 8088) with OpenTelemetry, a `/readiness` health endpoint, `x-request-id` request correlation, `x-platform-server` version header, and inbound request logging — all configured automatically.

Tier 1 supports customization via an `Action<AgentHostBuilder>` callback for registering additional services, middleware, or configuration. See the protocol-specific README for details.

### Tier 2 — Builder pattern

Use `AgentHost.CreateBuilder()` when you need to compose multiple protocols, register custom services, or customize the host:

```C# Snippet:Core_ReadMe_CreateBuilder
var builder = AgentHost.CreateBuilder();

// Register protocol endpoints (protocol packages provide extension methods).
builder.RegisterProtocol("MyProtocol", endpoints =>
{
    endpoints.MapGet("/hello", () => "Hello from the agent server!");
});

var app = builder.Build();
app.Run();
```

The builder provides all the same defaults as Tier 1 (OpenTelemetry, health endpoint, request correlation, version header, logging, and snapshot lifecycle endpoints). Access the underlying `WebApplicationBuilder` via `builder.WebApplicationBuilder` for full ASP.NET Core customization (CORS, authentication, custom middleware, etc.).

### Tier 3 — Standalone (existing apps)

If you have an existing ASP.NET Core application, call `AddAgentServerCore()` and `UseAgentServerCore()` to opt in to Core middleware, then register protocol endpoints alongside your own:

```C# Snippet:Core_ReadMe_Tier3Setup
var builder = WebApplication.CreateBuilder();
builder.Services.AddAgentServerCore();

var app = builder.Build();
app.UseAgentServerCore();
app.MapGet("/hello", () => "Hello!");
app.Run();
```

This enables request correlation (`x-request-id`), server version header (`x-platform-server`), inbound request logging, and the platform snapshot lifecycle endpoints. See the protocol-specific Tier 3 samples ([Responses][responses_tier3], [Invocations][invocations_tier3]) for complete examples including handler registration, health probes, and OpenTelemetry setup.

## Key concepts

### AgentHost

The static entry point. `AgentHost.CreateBuilder()` returns an `AgentHostBuilder` for composing protocols and configuring the server.

### AgentHostBuilder

Configures the underlying ASP.NET Core host with sensible defaults: Kestrel on the `PORT` environment variable (or 8088), OpenTelemetry traces and metrics, a `/readiness` health endpoint, and `x-platform-server` version header. Protocol packages use `RegisterProtocol()` to add their endpoints — each protocol registers its identity segment with the `ServerVersionRegistry`.

### PlatformHeaders

The `PlatformHeaders` static class defines all HTTP header name constants used across the AgentServer platform. Using these constants avoids typos and keeps header names consistent across protocol packages.

| Constant | Header | Direction | Description |
|----------|--------|-----------|-------------|
| `RequestId` | `x-request-id` | Request ↔ Response | Request correlation ID |
| `ServerVersion` | `x-platform-server` | Response | Server SDK identity |
| `SessionId` | `x-agent-session-id` | Response | Resolved session ID |
| `UserId` | `x-agent-user-id` | Request | Global per-user partition key |
| `FoundryCallId` | `x-agent-foundry-call-id` | Request | Opaque per-request call ID (protocol `2.0.0`); forwarded on outbound 1P calls |
| `ClientHeaderPrefix` | `x-client-` | Request | Pass-through client header prefix |
| `ErrorSource` | `x-platform-error-source` | Response | Error origin classification |
| `ErrorDetail` | `x-platform-error-detail` | Response | Diagnostic error context |

### Request correlation (`x-request-id`)

`RequestIdMiddleware` sets the `x-request-id` response header on every HTTP response. The value is resolved in priority order:

1. OpenTelemetry trace ID (if an `Activity` is active)
2. Incoming `x-request-id` request header (if present)
3. New GUID (fallback)

### Error source classification

All error responses (4xx/5xx) include the `x-platform-error-source` header to classify where the error originated:

| Value | Meaning | Example |
|-------|---------|---------|
| `user` | Caller's input is invalid — fix the request and retry | Bad JSON, missing field, unknown resource ID |
| `platform` | SDK or infrastructure failure — not the caller's fault | Storage unreachable, auth failure, internal timeout |
| `upstream` | Developer's handler code failed | Handler threw exception, protocol violation |

Platform errors also include `x-platform-error-detail` with diagnostic context (exception type, message, stack trace). User and upstream errors omit the detail header.

### InboundRequestLoggingMiddleware

Auto-registered middleware that logs every inbound HTTP request at the `Information` level and every 4xx/5xx response at the `Warning` level. Each log entry includes:

- HTTP method and path (query strings are deliberately excluded to avoid logging sensitive data)
- Response status code and duration in milliseconds
- Correlation headers: `x-request-id`, `x-ms-client-request-id`, and the OpenTelemetry trace ID

The middleware is added automatically when you call `UseAgentServerCore()` (Tier 1 and Tier 2 setups do this for you). Logs are emitted under the `Azure.AI.AgentServer.Core.Internal.InboundRequestLoggingMiddleware` category.

### FoundryEnvironment

Reads Azure AI Foundry platform variables (`FOUNDRY_*`, `PORT`, `SSE_KEEPALIVE_INTERVAL`) to resolve agent identity, listening port, and connection strings. Also detects `OTEL_EXPORTER_OTLP_ENDPOINT` and `APPLICATIONINSIGHTS_CONNECTION_STRING` for telemetry configuration. Useful when your agent server runs as a hosted agent in AI Foundry.

### FoundryAgentRequestContext

On container protocol `2.0.0` a single agent session can serve **multiple users**. Each request carries `x-agent-user-id` (the user — partition state by it) and an opaque `x-agent-foundry-call-id` (the per-request caller identity). Read both via `FoundryAgentRequestContext.Current`. Register `FoundryCallIdHandler` on any `HttpClient` that calls Foundry services so the call ID is echoed automatically on every outbound request — **only** the call ID is echoed (`x-agent-user-id` is never forwarded). Forwarding the call ID lets a tool server resolve which user made the request and act on their behalf.

```csharp
using Azure.AI.AgentServer.Core;

// Any HttpClient with FoundryCallIdHandler echoes the CURRENT request's
// x-agent-foundry-call-id — never bake one call's ID into static DefaultRequestHeaders.
builder.Services.AddHttpClient("foundry", c => c.BaseAddress = new Uri(projectEndpoint))
    .AddHttpMessageHandler<FoundryCallIdHandler>();

// Anywhere during the request:
string? userId = FoundryAgentRequestContext.Current.UserId;   // for the container's own per-user state
string? callId = FoundryAgentRequestContext.Current.CallId;   // per-request caller identity
```

### Telemetry

OpenTelemetry is configured automatically via the `Microsoft.OpenTelemetry` distro. The Responses and Invocations protocols use dedicated activity source names (`Azure.AI.AgentServer.Responses` and `Azure.AI.AgentServer.Invocations`) for distributed tracing. Azure Monitor export is enabled when `APPLICATIONINSIGHTS_CONNECTION_STRING` is set, and OTLP export is enabled when `OTEL_EXPORTER_OTLP_ENDPOINT` is set.

The default telemetry setup stamps every collected span and log record with the string attribute `microsoft.foundry = "True"`, including telemetry from protocol packages and underlying frameworks. Conflicting values from frameworks, log attributes, or baggage are overridden; `gen_ai.provider.name` is left unchanged. Logs receive the marker even when no activity is active.

Azure Monitor uses 100% fixed-percentage trace sampling by default. Set `OTEL_TRACES_SAMPLER` to `microsoft.rate_limited` or `microsoft.fixed_percentage` and provide its value through `OTEL_TRACES_SAMPLER_ARG` to override this default.

Azure SDK and outbound `HttpClient` dependency spans are disabled by default to reduce infrastructure noise. To opt in, use `AgentHostBuilder.ConfigureTracing(...)` and add the `Azure.*` activity source with `AddSource("Azure.*")`, outbound HTTP instrumentation with `AddHttpClientInstrumentation()`, or both.

### Health endpoint

A `/readiness` endpoint is registered by default, responding to liveness and readiness probes. It reports healthy as soon as the host finishes starting.

Add an application health check to control when the endpoint reports ready. The endpoint returns `503 Service Unavailable` while any registered check is unhealthy and `200 OK` after all checks become healthy:

```C# Snippet:Core_ReadMe_ConfigureReadiness
var builder = AgentHost.CreateBuilder();
var readiness = new TaskCompletionSource(
    TaskCreationOptions.RunContinuationsAsynchronously);

builder.ConfigureHealth(health =>
{
    health.AddCheck("application", () =>
        readiness.Task.IsCompletedSuccessfully
            ? Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy()
            : Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Unhealthy(
                "Application initialization is still in progress."));
});

var app = builder.Build();

// Complete required initialization before reporting ready.
readiness.TrySetResult();

app.Run();
```

### Snapshot lifecycle

Core always registers the private platform endpoints `POST /_agent/before-snapshot` and `POST /_agent/after-restore`, with `POST /_before_snapshot` and `POST /_after_restore` as aliases. They are no-ops by default. Implement `IAgentSnapshotLifecycle` when your process owns connections, streams, or other in-memory state that must be released before capture and rebuilt after restoration:

The snapshot lifecycle contract, including `AgentRestoreContext`, is experimental and may
change or be removed. Using it without suppressing
the `AAAS002` diagnostic is a compile error:

```C#
#pragma warning disable AAAS002
```

```C# Snippet:Core_ReadMe_SnapshotLifecycle
public sealed class DatabaseSnapshotLifecycle : IAgentSnapshotLifecycle
{
    public Task BeforeSnapshotAsync(CancellationToken cancellationToken = default)
    {
        // Close connections and release state that must not be captured.
        return Task.CompletedTask;
    }

    public Task AfterRestoreAsync(
        AgentRestoreContext context,
        CancellationToken cancellationToken = default)
    {
        // Environment overrides are already applied. Recreate clients
        // or other state that was initialized before the snapshot.
        return Task.CompletedTask;
    }
}
```

Register the implementation as a singleton:

```C# Snippet:Core_ReadMe_ConfigureSnapshotLifecycle
var builder = AgentHost.CreateBuilder();
builder.Services.AddSingleton<IAgentSnapshotLifecycle, DatabaseSnapshotLifecycle>();
```

Core serializes lifecycle calls and handles platform retries. A completed `before-snapshot` callback runs once, a repeated `restore_id` returns success without repeating work, and a new `restore_id` for the same session runs `after-restore` again. Session environment overrides are applied before `AfterRestoreAsync` is invoked. Callback implementations should still make their external side effects idempotent.

When an enabled resilient-task host starts with
`FOUNDRY_MEMORY_SNAPSHOT_ENABLED=true`, task storage and recovery workers are
deferred during capture. After restoration, Core prepares the task runtime with
the restored session environment before calling `AfterRestoreAsync`, so the
callback can submit registered tasks normally. Automatic recovery begins only
after the callback completes. The variable accepts only `true` or `false`
(case-insensitive, with surrounding whitespace); absence preserves ordinary
cold-start activation.

If snapshot-mode restoration fails, Core keeps the restored configuration in
place until accepted task workers and owned storage finish cleanup; retries are
bounded by the host shutdown timeout and continue retained cleanup safely.
Ordinary cold-mode callbacks preserve their established behavior: a callback
failure does not revert the restored environment while cold-start workers may
still be using it. File-backed replay with an implicit directory resolves the
state root after restoration; an explicitly configured directory remains fixed.

### Resilient tasks and streaming

The library provides durable **task** and resumable **streaming** primitives for long-running agents. Durable tasks are opt-in: call `SetResilientTasksEnabled()` before host startup, then register tasks with `AddResilientTask()`/`AddResilientMultiTurnTask()`. Registration alone does not initialize task storage or recovery. Run work through the typed `TaskDefinition<TInput, TOutput>` handle returned at registration and emit progress through `AgentEventStreamRegistry`. Enabled tasks survive process restarts and support multi-turn conversations and steering. Persist application checkpoints and idempotency state explicitly with `FoundryStateStore`. See the [Tasks guide][tasks_guide], [Streaming guide][streaming_guide], and [State Store guide][state_store_guide] for full walkthroughs.

### Durable state store

The state store API is experimental and may change or be removed. To use it, suppress the
`AAAS004` diagnostic; otherwise it is a compile error:

```C#
#pragma warning disable AAAS004
```

`FoundryStateStore` is a durable, server-backed store for agent state. Each store is bound to a caller-chosen name and holds items — keyed JSON values — that you read, write, and list. Use it to persist checkpoints, conversation state, or counters across requests and restarts. `FoundryStateStore.GetOrCreateAsync` fetches or creates the store in one call, and items support tags, store-level TTL, and optimistic concurrency via `If-Match`. See the [state store guide](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/agentserver/Azure.AI.AgentServer.Core/docs/StateStoreGuide.md).

## Examples

You can familiarise yourself with different APIs using [Samples](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Core/samples).

## Troubleshooting

### Common errors

- **Port already in use**: The server defaults to port 8088 (or the `PORT` environment variable). If the port is occupied, set `PORT` to another value or configure Kestrel directly via the builder.
- **No protocol registered**: If you use `AgentHost.CreateBuilder()` without calling `RegisterProtocol()` (or a protocol extension method), the server will start but will have no protocol endpoints mapped.

### Logging

The library emits OpenTelemetry traces via the `Azure.AI.AgentServer.Responses` and `Azure.AI.AgentServer.Invocations` activity sources.

**`InboundRequestLoggingMiddleware`** is registered automatically (Tier 1 and Tier 2 setups include it; for Tier 3 call `AddAgentServerCore()` and `UseAgentServerCore()`). It produces structured logs for every inbound HTTP request:

| Event | Level | Key fields |
|---|---|---|
| Request started | `Information` | method, path, `x-request-id`, `x-ms-client-request-id`, trace ID |
| 2xx/3xx completed | `Information` | method, path, status code, duration (ms), correlation headers |
| 4xx/5xx completed | `Warning` | method, path, status code, duration (ms), correlation headers |

Logs are written under the `Azure.AI.AgentServer.Core.Internal.InboundRequestLoggingMiddleware` category. Query strings are never included to avoid leaking sensitive data.

To surface these logs, configure the minimum log level in `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Azure.AI.AgentServer": "Information"
    }
  }
}
```

Enable ASP.NET Core logging in your application configuration to diagnose startup issues.

## Next steps

- [Tasks guide][tasks_guide] — Build durable, resumable one-shot and multi-turn tasks
- [Streaming guide][streaming_guide] — Emit resumable event streams to clients
- [Samples](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Core/samples) — Getting started, multi-protocol composition
- [State store guide](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/agentserver/Azure.AI.AgentServer.Core/docs/StateStoreGuide.md) — Persist agent state with `FoundryStateStore`

## Contributing

This project welcomes contributions and suggestions. Most contributions require you to agree to a Contributor License Agreement (CLA) declaring that you have the right to, and actually do, grant us the rights to use your contribution. For details, visit <https://cla.microsoft.com>.

When you submit a pull request, a CLA-bot will automatically determine whether you need to provide a CLA and decorate the PR appropriately (e.g., label, comment). Simply follow the instructions provided by the bot. You will only need to do this once across all repos using our CLA.

This project has adopted the [Microsoft Open Source Code of Conduct](https://opensource.microsoft.com/codeofconduct/). For more information see the [Code of Conduct FAQ](https://opensource.microsoft.com/codeofconduct/faq/) or contact [opencode@microsoft.com](mailto:opencode@microsoft.com) with any additional questions or comments.

<!-- LINKS -->
[source]: https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Core/src
[nuget]: https://www.nuget.org/packages/Azure.AI.AgentServer.Core
[product_doc]: https://learn.microsoft.com/azure/foundry/agents/concepts/hosted-agents
[migration]: https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/agentserver/Azure.AI.AgentServer.Core/MigrationGuide.md
[responses]: https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Responses
[invocations]: https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Invocations
[tasks_guide]: https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/agentserver/Azure.AI.AgentServer.Core/docs/tasks-guide.md
[streaming_guide]: https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/agentserver/Azure.AI.AgentServer.Core/docs/streaming-guide.md
[state_store_guide]: https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/agentserver/Azure.AI.AgentServer.Core/docs/StateStoreGuide.md
[responses_tier3]: https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/agentserver/Azure.AI.AgentServer.Responses/samples/Sample9_Tier3SelfHosting.md
[invocations_tier3]: https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/agentserver/Azure.AI.AgentServer.Invocations/samples/Sample7_Tier3SelfHosting.md
