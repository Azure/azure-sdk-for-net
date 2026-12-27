// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using Azure.AI.AgentServer.Core;
using Azure.AI.AgentServer.Responses.Models;
using Microsoft.Extensions.Options;
using OpenAI.Responses;

namespace Azure.AI.AgentServer.Responses.Internal;

/// <summary>
/// Default in-memory implementation of <see cref="ResponsesProvider"/>,
/// with cancellation capabilities exposed via the
/// <see cref="InMemoryCancellationSignalProvider"/> adapter.
/// Stores responses and cancellation tokens in concurrent dictionaries.
/// </summary>
/// <remarks>
/// <para>
/// This implementation is retained as a non-default fallback. The SDK selects a durable
/// file-backed provider by default for local operation; this provider is only used when a
/// consumer explicitly wires it up. SSE streaming is handled by the Core event-stream
/// primitive, not by this provider.
/// </para>
/// <para>
/// Response data (envelopes, items, history, conversation membership) is retained
/// indefinitely. Per-response cancellation-token sources are disposed after the TTL
/// window fully elapses since the last event was emitted.
/// </para>
/// </remarks>
[Experimental("OPENAI001")]
internal sealed class InMemoryResponsesProvider : ResponsesProvider, IDisposable
{
    private readonly ConcurrentDictionary<ResponseStorePartition, Store> _partitions = new();

    private sealed class Store
    {
        public Dictionary<string, ResponseObject> Responses { get; } = new();
        public Dictionary<string, string> UserIdKeys { get; } = new();
        public Dictionary<string, OutputItem> Items { get; } = new();
        public Dictionary<string, IReadOnlyList<string>> InputItemIds { get; } = new();
        public Dictionary<string, IReadOnlyList<string>> OutputItemIds { get; } = new();
        public Dictionary<string, IReadOnlyList<string>> HistoryItemIds { get; } = new();
        public Dictionary<string, List<string>> Conversations { get; } = new();
        public HashSet<string> DeletedResponseIds { get; } = new();
    }

    private Store GetStore(PlatformContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _partitions.GetOrAdd(ResponseStorePartition.FromContext(context), _ => new Store());
    }

    // --- Cancellation ---
    private readonly ConcurrentDictionary<string, CancellationTokenSource> _cancellationTokenSources = new();

    /// <summary>
    /// Tracks when each response's last event was approximately emitted (terminal status time).
    /// Used to GC the per-response cancellation-token container after the TTL window has elapsed.
    /// </summary>
    private readonly ConcurrentDictionary<string, DateTimeOffset> _lastEventEmittedAt = new();

    private readonly TimeSpan _eventStreamTtl;
    private readonly TimeProvider _timeProvider;
    private readonly ITimer _evictionTimer;

    /// <summary>
    /// Initializes a new instance of <see cref="InMemoryResponsesProvider"/>.
    /// </summary>
    /// <param name="options">In-memory provider options containing TTL configuration.</param>
    /// <param name="timeProvider">Time provider for clock and timer operations.</param>
    public InMemoryResponsesProvider(IOptions<InMemoryProviderOptions> options, TimeProvider timeProvider)
    {
        _eventStreamTtl = options.Value.EventStreamTimeToLive;
        _timeProvider = timeProvider;

        var evictionInterval = TimeSpan.FromSeconds(Math.Max(Math.Min(_eventStreamTtl.TotalSeconds / 4, 30), 1));
        _evictionTimer = _timeProvider.CreateTimer(
            _ => EvictExpired(), null, evictionInterval, evictionInterval);
    }

    /// <inheritdoc/>
    public override Task CreateResponseAsync(
        ResponseCreationContent content,
        PlatformContext context,
        CancellationToken cancellationToken = default)
    {
        var store = GetStore(context, cancellationToken);
        lock (store)
        {
            var response = content.Response;
            var inputItems = content.InputItems;
            var historyItemIds = content.HistoryItemIds;

            if (store.DeletedResponseIds.Contains(response.Id) || !store.Responses.TryAdd(response.Id, response))
            {
                throw new InvalidOperationException($"Response '{response.Id}' already exists.");
            }

            // Record the creation-time user ID key for enforcement on subsequent operations
            if (context.UserIdKey is not null)
            {
                store.UserIdKeys[response.Id] = context.UserIdKey;
            }

            // Store input items in the item store and track their ordered IDs
            var inputIds = new List<string>();
            foreach (var item in inputItems)
            {
                var id = GetItemId(item);
                if (id is not null)
                {
                    store.Items[id] = item;
                    inputIds.Add(id);
                }
            }

            store.InputItemIds[response.Id] = inputIds;

            // Track history item IDs (items already exist in _itemStore from prior responses)
            store.HistoryItemIds[response.Id] = historyItemIds.ToList();

            // Store output items from Response.Output (non-bg mode has them populated at create time)
            StoreOutputItems(store, response);

            // Track conversation membership
            AddToConversation(store, response);

            // Track terminal timestamp for event stream GC (non-bg responses are persisted at terminal state)
            if (response.Status.HasValue && IsTerminal(response.Status.Value))
            {
                _lastEventEmittedAt.TryAdd(response.Id, _timeProvider.GetUtcNow());
            }

            return Task.CompletedTask;
        }
    }

    /// <inheritdoc/>
    public override Task<ResponseObject> GetResponseAsync(string responseId, PlatformContext context, CancellationToken cancellationToken = default)
    {
        var store = GetStore(context, cancellationToken);
        lock (store)
        {
            // Deleted response → 404 (spec: post-deletion, response not found)
            bool isDeleted;
            lock (store.DeletedResponseIds)
            {
                isDeleted = store.DeletedResponseIds.Contains(responseId);
            }

            if (isDeleted)
            {
                throw new ResourceNotFoundException($"Response '{responseId}' not found.");
            }

            if (!store.Responses.TryGetValue(responseId, out var response))
            {
                throw new ResourceNotFoundException($"Response '{responseId}' not found.");
            }

            EnforceUserIsolation(store, responseId, context);

            return Task.FromResult(response);
        }
    }

    /// <inheritdoc/>
    public override Task UpdateResponseAsync(ResponseObject response, PlatformContext context, CancellationToken cancellationToken = default)
    {
        var store = GetStore(context, cancellationToken);
        lock (store)
        {
            if (!store.Responses.ContainsKey(response.Id) || store.DeletedResponseIds.Contains(response.Id))
            {
                throw new ResourceNotFoundException($"Response '{response.Id}' not found.");
            }

            EnforceUserIsolation(store, response.Id, context);
            store.Responses[response.Id] = response;

            // Detect new output items and store them
            StoreOutputItems(store, response);

            // Track conversation membership for new output items
            AddToConversation(store, response);

            if (response.Status.HasValue && IsTerminal(response.Status.Value))
            {
                _lastEventEmittedAt.TryAdd(response.Id, _timeProvider.GetUtcNow());
            }

            return Task.CompletedTask;
        }
    }

    /// <inheritdoc/>
    public override Task DeleteResponseAsync(string responseId, PlatformContext context, CancellationToken cancellationToken = default)
    {
        var store = GetStore(context, cancellationToken);
        lock (store)
        {
            // Check existence first (before user isolation) to maintain consistent 404 for unknown IDs
            if (!store.Responses.ContainsKey(responseId))
            {
                throw new ResourceNotFoundException($"Response '{responseId}' not found.");
            }

            EnforceUserIsolation(store, responseId, context);

            if (!store.Responses.Remove(responseId))
            {
                throw new ResourceNotFoundException($"Response '{responseId}' not found.");
            }

            // Track deletion so GetInputItemsAsync can distinguish deleted vs never-existed.
            // Items, history, and conversation membership are intentionally retained.
            lock (store.DeletedResponseIds)
            {
                store.DeletedResponseIds.Add(responseId);
            }

            // Clean up user ID key tracking
            store.UserIdKeys.Remove(responseId);

            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Enforces the user ID key for persisted responses.
    /// If the response was created with a user ID key, the caller must
    /// provide the same key; mismatches are treated as "not found" to prevent
    /// cross-user information leakage.
    /// </summary>
    private static void EnforceUserIsolation(Store store, string responseId, PlatformContext context)
    {
        if (store.UserIdKeys.TryGetValue(responseId, out var expectedKey)
            && !string.Equals(expectedKey, context.UserIdKey, StringComparison.Ordinal))
        {
            throw new ResourceNotFoundException($"Response '{responseId}' not found.");
        }
    }

    private static bool IsTerminal(ResponseStatus status) =>
        status is ResponseStatus.Completed or ResponseStatus.Failed
              or ResponseStatus.Cancelled or ResponseStatus.Incomplete;

    /// <inheritdoc/>
    public override Task<ResponseItemCollectionPage> GetInputItemsAsync(
        string responseId,
        PlatformContext context,
        int limit = 20,
        bool ascending = false,
        string? after = null,
        string? before = null,
        CancellationToken cancellationToken = default)
    {
        var store = GetStore(context, cancellationToken);
        lock (store)
        {
            // Deleted response → 404
            bool isDeleted;
            lock (store.DeletedResponseIds)
            {
                isDeleted = store.DeletedResponseIds.Contains(responseId);
            }

            if (isDeleted)
            {
                throw new ResourceNotFoundException($"Response '{responseId}' not found.");
            }

            // Never existed → 404
            if (!store.Responses.ContainsKey(responseId) && !store.InputItemIds.ContainsKey(responseId))
            {
                throw new ResourceNotFoundException($"Response '{responseId}' not found.");
            }

            EnforceUserIsolation(store, responseId, context);

            // Combine history + current input items by resolving IDs from the item store
            var allItems = new List<OutputItem>();

            // 1. Resolve history items
            if (store.HistoryItemIds.TryGetValue(responseId, out var historyIds))
            {
                foreach (var id in historyIds)
                {
                    if (store.Items.TryGetValue(id, out var item))
                    {
                        allItems.Add(item);
                    }
                }
            }

            // 2. Resolve current input items
            if (store.InputItemIds.TryGetValue(responseId, out var inputIds))
            {
                foreach (var id in inputIds)
                {
                    if (store.Items.TryGetValue(id, out var item))
                    {
                        allItems.Add(item);
                    }
                }
            }

            // Apply ordering (ascending = history first, then current; descending = reversed)
            var list = ascending ? allItems.ToList() : Enumerable.Reverse(allItems).ToList();

            // Apply cursor-based pagination
            if (after is not null)
            {
                var idx = list.FindIndex(i => GetItemId(i) == after);
                if (idx >= 0)
                {
                    list = list.Skip(idx + 1).ToList();
                }
            }

            if (before is not null)
            {
                var idx = list.FindIndex(i => GetItemId(i) == before);
                if (idx >= 0)
                {
                    list = list.Take(idx).ToList();
                }
            }

            var hasMore = list.Count > limit;
            var page = list.Take(limit).ToList();

            var firstId = page.Count > 0 ? GetItemId(page[0]) : null;
            var lastId = page.Count > 0 ? GetItemId(page[^1]) : null;

            var result = new ResponseItemCollectionPage
            {
                Object = "list",
                FirstId = firstId,
                LastId = lastId,
                HasMore = hasMore,
            };
            foreach (var item in page)
            {
                result.Data.Add(item);
            }
            return Task.FromResult(result);
        }
    }

    /// <inheritdoc/>
    public override Task<IEnumerable<OutputItem?>> GetItemsAsync(
        IEnumerable<string> itemIds,
        PlatformContext context,
        CancellationToken cancellationToken = default)
    {
        var store = GetStore(context, cancellationToken);
        lock (store)
        {
            IEnumerable<OutputItem?> results = itemIds.Select(id => store.Items.TryGetValue(id, out var item) ? item : null).ToArray();
            return Task.FromResult(results);
        }
    }

    /// <inheritdoc/>
    public override Task<IEnumerable<string>> GetHistoryItemIdsAsync(
        string? previousResponseId,
        string? conversationId,
        int limit,
        PlatformContext context,
        CancellationToken cancellationToken = default)
    {
        var store = GetStore(context, cancellationToken);
        lock (store)
        {
            var uniqueIds = new List<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);

            // previousResponseId takes precedence so later responses are never included.
            if (previousResponseId is not null)
            {
                AppendResponseItemIds(store, previousResponseId, uniqueIds, seen);
            }
            else if (conversationId is not null && store.Conversations.TryGetValue(conversationId, out var responseIds))
            {
                foreach (var respId in responseIds)
                {
                    AppendResponseItemIds(store, respId, uniqueIds, seen);
                }
            }

            IEnumerable<string> result = limit switch
            {
                -1 => uniqueIds,
                <= 0 => Enumerable.Empty<string>(),
                _ => uniqueIds.TakeLast(limit),
            };
            return Task.FromResult(result);
        }
    }

    private static void AppendResponseItemIds(Store store, string responseId, List<string> uniqueIds, HashSet<string> seen)
    {
        if (store.HistoryItemIds.TryGetValue(responseId, out var historyIds))
        {
            AppendUnique(historyIds, uniqueIds, seen);
        }

        if (store.InputItemIds.TryGetValue(responseId, out var inputIds))
        {
            AppendUnique(inputIds, uniqueIds, seen);
        }

        if (store.OutputItemIds.TryGetValue(responseId, out var outputIds))
        {
            AppendUnique(outputIds, uniqueIds, seen);
        }
    }

    private static void AppendUnique(IEnumerable<string> ids, List<string> uniqueIds, HashSet<string> seen)
    {
        foreach (var id in ids)
        {
            if (seen.Add(id))
            {
                uniqueIds.Add(id);
            }
        }
    }

    private static string? GetItemId(OutputItem item)
        => string.IsNullOrEmpty(item.Id) ? null : item.Id;

    /// <summary>
    /// Extracts output items from <see cref="ResponseObject.OutputItems"/>, stores new ones in the item store,
    /// and updates the output item ID list for the response.
    /// </summary>
    private static void StoreOutputItems(Store store, ResponseObject response)
    {
        if (response.OutputItems.Count == 0)
        {
            return;
        }

        var outputIds = new List<string>();
        foreach (var item in response.OutputItems)
        {
            var id = GetItemId(item);
            if (id is not null)
            {
                store.Items[id] = item;
                outputIds.Add(id);
            }
        }

        if (outputIds.Count > 0)
        {
            store.OutputItemIds[response.Id] = outputIds;
        }
    }

    /// <summary>
    /// Adds input and output item IDs to the conversation if the response has a conversation ID.
    /// Called on <see cref="CreateResponseAsync"/>.
    /// </summary>
    private static void AddToConversation(Store store, ResponseObject response)
    {
        var conversationId = response.ConversationOptions?.ConversationId;
        if (conversationId is null)
        {
            return;
        }

        if (!store.Conversations.TryGetValue(conversationId, out var responseList))
        {
            responseList = new List<string>();
            store.Conversations.Add(conversationId, responseList);
        }
        lock (responseList)
        {
            if (!responseList.Contains(response.Id))
            {
                responseList.Add(response.Id);
            }
        }
    }

    // --- Cancellation ---

    /// <summary>
    /// Signals cancellation via the per-response <see cref="CancellationTokenSource"/>.
    /// </summary>
    public Task CancelResponseAsync(string responseId, CancellationToken cancellationToken = default)
    {
        if (_cancellationTokenSources.TryGetValue(responseId, out var cts))
        {
            try
            {
                cts.Cancel();
            }
            catch (ObjectDisposedException)
            {
                // Already disposed — no-op
            }
        }

        // Unknown ID or already cancelled — no-op (fire-and-forget)
        return Task.CompletedTask;
    }

    /// <summary>
    /// Returns a token linked to the per-response <see cref="CancellationTokenSource"/>.
    /// </summary>
    public Task<CancellationToken> GetResponseCancellationTokenAsync(
        string responseId, CancellationToken cancellationToken = default)
    {
        var cts = _cancellationTokenSources.GetOrAdd(responseId, _ => new CancellationTokenSource());
        return Task.FromResult(cts.Token);
    }

    // --- Eviction ---

    /// <summary>
    /// GC pass for per-response cancellation-token infrastructure. Once the TTL window has fully
    /// elapsed since the last event was emitted (i.e. the response reached terminal status), the
    /// per-response cancellation-token source is disposed.
    /// </summary>
    private void EvictExpired()
    {
        var now = _timeProvider.GetUtcNow();

        foreach (var (id, lastEmitted) in _lastEventEmittedAt)
        {
            var elapsed = now - lastEmitted;

            if (elapsed > _eventStreamTtl)
            {
                if (_cancellationTokenSources.TryRemove(id, out var cts))
                {
                    cts.Dispose();
                }

                _lastEventEmittedAt.TryRemove(id, out _);
            }
        }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        _evictionTimer.Dispose();

        foreach (var cts in _cancellationTokenSources.Values)
        {
            cts.Dispose();
        }
        _cancellationTokenSources.Clear();

        _partitions.Clear();
        _lastEventEmittedAt.Clear();
    }
}
