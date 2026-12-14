// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Data.Cosmos.Interop;
using NUnit.Framework;

namespace Azure.Data.Cosmos.Tests;

public class FeedParityTests
{
    [Test]
    public void QueryParametersAreSnapshotsAndReplacementPreservesOrder()
    {
        int[] mutable = { 1, 2 };
        var json = SerializationTestContext.Default;
        var q = new CosmosQuery("SELECT VALUE @x").WithParameter("@x", mutable, json.Int32Array).WithParameter("@y", true, json.Boolean);
        mutable[0] = 9;
        var changed = q.WithParameter("@x", "value", json.String);
        using var a = JsonDocument.Parse(q.Encode());
        using var b = JsonDocument.Parse(changed.Encode());
        Assert.That(a.RootElement.GetProperty("parameters")[0].GetProperty("value")[0].GetInt32(), Is.EqualTo(1));
        Assert.That(b.RootElement.GetProperty("parameters")[0].GetProperty("value").GetString(), Is.EqualTo("value"));
        Assert.That(b.RootElement.GetProperty("parameters")[1].GetProperty("name").GetString(), Is.EqualTo("@y"));
        Assert.Throws<ArgumentException>(() => q.WithParameter("@x y", 1, json.Int32));
    }

    [Test]
    public void RangesRoundTripWithGoAndComparePointsAndAdjacentIntervals()
    {
        const string wire = "{\"Range\":{\"min\":\"\",\"max\":\"FF\",\"isMinInclusive\":true,\"isMaxInclusive\":false}}";
        string encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(wire));
        var full = CosmosFeedRange.Parse(encoded);
        var left = new CosmosFeedRange("", "0a00");
        var right = new CosmosFeedRange("0A", "ff");
        var point = new CosmosFeedRange("0a0000", "0A");
        Assert.Multiple(() =>
        {
            Assert.That(full.ToString(), Is.EqualTo(encoded));
            Assert.That(left.Overlaps(right), Is.False);
            Assert.That(point.IsSubsetOf(right), Is.True);
            Assert.That(point.Overlaps(left), Is.False);
            Assert.That(right.IsSubsetOf(point), Is.False);
            Assert.That(right.IsSubsetOf(full), Is.True);
            Assert.Throws<FormatException>(() => CosmosFeedRange.Parse(encoded + "\n"));
            Assert.Throws<FormatException>(() => CosmosFeedRange.Parse(Convert.ToBase64String(Encoding.UTF8.GetBytes(wire.Replace("\"max\":", "\"max\":\"EE\",\"max\":")))));
            Assert.Throws<FormatException>(() => new CosmosFeedRange("80", "10"));
        });
    }

    [Test]
    public void ReadManySelectionOwnsInputAndRequiresFilterForParameters()
    {
        var input = new[] { new CosmosItemIdentity(default, "before") };
        var original = CosmosReadManySelection.ForItems(input);
        input[0] = new CosmosItemIdentity(default, "after");
        var invalid = original.WithParameter("@n", 1, SerializationTestContext.Default.Int32);
        Assert.That(original.Identities[0].Id, Is.EqualTo("before"));
        Assert.Throws<ArgumentException>(invalid.Validate);
        Assert.DoesNotThrow(invalid.WithFilter("c.n = @n").Validate);
        Assert.That(original.Parameters, Is.Empty);
        Assert.That(CosmosReadManySelection.ForPartitions().Partitions, Is.True);
    }

    [Test]
    public void RequestLayoutMatchesPinned64BitHeader()
    {
        if (IntPtr.Size != 8) Assert.Ignore("Sizes are for the pinned 64-bit driver.");
        Assert.Multiple(() =>
        {
            Assert.That(NativeCosmosClient.FeedCursorRequestVersion, Is.EqualTo(2));
            Assert.That(NativeCosmosClient.FeedReadManyRequestVersion, Is.EqualTo(1));
            Assert.That(Marshal.SizeOf<NativeMethods.OperationRequest>(), Is.EqualTo(232));
            Assert.That(Marshal.SizeOf<NativeFeedAbi.CursorRequest>(), Is.EqualTo(280));
            Assert.That(Marshal.SizeOf<NativeFeedAbi.ReadManyRequest>(), Is.EqualTo(312));
            Assert.That(Marshal.SizeOf<NativeFeedAbi.CursorCompletion>(), Is.EqualTo(176));
            Assert.That(Marshal.OffsetOf<NativeFeedAbi.CursorRequest>(nameof(NativeFeedAbi.CursorRequest.ChangeMode)).ToInt32(), Is.EqualTo(240));
            Assert.That(Marshal.OffsetOf<NativeFeedAbi.CursorCompletion>(nameof(NativeFeedAbi.CursorCompletion.Result)).ToInt32(), Is.EqualTo(120));
        });
    }

    [TestCase(3, 10, 0, 0)]
    [TestCase(11, 0, 20, 0)]
    [TestCase(17, 0, 0, 30)]
    public void WireRequestUsesOnlyOneScopeAndPreservesPagingOptions(int kind, int account, int database, int container)
    {
        using var arena = new NativeArena();
        var spec = new FeedRequest { Kind = (FeedKind)kind, Token = "opaque", Size = 0, FanOut = 7, IndexMetrics = false, QueryMetrics = true };
        NativeMethods.OperationRequest op = NativeCosmosClient.BuildFeedOperation(arena, spec, "{}"u8.ToArray(), 10, 20, 30, 0);
        Assert.Multiple(() =>
        {
            Assert.That(op.Kind, Is.EqualTo(kind));
            Assert.That(op.Account, Is.EqualTo((nint)account));
            Assert.That(op.Database, Is.EqualTo((nint)database));
            Assert.That(op.Container, Is.EqualTo((nint)container));
            Assert.That(op.MaxItemCount, Is.EqualTo(-1));
            Assert.That(op.MaxFanOut, Is.EqualTo(7));
            Assert.That(op.PopulateIndexMetrics, Is.EqualTo(1));
            Assert.That(op.PopulateQueryMetrics, Is.EqualTo(2));
            Assert.That(NativeFeedDecoder.Text(op.ContinuationToken), Is.EqualTo("opaque"));
        });
    }

    [Test]
    public void ScopedRangeUsesNonNullEmptyBoundWithoutLogicalKey()
    {
        using var arena = new NativeArena();
        var spec = new FeedRequest { Kind = FeedKind.Change, Scope = CosmosFeedScope.ForFeedRange(new CosmosFeedRange("", "FF")) };
        var op = NativeCosmosClient.BuildFeedOperation(arena, spec, null, 0, 0, 30, 0);
        var bounds = Marshal.PtrToStructure<NativeFeedAbi.Range>(op.FeedRange);
        Assert.That(bounds.Min.Data, Is.Not.EqualTo(IntPtr.Zero));
        Assert.That(NativeFeedDecoder.Text(bounds.Min), Is.Empty);
        Assert.That(NativeFeedDecoder.Text(bounds.Max), Is.EqualTo("FF"));
        Assert.That(op.PartitionKeyComponents, Is.EqualTo(IntPtr.Zero));
    }

    [TestCase("Databases")]
    [TestCase("DocumentCollections")]
    [TestCase("Offers")]
    public void ManagementResponsesRequireTheirOwnArray(string envelope)
    {
        var items = NativeFeedDecoder.Envelope(BinaryData.FromString($"{{\"{envelope}\":[{{\"id\":\"x\"}}]}}"), envelope);
        Assert.That(items.Single().ToString(), Is.EqualTo("{\"id\":\"x\"}"));
        Assert.Throws<JsonException>(() => NativeFeedDecoder.Envelope(BinaryData.FromString("{\"Documents\":[]}"), envelope));
        Assert.Throws<JsonException>(() => NativeFeedDecoder.Envelope(BinaryData.FromString($"{{\"{envelope}\":null}}"), envelope));
    }

    [Test]
    public void NativePageCopiesAllBorrowedItemBuffersAndRequiresExplicitEnd()
    {
        using var items = new Block(Marshal.SizeOf<NativeMethods.StringView>() * 2);
        using var record = new Block(Marshal.SizeOf<NativeFeedAbi.CursorCompletion>());
        NativeFeedPage page;
        using (var data = new Block(2))
        {
            Marshal.Copy("12"u8.ToArray(), 0, data.Pointer, 2);
            for (int i = 0; i < 2; i++)
                Marshal.StructureToPtr(new NativeMethods.StringView { Data = data.Pointer + i, Length = 1 }, items.Pointer + i * Marshal.SizeOf<NativeMethods.StringView>(), false);
            var c = Completion(2, 2);
            c.ItemCount = 2;
            c.Items = items.Pointer;
            Marshal.StructureToPtr(c, record.Pointer, false);
            page = NativeFeedDecoder.Page(record.Pointer, "Documents", false);
            Marshal.WriteByte(data.Pointer, 0, (byte)'9');
        }
        Assert.That(page.Items.Select(x => x.ToString()), Is.EqualTo(new[] { "1", "2" }));
        Assert.That(page.End, Is.False);
        Marshal.StructureToPtr(Completion(4, 0), record.Pointer, false);
        Assert.That(NativeFeedDecoder.Page(record.Pointer, "Documents", false).End, Is.True);
        Assert.Throws<FormatException>(() => NativeFeedDecoder.Page(record.Pointer, "Documents", true));
        var bad = Completion(2, 2);
        bad.ItemCount = 1;
        Marshal.StructureToPtr(bad, record.Pointer, false);
        Assert.Throws<FormatException>(() => NativeFeedDecoder.Page(record.Pointer, "Documents", false));
    }

    [Test]
    public void IdleChangeFeedIsPollableAndEnvelopeDecodingRejectsPlainDocuments()
    {
        using var record = new Block(Marshal.SizeOf<NativeFeedAbi.CursorCompletion>());
        var idle = Completion(2, 0);
        idle.Common.HttpStatusCode = 304;
        Marshal.StructureToPtr(idle, record.Pointer, false);
        var page = NativeFeedDecoder.Page(record.Pointer, "Documents", true);
        Assert.That(page.End, Is.False);
        Assert.That(page.Items, Is.Empty);
        Assert.That(page.Metadata.StatusCode, Is.EqualTo(304));
        var typeInfo = SerializationTestContext.Default.NullableIntChange;
        var change = CosmosChangeFeedItem<int?>.Decode(BinaryData.FromString("{\"previous\":3,\"metadata\":{\"operationType\":\"delete\",\"lsn\":9}}"), typeInfo);
        Assert.That(change.Current, Is.Null);
        Assert.That(change.Previous, Is.EqualTo(3));
        Assert.That(change.Metadata.Lsn, Is.EqualTo(9));
        Assert.Throws<JsonException>(() => CosmosChangeFeedItem<int?>.Decode(BinaryData.FromString("{\"id\":\"a\"}"), typeInfo));
        Assert.That(CosmosChangeFeedStartFrom.FromTime(new DateTimeOffset(2025, 1, 1, 2, 0, 0, TimeSpan.FromHours(2))).Timestamp, Is.EqualTo("2025-01-01T00:00:00Z"));
    }

    [Test]
    public async Task EmptyReadManyNeverAcquiresTransport()
    {
        var spec = new FeedRequest { Kind = FeedKind.ReadMany, Selection = CosmosReadManySelection.ForItems() };
        using var state = new FeedPagerState<int>(spec, (out NativeCosmosClient _) => throw new AssertionException("Unexpected native open"), Decode);
        Assert.That((await state.NextAsync(default)).Items, Is.Empty);
        Assert.That(state.More, Is.False);
    }

    [Test]
    public async Task EmptyQueryPageAndUnsupportedCheckpointDoNotExhaustCursor()
    {
        var cursor = new TestCursor();
        using var state = QueryState(cursor);
        Assert.CatchAsync<OperationCanceledException>(async () => await state.NextAsync(new CancellationToken(true)));
        Assert.That(cursor.Reads, Is.Zero);
        Assert.ThrowsAsync<InvalidOperationException>(async () => await state.CheckpointAsync(default));
        Assert.That((await state.NextAsync(default)).Items, Is.Empty);
        Assert.That(state.More, Is.True);
        cursor.CheckpointError = new NativeOperationException("checkpoint", (400 << 16) | 20124, 400, null);
        Assert.ThrowsAsync<NativeOperationException>(async () => await state.CheckpointAsync(default));
        Assert.That(state.More, Is.True);
        cursor.Page = new NativeFeedPage(Array.Empty<BinaryData>(), new CosmosFeedMetadata(), true);
        await state.NextAsync(default);
        Assert.That(state.More, Is.False);
        Assert.That(cursor.Disposals, Is.EqualTo(1));
    }

    [Test]
    public async Task FailedModelConversionRetainsCheckpointButForbidsMoreReads()
    {
        var cursor = new TestCursor { Page = new NativeFeedPage(new[] { BinaryData.FromString("false") }, new CosmosFeedMetadata { RequestCharge = 2 }) };
        using var state = QueryState(cursor);
        var error = Assert.ThrowsAsync<JsonException>(async () => await state.NextAsync(default));
        Assert.That(((CosmosFeedMetadata)error.Data[nameof(CosmosFeedMetadata)]).RequestCharge, Is.EqualTo(5));
        Assert.That(state.More, Is.False);
        Assert.That(await state.CheckpointAsync(default), Is.EqualTo("checkpoint"));
        Assert.ThrowsAsync<InvalidOperationException>(async () => await state.NextAsync(default));
        state.Dispose();
        Assert.That(cursor.Disposals, Is.EqualTo(1));
    }

    [Test]
    public async Task CancellationAbandonsWaitButRetainsLeaseUntilDelivery()
    {
        var delivered = new TaskCompletionSource<NativeFeedPage>(TaskCreationOptions.RunContinuationsAsynchronously);
        var released = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var cursor = new TestCursor { Pending = delivered.Task };
        using var state = QueryState(cursor, () => released.TrySetResult(true));
        using var cancel = new CancellationTokenSource();
        Task<CosmosFeedPage<int>> wait = state.NextAsync(cancel.Token);
        cancel.Cancel();
        try
        {
            Assert.CatchAsync<OperationCanceledException>(async () => await wait);
            Assert.That(released.Task.IsCompleted, Is.False);
            Assert.That(cursor.Disposals, Is.Zero);
        }
        finally { delivered.TrySetResult(cursor.Page); }
        await released.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.That(cursor.Disposals, Is.EqualTo(1));
        Assert.That(state.More, Is.False);
    }

    private static int Decode(BinaryData data) => data.ToObjectFromJson(SerializationTestContext.Default.Int32);
    private static FeedPagerState<int> QueryState(TestCursor cursor, Action release = null) => new(
        new FeedRequest { Kind = FeedKind.Items, Scope = CosmosFeedScope.FullContainer, Query = new CosmosQuery("SELECT VALUE 1") },
        (out NativeCosmosClient native) => { native = null; return new Lease(release); }, Decode,
        (_, _, _, _) => Task.FromResult(((IFeedCursor)cursor, new CosmosFeedMetadata { RequestCharge = 3 })));

    private static NativeFeedAbi.CursorCompletion Completion(uint result, uint body) => new()
    {
        Version = 1, Size = (uint)Marshal.SizeOf<NativeFeedAbi.CursorCompletion>(), Result = result, BodyKind = body,
    };

    private sealed class Lease(Action release) : IDisposable { public void Dispose() => release?.Invoke(); }
    private sealed class Block(int size) : IDisposable
    {
        internal nint Pointer { get; } = Marshal.AllocHGlobal(size);
        public void Dispose() => Marshal.FreeHGlobal(Pointer);
    }

    private sealed class TestCursor : IFeedCursor
    {
        internal NativeFeedPage Page = new(Array.Empty<BinaryData>(), new CosmosFeedMetadata());
        internal Task<NativeFeedPage> Pending;
        internal Exception CheckpointError;
        internal int Reads, Disposals;
        public Task<NativeFeedPage> NextAsync() { Reads++; return Pending ?? Task.FromResult(Page); }
        public Task<string> CheckpointAsync() => CheckpointError == null ? Task.FromResult("checkpoint") : Task.FromException<string>(CheckpointError);
        public void Dispose() => Disposals++;
    }
}