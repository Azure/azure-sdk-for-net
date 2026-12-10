// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.OperationalInsights.Models
{
    // Backward-compat justification: client.tsp renames TableProtectionLevelEnum to
    // OperationalInsightsTableProtectionLevel for provisioning and future clients, but
    // Azure.ResourceManager.OperationalInsights already shipped TableProtectionLevelEnum
    // in GA 1.4.0. Using [CodeGenType] here instead of keeping the old name in client.tsp
    // preserves the GA management type name without introducing a breaking change.
    [CodeGenType("OperationalInsightsTableProtectionLevel")]
    public readonly partial struct TableProtectionLevelEnum
    {
    }
}
