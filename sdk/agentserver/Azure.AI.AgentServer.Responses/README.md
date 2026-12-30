# Azure AI Agent Server Responses library for .NET

Azure.AI.AgentServer.Responses is a .NET library for building ASP.NET Core servers that implement the [Azure AI Responses API][product_doc]. Add the NuGet package, extend one abstract class (`ResponseHandler`), and the library handles routing, streaming (SSE), background execution, cancellation, caching, and response lifecycle management.

[Source code][source] | [Package (NuGet)][nuget] | [REST API reference][rest_api] | [Product documentation][product_doc]

## Getting started

### Install the package

Install the library for .NET with [NuGet](https://www.nuget.org/):

```dotnetcli
dotnet add package Azure.AI.AgentServer.Responses
```

### Prerequisites

- An [Azure subscription](https://azure.microsoft.com/free/dotnet/)
- [.NET 8.0](https://dotnet.microsoft.com/download) or later
- An ASP.NET Core application

### Configure the server

The recommended way to start a Responses server is with the built-in one-line API:

```C# Snippet:Responses_ReadMe_ConfigureServer_Tier1
ResponsesServer.Run<EchoHandler>();
```

This starts a Kestrel server with OpenTelemetry, health checks, server version header, inbound request logging, and your handler mapped to the Responses API endpoints. The `Azure.AI.AgentServer.Core` package is included as a transitive dependency.

In a hosted Foundry environment, the one-line and `AgentHostBuilder` APIs bind the Foundry
credential, project endpoint, and response options from the `ResponsesServer` configuration
section. Response storage and resilient-task storage use that same bound identity and endpoint.

No configuration is required in a hosted container. When the section has no `Endpoint`, the
platform's `FOUNDRY_PROJECT_ENDPOINT` is used. When it has no `Credential` section, a
`DefaultAzureCredential` limited by default to the production credentials (environment, workload
identity and managed identity) is used. To select the identity explicitly, set
`ResponsesServer__Credential__CredentialSource` (for example `ManagedIdentityCredential`), or set
`AZURE_TOKEN_CREDENTIALS` to override the fallback chain. A `Credential` section that does not
resolve still fails startup instead of falling back.

Durable task execution is opt-in. Setting either `ResponsesServerOptions.IsResilientBackgroundEnabled`
or `IsSteeringEnabled` to `true` enables the Core task runtime automatically.
Steering without resilience still uses durable tasks but marks interrupted background
responses failed rather than re-invoking their handlers. With both options off, stored
responses run in-process even when another protocol calls `SetResilientTasksEnabled()`.

Alternatively, use `AgentHost.CreateBuilder()` for more control over service registration and middleware:

```C# Snippet:Responses_ReadMe_ConfigureServer_Manual
var builder = AgentHost.CreateBuilder();
builder.AddResponses<EchoHandler>();
builder.Build().Run();
```

## Key concepts

### ResponseHandler

The core abstraction you implement. The library calls `CreateAsync` for each incoming request and delivers the returned `IAsyncEnumerable<StreamingResponseUpdate>` to clients via SSE.

**`TextResponse` — recommended for text-only responses:**

```C# Snippet:Responses_ReadMe_EchoHandler
public class EchoHandler : ResponseHandler
{
    public override IAsyncEnumerable<StreamingResponseUpdate> CreateAsync(
        CreateResponseOptions request,
        ResponseContext context,
        CancellationToken cancellationToken)
    {
        return new TextResponse(context, request,
            createText: async ct =>
            {
                var input = await context.GetInputTextAsync(cancellationToken: ct);
                return $"Echo: {input}";
            });
    }
}
```

**`ResponseEventStream` convenience generators — recommended for multi-output scenarios:**

When `TextResponse` is too simple but the full builder API is more than you need, use the convenience generators on `ResponseEventStream`. They handle all inner events (`output_item.added`, content deltas, `output_item.done`) automatically:

```C# Snippet:Responses_ReadMe_EchoHandler_Convenience
public class EchoHandlerConvenience : ResponseHandler
{
    public override async IAsyncEnumerable<StreamingResponseUpdate> CreateAsync(
        CreateResponseOptions request,
        ResponseContext context,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var stream = new ResponseEventStream(context, request);

        yield return stream.EmitCreated();
        yield return stream.EmitInProgress();

        // One call emits all text output events automatically.
        var input = await context.GetInputTextAsync(cancellationToken: cancellationToken);
        foreach (var evt in stream.EmitOutputItemMessage($"Echo: {input}"))
            yield return evt;

        yield return stream.EmitCompleted();
    }
}
```

Available convenience generators (commonly used):

| Method | Description |
|--------|-------------|
| `EmitOutputItemMessage(string)` | Emits a complete text message output item |
| `EmitOutputItemMessage(string, IEnumerable<ResponseMessageAnnotation>)` | Emits a text message with file annotations |
| `EmitOutputItemMessage(IAsyncEnumerable<string>, CancellationToken)` | Streams tokens as `response.output_text.delta` events |
| `EmitOutputItemFunctionCall(callId, name, arguments)` | Emits a complete function call output item |
| `EmitOutputItemFunctionCallOutput(callId, output)` | Emits a function call output (no deltas) |
| `EmitOutputItemReasoningItem(...)` | Emits a reasoning output item |
| `EmitOutputItemImageGenerationCall(resultBase64)` | Emits an image generation result with status transitions |
| `EmitOutputItemStructuredOutputs(output)` | Emits an arbitrary structured JSON output item |

Additional convenience generators are available for computer calls, local shell calls, function shell calls, apply-patch calls, custom tool call outputs, MCP approval requests/responses, and compaction. Each follows the same pattern — accepts domain parameters and yields the complete `output_item.added` → `output_item.done` event pair.

See [Sample 3 — Full control ResponseStream](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Responses/samples/Sample3_FullControlResponseStream.md) and [Sample 4 — Function calling](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Responses/samples/Sample4_FunctionCalling.md) for more examples.

**`ResponseEventStream` — full builder control:**

Use the full builder API only when you need fine-grained control over individual delta/done events within a content part, or to set custom properties on output items:

```C# Snippet:Responses_ReadMe_EchoHandler_FullControl
public class EchoHandlerFullControl : ResponseHandler
{
    public override async IAsyncEnumerable<StreamingResponseUpdate> CreateAsync(
        CreateResponseOptions request,
        ResponseContext context,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await Task.CompletedTask;
        var stream = new ResponseEventStream(context, request);
        yield return stream.EmitCreated();
        yield return stream.EmitInProgress();

        var message = stream.AddOutputItemMessage();
        yield return message.EmitAdded();

        var text = message.AddTextContent();
        yield return text.EmitAdded();
        yield return text.EmitDelta("Hello, world!");
        yield return text.EmitTextDone("Hello, world!");

        yield return text.EmitDone();
        yield return message.EmitDone();
        yield return stream.EmitCompleted();
    }
}
```

### ResponseContext

Injected into every `CreateAsync` call, `ResponseContext` provides access to the client's input, conversation history, and request metadata:

- **`GetInputItemsAsync(resolveReferences, cancellationToken)`** — returns the resolved input items from the request. Item references are resolved to their content by default; pass `resolveReferences: false` to receive them as-is. Computed once and cached.
- **`GetInputTextAsync(resolveReferences, cancellationToken)`** — shorthand that resolves input items and concatenates all text content from `MessageResponseItem` entries.
- **`GetHistoryAsync(cancellationToken)`** — returns output items from previous responses in the conversation chain (oldest-first). Uses `previous_response_id` to walk the conversation and resolves items via the provider. Limit controlled by `ResponsesServerOptions.DefaultFetchHistoryCount` (default: `-1`, unlimited). Positive values retain only the newest items.
- **`ResponseId`** — the unique ID for this response, used to construct child item IDs.
- **`ClientHeaders`** — forwarded HTTP headers from the original client request.
- **`QueryParameters`** — query parameters from the original request.
- **`RawBody`** — the raw request body as `BinaryData` for advanced scenarios.
- **`Isolation`** — isolation context (tenant/session) extracted from request headers.

For collections of `ResponseItem` objects, the `GetInputText()` extension method (on `IEnumerable<ResponseItem>`) extracts and joins text content without needing a `ResponseContext`.

See the [handler implementation guide](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/agentserver/Azure.AI.AgentServer.Responses/docs/handler-implementation-guide.md#responsecontext) for the full `ResponseContext` API reference.

### ResponseEventStream

Manages `sequenceNumber`, `outputIndex`, `contentIndex`, and `itemId` tracking internally. Each `yield return` maps 1:1 to an SSE event with zero bookkeeping.

### Streaming & Background Modes

- **Streaming mode**: Enabled when the `stream` parameter is `true` (defaults to `false`); SSE events are delivered in real-time to the connected client.
- **Background mode**: The handler runs to completion without a connected SSE client; events are buffered and available for replay via `GET /responses/{id}`. Requires `background=true` and `store=true`.

### Response Lifecycle

The library orchestrates the complete response lifecycle: `created` → `in_progress` → `completed` (or `failed` / `cancelled`). Cancellation, error handling, and terminal event guarantees are all managed automatically.

For detailed handler implementation guidance, see [docs/handler-implementation-guide.md](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/agentserver/Azure.AI.AgentServer.Responses/docs/handler-implementation-guide.md).

### Input validation

The library eagerly validates `previous_response_id` and `conversation.id` before starting handler execution:

- **Format validation** — IDs that don't match the expected format return `400 Bad Request` with `param` identifying the invalid field.
- **Existence check** — `previous_response_id` values that pass format validation but reference a nonexistent response return `404 Not Found` with a structured error containing `code` and `param`.

This means handlers can rely on `ResponseContext.GetInputItemsAsync()` and `GetHistoryAsync()` returning valid data — invalid references are caught before `CreateAsync` is called.

### Structured error responses

All error responses follow the same JSON structure:

```json
{
  "error": {
    "code": "invalid_request_error",
    "message": "The response 'resp_abc123' was not found.",
    "param": "previous_response_id",
    "type": "invalid_request_error"
  }
}
```

Exception types carry structured fields that map to the error body:

| Exception | HTTP status | `error.code` | `error.param` |
|-----------|-------------|--------------|----------------|
| `PayloadValidationException` | 400 | `invalid_request_error` | Per-field errors |
| `BadRequestException` | 400 | Caller-provided or `invalid_request_error` | Caller-provided |
| `ResourceNotFoundException` | 404 | Caller-provided or `not_found` | Caller-provided |
| `ResponsesApiException` | 500 | Upstream code or `server_error` | — |

### Request correlation

Every response includes an `x-request-id` header (set by Core's `RequestIdMiddleware`). Error responses also embed the same value in `error.additionalInfo.request_id`, so clients can correlate errors to specific requests even when headers are stripped by intermediaries.

### Error source classification

All error responses (4xx/5xx) include the `x-platform-error-source` header classifying the error origin as `user`, `platform`, or `upstream`. See the [Core README](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Core#error-source-classification) for the full classification table.

### Platform context headers and session ID

When the platform injects `x-agent-user-id` and `x-agent-foundry-call-id` request headers, the library reads them into the platform context and forwards the per-request call ID to the storage provider so that responses resolve the correct caller context server-side. The resolved session ID is returned on every response via the `x-agent-session-id` header.

Handlers can access the platform context through `ResponseContext.PlatformContext` for custom partitioning logic.

### Persistence resilience

When storage operations fail (e.g., Foundry storage is unreachable), responses complete gracefully instead of crashing:

- The response reaches a terminal state with `status: "failed"` and `error.code: "storage_error"`.
- For streaming responses, the terminal SSE event is replaced with `response.failed` carrying `error_code="storage_error"`.
- For synchronous responses, the error is returned as an HTTP 500 with the storage error details.

This ensures clients always receive a definitive terminal state rather than hanging indefinitely.

### Thread safety

All service instances registered via `AddResponsesServer()` are thread-safe. Handler instances are scoped per-request.

### agent_session_id derivation

The library automatically derives a stable `agent_session_id` for every request so that all responses within the same conversation are grouped under the same session:

1. **Explicit value** — if the request payload or the `FOUNDRY_SESSION_ID` environment variable already contains a session ID, it is used as-is.
2. **Deterministic derivation** — when a `conversation_id` or `previous_response_id` is present, the session ID is computed by SHA-256-hashing the UTF-8 string `{agent_name}:{agent_version}:{partition_hint}` (no surrounding quotes; colons are the literal separators) and taking the first 63 lowercase hex characters (one less than the full 64-char SHA-256 digest, matching the cross-language contract). The partition hint is extracted from the conversation/response ID when it is a valid platform-format ID, or used verbatim otherwise.
3. **Random fallback** — when no conversational context is available (one-shot request), a random 63-character lowercase hex string is generated for that response.

This derivation is deterministic across all SDK languages: any language given the same `agent_name`, `agent_version`, and `partition_hint` will produce the same session ID.

## Examples

You can familiarize yourself with different APIs using [Samples](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Responses/samples).

### Multi-user session (per-request call ID)

On container protocol `2.0.0` a single agent session can serve **multiple users**. Forwarding the per-request `x-agent-foundry-call-id` on outbound toolbox calls lets the tool server resolve *which* user made this request and act on their behalf — so user A's and user B's requests to the same session each get a user-scoped result. (`x-agent-user-id` is never forwarded; the tool resolves the user from the call ID server-side. Use `context.PlatformContext.UserIdKey` only for the container's own per-user state.)

Register `FoundryCallIdHandler` on the Foundry `HttpClient` so the current request's call ID is echoed on every outbound call:

```C# Snippet:Responses_ReadMe_MultiUser_Startup
builder.Services.AddAgentServerCore();

// Any HttpClient with FoundryCallIdHandler echoes the CURRENT request's
// x-agent-foundry-call-id — never bake one call's ID into static headers.
builder.Services.AddHttpClient("foundry", c => c.BaseAddress = new Uri(projectEndpoint))
    .AddHttpMessageHandler<FoundryCallIdHandler>();
```

```C# Snippet:Responses_ReadMe_MultiUser
// One agent session can serve many users. Forwarding the per-request call ID on the
// outbound toolbox call lets the tool server resolve which user made this request and
// act on their behalf. x-agent-user-id is never forwarded; use
// context.PlatformContext.UserIdKey only for the container's own per-user state.
public class MultiUserHandler : ResponseHandler
{
    private readonly IHttpClientFactory _httpClientFactory;

    public MultiUserHandler(IHttpClientFactory httpClientFactory) =>
        _httpClientFactory = httpClientFactory;

    public override IAsyncEnumerable<StreamingResponseUpdate> CreateAsync(
        CreateResponseOptions request,
        ResponseContext context,
        CancellationToken cancellationToken)
    {
        return new TextResponse(context, request,
            createText: async ct =>
            {
                var query = await context.GetInputTextAsync(cancellationToken: ct);

                // The "foundry" client is registered with FoundryCallIdHandler, so this
                // request's x-agent-foundry-call-id rides the toolbox tools/call.
                var foundry = _httpClientFactory.CreateClient("foundry");
                using var resp = await foundry.PostAsJsonAsync(
                    "/toolboxes/github/mcp",
                    new
                    {
                        jsonrpc = "2.0",
                        method = "tools/call",
                        @params = new { name = "list_my_assigned_issues", arguments = new { filter = query } },
                    },
                    ct);

                // The toolbox resolved the caller from the call ID and returned THIS user's issues.
                return await resp.Content.ReadAsStringAsync(ct);
            });
    }
}
```

## Troubleshooting

### Local response storage and upgrades

The built-in local response providers partition response envelopes, items, history, and
conversation indexes by `PlatformContext.UserIdKey`. Requests without a user ID use a
separate anonymous partition; a named user (including one named `anonymous`) does not
share that partition. The per-request call ID does not change the storage partition.
User IDs must come from the trusted hosting boundary; this partitioning is not a
replacement for authentication.

File-backed response state is stored under
`{AGENTSERVER_STATE_ROOT}/responses/partitions-v1` (default root: `~/.agentserver`).
Named-user directory names and record filenames use deterministic hashes, not raw IDs.
New partitioned state survives restarts.

**Upgrade compatibility:** the provider starts with a new namespace. Previously persisted
global responses, items, and history are not visible after upgrade, even to anonymous
requests or crash recovery. The old files remain untouched. There is no automatic copying,
deletion, ownership inference, or legacy read fallback. To restore old data, operators must
perform an explicit migration with independently verified ownership; no migration tool is
included. Back up legacy state before any operator-controlled migration.

This describes the local response store, not isolation of every process-wide service.

### Common errors

- **400 Bad Request**: The request body failed validation. Check that optional fields such as `model` (when provided) are valid and that `input` items are well-formed.
- **404 Not Found**: The response ID does not exist or has expired past the configured TTL.
- **400 Bad Request** (cancel): The response was not created with `background=true`, or it has already reached a terminal state.
- **404 Not Found** (cancel): The response was created with `store=false`, or a non-background response is still in-flight and not findable.

### Logging

The library emits OpenTelemetry traces via the `Azure.AI.AgentServer.Responses` activity source.

**Handler-level structured logs** are produced by every Responses API endpoint at the `Information` level:

| Endpoint | Key logged fields |
|---|---|
| `POST /responses` | `ResponseId`, `IsStreaming`, `IsBackground`, `Store`, `Model`, `ConversationId`, `PreviousResponseId`, isolation key presence |
| `GET /responses/{id}` | `ResponseId`, isolation key presence (SSE-replay and polling paths) |
| `POST /responses/{id}/cancel` | `ResponseId`, isolation key presence; completion logs `Status` |
| `DELETE /responses/{id}` | `ResponseId`, isolation key presence |
| `GET /responses/{id}/input_items` | `ResponseId`, isolation key presence |

Logs are emitted under the `Azure.AI.AgentServer.Responses.Internal.ResponseEndpointHandler` category.

**`FoundryStorageLoggingPolicy`** logs every outbound call to the Foundry storage back-end (reading/writing stored responses) with method, masked URL (scheme, host, and project path are redacted; only `/storage/…` and `api-version` are preserved), status code, duration, and correlation headers (`x-ms-client-request-id`, `traceparent`, `x-request-id`, `apim-request-id`). Successful calls log at `Information`; failed calls log at `Warning`. Logs appear under the `Azure.AI.AgentServer.Responses.Internal.FoundryStorageLoggingPolicy` category.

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

## Next steps

- [Samples](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Responses/samples) — Getting started, function calling, conversation history, multi-output
- [Handler implementation guide](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/agentserver/Azure.AI.AgentServer.Responses/docs/handler-implementation-guide.md) — Detailed reference for building handlers


## Contributing

This project welcomes contributions and suggestions. Most contributions require you to agree to a Contributor License Agreement (CLA) declaring that you have the right to, and actually do, grant us the rights to use your contribution. For details, visit <https://cla.microsoft.com>.

When you submit a pull request, a CLA-bot will automatically determine whether you need to provide a CLA and decorate the PR appropriately (e.g., label, comment). Simply follow the instructions provided by the bot. You will only need to do this once across all repos using our CLA.

This project has adopted the [Microsoft Open Source Code of Conduct](https://opensource.microsoft.com/codeofconduct/). For more information see the [Code of Conduct FAQ](https://opensource.microsoft.com/codeofconduct/faq/) or contact [opencode@microsoft.com](mailto:opencode@microsoft.com) with any additional questions or comments.

<!-- LINKS -->
[source]: https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Responses/src
[nuget]: https://www.nuget.org/packages/Azure.AI.AgentServer.Responses
[rest_api]: https://learn.microsoft.com/azure/foundry/reference/foundry-project#responses-94
[product_doc]: https://learn.microsoft.com/azure/foundry/agents/concepts/hosted-agents
