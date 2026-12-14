// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Azure.Data.Cosmos.Interop;

/// <summary>Collects borrowed callback data before publishing a read-only managed snapshot.</summary>
internal sealed class NativeDiagnostics
{
    private List<string> _regions = new();
    private List<CosmosDiagnosticAttempt> _attempts = new();
    private bool _regionsFailed, _attemptsFailed;

    internal static unsafe CosmosDiagnostics Copy(nint d, int http, int sub, CosmosDiagnosticsVerbosity verbosity)
    {
        if (d == 0) return null;
        var result = new NativeDiagnostics();
        // The driver never retains user_data. A normal handle roots the collector without pinning its lists.
        var handle = GCHandle.Alloc(result);
        try
        {
            nint cookie = GCHandle.ToIntPtr(handle);
            try { NativeDiagnosticsAbi.Regions(d, &VisitRegion, cookie); }
            catch (Exception) { result._regionsFailed = true; }
            try { NativeDiagnosticsAbi.Attempts(d, &VisitAttempt, cookie); }
            catch (Exception) { result._attemptsFailed = true; }
        }
        finally { handle.Free(); }
        return result.Finish(http, sub, NativeDiagnosticsAbi.AttemptCount(d), NativeDiagnosticsAbi.RetainedCount(d),
            NativeDiagnosticsAbi.Charge(d), NativeDiagnosticsAbi.ElapsedMicros(d), NativeDiagnosticsAbi.Completed(d) != 0,
            NativeDiagnosticsAbi.Failed(d) != 0, NativeDiagnosticsAbi.Compacted(d) != 0, verbosity);
    }

    internal CosmosDiagnostics Finish(int http, int sub, uint count, uint retained, double charge, ulong micros, bool completed,
        bool failed, bool compacted, CosmosDiagnosticsVerbosity verbosity)
    {
        // Transfer the lists rather than copying the timeline a second time. No mutable reference escapes.
        var snapshot = new CosmosDiagnostics(http, sub, count, retained, charge, micros, completed, failed, compacted,
            _regionsFailed ? Array.Empty<string>() : _regions.AsReadOnly(), _attemptsFailed ? Array.Empty<CosmosDiagnosticAttempt>() : _attempts.AsReadOnly(), verbosity);
        _regions = null;
        _attempts = null;
        return snapshot;
    }

    // Strings are borrowed for this callback only, not for the lifetime of the completion.
    // Do not let an allocation or conversion exception unwind into Rust.
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void VisitRegion(nint cookie, nint region) => ((NativeDiagnostics)GCHandle.FromIntPtr(cookie).Target).AddRegion(region);

    internal void AddRegion(nint region)
    {
        try { if (!_regionsFailed) _regions.Add(Marshal.PtrToStringUTF8(region) ?? string.Empty); }
        catch (Exception) { _regionsFailed = true; }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void VisitAttempt(nint cookie, nint endpoint, nint region, ushort status, int sub, ulong latency, double charge, double serverMs) =>
        ((NativeDiagnostics)GCHandle.FromIntPtr(cookie).Target).AddAttempt(endpoint, region, status, sub, latency, charge, serverMs);

    internal void AddAttempt(nint endpoint, nint region, ushort status, int sub, ulong latency, double charge, double serverMs)
    {
        try
        {
            if (!_attemptsFailed) _attempts.Add(new(Marshal.PtrToStringUTF8(endpoint) ?? string.Empty,
                Marshal.PtrToStringUTF8(region) ?? string.Empty, status, Math.Max(0, sub), latency, charge, serverMs));
        }
        catch (Exception) { _attemptsFailed = true; }
    }
}