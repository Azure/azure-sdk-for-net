// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    // Workaround for https://github.com/Azure/azure-sdk-for-net/issues/65839.
    // Preserve default policy types in persistence, but reject unset required values on the wire.
    // Remove after the generator handles default string-backed values and validates required request values.
    [CodeGenSerialization(nameof(Type), SerializationValueHook = nameof(SerializeType), DeserializationValueHook = nameof(DeserializeType))]
    public partial class RecoveryPointPolicy
    {
        private static void DeserializeType(JsonProperty property, ref RecoveryPointPolicyType type)
        {
            type = property.Value.ValueKind == JsonValueKind.Null ? default : new RecoveryPointPolicyType(property.Value.GetString());
        }

        private void SerializeType(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            if (options.Format == "W" && Type.ToString() == null)
            {
                throw new InvalidOperationException($"{nameof(Type)} must be set before sending a recovery point policy.");
            }
            writer.WriteStringValue(Type.ToString());
        }
    }
}
