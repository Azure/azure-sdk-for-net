// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Azure.Data.Cosmos;

/// <summary>Manual or autoscale throughput. Set exactly one mode on create or replacement.</summary>
public sealed class CosmosThroughputProperties
{
    /// <summary>Provisioned manual RU/s. Null for an autoscale offer, even when the service reports observed RU/s.</summary>
    [JsonPropertyName("offerThroughput")] public ulong? ManualThroughput { get; init; }
    /// <summary>Autoscale configuration. Null for a manual offer.</summary>
    [JsonPropertyName("offerAutopilotSettings")] public CosmosAutoscaleSettings Autoscale { get; init; }

    internal void Validate()
    {
        if (ManualThroughput.HasValue == (Autoscale != null)) throw new ArgumentException("Set exactly one of ManualThroughput and Autoscale.");
        if (ManualThroughput == 0 || Autoscale?.MaxThroughput == 0) throw new ArgumentOutOfRangeException(nameof(CosmosThroughputProperties), "Throughput must be positive.");
    }
}

/// <summary>Maximum autoscale throughput and optional storage-driven auto-upgrade policy.</summary>
public sealed class CosmosAutoscaleSettings
{
    /// <summary>Maximum provisioned RU/s.</summary>
    [JsonPropertyName("maxThroughput")] public ulong MaxThroughput { get; init; }
    /// <summary>Optional percentage increase. Zero is an explicit 0% policy; null omits the policy.</summary>
    [JsonIgnore] public uint? IncrementPercent { get; init; }

    [JsonInclude, JsonPropertyName("autoUpgradePolicy"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    internal UpgradePolicy AutoUpgradePolicy
    {
        get => IncrementPercent.HasValue ? new() { ThroughputPolicy = new() { IncrementPercent = IncrementPercent } } : null;
        init => IncrementPercent = value?.ThroughputPolicy?.IncrementPercent;
    }

    internal sealed class UpgradePolicy
    {
        [JsonPropertyName("throughputPolicy")] public PercentPolicy ThroughputPolicy { get; init; }
    }

    internal sealed class PercentPolicy
    {
        [JsonPropertyName("incrementPercent")] public uint? IncrementPercent { get; init; }
    }
}

internal sealed class ThroughputOffer
{
    private readonly JsonElement _envelope;
    private ThroughputOffer(JsonElement envelope, CosmosThroughputProperties properties) => (_envelope, Properties) = (envelope, properties);
    internal CosmosThroughputProperties Properties { get; }
    internal string ETag => _envelope.TryGetProperty("_etag", out var etag) ? etag.GetString() : null;

    internal string IdForReplacement()
    {
        if (!_envelope.TryGetProperty("id", out var field) || field.ValueKind != JsonValueKind.String ||
            field.GetString() is not string id || id.Length == 0 || id.Contains('\0')) throw new JsonException("The service returned an invalid offer ID.");
        return id;
    }

    internal static ThroughputOffer Decode(BinaryData data)
    {
        JsonElement envelope = data.ToObjectFromJson(CosmosJsonContext.Default.JsonElement);
        if (envelope.ValueKind != JsonValueKind.Object || !envelope.TryGetProperty("content", out var content) || content.ValueKind != JsonValueKind.Object)
            throw new JsonException("Expected a throughput offer with a content object.");
        var properties = content.Deserialize(CosmosJsonContext.Default.CosmosThroughputProperties);
        if (properties.Autoscale != null) properties = new() { Autoscale = properties.Autoscale }; // Observed RU/s do not select manual mode.
        else if (!properties.ManualThroughput.HasValue) throw new JsonException("Offer content contains neither manual nor autoscale throughput.");
        if (envelope.TryGetProperty("_etag", out var etag) && etag.ValueKind is not (JsonValueKind.String or JsonValueKind.Null)) throw new JsonException("Expected a string offer ETag.");
        return new(envelope, properties);
    }

    internal byte[] ReplaceBody(CosmosThroughputProperties replacement)
    {
        replacement.Validate();
        // Keep every envelope field (including future fields), replacing only content and the offer format version.
        return CosmosItemJson.Encode(json =>
        {
            json.WriteStartObject();
            foreach (JsonProperty field in _envelope.EnumerateObject())
                if (!field.NameEquals("content"u8) && !field.NameEquals("offerVersion"u8)) field.WriteTo(json);
            json.WriteString("offerVersion", "V2");
            json.WritePropertyName("content");
            JsonSerializer.Serialize(json, replacement, CosmosJsonContext.Default.CosmosThroughputProperties);
            json.WriteEndObject();
        });
    }
}