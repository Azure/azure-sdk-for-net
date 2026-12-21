// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.IO;
using System.Text;
using System.Text.Json;

namespace Azure.AI.VoiceLive.Telemetry
{
    internal static class VoiceLiveTraceContent
    {
        internal static string GetToolDefinitions(JsonElement tools)
        {
            using var buffer = new MemoryStream();
            using (var writer = new Utf8JsonWriter(buffer))
            {
                WriteToolDefinitions(writer, tools);
            }
            return Encoding.UTF8.GetString(buffer.GetBuffer(), 0, (int)buffer.Length);
        }

        internal static string GetMessageContent(JsonElement message)
        {
            foreach (JsonProperty property in message.EnumerateObject())
            {
                if (HasToolDefinitions(property))
                    return FilterMessageContent(message);
            }
            return message.GetRawText();
        }

        private static bool HasToolDefinitions(JsonProperty property) =>
            (property.NameEquals("session"u8) || property.NameEquals("response"u8)) &&
            property.Value.ValueKind == JsonValueKind.Object &&
            property.Value.TryGetProperty("tools"u8, out _);

        private static string FilterMessageContent(JsonElement message)
        {
            using var buffer = new MemoryStream();
            using (var writer = new Utf8JsonWriter(buffer))
            {
                writer.WriteStartObject();
                foreach (JsonProperty property in message.EnumerateObject())
                {
                    if (!HasToolDefinitions(property))
                    {
                        property.WriteTo(writer);
                        continue;
                    }

                    writer.WriteStartObject(property.Name);
                    foreach (JsonProperty field in property.Value.EnumerateObject())
                    {
                        if (!field.NameEquals("tools"u8))
                        {
                            field.WriteTo(writer);
                        }
                        else if (field.Value.ValueKind == JsonValueKind.Array)
                        {
                            writer.WritePropertyName("tools"u8);
                            WriteToolDefinitions(writer, field.Value);
                        }
                    }
                    writer.WriteEndObject();
                }
                writer.WriteEndObject();
            }
            return Encoding.UTF8.GetString(buffer.GetBuffer(), 0, (int)buffer.Length);
        }

        private static void WriteToolDefinitions(Utf8JsonWriter writer, JsonElement tools)
        {
            writer.WriteStartArray();
            foreach (JsonElement tool in tools.EnumerateArray())
            {
                if (tool.ValueKind != JsonValueKind.Object ||
                    !tool.TryGetProperty("type"u8, out JsonElement type) ||
                    type.ValueKind != JsonValueKind.String)
                {
                    continue;
                }

                // Project known fields instead of copying a wire definition, including for new tool types.
                writer.WriteStartObject();
                writer.WritePropertyName("type"u8);
                type.WriteTo(writer);
                if (type.ValueEquals("mcp"u8))
                {
                    WriteStringProperty(writer, tool, "server_label");
                }
                else if (type.ValueEquals("function"u8))
                {
                    WriteStringProperty(writer, tool, "name");
                    WriteStringProperty(writer, tool, "description");
                    if (tool.TryGetProperty("parameters"u8, out JsonElement parameters))
                    {
                        writer.WritePropertyName("parameters"u8);
                        parameters.WriteTo(writer);
                    }
                }
                writer.WriteEndObject();
            }
            writer.WriteEndArray();
        }

        private static void WriteStringProperty(Utf8JsonWriter writer, JsonElement tool, string name)
        {
            if (tool.TryGetProperty(name, out JsonElement value) && value.ValueKind == JsonValueKind.String)
            {
                writer.WritePropertyName(name);
                value.WriteTo(writer);
            }
        }
    }
}
