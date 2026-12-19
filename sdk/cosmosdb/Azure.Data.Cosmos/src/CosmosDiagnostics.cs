// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text.Json;
using Azure.Data.Cosmos.Interop;

namespace Azure.Data.Cosmos;

/// <summary>Owned diagnostics for one native completion. JSON verbosity does not affect the typed snapshot.</summary>
public sealed class CosmosDiagnostics
{
    private readonly Lazy<BinaryData> _json;

    internal CosmosDiagnostics(int status, int subStatus, uint count, uint retained, double charge, ulong micros, bool completed,
        bool failed, bool compacted, IReadOnlyList<string> regions, IReadOnlyList<CosmosDiagnosticAttempt> attempts, CosmosDiagnosticsVerbosity verbosity)
    {
        StatusCode = status;
        SubStatusCode = subStatus;
        AttemptCount = count;
        TotalRequestCharge = charge;
        Elapsed = NativeMethods.Duration(micros, TimeSpan.TicksPerMicrosecond);
        Completed = completed;
        Failed = failed;
        Compacted = compacted;
        RegionsContacted = regions;
        Attempts = attempts;
        _json = new(() => RenderJson(retained, micros, verbosity));
    }

    /// <summary>Final HTTP status, or zero when absent.</summary>
    public int StatusCode { get; }
    /// <summary>Final Cosmos DB substatus, or zero when absent.</summary>
    public int SubStatusCode { get; }
    /// <summary>Total recorded requests, including retries and hedges. Can exceed the retained attempt count.</summary>
    public uint AttemptCount { get; }
    /// <summary>Request units consumed across all attempts.</summary>
    public double TotalRequestCharge { get; }
    /// <summary>Total wall-clock time recorded by the driver.</summary>
    public TimeSpan Elapsed { get; }
    /// <summary>Whether the driver recorded a terminal outcome.</summary>
    public bool Completed { get; }
    /// <summary>Whether the terminal outcome was a failure.</summary>
    public bool Failed { get; }
    /// <summary>Whether the driver discarded older attempt records.</summary>
    public bool Compacted { get; }
    /// <summary>Distinct recorded regions in first-contact order.</summary>
    public IReadOnlyList<string> RegionsContacted { get; }
    /// <summary>Retained attempts in execution order, including at summary verbosity.</summary>
    public IReadOnlyList<CosmosDiagnosticAttempt> Attempts { get; }
    /// <summary>Cached UTF-8 diagnostic text at the client's verbosity, or null if rendering failed.</summary>
    public BinaryData Json => _json.Value;

    private BinaryData RenderJson(uint retained, ulong micros, CosmosDiagnosticsVerbosity verbosity)
    {
        try
        {
            var buffer = new ArrayBufferWriter<byte>();
            using var w = new Utf8JsonWriter(buffer);
            w.WriteStartObject();
            w.WriteNumber("statusCode", StatusCode);
            w.WriteNumber("subStatus", SubStatusCode);
            w.WriteNumber("attemptCount", AttemptCount);
            w.WriteNumber("retainedAttemptCount", retained);
            Number(w, "totalRequestCharge", TotalRequestCharge);
            w.WriteNumber("elapsedTimeMicros", micros);
            w.WriteBoolean("completed", Completed);
            w.WriteBoolean("failed", Failed);
            w.WriteBoolean("compacted", Compacted);
            w.WriteStartArray("regionsContacted");
            foreach (string region in RegionsContacted) w.WriteStringValue(region);
            w.WriteEndArray();
            if (verbosity == CosmosDiagnosticsVerbosity.Detailed)
            {
                w.WriteStartArray("attempts");
                foreach (var a in Attempts)
                {
                    w.WriteStartObject();
                    w.WriteString("endpoint", a.Endpoint);
                    w.WriteString("region", a.Region);
                    w.WriteNumber("statusCode", a.StatusCode);
                    w.WriteNumber("subStatus", a.SubStatusCode);
                    w.WriteNumber("latencyMS", a.LatencyMilliseconds);
                    Number(w, "requestCharge", a.RequestCharge);
                    Number(w, "serverDurationMS", a.ServerDurationMilliseconds);
                    w.WriteEndObject();
                }
                w.WriteEndArray();
            }
            w.WriteEndObject();
            w.Flush();
            return BinaryData.FromBytes(buffer.WrittenMemory);
        }
        catch (Exception) { return null; } // Rendering is informational, even on a failed operation.
    }

    private static void Number(Utf8JsonWriter writer, string name, double value)
    {
        if (double.IsFinite(value)) writer.WriteNumber(name, value);
        else writer.WriteNull(name);
    }
}

/// <summary>A single native request retained in the operation timeline.</summary>
public sealed class CosmosDiagnosticAttempt
{
    internal CosmosDiagnosticAttempt(string endpoint, string region, int status, int subStatus, ulong latencyMs, double charge, double serverMs) =>
        (Endpoint, Region, StatusCode, SubStatusCode, LatencyMilliseconds, RequestCharge, ServerDurationMilliseconds) =
            (endpoint, region, status, subStatus, latencyMs, charge, serverMs);

    /// <summary>The endpoint contacted by this request.</summary>
    public string Endpoint { get; }
    /// <summary>The region contacted by this request.</summary>
    public string Region { get; }
    /// <summary>HTTP status of this attempt, or zero when absent.</summary>
    public int StatusCode { get; }
    /// <summary>Cosmos DB substatus of this attempt, or zero when absent.</summary>
    public int SubStatusCode { get; }
    internal ulong LatencyMilliseconds { get; }
    /// <summary>Elapsed time of this request.</summary>
    public TimeSpan Latency => NativeMethods.Duration(LatencyMilliseconds, TimeSpan.TicksPerMillisecond);
    /// <summary>Request units consumed by this attempt.</summary>
    public double RequestCharge { get; }
    /// <summary>Server-reported duration in milliseconds; negative when not reported.</summary>
    public double ServerDurationMilliseconds { get; }
}