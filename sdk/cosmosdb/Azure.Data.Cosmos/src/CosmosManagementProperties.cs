// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Azure.Data.Cosmos;

/// <summary>Identity and service-assigned metadata of a Cosmos DB database or container.</summary>
public abstract class CosmosResourceProperties
{
    private protected CosmosResourceProperties() { }

    /// <summary>The user-assigned name of the resource.</summary>
    [JsonPropertyName("id")] public string Id { get; set; }
    /// <summary>The service-assigned resource ID, not the user-assigned name.</summary>
    [JsonInclude, JsonPropertyName("_rid")] public string ResourceId { get; internal set; }
    /// <summary>The service-assigned self link.</summary>
    [JsonInclude, JsonPropertyName("_self")] public string SelfLink { get; internal set; }
    /// <summary>The opaque version of the resource, suitable for an If-Match condition.</summary>
    [JsonInclude, JsonPropertyName("_etag")] public string ETag { get; internal set; }
    /// <summary>The last modification time in UTC, if supplied by the service.</summary>
    [JsonIgnore] public DateTimeOffset? LastModified { get; private set; }

    // _ts is read-only on the wire. In particular it must not be replayed by a container replacement.
    [JsonInclude, JsonPropertyName("_ts"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    internal long? Timestamp
    {
        get => null;
        set => LastModified = value is null or 0 ? null : DateTimeOffset.FromUnixTimeSeconds(value.Value);
    }
}

/// <summary>Database metadata. Only <see cref="CosmosResourceProperties.Id"/> is sent on create.</summary>
public sealed class CosmosDatabaseProperties : CosmosResourceProperties { }

/// <summary>Container configuration. Read the current properties before changing them so immutable and unmodeled settings survive replacement.</summary>
public sealed class CosmosContainerProperties : CosmosResourceProperties
{
    /// <summary>Ordered partition key paths. Required on create and immutable thereafter.</summary>
    [JsonPropertyName("partitionKey")] public CosmosPartitionKeyDefinition PartitionKeyDefinition { get; set; }
    /// <summary>Default item TTL in seconds. Null disables TTL; -1 enables TTL without a default expiration.</summary>
    [JsonPropertyName("defaultTtl")] public int? DefaultTimeToLive { get; set; }
    /// <summary>Analytical store TTL in seconds, when configured.</summary>
    [JsonPropertyName("analyticalStorageTtl")] public int? AnalyticalStoreTimeToLiveInSeconds { get; set; }
    /// <summary>Index definitions. Null uses the service default.</summary>
    [JsonPropertyName("indexingPolicy")] public CosmosIndexingPolicy IndexingPolicy { get; set; }
    /// <summary>Uniqueness constraints within each logical partition. Can only be configured on create.</summary>
    [JsonPropertyName("uniqueKeyPolicy")] public CosmosUniqueKeyPolicy UniqueKeyPolicy { get; set; }
    /// <summary>Multi-writer conflict resolution settings.</summary>
    [JsonPropertyName("conflictResolutionPolicy")] public CosmosConflictResolutionPolicy ConflictResolutionPolicy { get; set; }
    /// <summary>Vector embedding definitions.</summary>
    [JsonPropertyName("vectorEmbeddingPolicy")] public CosmosVectorEmbeddingPolicy VectorEmbeddingPolicy { get; set; }
    /// <summary>Languages and paths used for full-text search.</summary>
    [JsonPropertyName("fullTextPolicy")] public CosmosFullTextPolicy FullTextPolicy { get; set; }
    /// <summary>Retention settings for all versions and deletes.</summary>
    [JsonPropertyName("changeFeedPolicy")] public CosmosChangeFeedPolicy ChangeFeedPolicy { get; set; }

    [JsonInclude, JsonExtensionData] internal Dictionary<string, JsonElement> AdditionalProperties { get; set; }
}

/// <summary>Ordered partition key paths and their hash algorithm.</summary>
public sealed class CosmosPartitionKeyDefinition
{
    private string _kind;
    private int _version;

    /// <summary>Creates a new partition key definition using version 2.</summary>
    public CosmosPartitionKeyDefinition() { }

    // An absent version in a service response means v1, not the default for new definitions.
    [JsonConstructor]
    internal CosmosPartitionKeyDefinition(int version = 1) => _version = version;

    /// <summary>Partition key paths, for example <c>["/tenantId", "/userId"]</c>.</summary>
    [JsonPropertyName("paths")] public IReadOnlyList<string> Paths { get; set; }
    /// <summary>Hash for one path, MultiHash for a hierarchy. Inferred from the paths when unspecified.</summary>
    [JsonPropertyName("kind")]
    public string Kind
    {
        get => !string.IsNullOrEmpty(_kind) ? _kind : Paths?.Count switch { 1 => "Hash", > 1 => "MultiHash", _ => null };
        set => _kind = value;
    }
    /// <summary>New definitions default to version 2. A legacy service definition with no version uses version 1.</summary>
    [JsonPropertyName("version")] public int Version { get => _version == 0 ? 2 : _version; set => _version = value; }

    [JsonInclude, JsonExtensionData] internal Dictionary<string, JsonElement> AdditionalProperties { get; set; }
}

/// <summary>Indexing configuration for items in a container.</summary>
public sealed class CosmosIndexingPolicy
{
    /// <summary>Whether writes are indexed automatically.</summary>
    [JsonPropertyName("automatic")] public bool Automatic { get; set; }
    /// <summary>Indexing mode, for example consistent or none.</summary>
    [JsonPropertyName("indexingMode")] public string IndexingMode { get; set; }
    /// <summary>Paths to include in the index.</summary>
    [JsonPropertyName("includedPaths")] public IReadOnlyList<CosmosIncludedPath> IncludedPaths { get; set; }
    /// <summary>Paths to exclude from the index.</summary>
    [JsonPropertyName("excludedPaths")] public IReadOnlyList<CosmosExcludedPath> ExcludedPaths { get; set; }
    /// <summary>Composite indexes, each an ordered list of paths and sort directions.</summary>
    [JsonPropertyName("compositeIndexes")] public IReadOnlyList<IReadOnlyList<CosmosCompositeIndex>> CompositeIndexes { get; set; }
    /// <summary>Geometry indexes.</summary>
    [JsonPropertyName("spatialIndexes")] public IReadOnlyList<CosmosSpatialIndex> SpatialIndexes { get; set; }
    /// <summary>Vector indexes and tuning parameters.</summary>
    [JsonPropertyName("vectorIndexes")] public IReadOnlyList<CosmosVectorIndex> VectorIndexes { get; set; }
    /// <summary>Indexed full-text paths.</summary>
    [JsonPropertyName("fullTextIndexes")] public IReadOnlyList<CosmosFullTextIndex> FullTextIndexes { get; set; }

    // The Go wire contract omits empty optional index arrays (not just null arrays).
    // Normalize on the wire instead of modifying the caller's policy or projecting away extension data.
    internal static void ConfigureWire(System.Text.Json.Serialization.Metadata.JsonTypeInfo info)
    {
        if (info.Type != typeof(CosmosIndexingPolicy) && info.Type != typeof(CosmosVectorIndex)) return;
        foreach (var property in info.Properties)
        {
            if (property.Name is "includedPaths" or "excludedPaths" or "compositeIndexes" or "spatialIndexes" or "vectorIndexes" or "fullTextIndexes" or "vectorIndexShardKey")
                property.ShouldSerialize = static (_, value) => value is System.Collections.ICollection c ? c.Count != 0 :
                    value is System.Collections.IEnumerable sequence && System.Linq.Enumerable.Any(System.Linq.Enumerable.Cast<object>(sequence));
        }
    }

    [JsonInclude, JsonExtensionData] internal Dictionary<string, JsonElement> AdditionalProperties { get; set; }
}

/// <summary>A path participating in an index or indexing policy.</summary>
public abstract class CosmosIndexPath
{
    private protected CosmosIndexPath() { }
    /// <summary>The service indexing path.</summary>
    [JsonPropertyName("path")] public string Path { get; set; }
    // Includes legacy per-path index definitions and spatial bounding boxes.
    [JsonInclude, JsonExtensionData] internal Dictionary<string, JsonElement> AdditionalProperties { get; set; }
}

/// <summary>A path to index.</summary>
public sealed class CosmosIncludedPath : CosmosIndexPath { }
/// <summary>A path to omit from indexing.</summary>
public sealed class CosmosExcludedPath : CosmosIndexPath { }
/// <summary>An indexed path declared in the full-text policy.</summary>
public sealed class CosmosFullTextIndex : CosmosIndexPath { }

/// <summary>A component of an ordered composite index.</summary>
public sealed class CosmosCompositeIndex : CosmosIndexPath
{
    /// <summary>The sort direction: ascending or descending.</summary>
    [JsonPropertyName("order")] public string Order { get; set; }
}

/// <summary>An index for spatial geometry at a path.</summary>
public sealed class CosmosSpatialIndex : CosmosIndexPath
{
    /// <summary>Geometry types, such as Point, LineString, Polygon, or MultiPolygon.</summary>
    [JsonPropertyName("types")] public IReadOnlyList<string> Types { get; set; }
}

/// <summary>A vector index and optional algorithm tuning parameters.</summary>
public sealed class CosmosVectorIndex : CosmosIndexPath
{
    /// <summary>Index algorithm: flat, quantizedFlat, or diskANN.</summary>
    [JsonPropertyName("type")] public string Type { get; set; }
    /// <summary>The quantization algorithm, if configured.</summary>
    [JsonPropertyName("quantizerType")] public string QuantizerType { get; set; }
    /// <summary>Quantization size in bytes.</summary>
    [JsonPropertyName("quantizationByteSize")] public uint? QuantizationByteSize { get; set; }
    /// <summary>Search list size used during indexing.</summary>
    [JsonPropertyName("indexingSearchListSize")] public uint? IndexingSearchListSize { get; set; }
    /// <summary>Shard key paths for the vector index.</summary>
    [JsonPropertyName("vectorIndexShardKey")] public IReadOnlyList<string> VectorIndexShardKey { get; set; }
}

/// <summary>A collection of uniqueness constraints, fixed at container creation.</summary>
public sealed class CosmosUniqueKeyPolicy
{
    /// <summary>The unique keys.</summary>
    [JsonPropertyName("uniqueKeys")] public IReadOnlyList<CosmosUniqueKey> UniqueKeys { get; set; }
}

/// <summary>Paths whose combined values must be unique within a logical partition.</summary>
public sealed class CosmosUniqueKey
{
    /// <summary>The paths composing the key.</summary>
    [JsonPropertyName("paths")] public IReadOnlyList<string> Paths { get; set; }
}

/// <summary>Conflict resolution for accounts with multiple write regions.</summary>
public sealed class CosmosConflictResolutionPolicy
{
    /// <summary>LastWriterWins or Custom.</summary>
    [JsonPropertyName("mode")] public string Mode { get; set; }
    /// <summary>The path used by LastWriterWins.</summary>
    [JsonPropertyName("conflictResolutionPath")] public string ConflictResolutionPath { get; set; } = string.Empty;
    /// <summary>The stored procedure used for Custom conflict resolution.</summary>
    [JsonPropertyName("conflictResolutionProcedure")] public string ConflictResolutionProcedure { get; set; } = string.Empty;
}

/// <summary>Vector fields and similarity functions for a container.</summary>
public sealed class CosmosVectorEmbeddingPolicy
{
    /// <summary>Vector embedding definitions.</summary>
    [JsonPropertyName("vectorEmbeddings")] public IReadOnlyList<CosmosVectorEmbedding> VectorEmbeddings { get; set; }
    [JsonInclude, JsonExtensionData] internal Dictionary<string, JsonElement> AdditionalProperties { get; set; }
}

/// <summary>A vector field and the metric used to compare its values.</summary>
public sealed class CosmosVectorEmbedding
{
    /// <summary>The vector property path.</summary>
    [JsonPropertyName("path")] public string Path { get; set; }
    /// <summary>Component type, for example float32 or int8.</summary>
    [JsonPropertyName("dataType")] public string DataType { get; set; }
    /// <summary>Number of dimensions.</summary>
    [JsonPropertyName("dimensions")] public uint Dimensions { get; set; }
    /// <summary>Similarity metric, for example cosine, euclidean, or dotproduct.</summary>
    [JsonPropertyName("distanceFunction")] public string DistanceFunction { get; set; }
    [JsonInclude, JsonExtensionData] internal Dictionary<string, JsonElement> AdditionalProperties { get; set; }
}

/// <summary>Language analysis settings for full-text fields.</summary>
public sealed class CosmosFullTextPolicy
{
    /// <summary>The default language, if set.</summary>
    [JsonPropertyName("defaultLanguage")] public string DefaultLanguage { get; set; }
    /// <summary>Paths participating in full-text search.</summary>
    [JsonPropertyName("fullTextPaths")] public IReadOnlyList<CosmosFullTextPath> FullTextPaths { get; set; }
    [JsonInclude, JsonExtensionData] internal Dictionary<string, JsonElement> AdditionalProperties { get; set; }
}

/// <summary>A full-text property path with an optional language override.</summary>
public sealed class CosmosFullTextPath
{
    /// <summary>The property path.</summary>
    [JsonPropertyName("path")] public string Path { get; set; }
    /// <summary>The language for this path.</summary>
    [JsonPropertyName("language")] public string Language { get; set; }
    [JsonInclude, JsonExtensionData] internal Dictionary<string, JsonElement> AdditionalProperties { get; set; }
}

/// <summary>Retention settings for the all-versions-and-deletes change feed.</summary>
public sealed class CosmosChangeFeedPolicy
{
    /// <summary>Retention in whole minutes; zero disables retention.</summary>
    [JsonPropertyName("retentionDuration")] public ulong RetentionDuration { get; set; }
}