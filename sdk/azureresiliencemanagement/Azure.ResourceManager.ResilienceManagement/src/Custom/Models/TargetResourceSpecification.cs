// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    // Workaround for https://github.com/Azure/azure-sdk-for-net/issues/65839.
    // Preserve default resource types in persistence, but reject unset required values on the wire.
    // Remove after the generator handles default string-backed values and validates required request values.
    [CodeGenSerialization(nameof(ArmResourceType), SerializationValueHook = nameof(SerializeArmResourceType), DeserializationValueHook = nameof(DeserializeArmResourceType))]
    public partial class TargetResourceSpecification
    {
        private static void DeserializeArmResourceType(JsonProperty property, ref ResourceType armResourceType)
        {
            armResourceType = property.Value.ValueKind == JsonValueKind.Null ? default : new ResourceType(property.Value.GetString());
        }

        private void SerializeArmResourceType(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            if (options.Format == "W" && ArmResourceType.ToString() == null)
            {
                throw new InvalidOperationException($"{nameof(ArmResourceType)} must be set before sending a target resource specification.");
            }
            writer.WriteStringValue(ArmResourceType.ToString());
        }
    }
}
