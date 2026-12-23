// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Azure.AI.AgentServer.Core;
using Azure.AI.AgentServer.Core.Streaming;
using Azure.AI.AgentServer.Core.Tasks;
using Azure.AI.AgentServer.Responses.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;

namespace Azure.AI.AgentServer.Responses.Internal.Resilience;

/// <summary>
/// The body of the Core resilient tasks that back a response invocation. This is the single point
/// at which the Responses layer <b>composes</b> the Core resilient-task primitive: the response
/// orchestration (<see cref="ResponseOrchestrator.CreateAsync"/>) runs <i>inside</i> a Core
/// <c>@task</c> / <c>@multi_turn_task</c>, so Core owns recovery scanning, leasing, and steering —
/// the Responses layer never reimplements them. Mirrors the Python composition where the handler
/// body is invoked by the selected task primitive.
/// <para>
/// The same body serves both a fresh invocation (launched from the endpoint via the resolved
/// <c>TaskDefinition.StartAsync/RunAsync</c>) and a crash-recovery re-invocation (dispatched by the
/// Core recovery scan with <see cref="EntryMode.Recovered"/>): recovery-vs-fresh, steered-turn, and
/// pending-input state are read from the Core <see cref="TaskContext{TInput}"/> rather than from any
/// bespoke Responses recovery/steering machinery.
/// </para>
/// </summary>
[Experimental("OPENAI001")]
internal sealed class ResponsesResilientTaskHandler
    : IResilientTaskHandler<ResponseTaskInput, ResponseTaskOutput>
{
    // Bounds the wait for a stream backing that no longer retains its last event.
    private static readonly TimeSpan LastEventReadTimeout = TimeSpan.FromSeconds(1);

    private readonly ResponseOrchestrator _orchestrator;
    private readonly ResponsesProvider _provider;
    private readonly ResponsesCancellationSignalProvider _cancellationProvider;
    private readonly ResponseExecutionTracker _tracker;
    private readonly AgentEventStreamRegistry _eventStreamRegistry;
    private readonly IOptions<ResponsesServerOptions> _options;
    private readonly ILogger<ResponseOrchestrator> _logger;

    public ResponsesResilientTaskHandler(
        ResponseOrchestrator orchestrator,
        ResponsesProvider provider,
        ResponsesCancellationSignalProvider cancellationProvider,
        ResponseExecutionTracker tracker,
        AgentEventStreamRegistry eventStreamRegistry,
        IOptions<ResponsesServerOptions> options,
        ILogger<ResponseOrchestrator> logger)
    {
        _orchestrator = orchestrator;
        _provider = provider;
        _cancellationProvider = cancellationProvider;
        _tracker = tracker;
        _eventStreamRegistry = eventStreamRegistry;
        _options = options;
        _logger = logger;
    }

    /// <summary>The Core task name for one-shot (non-conversation) resilient response invocations.</summary>
    public const string OneShotTaskName = "responses_resilient_one_shot";

    /// <summary>The Core task name for steerable / multi-turn conversation resilient response invocations.</summary>
    public const string MultiTurnTaskName = "responses_resilient_multi_turn";

    /// <summary>
    /// Runs the response orchestration for one task turn. The Core task engine creates this handler
    /// in a fresh request scope for each attempt. It reconstructs the <see cref="ResponseContextImpl"/>
    /// from the persisted task input and the live Core
    /// <see cref="TaskContext{TInput}"/>, and drives <see cref="ResponseOrchestrator.CreateAsync"/>.
    /// </summary>
    public async Task<ResponseTaskOutput> RunAsync(
        TaskContext<ResponseTaskInput> ctx,
        CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNull(ctx, nameof(ctx));

        ResponseRecoveryPayload payload = ctx.Input.Payload;
        CreateResponse request = payload.Request;
        string responseId = payload.ResponseId;

        bool isBackground = request.BackgroundModeEnabled == true;
        bool isStreaming = request.StreamingEnabled == true;
        bool store = request.StoredOutputEnabled != false;
        bool isRecovery = ctx.EntryMode == EntryMode.Recovered;

        var platformContext = new PlatformContext(payload.UserIdKey, payload.CallId);

        // On a recovery re-invocation the durable snapshot from the prior lifetime is the handler's
        // resumption seed. A definitively-absent record means the original POST connection closed
        // without returning a response id (no client can fetch it) — drop the execution rather than
        // re-invoke (recovery precondition; see the resilience contract).
        ResponseObject? persisted = null;
        if (isRecovery)
        {
            try
            {
                persisted = await _provider.GetResponseAsync(responseId, platformContext, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (ResourceNotFoundException)
            {
                _logger.LogInformation(
                    "Recovery for {ResponseId} dropped: durable record definitively absent.", responseId);
                return ResponseTaskOutput.Dropped(responseId);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Recovery for {ResponseId} could not read the durable record; retaining task for a later recovery.",
                    responseId);
                await ExitCoreTaskForRecoveryAsync(ctx, new ResponseContext(responseId), cancellationToken)
                    .ConfigureAwait(false);
                throw;
            }

            if (persisted is null)
            {
                _logger.LogInformation(
                    "Recovery for {ResponseId} dropped: the provider returned no durable record.", responseId);
                return ResponseTaskOutput.Dropped(responseId);
            }

            if (ResponseOrchestrator.IsTerminalStatus(persisted.Status))
            {
                _logger.LogInformation(
                    "Recovery for {ResponseId} dropped: durable record already terminal ({Status}).",
                    responseId, persisted.Status);
                await TrySettleRecoveredStreamAsync(responseId, platformContext, persisted, ctx)
                    .ConfigureAwait(false);
                return ResponseTaskOutput.Completed(responseId, persisted.Status);
            }

            if (string.Equals(payload.Disposition, ResponseRecoveryPayload.DispositionMarkFailed, StringComparison.Ordinal))
            {
                _logger.LogInformation(
                    "Recovery for {ResponseId} marking failed: disposition=mark-failed.", responseId);

                // Overlay the failed terminal onto the durable snapshot: set status + attach the
                // server_error, but PRESERVE the handler-owned fields (agent_reference, model,
                // metadata, and the output accumulated + durably checkpointed before the crash).
                // A failed response's output "may be partial" and is kept, matching the Python
                // crash-failed overlay contract (responses-resilience-spec §7.2/§7.3). The prior
                // snapshot is the authoritative record of what was durably accomplished; the
                // failure is layered on top rather than discarding it.
                persisted.SetFailed(
                    ResponseErrorCode.ServerError,
                    "The response was interrupted and is not eligible for recovery.",
                    shutdownReason: "crash_recovery");
                await _provider.UpdateResponseAsync(persisted, platformContext, cancellationToken)
                    .ConfigureAwait(false);
                await TrySettleRecoveredStreamAsync(responseId, platformContext, persisted, ctx)
                    .ConfigureAwait(false);
                return ResponseTaskOutput.Dropped(responseId);
            }
        }

        // Build the steering-aware ResponseContext from the live Core TaskContext. This is the single
        // source of truth for IsSteeredTurn / PendingInputCount (Core owns steering), so it is built
        // here — even when the endpoint pre-created the execution for the response.created bridge and
        // left Context unset (the multi-turn / steering dispatch path).
        ResponseContextImpl BuildContext() => new(
            responseId,
            _provider,
            request,
            _options,
            rawBody: null,
            clientHeaders: payload.ClientHeaders,
            queryParameters: ToStringValues(payload.QueryParameters),
            platformContext: platformContext,
            isRecovery: isRecovery,
            persistedResponse: persisted,
            isSteeredTurn: ctx.IsSteeredTurn,
            pendingInputCountProvider: () => ctx.PendingInputCount);

        if (!isRecovery
            && _tracker.TryGet(responseId, platformContext, out ResponseExecution? existing)
            && existing is not null)
        {
            platformContext = existing.InboundPlatformContext ?? platformContext;
            // The endpoint pre-created this execution to bridge response.created back to the caller.
            // Reuse its Context when present (one-shot); otherwise build the steering-aware context
            // now (multi-turn dispatch leaves Context unset so Core's ctx drives steering state).
            ResponseContext reuseContext = existing.Context ?? BuildContext();
            AttachContext(existing, reuseContext);

            existing.TaskStreamWriter = ctx.Stream;
            await RunWithExecutionAsync(
                request,
                existing,
                reuseContext,
                ctx,
                cancellationToken).ConfigureAwait(false);

            return ResponseTaskOutput.Completed(responseId, existing.Response?.Status);
        }

        var execution = _tracker.Create(responseId, platformContext, isBackground, isStreaming, store);
        execution.TaskStreamWriter = ctx.Stream;
        execution.AgentSessionId = payload.AgentSessionId;
        if (persisted is not null)
        {
            execution.RecoveredOutputWatermark = persisted.OutputItems?.Count ?? 0;
        }

        ResponseContextImpl context = BuildContext();
        AttachContext(execution, context);

        try
        {
            await RunWithExecutionAsync(
                request,
                execution,
                context,
                ctx,
                cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _tracker.TryEvict(execution);
        }

        return ResponseTaskOutput.Completed(responseId, execution.Response?.Status);
    }

    /// <summary>
    /// Ends an existing replay stream with the terminal event for <paramref name="snapshot"/>, so a
    /// client that reconnects does not reach end of stream without one. Best effort: neither a failure
    /// here nor a late cancellation changes how the recovered task or the stored response settles.
    /// </summary>
    private async Task TrySettleRecoveredStreamAsync(
        string responseId,
        PlatformContext platformContext,
        ResponseObject snapshot,
        TaskContext<ResponseTaskInput> ctx)
    {
        try
        {
            string lifecycleId = ResponseStorePartition.FromContext(platformContext).GetLifecycleId(responseId);
            AgentEventStream? stream = await FindReplayStreamAsync(lifecycleId, ctx, CancellationToken.None)
                .ConfigureAwait(false);
            if (stream is null)
            {
                return;
            }

            try
            {
                string? lastEventId = await stream.GetLastEventIdAsync(CancellationToken.None).ConfigureAwait(false);
                EventStreamObserver.GetSequenceSeed(lastEventId, out long nextSequenceNumber, out bool hasEvents);

                // The terminal event is published before Core closes the stream. A crash in between
                // leaves an open stream that already has its terminal event, which must stay the only one.
                if (hasEvents
                    && await EndsWithTerminalEventAsync(stream, nextSequenceNumber - 1, CancellationToken.None)
                        .ConfigureAwait(false))
                {
                    await stream.CloseAsync(CancellationToken.None).ConfigureAwait(false);
                    return;
                }

                ResponseStreamEvent terminalEvent =
                    CreateTerminalEvent(snapshot.Snapshot(), checked((int)nextSequenceNumber));
                await stream.EmitAsync(
                    ResponseWireStreamCodec.ToWireItem(terminalEvent, SharedJsonOptions.Instance),
                    close: true,
                    CancellationToken.None).ConfigureAwait(false);
            }
            catch (AgentEventStreamClosedException)
            {
                await stream.CloseAsync(CancellationToken.None).ConfigureAwait(false);
            }
        }
        catch (AgentEventStreamNotFoundException)
        {
            // Nothing to settle: the stream expired or was deleted.
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Replay stream settlement failed for recovered response {ResponseId}.", responseId);
        }
    }

    /// <summary>
    /// Finds the replay stream left by an earlier attempt, or returns <see langword="null"/> when there
    /// is none.
    /// </summary>
    private async Task<AgentEventStream?> FindReplayStreamAsync(
        string lifecycleId,
        TaskContext<ResponseTaskInput> ctx,
        CancellationToken cancellationToken)
    {
        try
        {
            return await _eventStreamRegistry.GetAsync(lifecycleId, cancellationToken).ConfigureAwait(false);
        }
        catch (AgentEventStreamNotFoundException)
        {
            // After a process restart the registry only knows streams that were opened again, so a
            // durable stream can still exist here.
        }

        // Only streaming turns publish to the task stream.
        if (ctx.Input.Payload.Request.StreamingEnabled != true
            || !string.Equals(ctx.InputId, lifecycleId, StringComparison.Ordinal))
        {
            return null;
        }

        // The task writer reopens a durable stream, but creates one when none exists. A stream without
        // events has nothing to replay, so remove it instead of leaving a new stream behind.
        string? lastEventId = await ctx.Stream.GetLastEventIdAsync(cancellationToken).ConfigureAwait(false);
        if (lastEventId is null)
        {
            await _eventStreamRegistry.DeleteAsync(lifecycleId, CancellationToken.None).ConfigureAwait(false);
            return null;
        }

        return await _eventStreamRegistry.GetAsync(lifecycleId, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<bool> EndsWithTerminalEventAsync(
        AgentEventStream stream,
        long lastSequenceNumber,
        CancellationToken cancellationToken)
    {
        string lastEventId = lastSequenceNumber.ToString(CultureInfo.InvariantCulture);
        string previousEventId = (lastSequenceNumber - 1).ToString(CultureInfo.InvariantCulture);

        // An open stream keeps its subscribers waiting, so a last event that is no longer retained
        // would otherwise never be reached.
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(LastEventReadTimeout);
        try
        {
            await foreach (var item in stream.Subscribe(previousEventId, timeoutCts.Token).ConfigureAwait(false))
            {
                if (string.Equals(item.EventId, lastEventId, StringComparison.Ordinal))
                {
                    return item.EventType is "response.completed" or "response.failed" or "response.incomplete";
                }
            }
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
        }

        return false;
    }

    // A cancelled response uses response.failed on the wire and keeps status "cancelled" in its payload.
    private static ResponseStreamEvent CreateTerminalEvent(ResponseObject response, int sequenceNumber)
        => response.Status switch
        {
            ResponseStatus.Completed =>
                new ResponseCompletedEvent { SequenceNumber = sequenceNumber, Response = response },
            ResponseStatus.Incomplete =>
                new ResponseIncompleteEvent { SequenceNumber = sequenceNumber, Response = response },
            ResponseStatus.Failed or ResponseStatus.Cancelled =>
                new ResponseFailedEvent { SequenceNumber = sequenceNumber, Response = response },
            _ => throw new InvalidOperationException($"Response status '{response.Status}' is not terminal."),
        };

    private static void AttachContext(
        ResponseExecution execution,
        ResponseContext context)
    {
        execution.Context = context;
        if (execution.CancelRequested)
        {
            context.SignalClientCancellation();
        }

        if (execution.ShutdownRequested)
        {
            context.SignalShutdown();
        }
    }

    private async Task RunWithExecutionAsync(
        CreateResponse request,
        ResponseExecution execution,
        ResponseContext context,
        TaskContext<ResponseTaskInput> ctx,
        CancellationToken cancellationToken)
    {
        using CancellationTokenRegistration shutdownRegistration = ctx.Shutdown.Register(() =>
        {
            execution.ShutdownRequested = true;
            context.SignalShutdown();
        });

        CancellationToken providerCt =
            await _cancellationProvider.GetResponseCancellationTokenAsync(execution.LifecycleId)
                .ConfigureAwait(false);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            execution.CancellationTokenSource.Token,
            providerCt);

        OrchestratorResult result = await _orchestrator.CreateAsync(
            request, execution, context, linkedCts.Token).ConfigureAwait(false);

        if (result.Events is not null)
        {
            await foreach (var _ in result.Events.WithCancellation(linkedCts.Token).ConfigureAwait(false))
            {
            }
        }

        if (execution.DeferredForRecovery)
        {
            await ExitCoreTaskForRecoveryAsync(ctx, context, cancellationToken).ConfigureAwait(false);
        }
    }

    private static async Task ExitCoreTaskForRecoveryAsync(
        TaskContext<ResponseTaskInput> ctx,
        ResponseContext context,
        CancellationToken cancellationToken)
    {
        if (!ctx.Shutdown.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, ctx.Shutdown).WaitAsync(cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (ctx.Shutdown.IsCancellationRequested)
            {
                // Expected: Core has now signaled the only point at which ExitForRecovery is valid.
            }
        }

        context.SignalShutdown();
        await ctx.ExitForRecoveryAsync(cancellationToken).ConfigureAwait(false);
    }

    private static IReadOnlyDictionary<string, StringValues> ToStringValues(
        IReadOnlyDictionary<string, string> source)
    {
        var map = new Dictionary<string, StringValues>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in source)
        {
            map[pair.Key] = pair.Value;
        }

        return map;
    }
}
