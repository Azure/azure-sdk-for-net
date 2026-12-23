// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.Collections.ObjectModel;
using Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models;

namespace Azure.ResourceManager.Migrate.ContainerAppsAssessments
{
    public partial class ContainerAppsAssessmentConfigData
    {
        private static readonly IReadOnlyDictionary<string, ContainerAppsAssessmentOptionsOutboundEdgeGroup> EmptyEdges =
            new ReadOnlyDictionary<string, ContainerAppsAssessmentOptionsOutboundEdgeGroup>(
                new Dictionary<string, ContainerAppsAssessmentOptionsOutboundEdgeGroup>());

        // The generator returns null when the flattened properties object is absent.
        // An output collection must remain safe to enumerate for empty responses and model-factory instances.
        /// <summary> Gets the mapping of assessment options in graph representation. </summary>
        public IReadOnlyDictionary<string, ContainerAppsAssessmentOptionsOutboundEdgeGroup> ContainerAppsAssessmentOptionsEdges =>
            Properties?.Edges ?? EmptyEdges;
    }
}
