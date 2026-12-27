// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.ServerSentEvents;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Azure.AI.AgentServer.Core.Storage;
using Azure.AI.AgentServer.Core.Streaming;
using Azure.AI.AgentServer.Core.Tasks;
using Azure.AI.AgentServer.Invocations;
using Azure.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using OpenAI.Responses;

#pragma warning disable AAAS004 // FoundryStateStore is experimental.

#pragma warning disable OPENAI001 // The OpenAI Responses API is experimental.

namespace Azure.AI.AgentServer.Invocations.Tests.Snippets
{
    /// <summary>
    /// Code snippets backing Sample — Resilient Research Agent.
    /// Demonstrates a multi-phase research pipeline with per-subcall checkpointing
    /// via an explicit Foundry State Store,
    /// streaming emit with cursor-based recovery resume, cooperative steering
    /// wind-down, inter/intra-phase cooldowns, crash-recovery re-entry, and a
    /// terminal failure frame on exception.
    /// </summary>
    [TestFixture]
    [Explicit("Snippets are compiled to prevent rot but require a running server to execute.")]
    public class SampleResilientResearchSnippets
    {
        private static readonly DefaultAzureCredential s_credential = new();

        [Test]
        public void RegisterServices()
        {
            #region Snippet:ResilientResearch_RegisterServices

            var services = new ServiceCollection();

            // Durable tasks and recovery are opt-in. Registering a task alone does not start the
            // task engine, resolve task storage, or run recovery scans.
            services.SetResilientTasksEnabled();

            // Inject a REAL OpenAI Responses client as the upstream model. In production this
            // points at your Foundry/OpenAI endpoint; tests inject a mock transport so the
            // same producer code runs deterministically offline. See CreateModelClient below.
            services.AddSingleton(CreateModelClient());

            // Event streams with FILE-BACKED replay so a subscriber reconnecting AFTER A CRASH +
            // restart resumes from its last event id with no gap — events persist to
            // ~/.agentserver/streams/<invocationId>.jsonl (the same state root tasks use) and
            // rehydrate on the next GetOrCreate. The storage directory and a 10-minute TTL default,
            // and the event text is carried in SseItem<string>.Data, so no payload codec is needed.
            // (In-memory replay would lose the pre-crash buffer, defeating this sample's resilience.)
            services.AddAgentEventStreams(o => o.UseFileBackedReplay());

            // The resilient "research" task is session-scoped and steerable: one durable
            // chain per session (TaskId = research-{sessionId}), and a POST while a turn is
            // in flight is enqueued as steering. Each turn streams a real model per sub-call
            // through TaskContext.Stream. The task engine constructs ResearchTask in a fresh
            // dependency-injection scope for every execution attempt.
            services.AddResilientMultiTurnTask<
                ResearchRequest,
                ResearchResult,
                ResearchTask>(
                "research",
                steerable: true);

            #endregion
        }

        /// <summary>The model deployment name (e.g. an Azure AI Foundry deployment).</summary>
        public const string ModelDeployment = "gpt-5.4-nano";

        // Constructs the upstream OpenAI Responses client. In production, point it at your
        // Foundry/OpenAI endpoint and supply a credential; tests substitute a mock transport.
        private static ResponsesClient CreateModelClient() =>
            new ResponsesClient(
                new System.ClientModel.ApiKeyCredential(
                    Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? "unused"),
                new OpenAI.Responses.ResponsesClientOptions());

        [Test]
        public void Implement_Handler()
        {
            var handler = new ResilientResearchHandler();
            Assert.That(handler, Is.Not.Null);
        }

        #region Snippet:ResilientResearch_ProducerTask

        /// <summary>
        /// Research phase titles — a multi-phase research plan. Each phase
        /// contains up to 4 subcalls (research → critique → refine → synthesize).
        /// </summary>
        public static readonly string[] PhaseTitle = new[]
        {
            "Decomposing topic into focused research questions",
            "Surveying foundational literature and key concepts",
            "Identifying leading researchers and institutions",
            "Analyzing recent breakthroughs and publications",
            "Synthesizing findings into a coherent narrative",
        };

        /// <summary>
        /// Sub-call roles within each research phase.
        /// </summary>
        public static readonly (string Role, string Instructions)[] SubCallRoles = new[]
        {
            ("research", "Conduct an in-depth investigation of the assigned aspect."),
            ("critique", "Critically evaluate the research. Identify weak claims and gaps."),
            ("refine", "Revise incorporating the critique. Strengthen weak claims."),
            ("synthesize", "Distill the refined material into key takeaways."),
        };

        /// <summary>
        /// The durable task that PRODUCES research events with crash-resilient,
        /// per-subcall checkpointing and cooperative steering.
        ///
        /// State Store watermarks: <c>completed_phases</c>, <c>in_progress_phase</c>,
        /// <c>completed_subcalls</c>. On recovery, resumes at the next un-finished
        /// subcall. On steering (a newer input queued behind this turn, observed via
        /// <c>ctx.PendingInputCount &gt; 0</c>), winds down and returns a steered-status so the
        /// framework re-enters with the new topic.
        ///
        /// Each sub-call makes a REAL streaming model request via <paramref name="model"/>
        /// (OpenAI Responses) and forwards token deltas as <c>token</c> events. The stream
        /// is keyed by the per-turn invocation id carried on the task input, so each turn
        /// owns its own replayable stream while the durable task spans the whole session.
        /// </summary>
        public static async Task<ResearchResult> RunResearchAsync(
            ResponsesClient model,
            string modelName,
            TaskContext<ResearchRequest> ctx,
            int numPhases = 5,
            int callsPerPhase = 4,
            TimeSpan? interPhaseCooldown = null,
            TimeSpan? intraPhaseCooldown = null,
            CancellationToken ct = default)
        {
            string topic = ctx.Input.Topic;
            // The stream id is the per-turn invocation id (one stream per turn), while the
            // durable TaskId spans the whole session.
            string invId = ctx.Input.InvocationId;
            string sessionId = ctx.Input.SessionId;
            TaskStreamWriter stream = ctx.Stream;
            FoundryStateStore store = await FoundryStateStore.GetOrCreateAsync(
                $"resilient-research/{sessionId}",
                s_credential,
                description: "Deep-research recovery checkpoints",
                cancellationToken: CancellationToken.None);
            StateStoreItem? checkpointItem = await store.GetItemAsync(
                invId,
                cancellationToken: CancellationToken.None);
            var checkpoint = checkpointItem?.Value is { } value
                ? new Dictionary<string, BinaryData>(value, StringComparer.Ordinal)
                : new Dictionary<string, BinaryData>(StringComparer.Ordinal);

            if (checkpoint.TryGetValue("terminal_status", out BinaryData? terminalData))
            {
                string? terminalStatus = terminalData.ToObjectFromJson<string>();
                if (terminalStatus == "failed")
                {
                    string error = checkpoint.TryGetValue("error", out BinaryData? errorData)
                        ? errorData.ToObjectFromJson<string>() ?? "Previous task attempt failed."
                        : "Previous task attempt failed.";
                    throw new InvalidOperationException(error);
                }

                return new ResearchResult(terminalStatus ?? "completed", Array.Empty<string>());
            }

            // On crash recovery, the last event id rehydrates the sequence counter.
            string? lastEventId = await stream.GetLastEventIdAsync(ct);
            int seq = lastEventId is not null && int.TryParse(lastEventId, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed)
                ? parsed
                : 0;

            async Task<ResearchEvent> Emit(string type, string content, string? phase = null)
            {
                seq++;
                var evt = new ResearchEvent(seq, type, content, phase);
                // The caller now owns serialization: the event JSON is the SseItem's Data, the
                // event type is the SSE event name, and the sequence is the opaque resume id.
                await stream.EmitAsync(
                    new SseItem<string>(JsonSerializer.Serialize(evt), type)
                    {
                        EventId = seq.ToString(CultureInfo.InvariantCulture),
                    },
                    cancellationToken: ct);
                return evt;
            }

            await Emit("run_start", topic);

            int completedPhases = checkpoint.TryGetValue("completed_phases", out BinaryData? cpRaw)
                ? cpRaw.ToObjectFromJson<int>()
                : 0;
            int inProgressPhase = checkpoint.TryGetValue("in_progress_phase", out BinaryData? ipRaw)
                ? ipRaw.ToObjectFromJson<int>()
                : -1;
            int completedSubcalls = checkpoint.TryGetValue("completed_subcalls", out BinaryData? csRaw)
                ? csRaw.ToObjectFromJson<int>()
                : 0;

            // On recovered entry, emit a recovery event
            if (ctx.EntryMode == EntryMode.Recovered && completedPhases > 0)
            {
                await Emit("recovered", $"Resuming from phase {completedPhases + 1}/{numPhases}");
            }

            var allFindings = new List<string>();
            try
            {
                for (int phaseIdx = completedPhases; phaseIdx < numPhases; phaseIdx++)
                {
                    // --- Steering checkpoint ---
                    // A queued steering input is signalled by PendingInputCount, NOT by
                    // CancelRequested (which is only true for an explicit caller cancel).
                    if (ctx.PendingInputCount > 0)
                    {
                        await Emit("wind_down", "Steering: winding down for new topic");
                        await FinishTurn(store, invId, "suspended");
                        return new ResearchResult("steered", allFindings.ToArray());
                    }

                    string title = phaseIdx < PhaseTitle.Length
                        ? PhaseTitle[phaseIdx]
                        : $"Continued research (phase {phaseIdx + 1})";

                    await Emit("phase_start", title, $"{phaseIdx + 1}/{numPhases}");
                    bool resumingPhase = phaseIdx == inProgressPhase;
                    int startSubcall = resumingPhase ? completedSubcalls : 0;
                    StringBuilder phaseText = new();

                    if (resumingPhase
                        && checkpoint.TryGetValue("current_text", out BinaryData? currentText))
                    {
                        string? saved = currentText.ToObjectFromJson<string>();
                        if (saved != null)
                            phaseText.Append(saved);
                    }
                    else
                    {
                        checkpoint["in_progress_phase"] = BinaryData.FromObjectAsJson(phaseIdx);
                        checkpoint["completed_subcalls"] = BinaryData.FromObjectAsJson(0);
                        checkpoint["current_text"] = BinaryData.FromObjectAsJson(string.Empty);
                        await SaveCheckpointAsync(store, invId, checkpoint);
                    }

                    int effectiveCalls = Math.Min(callsPerPhase, SubCallRoles.Length);
                    for (int sc = startSubcall; sc < effectiveCalls; sc++)
                    {
                        if (ctx.PendingInputCount > 0)
                        {
                            await Emit("wind_down", "Steering: winding down mid-phase");
                            await FinishTurn(store, invId, "suspended");
                            return new ResearchResult("steered", allFindings.ToArray());
                        }

                        var (role, instructions) = SubCallRoles[sc];
                        string prompt = $"[Phase: {title}] [{role}] Topic: {topic}. {instructions}";
                        string phaseLabel = $"{phaseIdx + 1}/{numPhases}";

                        // REAL streaming model call. Each token delta is forwarded as a
                        // `token` event so a subscribing client sees output as it is produced.
                        // A steering nudge cancels `ct`, so the enumeration can throw
                        // OperationCanceledException mid-stream — catch the bare nudge here
                        // (not a real cancel/timeout/shutdown) and wind down cooperatively.
                        var sb = new StringBuilder();
                        var options = new CreateResponseOptions(
                            modelName,
                            new[] { ResponseItem.CreateUserMessageItem(prompt) })
                        {
                            Instructions = instructions,
                            StreamingEnabled = true,
                        };
                        try
                        {
                            await foreach (StreamingResponseUpdate update in
                                await model.CreateResponseStreamingAsync(options, ct))
                            {
                                if (update is StreamingResponseOutputTextDeltaUpdate delta
                                    && !string.IsNullOrEmpty(delta.Delta))
                                {
                                    sb.Append(delta.Delta);
                                    await Emit("token", delta.Delta, phaseLabel);
                                }
                            }
                        }
                        catch (OperationCanceledException)
                            when (ctx.PendingInputCount > 0 && !ctx.CancelRequested
                                  && !ctx.TimeoutExceeded && !ctx.Shutdown.IsCancellationRequested)
                        {
                            await Emit("wind_down", "Steering: winding down mid-stream");
                            await FinishTurn(store, invId, "suspended");
                            return new ResearchResult("steered", allFindings.ToArray());
                        }
                        string result = sb.ToString();
                        phaseText.AppendLine(result);

                        await Emit("subcall_complete", role, phaseLabel);

                        // Per-subcall checkpoint
                        checkpoint["completed_subcalls"] = BinaryData.FromObjectAsJson(sc + 1);
                        checkpoint["current_text"] = BinaryData.FromObjectAsJson(phaseText.ToString());
                        await SaveCheckpointAsync(store, invId, checkpoint);

                        // Intra-phase cooldown
                        if (sc + 1 < effectiveCalls && intraPhaseCooldown.HasValue
                            && intraPhaseCooldown.Value > TimeSpan.Zero)
                        {
                            try
                            { await Task.Delay(intraPhaseCooldown.Value, ct); }
                            catch (OperationCanceledException)
                                when (ctx.PendingInputCount > 0 && !ctx.CancelRequested
                                      && !ctx.TimeoutExceeded && !ctx.Shutdown.IsCancellationRequested)
                            {
                                await Emit("wind_down", "Steering during cooldown");
                                await FinishTurn(store, invId, "suspended");
                                return new ResearchResult("steered", allFindings.ToArray());
                            }
                        }
                    }

                    allFindings.Add(phaseText.ToString());

                    // Phase complete checkpoint
                    checkpoint["completed_phases"] = BinaryData.FromObjectAsJson(phaseIdx + 1);
                    checkpoint["in_progress_phase"] = BinaryData.FromObjectAsJson(-1);
                    checkpoint["completed_subcalls"] = BinaryData.FromObjectAsJson(0);
                    checkpoint["current_text"] = BinaryData.FromObjectAsJson(string.Empty);
                    await SaveCheckpointAsync(store, invId, checkpoint);

                    await Emit("phase_end", title, $"{phaseIdx + 1}/{numPhases}");

                    // Inter-phase cooldown
                    if (phaseIdx + 1 < numPhases && interPhaseCooldown.HasValue
                        && interPhaseCooldown.Value > TimeSpan.Zero)
                    {
                        try
                        { await Task.Delay(interPhaseCooldown.Value, ct); }
                        catch (OperationCanceledException)
                            when (ctx.PendingInputCount > 0 && !ctx.CancelRequested
                                  && !ctx.TimeoutExceeded && !ctx.Shutdown.IsCancellationRequested)
                        {
                            await Emit("wind_down", "Steering between phases");
                            await FinishTurn(store, invId, "suspended");
                            return new ResearchResult("steered", allFindings.ToArray());
                        }
                    }
                }

                await Emit("done", $"Completed {numPhases} phases");
                await FinishTurn(store, invId, "completed");
                return new ResearchResult("done", allFindings.ToArray());
            }
            catch (OperationCanceledException)
                when (ctx.CancelRequested || ctx.TimeoutExceeded)
            {
                string terminalStatus = ctx.TimeoutExceeded ? "timed_out" : "cancelled";
                string message = ctx.TimeoutExceeded ? "Task timed out." : "Task cancelled.";

                // Explicit cancellation and timeout are terminal for this turn. Emit the
                // protocol event with a non-cancelable token because the handler's token is
                // already signaled. Shutdown/lease-loss cancellations intentionally bypass
                // this branch so Core can defer the turn for recovery.
                seq++;
                var failEvt = new ResearchEvent(seq, "run_failed", message);
                await stream.EmitAsync(
                    new SseItem<string>(JsonSerializer.Serialize(failEvt), "run_failed")
                    {
                        EventId = seq.ToString(CultureInfo.InvariantCulture),
                    },
                    cancellationToken: CancellationToken.None);
                await FinishTurn(store, invId, terminalStatus, message);
                throw;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Terminal failure frame — emit before re-raising so the SSE subscriber
                // sees a clean failure event before the stream drops.
                seq++;
                var failEvt = new ResearchEvent(seq, "run_failed", ex.Message);
                await stream.EmitAsync(
                    new SseItem<string>(JsonSerializer.Serialize(failEvt), "run_failed")
                    {
                        EventId = seq.ToString(CultureInfo.InvariantCulture),
                    },
                    cancellationToken: CancellationToken.None);
                await FinishTurn(store, invId, "failed", ex.Message);
                throw;
            }
        }

        private static async Task FinishTurn(
            FoundryStateStore store,
            string invId,
            string terminalStatus,
            string? error = null)
        {
            var terminal = new Dictionary<string, BinaryData>
            {
                ["terminal_status"] = BinaryData.FromObjectAsJson(terminalStatus),
            };
            if (error is not null)
            {
                terminal["error"] = BinaryData.FromObjectAsJson(error);
            }

            await store.SetItemAsync(
                invId,
                terminal,
                tags: new Dictionary<string, string> { ["invocation_id"] = invId },
                cancellationToken: CancellationToken.None);
        }

        internal sealed class ResearchTask(
            ResponsesClient model)
            : IResilientTaskHandler<ResearchRequest, ResearchResult>
        {
            public Task<ResearchResult> RunAsync(
                TaskContext<ResearchRequest> context,
                CancellationToken cancellationToken = default)
                => RunResearchAsync(
                    model,
                    ModelDeployment,
                    context,
                    ct: cancellationToken);
        }

        private static Task SaveCheckpointAsync(
            FoundryStateStore store,
            string invocationId,
            IDictionary<string, BinaryData> checkpoint)
            => store.SetItemAsync(
                invocationId,
                checkpoint,
                tags: new Dictionary<string, string> { ["invocation_id"] = invocationId },
                cancellationToken: CancellationToken.None);

        #endregion

        #region Snippet:ResilientResearch_Handler

        /// <summary>
        /// A resilient research agent that bridges a durable, session-scoped task to a
        /// per-turn SSE event stream, implementing the full invocations protocol:
        ///
        /// <list type="bullet">
        /// <item><b>POST /invocations</b> (<see cref="HandleAsync"/>) — start a new turn (or
        /// steer an in-flight one). Starts the durable task with
        /// <c>TaskId = research-{sessionId}</c> and <c>InputId = invocationId</c>, then either
        /// streams events live (when <c>Accept: text/event-stream</c>) or returns
        /// <c>202 Accepted</c> with the invocation id for later resume.</item>
        /// <item><b>GET /invocations/{id}</b> (<see cref="GetAsync"/>) — RESUME. Re-attaches to
        /// the EXISTING stream after <c>Last-Event-ID</c> (SSE) or returns a JSON status
        /// snapshot. This is a read of durable state — it never starts a new run.</item>
        /// <item><b>POST /invocations/{id}/cancel</b> (<see cref="CancelAsync"/>) — cancel the
        /// active or steering-queued invocation.</item>
        /// </list>
        /// </summary>
        public class ResilientResearchHandler : InvocationHandler
        {
            // Map an invocation id back to the durable session-scoped TaskId. In production
            // this lives in the same store the protocol uses to resolve sessions; here it is
            // an in-memory map populated on POST so GET/cancel can find the run.
            private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> s_taskIdByInvocation =
                new System.Collections.Concurrent.ConcurrentDictionary<string, string>();

            // Python parity: a queued steering input is cancelled through the TaskRun returned by
            // StartAsync, not by widening active-run lookup to include queued inputs.
            private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, TaskRun<ResearchResult>> s_queuedRunsByInvocation =
                new System.Collections.Concurrent.ConcurrentDictionary<string, TaskRun<ResearchResult>>();

            private static string TaskIdForSession(string sessionId) => $"research-{sessionId}";

            // POST /invocations — start a new turn or steer an in-flight one.
            public override async Task HandleAsync(
                HttpRequest request,
                HttpResponse response,
                InvocationContext context,
                CancellationToken cancellationToken)
            {
                var body = await request.ReadFromJsonAsync<ResearchStartRequest>(cancellationToken)
                    ?? new ResearchStartRequest("general knowledge");

                var research = request.HttpContext.RequestServices
                    .GetResilientTask<ResearchRequest, ResearchResult>("research");

                string taskId = TaskIdForSession(context.SessionId);
                string invId = context.InvocationId;
                s_taskIdByInvocation[invId] = taskId;

                // Start a new turn or steer the running one. With the same TaskId, the engine
                // transparently enqueues this input as steering while a turn is in flight.
                TaskRun<ResearchResult> run = await research.StartAsync(
                    new ResearchRequest(
                        body.Topic,
                        invId,
                        context.SessionId,
                        context.PlatformContext.CallId),
                    new RunOptions { TaskId = taskId, InputId = invId },
                    cancellationToken);
                if (run.IsQueued)
                {
                    TrackQueuedRun(invId, run);
                }

                // Non-streaming clients get 202 + the invocation id to resume later via GET.
                if (!AcceptsEventStream(request))
                {
                    response.StatusCode = StatusCodes.Status202Accepted;
                    await response.WriteAsJsonAsync(new
                    {
                        invocation_id = invId,
                        session_id = context.SessionId,
                        status = "running",
                    }, cancellationToken);
                    return;
                }

                await WriteSseAsync(
                    response,
                    run.Stream.Subscribe(cancellationToken: cancellationToken),
                    cancellationToken);
            }

            // GET /invocations/{id} — RESUME an existing turn (read-only). Never starts a run.
            public override async Task GetAsync(
                string invocationId,
                HttpRequest request,
                HttpResponse response,
                InvocationContext context,
                CancellationToken cancellationToken)
            {
                var registry = request.HttpContext.RequestServices
                    .GetRequiredService<AgentEventStreamRegistry>();

                AgentEventStream stream;
                try
                {
                    stream = await registry.GetAsync(invocationId, cancellationToken);
                }
                catch (AgentEventStreamNotFoundException)
                {
                    response.StatusCode = StatusCodes.Status404NotFound;
                    return;
                }

                if (AcceptsEventStream(request))
                {
                    string? after = ResumeEventId(request);
                    await WriteSseAsync(
                        response,
                        stream.Subscribe(after, cancellationToken),
                        cancellationToken);
                    return;
                }

                // JSON snapshot of progress for polling clients.
                string? lastEventId = await stream.GetLastEventIdAsync(cancellationToken);
                await response.WriteAsJsonAsync(new
                {
                    invocation_id = invocationId,
                    last_event_id = lastEventId,
                }, cancellationToken);
            }

            // POST /invocations/{id}/cancel — cancel an active or steering-queued invocation.
            public override async Task CancelAsync(
                string invocationId,
                HttpRequest request,
                HttpResponse response,
                InvocationContext context,
                CancellationToken cancellationToken)
            {
                var research = request.HttpContext.RequestServices
                    .GetResilientTask<ResearchRequest, ResearchResult>("research");

                string taskId = s_taskIdByInvocation.TryGetValue(invocationId, out var mapped)
                    ? mapped
                    : TaskIdForSession(context.SessionId);

                bool queued = s_queuedRunsByInvocation.TryGetValue(invocationId, out TaskRun<ResearchResult>? run);
                run ??= await research.GetActiveRunAsync(taskId, invocationId, cancellationToken);

                if (run is null)
                {
                    response.StatusCode = StatusCodes.Status404NotFound;
                    return;
                }

                await run.RequestCancellationAsync();
                if (queued)
                {
                    s_queuedRunsByInvocation.TryRemove(invocationId, out _);
                }

                response.StatusCode = StatusCodes.Status202Accepted;
                await response.WriteAsJsonAsync(new { invocation_id = invocationId, status = "cancelling" },
                    cancellationToken);
            }

            private static void TrackQueuedRun(string invocationId, TaskRun<ResearchResult> run)
            {
                s_queuedRunsByInvocation[invocationId] = run;
                _ = run.Completion.ContinueWith(
                    static (completion, state) =>
                    {
                        _ = completion.Exception;
                        var tracked = ((string InvocationId, TaskRun<ResearchResult> Run))state!;
                        if (s_queuedRunsByInvocation.TryGetValue(
                                tracked.InvocationId,
                                out TaskRun<ResearchResult>? current)
                            && ReferenceEquals(current, tracked.Run))
                        {
                            s_queuedRunsByInvocation.TryRemove(tracked.InvocationId, out _);
                        }
                    },
                    (invocationId, run),
                    CancellationToken.None,
                    TaskContinuationOptions.ExecuteSynchronously,
                    TaskScheduler.Default);
            }

            private static bool AcceptsEventStream(HttpRequest request) =>
                request.Headers.TryGetValue("Accept", out var accept)
                && accept.ToString().Contains("text/event-stream", StringComparison.OrdinalIgnoreCase);

            private static string? ResumeEventId(HttpRequest request)
            {
                if (request.Query.TryGetValue("last_event_id", out var q) && !string.IsNullOrEmpty(q))
                    return q.ToString();
                if (request.Headers.TryGetValue("Last-Event-ID", out var h) && !string.IsNullOrEmpty(h))
                    return h.ToString();
                return null;
            }

            private static async Task WriteSseAsync(
                HttpResponse response,
                IAsyncEnumerable<SseItem<string>> events,
                CancellationToken ct)
            {
                response.ContentType = "text/event-stream";
                response.Headers.CacheControl = "no-cache";

                try
                {
                    // Delegate SSE framing (id:/event:/data: lines) to the BCL SseFormatter — the
                    // stream already yields SseItem<string> with the event text in Data, the event
                    // name in EventType, and the opaque resume id in EventId.
                    await SseFormatter.WriteAsync(events, response.Body, ct);

                    // Clean close: emit a terminal `done` frame so the client can distinguish
                    // end-of-stream from a dropped connection.
                    await SseFormatter.WriteAsync(
                        SingleItem(new SseItem<string>("{\"type\":\"done\"}", "done")), response.Body, ct);
                }
                catch (AgentEventStreamNotFoundException)
                {
                    // The stream was destroyed under us (superseded / TTL-evicted). Emit a
                    // `superseded` frame so the consumer can tell stream-end from "you got cut
                    // off" (AgentEventStreamNotFoundException -> `event: superseded`).
                    await SseFormatter.WriteAsync(
                        SingleItem(new SseItem<string>("{\"type\":\"superseded\"}", "superseded")), response.Body, ct);
                }
            }

            private static async IAsyncEnumerable<SseItem<string>> SingleItem(SseItem<string> item)
            {
                yield return item;
                await Task.CompletedTask;
            }
        }

        /// <summary>POST body for starting a research turn.</summary>
        public record ResearchStartRequest(string Topic);

        /// <summary>Input for the research task. Carries the per-turn invocation id so the
        /// producer can key its event stream to this turn.</summary>
        public record ResearchRequest(
            string Topic,
            string InvocationId,
            string SessionId,
            [property: JsonPropertyName("call_id")] string? CallId);

        /// <summary>Final result of the research task.</summary>
        public record ResearchResult(string Status, string[] Findings);

        /// <summary>A single event emitted during research (carries its own cursor for replay).</summary>
        public record ResearchEvent(int Cursor, string Type, string Content, string? Phase = null);

        #endregion
    }
}
