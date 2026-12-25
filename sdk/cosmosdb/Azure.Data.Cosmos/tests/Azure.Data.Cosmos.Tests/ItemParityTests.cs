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

public class ItemParityTests
{
    [Test]
    public void KeysPreserveTypeOrderAndDoNotModifySharedPrefixes()
    {
        using var arena = new NativeArena();
        var request = new NativeMethods.OperationRequest { PartitionKey = (nint)99 };
        var prefix = new CosmosPartitionKey("租戶");
        var key = prefix.Append(-12.5).Append(false);
        var other = prefix.Append(true).AppendNone();
        arena.SetPartitionKey(ref request, key);
        Assert.That(request.PartitionKey, Is.EqualTo(IntPtr.Zero));
        Assert.That(request.PartitionKeyLength, Is.EqualTo((nuint)3));
        Assert.That(Component(request, 0).Kind, Is.Zero);
        Assert.That(NativeFeedDecoder.Text(Component(request, 0).Value.StringValue), Is.EqualTo("租戶"));
        Assert.That(Component(request, 1).Kind, Is.EqualTo(1));
        Assert.That(Component(request, 1).Value.NumberValue, Is.EqualTo(-12.5));
        Assert.That(Component(request, 2).Kind, Is.EqualTo(2));
        Assert.That(Component(request, 2).Value.BoolValue, Is.Zero);
        arena.SetPartitionKey(ref request, other);
        Assert.That(Component(request, 1).Value.BoolValue, Is.EqualTo(1));
        Assert.That(Component(request, 2).Kind, Is.EqualTo(4));
        Assert.That(prefix.Count, Is.EqualTo(1));
        Assert.That(key, Is.EqualTo(new CosmosPartitionKey("租戶").Append(-12.5).Append(false)));
        Assert.Throws<InvalidOperationException>(() => key.AppendNull());
        Assert.Throws<ArgumentOutOfRangeException>(() => new CosmosPartitionKey(double.NaN));
        Assert.Throws<EncoderFallbackException>(() => new CosmosPartitionKey("\udc00"));
    }

    [Test]
    public void UnsetUndefinedNullAndEmptyStringAreDifferentOnTheWireAndInFeedScopes()
    {
        using var arena = new NativeArena();
        NativeMethods.OperationRequest r = default;
        foreach (var (key, kind) in new[] { (CosmosPartitionKey.None, 4), (CosmosPartitionKey.Null, 3), (new CosmosPartitionKey(""), 0) })
        {
            var scope = CosmosFeedScope.ForPartitionKey(key);
            Assert.DoesNotThrow(() => NativeCosmosClient.ValidateFeedKey(scope.Key));
            arena.SetPartitionKey(ref r, key);
            Assert.That(r.PartitionKeyLength, Is.EqualTo((nuint)1));
            Assert.That(Component(r, 0).Kind, Is.EqualTo(kind));
            if (kind == 0) Assert.That(Component(r, 0).Value.StringValue.Data, Is.Not.EqualTo(IntPtr.Zero));
        }
        arena.SetPartitionKey(ref r, CosmosPartitionKey.Unset);
        Assert.That(r.PartitionKeyComponents, Is.EqualTo(IntPtr.Zero));
        Assert.That(r.PartitionKeyLength, Is.EqualTo((nuint)0));
        Assert.Throws<ArgumentException>(() => NativeCosmosClient.ValidateFeedKey(CosmosPartitionKey.Unset));
        Assert.Throws<ArgumentException>(() => new NativeItemRequest(ItemKind.Read, "id", new CosmosPartitionKey(), null));
        Assert.Throws<ArgumentNullException>(() => new NativeItemRequest(ItemKind.Read, "id", null, null));
    }

    private static NativeMethods.PartitionKeyComponent Component(NativeMethods.OperationRequest r, int index) =>
        Marshal.PtrToStructure<NativeMethods.PartitionKeyComponent>(r.PartitionKeyComponents + index * Marshal.SizeOf<NativeMethods.PartitionKeyComponent>());

    [Test]
    public void KeyStringsAreCountedUtf8AndPreserveEmbeddedNulInFeedAndItemRequests()
    {
        const string text = "租\0😀";
        var key = new CosmosPartitionKey(text).AppendNull();
        using var arena = new NativeArena();
        var item = new NativeItemRequest(ItemKind.Read, "id", key, null).Build(arena, 42, null);
        var feed = NativeCosmosClient.BuildFeedOperation(arena, new FeedRequest { Kind = FeedKind.Items, Scope = CosmosFeedScope.ForPartitionKey(key) },
            null, 0, 0, 42, 3);
        foreach (var request in new[] { item, feed })
        {
            var value = Component(request, 0).Value.StringValue;
            Assert.That(value.Length, Is.EqualTo((nuint)Encoding.UTF8.GetByteCount(text)));
            Assert.That(NativeFeedDecoder.Text(value), Is.EqualTo(text));
            Assert.That(Component(request, 1).Kind, Is.EqualTo(3));
        }
        Assert.Throws<ArgumentException>(() => new NativeItemRequest(ItemKind.Read, text, key, null));
    }

    [Test]
    public void ItemOffsetsMatchThePinned64BitCHeader()
    {
        if (IntPtr.Size != 8) Assert.Ignore("Offsets are for the 64-bit 0.4.0 driver.");
        static int Offset(string name) => Marshal.OffsetOf<NativeMethods.OperationRequest>(name).ToInt32();
        Assert.That(Marshal.SizeOf<NativeMethods.PartitionKeyComponent>(), Is.EqualTo(24));
        Assert.That(Marshal.OffsetOf<NativeMethods.PartitionKeyComponent>(nameof(NativeMethods.PartitionKeyComponent.Value)).ToInt32(), Is.EqualTo(8));
        Assert.That(Marshal.SizeOf<NativeMethods.OperationRequest>(), Is.EqualTo(232));
        Assert.That(Offset(nameof(NativeMethods.OperationRequest.PartitionKeyComponents)), Is.EqualTo(72));
        Assert.That(Offset(nameof(NativeMethods.OperationRequest.PatchMaxAttempts)), Is.EqualTo(168));
        Assert.That(Offset(nameof(NativeMethods.OperationRequest.PreconditionETag)), Is.EqualTo(176));
        Assert.That(Offset(nameof(NativeMethods.OperationRequest.PatchTrackingId)), Is.EqualTo(200));
        Assert.That(Offset(nameof(NativeMethods.OperationRequest.PatchTrackingCapacity)), Is.EqualTo(216));
        Assert.That(Offset(nameof(NativeMethods.OperationRequest.PatchTrackingRetentionSeconds)), Is.EqualTo(220));
        Assert.That(Offset(nameof(NativeMethods.OperationRequest.OptionsSnapshot)), Is.EqualTo(224));
    }

    [TestCase(19, true)]
    [TestCase(20, false)]
    [TestCase(21, true)]
    [TestCase(22, true)]
    [TestCase(23, false)]
    [TestCase(24, true)]
    public void PointRequestsUseExplicitIdentitySessionConditionsAndCountedBody(int kind, bool hasBody)
    {
        using var arena = new NativeArena();
        var spec = new NativeItemRequest((ItemKind)kind, "α", new CosmosPartitionKey(false),
            new CosmosItemOptions { SessionToken = "0:-1#2", IfMatchETag = kind == 19 ? null : "\"old\"" });
        byte[] body = hasBody ? "{}"u8.ToArray() : null;
        var r = spec.Build(arena, 42, body);
        Assert.That(r.Kind, Is.EqualTo(kind));
        Assert.That(r.MaxItemCount, Is.EqualTo(-1));
        Assert.That(r.Container, Is.EqualTo((nint)42));
        Assert.That(NativeFeedDecoder.Text(r.ItemId), Is.EqualTo("α"));
        Assert.That(NativeFeedDecoder.Text(r.SessionToken), Is.EqualTo("0:-1#2"));
        Assert.That(r.PreconditionKind, Is.EqualTo(kind == 19 ? 0 : 1));
        Assert.That(NativeFeedDecoder.Text(r.PreconditionETag), Is.EqualTo(kind == 19 ? "" : "\"old\""));
        Assert.That(r.BodyLength, Is.EqualTo((nuint)(body?.Length ?? 0)));
        Assert.That(r.Body == 0, Is.EqualTo(!hasBody));
        if (hasBody) Assert.That(Marshal.PtrToStringUTF8(r.Body, 2), Is.EqualTo("{}"));
        var read = new NativeItemRequest(ItemKind.Read, "id", CosmosPartitionKey.Null, new CosmosItemOptions { IfNoneMatchETag = "*" }).Build(arena, 42, null);
        Assert.That(read.PreconditionKind, Is.EqualTo(2));
    }

    [Test]
    public void PatchSnapshotsValuesPreservesNumericKindAndValidatesBothPaths()
    {
        byte[] raw = "[42]"u8.ToArray();
        var ops = new[] { CosmosPatchOperation.Add("/a~1b", BinaryData.FromBytes(raw)), CosmosPatchOperation.Set("/nil", null),
            CosmosPatchOperation.Replace("/v", true, SerializationTestContext.Default.Boolean), CosmosPatchOperation.Remove("/~0"), CosmosPatchOperation.Move("/a~1b", "/b"),
            CosmosPatchOperation.Increment("/n", 1L), CosmosPatchOperation.Increment("/f", 1d) };
        raw[1] = (byte)'9';
        using var doc = JsonDocument.Parse(CosmosPatchOperation.Encode(ops));
        var entries = doc.RootElement.GetProperty("operations");
        Assert.That(entries.EnumerateArray().Select(e => e.GetProperty("op").GetString()), Is.EqualTo(new[] { "add", "set", "replace", "remove", "move", "incr", "incr" }));
        Assert.That(entries[0].GetProperty("value")[0].GetInt32(), Is.EqualTo(42));
        Assert.That(entries[1].GetProperty("value").ValueKind, Is.EqualTo(JsonValueKind.Null));
        Assert.That(entries[2].GetProperty("value").GetBoolean(), Is.True);
        Assert.That(entries[3].TryGetProperty("value", out _), Is.False);
        Assert.That(entries[4].GetProperty("from").GetString(), Is.EqualTo("/a~1b"));
        Assert.That(entries[5].GetProperty("value").GetRawText(), Is.EqualTo("1"));
        Assert.That(entries[6].GetProperty("value").GetRawText(), Is.EqualTo("1.0"));
        Assert.Throws<ArgumentException>(() => CosmosPatchOperation.Move("/bad~2", "/ok"));
        Assert.Throws<ArgumentException>(() => CosmosPatchOperation.Remove("bad"));
        Assert.Throws<ArgumentException>(() => CosmosPatchOperation.Remove("/~"));
        Assert.Throws<ArgumentException>(() => CosmosPatchOperation.Encode(Array.Empty<CosmosPatchOperation>()));
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmosPatchOperation.Increment("/n", double.PositiveInfinity));
    }

    [Test]
    public void RequestConstructionRejectsInvalidOptionsAndIrrelevantWireFields()
    {
        var key = CosmosPartitionKey.Null;
        Assert.Throws<ArgumentOutOfRangeException>(() => new NativeItemRequest(ItemKind.Read, "id", key,
            new() { Operation = new() { EndToEndTimeout = TimeSpan.FromTicks(-1) } }));
        Assert.Throws<ArgumentException>(() => new NativeItemRequest(ItemKind.Create, "id", key, new() { IfMatchETag = "*" }));
        Assert.Throws<ArgumentException>(() => new NativeItemRequest(ItemKind.Patch, "id", key, new CosmosItemOptions { IfNoneMatchETag = "*" }));
        Assert.Throws<ArgumentException>(() => new NativeItemRequest(ItemKind.Read, "id", key, new CosmosPatchItemOptions()));
        Assert.Throws<ArgumentException>(() => new NativeItemRequest(ItemKind.Batch, "id", key, null));
        using var arena = new NativeArena();
        Assert.Throws<ArgumentException>(() => new NativeItemRequest(ItemKind.Read, "id", key, null).Build(arena, 42, "{}"u8.ToArray()));
        Assert.Throws<ArgumentException>(() => new NativeItemRequest(ItemKind.Create, "id", key, null).Build(arena, 42, Array.Empty<byte>()));
    }

    [Test]
    public void TrackingUsesCanonicalUuidAndNativeSentinels()
    {
        var uuid = Guid.Parse("{F5041AA2-0ED5-41DB-9A2B-FE0286A6CA9D}");
        using var arena = new NativeArena();
        NativeMethods.OperationRequest Build(CosmosPatchItemOptions options) =>
            new NativeItemRequest(ItemKind.Patch, "id", CosmosPartitionKey.None, options).Build(arena, 13,
                "{\"operations\":[{\"op\":\"remove\",\"path\":\"/x\"}]}"u8.ToArray());
        var r = Build(new CosmosPatchItemOptions { TrackingId = uuid, TrackingCapacity = 65535, TrackingRetention = TimeSpan.FromMilliseconds(2900), MaxAttempts = 255 });
        Assert.That(NativeFeedDecoder.Text(r.PatchTrackingId), Is.EqualTo(uuid.ToString("D")));
        Assert.That(r.PatchTrackingCapacity, Is.EqualTo(65535));
        Assert.That(r.PatchMaxAttempts, Is.EqualTo(255));
        Assert.That(r.PatchTrackingRetentionSeconds, Is.EqualTo(2));
        Assert.That(Build(null).PatchTrackingId.Data, Is.EqualTo(IntPtr.Zero));
        Assert.That(Build(null).PatchTrackingRetentionSeconds, Is.Zero);
        Assert.That(Build(new() { TrackingRetention = TimeSpan.Zero }).PatchTrackingRetentionSeconds, Is.EqualTo(1));
        Assert.That(Build(new() { TrackingRetention = TimeSpan.MaxValue }).PatchTrackingRetentionSeconds, Is.EqualTo(uint.MaxValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => Build(new() { MaxAttempts = 0 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => Build(new() { TrackingCapacity = 65536 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => Build(new() { TrackingRetention = TimeSpan.FromTicks(-1) }));
        Assert.Throws<ArgumentOutOfRangeException>(() => Build(new() { Strategy = (CosmosPatchStrategy)42 }));
        Assert.Throws<ArgumentException>(() => Build(new() { IfNoneMatchETag = "*" }));
        Assert.Throws<ArgumentException>(() => Build(new() { SessionToken = "bad\0" }));
        Assert.Throws<ArgumentException>(() => Build(new() { IfMatchETag = "\"v\"", IfNoneMatchETag = "*" }));
    }

    [Test]
    public async Task PatchCompletionCopiesMetadataAndExposesOnlyEffectiveIdentity()
    {
        Guid uuid = Guid.NewGuid();
        PatchDelivery result;
        int stride = Marshal.SizeOf<NativeFeedAbi.Header>();
        nint headers = Marshal.AllocHGlobal(2 * stride + 7);
        try
        {
            Marshal.StructureToPtr(new NativeFeedAbi.Header { Id = 2, Value = new() { Kind = 2, Payload = new() { Float = 2.75 } } }, headers, false);
            nint etag = headers + 2 * stride;
            Marshal.Copy("etag\0{}"u8.ToArray(), 0, etag, 7);
            Marshal.StructureToPtr(new NativeFeedAbi.Header { Id = 4, Value = new() { Kind = 0, Payload = new() { Text = etag } } }, headers + stride, false);
            var c = new NativeMethods.Completion { HttpStatusCode = 200, Headers = headers, HeadersLength = 2, Body = etag + 5, BodyLength = 2 };
            result = NativeItemCompletion.Copy(c, uuid, id => id == 2 ? "x-ms-request-charge" : "etag");
            Assert.That(NativeItemCompletion.Copy(c, null, _ => null).Response.PatchTrackingId, Is.Null);
            c.Outcome = NativeMethods.CompletionOutcomeCancelled;
            var cancelled = NativeItemCompletion.Copy(c, uuid, _ => null);
            var error = Assert.CatchAsync<OperationCanceledException>(async () => await PatchDelivery.ReceiveAsync(Task.FromResult(cancelled)));
            Assert.That(error.Data[nameof(CosmosItemResponse.PatchTrackingId)], Is.EqualTo(uuid));
            c.Outcome = NativeMethods.CompletionOutcomeError;
            c.HttpStatusCode = 0;
            c.Status = 412 << 16;
            var failed = NativeItemCompletion.Copy(c, uuid, id => id == 2 ? "x-ms-request-charge" : "etag");
            var failure = Assert.ThrowsAsync<NativeOperationException>(async () => await PatchDelivery.ReceiveAsync(Task.FromResult(failed)));
            Assert.That(failure.HttpStatusCode, Is.EqualTo(412));
            Assert.That(failure.Data[nameof(CosmosItemResponse)], Is.SameAs(failed.Response));
            Assert.That(failure.Data[nameof(CosmosItemResponse.PatchTrackingId)], Is.EqualTo(uuid));
            Marshal.WriteByte(etag, (byte)'x');
            Marshal.WriteByte(c.Body, (byte)'!');
        }
        finally { Marshal.FreeHGlobal(headers); }
        CosmosItemResponse item = await PatchDelivery.ReceiveAsync(Task.FromResult(result));
        Assert.That(item.Status, Is.EqualTo(200));
        Assert.That(item.RequestCharge, Is.EqualTo(2.75));
        Assert.That(item.ETag, Is.EqualTo("etag"));
        Assert.That(item.PatchTrackingId, Is.EqualTo(uuid));
        Assert.That(item.Content.ToString(), Is.EqualTo("{}"));
    }

    [Test]
    public void ReadContentUsesCallerMetadataAndRetainsResponseOnDecodeFailure()
    {
        var typeInfo = SerializationTestContext.Default.TestItem;
        var response = new CosmosItemResponse(200, 0, null, null, null, null, BinaryData.FromString("""{"id":"typed"}"""), null);
        Assert.That(response.ReadContent(typeInfo).Id, Is.EqualTo("typed"));
        var malformed = new CosmosItemResponse(200, 0, null, null, null, null, BinaryData.FromString("[]"), null);
        var error = Assert.Throws<JsonException>(() => malformed.ReadContent(typeInfo));
        Assert.That(error.Data[nameof(CosmosItemResponse)], Is.SameAs(malformed));
    }

    [Test]
    public void PatchSpecificStrategyOverridesCommonOptionsButPreservesWriteContentAndRetryDefaults()
    {
        // The by-value native default must never be called against an older driver.
        try { Assert.That(NativeCosmosClient.NativeVersion, Is.EqualTo("0.4.0")); }
        catch (DllNotFoundException) { Assert.Ignore("Requires the optional azurecosmosdriver 0.4.0 library."); }
        var common = new CosmosOperationOptions { PatchStrategy = CosmosPatchStrategy.ServerSide, EnableContentResponseOnWrite = false };
        using var arena = new NativeArena();
        foreach (var strategy in new[] { CosmosPatchStrategy.Unset, CosmosPatchStrategy.ClientSide })
        {
            var spec = new NativeItemRequest(ItemKind.Patch, "id", CosmosPartitionKey.None, new CosmosPatchItemOptions { Operation = common, Strategy = strategy });
            var request = spec.Build(arena, 42, CosmosPatchOperation.Encode([CosmosPatchOperation.Increment("/n", 1L)]));
            var options = Marshal.PtrToStructure<NativeMethods.OperationOptions>(request.Options);
            Assert.That(options.PatchStrategy, Is.EqualTo(strategy == CosmosPatchStrategy.Unset ? 3 : 2));
            Assert.That(options.ContentResponseOnWrite, Is.EqualTo(1));
            Assert.That(options.MaxThrottleRetryCount, Is.EqualTo(-1));
        }
        Assert.That(common.PatchStrategy, Is.EqualTo(CosmosPatchStrategy.ServerSide));
    }

    [Test]
    public void BatchSnapshotUsesAnOrderedArrayAndDoesNotReserializeItems()
    {
        var batch = new CosmosTransactionalBatch(null, new CosmosPartitionKey("tenant").AppendNone());
        byte[] raw = "{\"id\":\"a\",\"n\":9007199254740993}"u8.ToArray();
        var typeInfo = SerializationTestContext.Default.TestItem;
        batch.CreateItem(BinaryData.FromBytes(raw)).ReadItem("a", ifNoneMatchETag: "\"old\"")
            .UpsertItem(typeInfo, new TestItem("b"), ifMatchETag: "*").ReplaceItem(typeInfo, "b", new TestItem("b"), "\"b\"").DeleteItem("b", "\"b\"");
        raw[0] = 0;
        var snapshot = batch.Snapshot();
        using var doc = JsonDocument.Parse(snapshot.Body);
        var ops = doc.RootElement;
        Assert.That(snapshot.Count, Is.EqualTo(5));
        Assert.That(ops.EnumerateArray().Select(o => o.GetProperty("operationType").GetString()), Is.EqualTo(new[] { "Create", "Read", "Upsert", "Replace", "Delete" }));
        Assert.That(ops[0].GetProperty("resourceBody").GetProperty("n").GetInt64(), Is.EqualTo(9007199254740993L));
        Assert.That(ops[0].TryGetProperty("id", out _), Is.False);
        Assert.That(ops[1].GetProperty("ifNoneMatch").GetString(), Is.EqualTo("\"old\""));
        Assert.That(ops[2].GetProperty("ifMatch").GetString(), Is.EqualTo("*"));
        Assert.That(ops[2].GetProperty("resourceBody").GetProperty("id").GetString(), Is.EqualTo("b"));
        Assert.That(ops[3].GetProperty("resourceBody").GetProperty("id").GetString(), Is.EqualTo("b"));
        Assert.That(ops[4].TryGetProperty("resourceBody", out _), Is.False);
        string expectedBody = ops.GetRawText();
        using var arena = new NativeArena();
        var request = new NativeItemRequest(ItemKind.Batch, null, batch.PartitionKey, new() { SessionToken = "1:2" }).Build(arena, 42, snapshot.Body);
        snapshot.Body[0] = 0;
        Assert.That(request.Kind, Is.EqualTo(18));
        Assert.That(request.ItemId.Data, Is.EqualTo(IntPtr.Zero));
        Assert.That(request.PreconditionKind, Is.Zero); // Conditions belong to individual JSON operations.
        Assert.That(request.PartitionKeyLength, Is.EqualTo((nuint)2));
        Assert.That(NativeFeedDecoder.Text(request.SessionToken), Is.EqualTo("1:2"));
        Assert.That(Marshal.PtrToStringUTF8(request.Body, checked((int)request.BodyLength)), Is.EqualTo(expectedBody));
        Assert.That(batch.Snapshot().Body[0], Is.EqualTo((byte)'['));
    }

    [Test]
    public async Task BatchValidationAndCancellationPrecedeAdmissionAndMalformedResultsDoNotReplay()
    {
        var definition = """{"partitionKey":{"paths":["/p","/q"],"kind":"MultiHash","version":2}}"""u8.ToArray();
        var setup = new CosmosResponse(new NativeResponse(0, 200, definition, null));
        var key = CosmosPartitionKey.Null.AppendNone();
        int calls = 0;
        Task<NativeResponse> Submit(string json)
        {
            calls++;
            return Task.FromResult(new NativeResponse(0, 207, Encoding.UTF8.GetBytes(json), null));
        }
        var prefix = Assert.ThrowsAsync<ArgumentException>(async () => await CosmosContainer.SubmitValidatedBatchAsync(setup, CosmosPartitionKey.Null, 2,
            () => Submit("[]"), default));
        Assert.That(prefix.Data[nameof(CosmosTransactionalBatchResponse.SetupResponse)], Is.SameAs(setup));
        Assert.CatchAsync<OperationCanceledException>(async () => await CosmosContainer.SubmitValidatedBatchAsync(setup, key, 2,
            () => Submit("[]"), new CancellationToken(true)));
        Assert.That(calls, Is.Zero);

        var malformed = Assert.ThrowsAsync<JsonException>(async () => await CosmosContainer.SubmitValidatedBatchAsync(setup, key, 2,
            () => Submit("[]"), default));
        var envelope = (CosmosResponse)malformed.Data[nameof(CosmosResponse)];
        Assert.That(envelope.Content.ToString(), Is.EqualTo("[]"));
        Assert.That(envelope.Status, Is.EqualTo(207));
        Assert.That(malformed.Data[nameof(CosmosTransactionalBatchResponse.RequestCharge)], Is.EqualTo(envelope.RequestCharge + setup.RequestCharge));
        Assert.That(calls, Is.EqualTo(1));

        var result = await CosmosContainer.SubmitValidatedBatchAsync(setup, key, 2,
            () => Submit("""[{"statusCode":424},{"statusCode":409}]"""), default);
        Assert.That(result.Status, Is.EqualTo(207));
        Assert.That(result.SetupResponse, Is.SameAs(setup));
        Assert.That(result.OperationResults.Select(r => r.Status), Is.EqualTo(new[] { 424, 409 }));
        Assert.That(calls, Is.EqualTo(2));
    }

    [Test]
    public void BatchEnforcesExactLimitsAndRejectsAnIncompleteLogicalPartition()
    {
        CosmosTransactionalBatch New() => new(null, CosmosPartitionKey.Null);
        var count = New();
        Assert.Throws<InvalidOperationException>(() => count.Snapshot());
        for (int i = 0; i < 100; i++) count.ReadItem("id");
        Assert.That(count.Snapshot().Count, Is.EqualTo(100));
        Assert.Throws<InvalidOperationException>(() => count.DeleteItem("id"));
        Assert.Throws<InvalidOperationException>(() => count.Snapshot());
        var typeInfo = SerializationTestContext.Default.TestItem;
        int overhead = New().CreateItem(new TestItem(""), typeInfo).Snapshot().Body.Length;
        string text = new('a', CosmosTransactionalBatch.MaxBytes - overhead);
        Assert.That(New().CreateItem(new TestItem(text), typeInfo).Snapshot().Body.Length, Is.EqualTo(CosmosTransactionalBatch.MaxBytes));
        Assert.Throws<ArgumentException>(() => New().CreateItem(new TestItem(text + "a"), typeInfo));
        var invalid = New().DeleteItem("safe");
        Assert.Throws<ArgumentException>(() => invalid.ReadItem("x", "*", "*"));
        Assert.Throws<InvalidOperationException>(() => invalid.Snapshot());
        Assert.Throws<JsonException>(() => New().CreateItem(BinaryData.FromString("[]")));
        var definition = BinaryData.FromString("""{"partitionKey":{"paths":["/tenant","/region"],"kind":"MultiHash","version":2}}""");
        Assert.Throws<ArgumentException>(() => CosmosContainer.ValidateBatchKey(definition, CosmosPartitionKey.Null));
        Assert.DoesNotThrow(() => CosmosContainer.ValidateBatchKey(definition, CosmosPartitionKey.Null.AppendNone()));
    }

    [Test]
    public void BatchResultsDoNotInferCommitOrDiscardFailureBodies()
    {
        const string wire = """[{"statusCode":201,"resourceBody":{ "n":9007199254740993 }},{"statusCode":304,"eTag":"etag"},{"statusCode":429,"subStatusCode":4294967295,"requestCharge":1.25,"retryAfterMilliseconds":25,"resourceBody":null},{"statusCode":424},{"statusCode":65535}]""";
        var result = CosmosTransactionalBatchResponse.Decode(BinaryData.FromString(wire), 5);
        Assert.That(result.Select(x => x.Status), Is.EqualTo(new[] { 201, 304, 429, 424, 65535 }));
        Assert.That(result[0].ResourceBody.ToString(), Is.EqualTo("{ \"n\":9007199254740993 }"));
        Assert.That(result[1].ETag, Is.EqualTo("etag"));
        Assert.That(result[2].SubStatusCode, Is.EqualTo((long)uint.MaxValue));
        Assert.That(result[2].RetryAfter, Is.EqualTo(TimeSpan.FromMilliseconds(25)));
        Assert.That(result[2].RequestCharge, Is.EqualTo(1.25));
        Assert.That(result[2].ResourceBody.ToString(), Is.EqualTo("null"));
        Assert.That(result[3].ResourceBody, Is.Null);
    }

    [TestCase("{}")]
    [TestCase("[]")]
    [TestCase("[{}]")]
    [TestCase("[{\"statusCode\":65536}]")]
    [TestCase("[{\"statusCode\":200},{\"statusCode\":200}]")]
    [TestCase("[{\"statusCode\":200,\"requestCharge\":-1}]")]
    [TestCase("[{\"statusCode\":200,\"substatusCode\":4294967296}]")]
    [TestCase("[{\"statusCode\":200,\"retryAfterMilliseconds\":922337203685478}]")]
    public void MalformedResultsAreRejected(string json) =>
        Assert.Throws<JsonException>(() => CosmosTransactionalBatchResponse.Decode(BinaryData.FromString(json), 1));
}