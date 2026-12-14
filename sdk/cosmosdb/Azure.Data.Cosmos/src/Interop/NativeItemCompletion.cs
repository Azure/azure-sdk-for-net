// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Azure.Data.Cosmos.Interop;

internal static unsafe partial class NativeItemCompletion
{
    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_completion_patch_tracking_id")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static partial nint GetTrackingId(in NativeMethods.Completion completion);

    internal static Guid? TrackingId(in NativeMethods.Completion completion) =>
        Guid.TryParse(Marshal.PtrToStringUTF8(GetTrackingId(in completion)), out Guid id) ? id : null;

    internal static string HeaderName(int id) => Marshal.PtrToStringUTF8(NativeDiagnosticsAbi.HeaderName(id));

    // Capture once, before container resolution. Rust resolves runtime/environment, client and
    // request layers; its returned duration includes the native minimum clamp. The exact same
    // snapshot must reach the singleton submit (including a PATCH-specific strategy override).
    internal static nint Capture(nint runtime, CosmosOperationOptions client, NativeItemRequest spec, out long timeoutMs)
    {
        using var arena = new NativeArena();
        NativeMethods.OperationRequest defaults = default, request = default;
        arena.SetOptions(ref defaults, client);
        spec.SetOperationOptions(arena, ref request);
        return Snapshot(runtime, defaults.Options, request.Options, out timeoutMs);
    }

    private static nint Snapshot(nint runtime, nint client, nint request, out long timeoutMs)
    {
        int status = NativeMethods.OperationOptionsSnapshotCreate(runtime, client, request, out nint snapshot, out timeoutMs);
        NativeFeedDecoder.ThrowStatus(status, "capturing item operation options");
        return snapshot != 0 ? snapshot : throw new InvalidOperationException("Missing native options snapshot.");
    }

    internal static (nint Container, Exception Failure) Resolve(nint record, CosmosDiagnosticsVerbosity verbosity)
    {
        ref var slot = ref *(NativeMethods.Completion*)record;
        if (slot.Outcome != NativeMethods.CompletionOutcomeOk)
        {
            // Return cancellation as data: the setup queue otherwise replaces it with a bare cancelled task.
            var raw = new CosmosResponse(NativeResponse.Copy(slot, null, HeaderName, verbosity));
            return (0, NativeOperationException.Failure("Resolving item container", raw, slot.Outcome == NativeMethods.CompletionOutcomeCancelled));
        }
        nint owned = NativeFeedAbi.TakeContainer(record);
        return owned != 0 ? (owned, null) : throw new FormatException("Missing resolved container handle.");
    }

    internal static PatchDelivery Patch(nint record, CosmosDiagnosticsVerbosity verbosity)
    {
        ref var slot = ref *(NativeMethods.Completion*)record;
        return Copy(slot, TrackingId(in slot), HeaderName, verbosity);
    }

    internal static PatchDelivery Copy(in NativeMethods.Completion c, Guid? trackingId, Func<int, string> headerName,
        CosmosDiagnosticsVerbosity verbosity = default, Func<nint, int, int, CosmosDiagnosticsVerbosity, CosmosDiagnostics> copyDiagnostics = null)
    {
        var raw = new CosmosResponse(NativeResponse.Copy(c, trackingId, headerName, verbosity, copyDiagnostics));
        var response = new CosmosItemResponse(raw, true);
        if (c.Outcome == NativeMethods.CompletionOutcomeOk) return new(response, null);

        Exception failure = NativeOperationException.Failure("PATCH", raw, c.Outcome == NativeMethods.CompletionOutcomeCancelled, patch: true);
        failure.Data[nameof(CosmosItemResponse)] = response;
        return new(response, failure);
    }
}

// Settle outside the drainer: a cancelled TaskCompletionSource would discard the native cancellation metadata.
internal readonly record struct PatchDelivery(CosmosItemResponse Response, Exception Failure)
{
    internal static async Task<CosmosItemResponse> ReceiveAsync(Task<PatchDelivery> delivery)
    {
        var result = await delivery.ConfigureAwait(false);
        if (result.Failure != null) throw result.Failure;
        return result.Response;
    }
}

internal sealed partial class NativeCosmosClient
{
    internal nint CaptureItemOptions(CosmosOperationOptions client, NativeItemRequest spec, out long timeoutMs) =>
        NativeItemCompletion.Capture(_runtime, client, spec, out timeoutMs);

    internal Task<NativeResponse> SubmitSnapshotItemAsync(nint container, NativeItemRequest spec, byte[] body, nint snapshot)
    {
        using var arena = new NativeArena();
        var request = spec.Build(arena, container, body, snapshot);
        return SubmitCore(ref request);
    }
}