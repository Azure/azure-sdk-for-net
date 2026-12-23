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
    // Preserve null template IDs in persistence, but reject unset required values on the wire.
    // Remove after the generator handles these defaults and validates required request values.
    [CodeGenSerialization(nameof(TemplateSpecVersionId), SerializationValueHook = nameof(SerializeTemplateSpecVersionId), DeserializationValueHook = nameof(DeserializeTemplateSpecVersionId))]
    [CodeGenSerialization(nameof(DeploymentScope), SerializationValueHook = nameof(SerializeDeploymentScope), DeserializationValueHook = nameof(DeserializeDeploymentScope))]
    public partial class ResourceAzureTemplateProtectionSetting
    {
        private static void DeserializeTemplateSpecVersionId(JsonProperty property, ref ResourceIdentifier templateSpecVersionId)
        {
            templateSpecVersionId = property.Value.ValueKind == JsonValueKind.Null ? null : new ResourceIdentifier(property.Value.GetString());
        }

        private void SerializeTemplateSpecVersionId(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            if (options.Format == "W" && TemplateSpecVersionId == null)
            {
                throw new InvalidOperationException($"{nameof(TemplateSpecVersionId)} must be set before sending an Azure template protection setting.");
            }
            writer.WriteStringValue(TemplateSpecVersionId);
        }

        private static void DeserializeDeploymentScope(JsonProperty property, ref ResourceIdentifier deploymentScope)
        {
            deploymentScope = property.Value.ValueKind == JsonValueKind.Null ? null : new ResourceIdentifier(property.Value.GetString());
        }

        private void SerializeDeploymentScope(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            if (options.Format == "W" && DeploymentScope == null)
            {
                throw new InvalidOperationException($"{nameof(DeploymentScope)} must be set before sending an Azure template protection setting.");
            }
            writer.WriteStringValue(DeploymentScope);
        }
    }
}
