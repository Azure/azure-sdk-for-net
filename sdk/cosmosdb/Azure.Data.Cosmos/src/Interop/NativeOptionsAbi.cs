// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Azure.Data.Cosmos.Interop;

internal static partial class NativeMethods
{
    // cosmos_runtime_options_t and cosmos_header_kv_t, azurecosmosdriver 0.4.0 (Go pin 671be5bf).
    [StructLayout(LayoutKind.Sequential)]
    internal struct RuntimeOptions
    {
        internal byte WorkloadId;
        internal StringView CorrelationId;
        internal StringView UserAgentSuffix;
        internal StringView WrappingSdkIdentifier;
        internal ulong CpuRefreshIntervalMilliseconds;
        internal IntPtr OperationOptions;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct OptionHeader
    {
        internal StringView Name;
        internal StringView Value;
    }

    [LibraryImport(LibraryName, EntryPoint = "cosmos_runtime_options_default")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial RuntimeOptions RuntimeOptionsDefault();

    [LibraryImport(LibraryName, EntryPoint = "cosmos_operation_options_snapshot_create")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial int OperationOptionsSnapshotCreate(IntPtr runtime, IntPtr clientOptions, IntPtr requestOptions,
        out IntPtr snapshot, out long timeoutMilliseconds);

    [LibraryImport(LibraryName, EntryPoint = "cosmos_operation_options_snapshot_free")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void OperationOptionsSnapshotFree(IntPtr snapshot);
}