// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using Azure.ResourceManager.Migrate.WebAppAssessments.Models;

namespace Azure.ResourceManager.Migrate.WebAppAssessments
{
    // Preserve the mutable collection contract when the service omits its flattened wrapper.
    // Generator tracking: https://github.com/Azure/azure-sdk-for-net/issues/64741.
    public partial class WebAppGraphAssessmentOptionsData
    {
        private readonly IDictionary<string, WebAppAssessmentOptionsOutboundEdgeGroup> _emptyEdges =
            new ChangeTrackingDictionary<string, WebAppAssessmentOptionsOutboundEdgeGroup>();

        // The fallback belongs to this instance so callers can safely edit an initially empty collection.
        /// <summary> Gets the assessment options edges. </summary>
        public IDictionary<string, WebAppAssessmentOptionsOutboundEdgeGroup> WebAppGraphAssessmentOptionsEdges =>
            Properties?.Edges ?? _emptyEdges;
    }
}
