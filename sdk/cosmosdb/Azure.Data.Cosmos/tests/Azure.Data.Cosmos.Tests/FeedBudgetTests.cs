// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Data.Cosmos.Interop;
using NUnit.Framework;

namespace Azure.Data.Cosmos.Tests;

public class FeedBudgetTests
{
    private static readonly TimeSpan Watchdog = TimeSpan.FromSeconds(8);
    private static NativeFeedPage Page() => new([], new CosmosFeedMetadata());

    [TestCase(17, false)]
    [TestCase(0, false)]
    [TestCase(-1, false)]
    [TestCase(3, false)]
    [TestCase(11, false)]
    [TestCase(17, true)]
    [TestCase(0, true)]
    public async Task ResolvedDeadlineAbandonsOnlyTheWait(int kind, bool checkpoint)
    {
        var cursor = new Cursor();
        var page = new TaskCompletionSource<NativeFeedPage>(TaskCreationOptions.RunContinuationsAsynchronously);
        var position = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        var spec = Spec((FeedKind)kind);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        bool blocking = false;
        int captures = 0;
        using var state = new FeedPagerState<int>(spec,
            (out NativeCosmosClient native) => { native = null; return new Lease(() => { if (blocking) release.TrySetResult(); }); },
            _ => 0, (_, _, _, _) => Task.FromResult(((IFeedCursor)cursor, (CosmosFeedMetadata)null)),
            (_, token) => { ++captures; return new NativeFeedBudget(token, blocking ? 80 : -1); });
        await state.NextAsync(default);
        blocking = true;
        cursor.Read = () => page.Task;
        cursor.Position = () => position.Task;
        Task wait = checkpoint ? state.CheckpointAsync(default) : state.NextAsync(default);
        try
        {
            Task finished = await Task.WhenAny(wait, Task.Delay(Watchdog));
            Assert.That(finished, Is.SameAs(wait));
            Assert.ThrowsAsync<TimeoutException>(async () => await wait);
            Assert.That(state.More, Is.False);
            Assert.That(captures, Is.EqualTo(2));
            Assert.That(cursor.Disposals, Is.Zero);
            Assert.That(release.Task.IsCompleted, Is.False);
            Assert.ThrowsAsync<InvalidOperationException>(async () => await state.NextAsync(default));
            Assert.ThrowsAsync<InvalidOperationException>(async () => await state.CheckpointAsync(default));
        }
        finally { page.TrySetResult(Page()); position.TrySetResult("late"); }
        await release.Task.WaitAsync(Watchdog);
        Assert.That(cursor.Disposals, Is.EqualTo(1));
        Assert.That(cursor.Reads, Is.EqualTo(checkpoint ? 1 : 2));
        Assert.That(cursor.Checkpoints, Is.EqualTo(checkpoint ? 1 : 0));
    }

    [TestCase(true)]
    [TestCase(false)]
    public async Task AbandoningQueuedCallDoesNotAdvanceOrCloseActiveCursor(bool useCallerToken)
    {
        var cursor = new Cursor();
        var page = new TaskCompletionSource<NativeFeedPage>(TaskCreationOptions.RunContinuationsAsynchronously);
        cursor.Read = () => page.Task;
        int calls = 0;
        using var cancel = new CancellationTokenSource();
        using var state = new FeedPagerState<int>(Spec(FeedKind.Items), NoopLease, _ => 0,
            (_, _, _, _) => Task.FromResult(((IFeedCursor)cursor, (CosmosFeedMetadata)null)),
            (_, token) => new NativeFeedBudget(token, ++calls == 2 && !useCallerToken ? 80 : -1));
        var first = state.NextAsync(default);
        var queued = state.CheckpointAsync(cancel.Token);
        try
        {
            if (useCallerToken) cancel.Cancel();
            Assert.That(await Task.WhenAny(queued, Task.Delay(Watchdog)), Is.SameAs(queued));
            if (useCallerToken) Assert.CatchAsync<OperationCanceledException>(async () => await queued);
            else Assert.ThrowsAsync<TimeoutException>(async () => await queued);
            Assert.That(state.More, Is.True);
        }
        finally { page.TrySetResult(Page()); }
        await first;
        Assert.That(await state.CheckpointAsync(default), Is.EqualTo("position"));
        Assert.That(cursor.Checkpoints, Is.EqualTo(1));
        Assert.That(cursor.Reads, Is.EqualTo(1));
        Assert.That(cursor.Disposals, Is.Zero);
    }

    [Test]
    public async Task CancelAfterLeaseBeforeSubmitDoesNotDestroyProgress()
    {
        using var cancel = new CancellationTokenSource();
        var cursor = new Cursor();
        int captures = 0;
        using var state = new FeedPagerState<int>(Spec(FeedKind.Items), NoopLease, _ => 0,
            (_, _, _, _) => Task.FromResult(((IFeedCursor)cursor, (CosmosFeedMetadata)null)), (_, token) =>
            {
                if (++captures == 2) cancel.Cancel();
                return new NativeFeedBudget(token);
            });
        await state.NextAsync(default);
        Assert.CatchAsync<OperationCanceledException>(async () => await state.NextAsync(cancel.Token));
        Assert.That(await state.CheckpointAsync(default), Is.EqualTo("position"));
        Assert.That(cursor.Reads, Is.EqualTo(1));
        Assert.That(cursor.Disposals, Is.Zero);
    }

    [Test]
    public async Task OpenCompletedAfterCancellationIsClosedWithoutFirstNext()
    {
        using var cancel = new CancellationTokenSource();
        var cursor = new Cursor();
        var opened = new TaskCompletionSource<(IFeedCursor, CosmosFeedMetadata)>(TaskCreationOptions.RunContinuationsAsynchronously);
        var released = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var state = new FeedPagerState<int>(Spec(FeedKind.Change),
            (out NativeCosmosClient native) => { native = null; return new Lease(() => released.TrySetResult()); }, _ => 0,
            (_, _, _, budget) => { budget.Admit(); return opened.Task; });
        var first = state.NextAsync(cancel.Token);
        cancel.Cancel();
        try
        {
            Assert.CatchAsync<OperationCanceledException>(async () => await first);
            Assert.That(state.More, Is.False);
            Assert.That(released.Task.IsCompleted, Is.False);
        }
        finally { opened.TrySetResult((cursor, null)); }
        await released.Task.WaitAsync(Watchdog);
        Assert.That(cursor.Reads, Is.Zero);
        Assert.That(cursor.Disposals, Is.EqualTo(1));
    }

    [Test]
    public async Task ManagementCheckpointCopiesEvenEmptyContinuationWithoutAnotherBudget()
    {
        var cursor = new Cursor { Position = () => Task.FromResult(string.Empty) };
        int captures = 0;
        using var state = new FeedPagerState<int>(Spec(FeedKind.Containers), NoopLease, _ => 0,
            (_, _, _, _) => Task.FromResult(((IFeedCursor)cursor, (CosmosFeedMetadata)null)),
            (_, token) => { ++captures; return new NativeFeedBudget(token); });
        Assert.ThrowsAsync<InvalidOperationException>(async () => await state.CheckpointAsync(default));
        await state.NextAsync(default);
        Assert.CatchAsync<OperationCanceledException>(async () => await state.CheckpointAsync(new CancellationToken(true)));
        Assert.That(await state.CheckpointAsync(default), Is.Empty);
        Assert.That(captures, Is.EqualTo(1));
        Assert.That(cursor.Reads, Is.EqualTo(1));
        Assert.That(state.More, Is.True);
    }

    [TestCase(true)]
    [TestCase(false)]
    public async Task EmptyReadManyValidatesOptionsButNeverCapturesOrOpens(bool partitions)
    {
        var selection = partitions ? CosmosReadManySelection.ForPartitions() : CosmosReadManySelection.ForItems();
        FeedPagerState<int> Empty(CosmosOperationOptions operation) => new(
            new FeedRequest { Kind = FeedKind.ReadMany, Selection = selection, Operation = operation },
            (out NativeCosmosClient _) => throw new AssertionException("Unexpected native execution"), _ => 0);
        using var invalid = Empty(new() { EndToEndTimeout = TimeSpan.FromTicks(-1) });
        Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () => await invalid.NextAsync(default));
        using var empty = Empty(new() { EndToEndTimeout = TimeSpan.Zero });
        Assert.CatchAsync<OperationCanceledException>(async () => await empty.NextAsync(new CancellationToken(true)));
        Assert.That(empty.More, Is.True);
        Assert.That((await empty.NextAsync(default)).Items, Is.Empty);
        Assert.That(empty.More, Is.False);
        Assert.ThrowsAsync<InvalidOperationException>(async () => await empty.NextAsync(default));
    }

    private static FeedRequest Spec(FeedKind kind) => new()
    {
        Kind = kind, Query = new CosmosQuery("SELECT * FROM c"), Scope = CosmosFeedScope.FullContainer,
        Start = CosmosChangeFeedStartFrom.Now, Mode = CosmosChangeFeedMode.LatestVersion,
        Selection = CosmosReadManySelection.ForPartitions(new CosmosPartitionKey("pk")),
    };

    private static IDisposable NoopLease(out NativeCosmosClient native) { native = null; return new Lease(null); }
    private sealed class Lease(Action release) : IDisposable { public void Dispose() => release?.Invoke(); }
    private sealed class Cursor : IFeedCursor
    {
        internal int Reads, Checkpoints, Disposals;
        internal Func<Task<NativeFeedPage>> Read = () => Task.FromResult(Page());
        internal Func<Task<string>> Position = () => Task.FromResult("position");
        public Task<NativeFeedPage> NextAsync() { ++Reads; return Read(); }
        public Task<string> CheckpointAsync() { ++Checkpoints; return Position(); }
        public void Dispose() => ++Disposals;
    }
}