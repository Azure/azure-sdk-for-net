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
    // Preserve default workload types and null profile IDs in persistence, but reject unset required values on the wire.
    // Remove after the generator handles these defaults and validates required request values.
    [CodeGenSerialization(nameof(WorkloadType), SerializationValueHook = nameof(SerializeWorkloadType), DeserializationValueHook = nameof(DeserializeWorkloadType))]
    [CodeGenSerialization(nameof(RecoveryConfigurationProfileId), SerializationValueHook = nameof(SerializeRecoveryConfigurationProfileId), DeserializationValueHook = nameof(DeserializeRecoveryConfigurationProfileId))]
    public partial class RecoveryConfigurationProfileAssociation
    {
        private static void DeserializeWorkloadType(JsonProperty property, ref WorkloadType workloadType)
        {
            workloadType = property.Value.ValueKind == JsonValueKind.Null ? default : new WorkloadType(property.Value.GetString());
        }

        private void SerializeWorkloadType(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            if (options.Format == "W" && WorkloadType.ToString() == null)
            {
                throw new InvalidOperationException($"{nameof(WorkloadType)} must be set before sending a recovery configuration profile association.");
            }
            writer.WriteStringValue(WorkloadType.ToString());
        }

        private static void DeserializeRecoveryConfigurationProfileId(JsonProperty property, ref ResourceIdentifier recoveryConfigurationProfileId)
        {
            recoveryConfigurationProfileId = property.Value.ValueKind == JsonValueKind.Null ? null : new ResourceIdentifier(property.Value.GetString());
        }

        private void SerializeRecoveryConfigurationProfileId(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            if (options.Format == "W" && RecoveryConfigurationProfileId == null)
            {
                throw new InvalidOperationException($"{nameof(RecoveryConfigurationProfileId)} must be set before sending a recovery configuration profile association.");
            }
            writer.WriteStringValue(RecoveryConfigurationProfileId);
        }
    }
}
