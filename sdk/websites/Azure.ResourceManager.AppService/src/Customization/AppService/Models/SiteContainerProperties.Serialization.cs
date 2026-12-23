// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.AppService.Models
{
    // Preserve GA omission and null semantics even though the current TypeSpec model requires image and isMain.
    [CodeGenSuppress("JsonModelWriteCore", typeof(Utf8JsonWriter), typeof(ModelReaderWriterOptions))]
    [CodeGenSerialization(nameof(IsMain), DeserializationValueHook = nameof(DeserializeIsMain))]
    internal partial class SiteContainerProperties
    {
        // GA readers treated an explicit JSON null as an unspecified IsMain value.
        private static void DeserializeIsMain(JsonProperty property, ref bool? isMain)
        {
            if (property.Value.ValueKind != JsonValueKind.Null)
            {
                isMain = property.Value.GetBoolean();
            }
        }

        // A value-only serialization hook cannot omit the property name when IsMain is null.
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<SiteContainerProperties>)this).GetFormatFromOptions(options) : options.Format;
            if (format != "J")
            {
                throw new FormatException($"The model {nameof(SiteContainerProperties)} does not support writing '{format}' format.");
            }
            if (Optional.IsDefined(Image))
            {
                writer.WritePropertyName("image"u8);
                writer.WriteStringValue(Image);
            }
            if (Optional.IsDefined(TargetPort))
            {
                writer.WritePropertyName("targetPort"u8);
                writer.WriteStringValue(TargetPort);
            }
            if (Optional.IsDefined(IsMain))
            {
                writer.WritePropertyName("isMain"u8);
                writer.WriteBooleanValue(IsMain.Value);
            }
            if (Optional.IsDefined(StartUpCommand))
            {
                writer.WritePropertyName("startUpCommand"u8);
                writer.WriteStringValue(StartUpCommand);
            }
            if (Optional.IsDefined(AuthType))
            {
                writer.WritePropertyName("authType"u8);
                writer.WriteStringValue(AuthType.Value.ToSerialString());
            }
            if (Optional.IsDefined(UserName))
            {
                writer.WritePropertyName("userName"u8);
                writer.WriteStringValue(UserName);
            }
            if (Optional.IsDefined(PasswordSecret))
            {
                writer.WritePropertyName("passwordSecret"u8);
                writer.WriteStringValue(PasswordSecret);
            }
            if (Optional.IsDefined(UserManagedIdentityClientId))
            {
                writer.WritePropertyName("userManagedIdentityClientId"u8);
                writer.WriteStringValue(UserManagedIdentityClientId);
            }
            if (options.Format != "W" && Optional.IsDefined(CreatedOn))
            {
                writer.WritePropertyName("createdTime"u8);
                writer.WriteStringValue(CreatedOn.Value, "O");
            }
            if (options.Format != "W" && Optional.IsDefined(LastModifiedOn))
            {
                writer.WritePropertyName("lastModifiedTime"u8);
                writer.WriteStringValue(LastModifiedOn.Value, "O");
            }
            if (Optional.IsCollectionDefined(VolumeMounts))
            {
                writer.WritePropertyName("volumeMounts"u8);
                writer.WriteStartArray();
                foreach (SiteContainerVolumeMount item in VolumeMounts)
                {
                    writer.WriteObjectValue(item, options);
                }
                writer.WriteEndArray();
            }
            if (Optional.IsDefined(InheritAppSettingsAndConnectionStrings))
            {
                writer.WritePropertyName("inheritAppSettingsAndConnectionStrings"u8);
                writer.WriteBooleanValue(InheritAppSettingsAndConnectionStrings.Value);
            }
            if (Optional.IsCollectionDefined(EnvironmentVariables))
            {
                writer.WritePropertyName("environmentVariables"u8);
                writer.WriteStartArray();
                foreach (WebAppEnvironmentVariable item in EnvironmentVariables)
                {
                    writer.WriteObjectValue(item, options);
                }
                writer.WriteEndArray();
            }
            if (options.Format != "W" && _additionalBinaryDataProperties != null)
            {
                foreach (var item in _additionalBinaryDataProperties)
                {
                    writer.WritePropertyName(item.Key);
#if NET6_0_OR_GREATER
                    writer.WriteRawValue(item.Value);
#else
                    using (JsonDocument document = JsonDocument.Parse(item.Value))
                    {
                        JsonSerializer.Serialize(writer, document.RootElement);
                    }
#endif
                }
            }
        }
    }
}
