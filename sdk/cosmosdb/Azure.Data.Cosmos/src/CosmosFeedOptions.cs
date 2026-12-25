// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Azure.Data.Cosmos;

/// <summary>Query plan provider. Default inherits the driver setting.</summary>
public enum CosmosQueryPlanMode
{
    /// <summary>Inherit the query plan provider.</summary>
    Default,
    /// <summary>Prefer a local query plan when available.</summary>
    LocalPreferred,
    /// <summary>Request query plans from the Gateway.</summary>
    GatewayOnly,
}

/// <summary>The changes to return. All versions and deletes requires an account supporting that mode.</summary>
public enum CosmosChangeFeedMode
{
    /// <summary>Return the most recent version of changed items.</summary>
    LatestVersion = 1,
    /// <summary>Return intermediate versions and deletions within the account's retention period.</summary>
    AllVersionsAndDeletes = 2,
}

/// <summary>An explicit change-feed starting position. Use the same position, scope and mode when resuming.</summary>
public sealed class CosmosChangeFeedStartFrom
{
    private CosmosChangeFeedStartFrom(uint kind, string timestamp = null) => (Kind, Timestamp) = (kind, timestamp);
    internal uint Kind { get; }
    internal string Timestamp { get; }
    /// <summary>Starts at the beginning of available latest-version history.</summary>
    public static CosmosChangeFeedStartFrom Beginning { get; } = new(1);
    /// <summary>Starts when the driver first polls each range.</summary>
    public static CosmosChangeFeedStartFrom Now { get; } = new(2);
    /// <summary>Starts at a UTC instant in latest-version history. The service uses second precision.</summary>
    public static CosmosChangeFeedStartFrom FromTime(DateTimeOffset time) =>
        new(3, time.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.FFFFFFF'Z'", CultureInfo.InvariantCulture));
}

/// <summary>Common options for a resumable item query.</summary>
public sealed class CosmosQueryOptions
{
    /// <summary>Shared native operation settings.</summary>
    public CosmosOperationOptions Operation { get; init; }
    /// <summary>Maximum items requested per page; zero uses the driver default.</summary>
    public int PageSizeHint { get; init; }
    /// <summary>Initial physical partition limit; zero uses the driver default.</summary>
    public uint MaxFanOut { get; init; }
    /// <summary>Opaque checkpoint for this query and scope.</summary>
    public string ContinuationToken { get; init; }
    /// <summary>Explicit session token, or null to use captured session state.</summary>
    public string SessionToken { get; init; }
    /// <summary>Selects the query plan provider.</summary>
    public CosmosQueryPlanMode QueryPlanMode { get; init; }
    /// <summary>Requests index utilization metrics. Null inherits.</summary>
    public bool? PopulateIndexMetrics { get; init; }
    /// <summary>Requests query execution metrics. Null inherits.</summary>
    public bool? PopulateQueryMetrics { get; init; }
}

/// <summary>Options for polling changes. Empty or HTTP 304 pages do not exhaust the feed.</summary>
public sealed class CosmosChangeFeedOptions
{
    /// <summary>Shared native operation settings.</summary>
    public CosmosOperationOptions Operation { get; init; }
    /// <summary>Maximum items requested per page; zero uses the driver default.</summary>
    public int PageSizeHint { get; init; }
    /// <summary>Initial physical partition limit; zero uses the driver default.</summary>
    public uint MaxFanOut { get; init; }
    /// <summary>Opaque planner checkpoint, not the service ETag.</summary>
    public string ContinuationToken { get; init; }
    /// <summary>Optional explicit session token.</summary>
    public string SessionToken { get; init; }
    /// <summary>Selects the changes to return.</summary>
    public CosmosChangeFeedMode Mode { get; init; } = CosmosChangeFeedMode.LatestVersion;
}

/// <summary>Options for read many. Read many cannot resume from a checkpoint.</summary>
public sealed class CosmosReadManyOptions
{
    /// <summary>Shared native operation settings.</summary>
    public CosmosOperationOptions Operation { get; init; }
    /// <summary>Maximum items requested per page; zero uses the driver default.</summary>
    public int PageSizeHint { get; init; }
    /// <summary>Initial physical partition limit, not a concurrency setting.</summary>
    public uint MaxFanOut { get; init; }
    /// <summary>Optional explicit session token.</summary>
    public string SessionToken { get; init; }
}

/// <summary>Pagination options for a database or container resource query.</summary>
public sealed class CosmosManagementQueryOptions
{
    /// <summary>Shared native operation settings.</summary>
    public CosmosOperationOptions Operation { get; init; }
    /// <summary>Maximum resources requested per page; zero uses the driver default.</summary>
    public int PageSizeHint { get; init; }
    /// <summary>Opaque service continuation from the last delivered page.</summary>
    public string ContinuationToken { get; init; }
}

/// <summary>Response metadata copied before releasing the native completion.</summary>
public sealed class CosmosFeedMetadata
{
    internal CosmosFeedMetadata() { }

    internal CosmosFeedMetadata(CosmosResponse response)
    {
        StatusCode = response.Status;
        SubStatusCode = response.SubStatusCode;
        FromWire = response.Native.FromWire;
        RequestCharge = response.RequestCharge;
        ActivityId = response.ActivityId;
        ETag = response.ETag;
        SessionToken = response.SessionToken;
        ServiceContinuation = response.Headers.GetValueOrDefault("x-ms-continuation");
        IndexMetrics = response.Headers.GetValueOrDefault("x-ms-cosmos-index-utilization");
        QueryMetrics = response.Headers.GetValueOrDefault("x-ms-documentdb-query-metrics");
        DiagnosticsSnapshot = response.DiagnosticsSnapshot;
    }
    /// <summary>HTTP status, or zero when no HTTP request was needed.</summary>
    public int StatusCode { get; internal set; }
    /// <summary>Cosmos DB substatus, or zero when absent.</summary>
    public int SubStatusCode { get; internal set; }
    /// <summary>Native request count including retries.</summary>
    public uint AttemptCount => DiagnosticsSnapshot?.AttemptCount ?? 0;
    /// <summary>RU cost, including logical-key scope setup on the first fetch.</summary>
    public double RequestCharge { get; internal set; }
    /// <summary>Service activity ID.</summary>
    public string ActivityId { get; internal set; }
    /// <summary>Session token for this page.</summary>
    public string SessionToken { get; internal set; }
    /// <summary>Service ETag; not a change feed checkpoint.</summary>
    public string ETag { get; internal set; }
    /// <summary>Index utilization metrics, when supplied.</summary>
    public string IndexMetrics { get; internal set; }
    /// <summary>Query execution metrics, when supplied.</summary>
    public string QueryMetrics { get; internal set; }
    /// <summary>Owned diagnostics for the page's native completion, when available.</summary>
    public CosmosDiagnostics DiagnosticsSnapshot { get; internal init; }
    /// <summary>UTF-8 diagnostics JSON at the configured verbosity, when available.</summary>
    public BinaryData Diagnostics => DiagnosticsSnapshot?.Json;
    internal string ServiceContinuation { get; set; }
    internal bool FromWire { get; set; }
    internal void IncludeSetup(CosmosFeedMetadata setup)
    {
        if (setup == null) return;
        RequestCharge += setup.RequestCharge;
        ActivityId ??= setup.ActivityId;
    }
}

/// <summary>A single page with independently owned results. Consult the pager, not the item count, for exhaustion.</summary>
public sealed class CosmosFeedPage<T>
{
    internal CosmosFeedPage(IReadOnlyList<T> items, CosmosFeedMetadata metadata) => (Items, Metadata) = (items, metadata);
    /// <summary>The items on this page.</summary>
    public IReadOnlyList<T> Items { get; }
    /// <summary>Metadata for this page.</summary>
    public CosmosFeedMetadata Metadata { get; }
    /// <summary>Owned diagnostics for this page, when available.</summary>
    public CosmosDiagnostics DiagnosticsSnapshot => Metadata.DiagnosticsSnapshot;
}

/// <summary>Metadata from a change envelope; both fields are optional.</summary>
public sealed class CosmosChangeFeedMetadata
{
    /// <summary>The service operation name, such as create, replace or delete.</summary>
    [JsonPropertyName("operationType")] public string OperationType { get; init; }
    /// <summary>Logical sequence number, if present.</summary>
    [JsonPropertyName("lsn")] public long? Lsn { get; init; }
}

/// <summary>A typed change envelope. Plain documents are returned as raw entries and must be decoded directly.</summary>
public sealed class CosmosChangeFeedItem<T>
{
    /// <summary>Current item image, or the default value when absent.</summary>
    [JsonPropertyName("current")] public T Current { get; init; }
    /// <summary>Previous item image, or the default value when absent.</summary>
    [JsonPropertyName("previous")] public T Previous { get; init; }
    /// <summary>Service change metadata when present.</summary>
    [JsonPropertyName("metadata")] public CosmosChangeFeedMetadata Metadata { get; init; }

    /// <summary>Decodes a raw change envelope; use a nullable model type for optional value-type images.</summary>
    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    public static CosmosChangeFeedItem<T> Decode(BinaryData raw) => ReadEnvelope(raw).Deserialize<CosmosChangeFeedItem<T>>(CosmosFeedSettings.Json);

    /// <summary>Decodes a raw change using serialization metadata for the complete envelope.</summary>
#pragma warning disable AZC0014 // The source-generated metadata overload is the Native AOT alternative.
    public static CosmosChangeFeedItem<T> Decode(BinaryData raw, JsonTypeInfo<CosmosChangeFeedItem<T>> typeInfo) => ReadEnvelope(raw).Deserialize(typeInfo);
#pragma warning restore AZC0014

    private static JsonElement ReadEnvelope(BinaryData raw)
    {
        ArgumentNullException.ThrowIfNull(raw);
        JsonElement e = raw.ToObjectFromJson(CosmosJsonContext.Default.JsonElement);
        if (e.ValueKind != JsonValueKind.Object || !(e.TryGetProperty("current", out _) || e.TryGetProperty("previous", out _) || e.TryGetProperty("metadata", out _)))
            throw new JsonException("Expected a change envelope with current, previous or metadata.");
        return e;
    }
}

internal static class CosmosFeedSettings
{
    internal static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };
    internal static void ValidateToken(string token, string name)
    {
        if (token?.Contains('\0') == true) throw new ArgumentException("Value must not contain NUL.", name);
    }
}