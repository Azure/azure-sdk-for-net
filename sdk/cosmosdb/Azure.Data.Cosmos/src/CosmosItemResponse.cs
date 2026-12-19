// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Azure.Data.Cosmos;

/// <summary>Owned response from a point operation. Decoding the item is optional and performs no I/O.</summary>
public sealed class CosmosItemResponse
{
    internal CosmosItemResponse(CosmosResponse response, bool includeContent)
        : this(response.Status, response.RequestCharge, response.ActivityId, response.ETag, response.SessionToken,
              response.Headers, includeContent ? response.Content : null, response.Native.PatchTrackingId)
    {
        _native = response;
    }

    private readonly CosmosResponse _native;

    internal CosmosItemResponse(int status, double charge, string activityId, string etag, string sessionToken,
        IReadOnlyDictionary<string, string> headers, BinaryData content, Guid? trackingId)
    {
        Status = status;
        RequestCharge = charge;
        ActivityId = activityId;
        ETag = etag;
        SessionToken = sessionToken;
        Headers = headers;
        Content = content != null && !content.ToMemory().IsEmpty ? content : null;
        PatchTrackingId = trackingId;
    }

    /// <summary>HTTP status reported by the driver.</summary>
    public int Status { get; }
    /// <summary>Request units consumed by the operation.</summary>
    public double RequestCharge { get; }
    /// <summary>Service activity identifier, when present.</summary>
    public string ActivityId { get; }
    /// <summary>ETag of the item, when present.</summary>
    public string ETag { get; }
    /// <summary>Session token returned by the service.</summary>
    public string SessionToken { get; }
    /// <summary>Cosmos DB substatus, or zero when absent.</summary>
    public int SubStatusCode => _native?.SubStatusCode ?? 0;
    /// <summary>Number of native requests including retries, or zero when unavailable.</summary>
    public uint AttemptCount => _native?.AttemptCount ?? 0;
    /// <summary>Owned operation diagnostics, when available.</summary>
    public CosmosDiagnostics DiagnosticsSnapshot => _native?.DiagnosticsSnapshot;
    /// <summary>Owned diagnostics JSON, or null when unavailable.</summary>
    public BinaryData Diagnostics => _native?.Diagnostics;
    /// <summary>Response headers copied before releasing the native completion.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }
    /// <summary>Item bytes, or null for a bodyless response (including delete).</summary>
    public BinaryData Content { get; }
    /// <summary>Effective driver-reported UUID, or null for an untracked patch or another operation.</summary>
    public Guid? PatchTrackingId { get; }

    /// <summary>Decodes the returned JSON. An absent or invalid body is not a reason to retry a write.</summary>
    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    public T ReadContent<T>() => ReadContentCore(CosmosContainer.DecodeItem<T>);

    /// <summary>Decodes the returned item using the supplied JSON metadata.</summary>
#pragma warning disable AZC0014 // The source-generated metadata overload is the Native AOT alternative.
    public T ReadContent<T>(JsonTypeInfo<T> typeInfo)
#pragma warning restore AZC0014
    {
        ArgumentNullException.ThrowIfNull(typeInfo);
        return ReadContentCore(raw => raw.ToObjectFromJson(typeInfo));
    }

    private T ReadContentCore<T>(Func<BinaryData, T> decode)
    {
        try
        {
            if (Content == null) throw new JsonException("The operation returned no item content.");
            return decode(Content);
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            ex.Data[nameof(CosmosItemResponse)] = this;
            throw;
        }
    }
}