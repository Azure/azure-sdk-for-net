// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.OperationalInsights.Models
{
    // Backward-compat justification: client.tsp adds the OperationalInsights prefix for future clients,
    // but Azure.ResourceManager.OperationalInsights shipped WorkspacePurgeLakeDataTimeRange in GA 1.4.0.
    [CodeGenType("OperationalInsightsWorkspacePurgeLakeDataTimeRange")]
    public partial class WorkspacePurgeLakeDataTimeRange
    {
    }
}
