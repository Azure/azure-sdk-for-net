// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Models;
using Azure.ResourceManager.Resources.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Resources
{
    // Preserve the ResourceData base type and constructor that does not expose the discriminator.
    [CodeGenSuppress(".ctor", typeof(ScriptType))]
    [CodeGenSuppress("JsonModelWriteCore", typeof(Utf8JsonWriter), typeof(ModelReaderWriterOptions))]
    [CodeGenSuppress("DeserializeArmDeploymentScriptData", typeof(JsonElement), typeof(ModelReaderWriterOptions))]
    public partial class ArmDeploymentScriptData : ResourceData
    {
        /// <summary> Initializes a new instance of <see cref="ArmDeploymentScriptData"/>. </summary>
        /// <param name="location"> The location of the ACI and the storage account for the deployment script. </param>
        public ArmDeploymentScriptData(AzureLocation location) : this(location, default)
        {
        }

        internal ArmDeploymentScriptData(AzureLocation location, ScriptType kind)
        {
            Location = location;
            Tags = new ChangeTrackingDictionary<string, string>();
            Kind = kind;
        }

        internal ArmDeploymentScriptData(ScriptType kind) : this(default, kind)
        {
        }

        // The published base type is ResourceData rather than TrackedResourceData.
        /// <summary> The location of the ACI and the storage account for the deployment script. </summary>
        [CodeGenMember("Location")]
        [WirePath("location")]
        public AzureLocation Location { get; set; }

        // ResourceData does not provide the tags exposed by the published model.
        /// <summary> Resource tags. </summary>
        [CodeGenMember("Tags")]
        [WirePath("tags")]
        public IDictionary<string, string> Tags { get; } = new ChangeTrackingDictionary<string, string>();

        /// <inheritdoc/>
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<ArmDeploymentScriptData>)this).GetFormatFromOptions(options) : options.Format;
            if (format != "J")
                throw new FormatException($"The model {nameof(ArmDeploymentScriptData)} does not support writing '{format}' format.");

            base.JsonModelWriteCore(writer, options);
            if (Optional.IsDefined(Identity))
            {
                writer.WritePropertyName("identity"u8);
                writer.WriteObjectValue(Identity, options);
            }
            writer.WritePropertyName("location"u8);
            writer.WriteStringValue(Location);
            if (Optional.IsCollectionDefined(Tags))
            {
                writer.WritePropertyName("tags"u8);
                writer.WriteStartObject();
                foreach (var tag in Tags)
                    writer.WriteString(tag.Key, tag.Value);
                writer.WriteEndObject();
            }
            writer.WritePropertyName("kind"u8);
            writer.WriteStringValue(Kind.ToString());
            if (options.Format != "W" && _additionalBinaryDataProperties != null)
            {
                foreach (var item in _additionalBinaryDataProperties)
                {
                    writer.WritePropertyName(item.Key);
#if NET6_0_OR_GREATER
                    writer.WriteRawValue(item.Value);
#else
                    using JsonDocument document = JsonDocument.Parse(item.Value);
                    JsonSerializer.Serialize(writer, document.RootElement);
#endif
                }
            }
        }

        internal static ArmDeploymentScriptData DeserializeArmDeploymentScriptData(JsonElement element, ModelReaderWriterOptions options)
        {
            if (element.ValueKind == JsonValueKind.Null)
                return null;
            ArmDeploymentScriptData result = element.TryGetProperty("kind"u8, out JsonElement discriminator) ? discriminator.GetString() switch
            {
                "AzureCLI" => AzureCliScript.DeserializeAzureCliScript(element, options),
                "AzurePowerShell" => AzurePowerShellScript.DeserializeAzurePowerShellScript(element, options),
                _ => UnknownArmDeploymentScript.DeserializeUnknownArmDeploymentScript(element, options)
            } : UnknownArmDeploymentScript.DeserializeUnknownArmDeploymentScript(element, options);
            return result.ReadTrackedProperties(element);
        }

        internal T ReadTrackedProperties<T>(JsonElement element) where T : ArmDeploymentScriptData
        {
            if (element.TryGetProperty("location"u8, out JsonElement location) && location.ValueKind != JsonValueKind.Null)
                Location = new AzureLocation(location.GetString());
            if (element.TryGetProperty("tags"u8, out JsonElement tags) && tags.ValueKind == JsonValueKind.Object)
            {
                foreach (JsonProperty tag in tags.EnumerateObject())
                    Tags.Add(tag.Name, tag.Value.GetString());
            }
            _additionalBinaryDataProperties?.Remove("location");
            _additionalBinaryDataProperties?.Remove("tags");
            return (T)this;
        }

        internal ArmDeploymentScriptData ReadTrackedProperties(JsonElement element) => ReadTrackedProperties<ArmDeploymentScriptData>(element);
    }
}
