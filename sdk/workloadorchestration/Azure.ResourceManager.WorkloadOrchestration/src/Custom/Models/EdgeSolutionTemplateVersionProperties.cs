// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Text.Json;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.WorkloadOrchestration.Models
{
    // Preserve GA 1.0.1 string property type while deserializing 2026-05-01-preview string | Record<unknown> payloads without throwing.
    [CodeGenSerialization(nameof(Configurations), DeserializationValueHook = nameof(DeserializeConfigurations))]
    public partial class EdgeSolutionTemplateVersionProperties
    {
        // Deserializes string, null, or JSON object payloads from 2026-05-01-preview into the string property.
        private static void DeserializeConfigurations(JsonProperty property, ref string configurations)
        {
            configurations = property.Value.ValueKind switch
            {
                JsonValueKind.Null => null,
                JsonValueKind.String => property.Value.GetString(),
                _ => property.Value.GetRawText(),
            };
        }
    }
}
