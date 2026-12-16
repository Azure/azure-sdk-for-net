// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Data.Cosmos.Interop;

namespace Azure.Data.Cosmos;

/// <summary>Reads one page at a time. Dispose when stopping early. An empty page need not be the last page.</summary>
public class CosmosFeedReader<T> : IDisposable
{
    private readonly FeedPagerState<T> _state;
    internal CosmosFeedReader(FeedPagerState<T> state) => _state = state;
    /// <summary>Whether another fetch is possible. For change feeds this indicates openness, not the availability of changes.</summary>
    public bool HasMoreResults => _state.More;
    /// <summary>Fetches a page with a fresh operation timeout, including first-page setup. Cancellation bounds the wait,
    /// not admitted native work. A pre-cancelled call does not advance the pager.</summary>
    public Task<CosmosFeedPage<T>> ReadNextAsync(CancellationToken cancellationToken = default) => _state.NextAsync(cancellationToken);
    /// <summary>Stops paging and releases the retained plan. Safe to call more than once.</summary>
    public void Dispose() => _state.Dispose();
}

/// <summary>A resumable query or change feed. Read many deliberately does not expose checkpoints.</summary>
public sealed class CosmosFeedPager<T> : CosmosFeedReader<T>
{
    private readonly FeedPagerState<T> _state;
    internal CosmosFeedPager(FeedPagerState<T> state) : base(state) => _state = state;
    /// <summary>Snapshots fetched progress without fetching another page. Resume with the same operation and scope.</summary>
    /// <remarks>Call after a fetch and before exhaustion or disposal. Unsupported query snapshots leave the pager usable.
    /// After an item query model-decoding failure, a supported snapshot skips the entire failed page.</remarks>
    public Task<string> GetContinuationTokenAsync(CancellationToken cancellationToken = default) => _state.CheckpointAsync(cancellationToken);
}

internal delegate ValueTask<NativeClientLease> FeedLease(CancellationToken token);
internal delegate Task<(IFeedCursor Cursor, CosmosFeedMetadata Setup)> FeedOpen(NativeCosmosClient native, FeedRequest spec, byte[] body, NativeFeedBudget budget);

internal sealed class FeedPagerState<T> : IDisposable
{
    private readonly FeedRequest _spec;
    private readonly FeedLease _lease;
    private readonly FeedOpen _open;
    private readonly Func<NativeCosmosClient, CancellationToken, NativeFeedBudget> _capture;
    private readonly Lazy<byte[]> _body;
    private readonly Func<BinaryData, T> _decode;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private volatile bool _done;
    private volatile NativeFeedBudget _active;
    private bool _converting;
    private IFeedCursor _cursor;

    internal FeedPagerState(FeedRequest spec, CosmosClient client, Func<BinaryData, T> decode)
        : this(spec, client.AcquireLeaseAsync, decode, NativeFeedScope.OpenAsync,
            (native, token) => native.CaptureFeedBudget(client.Options.Operation, spec.Operation, token)) { }

    internal FeedPagerState(FeedRequest spec, FeedLease lease, Func<BinaryData, T> decode, FeedOpen open = null,
        Func<NativeCosmosClient, CancellationToken, NativeFeedBudget> capture = null)
    {
        (_spec, _lease, _decode, _open, _capture) = (spec, lease, decode, open, capture);
        _body = new Lazy<byte[]>(spec.Validate);
    }

    internal bool More => !_done && _active is not { Abandoned: true };

    internal async Task<CosmosFeedPage<T>> NextAsync(CancellationToken token)
    {
        byte[] body = _body.Value;
        token.ThrowIfCancellationRequested();
        if (!More) throw new InvalidOperationException("Feed is closed or exhausted.");
        if (_spec.Kind == FeedKind.ReadMany && _spec.Selection.Identities.Length == 0)
        {
            // A valid empty selection consumes no budget, opens no cursor and returns exactly one page.
            await _gate.WaitAsync(token).ConfigureAwait(false);
            try
            {
                token.ThrowIfCancellationRequested();
                if (_done) throw new InvalidOperationException("Feed is closed or exhausted.");
                Finish();
                return new CosmosFeedPage<T>(Array.Empty<T>(), new CosmosFeedMetadata());
            }
            finally { _gate.Release(); }
        }
        return await CallAsync(token, false, (native, budget) => FetchAsync(native, body, budget), DecodeAsync).ConfigureAwait(false);
    }

    private async Task<NativeFeedPage> FetchAsync(NativeCosmosClient native, byte[] body, NativeFeedBudget budget)
    {
        CosmosFeedMetadata setup = null;
        try
        {
            if (_cursor == null) (_cursor, setup) = await _open(native, _spec, body, budget).ConfigureAwait(false);
            budget.Check();
            var page = await _cursor.NextAsync(budget).ConfigureAwait(false);
            budget.Check();
            page.Metadata.IncludeSetup(setup);
            return page;
        }
        catch (Exception ex) { NativeFeedScope.IncludeSetup(ex, setup); throw; }
    }

    private async Task<CosmosFeedPage<T>> DecodeAsync(NativeFeedPage page, NativeFeedBudget budget)
    {
        // User model constructors/converters can call Dispose on the pager or client. Do not hold
        // the cursor gate or a client lease here. The page no longer borrows native memory.
        bool success = false;
        try
        {
            T[] result = new T[page.Items.Length];
            for (int i = 0; i < result.Length; i++)
            {
                budget.Check();
                try { result[i] = _decode(page.Items[i]); }
                catch (JsonException ex) { throw new JsonException($"Could not decode feed item {i}.", ex); }
            }
            budget.Check();
            success = true;
            return new CosmosFeedPage<T>(result, page.Metadata);
        }
        catch (Exception ex)
        {
            ex.Data[nameof(CosmosFeedMetadata)] = page.Metadata;
            throw;
        }
        finally
        {
            await _gate.WaitAsync().ConfigureAwait(false);
            try
            {
                _converting = false;
                if (!success && _spec.Kind == FeedKind.Items && !budget.Expired) _done = true; // checkpoint still allowed
                else if (!success || page.End) Finish();
                _active = null;
            }
            finally { _gate.Release(); }
        }
    }

    internal async Task<string> CheckpointAsync(CancellationToken token)
    {
        _ = _body.Value;
        token.ThrowIfCancellationRequested();
        if (_active is { Abandoned: true } || _cursor == null || _spec.Kind == FeedKind.ReadMany)
            throw new InvalidOperationException("Checkpoint requires an open resumable cursor.");
        return await CallAsync(token, true, (_, budget) => _cursor.CheckpointAsync(budget),
            static (value, _) => Task.FromResult(value)).ConfigureAwait(false);
    }

    private async Task<TResult> CallAsync<TNative, TResult>(CancellationToken token, bool checkpoint,
        Func<NativeCosmosClient, NativeFeedBudget, Task<TNative>> submit, Func<TNative, NativeFeedBudget, Task<TResult>> convert)
    {
        var lease = await _lease(token).ConfigureAwait(false);
        var native = lease.Native;
        NativeFeedBudget budget;
        try
        {
            // Capturing can race client shutdown; it must use the leased runtime. Management
            // checkpoints only copy a service token and, like Go, use the caller token alone.
            token.ThrowIfCancellationRequested();
            budget = checkpoint && _spec.Management || _capture == null ? new(token) : _capture(native, token);
        }
        catch { lease.Dispose(); throw; }
        return await budget.WaitAsync(RunAsync()).ConfigureAwait(false);

        async Task<TResult> RunAsync()
        {
            using var ownedBudget = budget;
            TNative value;
            using (lease)
            {
                await budget.EnterAsync(_gate).ConfigureAwait(false);
                try
                {
                    budget.Check();
                    if (_converting || (checkpoint ? _cursor == null : _done)) throw new InvalidOperationException("Feed is closed, exhausted, or converting a page.");
                    _active = budget;
                    try
                    {
                        value = await submit(native, budget).ConfigureAwait(false);
                        budget.Check();
                        _converting = !checkpoint;
                    }
                    catch (NativeOperationException ex) when (checkpoint && _spec.Kind == FeedKind.Items && !budget.Expired && ex.HttpStatusCode == 400 &&
                        ex.SubStatusCode is 20117 or 20124 && ex.Data[nameof(CosmosFeedMetadata)] is not CosmosFeedMetadata { FromWire: true })
                    {
                        throw; // Unsupported planner snapshot, not a cursor failure.
                    }
                    catch
                    {
                        if (!budget.Expired || budget.Abandoned) Finish();
                        throw;
                    }
                    finally { if (!_converting) _active = null; }
                }
                finally { _gate.Release(); }
            }
            return await convert(value, budget).ConfigureAwait(false);
        }
    }

    private void Finish()
    {
        _done = true;
        _cursor?.Dispose();
        _cursor = null;
    }

    public void Dispose()
    {
        _gate.Wait();
        try { Finish(); }
        finally { _gate.Release(); }
    }
}

internal static class FeedWait
{
    // The core task retains the lease and releases late native results even when nobody is waiting.
    internal static async Task<T> Run<T>(Task<T> work, CancellationToken token)
    {
        try { return await work.WaitAsync(token).ConfigureAwait(false); }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            _ = work.ContinueWith(static t => { _ = t.Exception; }, CancellationToken.None,
                TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
            throw;
        }
    }
}