// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;

namespace Azure.Data.Cosmos;

/// <summary>Orders the account's regions for routing. Failover may still use other available regions.</summary>
public sealed class CosmosRoutingStrategy
{
    private CosmosRoutingStrategy(string[] order) => RegionOrder = Array.AsReadOnly(order);

    internal IReadOnlyList<string> RegionOrder { get; }

    /// <summary>Prefer the given regions in order. Short names need not be known to this SDK. An empty list uses account order.</summary>
    public static CosmosRoutingStrategy PreferredRegions(params string[] regions)
    {
        ArgumentNullException.ThrowIfNull(regions);
        string[] copy = (string[])regions.Clone();
        foreach (string region in copy)
        {
            ArgumentNullException.ThrowIfNull(region);
            CosmosItemJson.Utf8.GetByteCount(region);
        }
        return new(copy);
    }

    /// <summary>Use the estimated geographic proximity order for the application region (case and whitespace insensitive).
    /// A region without proximity data emits a routing warning and falls back to the account's order.</summary>
    public static CosmosRoutingStrategy ProximityTo(string region)
    {
        ArgumentNullException.ThrowIfNull(region);
        string key = string.Concat(region.Where(c => !char.IsWhiteSpace(c))).ToLowerInvariant();
        string[] order = CosmosRoutingTable.Lookup(key);
        if (order == null) RoutingEvents.Log.UnknownRegion(region);
        return new(order ?? Array.Empty<string>());
    }

    [EventSource(Name = "Azure-Data-Cosmos-Routing")]
    private sealed class RoutingEvents : EventSource
    {
        internal static readonly RoutingEvents Log = new();

        [Event(1, Level = EventLevel.Warning, Message = "Unrecognized application region '{0}'; falling back to account-defined region order.")]
        public void UnknownRegion(string region) => WriteEvent(1, region);
    }
}