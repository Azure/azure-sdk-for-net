// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Text.Json;
using Microsoft.TypeSpec.Generator.Customizations;

// NOTE: The following customization is intentionally retained for backward compatibility.
namespace Azure.ResourceManager.ContainerRegistry.Models
{
    // Guard null JSON values for "mode" during deserialization so models serialized with an unset
    // ConnectedRegistryData.Mode (writing "mode": null) round-trip without throwing ArgumentNullException.
    [CodeGenSerialization(nameof(Mode), "mode", DeserializationValueHook = nameof(ReadMode))]
    internal partial class ConnectedRegistryProperties
    {
        private static void ReadMode(JsonProperty property, ref ConnectedRegistryMode value)
        {
            if (property.Value.ValueKind == JsonValueKind.Null)
            {
                return;
            }

            value = new ConnectedRegistryMode(property.Value.GetString());
        }
    }
}
