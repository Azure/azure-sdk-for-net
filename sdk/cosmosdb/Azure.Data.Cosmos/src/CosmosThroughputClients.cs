// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Data.Cosmos.Interop;

namespace Azure.Data.Cosmos;

public partial class CosmosDatabase
{
    /// <summary>Reads this database's shared throughput. Null properties mean it has no offer. Requires an account key.</summary>
    public Task<CosmosThroughputResponse> ReadThroughputAsync(CosmosReadThroughputOptions options = null, CancellationToken cancellationToken = default) =>
        Client.ReadResourceThroughputAsync(Id, null, options, cancellationToken);

    /// <summary>Begins replacing this database's shared throughput. Requires an account key.</summary>
    public Task<CosmosThroughputPoller> BeginReplaceThroughputAsync(CosmosThroughputProperties properties, CosmosBeginReplaceThroughputOptions options = null, CancellationToken cancellationToken = default) =>
        Client.BeginReplaceResourceThroughputAsync(Id, null, properties, options, cancellationToken);
}

public partial class CosmosContainer
{
    /// <summary>Reads dedicated throughput. Shared-throughput and serverless containers return null properties; this never reads the parent offer.</summary>
    /// <remarks>All offer operations, including reads, require an account key.</remarks>
    public Task<CosmosThroughputResponse> ReadThroughputAsync(CosmosReadThroughputOptions options = null, CancellationToken cancellationToken = default) =>
        Database.Client.ReadResourceThroughputAsync(Database.Id, Id, options, cancellationToken);

    /// <summary>Begins replacing dedicated throughput. If none exists, fails with HTTP 404 and substatus 20301; it never replaces the parent offer.</summary>
    /// <remarks>Requires an account key. Cancelling a wait does not roll back an admitted replacement.</remarks>
    public Task<CosmosThroughputPoller> BeginReplaceThroughputAsync(CosmosThroughputProperties properties, CosmosBeginReplaceThroughputOptions options = null, CancellationToken cancellationToken = default) =>
        Database.Client.BeginReplaceResourceThroughputAsync(Database.Id, Id, properties, options, cancellationToken);
}

public partial class CosmosClient
{
    internal Task<CosmosThroughputResponse> ReadResourceThroughputAsync(string database, string container, CosmosReadThroughputOptions options, CancellationToken token)
    {
        options?.Operation?.Validate();
        RequireKey();
        return WithThroughputBudgetAsync(options?.Operation, async (native, ct) =>
            (await FindOfferAsync(native, database, container, options?.Operation, ct).ConfigureAwait(false)).Response, token);
    }

    internal Task<CosmosThroughputPoller> BeginReplaceResourceThroughputAsync(string database, string container, CosmosThroughputProperties properties,
        CosmosBeginReplaceThroughputOptions options, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Validate();
        CosmosItemOptions.ValidateConditions(options?.IfMatchETag, null);
        options?.Operation?.Validate();
        RequireKey();
        CosmosOperationOptions operation = options?.Operation;
        return WithThroughputBudgetAsync(operation, async (native, ct) =>
        {
            var (current, offer) = await FindOfferAsync(native, database, container, operation, ct).ConfigureAwait(false);
            try
            {
                if (offer == null) throw new CosmosNoThroughputOfferException(current);
                string id = offer.IdForReplacement();
                var replace = new NativeManagementRequest(ManagementKind.ReplaceOffer, Body: offer.ReplaceBody(properties), Operation: operation,
                    OfferId: id, IfMatchETag: options?.IfMatchETag);
                var response = new CosmosResponse(await native.SubmitManagementAsync(replace, ct).ConfigureAwait(false));
                var initial = CosmosThroughputResponse.FromOffer(response);
                // Capture only the managed client, offer ID and read options. No native handle or write precondition escapes.
                var read = new NativeManagementRequest(ManagementKind.ReadOffer, Operation: operation, OfferId: id);
                return new CosmosThroughputPoller(initial.WithCharge(initial.RequestCharge + current.RequestCharge),
                    async pollToken => CosmosThroughputResponse.FromOffer(await ManagementOperationAsync(read, pollToken).ConfigureAwait(false)));
            }
            catch (Exception ex)
            {
                ThroughputAccounting.Include(ex, current.Metadata, current.RequestCharge);
                throw;
            }
        }, token);
    }

    private async Task<T> WithThroughputBudgetAsync<T>(CosmosOperationOptions operation, Func<NativeCosmosClient, CancellationToken, Task<T>> run, CancellationToken token)
    {
        // A request-level deadline covers discovery AND submission, not a fresh timeout for each page.
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(token);
        if (operation?.EndToEndTimeout is TimeSpan timeout)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(timeout, TimeSpan.Zero);
            // Larger durations exceed the managed timer range; the native timeout and caller cancellation still apply.
            if (timeout.TotalMilliseconds <= uint.MaxValue - 1) budget.CancelAfter(timeout < TimeSpan.FromSeconds(1) ? TimeSpan.FromSeconds(1) : timeout);
        }
        CancellationToken ct = budget.Token;
        return await ExecuteAsync(native => run(native, ct), ct).ConfigureAwait(false);
    }

    private static async Task<(CosmosThroughputResponse Response, ThroughputOffer Offer)> FindOfferAsync(NativeCosmosClient native, string database,
        string container, CosmosOperationOptions operation, CancellationToken token)
    {
        var target = new NativeManagementRequest(container == null ? ManagementKind.ReadDatabase : ManagementKind.ReadContainer, database, container, Operation: operation);
        var resource = new CosmosResponse(await native.SubmitManagementAsync(target, token).ConfigureAwait(false));
        var metadata = new CosmosFeedMetadata(resource);
        FeedRequest spec;
        IFeedCursor cursor;
        try
        {
            token.ThrowIfCancellationRequested();
            spec = ThroughputLookup.Query(resource.Content, operation);
            (cursor, _) = await NativeFeedScope.OpenAsync(native, spec, spec.Validate(), token).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            ex.Data["ThroughputResourceResponse"] = resource;
            ThroughputAccounting.Include(ex, metadata, metadata.RequestCharge);
            throw;
        }
        using (cursor) return await ThroughputLookup.ReadPagesAsync(cursor, metadata, token).ConfigureAwait(false);
    }
}

internal static class ThroughputLookup
{
    internal static FeedRequest Query(BinaryData resource, CosmosOperationOptions options)
    {
        if (resource == null) throw new JsonException("Resource response has no _rid.");
        using var doc = JsonDocument.Parse(resource.ToMemory());
        if (doc.RootElement.ValueKind != JsonValueKind.Object || !doc.RootElement.TryGetProperty("_rid", out var rid) ||
            rid.ValueKind != JsonValueKind.String || string.IsNullOrEmpty(rid.GetString())) throw new JsonException("Resource response has no _rid.");
        return new FeedRequest { Kind = FeedKind.Offers, Operation = options, Query = new CosmosQuery("SELECT * FROM c WHERE c.offerResourceId = @rid").WithParameter("@rid", rid.GetString(), CosmosJsonContext.Default.String) };
    }

    internal static async Task<(CosmosThroughputResponse Response, ThroughputOffer Offer)> ReadPagesAsync(IFeedCursor cursor, CosmosFeedMetadata metadata, CancellationToken token)
    {
        double charge = metadata.RequestCharge;
        try
        {
            while (true)
            {
                token.ThrowIfCancellationRequested();
                var page = await cursor.NextAsync().ConfigureAwait(false);
                charge += page.Metadata.RequestCharge;
                if (!page.End) metadata = page.Metadata; // A synthetic end record has no HTTP response.
                token.ThrowIfCancellationRequested();
                if (page.Items.Length != 0)
                {
                    BinaryData raw = page.Items[0];
                    ThroughputOffer offer;
                    try { offer = ThroughputOffer.Decode(raw); }
                    catch (JsonException ex) { ex.Data[nameof(CosmosResponse.Content)] = raw; throw; }
                    return (new(metadata, charge, offer.Properties, offer.ETag, false), offer);
                }
                if (page.End) return (new(metadata, charge, null, null, false), null);
            }
        }
        catch (Exception ex)
        {
            ThroughputAccounting.Include(ex, metadata, charge);
            throw;
        }
    }
}

/// <summary>Attempted to replace throughput for a resource without its own provisioned throughput offer.</summary>
public sealed class CosmosNoThroughputOfferException : RequestFailedException
{
    internal CosmosNoThroughputOfferException(CosmosThroughputResponse lookup) : base(404, "No throughput offer exists for this resource.") => Lookup = lookup;
    /// <summary>Client-generated Cosmos DB substatus for an absent offer.</summary>
    public int SubStatusCode => 20301;
    /// <summary>Offer-discovery metadata, including the total request charge.</summary>
    public CosmosThroughputResponse Lookup { get; }
}

/// <summary>Throughput and metadata for this resource only.</summary>
public sealed class CosmosThroughputResponse
{
    internal CosmosThroughputResponse(CosmosFeedMetadata metadata, double charge, CosmosThroughputProperties properties, string etag, bool pending) =>
        (Metadata, RequestCharge, Properties, ETag, Pending) = (metadata, charge, properties, etag, pending);

    internal bool Pending { get; }
    internal CosmosThroughputResponse WithCharge(double charge) => new(Metadata, charge, Properties, ETag, Pending);
    /// <summary>Throughput settings, or null if no offer exists or the pending response was bodyless.</summary>
    public CosmosThroughputProperties Properties { get; }
    /// <summary>Metadata for the most recent service request, not the aggregate charge.</summary>
    public CosmosFeedMetadata Metadata { get; }
    /// <summary>Owned diagnostics for the most recent service request, when available.</summary>
    public CosmosDiagnostics DiagnosticsSnapshot => Metadata.DiagnosticsSnapshot;
    /// <summary>HTTP status code for the most recent service request.</summary>
    public int Status => Metadata.StatusCode;
    /// <summary>Request units including resource discovery, all offer pages, submission, and any polls.</summary>
    public double RequestCharge { get; }
    /// <summary>The offer's ETag. Use this, not a container or database ETag, for conditional throughput replacement.</summary>
    public string ETag { get; }
    /// <summary>The activity ID from the last service response.</summary>
    public string ActivityId => Metadata.ActivityId;
    /// <summary>The session token from the last service response.</summary>
    public string SessionToken => Metadata.SessionToken;

    internal static CosmosThroughputResponse FromOffer(CosmosResponse response)
    {
        var metadata = new CosmosFeedMetadata(response);
        try
        {
            return DecodeOffer(metadata, response.Content, IsPending(response.Status, response.Headers));
        }
        catch (JsonException ex) { ex.Data[nameof(CosmosResponse)] = response; throw; }
    }

    internal static bool IsPending(int status, IReadOnlyDictionary<string, string> headers) =>
        status == 202 || headers.TryGetValue("x-ms-offer-replace-pending", out string value) && string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);

    internal static CosmosThroughputResponse DecodeOffer(CosmosFeedMetadata metadata, BinaryData content, bool pending)
    {
        CosmosThroughputProperties properties = null;
        if (content != null && !content.ToMemory().IsEmpty) properties = ThroughputOffer.Decode(content).Properties;
        else if (!pending) throw new JsonException("Terminal throughput response has no offer body.");
        return new(metadata, metadata.RequestCharge, properties, metadata.ETag, pending);
    }
}

internal static class ThroughputAccounting
{
    // Keep the original exception (and raw failed response, if available) and attach the cumulative cost.
    internal static double Include(Exception error, CosmosFeedMetadata previous, double previousCharge)
    {
        var failed = error.Data[nameof(CosmosFeedMetadata)] as CosmosFeedMetadata;
        if (failed == null && error.Data[nameof(CosmosResponse)] is CosmosResponse raw) failed = new CosmosFeedMetadata(raw);
        double charge = previousCharge + (failed?.RequestCharge ?? 0);
        error.Data[nameof(CosmosFeedMetadata)] = new CosmosFeedMetadata
        {
            StatusCode = failed?.StatusCode ?? (error is RequestFailedException service ? service.Status : error is NativeOperationException native ? native.HttpStatusCode : previous.StatusCode),
            SubStatusCode = failed?.SubStatusCode ?? (error is CosmosNoThroughputOfferException missing ? missing.SubStatusCode : error is NativeOperationException n ? n.SubStatusCode : 0),
            RequestCharge = charge, ActivityId = failed?.ActivityId ?? previous.ActivityId, SessionToken = failed?.SessionToken ?? previous.SessionToken,
            DiagnosticsSnapshot = failed?.DiagnosticsSnapshot ?? previous.DiagnosticsSnapshot, ETag = failed?.ETag ?? previous.ETag,
        };
        return charge;
    }
}