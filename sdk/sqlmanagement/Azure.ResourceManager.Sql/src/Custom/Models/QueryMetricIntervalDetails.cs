// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;

namespace Azure.ResourceManager.Sql.Models
{
    public partial class QueryMetricIntervalDetails
    {
        // Expose output-only collection as IReadOnlyList<T> to match sibling output-only collections
        // (such as TopQueriesDatabase.Queries) without modifying the published 2026-11-01-preview models.tsp.
        /// <summary> List of metric objects for this interval. </summary>
        [WirePath("metrics")]
        public IReadOnlyList<QueryMetric> Metrics { get; }
    }
}
