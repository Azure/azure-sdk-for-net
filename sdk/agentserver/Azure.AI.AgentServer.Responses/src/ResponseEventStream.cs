// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Azure.AI.AgentServer.Responses.Internal;
using Azure.AI.AgentServer.Responses.Internal.Resilience;
using Azure.AI.AgentServer.Responses.Models;

namespace Azure.AI.AgentServer.Responses;

/// <summary>
/// Top-level scope for building a streaming response event sequence.
/// Manages the global sequence counter and output index counter, and provides
/// factory methods for creating child scopes (message builders, function call builders).
/// Owns a private <see cref="Response"/> object that is embedded in emitted events.
/// </summary>
[Experimental("OPENAI001")]
public class ResponseEventStream
{
    private readonly ResponseContext _context;
    private readonly ResponseObject _response;
    private int _sequenceNumber;
    private int _outputIndex;

    /// <summary>
    /// Creates a new event stream that builds its own <see cref="Response"/> from the request.
    /// </summary>
    /// <param name="context">Context providing the response ID.</param>
    /// <param name="request">The original create request (used for Model, Instructions, Metadata).</param>
    public ResponseEventStream(ResponseContext context, CreateResponse request)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        ArgumentNullException.ThrowIfNull(request);

        var conversationId = request.GetConversationId();
        _response = new ResponseObject
        {
            Id = context.ResponseId,
            Object = "response",
            CreatedAt = DateTimeOffset.UtcNow,
            Model = request.Model ?? string.Empty,
            AgentReference = request.AgentReference,
            BackgroundModeEnabled = request.BackgroundModeEnabled,
            ConversationOptions = conversationId != null
                ? new ConversationReference(conversationId)
                : null,
            PreviousResponseId = request.PreviousResponseId,
        };

        if (request.Metadata is { } metadata)
        {
            foreach (var entry in metadata)
            {
                _response.Metadata[entry.Key] = entry.Value;
            }
        }
    }

    /// <summary>
    /// Initializes a new instance of <see cref="ResponseEventStream"/> seeded from a prior durable
    /// snapshot for a crash-recovery re-invocation. The recovered handler passes
    /// <see cref="ResponseContext.PersistedResponse"/> so the resumed stream continues from the
    /// output items already emitted before the crash rather than restarting: the seeded response's
    /// output items are retained and the output-index allocator is advanced to
    /// <c>persistedResponse.Output.Count</c> so new <c>AddOutputItem*</c> calls do not collide with
    /// the already-emitted slots (mirrors Python's <c>ResponseEventStream(response=...)</c> recovery
    /// branch). Emit <see cref="EmitCreated"/> (idempotent on recovery) then
    /// <see cref="EmitInProgress"/> as the client-visible reset carrying the seeded output.
    /// </summary>
    /// <param name="context">Context providing the response ID and recovery state.</param>
    /// <param name="persistedResponse">The last durable snapshot to seed the resumed stream from.</param>
    public ResponseEventStream(ResponseContext context, ResponseObject persistedResponse)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        ArgumentNullException.ThrowIfNull(persistedResponse);

        _response = persistedResponse;

        // Advance the output-index allocator past the already-emitted items so the resumed handler's
        // next AddOutputItem* lands at the correct next slot (no collision with seeded output).
        _outputIndex = persistedResponse.OutputItems.Count;
    }

    /// <summary>
    /// Initializes a new instance of <see cref="ResponseEventStream"/> for mocking.
    /// </summary>
    protected ResponseEventStream()
    {
        _context = null!;
        _response = null!;
    }

    // ── Public Properties ──────────────────────────────────────

    /// <summary>
    /// Gets the <see cref="ResponseObject"/> object being constructed.
    /// Allows the handler to set any <see cref="ResponseObject"/> property
    /// (e.g. <c>Metadata</c>, <c>Instructions</c>, <c>Temperature</c>)
    /// before calling <see cref="EmitCreated"/>.
    /// </summary>
    public ResponseObject Response => _response;

    // ── Internal Properties (used by auto-stamping) ───────────

    /// <summary>Gets the response ID for auto-stamping output items.</summary>
    internal string ResponseId => _response.Id;

    /// <summary>Gets the agent reference for auto-stamping output items.</summary>
    internal AgentReference? AgentReference => _response.AgentReference;

    // ── Response Lifecycle Events ──────────────────────────────

    /// <summary>
    /// Produces a <c>response.queued</c> event.
    /// Sets <c>Status = Queued</c> before creating the event.
    /// </summary>
    /// <returns>A <see cref="ResponseQueuedEvent"/> with the current response snapshot.</returns>
    public virtual ResponseQueuedEvent EmitQueued()
    {
        _response.Status = ResponseStatus.Queued;
        return new ResponseQueuedEvent { SequenceNumber = NextSequenceNumber(), Response = _response };
    }

    /// <summary>
    /// Produces a <c>response.created</c> event.
    /// Sets <c>Status</c> to the specified value before creating the event.
    /// Use <see cref="ResponseStatus.Queued"/> when the response will go through
    /// a queued phase before processing; use <see cref="ResponseStatus.InProgress"/>
    /// (the default) to start processing immediately.
    /// </summary>
    /// <param name="status">
    /// The initial response status. Defaults to <see cref="ResponseStatus.InProgress"/>.
    /// </param>
    /// <returns>A <see cref="ResponseCreatedEvent"/> with the current response snapshot.</returns>
    public virtual ResponseCreatedEvent EmitCreated(ResponseStatus status = ResponseStatus.InProgress)
    {
        _response.Status = status;
        return new ResponseCreatedEvent { SequenceNumber = NextSequenceNumber(), Response = _response };
    }

    /// <summary>
    /// Produces a <c>response.in_progress</c> event.
    /// Sets <c>Status = InProgress</c> before creating the event.
    /// </summary>
    /// <returns>A <see cref="ResponseInProgressEvent"/> with the current response snapshot.</returns>
    public virtual ResponseInProgressEvent EmitInProgress()
    {
        _response.Status = ResponseStatus.InProgress;
        return new ResponseInProgressEvent { SequenceNumber = NextSequenceNumber(), Response = _response };
    }

    /// <summary>
    /// Produces a checkpoint control signal to <c>yield</c> at a phase boundary so the framework
    /// persists the current <see cref="Response"/> snapshot as a resume watermark.
    /// <para>
    /// It is a pure factory: the returned event has no effect until the handler <c>yield</c>s it —
    /// <c>yield return stream.CreateCheckpointEvent();</c>. The <c>yield</c> is
    /// <b>backpressured</b> — control does not return to the handler until the persist completes.
    /// The checkpoint is a <b>no-op</b> unless the response is a resilient background response
    /// (<c>IsResilientBackgroundEnabled=true</c> + <c>store=true</c> + <c>background=true</c>). On recovery,
    /// <see cref="ResponseContext.PersistedResponse"/> is hydrated from the last successful
    /// checkpoint, so an idempotent handler resumes from its last phase rather than restarting.
    /// </para>
    /// The signal is never emitted to the SSE wire; it does not consume a sequence number.
    /// </summary>
    /// <returns>A checkpoint control event to yield for persistence.</returns>
    public virtual ResponseStreamEvent CreateCheckpointEvent() => new ResponseCheckpointEvent(_response);

    /// <summary>
    /// Produces a <c>response.completed</c> event.
    /// Sets <c>Status = Completed</c>, <c>CompletedAt</c>, and <c>Usage</c>
    /// before creating the event.
    /// </summary>
    /// <param name="usage">Optional token usage data to include in the response.</param>
    /// <returns>A <see cref="ResponseCompletedEvent"/> with the finalized response.</returns>
    public virtual ResponseCompletedEvent EmitCompleted(ResponseUsage? usage = null)
    {
        _response.SetCompleted(usage);
        return new ResponseCompletedEvent { SequenceNumber = NextSequenceNumber(), Response = _response };
    }

    /// <summary>
    /// Produces a <c>response.failed</c> event.
    /// Sets <c>Status = Failed</c>, <c>CompletedAt</c>, <c>Error</c>,
    /// and <c>Usage</c> (if provided) before creating the event.
    /// </summary>
    /// <param name="code">The error code. Defaults to <see cref="ResponseErrorCode.ServerError"/>.</param>
    /// <param name="message">The error message. Defaults to "An internal server error occurred.".</param>
    /// <param name="usage">Optional token usage data to include in the response.</param>
    /// <returns>A <see cref="ResponseFailedEvent"/> with the finalized response.</returns>
    public virtual ResponseFailedEvent EmitFailed(
        ResponseErrorCode code,
        string message = "An internal server error occurred.",
        ResponseUsage? usage = null)
    {
        _response.SetFailed(code, message, usage);
        return new ResponseFailedEvent { SequenceNumber = NextSequenceNumber(), Response = _response };
    }

    /// <summary>
    /// Produces a <c>response.failed</c> event with a <see cref="ResponseErrorCode.ServerError"/> code.
    /// </summary>
    /// <param name="message">The error message. Defaults to "An internal server error occurred.".</param>
    /// <param name="usage">Optional token usage data to include in the response.</param>
    /// <returns>A <see cref="ResponseFailedEvent"/> with the finalized response.</returns>
    public virtual ResponseFailedEvent EmitFailed(
        string message = "An internal server error occurred.",
        ResponseUsage? usage = null)
    {
        return EmitFailed(ResponseErrorCode.ServerError, message, usage);
    }

    /// <summary>
    /// Produces a <c>response.incomplete</c> event.
    /// Sets <c>Status = Incomplete</c>, <c>CompletedAt</c>, <c>IncompleteDetails</c>,
    /// and <c>Usage</c> (if provided) before creating the event.
    /// </summary>
    /// <param name="reason">Optional reason for incompleteness.</param>
    /// <param name="usage">Optional token usage data to include in the response.</param>
    /// <returns>A <see cref="ResponseIncompleteEvent"/> with the finalized response.</returns>
    public virtual ResponseIncompleteEvent EmitIncomplete(
        ResponseIncompleteDetailsReason? reason = null,
        ResponseUsage? usage = null)
    {
        _response.SetIncomplete(reason, usage);
        return new ResponseIncompleteEvent { SequenceNumber = NextSequenceNumber(), Response = _response };
    }

    // ── Output Item Accumulation ──────────────────────────────

    /// <summary>
    /// Called by builders when an output item is finalized via <c>EmitDone()</c>.
    /// Accumulates the item in the stream-owned <c>Response.Output</c> at the given index.
    /// </summary>
    /// <param name="item">The completed output item.</param>
    /// <param name="outputIndex">The zero-based output index for this item.</param>
    internal void TrackCompletedOutputItem(OutputItem item, int outputIndex)
    {
        _response.OutputItems.SetOutputItemAtIndex((int)outputIndex, item);
    }

    // ── Output Item Scope Factories ───────────────────────────

    /// <summary>
    /// Creates a message output item scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <returns>A new <see cref="OutputItemMessageBuilder"/> for the message output item.</returns>
    public virtual OutputItemMessageBuilder AddOutputItemMessage()
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewMessageItemId(_context.ResponseId);
        return new OutputItemMessageBuilder(this, outputIndex, itemId);
    }

    /// <summary>
    /// Creates a function call output item scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <param name="callId">The call ID for this function call.</param>
    /// <param name="name">The function name.</param>
    /// <returns>A new <see cref="OutputItemFunctionCallBuilder"/> for the function call output item.</returns>
    public virtual OutputItemFunctionCallBuilder AddOutputItemFunctionCall(string callId, string name)
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewFunctionCallItemId(_context.ResponseId);
        return new OutputItemFunctionCallBuilder(this, outputIndex, itemId, name, callId);
    }

    /// <summary>
    /// Creates a reasoning output item scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <returns>A new <see cref="OutputItemReasoningItemBuilder"/> for the reasoning output item.</returns>
    public virtual OutputItemReasoningItemBuilder AddOutputItemReasoningItem()
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewReasoningItemId(_context.ResponseId);
        return new OutputItemReasoningItemBuilder(this, outputIndex, itemId);
    }

    /// <summary>
    /// Creates a file search call output item scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <returns>A new <see cref="OutputItemFileSearchCallBuilder"/> for the file search call output item.</returns>
    public virtual OutputItemFileSearchCallBuilder AddOutputItemFileSearchCall()
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewFileSearchCallItemId(_context.ResponseId);
        return new OutputItemFileSearchCallBuilder(this, outputIndex, itemId);
    }

    /// <summary>
    /// Creates a web search call output item scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <returns>A new <see cref="OutputItemWebSearchCallBuilder"/> for the web search call output item.</returns>
    public virtual OutputItemWebSearchCallBuilder AddOutputItemWebSearchCall()
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewWebSearchCallItemId(_context.ResponseId);
        return new OutputItemWebSearchCallBuilder(this, outputIndex, itemId);
    }

    /// <summary>
    /// Creates a code interpreter call output item scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <returns>A new <see cref="OutputItemCodeInterpreterCallBuilder"/> for the code interpreter call output item.</returns>
    public virtual OutputItemCodeInterpreterCallBuilder AddOutputItemCodeInterpreterCall()
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewCodeInterpreterCallItemId(_context.ResponseId);
        return new OutputItemCodeInterpreterCallBuilder(this, outputIndex, itemId);
    }

    /// <summary>
    /// Creates an image generation call output item scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <returns>A new <see cref="OutputItemImageGenerationCallBuilder"/> for the image generation call output item.</returns>
    public virtual OutputItemImageGenerationCallBuilder AddOutputItemImageGenerationCall()
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewImageGenerationCallItemId(_context.ResponseId);
        return new OutputItemImageGenerationCallBuilder(this, outputIndex, itemId);
    }

    /// <summary>
    /// Creates an MCP tool call output item scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <param name="serverLabel">The MCP server label.</param>
    /// <param name="name">The tool name.</param>
    /// <returns>A new <see cref="OutputItemMcpCallBuilder"/> for the MCP tool call output item.</returns>
    public virtual OutputItemMcpCallBuilder AddOutputItemMcpCall(string serverLabel, string name)
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewMcpCallItemId(_context.ResponseId);
        return new OutputItemMcpCallBuilder(this, outputIndex, itemId, serverLabel, name);
    }

    /// <summary>
    /// Creates an MCP list-tools output item scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <param name="serverLabel">The MCP server label.</param>
    /// <returns>A new <see cref="OutputItemMcpListToolsBuilder"/> for the MCP list-tools output item.</returns>
    public virtual OutputItemMcpListToolsBuilder AddOutputItemMcpListTools(string serverLabel)
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewMcpListToolsItemId(_context.ResponseId);
        return new OutputItemMcpListToolsBuilder(this, outputIndex, itemId, serverLabel);
    }

    /// <summary>
    /// Creates a custom tool call output item scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <param name="callId">The call ID for the custom tool call.</param>
    /// <param name="name">The tool name.</param>
    /// <returns>A new <see cref="OutputItemCustomToolCallBuilder"/> for the custom tool call output item.</returns>
    public virtual OutputItemCustomToolCallBuilder AddOutputItemCustomToolCall(string callId, string name)
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewCustomToolCallItemId(_context.ResponseId);
        return new OutputItemCustomToolCallBuilder(this, outputIndex, itemId, callId, name);
    }

    /// <summary>
    /// Creates a structured outputs item scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <returns>A new <see cref="OutputItemBuilder{T}"/> for the structured outputs item.</returns>
    // AgentStructuredOutputsResponseItem is still tagged experimental in Azure.AI.Extensions.OpenAI; the tag is owned and removed there.
#pragma warning disable AAIP002
    public virtual OutputItemBuilder<StructuredOutputsOutputItem> AddOutputItemStructuredOutputs()
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewStructuredOutputItemId(_context.ResponseId);
        return new OutputItemBuilder<StructuredOutputsOutputItem>(this, outputIndex, itemId);
    }
#pragma warning restore AAIP002

    /// <summary>
    /// Creates a computer tool call output item scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <returns>A new <see cref="OutputItemBuilder{T}"/> for the computer tool call output item.</returns>
    public virtual OutputItemBuilder<OutputItemComputerToolCall> AddOutputItemComputerCall()
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewComputerCallItemId(_context.ResponseId);
        return new OutputItemBuilder<OutputItemComputerToolCall>(this, outputIndex, itemId);
    }

    /// <summary>
    /// Creates a computer tool call output result scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <returns>A new <see cref="OutputItemBuilder{T}"/> for the computer tool call output result.</returns>
    public virtual OutputItemBuilder<OutputItemComputerToolCallOutput> AddOutputItemComputerCallOutput()
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewComputerCallOutputItemId(_context.ResponseId);
        return new OutputItemBuilder<OutputItemComputerToolCallOutput>(this, outputIndex, itemId);
    }

    /// <summary>
    /// Creates an apply-patch call output item scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <returns>A new <see cref="OutputItemBuilder{T}"/> for the apply-patch call output item.</returns>
    public virtual OutputItemBuilder<OutputItemApplyPatchToolCall> AddOutputItemApplyPatchCall()
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewApplyPatchCallItemId(_context.ResponseId);
        return new OutputItemBuilder<OutputItemApplyPatchToolCall>(this, outputIndex, itemId);
    }

    /// <summary>
    /// Creates an apply-patch call output result scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <returns>A new <see cref="OutputItemBuilder{T}"/> for the apply-patch call output result.</returns>
    public virtual OutputItemBuilder<OutputItemApplyPatchToolCallOutput> AddOutputItemApplyPatchCallOutput()
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewApplyPatchCallOutputItemId(_context.ResponseId);
        return new OutputItemBuilder<OutputItemApplyPatchToolCallOutput>(this, outputIndex, itemId);
    }

    /// <summary>
    /// Creates a custom tool call output result scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <returns>A new <see cref="OutputItemBuilder{T}"/> for the custom tool call output result.</returns>
    public virtual OutputItemBuilder<global::OpenAI.Responses.CustomToolCallOutputItem> AddOutputItemCustomToolCallOutput()
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewCustomToolCallOutputItemId(_context.ResponseId);
        return new OutputItemBuilder<global::OpenAI.Responses.CustomToolCallOutputItem>(this, outputIndex, itemId);
    }

    /// <summary>
    /// Creates an MCP approval request output item scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <returns>A new <see cref="OutputItemBuilder{T}"/> for the MCP approval request output item.</returns>
    public virtual OutputItemBuilder<OutputItemMcpApprovalRequest> AddOutputItemMcpApprovalRequest()
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewMcpApprovalRequestItemId(_context.ResponseId);
        return new OutputItemBuilder<OutputItemMcpApprovalRequest>(this, outputIndex, itemId);
    }

    /// <summary>
    /// Creates an MCP approval response output item scope with the next output index
    /// and an auto-generated item ID.
    /// </summary>
    /// <returns>A new <see cref="OutputItemBuilder{T}"/> for the MCP approval response output item.</returns>
    public virtual OutputItemBuilder<OutputItemMcpApprovalResponseResource> AddOutputItemMcpApprovalResponse()
    {
        var outputIndex = _outputIndex++;
        var itemId = IdGenerator.NewMcpApprovalResponseItemId(_context.ResponseId);
        return new OutputItemBuilder<OutputItemMcpApprovalResponseResource>(this, outputIndex, itemId);
    }

    /// <summary>
    /// Creates an output item scope with the next output index.
    /// Use for output item types that have no dedicated <c>Add*()</c> factory
    /// and no streaming sub-events (no deltas, no status transitions).
    /// Call <see cref="OutputItemBuilder{T}.EmitAdded(T)"/> and
    /// <see cref="OutputItemBuilder{T}.EmitDone(T)"/> on the
    /// returned builder, passing the item to each call.
    /// </summary>
    /// <typeparam name="T">The concrete <see cref="OutputItem"/> subtype.</typeparam>
    /// <param name="itemId">The item ID. Must be in a valid format (use <see cref="IdGenerator"/>).</param>
    /// <returns>A new <see cref="OutputItemBuilder{T}"/> for the output item.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="itemId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="itemId"/> is not in a valid ID format.</exception>
    public virtual OutputItemBuilder<T> AddOutputItem<T>(string itemId) where T : OutputItem
    {
        ArgumentNullException.ThrowIfNull(itemId);

        if (!IdGenerator.IsValid(itemId, out var error))
        {
            throw new ArgumentException($"Invalid item ID '{itemId}': {error}", nameof(itemId));
        }

        var outputIndex = _outputIndex++;
        return new OutputItemBuilder<T>(this, outputIndex, itemId);
    }

    // ── Output-Item Convenience Generators (S-056/S-057/S-058) ──

    /// <summary>
    /// Convenience generator that yields the complete message output-item lifecycle
    /// with a single text content part from a complete string (S-056).
    /// </summary>
    /// <param name="text">The complete message text.</param>
    /// <returns>An enumerable of events: <c>output_item.added</c> → text content convenience → <c>output_item.done</c>.</returns>
    public IEnumerable<ResponseStreamEvent> EmitOutputItemMessage(string text)
    {
        return EmitOutputItemMessage(text, Array.Empty<Annotation>());
    }

    /// <summary>
    /// Convenience generator that yields the complete message output-item lifecycle
    /// with a single text content part and annotations (S-056).
    /// </summary>
    /// <param name="text">The complete message text.</param>
    /// <param name="annotations">The annotations to attach to the text content part.</param>
    /// <returns>An enumerable of events: <c>output_item.added</c> → text content convenience (with annotations) → <c>output_item.done</c>.</returns>
    public IEnumerable<ResponseStreamEvent> EmitOutputItemMessage(
        string text, IEnumerable<Annotation> annotations)
    {
        var builder = AddOutputItemMessage();
        yield return builder.EmitAdded();
        foreach (var evt in builder.EmitTextContent(text, annotations))
        {
            yield return evt;
        }
        yield return builder.EmitDone();
    }

    /// <summary>
    /// Convenience generator that yields the complete message output-item lifecycle
    /// with a single text content part from streaming chunks (S-056, S-058).
    /// </summary>
    /// <param name="chunks">An async enumerable of text chunks.</param>
    /// <param name="cancellationToken">A token to cancel iteration.</param>
    /// <returns>An async enumerable of events: <c>output_item.added</c> → text content convenience → <c>output_item.done</c>.</returns>
    public async IAsyncEnumerable<ResponseStreamEvent> EmitOutputItemMessage(
        IAsyncEnumerable<string> chunks,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var builder = AddOutputItemMessage();
        yield return builder.EmitAdded();
        await foreach (var evt in builder.EmitTextContent(chunks, cancellationToken).ConfigureAwait(false))
        {
            yield return evt;
        }
        yield return builder.EmitDone();
    }

    /// <summary>
    /// Convenience generator that yields the complete function call output-item lifecycle
    /// with arguments from a complete string (S-056).
    /// </summary>
    /// <param name="callId">The call ID.</param>
    /// <param name="name">The function name.</param>
    /// <param name="arguments">The complete arguments JSON string.</param>
    /// <returns>An enumerable of events: <c>output_item.added</c> → arguments convenience → <c>output_item.done</c>.</returns>
    public IEnumerable<ResponseStreamEvent> EmitOutputItemFunctionCall(string callId, string name, string arguments)
    {
        var builder = AddOutputItemFunctionCall(callId, name);
        yield return builder.EmitAdded();
        foreach (var evt in builder.EmitArguments(arguments))
        {
            yield return evt;
        }
        yield return builder.EmitDone();
    }

    /// <summary>
    /// Convenience generator that yields the complete function call output-item lifecycle
    /// with arguments from streaming chunks (S-056, S-058).
    /// </summary>
    /// <param name="callId">The call ID.</param>
    /// <param name="name">The function name.</param>
    /// <param name="chunks">An async enumerable of argument chunks.</param>
    /// <param name="cancellationToken">A token to cancel iteration.</param>
    /// <returns>An async enumerable of events: <c>output_item.added</c> → arguments convenience → <c>output_item.done</c>.</returns>
    public async IAsyncEnumerable<ResponseStreamEvent> EmitOutputItemFunctionCall(
        string callId,
        string name,
        IAsyncEnumerable<string> chunks,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var builder = AddOutputItemFunctionCall(callId, name);
        yield return builder.EmitAdded();
        await foreach (var evt in builder.EmitArguments(chunks, cancellationToken).ConfigureAwait(false))
        {
            yield return evt;
        }
        yield return builder.EmitDone();
    }

    /// <summary>
    /// Convenience generator that yields the complete function call output item lifecycle
    /// (S-056). Function call outputs have no deltas — only <c>output_item.added</c> and
    /// <c>output_item.done</c>.
    /// </summary>
    /// <param name="callId">The call ID of the function call this output is for.</param>
    /// <param name="output">
    /// The output of the function call as JSON: either a JSON string, or an array of
    /// <c>input_text</c>, <c>input_image</c> and <c>input_file</c> content parts, which is sent
    /// as an array. A value that is not valid JSON is sent as text.
    /// </param>
    /// <returns>An enumerable of events: <c>output_item.added</c> → <c>output_item.done</c>.</returns>
    public IEnumerable<ResponseStreamEvent> EmitOutputItemFunctionCallOutput(string callId, BinaryData output)
    {
        var itemId = IdGenerator.NewFunctionCallOutputItemId(_context.ResponseId);
        var builder = AddOutputItem<OutputItemFunctionToolCallOutput>(itemId);
        var text = FunctionCallOutputParts.FromJson(output, out var parts);
        var item = new OutputItemFunctionToolCallOutput(callId, text) { Id = itemId };
        if (parts is not null)
        {
            FunctionCallOutputParts.SetParts(item, parts);
        }

        yield return builder.EmitAdded(item);
        yield return builder.EmitDone(item);
    }

    /// <summary>
    /// Convenience generator that yields the complete reasoning output-item lifecycle
    /// with a single summary part from a complete string (S-056).
    /// </summary>
    /// <param name="summaryText">The complete summary text.</param>
    /// <returns>An enumerable of events: <c>output_item.added</c> → summary part convenience → <c>output_item.done</c>.</returns>
    public IEnumerable<ResponseStreamEvent> EmitOutputItemReasoningItem(string summaryText)
    {
        var builder = AddOutputItemReasoningItem();
        yield return builder.EmitAdded();
        foreach (var evt in builder.EmitSummaryPart(summaryText))
        {
            yield return evt;
        }
        yield return builder.EmitDone();
    }

    /// <summary>
    /// Convenience generator that yields the complete reasoning output-item lifecycle
    /// with a single summary part from streaming chunks (S-056, S-058).
    /// </summary>
    /// <param name="chunks">An async enumerable of summary text chunks.</param>
    /// <param name="cancellationToken">A token to cancel iteration.</param>
    /// <returns>An async enumerable of events: <c>output_item.added</c> → summary part convenience → <c>output_item.done</c>.</returns>
    public async IAsyncEnumerable<ResponseStreamEvent> EmitOutputItemReasoningItem(
        IAsyncEnumerable<string> chunks,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var builder = AddOutputItemReasoningItem();
        yield return builder.EmitAdded();
        await foreach (var evt in builder.EmitSummaryPart(chunks, cancellationToken).ConfigureAwait(false))
        {
            yield return evt;
        }
        yield return builder.EmitDone();
    }

    /// <summary>
    /// Convenience generator that yields the complete image generation call output-item lifecycle
    /// from a final base64-encoded image result.
    /// </summary>
    /// <param name="resultBase64">
    /// The base64-encoded image data (PNG, JPEG, or WebP). For example:
    /// <c>Convert.ToBase64String(imageBytes)</c>.
    /// </param>
    /// <returns>
    /// An enumerable of events: <c>output_item.added</c> → <c>image_gen_call.in_progress</c> →
    /// <c>image_gen_call.generating</c> → <c>image_gen_call.completed</c> → <c>output_item.done</c>.
    /// </returns>
    /// <remarks>
    /// For streaming partial images (progressive rendering), use
    /// <see cref="AddOutputItemImageGenerationCall"/> to get a builder and call
    /// <see cref="OutputItemImageGenerationCallBuilder.EmitPartialImage"/> between
    /// <c>EmitGenerating()</c> and <c>EmitCompleted()</c>.
    /// </remarks>
    public IEnumerable<ResponseStreamEvent> EmitOutputItemImageGenerationCall(string resultBase64)
    {
        var builder = AddOutputItemImageGenerationCall();
        yield return builder.EmitAdded();
        yield return builder.EmitInProgress();
        yield return builder.EmitGenerating();
        yield return builder.EmitCompleted();
        yield return builder.EmitDone(resultBase64);
    }

    /// <summary>
    /// Convenience generator that yields the complete structured outputs item lifecycle.
    /// Use this to return any open-ended structured information as a JSON object. This is
    /// useful when none of the existing output item types (message, function call, image, etc.)
    /// fit your use case — for example, returning analytics results, classification labels,
    /// form data, or any custom JSON payload.
    /// </summary>
    /// <param name="output">
    /// The structured data to return. Use <see cref="BinaryData.FromObjectAsJson{T}(T, System.Text.Json.JsonSerializerOptions?)"/>
    /// to serialize a strongly typed object, or <see cref="BinaryData.FromString(string)"/> to pass raw JSON.
    /// <para>
    /// Example:
    /// <c>BinaryData.FromObjectAsJson(new { sentiment = "positive", confidence = 0.95 })</c>
    /// </para>
    /// </param>
    /// <returns>An enumerable of events: <c>output_item.added</c> → <c>output_item.done</c>.</returns>
    public IEnumerable<ResponseStreamEvent> EmitOutputItemStructuredOutputs(BinaryData output)
    {
        var builder = AddOutputItemStructuredOutputs();
#pragma warning disable AAIP002 // AgentStructuredOutputsResponseItem is still tagged experimental upstream in Azure.AI.Extensions.OpenAI.
        var item = new StructuredOutputsOutputItem(output) { Id = builder.ItemId };
#pragma warning restore AAIP002
        yield return builder.EmitAdded(item);
        yield return builder.EmitDone(item);
    }

    /// <summary>
    /// Convenience generator that yields the complete computer tool call output-item lifecycle.
    /// Computer call outputs have no intermediate events — only <c>output_item.added</c> and
    /// <c>output_item.done</c>.
    /// </summary>
    /// <param name="callId">The call ID of the computer tool call.</param>
    /// <param name="action">The computer action to perform.</param>
    /// <param name="pendingSafetyChecks">The safety checks that must pass before execution.</param>
    /// <param name="status">The status of the computer tool call.</param>
    /// <returns>An enumerable of events: <c>output_item.added</c> → <c>output_item.done</c>.</returns>
    public IEnumerable<ResponseStreamEvent> EmitOutputItemComputerCall(
        string callId,
        ComputerAction action,
        IEnumerable<ComputerCallSafetyCheck> pendingSafetyChecks,
        ComputerCallStatus status)
    {
        var builder = AddOutputItemComputerCall();
        var item = new OutputItemComputerToolCall(callId, action, pendingSafetyChecks)
        {
            Id = builder.ItemId,
            Status = status,
        };
        yield return builder.EmitAdded(item);
        yield return builder.EmitDone(item);
    }

    /// <summary>
    /// Convenience generator that yields the complete computer tool call output resource lifecycle.
    /// Computer call outputs have no intermediate events — only <c>output_item.added</c> and
    /// <c>output_item.done</c>.
    /// </summary>
    /// <param name="callId">The call ID of the computer tool call this output is for.</param>
    /// <param name="output">The screenshot image output from the computer tool.</param>
    /// <returns>An enumerable of events: <c>output_item.added</c> → <c>output_item.done</c>.</returns>
    public IEnumerable<ResponseStreamEvent> EmitOutputItemComputerCallOutput(
        string callId,
        ComputerCallOutput output)
    {
        var builder = AddOutputItemComputerCallOutput();
        var item = new OutputItemComputerToolCallOutput(callId, output) { Id = builder.ItemId };
        yield return builder.EmitAdded(item);
        yield return builder.EmitDone(item);
    }

    /// <summary>
    /// Convenience generator that yields the complete apply-patch tool call lifecycle.
    /// Apply-patch calls have no intermediate events — only <c>output_item.added</c> and
    /// <c>output_item.done</c>.
    /// </summary>
    /// <param name="callId">The call ID for the apply-patch call.</param>
    /// <param name="status">The status of the apply-patch call.</param>
    /// <param name="operation">The file operation to apply.</param>
    /// <returns>An enumerable of events: <c>output_item.added</c> → <c>output_item.done</c>.</returns>
    public IEnumerable<ResponseStreamEvent> EmitOutputItemApplyPatchCall(
        string callId,
        ApplyPatchCallStatus status,
        ApplyPatchOperation operation)
    {
        var builder = AddOutputItemApplyPatchCall();
        var item = new OutputItemApplyPatchToolCall(callId, operation)
        {
            Id = builder.ItemId,
            Status = status,
        };
        yield return builder.EmitAdded(item);
        yield return builder.EmitDone(item);
    }

    /// <summary>
    /// Convenience generator that yields the complete apply-patch tool call output lifecycle.
    /// Apply-patch call outputs have no intermediate events — only <c>output_item.added</c> and
    /// <c>output_item.done</c>.
    /// </summary>
    /// <param name="callId">The call ID of the apply-patch call this output is for.</param>
    /// <param name="status">The output status.</param>
    /// <returns>An enumerable of events: <c>output_item.added</c> → <c>output_item.done</c>.</returns>
    public IEnumerable<ResponseStreamEvent> EmitOutputItemApplyPatchCallOutput(
        string callId,
        ApplyPatchCallOutputStatus status)
    {
        var builder = AddOutputItemApplyPatchCallOutput();
        var item = new OutputItemApplyPatchToolCallOutput(callId, status) { Id = builder.ItemId };
        yield return builder.EmitAdded(item);
        yield return builder.EmitDone(item);
    }

    /// <summary>
    /// Convenience generator that yields the complete custom tool call output lifecycle.
    /// Custom tool call outputs have no intermediate events — only <c>output_item.added</c> and
    /// <c>output_item.done</c>.
    /// </summary>
    /// <param name="callId">The call ID of the custom tool call this output is for.</param>
    /// <param name="output">The output data from the custom tool call.</param>
    /// <returns>An enumerable of events: <c>output_item.added</c> → <c>output_item.done</c>.</returns>
    public IEnumerable<ResponseStreamEvent> EmitOutputItemCustomToolCallOutput(string callId, BinaryData output)
    {
        var builder = AddOutputItemCustomToolCallOutput();
        var item = new global::OpenAI.Responses.CustomToolCallOutputItem(callId, Array.Empty<global::OpenAI.Responses.ResponseContentPart>())
        {
            Status = global::OpenAI.Responses.CustomToolCallOutputStatus.Completed,
        };
        item.Id = builder.ItemId;
        // OpenAI's CustomToolCallOutputItem only models array output; patch the raw JSON so a
        // string output keeps its wire form instead of being wrapped as an input_text part.
        item.Patch.Set("$.output"u8, output);
        yield return builder.EmitAdded(item);
        yield return builder.EmitDone(item);
    }

    /// <summary>
    /// Convenience generator that yields the complete MCP approval request lifecycle.
    /// MCP approval requests have no intermediate events — only <c>output_item.added</c> and
    /// <c>output_item.done</c>.
    /// </summary>
    /// <param name="serverLabel">The label of the MCP server.</param>
    /// <param name="name">The name of the tool requiring approval.</param>
    /// <param name="arguments">The arguments JSON for the tool call.</param>
    /// <returns>An enumerable of events: <c>output_item.added</c> → <c>output_item.done</c>.</returns>
    public IEnumerable<ResponseStreamEvent> EmitOutputItemMcpApprovalRequest(
        string serverLabel,
        string name,
        string arguments)
    {
        var builder = AddOutputItemMcpApprovalRequest();
        var item = new OutputItemMcpApprovalRequest(builder.ItemId, serverLabel, name, BinaryData.FromString(arguments));
        yield return builder.EmitAdded(item);
        yield return builder.EmitDone(item);
    }

    /// <summary>
    /// Convenience generator that yields the complete MCP approval response lifecycle.
    /// MCP approval responses have no intermediate events — only <c>output_item.added</c> and
    /// <c>output_item.done</c>.
    /// </summary>
    /// <param name="approvalRequestId">The ID of the approval request being responded to.</param>
    /// <param name="approved">Whether the MCP tool call is approved.</param>
    /// <returns>An enumerable of events: <c>output_item.added</c> → <c>output_item.done</c>.</returns>
    public IEnumerable<ResponseStreamEvent> EmitOutputItemMcpApprovalResponse(
        string approvalRequestId,
        bool approved)
    {
        var builder = AddOutputItemMcpApprovalResponse();
        var item = new OutputItemMcpApprovalResponseResource(approvalRequestId, approved) { Id = builder.ItemId };
        yield return builder.EmitAdded(item);
        yield return builder.EmitDone(item);
    }

    // ── Raw Event Interop ─────────────────────────────────────

    /// <summary>
    /// Returns the next sequence number for use with manually constructed events.
    /// Uses post-increment semantics: returns the current value and then increments.
    /// </summary>
    /// <returns>The next sequence number.</returns>
    public virtual int NextSequenceNumber() => _sequenceNumber++;

    /// <summary>
    /// Gets the framework-reserved metadata map that is persisted with the response for recovery and
    /// stripped on egress — the .NET equivalent of Python's <c>stream.internal_metadata</c>. Unlike
    /// <see cref="ResponseObject.Metadata"/> (the client's own metadata, which is never
    /// stripped), every mutation here is folded into the response snapshot as a compact JSON string
    /// under the reserved key <c>_internal_metadata</c> inside <see cref="ResponseObject.Metadata"/>,
    /// so it is persisted <em>with</em> the response on every snapshot the orchestrator writes and
    /// survives crash/recovery (read back on recovery via
    /// <see cref="ResponseContext.PersistedResponse"/>). It is stripped from every client-facing
    /// ingress/egress payload by <see cref="Internal.Resilience.InternalMetadataEgress"/>. Keys are
    /// free-form; values are strings. On a mock-constructed stream (no backing response) the map is
    /// purely in-memory.
    /// </summary>
    public virtual IDictionary<string, string> PersistedMetadata => _internalMetadata ??= new WriteThroughInternalMetadata(this);

    private WriteThroughInternalMetadata? _internalMetadata;

    /// <summary>
    /// Serializes the accumulated internal-metadata map into
    /// <c>_response.Metadata["_internal_metadata"]</c> so it rides on — and is persisted with —
    /// the response snapshot. A no-op when there is no backing response (mock ctor).
    /// </summary>
    private void PersistInternalMetadata(IReadOnlyDictionary<string, string> map)
    {
        if (_response is null)
        {
            return;
        }

        if (map.Count == 0)
        {
            _response.Metadata.Remove(InternalMetadataEgress.ResponseInternalMetadataKey);
            return;
        }

        _response.Metadata[InternalMetadataEgress.ResponseInternalMetadataKey] =
            JsonSerializer.Serialize(map);
    }

    /// <summary>
    /// Reads the internal-metadata map previously folded into the backing response's metadata
    /// (e.g., seeded from a persisted snapshot on recovery), or an empty map when absent.
    /// </summary>
    private Dictionary<string, string> ReadPersistedInternalMetadata()
    {
        if (_response?.Metadata is { } metadata &&
            metadata.TryGetValue(InternalMetadataEgress.ResponseInternalMetadataKey, out var json) &&
            !string.IsNullOrEmpty(json))
        {
            try
            {
                var parsed = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                if (parsed is not null)
                {
                    return new Dictionary<string, string>(parsed, StringComparer.Ordinal);
                }
            }
            catch (JsonException)
            {
                // A malformed value is treated as absent rather than faulting the handler.
            }
        }

        return new Dictionary<string, string>(StringComparer.Ordinal);
    }

    /// <summary>
    /// A write-through <see cref="IDictionary{TKey, TValue}"/> that re-folds the accumulated map
    /// into the owning stream's response snapshot on every mutation, so developer writes to
    /// <see cref="PersistedMetadata"/> are durably persisted with the response.
    /// </summary>
    private sealed class WriteThroughInternalMetadata : IDictionary<string, string>
    {
        private readonly ResponseEventStream _owner;
        private readonly Dictionary<string, string> _inner;

        public WriteThroughInternalMetadata(ResponseEventStream owner)
        {
            _owner = owner;
            _inner = owner.ReadPersistedInternalMetadata();
        }

        private void Persist() => _owner.PersistInternalMetadata(_inner);

        public string this[string key]
        {
            get => _inner[key];
            set
            {
                _inner[key] = value;
                Persist();
            }
        }

        public ICollection<string> Keys => _inner.Keys;

        public ICollection<string> Values => _inner.Values;

        public int Count => _inner.Count;

        public bool IsReadOnly => false;

        public void Add(string key, string value)
        {
            _inner.Add(key, value);
            Persist();
        }

        public void Add(KeyValuePair<string, string> item)
        {
            ((IDictionary<string, string>)_inner).Add(item);
            Persist();
        }

        public void Clear()
        {
            _inner.Clear();
            Persist();
        }

        public bool Contains(KeyValuePair<string, string> item) => ((IDictionary<string, string>)_inner).Contains(item);

        public bool ContainsKey(string key) => _inner.ContainsKey(key);

        public void CopyTo(KeyValuePair<string, string>[] array, int arrayIndex)
            => ((IDictionary<string, string>)_inner).CopyTo(array, arrayIndex);

        public IEnumerator<KeyValuePair<string, string>> GetEnumerator() => _inner.GetEnumerator();

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => _inner.GetEnumerator();

        public bool Remove(string key)
        {
            if (_inner.Remove(key))
            {
                Persist();
                return true;
            }

            return false;
        }

        public bool Remove(KeyValuePair<string, string> item)
        {
            if (((IDictionary<string, string>)_inner).Remove(item))
            {
                Persist();
                return true;
            }

            return false;
        }

        public bool TryGetValue(string key, out string value) => _inner.TryGetValue(key, out value!);
    }
}
