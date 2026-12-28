# Sample 20 — Resilient steering with cancellation × recovery composition

A steerable resilient handler with **no** upstream framework. It demonstrates how
the cancellation policy and the crash-recovery contract compose when steering,
client cancel, and shutdown interleave with crash recovery.

Options: `IsResilientBackgroundEnabled = true`, `IsSteeringEnabled = true`.

Differences from Sample 19:

- `IsSteeringEnabled = true` — each new turn supersedes the prior one; the
  prior turn's handler observes its cancellation token set with **no** cause flag
  (steering pressure — neither `IsClientCancelled` nor `IsShutdownRequested` is set).
- A single message item per turn (no phases). Recovery within a turn does not try
  to checkpoint partial token output — the resumption response is **empty** and
  the recovered attempt re-streams from scratch. This is the realistic case for
  handlers wrapping non-deterministic upstreams (LLMs): you cannot pick up exactly
  where you left off, so you start the turn over and let the client redraw on the
  reset.
- A `turn_count` watermark survives across turns.

## Distinguishing the three "stop" causes

When the cancellation token is signaled, inspect the context to find the cause:

| `IsClientCancelled` | `IsShutdownRequested` | Meaning | Handler action |
|-------------------|-----------------------|---------|----------------|
| `true` | — | Client cancelled | Return without terminal (`cancelled`). |
| — | `true` | Graceful shutdown | `await context.ExitForRecoveryAsync()` — re-run next lifetime. |
| `false` | `false` | Steering pressure | Emit `completed` with partial content so it is valid context for the superseding turn. |

## Handler

`FoundryStateStore` is experimental and may change or be removed. Its `AAAS004` diagnostic is a compile-time error unless suppressed:

```C#
#pragma warning disable AAAS004
```

```C# Snippet:Responses_Sample20_ResilientSteeringHandler
// Sample 20 — steering composed with cancellation × recovery. A superseded turn
// observes IsSteeredTurn on the re-entry and drains the enqueued input.
public class ResilientSteeringHandler : ResponseHandler
{
    private static readonly DefaultAzureCredential s_credential = new();

    public override async IAsyncEnumerable<StreamingResponseUpdate> CreateAsync(
        CreateResponseOptions request,
        ResponseContext context,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        string prompt = await context.GetInputTextAsync(cancellationToken: cancellationToken);

        // A steered re-entry drains any pending superseding input.
        bool steered = context.IsSteeredTurn;
        int pending = context.PendingInputCount;

        FoundryStateStore store = await FoundryStateStore.GetOrCreateAsync(
            $"responses/resilient-steering/{context.ConversationChainId}",
            s_credential,
            description: "State for the resilient steering response sample",
            cancellationToken: CancellationToken.None);
        StateStoreItem? item = await store.GetItemAsync(
            "state",
            cancellationToken: CancellationToken.None);
        IDictionary<string, BinaryData> state = item?.Value
            ?? new Dictionary<string, BinaryData>(StringComparer.Ordinal);

        int turnCount;
        if (state.TryGetValue("last_response_id", out BinaryData? responseIdData)
            && responseIdData.ToObjectFromJson<string>() == context.ResponseId)
        {
            turnCount = state.TryGetValue("turn_count", out BinaryData? turnData)
                ? turnData.ToObjectFromJson<int>()
                : 1;
        }
        else
        {
            turnCount = state.TryGetValue("turn_count", out BinaryData? turnData)
                ? turnData.ToObjectFromJson<int>() + 1
                : 1;
            await store.SetItemAsync(
                "state",
                new Dictionary<string, BinaryData>
                {
                    ["turn_count"] = BinaryData.FromObjectAsJson(turnCount),
                    ["last_response_id"] = BinaryData.FromObjectAsJson(context.ResponseId),
                    ["steered"] = BinaryData.FromObjectAsJson(steered && pending >= 0),
                },
                cancellationToken: CancellationToken.None);
        }

        var stream = new ResponseEventStream(context, request);

        // Re-runs from scratch on recovery (non-deterministic upstream; the single message
        // item is only emitted at completion, so a mid-stream crash leaves no durable output
        // to seed). Always emit response.created — even on recovery. The framework keeps
        // exactly one response.created across lifetimes, so the recovered duplicate is dropped
        // and the following (empty) response.in_progress is the client-visible reset. The
        // handler never branches on IsRecovery to decide whether to emit created.
        yield return stream.EmitCreated();
        yield return stream.EmitInProgress();

        string[] words = $"Let me explain {prompt} in detail. Comprehensive answer here.".Split(' ');
        var partial = new StringBuilder();

        foreach (string word in words)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                if (context.IsClientCancelled)
                {
                    yield break; // client cancelled — no terminal
                }

                if (context.IsShutdownRequested)
                {
                    await context.ExitForRecoveryAsync(cancellationToken);
                    yield break; // shutdown — re-run next lifetime
                }

                // Steering pressure: end this turn cleanly with partial content so it is
                // valid context for the superseding turn.
                foreach (var evt in stream.EmitOutputItemMessage(partial.ToString()))
                {
                    yield return evt;
                }

                yield return stream.EmitCompleted();
                yield break;
            }

            partial.Append(word).Append(' ');
        }

        foreach (var evt in stream.EmitOutputItemMessage(partial.ToString()))
        {
            yield return evt;
        }

        yield return stream.EmitCompleted();
    }
}
```

## Start the server

```C# Snippet:Responses_Sample20_StartServer
AgentHost.CreateBuilder()
    .AddResponses<ResilientSteeringHandler>(o =>
    {
        o.IsResilientBackgroundEnabled = true;
        o.IsSteeringEnabled = true;
    })
    .Build()
    .Run();
```

## Steering without crash re-invocation

Steering can run without `IsResilientBackgroundEnabled` or a separate Core task opt-in.
The Core task runtime still persists queued turns and performs mark-failed recovery
for an interrupted background response, but does **not** re-invoke its handler.
The resilient configuration above remains appropriate when an interrupted
handler must resume. To enable steering only:

```C# Snippet:Responses_Sample20_SteeringOnly_StartServer
AgentHost.CreateBuilder()
    .AddResponses<ResilientSteeringHandler>(o => o.IsSteeringEnabled = true)
    .Build()
    .Run();
```

## Try it

```bash
# Turn 1
curl -N -X POST http://localhost:8088/responses \
  -H "Content-Type: application/json" \
  -d '{"model": "agent", "input": "Explain quantum computing", "store": true, "background": true}'

# Steer (supersede turn 1)
curl -X POST http://localhost:8088/responses \
  -H "Content-Type: application/json" \
  -d '{"model": "agent", "input": "Actually explain relativity", "store": true, "background": true, "previous_response_id": "<id>"}'
```

## Recovery behavior

With both options enabled, as in the main configuration above:

- On steering, the superseded turn's handler ends cleanly (`completed` with
  partial content) so it is valid context for the superseding turn, which sees
  `IsSteeredTurn = true`.
- On a mid-stream shutdown, the handler defers via `ExitForRecoveryAsync()` and
  the turn re-runs from scratch on the next lifetime, emitting an empty
  resumption reset that signals the client to redraw.
- The cross-turn `turn_count` watermark survives crashes in an explicit
  `FoundryStateStore`, with `ResponseId` preventing duplicate increments on
  recovery.

> **Verified.** The published flow of this sample — a concurrent turn on an
> active steerable chain enqueues (`queued`) then drains as a steered re-entry
> (`IsSteeredTurn`) — is exercised end-to-end against the real Core-composed
> engine by
> `ResilienceSampleParityEndToEndTests.Sample20_Steering_EnqueuesThenDrainsSteeredTurn`
> covers both resilient and steering-only configurations.
