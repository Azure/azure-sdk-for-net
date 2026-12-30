// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.OperationalInsights.Models
{
    // API review intentionally renames this C# type for provisioning and future clients.
    // The management library shipped TableProtectionLevelEnum in GA 1.4.0, including its
    // OperationalInsightsTableData property and model-factory signatures, so [CodeGenType]
    // preserves the existing management CLR name.
    [CodeGenType("OperationalInsightsTableProtectionLevel")]
    public readonly partial struct TableProtectionLevelEnum
    {
    }
}
