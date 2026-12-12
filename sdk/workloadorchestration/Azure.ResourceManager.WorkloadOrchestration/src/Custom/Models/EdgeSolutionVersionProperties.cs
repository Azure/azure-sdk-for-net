// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Text.Json;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.WorkloadOrchestration.Models
{
    // Preserve GA 1.0.1 string property types while deserializing 2026-05-01-preview string | Record<unknown> payloads without throwing.
    [CodeGenSerialization(nameof(Configuration), DeserializationValueHook = nameof(DeserializeConfiguration))]
    [CodeGenSerialization(nameof(TargetLevelConfiguration), DeserializationValueHook = nameof(DeserializeTargetLevelConfiguration))]
    public partial class EdgeSolutionVersionProperties
    {
        // Deserializes string, null, or JSON object payloads from 2026-05-01-preview into Configuration.
        private static void DeserializeConfiguration(JsonProperty property, ref string configuration)
        {
            configuration = ReadStringOrRawJson(property.Value);
        }

        // Deserializes string, null, or JSON object payloads from 2026-05-01-preview into TargetLevelConfiguration.
        private static void DeserializeTargetLevelConfiguration(JsonProperty property, ref string targetLevelConfiguration)
        {
            targetLevelConfiguration = ReadStringOrRawJson(property.Value);
        }

        private static string ReadStringOrRawJson(JsonElement element)
        {
            return element.ValueKind switch
            {
                JsonValueKind.Null => null,
                JsonValueKind.String => element.GetString(),
                _ => element.GetRawText(),
            };
        }
    }
}
