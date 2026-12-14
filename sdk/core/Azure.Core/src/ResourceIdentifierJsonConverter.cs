// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Azure.Core
{
    // System.Text.Json converter for ResourceIdentifier so values that are not
    // valid ARM resource IDs (for example, placeholders) round-trip as plain strings.
    internal class ResourceIdentifierJsonConverter : JsonConverter<ResourceIdentifier>
    {
        public override ResourceIdentifier Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null!;
            }

            return new ResourceIdentifier(reader.GetString()!);
        }

        public override void Write(Utf8JsonWriter writer, ResourceIdentifier value, JsonSerializerOptions options)
        {
            if (value is null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(value.ToString());
            }
        }
    }
}
