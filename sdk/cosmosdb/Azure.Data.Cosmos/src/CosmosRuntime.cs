// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Runtime.InteropServices;
using Azure.Data.Cosmos.Interop;

namespace Azure.Data.Cosmos;

/// <summary>Options captured when a Cosmos runtime is created.</summary>
public sealed class CosmosRuntimeOptions
{
    /// <summary>Operation defaults shared by attached clients. For binary JSON, an explicit runtime setting overrides
    /// AZURE_COSMOS_BINARY_ENCODING_ENABLED, read at construction; when both are unset, binary encoding is enabled.</summary>
    public CosmosOperationOptions Operation { get; init; }
    /// <summary>Suffix appended to the native User-Agent. Do not include personally identifiable information.</summary>
    public string ApplicationId { get; init; }
    /// <summary>CPU and memory sampling interval, between one and sixty seconds inclusive. Null keeps the native default.</summary>
    public TimeSpan? CpuRefreshInterval { get; init; }

    internal void Validate()
    {
        Operation?.Validate();
        CosmosItemJson.ValidateText(ApplicationId, nameof(ApplicationId), false);
        if (CpuRefreshInterval is TimeSpan interval && (interval < TimeSpan.FromSeconds(1) || interval > TimeSpan.FromMinutes(1)))
            throw new ArgumentOutOfRangeException(nameof(CpuRefreshInterval), "The sampling interval must be between one and sixty seconds.");
    }
}

/// <summary>Owns shared native execution resources and construction-time defaults. Construction does not contact the service.</summary>
/// <remarks>Clients targeting one account on the same runtime share native caches, including authentication state.
/// Create separate runtimes for separate identities. Disposing this owner prevents new attachments but does not close attached clients.</remarks>
public sealed class CosmosRuntime : IDisposable
{
    private static readonly object s_defaultLock = new();
    private static CosmosRuntime s_default;
    private readonly object _gate = new();
    private RuntimeHandle _owner;

    /// <summary>Create an isolated runtime with the native defaults.</summary>
    public CosmosRuntime() : this(null) { }

    /// <summary>Create an isolated runtime with the given operation and monitoring defaults.</summary>
    public CosmosRuntime(CosmosRuntimeOptions options)
    {
        options ??= new();
        options.Validate();
        _owner = new RuntimeHandle(NativeCosmosClient.BuildPublicRuntime(options));
    }

    internal static IDisposable Acquire(CosmosRuntime runtime, out IntPtr handle)
    {
        if (runtime == null)
        {
            // A failed construction is not cached, so a later attempt can succeed.
            lock (s_defaultLock) runtime = s_default ??= new CosmosRuntime();
        }
        lock (runtime._gate)
        {
            ObjectDisposedException.ThrowIf(runtime._owner == null, runtime);
            var lease = new Lease(runtime._owner);
            handle = lease.DangerousGetHandle();
            return lease;
        }
    }

    /// <summary>Release the owner's reference. The last attached client releases the native resources. Safe to call more than once.</summary>
    public void Dispose()
    {
        RuntimeHandle owner;
        lock (_gate)
        {
            owner = _owner;
            _owner = null;
        }
        owner?.Dispose();
    }

    private sealed class RuntimeHandle : SafeHandle
    {
        internal RuntimeHandle(IntPtr value) : base(IntPtr.Zero, true) => SetHandle(value);
        public override bool IsInvalid => handle == IntPtr.Zero;
        protected override bool ReleaseHandle()
        {
            NativeMethods.RuntimeFree(handle);
            return true;
        }
    }

    // Both owner and lease have finalization backstops; a lease never directly frees the underlying pointer.
    private sealed class Lease : SafeHandle
    {
        private readonly RuntimeHandle _owner;

        internal Lease(RuntimeHandle owner) : base(IntPtr.Zero, true)
        {
            _owner = owner;
            bool added = false;
            owner.DangerousAddRef(ref added);
            SetHandle(owner.DangerousGetHandle());
        }

        public override bool IsInvalid => handle == IntPtr.Zero;
        protected override bool ReleaseHandle()
        {
            _owner.DangerousRelease();
            return true;
        }
    }
}