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
    // Preserve default locations in persistence, but reject unset required values on the wire.
    // Remove after the generator handles default string-backed values and validates required request values.
    [CodeGenSerialization(nameof(Location), SerializationValueHook = nameof(SerializeLocation), DeserializationValueHook = nameof(DeserializeLocation))]
    public partial class TargetScope
    {
        private static void DeserializeLocation(JsonProperty property, ref AzureLocation location)
        {
            location = property.Value.ValueKind == JsonValueKind.Null ? default : new AzureLocation(property.Value.GetString());
        }

        private void SerializeLocation(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            if (options.Format == "W" && Location.ToString() == null)
            {
                throw new InvalidOperationException($"{nameof(Location)} must be set before sending a target scope.");
            }
            writer.WriteStringValue(Location.ToString());
        }
    }
}
