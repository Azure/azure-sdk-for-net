# Azure AI Agent Server Invocations library for .NET

Azure.AI.AgentServer.Invocations is a .NET library for building ASP.NET Core servers that implement the Azure AI Invocations protocol. Subclass `InvocationHandler`, register it with the hosting builder, and the library handles routing, session resolution, client header forwarding, and invocation lifecycle management.

[Source code][source] | [Package (NuGet)][nuget] | [Product documentation][product_doc]

## Getting started

### Install the package

Install the library for .NET with [NuGet](https://www.nuget.org/):

```dotnetcli
dotnet add package Azure.AI.AgentServer.Invocations
```

### Prerequisites

- An [Azure subscription](https://azure.microsoft.com/free/dotnet/)
- [.NET 8](https://dotnet.microsoft.com/download) or later
- The `Azure.AI.AgentServer.Core` package (installed automatically as a dependency)

### Configure the server

The fastest way to get running:

```C# Snippet:Invocations_ReadMe_Tier1
InvocationsServer.Run<EchoHandler>();
```

Where `EchoHandler` implements the Invocations protocol:

```C# Snippet:Invocations_ReadMe_EchoHandler
public class EchoHandler : InvocationHandler
{
    public override async Task HandleAsync(
        HttpRequest request, HttpResponse response,
        InvocationContext context, CancellationToken cancellationToken)
    {
        var input = await new StreamReader(request.Body).ReadToEndAsync(cancellationToken);
        await response.WriteAsync($"You said: {input}", cancellationToken);
    }
}
```

Alternatively, use `AgentHost.CreateBuilder()` for more control over service registration and middleware:

```C# Snippet:Invocations_ReadMe_ManualSetup
var builder = AgentHost.CreateBuilder();
builder.AddInvocations<EchoHandler>();
builder.Build().Run();
```

For more control over the host (adding services, configuring middleware, composing multiple protocols), see [Customizing the host](#customizing-the-host) below.

## Key concepts

### InvocationHandler

The abstract base class you subclass for HTTP-only handlers. Only `HandleAsync` is abstract — the remaining operations (`GetAsync`, `CancelAsync`, `GetOpenApiAsync`, `GetAsyncApiJsonAsync`, `GetAsyncApiYamlAsync`) return 404 by default and can be overridden as needed.

### InvocationWebSocketHandler

Derives from `InvocationHandler` and adds the abstract `HandleWebSocketAsync` method for the `/invocations_ws` endpoint. The inherited `HandleAsync` returns 404 by default, so a WebSocket-only handler does not need to implement `HandleAsync` — multi-protocol handlers override both. See the [WebSocket protocol section](#websocket-protocol-invocations_ws) below.

### InvocationContext

Provides request metadata to the handler. All properties are read-only and resolved before `HandleAsync` is called.

| Property | Type | Description |
|----------|------|-------------|
| `InvocationId` | `string` | Unique identifier for this invocation. Passed as the first argument to `GetAsync` and `CancelAsync`. Use as a key when storing per-invocation state. |
| `SessionId` | `string` | Resolved multi-turn session identifier. For `POST /invocations`, resolved from the `agent_session_id` query parameter, `FOUNDRY_AGENT_SESSION_ID` env var, or a generated UUID — in that order. For `GET` and `Cancel`, the query parameter is not used; the value comes from the env var or a generated UUID. Telemetry (spans, logs, and baggage) independently prefers a valid `x-agent-session-id` request header and then incoming `azure.ai.agentserver.session_id` baggage without changing `InvocationContext.SessionId` or the response header. |
| `ClientHeaders` | `IReadOnlyDictionary<string, string>` | Forwarded `x-client-*` headers from the original request — useful for propagating tracing context and client metadata. |
| `QueryParameters` | `IReadOnlyDictionary<string, StringValues>` | All query parameters from the incoming request. Per the invocation protocol spec, all query parameters are forwarded unchanged. |
| `PlatformContext` | `PlatformContext` | Platform context extracted from the `x-agent-user-id` and `x-agent-foundry-call-id` headers. Useful for multi-tenant scenarios where per-user data must be partitioned and the per-request call ID forwarded to 1P services. `PlatformContext.Empty` indicates no platform headers were present. |

### Customizing the host

When you need to add services, configure middleware, or compose multiple protocols on a single host, see the hosting tier samples:
- [Tier 1 hosting customization](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Invocations/samples/Sample5_Tier1HostingCustomize.md)
- [Tier 2 builder](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Invocations/samples/Sample6_Tier2HostingBuilder.md)
- [Tier 3 self-hosting](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Invocations/samples/Sample7_Tier3SelfHosting.md)

`InvocationsServerOptions` can be configured via the `AddInvocationsServer(options => { ... })` delegate on any tier. See the [Tier 3 self-hosting](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Invocations/samples/Sample7_Tier3SelfHosting.md) sample for a complete example.

### Handler lifetime

Handlers registered via `AddInvocations<THandler>()` or `InvocationsServer.Run<THandler>()` are resolved per request by default (scoped lifetime). Instance fields on your `InvocationHandler` subclass will not persist across requests. Store long-lived state in separate services or storage keyed by `InvocationContext.SessionId` or `InvocationContext.InvocationId`, or register a singleton handler explicitly if you require a single shared instance.

### Serving discovery specs (OpenAPI / AsyncAPI)

The Invocations host exposes three optional discovery endpoints for machine-readable agent contracts. Override the corresponding methods on your `InvocationHandler`; each returns `404` by default.

| Method | Endpoint | Response media type |
|---|---|---|
| `GetOpenApiAsync` | `GET /invocations/docs/openapi.json` | `application/json` |
| `GetAsyncApiJsonAsync` | `GET /invocations/docs/asyncapi.json` | `application/json` |
| `GetAsyncApiYamlAsync` | `GET /invocations/docs/asyncapi.yaml` | `application/yaml` |

AsyncAPI is the companion to OpenAPI for event-driven / streaming surfaces (e.g. the `invocations_ws` WebSocket protocol) that OpenAPI cannot express. The path extension is authoritative for the returned content type — there is no `Accept` negotiation and no format conversion between the JSON and YAML representations. Override `GetAsyncApiJsonAsync` and `GetAsyncApiYamlAsync` independently; publishing both is recommended for tooling compatibility.

```C#
public override async Task GetAsyncApiJsonAsync(
    HttpRequest request, HttpResponse response, CancellationToken cancellationToken)
{
    response.StatusCode = 200;
    response.ContentType = "application/json";
    await response.WriteAsync(_asyncApiJson, cancellationToken);
}
```

### WebSocket protocol (`invocations_ws`)

The same host that serves `POST /invocations` also exposes a WebSocket transport at `/invocations_ws`. Container authors do not install or import a second package — derive from `InvocationWebSocketHandler` and override `HandleWebSocketAsync`. The inherited `HandleAsync` returns 404 by default, so a WebSocket-only agent has no boilerplate; override `HandleAsync` too when you want HTTP and WebSocket on the same handler.

```C# Snippet:Invocations_ReadMe_WebSocketHandler
public class WebSocketEchoHandler : InvocationWebSocketHandler
{
    public override async Task HandleWebSocketAsync(
        WebSocket webSocket, InvocationContext context, CancellationToken cancellationToken)
    {
        var buffer = new byte[4096];
        while (webSocket.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
        {
            var received = await webSocket.ReceiveAsync(buffer, cancellationToken);
            if (received.MessageType == WebSocketMessageType.Close)
            {
                break;
            }
            await webSocket.SendAsync(
                new ArraySegment<byte>(buffer, 0, received.Count),
                received.MessageType,
                received.EndOfMessage,
                cancellationToken);
        }
    }
}
```

What the SDK does for you when the registered handler derives from `InvocationWebSocketHandler`:

- Registers the `/invocations_ws` route on the same host as `/invocations` and `/readiness`.
- Calls `AcceptWebSocketAsync` before invoking your handler.
- Sends an RFC 6455 protocol-level Ping frame (opcode `0x9`) every `WS_KEEPALIVE_INTERVAL` seconds when the env var is set — Kestrel does this for us via `WebSocketOptions.KeepAliveInterval`, so the connection stays alive across upstream proxy / load-balancer idle timeouts without any extra application traffic. Disabled by default.
- Closes the connection cleanly on handler return (close code `1000` — `NormalClosure`) or maps an uncaught handler exception to close code `1011` (`InternalServerError`). Handler-initiated close codes are preserved unchanged.
- Emits a structured close-event log line carrying `session_id` (using the platform telemetry session when present — valid `x-agent-session-id` header, then incoming `azure.ai.agentserver.session_id` baggage — otherwise the resolved session ID), `close_code`, and `duration_ms`. Raw WebSocket handlers use the ASP.NET Core request span. The typed Voice relay replaces that generic request telemetry with a semantic `agentserver.connection` span created from the inbound W3C context.
- When the registered handler is a plain `InvocationHandler` (not an `InvocationWebSocketHandler`), an upgrade attempt receives HTTP `404 Not Found` — the WS endpoint short-circuits with "endpoint not registered" semantics so a missing handler fails fast instead of accepting and immediately closing.

The handler-visible `InvocationContext.SessionId` and `x-agent-session-id` upgrade response header honour `FOUNDRY_AGENT_SESSION_ID` (matching the HTTP `POST /invocations` precedence, minus the query-param override which has no ergonomic equivalent on a long-lived WS connection), falling back to a generated UUID. Both transports on the same container therefore expose the same operational session ID to handlers and clients, while telemetry (spans, logs, and close events) reports the platform session ID (valid `x-agent-session-id` header, then incoming `azure.ai.agentserver.session_id` baggage) when supplied.

For typed Voice endpoints, the SDK suppresses the generic ASP.NET Core request span and replaces it with semantic Voice spans to avoid duplicate request telemetry. The application's OpenTelemetry configuration controls whether those semantic spans are recorded and exported. When configuring tracing manually, register the `Azure.AI.AgentServer.Invocations` activity source and configure an appropriate sampler and exporter; the SDK does not override sampling or export decisions for the semantic spans. Register `VoiceHandler` implementations with `AddVoice<THandler>()`, not `AddInvocations()`, because the generic Invocations registration does not install Voice-specific tracing.

### Typed Voice relay

`VoiceHandler` layers immutable Voice Live Bridge Protocol 1.0 messages over
`/voice_conversation_engine` and the existing `/invocations_ws` transport. Registering
with `AddVoice<THandler>()` exposes both routes; existing Voice applications keep
the same startup code and legacy WS registration. Generic `AddInvocations()` raw
WebSocket handlers do not expose CE. The application explicitly sends readiness,
responses, output, completion, control, and error messages.

To use standalone CE, declare `voice_conversation_engine` version `1.0.0` in the hosted
agent definition. New-schema definitions use `protocol_versions`; legacy
definitions use `container_protocol_versions`. The library does not create or
modify these declarations, and registering the container route alone does not
enable the public Foundry endpoint. CE does not require `invocations_ws`,
`voiceLiveCompatible`, or `bridgeProtocolVersion` declarations. Existing legacy
Agent manifests and metadata can remain unchanged.

The Voice Agent configuration field `conversation_engine` is separate from the
Hosted Agent protocol name and remains unchanged.

Both routes reuse the same callbacks, transport limits, tracing, and cleanup;
neither redirects to or falls back to the other. The Bridge message handshake
remains `session.start.protocol_version="1.0"`, independent of the CE container
protocol version `1.0.0`. Rebuild the container with a library build containing CE
support, and deploy Foundry CE routing and CE-aware Voice Live before enabling a
CE-declaring agent version. Local library tests do not establish deployment readiness.

Caller interruptions use `user.barge_in`, `VoiceUserBargeInEvent`, and `OnUserBargeInAsync`. Voice Live senders must use the same event contract. Generic raw WebSocket handlers and application-owned cancellation/history are unchanged.

The typed Voice relay is experimental and may change or be removed. To use any of its APIs, suppress the `AAAS001` warning:

```C#
#pragma warning disable AAAS001
```

```C# Snippet:Invocations_ReadMe_VoiceHandler
public class VoiceEchoHandler : VoiceHandler
{
    protected override Task OnSessionStartAsync(
        VoiceSession session,
        VoiceSessionStartEvent start,
        CancellationToken cancellationToken) => start.ProtocolVersion == "1.0"
            ? session.SendAsync(new VoiceSessionReadyMessage(), cancellationToken)
            : session.SendAsync(
                new VoiceSessionRejectedMessage("protocol_mismatch", retriable: false),
                cancellationToken);

    protected override async Task OnUserMessageAsync(
        VoiceSession session,
        VoiceUserMessageEvent message,
        CancellationToken cancellationToken)
    {
        var responseId = VoiceIds.CreateResponseId();
        var itemId = VoiceIds.CreateItemId();
        var text = string.Concat(message.Content.Select(part => part.Text));
        using var turn = session.StartTurn(VoiceTurnOrigin.User, inputCount: 1);

        try
        {
            await session.SendAsync(
                new VoiceResponseCreatedMessage(responseId, new[] { message.ItemId }),
                cancellationToken);
            await session.SendAsync(
                new VoiceResponseOutputTextDoneMessage(responseId, itemId, $"You said: {text}"),
                cancellationToken);
            await session.SendAsync(new VoiceResponseDoneMessage(responseId), cancellationToken);
            turn.Complete(new VoiceTurnResult(
                VoiceTurnOutcome.Response,
                outputItemCount: 1,
                responseId));
        }
        catch (OperationCanceledException exception)
            when (exception.CancellationToken == cancellationToken &&
                  cancellationToken.IsCancellationRequested)
        {
            turn.Complete(new VoiceTurnResult(VoiceTurnOutcome.Cancelled));
            throw;
        }
        catch
        {
            turn.Complete(new VoiceTurnResult(VoiceTurnOutcome.Error));
            throw;
        }
    }
}
```

```C# Snippet:Invocations_ReadMe_Voice_Startup
VoiceServer.Run<VoiceEchoHandler>();
```

The Voice layer is deliberately a typed event relay:

- It decodes one inbound text frame and dispatches one typed callback.
- `VoiceSession.SendAsync` encodes one outbound message and serializes concurrent writes.
- It retains no pending inputs, response state, message-ID ledger, timers, callback tasks, history, or reconnect state.
- Callbacks are awaited in wire order. Start and track long-running model or tool work in application-owned tasks, then return so later barge-in, timeout, and cancellation events can be dispatched.
- `OnConnectionTerminating` runs once after the session becomes unwritable and before transport close. Use it only to signal cancellation of application-owned work; do not block or send from it.

See [Typed Voice relay](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Invocations/samples/SampleVoice1_TypedRelay.md) for a full sample with application-owned response tasks and cancellation.

#### WebSocket configuration

Bridge protocol remains `1.0`. `VoiceUserMessageEvent.ContentParts` preserves ordered `VoiceInputTextPart` and `VoiceInputDataPart` values; the existing `Content` property remains the text projection for existing handlers. Data is an application JSON object represented by copied `BinaryData`. Send `VoiceResponseOutputDataDoneMessage` after explicitly opening a response, and finish with `VoiceResponseDoneMessage`. A data item is atomic, cannot interrupt an unfinished text item, and produces no speech. For a successful operation with no output, explicitly send `VoiceResponseNoneMessage` with reason `acknowledged` after required persistence finishes. The relay never infers business completion. Update both the Bridge and library before using the extension; no version change or runtime negotiation is introduced.

| Environment variable | Default | Description |
|---|---|---|
| `WS_KEEPALIVE_INTERVAL` | unset → disabled | Integer seconds between RFC 6455 Ping frames. `0` (or unset) disables protocol-level keep-alive. |

## Examples

You can familiarise yourself with different APIs using [Samples](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Invocations/samples).

### Multi-user session (per-request call ID)

On container protocol `2.0.0` a single agent session can serve **multiple users**. Forwarding the per-request `x-agent-foundry-call-id` on outbound toolbox calls lets the tool server resolve *which* user made this request and act on their behalf. (`x-agent-user-id` is never forwarded; the tool resolves the user from the call ID server-side. Use `context.PlatformContext.UserIdKey` only for the container's own per-user state.)

Register `FoundryCallIdHandler` on the Foundry `HttpClient` so the current request's call ID is echoed on every outbound call:

```C# Snippet:Invocations_ReadMe_MultiUser_Startup
builder.Services.AddAgentServerCore();

// Any HttpClient with FoundryCallIdHandler echoes the CURRENT request's
// x-agent-foundry-call-id — never bake one call's ID into static headers.
builder.Services.AddHttpClient("foundry", c => c.BaseAddress = new Uri(projectEndpoint))
    .AddHttpMessageHandler<FoundryCallIdHandler>();
```

```C# Snippet:Invocations_ReadMe_MultiUser
// One agent session can serve many users. Forwarding the per-request call ID on the
// outbound toolbox call lets the tool server resolve which user made this request and
// act on their behalf. x-agent-user-id is never forwarded; use
// context.PlatformContext.UserIdKey only for the container's own per-user state.
public class MultiUserHandler : InvocationHandler
{
    private readonly IHttpClientFactory _httpClientFactory;

    public MultiUserHandler(IHttpClientFactory httpClientFactory) =>
        _httpClientFactory = httpClientFactory;

    public override async Task HandleAsync(
        HttpRequest request, HttpResponse response,
        InvocationContext context, CancellationToken cancellationToken)
    {
        _ = context.PlatformContext.UserIdKey; // container's own per-user state

        // The "foundry" client (registered with FoundryCallIdHandler) echoes this
        // request's x-agent-foundry-call-id, so the toolbox acts for THIS user.
        var foundry = _httpClientFactory.CreateClient("foundry");
        using var toolResponse = await foundry.PostAsJsonAsync(
            "/toolboxes/github/mcp",
            new
            {
                jsonrpc = "2.0",
                method = "tools/call",
                @params = new { name = "list_my_assigned_issues", arguments = new { } },
            },
            cancellationToken);

        await response.WriteAsync(
            await toolResponse.Content.ReadAsStringAsync(cancellationToken), cancellationToken);
    }
}
```

## Troubleshooting

### Common errors

- **404 on invocation endpoint**: Ensure your handler is registered via `AddInvocations<THandler>()` on the builder. If you registered on `IServiceCollection` directly without mapping endpoints, the routes will not be created.
- **Handler not found**: The Invocations protocol requires `Azure.AI.AgentServer.Core` for the underlying host. If you see startup errors, verify that you are using `AgentHost.CreateBuilder()` or `InvocationsServer.Run<THandler>()`.

### Logging

The library emits OpenTelemetry traces via the `Azure.AI.AgentServer.Invocations` activity source. Enable ASP.NET Core logging in your application configuration to diagnose request routing issues.

## Next steps

- [Samples](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Invocations/samples) — Getting started, custom operations
- [Azure.AI.AgentServer.Core](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Core) — Shared hosting foundation
- [Azure.AI.AgentServer.Responses](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Responses) — Responses protocol implementation

## Contributing

This project welcomes contributions and suggestions. Most contributions require you to agree to a Contributor License Agreement (CLA) declaring that you have the right to, and actually do, grant us the rights to use your contribution. For details, visit <https://cla.microsoft.com>.

When you submit a pull request, a CLA-bot will automatically determine whether you need to provide a CLA and decorate the PR appropriately (e.g., label, comment). Simply follow the instructions provided by the bot. You will only need to do this once across all repos using our CLA.

This project has adopted the [Microsoft Open Source Code of Conduct](https://opensource.microsoft.com/codeofconduct/). For more information see the [Code of Conduct FAQ](https://opensource.microsoft.com/codeofconduct/faq/) or contact [opencode@microsoft.com](mailto:opencode@microsoft.com) with any additional questions or comments.

<!-- LINKS -->
[source]: https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/agentserver/Azure.AI.AgentServer.Invocations/src
[nuget]: https://www.nuget.org/packages/Azure.AI.AgentServer.Invocations
[product_doc]: https://learn.microsoft.com/azure/foundry/agents/concepts/hosted-agents
