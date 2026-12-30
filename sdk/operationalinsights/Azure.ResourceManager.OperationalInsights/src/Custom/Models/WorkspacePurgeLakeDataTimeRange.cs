// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.OperationalInsights.Models
{
    // API review intentionally adds the OperationalInsights prefix for provisioning and future clients.
    // The management library shipped WorkspacePurgeLakeDataTimeRange in GA 1.4.0 in its public
    // TimeRange property and model-factory signatures, so [CodeGenType] preserves that CLR name.
    [CodeGenType("OperationalInsightsWorkspacePurgeLakeDataTimeRange")]
    public partial class WorkspacePurgeLakeDataTimeRange
    {
    }
}
