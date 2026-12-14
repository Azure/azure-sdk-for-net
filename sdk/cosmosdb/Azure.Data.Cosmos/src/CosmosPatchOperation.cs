// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Azure.Data.Cosmos;

/// <summary>One immutable instruction in an ordered item patch. Paths are RFC 6901 JSON pointers.</summary>
public sealed class CosmosPatchOperation
{
    private readonly string _op, _path, _from;
    private readonly byte[] _value;

    private CosmosPatchOperation(string op, string path, byte[] value = null, string from = null)
    {
        ValidatePath(path);
        (_op, _path, _value, _from) = (op, path, value, from);
    }

    /// <summary>Adds a JSON value at the path. Values are serialized when the instruction is created.</summary>
    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    public static CosmosPatchOperation Add(string path, object value) => new("add", path, Snapshot(value));
    /// <summary>Adds a value using the supplied JSON metadata.</summary>
#pragma warning disable AZC0014 // The source-generated metadata overload is the Native AOT alternative.
    public static CosmosPatchOperation Add<T>(string path, T value, JsonTypeInfo<T> typeInfo) => new("add", path, JsonSerializer.SerializeToUtf8Bytes(value, typeInfo));
#pragma warning restore AZC0014
    /// <summary>Adds a raw JSON value, or JSON null for a null value.</summary>
    public static CosmosPatchOperation Add(string path, BinaryData value) => new("add", path, Snapshot(value));
    /// <summary>Sets a value, creating the property if necessary.</summary>
    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    public static CosmosPatchOperation Set(string path, object value) => new("set", path, Snapshot(value));
    /// <summary>Sets a value using the supplied JSON metadata.</summary>
#pragma warning disable AZC0014 // The source-generated metadata overload is the Native AOT alternative.
    public static CosmosPatchOperation Set<T>(string path, T value, JsonTypeInfo<T> typeInfo) => new("set", path, JsonSerializer.SerializeToUtf8Bytes(value, typeInfo));
#pragma warning restore AZC0014
    /// <summary>Sets a raw JSON value, or JSON null for a null value.</summary>
    public static CosmosPatchOperation Set(string path, BinaryData value) => new("set", path, Snapshot(value));
    /// <summary>Replaces an existing value.</summary>
    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    public static CosmosPatchOperation Replace(string path, object value) => new("replace", path, Snapshot(value));
    /// <summary>Replaces a value using the supplied JSON metadata.</summary>
#pragma warning disable AZC0014 // The source-generated metadata overload is the Native AOT alternative.
    public static CosmosPatchOperation Replace<T>(string path, T value, JsonTypeInfo<T> typeInfo) => new("replace", path, JsonSerializer.SerializeToUtf8Bytes(value, typeInfo));
#pragma warning restore AZC0014
    /// <summary>Replaces a value with raw JSON, or JSON null for a null value.</summary>
    public static CosmosPatchOperation Replace(string path, BinaryData value) => new("replace", path, Snapshot(value));
    /// <summary>Removes the value at the path.</summary>
    public static CosmosPatchOperation Remove(string path) => new("remove", path);
    /// <summary>Moves the value at <paramref name="from"/> to <paramref name="path"/>.</summary>
    public static CosmosPatchOperation Move(string from, string path)
    {
        ValidatePath(from);
        return new CosmosPatchOperation("move", path, from: from);
    }
    /// <summary>Increments a number by an integer, preserving its integer representation.</summary>
    public static CosmosPatchOperation Increment(string path, long value) => new("incr", path, JsonSerializer.SerializeToUtf8Bytes(value, CosmosJsonContext.Default.Int64));
    /// <summary>Increments a number by a finite floating-point value.</summary>
    public static CosmosPatchOperation Increment(string path, double value)
    {
        if (!double.IsFinite(value)) throw new ArgumentOutOfRangeException(nameof(value));
        string number = value.ToString("R", CultureInfo.InvariantCulture);
        // The driver distinguishes integer and floating-point increments, even for 1 versus 1.0.
        if (number.AsSpan().IndexOfAny('.', 'e', 'E') < 0) number += ".0";
        return new CosmosPatchOperation("incr", path, Encoding.UTF8.GetBytes(number));
    }

    private static void ValidatePath(string path)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        CosmosItemJson.Utf8.GetByteCount(path);
        if (path[0] != '/') throw new ArgumentException("A patch path must start with '/'.", nameof(path));
        for (int i = 0; i < path.Length; i++)
            if (path[i] == '~' && (++i == path.Length || path[i] is not ('0' or '1')))
                throw new ArgumentException("A JSON pointer escape must be ~0 or ~1.", nameof(path));
    }

    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    private static byte[] Snapshot(object value) => value is BinaryData raw ? Snapshot(raw) : JsonSerializer.SerializeToUtf8Bytes(value);

    private static byte[] Snapshot(BinaryData raw)
    {
        if (raw == null) return "null"u8.ToArray();
        byte[] copy = raw.ToMemory().ToArray();
        CosmosItemJson.Utf8.GetCharCount(copy);
        using var doc = JsonDocument.Parse(copy);
        return copy;
    }

    internal static byte[] Encode(IReadOnlyList<CosmosPatchOperation> operations)
    {
        ArgumentNullException.ThrowIfNull(operations);
        if (operations.Count == 0) throw new ArgumentException("A patch needs at least one operation.", nameof(operations));
        return CosmosItemJson.Encode(json =>
        {
            json.WriteStartObject();
            json.WriteStartArray("operations");
            foreach (var operation in operations)
            {
                ArgumentNullException.ThrowIfNull(operation);
                json.WriteStartObject();
                json.WriteString("op", operation._op);
                json.WriteString("path", operation._path);
                if (operation._from != null) json.WriteString("from", operation._from);
                if (operation._value != null)
                {
                    json.WritePropertyName("value");
                    json.WriteRawValue(operation._value, skipInputValidation: true);
                }
                json.WriteEndObject();
            }
            json.WriteEndArray();
            json.WriteEndObject();
        });
    }
}