// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using Azure.Data.Cosmos.Interop;

namespace Azure.Data.Cosmos;

/// <summary>Body and metadata copied from a native Cosmos DB operation. Remains usable after client disposal.</summary>
public sealed class CosmosResponse
{
    internal CosmosResponse(NativeResponse native)
    {
        Native = native;
        Content = native.Body.Length == 0 ? null : BinaryData.FromBytes(native.Body);
    }

    internal NativeResponse Native { get; }
    /// <summary>Response body, or null if no body was returned.</summary>
    public BinaryData Content { get; }
    /// <summary>Effective HTTP status, or zero when absent.</summary>
    public int Status => Native.HttpStatusCode;
    /// <summary>Cosmos DB substatus, or zero when absent.</summary>
    public int SubStatusCode => Native.SubStatusCode;
    /// <summary>Request units reported for this response.</summary>
    public double RequestCharge => Native.RequestCharge;
    /// <summary>Service activity identifier, if present.</summary>
    public string ActivityId => Headers.GetValueOrDefault("x-ms-activity-id");
    /// <summary>Entity tag, if present.</summary>
    public string ETag => Headers.GetValueOrDefault("etag");
    /// <summary>Service session token, if present.</summary>
    public string SessionToken => Headers.GetValueOrDefault("x-ms-session-token");
    /// <summary>Planner continuation when available; otherwise the service continuation header.</summary>
    public string ContinuationToken => Native.NextContinuation ?? Headers.GetValueOrDefault("x-ms-continuation");
    /// <summary>Read-only service headers, indexed case-insensitively by wire name.</summary>
    public IReadOnlyDictionary<string, string> Headers => Native.Headers;
    /// <summary>Native request count, including retries, or zero when diagnostics are absent.</summary>
    public uint AttemptCount => DiagnosticsSnapshot?.AttemptCount ?? 0;
    /// <summary>Owned operation diagnostics, or null if the driver supplied none.</summary>
    public CosmosDiagnostics DiagnosticsSnapshot => Native.Diagnostics;
    /// <summary>Owned diagnostics JSON at the client's verbosity, or null if unavailable.</summary>
    public BinaryData Diagnostics => DiagnosticsSnapshot?.Json;
}