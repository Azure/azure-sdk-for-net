// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Azure.Data.Cosmos;

internal static class CosmosItemJson
{
    internal const string TrimmingMessage = "The default JSON serializer may require members removed by trimming. Use the overload accepting source-generated JsonTypeInfo instead.";
    internal const string DynamicCodeMessage = "The default JSON serializer may require runtime code generation. Use the overload accepting source-generated JsonTypeInfo instead.";
    internal static readonly UTF8Encoding Utf8 = new(false, true);

    internal static void ValidateText(string text, string name, bool required)
    {
        if (required) ArgumentException.ThrowIfNullOrEmpty(text, name);
        if (text == null) return;
        if (text.Contains('\0')) throw new ArgumentException("Value must not contain NUL.", name);
        Utf8.GetByteCount(text);
    }

    [RequiresUnreferencedCode(TrimmingMessage), RequiresDynamicCode(DynamicCodeMessage)]
    internal static byte[] Object<T>(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item is BinaryData raw ? Object(raw) : ValidateObject(JsonSerializer.SerializeToUtf8Bytes(item));
    }

    internal static byte[] Object<T>(T item, JsonTypeInfo<T> typeInfo)
    {
        ArgumentNullException.ThrowIfNull(item);
        return ValidateObject(JsonSerializer.SerializeToUtf8Bytes(item, typeInfo));
    }

    internal static byte[] Object(BinaryData item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return ValidateObject(item.ToMemory().ToArray());
    }

    private static byte[] ValidateObject(byte[] body)
    {
        Utf8.GetCharCount(body);
        using var doc = JsonDocument.Parse(body);
        if (doc.RootElement.ValueKind != JsonValueKind.Object) throw new JsonException("An item must be a JSON object.");
        return body;
    }

    internal static byte[] Encode(Action<Utf8JsonWriter> write)
    {
        var buffer = new ArrayBufferWriter<byte>();
        using (var json = new Utf8JsonWriter(buffer)) write(json);
        return buffer.WrittenSpan.ToArray();
    }
}