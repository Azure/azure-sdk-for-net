// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Azure.Data.Cosmos.Interop;

// azurecosmosdriver.h 0.4.0: C bool is one byte; iterator callbacks are synchronous cdecl.
internal static unsafe partial class NativeDiagnosticsAbi
{
    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_header_name")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial nint HeaderName(int id);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_diagnostics_request_count")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial uint AttemptCount(nint diagnostics);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_diagnostics_total_request_charge")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial double Charge(nint diagnostics);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_diagnostics_total_elapsed_micros")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial ulong ElapsedMicros(nint diagnostics);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_diagnostics_retained_request_count")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial uint RetainedCount(nint diagnostics);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_diagnostics_is_completed")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial byte Completed(nint diagnostics);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_diagnostics_is_failure")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial byte Failed(nint diagnostics);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_diagnostics_is_compacted")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial byte Compacted(nint diagnostics);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_diagnostics_iter_regions_contacted")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial void Regions(nint diagnostics, delegate* unmanaged[Cdecl]<nint, nint, void> visitor, nint context);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_diagnostics_iter_attempts")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    internal static partial void Attempts(nint diagnostics,
        delegate* unmanaged[Cdecl]<nint, nint, nint, ushort, int, ulong, double, double, void> visitor, nint context);
}