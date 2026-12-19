// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;

namespace Azure.Data.Cosmos;

/// <summary>An immutable logical partition key, in container path order.</summary>
/// <remarks>A point operation or batch needs one component per partition-key path, in order.
/// A feed can also use a nonempty prefix. Appending returns a new key and does not change the prefix.</remarks>
/// <example><code>
/// var tenant = new CosmosPartitionKey("Contoso");
/// var key = tenant.Append("Redmond").Append(98052);
/// </code></example>
public sealed class CosmosPartitionKey : IEquatable<CosmosPartitionKey>
{
    // Discriminants of cosmos_partition_key_component_t in the 0.4.0 ABI.
    internal enum Kind : byte { String = 0, Number = 1, Boolean = 2, Null = 3, Undefined = 4 }
    internal readonly record struct Component(Kind Kind, string Text = null, double Number = 0, bool Boolean = false);
    private readonly Component[] _components;

    /// <summary>Creates an unset key. Append components before using it as a logical key.</summary>
    public CosmosPartitionKey() : this(Array.Empty<Component>()) { }

    /// <summary>Creates a string key. The empty string is a value, not an absent key.</summary>
    public CosmosPartitionKey(string value) : this(new[] { StringComponent(value) }) { }

    /// <summary>Creates a finite, double-precision numeric key.</summary>
    public CosmosPartitionKey(double value) : this(new[] { NumberComponent(value) }) { }

    /// <summary>Creates a Boolean key.</summary>
    public CosmosPartitionKey(bool value) : this(new[] { new Component(Kind.Boolean, Boolean: value) }) { }

    private CosmosPartitionKey(Component[] components) => _components = components;

    /// <summary>No key was supplied (zero components).</summary>
    public static CosmosPartitionKey Unset { get; } = new();
    /// <summary>One undefined component: the item has no property at this path.</summary>
    public static CosmosPartitionKey None { get; } = Unset.AppendNone();
    /// <summary>One JSON null component: the property exists and its value is null.</summary>
    public static CosmosPartitionKey Null { get; } = Unset.AppendNull();
    /// <summary>The number of path components in the key.</summary>
    public int Count => _components.Length;

    /// <summary>Returns a new key with a string component appended.</summary>
    public CosmosPartitionKey Append(string value) => Append(StringComponent(value));
    /// <summary>Returns a new key with a finite numeric component appended.</summary>
    public CosmosPartitionKey Append(double value) => Append(NumberComponent(value));
    /// <summary>Returns a new key with a Boolean component appended.</summary>
    public CosmosPartitionKey Append(bool value) => Append(new Component(Kind.Boolean, Boolean: value));
    /// <summary>Returns a new key with a JSON null component appended.</summary>
    public CosmosPartitionKey AppendNull() => Append(new Component(Kind.Null));
    /// <summary>Returns a new key with an undefined (missing property) component appended.</summary>
    public CosmosPartitionKey AppendNone() => Append(new Component(Kind.Undefined));

    /// <inheritdoc/>
    public bool Equals(CosmosPartitionKey other) => other != null && _components.AsSpan().SequenceEqual(other._components);
    /// <inheritdoc/>
    public override bool Equals(object obj) => obj is CosmosPartitionKey key && Equals(key);
    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (Component component in _components) hash.Add(component);
        return hash.ToHashCode();
    }

    internal ReadOnlySpan<Component> Components => _components;

    internal static void RequireValue(CosmosPartitionKey partitionKey)
    {
        ArgumentNullException.ThrowIfNull(partitionKey);
        if (partitionKey.Count == 0) throw new ArgumentException("Supply a partition key with at least one component.", nameof(partitionKey));
    }

    private static Component StringComponent(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        CosmosItemJson.Utf8.GetByteCount(value); // Do not silently route a replacement character instead.
        return new Component(Kind.String, Text: value);
    }

    private static Component NumberComponent(double value) => double.IsFinite(value)
        ? new Component(Kind.Number, Number: value)
        : throw new ArgumentOutOfRangeException(nameof(value), "A partition key number must be finite.");

    private CosmosPartitionKey Append(Component component)
    {
        if (Count == 3) throw new InvalidOperationException("A hierarchical partition key has at most three components.");
        return new CosmosPartitionKey([.. _components, component]);
    }
}