// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.OperationalInsights.Models
{
    // Backward-compat justification: client.tsp uses the Content transport suffix for future clients,
    // but Azure.ResourceManager.OperationalInsights shipped WorkspacePurgeLakeDataBody in GA 1.4.0.
    [CodeGenType("OperationalInsightsWorkspacePurgeLakeDataContent")]
    public partial class WorkspacePurgeLakeDataBody
    {
    }
}
