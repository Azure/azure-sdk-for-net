// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;

namespace Azure.ResourceManager.Migrate.WebAppAssessments.Models
{
    // Keep an omitted optional wrapper from producing a null output collection.
    // Generator tracking: https://github.com/Azure/azure-sdk-for-net/issues/64741.
    public partial class RecommendationsMigrationIssuesMigrationSuitabilitySkus
    {
        // The generated flattening getter otherwise returns null for missing recommendedFor.
        /// <summary> Gets the strategies for which this recommendation applies. </summary>
        public IReadOnlyList<StrategyType> RecommendedForStrategies =>
            RecommendedFor?.Strategies ?? Array.Empty<StrategyType>();
    }
}
