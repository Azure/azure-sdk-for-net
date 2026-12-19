// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;

namespace Azure.Data.Cosmos;

/// <summary>Per-request settings for a point operation.</summary>
public class CosmosItemOptions
{
    /// <summary>Common native operation settings, including content response on write.</summary>
    public CosmosOperationOptions Operation { get; init; }
    /// <summary>Opaque session token. Null or empty uses the client's captured session.</summary>
    public string SessionToken { get; init; }
    /// <summary>Requires a matching ETag. Mutually exclusive with <see cref="IfNoneMatchETag"/>; not supported on create.</summary>
    public string IfMatchETag { get; init; }
    /// <summary>Supplies an If-None-Match condition. Not supported on create or patch.</summary>
    public string IfNoneMatchETag { get; init; }

    internal void Validate()
    {
        Operation?.Validate();
        CosmosItemJson.ValidateText(SessionToken, nameof(SessionToken), false);
        ValidateConditions(IfMatchETag, IfNoneMatchETag);
    }

    internal static void ValidateConditions(string ifMatchETag, string ifNoneMatchETag)
    {
        if (ifMatchETag != null && ifNoneMatchETag != null) throw new ArgumentException("Only one ETag condition may be set.");
        if (ifMatchETag != null) CosmosItemJson.ValidateText(ifMatchETag, nameof(ifMatchETag), true);
        if (ifNoneMatchETag != null) CosmosItemJson.ValidateText(ifNoneMatchETag, nameof(ifNoneMatchETag), true);
    }
}