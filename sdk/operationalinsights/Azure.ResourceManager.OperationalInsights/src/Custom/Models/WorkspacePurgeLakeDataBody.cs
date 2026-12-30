// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.OperationalInsights.Models
{
    // API review intentionally uses the Content suffix for provisioning and future clients.
    // The management library shipped WorkspacePurgeLakeDataBody in GA 1.4.0 in its public
    // PurgeLakeData operation and model-factory signatures, so [CodeGenType] preserves that CLR name.
    [CodeGenType("OperationalInsightsWorkspacePurgeLakeDataContent")]
    public partial class WorkspacePurgeLakeDataBody
    {
    }
}
