// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using View = Azure.Data.Cosmos.Interop.NativeMethods.StringView;

namespace Azure.Data.Cosmos.Interop;

// azurecosmosdriver 0.4.0, Go pin 671be5bf. No managed references or platform-sized C longs.
internal static unsafe partial class NativeFeedAbi
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct CursorRequest
    {
        internal uint Size, Version;
        internal NativeMethods.OperationRequest Operation;
        internal uint ChangeMode, StartFrom;
        internal View StartTime;
        private fixed uint _reserved[4];
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct CursorCompletion
    {
        internal uint Size, Version;
        internal NativeMethods.Completion Common;
        internal uint Result, BodyKind;
        internal nint Items;
        internal nuint ItemCount;
        internal View Checkpoint;
        internal nint Cursor, Backing;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct Range { internal View Min, Max; }
    [StructLayout(LayoutKind.Sequential)]
    internal struct RangeList { internal nint Ranges; internal nuint Count; }
    [StructLayout(LayoutKind.Sequential)]
    internal struct OwnedRange { internal Range Range; internal View Storage; }
    [StructLayout(LayoutKind.Sequential)]
    internal struct Identity { internal nint Components; internal nuint Count; internal View Id; }
    [StructLayout(LayoutKind.Sequential)]
    internal struct Parameter { internal View Name, Value; }
    [StructLayout(LayoutKind.Sequential)]
    internal struct ReadManyRequest
    {
        internal uint Size, Version;
        internal NativeMethods.OperationRequest Operation;
        internal uint Selection;
        internal nint Identities;
        internal nuint IdentityCount;
        internal View Filter;
        internal nint Parameters;
        internal nuint ParameterCount;
        private fixed uint _reserved[4];
    }

    [StructLayout(LayoutKind.Explicit)]
    internal struct Payload
    {
        [FieldOffset(0)] internal nint Text;
        [FieldOffset(0)] internal long Signed;
        [FieldOffset(0)] internal ulong Unsigned;
        [FieldOffset(0)] internal double Float;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct Value { internal byte Kind; internal Payload Payload; }
    [StructLayout(LayoutKind.Sequential)]
    internal struct Header { internal int Id; internal Value Value; }

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_cursor_queue_create")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial nint CreateQueue(nint runtime, uint capacity);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_cursor_request_init")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void InitCursor(out CursorRequest request);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_read_many_request_init")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void InitReadMany(out ReadManyRequest request);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_cursor_open_submit")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial nint Open(nint driver, ref CursorRequest request, nint queue, nint cookie, out int status);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_read_many_open_submit")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial nint OpenReadMany(nint driver, ref ReadManyRequest request, nint queue, nint cookie, out int status);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_cursor_next_submit")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial nint Next(nint cursor, nint cookie, out int status);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_cursor_checkpoint_submit")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial nint Checkpoint(nint cursor, nint cookie, out int status);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_cursor_queue_wait")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial int Wait(nint queue, out nint completion, nuint max, uint timeout, out nuint count);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_cursor_completion_take_cursor")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial nint TakeCursor(nint completion);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_cursor_completion_free")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void FreeCompletion(nint completion);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_cursor_free")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void FreeCursor(nint cursor);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_driver_resolve_container_submit")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial nint Resolve(nint driver, View database, View container, nint queue, nint cookie, out int status);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_completion_take_container")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial nint TakeContainer(nint completion);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_container_read_feed_ranges_submit")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial nint Discover(nint driver, nint container, byte refresh, nint queue, nint cookie, out int status);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_completion_feed_ranges")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial nint Ranges(nint completion);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_partition_key_create")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial int CreateKey(nint components, nuint length, out nint key);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_partition_key_free")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void FreeKey(nint key);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_feed_range_for_partition_key")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial int RangeForKey(nint container, nint key, out OwnedRange range);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_bytes_free")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void FreeBytes(View bytes);
}