// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;
using Azure.Data.Cosmos.Interop;

namespace Azure.Data.Cosmos;

/// <summary>Request-wide options for a transactional batch.</summary>
public sealed class CosmosTransactionalBatchOptions
{
    /// <summary>Common options; explicitly enable write content if read or write bodies are required.</summary>
    public CosmosOperationOptions Operation { get; init; }
    /// <summary>Optional opaque session token for the batch itself.</summary>
    public string SessionToken { get; init; }
}

/// <summary>An ordered transaction on one complete logical partition. Construct with <see cref="CosmosContainer.CreateTransactionalBatch"/>.</summary>
/// <remarks>Each append snapshots its JSON. An invalid append invalidates this builder so a partial transaction cannot be submitted by mistake.
/// Do not modify the builder concurrently. Executing it again starts a new transaction, not a replay.
/// Transactional PATCH is not supported.</remarks>
public sealed class CosmosTransactionalBatch
{
    internal const int MaxOperations = 100;
    internal const int MaxBytes = 2 * 1024 * 1024;
    private readonly CosmosContainer _container;
    private readonly List<byte[]> _operations = new();
    private int _length = 2; // JSON array delimiters.
    private Exception _error;

    internal CosmosTransactionalBatch(CosmosContainer container, CosmosPartitionKey key)
    {
        CosmosPartitionKey.RequireValue(key);
        (_container, PartitionKey) = (container, key);
    }

    /// <summary>The full key shared by every operation.</summary>
    public CosmosPartitionKey PartitionKey { get; }

    /// <summary>Appends a creation. The item's ID and partition key come from its JSON object.</summary>
    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    public CosmosTransactionalBatch CreateItem<T>(T item) => Append("Create", null, () => CosmosItemJson.Object(item), null, null);
    /// <summary>Appends a creation using the supplied JSON metadata.</summary>
#pragma warning disable AZC0014 // The source-generated metadata overload is the Native AOT alternative.
    public CosmosTransactionalBatch CreateItem<T>(T item, JsonTypeInfo<T> typeInfo) => Append("Create", null, () => CosmosItemJson.Object(item, typeInfo), null, null);
#pragma warning restore AZC0014
    /// <summary>Appends a creation from a raw UTF-8 JSON object.</summary>
    public CosmosTransactionalBatch CreateItem(BinaryData item) => Append("Create", null, () => CosmosItemJson.Object(item), null, null);
    /// <summary>Appends a read, optionally conditional. A conditional read is not a guard for accompanying writes.</summary>
    public CosmosTransactionalBatch ReadItem(string id, string ifMatchETag = null, string ifNoneMatchETag = null) =>
        Append("Read", id, null, ifMatchETag, ifNoneMatchETag);
    /// <summary>Appends an upsert. For creation-only semantics use <see cref="CreateItem{T}(T)"/> instead.</summary>
    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    public CosmosTransactionalBatch UpsertItem<T>(T item, string ifMatchETag = null, string ifNoneMatchETag = null) =>
        Append("Upsert", null, () => CosmosItemJson.Object(item), ifMatchETag, ifNoneMatchETag);
    /// <summary>Appends an upsert using the supplied JSON metadata.</summary>
#pragma warning disable AZC0014 // The source-generated metadata overload is the Native AOT alternative.
    public CosmosTransactionalBatch UpsertItem<T>(JsonTypeInfo<T> typeInfo, T item, string ifMatchETag = null, string ifNoneMatchETag = null) =>
#pragma warning restore AZC0014
        Append("Upsert", null, () => CosmosItemJson.Object(item, typeInfo), ifMatchETag, ifNoneMatchETag);
    /// <summary>Appends an upsert from a raw UTF-8 JSON object.</summary>
    public CosmosTransactionalBatch UpsertItem(BinaryData item, string ifMatchETag = null, string ifNoneMatchETag = null) =>
        Append("Upsert", null, () => CosmosItemJson.Object(item), ifMatchETag, ifNoneMatchETag);
    /// <summary>Appends a replacement, optionally conditional on the current ETag.</summary>
    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    public CosmosTransactionalBatch ReplaceItem<T>(string id, T item, string ifMatchETag = null) =>
        Append("Replace", id, () => CosmosItemJson.Object(item), ifMatchETag, null);
    /// <summary>Appends a replacement using the supplied JSON metadata.</summary>
#pragma warning disable AZC0014 // The source-generated metadata overload is the Native AOT alternative.
    public CosmosTransactionalBatch ReplaceItem<T>(JsonTypeInfo<T> typeInfo, string id, T item, string ifMatchETag = null) =>
#pragma warning restore AZC0014
        Append("Replace", id, () => CosmosItemJson.Object(item, typeInfo), ifMatchETag, null);
    /// <summary>Appends a replacement from a raw UTF-8 JSON object.</summary>
    public CosmosTransactionalBatch ReplaceItem(string id, BinaryData item, string ifMatchETag = null) =>
        Append("Replace", id, () => CosmosItemJson.Object(item), ifMatchETag, null);
    /// <summary>Appends a deletion, optionally conditional on the current ETag.</summary>
    public CosmosTransactionalBatch DeleteItem(string id, string ifMatchETag = null) => Append("Delete", id, null, ifMatchETag, null);

    private CosmosTransactionalBatch Append(string kind, string id, Func<byte[]> body, string match, string noneMatch)
    {
        EnsureValid();
        try
        {
            if (_operations.Count == MaxOperations) throw new InvalidOperationException("A batch cannot exceed 100 operations.");
            if (kind is "Read" or "Replace" or "Delete") CosmosItemJson.ValidateText(id, nameof(id), true);
            CosmosItemOptions.ValidateConditions(match, noneMatch);
            byte[] operation = CosmosItemJson.Encode(json =>
            {
                json.WriteStartObject();
                json.WriteString("operationType", kind);
                if (id != null) json.WriteString("id", id);
                if (body != null)
                {
                    json.WritePropertyName("resourceBody");
                    json.WriteRawValue(body(), skipInputValidation: true);
                }
                if (match != null) json.WriteString("ifMatch", match);
                if (noneMatch != null) json.WriteString("ifNoneMatch", noneMatch);
                json.WriteEndObject();
            });
            int length = checked(_length + operation.Length + (_operations.Count != 0 ? 1 : 0));
            if (length > MaxBytes) throw new ArgumentException("The encoded batch exceeds 2 MiB.");
            _operations.Add(operation);
            _length = length;
            return this;
        }
        catch (Exception ex)
        {
            _error = ex;
            throw;
        }
    }

    private void EnsureValid()
    {
        if (_error != null) throw new InvalidOperationException("An earlier append failed. Start a new batch.", _error);
    }

    internal (byte[] Body, int Count) Snapshot()
    {
        EnsureValid();
        if (_operations.Count == 0) throw new InvalidOperationException("An empty batch cannot be executed.");
        byte[] body = new byte[_length];
        body[0] = (byte)'[';
        int offset = 1;
        for (int i = 0; i < _operations.Count; i++)
        {
            if (i != 0) body[offset++] = (byte)',';
            _operations[i].CopyTo(body, offset);
            offset += _operations[i].Length;
        }
        body[offset] = (byte)']';
        return (body, _operations.Count);
    }

    /// <summary>Submits all operations as one transaction after validating the partition key against container metadata.</summary>
    /// <remarks>Neither an outer 207 nor a per-operation 304 is a commit verdict. Cancelling the wait does not cancel an admitted transaction.</remarks>
    public Task<CosmosTransactionalBatchResponse> ExecuteAsync(CosmosTransactionalBatchOptions options = null, CancellationToken cancellationToken = default) =>
        _container.ExecuteTransactionalBatchAsync(this, options, cancellationToken);

    internal void RequireContainer(CosmosContainer container)
    {
        if (!ReferenceEquals(container, _container)) throw new ArgumentException("The batch belongs to another container.", nameof(container));
    }
}

public partial class CosmosContainer
{
    /// <summary>Creates a builder for a single logical partition. No request is made until execution.</summary>
    public CosmosTransactionalBatch CreateTransactionalBatch(CosmosPartitionKey partitionKey) => new(this, partitionKey);

    /// <summary>Executes a 1–100 operation batch. Setup RUs are included in the total; inspect results in submitted order.</summary>
    /// <remarks>No transaction is submitted if the key is a prefix. A cancellation or decoding failure after submission does not prove rollback.
    /// Errors observed after metadata validation begins carry the setup response and known total charge in
    /// <see cref="Exception.Data"/> under <c>SetupResponse</c> and <c>RequestCharge</c>.</remarks>
    public Task<CosmosTransactionalBatchResponse> ExecuteTransactionalBatchAsync(CosmosTransactionalBatch batch,
        CosmosTransactionalBatchOptions options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(batch);
        batch.RequireContainer(this);
        var (body, count) = batch.Snapshot();
        var spec = new NativeItemRequest(ItemKind.Batch, null, batch.PartitionKey, new CosmosItemOptions { Operation = options?.Operation, SessionToken = options?.SessionToken });
        return ExecuteInItemContainerAsync(async (native, container) =>
        {
            var setup = new CosmosResponse(await native.ReadBatchDefinitionAsync(container, spec.Options.Operation).ConfigureAwait(false));
            return await SubmitValidatedBatchAsync(setup, spec.PartitionKey, count,
                () => native.SubmitItemAsync(container, spec, body), cancellationToken).ConfigureAwait(false);
        }, cancellationToken);
    }

    internal static async Task<CosmosTransactionalBatchResponse> SubmitValidatedBatchAsync(CosmosResponse setup, CosmosPartitionKey key, int count,
        Func<Task<NativeResponse>> submit, CancellationToken token)
    {
        try
        {
            token.ThrowIfCancellationRequested();
            ValidateBatchKey(setup.Content, key);
            token.ThrowIfCancellationRequested(); // Do not admit a transaction if the wait ended during setup.
            var result = new CosmosResponse(await submit().ConfigureAwait(false));
            return new CosmosTransactionalBatchResponse(result, setup, count);
        }
        catch (Exception ex)
        {
            ex.Data[nameof(CosmosTransactionalBatchResponse.SetupResponse)] = setup;
            double batchCharge = ex.Data[nameof(CosmosResponse)] is CosmosResponse raw ? raw.RequestCharge :
                (ex.Data[nameof(CosmosFeedMetadata)] as CosmosFeedMetadata)?.RequestCharge ?? 0;
            ex.Data[nameof(CosmosTransactionalBatchResponse.RequestCharge)] = setup.RequestCharge + batchCharge;
            throw;
        }
    }

    internal static void ValidateBatchKey(BinaryData definition, CosmosPartitionKey partitionKey)
    {
        if (definition == null || definition.ToMemory().IsEmpty) throw new FormatException("Missing container partition key definition.");
        int expected = NativeFeedScope.PathCount(definition);
        if (expected != partitionKey.Count) throw new ArgumentException($"Batch requires {expected} partition key components; received {partitionKey.Count}.", nameof(partitionKey));
    }
}