// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ComponentModel;
using System.Globalization;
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

// Lets serializers that honour TypeConverter (for example Newtonsoft.Json) treat a
// ResourceIdentifier as its string value instead of evaluating its derived
// properties, which throw for non-ARM values such as "api://...".
internal class ResourceIdentifierTypeConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        => sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
    {
        if (value is string stringValue)
        {
            return new ResourceIdentifier(stringValue);
        }

        return base.ConvertFrom(context, culture, value);
    }

    public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
        => destinationType == typeof(string) || base.CanConvertTo(context, destinationType);

    public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
    {
        if (destinationType == typeof(string) && value is ResourceIdentifier resourceIdentifier)
        {
            return resourceIdentifier.ToString();
        }

        return base.ConvertTo(context, culture, value, destinationType);
    }
}
}
