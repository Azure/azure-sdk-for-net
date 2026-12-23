// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Text.Json;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    // Workaround for https://github.com/Azure/azure-sdk-for-net/issues/65839.
    // Persistence writes null for the unset response-only value on a new profile; read it back as default.
    // Remove after the generator handles default string-backed values consistently.
    [CodeGenSerialization(nameof(WorkloadType), DeserializationValueHook = nameof(DeserializeWorkloadType))]
    public partial class RecoveryConfigurationProfileProperties
    {
        private static void DeserializeWorkloadType(JsonProperty property, ref WorkloadType workloadType)
        {
            workloadType = property.Value.ValueKind == JsonValueKind.Null ? default : new WorkloadType(property.Value.GetString());
        }
    }
}
