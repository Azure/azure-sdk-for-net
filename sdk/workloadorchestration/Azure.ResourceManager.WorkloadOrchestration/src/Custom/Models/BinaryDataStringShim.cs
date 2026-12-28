// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.IO;
using System.Text.Json;

namespace Azure.ResourceManager.WorkloadOrchestration.Models
{
    // Converts between string and BinaryData for obsolete GA 1.0.1 compatibility shims without reflection (AOT-safe).
    internal static class BinaryDataStringShim
    {
        internal static BinaryData FromString(string value)
        {
            if (value == null)
            {
                return null;
            }

            using MemoryStream stream = new MemoryStream();
            using (Utf8JsonWriter writer = new Utf8JsonWriter(stream))
            {
                writer.WriteStringValue(value);
            }

            return BinaryData.FromBytes(stream.ToArray());
        }

        // Required raw-JSON fields need a JSON null token rather than an absent value.
        internal static BinaryData FromRequiredString(string value)
            => FromString(value) ?? BinaryData.FromString("null");

        internal static string ToString(BinaryData value)
        {
            if (value == null)
            {
                return null;
            }

            try
            {
                using JsonDocument document = JsonDocument.Parse(value, ModelSerializationExtensions.JsonDocumentOptions);
                return document.RootElement.ValueKind switch
                {
                    JsonValueKind.Null => null,
                    JsonValueKind.String => document.RootElement.GetString(),
                    _ => document.RootElement.GetRawText(),
                };
            }
            catch (JsonException)
            {
                return value.ToString();
            }
        }
    }
}
