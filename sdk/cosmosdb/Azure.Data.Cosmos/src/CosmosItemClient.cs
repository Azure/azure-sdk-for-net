// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;
using Azure.Data.Cosmos.Interop;

namespace Azure.Data.Cosmos;

public partial class CosmosContainer
{
    /// <summary>Creates an item. The supplied ID and complete partition key must match the JSON object.</summary>
    /// <remarks>A duplicate ID in the same partition is a conflict. Write content is optional.</remarks>
    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    public Task<CosmosItemResponse> CreateItemAsync<T>(string id, CosmosPartitionKey partitionKey, T item, CosmosItemOptions options = null, CancellationToken cancellationToken = default) =>
        ExecuteItemAsync(new(ItemKind.Create, id, partitionKey, options), CosmosItemJson.Object(item), cancellationToken);

    /// <summary>Creates an item using the supplied JSON metadata.</summary>
#pragma warning disable AZC0014 // The source-generated metadata overload is the Native AOT alternative.
    public Task<CosmosItemResponse> CreateItemAsync<T>(JsonTypeInfo<T> typeInfo, string id, CosmosPartitionKey partitionKey, T item, CosmosItemOptions options = null, CancellationToken cancellationToken = default) =>
#pragma warning restore AZC0014
        ExecuteItemAsync(new(ItemKind.Create, id, partitionKey, options), CosmosItemJson.Object(item, typeInfo), cancellationToken);

    /// <summary>Creates an item from its raw UTF-8 JSON object.</summary>
    public Task<CosmosItemResponse> CreateItemAsync(string id, CosmosPartitionKey partitionKey, BinaryData item, CosmosItemOptions options = null, CancellationToken cancellationToken = default) =>
        ExecuteItemAsync(new(ItemKind.Create, id, partitionKey, options), CosmosItemJson.Object(item), cancellationToken);

    /// <summary>Reads an item by its ID and complete partition key.</summary>
    public Task<CosmosItemResponse> ReadItemAsync(string id, CosmosPartitionKey partitionKey, CosmosItemOptions options = null, CancellationToken cancellationToken = default) =>
        ExecuteItemAsync(new(ItemKind.Read, id, partitionKey, options), null, cancellationToken);

    /// <summary>Creates or replaces an item. If-Match is evaluated when an item already exists.</summary>
    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    public Task<CosmosItemResponse> UpsertItemAsync<T>(string id, CosmosPartitionKey partitionKey, T item, CosmosItemOptions options = null, CancellationToken cancellationToken = default) =>
        ExecuteItemAsync(new(ItemKind.Upsert, id, partitionKey, options), CosmosItemJson.Object(item), cancellationToken);

    /// <summary>Creates or replaces an item using the supplied JSON metadata.</summary>
#pragma warning disable AZC0014 // The source-generated metadata overload is the Native AOT alternative.
    public Task<CosmosItemResponse> UpsertItemAsync<T>(JsonTypeInfo<T> typeInfo, string id, CosmosPartitionKey partitionKey, T item, CosmosItemOptions options = null, CancellationToken cancellationToken = default) =>
#pragma warning restore AZC0014
        ExecuteItemAsync(new(ItemKind.Upsert, id, partitionKey, options), CosmosItemJson.Object(item, typeInfo), cancellationToken);

    /// <summary>Creates or replaces an item from its raw UTF-8 JSON object.</summary>
    public Task<CosmosItemResponse> UpsertItemAsync(string id, CosmosPartitionKey partitionKey, BinaryData item, CosmosItemOptions options = null, CancellationToken cancellationToken = default) =>
        ExecuteItemAsync(new(ItemKind.Upsert, id, partitionKey, options), CosmosItemJson.Object(item), cancellationToken);

    /// <summary>Replaces an existing item. The ID and partition key must match the replacement.</summary>
    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    public Task<CosmosItemResponse> ReplaceItemAsync<T>(string id, CosmosPartitionKey partitionKey, T item, CosmosItemOptions options = null, CancellationToken cancellationToken = default) =>
        ExecuteItemAsync(new(ItemKind.Replace, id, partitionKey, options), CosmosItemJson.Object(item), cancellationToken);

    /// <summary>Replaces an item using the supplied JSON metadata.</summary>
#pragma warning disable AZC0014 // The source-generated metadata overload is the Native AOT alternative.
    public Task<CosmosItemResponse> ReplaceItemAsync<T>(JsonTypeInfo<T> typeInfo, string id, CosmosPartitionKey partitionKey, T item, CosmosItemOptions options = null, CancellationToken cancellationToken = default) =>
#pragma warning restore AZC0014
        ExecuteItemAsync(new(ItemKind.Replace, id, partitionKey, options), CosmosItemJson.Object(item, typeInfo), cancellationToken);

    /// <summary>Replaces an item from its raw UTF-8 JSON object.</summary>
    public Task<CosmosItemResponse> ReplaceItemAsync(string id, CosmosPartitionKey partitionKey, BinaryData item, CosmosItemOptions options = null, CancellationToken cancellationToken = default) =>
        ExecuteItemAsync(new(ItemKind.Replace, id, partitionKey, options), CosmosItemJson.Object(item), cancellationToken);

    /// <summary>Deletes an item. The response has metadata but no item content.</summary>
    public Task<CosmosItemResponse> DeleteItemAsync(string id, CosmosPartitionKey partitionKey, CosmosItemOptions options = null, CancellationToken cancellationToken = default) =>
        ExecuteItemAsync(new(ItemKind.Delete, id, partitionKey, options), null, cancellationToken);

    /// <summary>Applies an ordered, nonempty patch to one item. Cancellation does not roll back an admitted write.</summary>
    /// <remarks>Reuse a tracking ID only for retries of the same logical patch. Deduplication is bounded by capacity and retention.
    /// A failed tracked completion carries its effective UUID in <see cref="Exception.Data"/> under
    /// <c>PatchTrackingId</c>. If the wait is cancelled before delivery, only a caller-supplied UUID is available.</remarks>
    public async Task<CosmosItemResponse> PatchItemAsync(string id, CosmosPartitionKey partitionKey, IReadOnlyList<CosmosPatchOperation> operations,
        CosmosPatchItemOptions options = null, CancellationToken cancellationToken = default)
    {
        var spec = new NativeItemRequest(ItemKind.Patch, id, partitionKey, options);
        byte[] body = CosmosPatchOperation.Encode(operations);
        return await ExecuteItemAsync(spec, body, cancellationToken).ConfigureAwait(false);
    }

    private async Task<CosmosItemResponse> ExecuteItemAsync(NativeItemRequest spec, byte[] body, CancellationToken token)
    {
        var client = Database.Client;
        var handler = client.Options?.DiagnosticsHandler;
        ItemDeadline deadline = default;
        Task<CosmosItemResponse> work;
        try
        {
            // Bootstrap has no item deadline; the caller can still cancel its wait. Start the native
            // item budget only once the transport is ready and hold the lease through late completion.
            var lease = await client.AcquireLeaseAsync(token).ConfigureAwait(false);
            try
            {
                token.ThrowIfCancellationRequested();
                nint snapshot = lease.Native.CaptureItemOptions(client.Options.Operation, spec, out long timeoutMs);
                deadline = new ItemDeadline(timeoutMs);
                work = SubmitAsync(lease, snapshot, deadline);
            }
            catch { lease.Dispose(); throw; }
        }
        catch (ObjectDisposedException) { throw; } // A closed client did not admit an item operation to observe.
        catch (Exception ex) { work = Task.FromException<CosmosItemResponse>(ex); }

        return await WaitForItemAsync(work, deadline, token, spec, Database.Id, Id, handler).ConfigureAwait(false);

        async Task<CosmosItemResponse> SubmitAsync(NativeClientLease lease, nint snapshot, ItemDeadline itemDeadline)
        {
            using var owned = lease;
            var native = lease.Native;
            try
            {
                itemDeadline.CheckAdmission(token);
                var (container, failure) = await native.ResolveItemContainerAsync(Database.Id, Id).ConfigureAwait(false);
                if (failure != null) throw failure;
                try
                {
                    // A late resolution still owns a container, but must not start a write after abandonment.
                    itemDeadline.CheckAdmission(token);
                    if (spec.Kind == ItemKind.Patch)
                        return await native.SubmitPatchAsync(container, spec, body, snapshot).ConfigureAwait(false);

                    var result = await native.SubmitSnapshotItemAsync(container, spec, body, snapshot).ConfigureAwait(false);
                    return new CosmosItemResponse(new CosmosResponse(result), spec.Kind != ItemKind.Delete);
                }
                finally { NativeMethods.ContainerRefFree(container); }
            }
            finally { NativeMethods.OperationOptionsSnapshotFree(snapshot); }
        }
    }

    internal static async Task<CosmosItemResponse> WaitForItemAsync(Task<CosmosItemResponse> work, ItemDeadline deadline,
        CancellationToken token, NativeItemRequest spec, string database, string container, Action<CosmosOperationDiagnostic> handler)
    {
        CosmosItemResponse response = null;
        Exception error = null;
        try
        {
            return response = await deadline.WaitAsync(work, token).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            error = ex;
            if ((ex is OperationCanceledException or TimeoutException) && spec.Options is CosmosPatchItemOptions { TrackingId: Guid requested } &&
                !ex.Data.Contains(nameof(CosmosItemResponse.PatchTrackingId)))
                ex.Data[nameof(CosmosItemResponse.PatchTrackingId)] = requested;
            throw;
        }
        finally
        {
            if (work.IsCompleted) AfterRelease(work);
            else _ = work.ContinueWith(AfterRelease, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);
        }

        void AfterRelease(Task<CosmosItemResponse> finished)
        {
            // Observe a late fault, but report exactly what the caller saw, not a late success/error.
            _ = finished.Exception;
            if (handler == null) return;
            try
            {
                var diagnostics = response?.DiagnosticsSnapshot ?? (error?.Data[nameof(CosmosResponse)] as CosmosResponse)?.DiagnosticsSnapshot;
                handler(new CosmosOperationDiagnostic(spec.Kind + "Item", database, container, diagnostics, error));
            }
            catch (Exception) { } // An observer cannot turn a committed write into a retryable failure.
        }
    }

    private Task<T> ExecuteInItemContainerAsync<T>(Func<NativeCosmosClient, nint, Task<T>> submit, CancellationToken token) =>
        Database.Client.ExecuteAsync(async native =>
        {
            token.ThrowIfCancellationRequested();
            // Resolve once through the driver's cache, as feeds do. A container deleted and
            // recreated with the same name must not keep routing new calls to the old RID.
            nint container = await native.ResolveFeedContainerAsync(Database.Id, Id).ConfigureAwait(false);
            try
            {
                token.ThrowIfCancellationRequested();
                return await submit(native, container).ConfigureAwait(false);
            }
            finally { NativeMethods.ContainerRefFree(container); }
        }, token);
}

// One monotonic budget for resolution and submission. A CancellationToken has no inspectable deadline;
// it can shorten the wait but cannot replace the timeout Rust resolved from its three option layers.
internal readonly struct ItemDeadline(long milliseconds)
{
    private readonly long _start = Stopwatch.GetTimestamp();
    private long Remaining => milliseconds <= 0 ? -1 : Math.Max(0, milliseconds - Stopwatch.GetElapsedTime(_start).Ticks / TimeSpan.TicksPerMillisecond);

    internal void CheckAdmission(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (Remaining == 0) throw new TimeoutException("The item operation deadline expired.");
    }

    internal async Task<CosmosItemResponse> WaitAsync(Task<CosmosItemResponse> work, CancellationToken token)
    {
        const long maxTimerMs = uint.MaxValue - 1L;
        while (!work.IsCompleted)
        {
            long remaining = Remaining;
            try
            {
                if (remaining < 0) return await work.WaitAsync(token).ConfigureAwait(false);
                return await work.WaitAsync(TimeSpan.FromMilliseconds(Math.Min(remaining, maxTimerMs)), token).ConfigureAwait(false);
            }
            catch (Exception ex) when (work.IsCompleted && (ex is OperationCanceledException or TimeoutException))
            {
                break; // Prefer a delivered outcome, including an error with native status/diagnostics.
            }
            catch (TimeoutException) when (remaining > maxTimerMs) { } // More than one managed timer interval.
        }
        return await work.ConfigureAwait(false);
    }
}