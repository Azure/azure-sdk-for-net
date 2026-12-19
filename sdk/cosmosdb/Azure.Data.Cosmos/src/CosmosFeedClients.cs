// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;
using Azure.Data.Cosmos.Interop;

namespace Azure.Data.Cosmos;

public partial class CosmosContainer
{
    /// <summary>Creates a lazy, typed SQL query over an explicit scope. Dispose the pager if iteration stops early.</summary>
    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    public CosmosFeedPager<T> CreateQueryItemsPager<T>(CosmosQuery query, CosmosFeedScope scope, CosmosQueryOptions options = null) =>
        CreateQueryItemsPagerCore(query, scope, options, DecodeItem<T>);

    /// <summary>Creates a query pager using the supplied metadata to deserialize each result.</summary>
#pragma warning disable AZC0014 // The source-generated metadata overload is the Native AOT alternative.
    public CosmosFeedPager<T> CreateQueryItemsPager<T>(JsonTypeInfo<T> typeInfo, CosmosQuery query, CosmosFeedScope scope, CosmosQueryOptions options = null)
#pragma warning restore AZC0014
    {
        ArgumentNullException.ThrowIfNull(typeInfo);
        return CreateQueryItemsPagerCore(query, scope, options, raw => raw.ToObjectFromJson(typeInfo));
    }

    /// <summary>Creates a query pager returning the raw JSON of each result.</summary>
    public CosmosFeedPager<BinaryData> CreateQueryItemsPager(CosmosQuery query, CosmosFeedScope scope, CosmosQueryOptions options = null) =>
        CreateQueryItemsPagerCore(query, scope, options, static raw => raw);

    private CosmosFeedPager<T> CreateQueryItemsPagerCore<T>(CosmosQuery query, CosmosFeedScope scope, CosmosQueryOptions options, Func<BinaryData, T> decode)
    {
        options ??= new CosmosQueryOptions();
        var spec = new FeedRequest
        {
            Kind = FeedKind.Items, Database = Database.Id, Container = Id, Query = query, Scope = scope,
            Size = options.PageSizeHint, FanOut = options.MaxFanOut, Token = options.ContinuationToken, Session = options.SessionToken,
            Operation = options.Operation, Plan = options.QueryPlanMode, IndexMetrics = options.PopulateIndexMetrics, QueryMetrics = options.PopulateQueryMetrics,
        };
        return new CosmosFeedPager<T>(new FeedPagerState<T>(spec, Database.Client, decode));
    }

    /// <summary>Creates a pull change feed. Poll once per call; choose your own delay after empty or HTTP 304 pages.</summary>
    /// <remarks>Use the checkpoint, not the ETag, for resumption. A checkpoint does not acknowledge application processing.</remarks>
    public CosmosFeedPager<BinaryData> CreateChangeFeedPager(CosmosFeedScope scope, CosmosChangeFeedStartFrom startFrom, CosmosChangeFeedOptions options = null)
    {
        options ??= new CosmosChangeFeedOptions();
        var spec = new FeedRequest
        {
            Kind = FeedKind.Change, Database = Database.Id, Container = Id, Scope = scope, Start = startFrom,
            Mode = options.Mode, Size = options.PageSizeHint, FanOut = options.MaxFanOut, Token = options.ContinuationToken,
            Session = options.SessionToken, Operation = options.Operation,
        };
        return new CosmosFeedPager<BinaryData>(new FeedPagerState<BinaryData>(spec, Database.Client, static raw => raw));
    }

    /// <summary>Creates a non-resumable pager for selected IDs or partitions. Missing items are omitted; order is unspecified.</summary>
    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    public CosmosFeedReader<T> CreateReadManyItemsPager<T>(CosmosReadManySelection selection, CosmosReadManyOptions options = null) =>
        CreateReadManyItemsPagerCore(selection, options, DecodeItem<T>);

    /// <summary>Creates a read-many pager using the supplied metadata to deserialize each item.</summary>
#pragma warning disable AZC0014 // The source-generated metadata overload is the Native AOT alternative.
    public CosmosFeedReader<T> CreateReadManyItemsPager<T>(JsonTypeInfo<T> typeInfo, CosmosReadManySelection selection, CosmosReadManyOptions options = null)
#pragma warning restore AZC0014
    {
        ArgumentNullException.ThrowIfNull(typeInfo);
        return CreateReadManyItemsPagerCore(selection, options, raw => raw.ToObjectFromJson(typeInfo));
    }

    /// <summary>Creates a read-many pager returning the raw JSON of each item.</summary>
    public CosmosFeedReader<BinaryData> CreateReadManyItemsPager(CosmosReadManySelection selection, CosmosReadManyOptions options = null) =>
        CreateReadManyItemsPagerCore(selection, options, static raw => raw);

    private CosmosFeedReader<T> CreateReadManyItemsPagerCore<T>(CosmosReadManySelection selection, CosmosReadManyOptions options, Func<BinaryData, T> decode)
    {
        options ??= new CosmosReadManyOptions();
        var spec = new FeedRequest
        {
            Kind = FeedKind.ReadMany, Database = Database.Id, Container = Id, Selection = selection,
            Size = options.PageSizeHint, FanOut = options.MaxFanOut, Session = options.SessionToken, Operation = options.Operation,
        };
        return new CosmosFeedReader<T>(new FeedPagerState<T>(spec, Database.Client, decode));
    }

    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    internal static T DecodeItem<T>(BinaryData raw) => typeof(T) == typeof(BinaryData) ? (T)(object)raw : raw.ToObjectFromJson<T>(CosmosFeedSettings.Json);

    /// <summary>Discovers current routing intervals in native order. Force refresh requests a routing-map refresh, not a new identity for each worker.</summary>
    public Task<CosmosFeedPage<CosmosFeedRange>> GetFeedRangesAsync(bool forceRefresh = false, CancellationToken cancellationToken = default) =>
        FeedWait.Run(WithFeedContainerAsync((native, c) => native.DiscoverFeedRangesAsync(c, forceRefresh), cancellationToken), cancellationToken);

    /// <summary>Converts a complete key or prefix to persistable EPK bounds using the current native key definition.</summary>
    public Task<CosmosFeedRange> GetFeedRangeForPartitionKeyAsync(CosmosPartitionKey partitionKey, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        NativeCosmosClient.ValidateFeedKey(partitionKey);
        return FeedWait.Run(WithFeedContainerAsync((_, c) => Task.FromResult(NativeCosmosClient.FeedRangeForKey(c, partitionKey)), cancellationToken), cancellationToken);
    }

    private async Task<T> WithFeedContainerAsync<T>(Func<NativeCosmosClient, nint, Task<T>> run, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        using var lease = await Database.Client.AcquireLeaseAsync(token).ConfigureAwait(false);
        var native = lease.Native;
        token.ThrowIfCancellationRequested();
        nint container = await native.ResolveFeedContainerAsync(Database.Id, Id).ConfigureAwait(false);
        try
        {
            token.ThrowIfCancellationRequested();
            return await run(native, container).ConfigureAwait(false);
        }
        finally { NativeMethods.ContainerRefFree(container); }
    }
}

public partial class CosmosClient
{
    /// <summary>Queries database resource objects without resolving a container. Construction performs no I/O.</summary>
    public CosmosFeedPager<CosmosDatabaseProperties> CreateQueryDatabasesPager(CosmosQuery query, CosmosManagementQueryOptions options = null) =>
        CreateManagementFeed(FeedKind.Databases, null, query, options, CosmosJsonContext.Feed.CosmosDatabaseProperties);

    internal CosmosFeedPager<T> CreateManagementFeed<T>(FeedKind kind, string db, CosmosQuery query, CosmosManagementQueryOptions options, JsonTypeInfo<T> typeInfo)
    {
        options ??= new CosmosManagementQueryOptions();
        var spec = new FeedRequest { Kind = kind, Database = db, Query = query, Operation = options.Operation, Size = options.PageSizeHint, Token = options.ContinuationToken };
        return new CosmosFeedPager<T>(new FeedPagerState<T>(spec, this, raw =>
        {
            using var doc = JsonDocument.Parse(raw.ToMemory());
            if (doc.RootElement.ValueKind != JsonValueKind.Object) throw new JsonException("Management queries must return resource objects.");
            return doc.RootElement.Deserialize(typeInfo);
        }));
    }
}

public partial class CosmosDatabase
{
    /// <summary>Queries this database's container resource objects. Continuations are opaque server tokens.</summary>
    public CosmosFeedPager<CosmosContainerProperties> CreateQueryContainersPager(CosmosQuery query, CosmosManagementQueryOptions options = null) =>
        Client.CreateManagementFeed(FeedKind.Containers, Id, query, options, CosmosJsonContext.Feed.CosmosContainerProperties);
}