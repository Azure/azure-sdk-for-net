// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Azure.Data.Cosmos;

/// <summary>SQL text with immutable, JSON-encoded parameter values. Bind values rather than interpolating SQL.</summary>
public sealed class CosmosQuery
{
    internal readonly record struct Parameter(string Name, JsonElement Value);
    private readonly string _text;
    private readonly Parameter[] _parameters;

    /// <summary>Creates a query without parameters.</summary>
    public CosmosQuery(string text) : this(text, Array.Empty<Parameter>()) { }
    private CosmosQuery(string text, Parameter[] parameters) => (_text, _parameters) = (text, parameters);

    /// <summary>Returns a new query with a JSON snapshot of <paramref name="value"/>, replacing an existing name in place.</summary>
    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    public CosmosQuery WithParameter<T>(string name, T value) => new(_text, Bind(_parameters, Snapshot(name, value)));

    /// <summary>Binds a JSON snapshot using the supplied serialization metadata.</summary>
#pragma warning disable AZC0014 // The source-generated metadata overload is the Native AOT alternative.
    public CosmosQuery WithParameter<T>(string name, T value, JsonTypeInfo<T> typeInfo) => new(_text, Bind(_parameters, Snapshot(name, value, typeInfo)));
#pragma warning restore AZC0014

    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    internal static Parameter Snapshot<T>(string name, T value) => new(ValidateName(name), JsonSerializer.SerializeToElement(value));

    internal static Parameter Snapshot<T>(string name, T value, JsonTypeInfo<T> typeInfo) => new(ValidateName(name), JsonSerializer.SerializeToElement(value, typeInfo));

    private static string ValidateName(string name)
    {
        if (string.IsNullOrEmpty(name) || name.Length < 2 || name[0] != '@' || name.Any(c => c == '\0' || char.IsWhiteSpace(c)))
            throw new ArgumentException("Parameter names must start with @ and contain no whitespace or NUL.", nameof(name));
        return name;
    }

    internal static Parameter[] Bind(Parameter[] parameters, Parameter parameter)
    {
        int index = Array.FindIndex(parameters, p => p.Name == parameter.Name);
        Parameter[] copy = new Parameter[index < 0 ? checked(parameters.Length + 1) : parameters.Length];
        parameters.CopyTo(copy, 0);
        copy[index < 0 ? parameters.Length : index] = parameter;
        return copy;
    }

    internal byte[] Encode()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(_text);
        var buffer = new ArrayBufferWriter<byte>();
        using (var json = new Utf8JsonWriter(buffer))
        {
            json.WriteStartObject();
            json.WriteString("query", _text);
            if (_parameters.Length != 0)
            {
                json.WriteStartArray("parameters");
                foreach (Parameter p in _parameters)
                {
                    json.WriteStartObject();
                    json.WriteString("name", p.Name);
                    json.WritePropertyName("value");
                    p.Value.WriteTo(json);
                    json.WriteEndObject();
                }
                json.WriteEndArray();
            }
            json.WriteEndObject();
        }
        return buffer.WrittenSpan.ToArray();
    }
}

/// <summary>Identifies an item by key and ID. A hierarchical prefix can match that ID in multiple partitions.</summary>
public readonly struct CosmosItemIdentity
{
    /// <summary>Creates a key/ID pair.</summary>
    public CosmosItemIdentity(CosmosPartitionKey partitionKey, string id) => (PartitionKey, Id) = (partitionKey, id);
    /// <summary>The complete logical key or prefix.</summary>
    public CosmosPartitionKey PartitionKey { get; }
    /// <summary>The item ID.</summary>
    public string Id { get; }
}

/// <summary>An immutable set of identities or logical partitions, optionally restricted by a scalar predicate.</summary>
public sealed class CosmosReadManySelection
{
    private CosmosReadManySelection(bool partitions, CosmosItemIdentity[] items, string filter, CosmosQuery.Parameter[] parameters)
        => (Partitions, Identities, Filter, Parameters) = (partitions, items, filter, parameters);
    internal bool Partitions { get; }
    internal CosmosItemIdentity[] Identities { get; }
    internal string Filter { get; }
    internal CosmosQuery.Parameter[] Parameters { get; }

    /// <summary>Selects items. An empty selection never reads the container.</summary>
    public static CosmosReadManySelection ForItems(params CosmosItemIdentity[] items) =>
        new(false, items?.ToArray() ?? throw new ArgumentNullException(nameof(items)), null, Array.Empty<CosmosQuery.Parameter>());
    /// <summary>Selects complete partitions or hierarchical prefixes. Missing items are omitted; order is unspecified.</summary>
    public static CosmosReadManySelection ForPartitions(params CosmosPartitionKey[] partitionKeys) =>
        new(true, Array.ConvertAll(partitionKeys, key => new CosmosItemIdentity(key, null)), null, Array.Empty<CosmosQuery.Parameter>());
    /// <summary>Sets the predicate (for example, <c>c.status = @status</c>), without WHERE. Empty clears it.</summary>
    public CosmosReadManySelection WithFilter(string predicate) => new(Partitions, Identities, predicate, Parameters);
    /// <summary>Binds a JSON snapshot to a filter parameter and returns the new selection.</summary>
    [RequiresUnreferencedCode(CosmosItemJson.TrimmingMessage), RequiresDynamicCode(CosmosItemJson.DynamicCodeMessage)]
    public CosmosReadManySelection WithParameter<T>(string name, T value) => new(Partitions, Identities, Filter, CosmosQuery.Bind(Parameters, CosmosQuery.Snapshot(name, value)));
    /// <summary>Binds a filter parameter using the supplied serialization metadata.</summary>
#pragma warning disable AZC0014 // The source-generated metadata overload is the Native AOT alternative.
    public CosmosReadManySelection WithParameter<T>(string name, T value, JsonTypeInfo<T> typeInfo) => new(Partitions, Identities, Filter, CosmosQuery.Bind(Parameters, CosmosQuery.Snapshot(name, value, typeInfo)));
#pragma warning restore AZC0014

    internal void Validate()
    {
        CosmosFeedSettings.ValidateToken(Filter, nameof(Filter));
        if (Parameters.Length != 0 && string.IsNullOrWhiteSpace(Filter)) throw new ArgumentException("Read-many parameters require a filter.");
        foreach (CosmosItemIdentity item in Identities)
        {
            if (!Partitions)
            {
                ArgumentException.ThrowIfNullOrEmpty(item.Id);
                CosmosFeedSettings.ValidateToken(item.Id, nameof(item.Id));
            }
        }
    }
}