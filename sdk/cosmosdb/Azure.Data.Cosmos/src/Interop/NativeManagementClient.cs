// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Azure.Data.Cosmos.Interop;

// Singleton operation discriminants in the Go 0.4.0 header. Management queries use FeedKind.
internal enum ManagementKind
{
    CreateDatabase = 1, ReadOffer = 5, ReplaceOffer = 6, ReadDatabase = 7, DeleteDatabase = 8,
    CreateContainer = 9, ReadContainer = 12, ReplaceContainer = 13, DeleteContainer = 14,
}

internal sealed record NativeManagementRequest(ManagementKind Kind, string DatabaseId = null, string ContainerId = null, byte[] Body = null,
    CosmosOperationOptions Operation = null, CosmosThroughputProperties Throughput = null, string OfferId = null, string IfMatchETag = null)
{
    internal bool ContainerScoped => Kind is ManagementKind.ReadContainer or ManagementKind.ReplaceContainer or ManagementKind.DeleteContainer;
    internal bool DatabaseScoped => Kind is ManagementKind.ReadDatabase or ManagementKind.DeleteDatabase or ManagementKind.CreateContainer;
    internal bool ForceContent => Kind is ManagementKind.CreateDatabase or ManagementKind.CreateContainer or ManagementKind.ReplaceContainer or ManagementKind.ReplaceOffer;

    internal void Validate()
    {
        Operation?.Validate();
        if (Throughput != null)
        {
            if (Kind is not (ManagementKind.CreateDatabase or ManagementKind.CreateContainer)) throw new ArgumentException("Typed throughput is only valid on create.");
            Throughput.Validate();
            var headers = Operation?.CustomHeaders; // CosmosOperationOptions snapshots these case-insensitively.
            if (headers != null && (headers.ContainsKey("x-ms-offer-throughput") || headers.ContainsKey("x-ms-cosmos-offer-autopilot-settings")))
                throw new ArgumentException("Explicit throughput headers conflict with typed throughput.", nameof(Throughput));
        }
        if (Kind is ManagementKind.ReadOffer or ManagementKind.ReplaceOffer) CosmosItemJson.ValidateText(OfferId, nameof(OfferId), true);
        CosmosItemOptions.ValidateConditions(IfMatchETag, null);
    }

    internal unsafe NativeMethods.OperationRequest Build(NativeArena arena, nint account, nint database, nint container)
    {
        var r = new NativeMethods.OperationRequest { Kind = (int)Kind, MaxItemCount = -1 };
        if (ContainerScoped) r.Container = container;
        else if (DatabaseScoped) r.Database = database;
        else r.Account = account;
        if (Body != null)
        {
            r.Body = (nint)arena.Bytes(Body);
            r.BodyLength = (nuint)Body.Length;
        }
        if (OfferId != null) r.ResourceLink = arena.String(OfferId);
        if (IfMatchETag != null)
        {
            r.PreconditionKind = 1; // IfMatch
            r.PreconditionETag = arena.String(IfMatchETag);
        }
        arena.SetOptions(ref r, Operation);
        if (ForceContent)
        {
            if (r.Options == 0)
            {
                r.Options = (nint)arena.Alloc(sizeof(NativeMethods.OperationOptions));
                *(NativeMethods.OperationOptions*)r.Options = NativeMethods.OperationOptionsDefault();
            }
            ((NativeMethods.OperationOptions*)r.Options)->ContentResponseOnWrite = 2; // Enabled; leave other settings intact.
        }
        return r;
    }
}

internal static partial class NativeManagementAbi
{
    // cosmos_throughput_options_t: zero inactive payloads and distinguish an absent policy from 0%.
    [StructLayout(LayoutKind.Sequential)]
    internal struct ThroughputOptions
    {
        internal uint Size, Version, Kind;
        internal ulong Manual, Maximum;
        internal byte HasAutoUpgradePolicy, HasThroughputPolicy;
        internal uint IncrementPercent;

        internal static unsafe ThroughputOptions From(CosmosThroughputProperties properties)
        {
            properties.Validate();
            uint? increment = properties.Autoscale?.IncrementPercent;
            return new ThroughputOptions
            {
                Size = (uint)sizeof(ThroughputOptions), Version = 1, Kind = properties.Autoscale == null ? 1u : 2u,
                Manual = properties.ManualThroughput.GetValueOrDefault(), Maximum = properties.Autoscale?.MaxThroughput ?? 0,
                HasAutoUpgradePolicy = (byte)(increment.HasValue ? 1 : 0), HasThroughputPolicy = (byte)(increment.HasValue ? 1 : 0),
                IncrementPercent = increment.GetValueOrDefault(),
            };
        }
    }

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_submit_singleton_operation_with_throughput_submit")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial nint Submit(nint driver, ref NativeMethods.OperationRequest request, in ThroughputOptions throughput, nint queue, nint cookie, out int status);
}

internal sealed partial class NativeCosmosClient
{
    internal async Task<NativeResponse> SubmitManagementAsync(NativeManagementRequest spec, CancellationToken token)
    {
        // Resolve by name per operation. A managed container handle cached before delete/recreate can designate the old RID.
        nint container = spec.ContainerScoped ? await ResolveFeedContainerAsync(spec.DatabaseId, spec.ContainerId).ConfigureAwait(false) : 0;
        try
        {
            token.ThrowIfCancellationRequested();
            Task<NativeResponse> submitted;
            using (var arena = new NativeArena())
            {
                var request = spec.Build(arena, _account, spec.DatabaseScoped ? GetDatabase(spec.DatabaseId) : 0, container);
                submitted = spec.Throughput == null ? SubmitCore(ref request) : SubmitManagementCreate(ref request, NativeManagementAbi.ThroughputOptions.From(spec.Throughput));
            } // Both entry points copy all borrowed request data before returning.
            return await submitted.ConfigureAwait(false);
        }
        finally { if (container != 0) NativeMethods.ContainerRefFree(container); }
    }

    private Task<NativeResponse> SubmitManagementCreate(ref NativeMethods.OperationRequest request, NativeManagementAbi.ThroughputOptions throughput)
    {
        // Use the ordinary singleton completion queue and decoder. Only the admission ABI differs.
        var operation = new NativeAsyncOperation();
        nint cookie = operation.AllocateUserData();
        nint handle;
        try
        {
            handle = NativeManagementAbi.Submit(_driver, ref request, in throughput, _queue.Handle, cookie, out int status);
            if (handle == 0) throw new NativeOperationException("Creating a resource with throughput", status, NativeMethods.HttpStatusOf(status), null);
        }
        catch
        {
            GCHandle.FromIntPtr(cookie).Free(); // No completion will be posted for a failed admission.
            throw;
        }
        NativeMethods.OperationHandleFree(handle); // Releases the caller's reference, not the admitted operation.
        return operation.Completion.Task;
    }
}