// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;

namespace Azure.ResourceManager.Migrate.SqlAssessments.Models
{
    // Keep flattened output collections enumerable when the optional object is absent.
    public partial class SqlMachineRecommendations
    {
        // The generated getter returns null for missing recommendedFor objects.
        /// <summary> Gets the list of recommended strategy types. </summary>
        public IReadOnlyList<StrategyType> RecommendedForStrategies =>
            RecommendedFor?.Strategies ?? Array.Empty<StrategyType>();
    }
}
