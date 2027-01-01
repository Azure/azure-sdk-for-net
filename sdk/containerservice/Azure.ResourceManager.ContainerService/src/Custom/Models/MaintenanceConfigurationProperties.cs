// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ContainerService.Models
{
    // AKS computes maintenanceWindow when maintenanceWindowId is set. Both fields
    // are individually writable in the schema, so ordinary generation echoes the
    // computed schedule from GET into PUT. Omit only that wire field, retaining
    // the complete schedule in persisted JSON and for inline configurations.
    // https://github.com/Azure/azure-sdk-for-net/pull/65886#discussion_r5044938901
    [CodeGenSuppress(nameof(JsonModelWriteCore), typeof(Utf8JsonWriter), typeof(ModelReaderWriterOptions))]
    internal partial class MaintenanceConfigurationProperties
    {
        // A value hook runs after its property name is written. Replace the object
        // writer so the computed schedule's name and value can both be omitted.
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<MaintenanceConfigurationProperties>)this).GetFormatFromOptions(options) : options.Format;
            if (format != "J")
            {
                throw new FormatException($"The model {nameof(MaintenanceConfigurationProperties)} does not support writing '{format}' format.");
            }
            if (Optional.IsCollectionDefined(TimesInWeek))
            {
                writer.WritePropertyName("timeInWeek"u8);
                writer.WriteStartArray();
                foreach (ContainerServiceTimeInWeek item in TimesInWeek)
                {
                    writer.WriteObjectValue(item, options);
                }
                writer.WriteEndArray();
            }
            if (Optional.IsCollectionDefined(NotAllowedTimes))
            {
                writer.WritePropertyName("notAllowedTime"u8);
                writer.WriteStartArray();
                foreach (ContainerServiceTimeSpan item in NotAllowedTimes)
                {
                    writer.WriteObjectValue(item, options);
                }
                writer.WriteEndArray();
            }
            if (Optional.IsDefined(MaintenanceWindowId))
            {
                writer.WritePropertyName("maintenanceWindowId"u8);
                writer.WriteStringValue(MaintenanceWindowId);
            }
            if (Optional.IsDefined(MaintenanceWindow) && (options.Format != "W" || MaintenanceWindowId is null))
            {
                writer.WritePropertyName("maintenanceWindow"u8);
                writer.WriteObjectValue(MaintenanceWindow, options);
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
