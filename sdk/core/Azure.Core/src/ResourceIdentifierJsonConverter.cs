// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Azure.Core
{
    internal class ResourceIdentifierJsonConverter : JsonConverter<ResourceIdentifier>
    {
        public override ResourceIdentifier Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null!;
            }

            string? value = reader.GetString();
            return value == null ? null! : new ResourceIdentifier(value);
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
