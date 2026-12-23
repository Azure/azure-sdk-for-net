// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    // Workaround for https://github.com/Azure/azure-sdk-for-net/issues/65839.
    // Keep default factory values readable in persistence, but reject unset required values on the wire.
    // Remove after the generator preserves default string-backed values and validates required request values.
    [CodeGenSerialization(nameof(TargetRecoveryPointObjective), SerializationValueHook = nameof(SerializePointObjective), DeserializationValueHook = nameof(DeserializeObjective))]
    [CodeGenSerialization(nameof(TargetRecoveryTimeObjective), SerializationValueHook = nameof(SerializeTimeObjective), DeserializationValueHook = nameof(DeserializeObjective))]
    public partial class RegionalObjectives
    {
        private static void DeserializeObjective(JsonProperty property, ref IsoDuration objective)
        {
            objective = property.Value.ValueKind == JsonValueKind.Null ? default : new IsoDuration(property.Value.GetString());
        }

        private void SerializePointObjective(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            if (options.Format == "W" && TargetRecoveryPointObjective.ToString() == null)
            {
                throw new InvalidOperationException($"{nameof(TargetRecoveryPointObjective)} must be set before sending regional objectives.");
            }
            writer.WriteStringValue(TargetRecoveryPointObjective.ToString());
        }

        private void SerializeTimeObjective(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            if (options.Format == "W" && TargetRecoveryTimeObjective.ToString() == null)
            {
                throw new InvalidOperationException($"{nameof(TargetRecoveryTimeObjective)} must be set before sending regional objectives.");
            }
            writer.WriteStringValue(TargetRecoveryTimeObjective.ToString());
        }
    }
}
