// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.Collections.ObjectModel;
using Azure.ResourceManager.Migrate.SqlAssessments.Models;

namespace Azure.ResourceManager.Migrate.SqlAssessments
{
    // Keep flattened output collections enumerable when the optional object is absent.
    public partial class SqlGraphAssessmentOptionsData
    {
        private static readonly IDictionary<string, SqlAssessmentOptionsOutboundEdgeGroup> EmptyEdges =
            new ReadOnlyDictionary<string, SqlAssessmentOptionsOutboundEdgeGroup>(
                new Dictionary<string, SqlAssessmentOptionsOutboundEdgeGroup>());

        // The generated getter returns null for missing properties objects.
        /// <summary> Gets the mapping of assessment options in graph representation. </summary>
        public IDictionary<string, SqlAssessmentOptionsOutboundEdgeGroup> SqlGraphAssessmentOptionsEdges =>
            Properties?.Edges ?? EmptyEdges;
    }
}
