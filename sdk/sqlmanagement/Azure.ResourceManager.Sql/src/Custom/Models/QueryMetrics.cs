// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;

namespace Azure.ResourceManager.Sql.Models
{
    public partial class QueryMetrics
    {
        // Expose output-only collection as IReadOnlyList<T> to match sibling output-only collections
        // (such as TopQueriesDatabase.Queries) without modifying the published 2026-11-01-preview models.tsp.
        /// <summary> List of intervals with appropriate metric data. </summary>
        [WirePath("intervals")]
        public IReadOnlyList<QueryMetricIntervalDetails> Intervals { get; }
    }
}
