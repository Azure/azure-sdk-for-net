// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Azure.Data.Cosmos.Interop;

// One public call, never one cursor. A snapshot contains an absolute Rust deadline.
// A singleton setup read can borrow it, but cursor open would retain it across pages.
internal sealed class NativeFeedBudget(CancellationToken token, long milliseconds = -1) : IDisposable
{
    private const long MaxTimerMs = uint.MaxValue - 1L;
    private readonly long _start = Stopwatch.GetTimestamp();
    private nint _snapshot;
    private volatile bool _admitted;

    internal nint Snapshot => _snapshot;
    private long Remaining => milliseconds < 0 ? -1 : Math.Max(0, milliseconds - Stopwatch.GetElapsedTime(_start).Ticks / TimeSpan.TicksPerMillisecond);
    internal bool Expired => token.IsCancellationRequested || Remaining == 0;
    internal bool Abandoned => _admitted && Expired;

    internal static NativeFeedBudget Capture(nint runtime, CosmosOperationOptions client, CosmosOperationOptions request, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        using var arena = new NativeArena();
        NativeMethods.OperationRequest defaults = default, overrides = default;
        arena.SetOptions(ref defaults, client);
        arena.SetOptions(ref overrides, request);
        int status = NativeMethods.OperationOptionsSnapshotCreate(runtime, defaults.Options, overrides.Options, out nint snapshot, out long timeout);
        NativeFeedDecoder.ThrowStatus(status, "capturing feed operation options");
        if (snapshot == 0) throw new InvalidOperationException("Missing native feed options snapshot.");
        return new NativeFeedBudget(token, timeout) { _snapshot = snapshot };
    }

    internal void Check()
    {
        token.ThrowIfCancellationRequested();
        if (Remaining == 0) throw new TimeoutException("The feed call deadline expired.");
    }

    internal void Admit()
    {
        Check();
        _admitted = true;
    }

    // Check inside the queue lock, after request preparation and immediately before native admission.
    internal FeedSubmit Guard(FeedSubmit submit) => (nint queue, nint cookie, out int status) =>
    {
        Admit();
        return submit(queue, cookie, out status);
    };

    internal async Task EnterAsync(SemaphoreSlim gate)
    {
        while (true)
        {
            Check();
            long remaining = Remaining;
            if (remaining < 0) { await gate.WaitAsync(token).ConfigureAwait(false); return; }
            // SemaphoreSlim's timeout overload takes a signed 32-bit millisecond interval.
            if (await gate.WaitAsync((int)Math.Min(int.MaxValue, remaining), token).ConfigureAwait(false)) return;
        }
    }

    internal async Task<T> WaitAsync<T>(Task<T> work)
    {
        try
        {
            while (!work.IsCompleted)
            {
                long remaining = Remaining;
                if (remaining < 0) return await work.WaitAsync(token).ConfigureAwait(false);
                try { return await work.WaitAsync(TimeSpan.FromMilliseconds(Math.Min(remaining, MaxTimerMs)), token).ConfigureAwait(false); }
                catch (TimeoutException) when (remaining > MaxTimerMs && !work.IsCompleted) { }
            }
            return await work.ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is TimeoutException or OperationCanceledException)
        {
            // The core, not this waiter, still owns the gate, lease, cursor and snapshot.
            _ = work.ContinueWith(static t => { _ = t.Exception; }, CancellationToken.None,
                TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
            throw;
        }
    }

    public void Dispose()
    {
        nint snapshot = Interlocked.Exchange(ref _snapshot, 0);
        if (snapshot != 0) NativeMethods.OperationOptionsSnapshotFree(snapshot);
    }
}

internal sealed partial class NativeCosmosClient
{
    internal NativeFeedBudget CaptureFeedBudget(CosmosOperationOptions client, CosmosOperationOptions request, CancellationToken token) =>
        NativeFeedBudget.Capture(_runtime, client, request, token);
}