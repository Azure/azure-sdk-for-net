// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Azure.Data.Cosmos.Interop
{
    /// <summary>
    /// P/Invoke surface for <c>azurecosmosdriver</c>, bound to <c>include/azurecosmosdriver.h</c>
    /// of <c>azure_data_cosmos_driver_native@0.4.0</c>.
    /// </summary>
    internal static partial class NativeMethods
    {
        internal const string LibraryName = "azurecosmosdriver";
        internal const string ExpectedVersion = "0.4.0";

        internal const int StatusSuccess = 0;

        internal const int CompletionOutcomeOk = 0;
        internal const int CompletionOutcomeError = 1;
        internal const int CompletionOutcomeCancelled = 2;

        internal const int CompletionQueueStateRunning = 0;

        internal const int OperationKindCreateDatabase = 1;
        internal const int OperationKindCreateContainer = 9;
        internal const int OperationKindCreateItem = 19;

        internal const byte PartitionKeyComponentKindString = 0;

        [StructLayout(LayoutKind.Sequential)]
        internal struct StringView
        {
            public IntPtr Data;
            public UIntPtr Length;
        }

        [StructLayout(LayoutKind.Explicit)]
        internal struct PartitionKeyComponentValue
        {
            [FieldOffset(0)] public StringView StringValue;
            [FieldOffset(0)] public double NumberValue;
            [FieldOffset(0)] public byte BoolValue;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct PartitionKeyComponent
        {
            public byte Kind;
            public PartitionKeyComponentValue Value;
        }

        /// <summary>Mirrors <c>cosmos_operation_options_t</c> in the pinned native header.</summary>
        [StructLayout(LayoutKind.Sequential)]
        internal struct OperationOptions
        {
            public int ReadConsistencyStrategy;
            public int ContentResponseOnWrite;
            public int PatchStrategy;
            public sbyte SessionCapturingDisabled;
            public long MaxFailoverRetryCount;
            public long MaxSessionRetryCount;
            public long EndToEndTimeoutMilliseconds;
            public long EndpointUnavailabilityTtlMilliseconds;
            public IntPtr ExcludedRegions;
            public UIntPtr ExcludedRegionsLength;
            public IntPtr CustomHeaders;
            public UIntPtr CustomHeadersLength;
            public sbyte BinaryEncodingEnabled;
            public sbyte BinaryEncodingRequestTextResponse;
            public int QueryPlanMode;
            public long ThroughputBucket;
            public int PriorityLevel;
            public long MaxThrottleRetryCount;
            public long MaxThrottleRetryWaitTimeMilliseconds;
            public sbyte HedgingEnabled;
            public int AvailabilityStrategy;
            public long HedgeThresholdMilliseconds;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct FaultInjectionRecordHeader
        {
            public UIntPtr StructSize;
            public uint Version;
        }

        /// <summary>Mirrors <c>cosmos_driver_options_config_v2_t</c> in the pinned native header.</summary>
        [StructLayout(LayoutKind.Sequential)]
        internal struct DriverOptionsConfigV2
        {
            public FaultInjectionRecordHeader Header;
            public IntPtr PreferredRegions;
            public UIntPtr PreferredRegionsLength;
            public IntPtr OperationOptions;
            public IntPtr FaultInjectionRules;
            public UIntPtr FaultInjectionRulesLength;
            public UIntPtr FaultInjectionRuleStride;
            public sbyte ResourceNameValidationEnabled;
        }

        /// <summary>Mirrors <c>cosmos_operation_request_t</c>; unused fields stay zero.</summary>
        [StructLayout(LayoutKind.Sequential)]
        internal struct OperationRequest
        {
            public int Kind;
            public IntPtr Account;
            public IntPtr Database;
            public IntPtr Container;
            public StringView ItemId;
            public StringView ResourceLink;
            public IntPtr PartitionKey;
            public IntPtr PartitionKeyComponents;
            public UIntPtr PartitionKeyLength;
            public IntPtr FeedRange;
            public IntPtr Body;
            public UIntPtr BodyLength;
            public StringView SessionToken;
            public StringView ActivityId;
            public StringView ContinuationToken;
            public int MaxItemCount;
            public uint MaxFanOut;
            public byte PatchMaxAttempts;
            public sbyte PopulateIndexMetrics;
            public sbyte PopulateQueryMetrics;
            public int PreconditionKind;
            public StringView PreconditionETag;
            public IntPtr Options;
            public StringView PatchTrackingId;
            public ushort PatchTrackingCapacity;
            public uint PatchTrackingRetentionSeconds;
            public IntPtr OptionsSnapshot;
        }

        /// <summary>Mirrors <c>cosmos_completion_t</c>; pointers are borrowed until the slot is freed.</summary>
        [StructLayout(LayoutKind.Sequential)]
        internal struct Completion
        {
            public int Outcome;
            public int Status;
            public IntPtr UserData;
            public ushort HttpStatusCode;
            public byte IsFromWire;
            public IntPtr Message;
            public IntPtr NextContinuation;
            public IntPtr Backtrace;
            public IntPtr Headers;
            public UIntPtr HeadersLength;
            public IntPtr Body;
            public UIntPtr BodyLength;
            public IntPtr Diagnostics;
            public IntPtr Driver;
            public IntPtr Container;
            public IntPtr Backing;
        }

        /// <summary>Mirrors <c>cosmos_error_t</c>.</summary>
        [StructLayout(LayoutKind.Sequential)]
        internal struct Error
        {
            public int Status;
            public ushort HttpStatusCode;
            public int SubStatus;
            public byte IsFromWire;
            public long RetryAfterMilliseconds;
            public IntPtr Message;
            public IntPtr ActivityId;
            public IntPtr SessionToken;
            public IntPtr ETag;
            public IntPtr Backtrace;
        }

        [LibraryImport(LibraryName, EntryPoint = "cosmos_version")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial IntPtr Version();

        [LibraryImport(LibraryName, EntryPoint = "cosmos_runtime_build")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial int RuntimeBuild(IntPtr options, out IntPtr runtime, out IntPtr error);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_runtime_free")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial void RuntimeFree(IntPtr runtime);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_completion_queue_create")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial IntPtr CompletionQueueCreate(IntPtr runtime, IntPtr options);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_completion_queue_wait")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial UIntPtr CompletionQueueWait(IntPtr queue, ref Completion completions, UIntPtr max, uint timeoutMilliseconds);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_completion_queue_free_completions")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial void CompletionQueueFreeCompletions(ref Completion completions, UIntPtr count);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_completion_queue_shutdown")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial void CompletionQueueShutdown(IntPtr queue);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_completion_queue_state")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial int CompletionQueueState(IntPtr queue);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_completion_queue_free")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial void CompletionQueueFree(IntPtr queue);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_account_ref_with_master_key")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial int AccountRefWithMasterKey(StringView endpoint, StringView key, out IntPtr account, out IntPtr error);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_account_ref_free")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial void AccountRefFree(IntPtr account);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_database_ref_create")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial int DatabaseRefCreate(IntPtr account, StringView databaseId, out IntPtr database);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_database_ref_free")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial void DatabaseRefFree(IntPtr database);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_operation_options_default")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial OperationOptions OperationOptionsDefault();

        [LibraryImport(LibraryName, EntryPoint = "cosmos_driver_options_config_v2_default")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial DriverOptionsConfigV2 DriverOptionsConfigV2Default();

        [LibraryImport(LibraryName, EntryPoint = "cosmos_driver_options_build_v2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial int DriverOptionsBuildV2(IntPtr account, ref DriverOptionsConfigV2 config, out IntPtr options);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_driver_options_free")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial void DriverOptionsFree(IntPtr options);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_driver_get_or_create_blocking")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial int DriverGetOrCreateBlocking(IntPtr runtime, IntPtr account, IntPtr options, out IntPtr driver, out IntPtr error);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_driver_free")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial void DriverFree(IntPtr driver);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_driver_resolve_container_blocking")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial int DriverResolveContainerBlocking(IntPtr runtime, IntPtr driver, StringView databaseId, StringView containerId, out IntPtr container, out IntPtr error);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_container_ref_free")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial void ContainerRefFree(IntPtr container);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_submit_singleton_operation")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial IntPtr SubmitSingletonOperation(IntPtr driver, ref OperationRequest request, IntPtr queue, IntPtr userData, out int preError);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_operation_handle_free")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial void OperationHandleFree(IntPtr operation);

        [LibraryImport(LibraryName, EntryPoint = "cosmos_error_free")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        internal static partial void ErrorFree(IntPtr error);

        internal static int HttpStatusOf(int status) => (int)((uint)status >> 16);

        internal static int SubStatusOf(int status) => (int)((uint)status & 0xFFFF);

        internal static TimeSpan Duration(ulong units, long ticksPerUnit) => units > (ulong)(long.MaxValue / ticksPerUnit)
            ? TimeSpan.MaxValue : TimeSpan.FromTicks((long)units * ticksPerUnit);
    }
}
