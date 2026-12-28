// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models
{
    // TypeSpec augment decorators cannot rename this synthesized template instance.
    [CodeGenType("RecommendationsMigrationIssuesMigrationSuitabilitySkus")]
    public partial class ContainerAppsAssessmentRecommendation
    {
        // The optional flattened object must not make an output collection null.
        /// <summary> Gets the list of recommended strategy types. </summary>
        public IReadOnlyList<ContainerAppsAssessmentStrategyType> RecommendedForStrategies =>
            RecommendedFor?.Strategies ?? Array.Empty<ContainerAppsAssessmentStrategyType>();
    }
}
