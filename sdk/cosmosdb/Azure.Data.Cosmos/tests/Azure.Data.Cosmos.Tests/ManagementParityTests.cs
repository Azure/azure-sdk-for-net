// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Azure.Data.Cosmos.Interop;
using NUnit.Framework;

namespace Azure.Data.Cosmos.Tests;

public class ManagementParityTests
{
    [Test]
    public void DatabaseCreateOnlySendsIdAndReadsSystemProperties()
    {
        var response = new CosmosResponse(new NativeResponse(0, 200, """{"id":"db","_etag":"etag","_rid":"rid","_self":"self","_ts":1735689600}"""u8.ToArray(), null));
        var db = new CosmosDatabaseResponse(response).Properties;
        Assert.That(db.ResourceId, Is.EqualTo("rid"));
        Assert.That(db.ETag, Is.EqualTo("etag"));
        Assert.That(db.SelfLink, Is.EqualTo("self"));
        Assert.That(db.LastModified, Is.EqualTo(new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero)));
        Assert.That(JsonNode.DeepEquals(JsonNode.Parse(CosmosManagementJson.DatabaseBody(db)), JsonNode.Parse("""{"id":"db"}""")), Is.True);
        Assert.Throws<ArgumentNullException>(() => CosmosManagementJson.DatabaseBody(new()));
    }

    [Test]
    public void ContainerReplacePreservesPoliciesUnknownFieldsAndLegacyPartitionKeyVersion()
    {
        const string wire = """
        {"id":"items","_rid":"rid","_etag":"v1","_ts":1735689600,"partitionKey":{"paths":["/tenant"],"systemKey":true},
         "uniqueKeyPolicy":{"uniqueKeys":[{"paths":["/email"]}]},"analyticalStorageTtl":-1,"defaultTtl":10,
         "indexingPolicy":{"automatic":true,"indexingMode":"consistent","includedPaths":[{"path":"/*","indexes":[{"kind":"Range"}]}],
         "excludedPaths":[{"path":"/tmp/*"}],"compositeIndexes":[[{"path":"/name","order":"ascending"}]],
         "spatialIndexes":[{"path":"/loc/*","types":["Point"],"boundingBox":{"xmin":-180}}],
         "vectorIndexes":[{"path":"/v","type":"diskANN","quantizationByteSize":8,"vectorIndexShardKey":["/tenant"],"tuning":true}],"fullTextIndexes":[{"path":"/text"}]},
         "conflictResolutionPolicy":{"mode":"LastWriterWins","conflictResolutionPath":"/_ts","conflictResolutionProcedure":""},
         "vectorEmbeddingPolicy":{"vectorEmbeddings":[{"path":"/v","dataType":"float32","dimensions":3,"distanceFunction":"cosine","future":7}],"futurePolicy":true},
         "fullTextPolicy":{"fullTextPaths":[{"path":"/text","language":"en-US","future":42}]},"changeFeedPolicy":{"retentionDuration":5},"futureContainer":{"enabled":true}}
        """;
        // Use the exact same decoder as a management feed, not just the CRUD response path.
        var container = JsonSerializer.Deserialize(wire, CosmosJsonContext.Feed.CosmosContainerProperties);
        Assert.That(container.PartitionKeyDefinition.Version, Is.EqualTo(1));
        Assert.That(container.LastModified?.ToUnixTimeSeconds(), Is.EqualTo(1735689600));
        Assert.That(container.VectorEmbeddingPolicy.VectorEmbeddings[0].Dimensions, Is.EqualTo(3));
        container.DefaultTimeToLive = 30;
        var expected = JsonNode.Parse(wire).AsObject();
        expected.Remove("_ts");
        expected["defaultTtl"] = 30;
        expected["partitionKey"]["kind"] = "Hash";
        expected["partitionKey"]["version"] = 1;
        Assert.That(JsonNode.DeepEquals(JsonNode.Parse(CosmosManagementJson.ContainerBody(container, "items")), expected), Is.True);
        Assert.Throws<ArgumentException>(() => CosmosManagementJson.ContainerBody(container, "other"));
        Assert.Throws<ArgumentException>(() => CosmosManagementJson.ContainerBody(new() { Id = "items" }));
    }

    [TestCase(1, "Hash")]
    [TestCase(2, "MultiHash")]
    public void NewPartitionKeysInferKindAndUseVersionTwo(int pathCount, string expected)
    {
        var definition = new CosmosPartitionKeyDefinition { Paths = pathCount == 1 ? ["/p"] : ["/p", "/q"] };
        using var doc = JsonDocument.Parse(CosmosManagementJson.ContainerBody(new() { Id = "c", PartitionKeyDefinition = definition }));
        var pk = doc.RootElement.GetProperty("partitionKey");
        Assert.That(pk.GetProperty("kind").GetString(), Is.EqualTo(expected));
        Assert.That(pk.GetProperty("version").GetInt32(), Is.EqualTo(2));
    }

    [Test]
    public void EmptyOptionalIndexListsAreNotSentAsServiceOverrides()
    {
        var properties = new CosmosContainerProperties
        {
            Id = "items", PartitionKeyDefinition = new() { Paths = ["/p"] },
            IndexingPolicy = new() { IncludedPaths = [], VectorIndexes = [new() { Path = "/v", Type = "flat", VectorIndexShardKey = [] }] },
        };
        using var doc = JsonDocument.Parse(CosmosManagementJson.ContainerBody(properties));
        var policy = doc.RootElement.GetProperty("indexingPolicy");
        Assert.That(policy.TryGetProperty("includedPaths", out _), Is.False);
        Assert.That(policy.GetProperty("vectorIndexes")[0].TryGetProperty("vectorIndexShardKey", out _), Is.False);
    }

    [TestCase(1, 1, 0, 0, true)]
    [TestCase(5, 1, 0, 0, false)]
    [TestCase(6, 1, 0, 0, true)]
    [TestCase(7, 0, 2, 0, false)]
    [TestCase(8, 0, 2, 0, false)]
    [TestCase(9, 0, 2, 0, true)]
    [TestCase(12, 0, 0, 3, false)]
    [TestCase(13, 0, 0, 3, true)]
    [TestCase(14, 0, 0, 3, false)]
    public void SingletonRequestsUseExactlyOneNativeScope(int kind, int account, int database, int container, bool forceContent)
    {
        var spec = new NativeManagementRequest((ManagementKind)kind, Body: forceContent ? "{}"u8.ToArray() : null,
            OfferId: kind is 5 or 6 ? "the-offer" : null, IfMatchETag: kind is 6 or 13 ? "etag" : null);
        using var arena = new NativeArena();
        var op = spec.Build(arena, 1, 2, 3);
        Assert.That((op.Kind, op.Account, op.Database, op.Container), Is.EqualTo((kind, (nint)account, (nint)database, (nint)container)));
        Assert.That(op.MaxItemCount, Is.EqualTo(-1));
        Assert.That(op.PreconditionKind, Is.EqualTo(kind is 6 or 13 ? 1 : 0));
        Assert.That(NativeFeedDecoder.Text(op.PreconditionETag), Is.EqualTo(spec.IfMatchETag ?? ""));
        Assert.That(NativeFeedDecoder.Text(op.ResourceLink), Is.EqualTo(spec.OfferId ?? ""));
        Assert.That(op.BodyLength, Is.EqualTo((nuint)(forceContent ? 2 : 0)));
        if (forceContent) Assert.That(Marshal.PtrToStructure<NativeMethods.OperationOptions>(op.Options).ContentResponseOnWrite, Is.EqualTo(2));
    }

    [Test]
    public void ThroughputCreateUsesVersionedNativeRecordAndRejectsConflictingHeaders()
    {
        var manual = new CosmosThroughputProperties { ManualThroughput = 400 };
        var wire = NativeManagementAbi.ThroughputOptions.From(manual);
        Assert.That(Marshal.SizeOf<NativeManagementAbi.ThroughputOptions>(), Is.EqualTo(40));
        Assert.That(Marshal.OffsetOf<NativeManagementAbi.ThroughputOptions>(nameof(wire.Manual)).ToInt32(), Is.EqualTo(16));
        Assert.That(Marshal.OffsetOf<NativeManagementAbi.ThroughputOptions>(nameof(wire.IncrementPercent)).ToInt32(), Is.EqualTo(36));
        Assert.That((wire.Size, wire.Version, wire.Kind, wire.Manual, wire.Maximum), Is.EqualTo((40u, 1u, 1u, 400ul, 0ul)));
        foreach (uint? increment in new uint?[] { null, 0, uint.MaxValue })
        {
            wire = NativeManagementAbi.ThroughputOptions.From(new() { Autoscale = new() { MaxThroughput = 4000, IncrementPercent = increment } });
            Assert.That((wire.Kind, wire.Manual, wire.Maximum), Is.EqualTo((2u, 0ul, 4000ul)));
            Assert.That(wire.HasAutoUpgradePolicy, Is.EqualTo(increment.HasValue ? 1 : 0));
            Assert.That(wire.HasThroughputPolicy, Is.EqualTo(wire.HasAutoUpgradePolicy));
            Assert.That(wire.IncrementPercent, Is.EqualTo(increment.GetValueOrDefault()));
        }
        foreach (string name in new[] { "X-MS-Offer-Throughput", "x-MS-COSMOS-offer-autopilot-settings" })
        {
            var headers = new Dictionary<string, string> { [name] = "caller" };
            var req = new NativeManagementRequest(ManagementKind.CreateContainer, Throughput: manual, Operation: new() { CustomHeaders = headers });
            Assert.Throws<ArgumentException>(req.Validate);
            Assert.That(headers[name], Is.EqualTo("caller"));
            Assert.DoesNotThrow((req with { Throughput = null }).Validate);
        }
        Assert.Throws<ArgumentException>(new CosmosThroughputProperties().Validate);
        Assert.Throws<ArgumentException>(new CosmosThroughputProperties { ManualThroughput = 400, Autoscale = new() { MaxThroughput = 4000 } }.Validate);
        Assert.Throws<ArgumentOutOfRangeException>(new CosmosThroughputProperties { ManualThroughput = 0 }.Validate);
        Assert.Throws<ArgumentOutOfRangeException>(new CosmosThroughputProperties { Autoscale = new() }.Validate);
    }

    [TestCase("{}", null)]
    [TestCase("{\"throughputPolicy\":{}}", null)]
    [TestCase("{\"throughputPolicy\":{\"incrementPercent\":null}}", null)]
    [TestCase("{\"throughputPolicy\":{\"incrementPercent\":0}}", 0)]
    [TestCase("{\"throughputPolicy\":{\"incrementPercent\":10}}", 10)]
    public void AutoscaleReplacementPreservesEnvelopeNotObservedManualThroughput(string policy, int? increment)
    {
        var body = "{\"id\":\"offer\",\"_etag\":\"v1\",\"offerVersion\":\"V1\",\"future\":[1],\"content\":{\"offerThroughput\":100,\"offerAutopilotSettings\":{\"maxThroughput\":4000,\"autoUpgradePolicy\":" + policy + "}}}";
        var offer = ThroughputOffer.Decode(BinaryData.FromString(body));
        Assert.That(offer.Properties.ManualThroughput, Is.Null);
        Assert.That(offer.Properties.Autoscale.IncrementPercent, Is.EqualTo(increment));
        Assert.That(offer.IdForReplacement(), Is.EqualTo("offer"));
        Assert.That(offer.ETag, Is.EqualTo("v1"));
        using var doc = JsonDocument.Parse(offer.ReplaceBody(offer.Properties));
        Assert.That(doc.RootElement.GetProperty("offerVersion").GetString(), Is.EqualTo("V2"));
        Assert.That(doc.RootElement.GetProperty("future")[0].GetInt32(), Is.EqualTo(1));
        var content = doc.RootElement.GetProperty("content");
        Assert.That(content.TryGetProperty("offerThroughput", out _), Is.False);
        Assert.That(content.GetProperty("offerAutopilotSettings").TryGetProperty("autoUpgradePolicy", out var actual), Is.EqualTo(increment.HasValue));
        if (increment.HasValue) Assert.That(actual.GetProperty("throughputPolicy").GetProperty("incrementPercent").GetUInt32(), Is.EqualTo(increment.Value));
    }

    [Test]
    public async Task DiscoveryUsesOnlyTheTargetRidAndChargesEveryPage()
    {
        var spec = ThroughputLookup.Query(BinaryData.FromString("""{"id":"container","_rid":"container-rid"}"""), null);
        Assert.That(spec.Kind, Is.EqualTo(FeedKind.Offers));
        using var query = JsonDocument.Parse(spec.Validate());
        Assert.That(query.RootElement.GetProperty("query").GetString(), Is.EqualTo("SELECT * FROM c WHERE c.offerResourceId = @rid"));
        Assert.That(query.RootElement.GetProperty("parameters")[0].GetProperty("value").GetString(), Is.EqualTo("container-rid"));
        Assert.Throws<JsonException>(() => ThroughputLookup.Query(BinaryData.FromString("{}"), null));
        foreach (bool exists in new[] { false, true })
        {
            var empty = new NativeFeedPage([], new() { StatusCode = 200, RequestCharge = 2, ActivityId = "last", SessionToken = "session" });
            var last = exists ? new NativeFeedPage([BinaryData.FromString("""{"_etag":"etag","content":{"offerThroughput":400}}""")], new() { StatusCode = 200, RequestCharge = 3 })
                : new NativeFeedPage([], new(), true);
            using var pages = new Pages(empty, last);
            var (response, offer) = await ThroughputLookup.ReadPagesAsync(pages, new() { RequestCharge = 1 }, default);
            Assert.That(response.RequestCharge, Is.EqualTo(exists ? 6 : 3));
            Assert.That(response.Status, Is.EqualTo(200));
            Assert.That(response.Properties?.ManualThroughput, Is.EqualTo(exists ? (ulong?)400 : null));
            Assert.That(response.ETag, Is.EqualTo(exists ? "etag" : null));
            if (!exists)
            {
                Assert.That(offer, Is.Null);
                Assert.That(response.ActivityId, Is.EqualTo("last"));
                Assert.That(response.SessionToken, Is.EqualTo("session"));
                var error = new CosmosNoThroughputOfferException(response);
                Assert.That((error.Status, error.SubStatusCode), Is.EqualTo((404, 20301)));
            }
        }
    }

    [Test]
    public void OfferLookupDecodeErrorRetainsRawItemAndCumulativeCost()
    {
        using var pages = new Pages(new NativeFeedPage([BinaryData.FromString("{}")], new() { RequestCharge = 2.5, ActivityId = "last" }));
        var ex = Assert.ThrowsAsync<JsonException>(async () => await ThroughputLookup.ReadPagesAsync(pages, new() { RequestCharge = 1 }, default));
        Assert.That(ex.Data[nameof(CosmosResponse.Content)].ToString(), Is.EqualTo("{}"));
        var metadata = (CosmosFeedMetadata)ex.Data[nameof(CosmosFeedMetadata)];
        Assert.That(metadata.RequestCharge, Is.EqualTo(3.5));
        Assert.That(metadata.ActivityId, Is.EqualTo("last"));
    }

    [TestCase(202, null, true)]
    [TestCase(202, "false", true)]
    [TestCase(200, "TRUE", true)]
    [TestCase(200, "false", false)]
    [TestCase(200, null, false)]
    public void OfferPendingUsesHttpStatusOrHeader(int status, string header, bool expected)
    {
        var headers = new Dictionary<string, string>();
        if (header != null) headers.Add("x-ms-offer-replace-pending", header);
        bool pending = CosmosThroughputResponse.IsPending(status, headers);
        Assert.That(pending, Is.EqualTo(expected));
        if (pending) Assert.That(CosmosThroughputResponse.DecodeOffer(new(), null, pending).Properties, Is.Null);
        else Assert.Throws<JsonException>(() => CosmosThroughputResponse.DecodeOffer(new(), null, pending));
    }

    [TestCase(408)]
    [TestCase(429)]
    [TestCase(500)]
    [TestCase(502)]
    [TestCase(503)]
    [TestCase(504)]
    public async Task PollerResumesTransientReadsWithoutRetryingTheWrite(int status)
    {
        int calls = 0;
        var ex = new NativeOperationException("read", status << 16, status, "transient");
        ex.Data[nameof(CosmosFeedMetadata)] = new CosmosFeedMetadata { RequestCharge = 1 };
        var poller = new CosmosThroughputPoller(OfferResponse(4, true), _ => ++calls == 1 ? Task.FromException<CosmosThroughputResponse>(ex) : Task.FromResult(OfferResponse(2, false)));
        Assert.Throws<InvalidOperationException>(() => _ = poller.Result);
        Assert.ThrowsAsync<NativeOperationException>(async () => await poller.PollAsync());
        Assert.That(((CosmosFeedMetadata)ex.Data[nameof(CosmosFeedMetadata)]).RequestCharge, Is.EqualTo(5));
        Assert.That(poller.HasCompleted, Is.False);
        Assert.That((await poller.PollAsync()).RequestCharge, Is.EqualTo(7));
        Assert.That(await poller.PollAsync(), Is.SameAs(poller.Result));
        Assert.That(calls, Is.EqualTo(2));
    }

    [Test]
    public async Task PollerSerializesReadsAndDoesNotPollAfterSuccess()
    {
        int calls = 0;
        var delivery = new TaskCompletionSource<CosmosThroughputResponse>(TaskCreationOptions.RunContinuationsAsynchronously);
        var poller = new CosmosThroughputPoller(OfferResponse(3, true), _ => { calls++; return delivery.Task; });
        var first = poller.PollAsync();
        var second = poller.PollAsync();
        Assert.That(calls, Is.EqualTo(1));
        delivery.SetResult(OfferResponse(2, false));
        Assert.That(await first, Is.SameAs(await second));
        Assert.That(await poller.PollUntilDoneAsync(), Is.SameAs(poller.Result));
        Assert.That(poller.Result.RequestCharge, Is.EqualTo(5));
        Assert.That(calls, Is.EqualTo(1));
    }

    [Test]
    public void CancelledWaitIsResumableButTerminalFailureIsCached()
    {
        int calls = 0;
        var failure = new RequestFailedException(403, "Forbidden");
        var poller = new CosmosThroughputPoller(OfferResponse(3, true), _ => { calls++; return Task.FromException<CosmosThroughputResponse>(failure); });
        Assert.CatchAsync<OperationCanceledException>(async () => await poller.PollUntilDoneAsync(cancellationToken: new CancellationToken(true)));
        Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () => await poller.PollUntilDoneAsync(TimeSpan.FromTicks(-1)));
        Assert.That(calls, Is.Zero);
        Assert.That(poller.HasCompleted, Is.False);
        Assert.That(Assert.ThrowsAsync<RequestFailedException>(async () => await poller.PollAsync()), Is.SameAs(failure));
        Assert.That(poller.HasCompleted, Is.True);
        Assert.That(Assert.Throws<RequestFailedException>(() => _ = poller.Result), Is.SameAs(failure));
        Assert.That(Assert.ThrowsAsync<RequestFailedException>(async () => await poller.PollAsync()), Is.SameAs(failure));
        Assert.That(calls, Is.EqualTo(1));
    }

    private static CosmosThroughputResponse OfferResponse(double charge, bool pending) => CosmosThroughputResponse.DecodeOffer(
        new() { StatusCode = pending ? 202 : 200, RequestCharge = charge }, pending ? null : BinaryData.FromString("""{"content":{"offerThroughput":600}}"""), pending);

    private sealed class Pages(params NativeFeedPage[] pages) : IFeedCursor
    {
        private int _index;
        public Task<NativeFeedPage> NextAsync() => Task.FromResult(pages[_index++]);
        public Task<string> CheckpointAsync() => throw new AssertionException("Offer discovery should not request a checkpoint.");
        public void Dispose() { }
    }
}