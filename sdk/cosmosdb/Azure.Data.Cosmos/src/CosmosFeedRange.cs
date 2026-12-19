// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Text;
using System.Text.Json;

namespace Azure.Data.Cosmos;

/// <summary>An immutable effective-partition-key interval. Equal bounds represent a point.</summary>
public sealed class CosmosFeedRange
{
    private readonly string _min;
    private readonly string _max;

    internal CosmosFeedRange(string min, string max)
    {
        // Validate whole bytes, not individual hexadecimal digits. Preserve trailing zero bytes
        // in the persisted form, but ignore them when comparing effective partition keys.
        MinInclusive = Convert.ToHexString(Convert.FromHexString(min));
        MaxExclusive = Convert.ToHexString(Convert.FromHexString(max));
        _min = ComparisonKey(MinInclusive);
        _max = ComparisonKey(MaxExclusive);
        if (Compare(_min, _max) > 0)
            throw new FormatException("Feed range minimum exceeds its maximum.");
    }

    internal string MinInclusive { get; }
    internal string MaxExclusive { get; }
    private bool IsPoint => _min == _max;
    private static int Compare(string a, string b) => string.CompareOrdinal(a, b);

    private static string ComparisonKey(string key)
    {
        int length = key.Length;
        while (length >= 2 && key[length - 2] == '0' && key[length - 1] == '0')
            length -= 2;
        return key.Substring(0, length);
    }

    private bool Contains(string key) => IsPoint ? _min == key : Compare(_min, key) <= 0 && Compare(key, _max) < 0;

    /// <summary>Returns whether this range is wholly contained in <paramref name="other"/>.</summary>
    public bool IsSubsetOf(CosmosFeedRange other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return IsPoint ? other.Contains(_min) : !other.IsPoint && Compare(other._min, _min) <= 0 && Compare(_max, other._max) <= 0;
    }

    /// <summary>Tests intersection. Adjacent half-open intervals do not overlap.</summary>
    public bool Overlaps(CosmosFeedRange other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return IsPoint ? other.Contains(_min) : other.IsPoint ? Contains(other._min) : Compare(_min, other._max) < 0 && Compare(other._min, _max) < 0;
    }

    /// <summary>Returns the portable native/Go representation. Persist it alongside the container identity and checkpoint.</summary>
    public override string ToString() => Convert.ToBase64String(Encoding.UTF8.GetBytes(
        $"{{\"Range\":{{\"min\":\"{MinInclusive}\",\"max\":\"{MaxExclusive}\",\"isMinInclusive\":true,\"isMaxInclusive\":false}}}}"));

    /// <summary>Restores a range from its opaque, standard base64 representation.</summary>
    /// <exception cref="FormatException">The input is not a serialized half-open EPK interval.</exception>
    public static CosmosFeedRange Parse(string serialized)
    {
        ArgumentNullException.ThrowIfNull(serialized);
        byte[] bytes = Convert.FromBase64String(serialized);
        if (Convert.ToBase64String(bytes) != serialized)
            throw new FormatException("Noncanonical base64 feed range.");
        try
        {
            // Validate even text in unrecognized extension properties.
            string json = new UTF8Encoding(false, true).GetString(bytes);
            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement range = Required(doc.RootElement, "Range");
            if (Required(range, "isMinInclusive").ValueKind != JsonValueKind.True ||
                Required(range, "isMaxInclusive").ValueKind != JsonValueKind.False)
                throw new FormatException("Expected a half-open feed range.");
            return new CosmosFeedRange(Bound(range, "min"), Bound(range, "max"));
        }
        catch (Exception ex) when (ex is JsonException or DecoderFallbackException)
        {
            throw new FormatException("Invalid serialized feed range.", ex);
        }
    }

    private static string Bound(JsonElement value, string name)
    {
        JsonElement bound = Required(value, name);
        return bound.ValueKind == JsonValueKind.String ? bound.GetString() : throw new FormatException($"Invalid {name} bound.");
    }

    private static JsonElement Required(JsonElement obj, string name)
    {
        JsonElement result = default;
        if (obj.ValueKind == JsonValueKind.Object)
        {
            foreach (JsonProperty property in obj.EnumerateObject())
            {
                if (!property.NameEquals(name)) continue;
                if (result.ValueKind != JsonValueKind.Undefined) throw new FormatException($"Duplicate {name}.");
                result = property.Value;
            }
        }
        return result.ValueKind != JsonValueKind.Undefined ? result : throw new FormatException($"Missing {name}.");
    }
}

/// <summary>The explicitly selected logical key (including hierarchical prefixes), EPK range, or whole container.</summary>
public sealed class CosmosFeedScope
{
    private CosmosFeedScope() { }
    internal bool IsKey { get; private init; }
    internal CosmosPartitionKey Key { get; private init; }
    internal CosmosFeedRange Range { get; private init; }

    /// <summary>Targets every physical partition.</summary>
    public static CosmosFeedScope FullContainer { get; } = new();
    /// <summary>Targets the logical key or hierarchical prefix, retaining its logical identity.</summary>
    public static CosmosFeedScope ForPartitionKey(CosmosPartitionKey partitionKey) => new() { IsKey = true, Key = partitionKey };
    /// <summary>Targets a discovered interval. For a single logical partition use its original key, not a point EPK.</summary>
    public static CosmosFeedScope ForFeedRange(CosmosFeedRange range) => new() { Range = range ?? throw new ArgumentNullException(nameof(range)) };
}