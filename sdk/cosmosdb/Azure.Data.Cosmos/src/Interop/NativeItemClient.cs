// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading.Tasks;

namespace Azure.Data.Cosmos.Interop;

internal enum ItemKind { Batch = 18, Create = 19, Read = 20, Upsert = 21, Replace = 22, Delete = 23, Patch = 24 }

internal sealed class NativeItemRequest
{
    internal NativeItemRequest(ItemKind kind, string id, CosmosPartitionKey partitionKey, CosmosItemOptions options)
    {
        if (!Enum.IsDefined(kind)) throw new ArgumentOutOfRangeException(nameof(kind));
        CosmosPartitionKey.RequireValue(partitionKey);
        if (kind == ItemKind.Batch)
        {
            if (id != null) throw new ArgumentException("A batch addresses a partition, not a single item.", nameof(id));
        }
        else
        {
            CosmosItemJson.ValidateText(id, nameof(id), true);
        }
        options?.Validate();
        if ((kind is ItemKind.Create or ItemKind.Batch) && (options?.IfMatchETag != null || options?.IfNoneMatchETag != null))
            throw new ArgumentException("This operation does not accept a request-level ETag condition.", nameof(options));
        if (kind == ItemKind.Patch && options?.IfNoneMatchETag != null)
            throw new ArgumentException("PATCH does not support If-None-Match.", nameof(options.IfNoneMatchETag));
        if (options is CosmosPatchItemOptions patch)
        {
            if (kind != ItemKind.Patch) throw new ArgumentException("Patch options require a patch operation.", nameof(options));
            patch.ValidatePatch();
        }
        (Kind, Id, PartitionKey, Options) = (kind, id, partitionKey, options);
    }

    internal ItemKind Kind { get; }
    internal string Id { get; }
    internal CosmosPartitionKey PartitionKey { get; }
    internal CosmosItemOptions Options { get; }

    internal NativeMethods.OperationRequest Build(NativeArena arena, nint container, byte[] body) => Build(arena, container, body, 0);

    internal unsafe NativeMethods.OperationRequest Build(NativeArena arena, nint container, byte[] body, nint snapshot)
    {
        bool needsBody = Kind is ItemKind.Create or ItemKind.Upsert or ItemKind.Replace or ItemKind.Patch or ItemKind.Batch;
        if (needsBody ? body == null || body.Length == 0 : body != null)
            throw new ArgumentException(needsBody ? "A nonempty body is required." : "This operation has no body.", nameof(body));

        NativeMethods.OperationRequest request = new() { Kind = (int)Kind, Container = container, MaxItemCount = -1, OptionsSnapshot = snapshot };
        if (snapshot == 0) SetOperationOptions(arena, ref request);
        arena.SetPartitionKey(ref request, PartitionKey);
        if (Id != null) request.ItemId = arena.String(Id);
        if (body != null)
        {
            request.Body = (nint)arena.Bytes(body);
            request.BodyLength = (nuint)body.Length;
        }
        if (!string.IsNullOrEmpty(Options?.SessionToken)) request.SessionToken = arena.String(Options.SessionToken);
        if ((Options?.IfMatchETag ?? Options?.IfNoneMatchETag) is string etag)
        {
            request.PreconditionKind = Options.IfMatchETag != null ? 1 : 2;
            request.PreconditionETag = arena.String(etag);
        }
        if (Options is CosmosPatchItemOptions patch)
        {
            request.PatchMaxAttempts = (byte)(patch.MaxAttempts ?? 0);
            request.PatchTrackingCapacity = (ushort)(patch.TrackingCapacity ?? 0);
            request.PatchTrackingRetentionSeconds = patch.RetentionSeconds;
            if (patch.TrackingId is Guid uuid) request.PatchTrackingId = arena.String(uuid.ToString("D"));
        }
        return request;
    }

    internal unsafe void SetOperationOptions(NativeArena arena, ref NativeMethods.OperationRequest request)
    {
        arena.SetOptions(ref request, Options?.Operation);
        if (Options is CosmosPatchItemOptions { Strategy: not CosmosPatchStrategy.Unset } patch)
        {
            if (request.Options == 0)
            {
                request.Options = (nint)arena.Alloc(sizeof(NativeMethods.OperationOptions));
                *(NativeMethods.OperationOptions*)request.Options = NativeMethods.OperationOptionsDefault();
            }
            ((NativeMethods.OperationOptions*)request.Options)->PatchStrategy = (int)patch.Strategy;
        }
    }
}

internal sealed unsafe partial class NativeCosmosClient
{
    internal Task<NativeResponse> SubmitItemAsync(nint container, NativeItemRequest spec, byte[] body)
    {
        using var arena = new NativeArena();
        var request = spec.Build(arena, container, body);
        return SubmitCore(ref request); // Input views are copied before native submit returns.
    }

    internal Task<(nint Container, Exception Failure)> ResolveItemContainerAsync(string database, string container)
    {
        using var arena = new NativeArena();
        var db = arena.String(database);
        var id = arena.String(container);
        return FeedQueue(false).Submit((nint q, nint cookie, out int status) => NativeFeedAbi.Resolve(_driver, db, id, q, cookie, out status),
            record => NativeItemCompletion.Resolve(record, _queue.Verbosity));
    }

    internal Task<CosmosItemResponse> SubmitPatchAsync(nint container, NativeItemRequest spec, byte[] body, nint snapshot)
    {
        using var arena = new NativeArena();
        var request = spec.Build(arena, container, body, snapshot);
        // The tracking UUID is NOT a header. Translate this singleton on the existing standard-format
        // setup queue, whose callback runs while the completion (and its opaque backing) is alive.
        return PatchDelivery.ReceiveAsync(FeedQueue(false).Submit((nint queue, nint cookie, out int status) =>
            NativeMethods.SubmitSingletonOperation(_driver, ref request, queue, cookie, out status), record => NativeItemCompletion.Patch(record, _queue.Verbosity)));
    }

    internal Task<NativeResponse> ReadBatchDefinitionAsync(nint container, CosmosOperationOptions options)
    {
        using var arena = new NativeArena();
        // READ_CONTAINER, not an item read: no item ID, session override, or partition key.
        NativeMethods.OperationRequest request = new() { Kind = 12, Container = container, MaxItemCount = -1 };
        arena.SetOptions(ref request, options);
        return SubmitCore(ref request);
    }
}