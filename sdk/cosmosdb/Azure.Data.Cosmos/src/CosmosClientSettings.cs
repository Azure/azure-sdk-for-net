// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using Azure.Core;
using Microsoft.Extensions.Configuration;

namespace Azure.Data.Cosmos;

public partial class CosmosClient
{
    /// <summary>Creates a lazy account client from bound Azure client settings.</summary>
    /// <param name="settings">The endpoint, exactly one credential, and optional client defaults.</param>
    [Experimental("SCME0002")]
    public CosmosClient(CosmosClientSettings settings)
        : this((settings ?? throw new ArgumentNullException(nameof(settings))).Endpoint,
            settings.GetAccountKey(), settings.CredentialProvider as TokenCredential, settings.Options) { }
}

/// <summary>Configuration for a Cosmos account client. Bind using GetAzureClientSettings or the host registration extensions.</summary>
[Experimental("SCME0002")]
public sealed class CosmosClientSettings : ClientSettings
{
    /// <summary>Creates settings that also support assigning a credential provider directly.</summary>
    public CosmosClientSettings()
    {
        // The inherited CredentialProvider setter only works when Credential is non-null.
        Credential = new CredentialSettings(null);
    }

    /// <summary>The absolute Cosmos DB account endpoint.</summary>
    public Uri Endpoint { get; set; }

    /// <summary>Client defaults. Supply a runtime or diagnostics handler in code, not configuration.</summary>
    public CosmosClientOptions Options { get; set; }

    /// <inheritdoc />
    protected override void BindCore(IConfigurationSection section)
    {
        // ClientSettings.Bind only populates a null Credential. Bind our empty default as well.
        if (CredentialProvider == null && Credential?.Key == null && Credential?.CredentialSource == null)
            Credential = new CredentialSettings(section.GetSection(nameof(Credential)));

        IConfigurationSection endpoint = section.GetSection(nameof(Endpoint));
        if (endpoint.Value != null)
        {
            if (!Uri.TryCreate(endpoint.Value, UriKind.Absolute, out Uri uri)) throw Invalid(endpoint);
            Endpoint = uri;
        }

        IConfigurationSection options = section.GetSection(nameof(Options));
        if (!options.Exists()) return;
        CheckKeys(options, "DiagnosticsVerbosity", "ResourceNameValidation", "Routing", "Operation");
        Options = new CosmosClientOptions
        {
            DiagnosticsVerbosity = EnumValue<CosmosDiagnosticsVerbosity>(options, "DiagnosticsVerbosity"),
            ResourceNameValidation = Value<bool>(options, "ResourceNameValidation"),
            Routing = ReadRouting(options.GetSection("Routing")),
            Operation = ReadOperation(options.GetSection("Operation")),
        };
    }

    internal string GetAccountKey()
    {
        string key = Credential?.Key;
        if (CredentialProvider != null)
        {
            if (CredentialProvider is not TokenCredential)
                throw new InvalidOperationException("Cosmos requires an Azure.Core.TokenCredential token provider.");
            if (!string.IsNullOrEmpty(key))
                throw new InvalidOperationException("Specify either an account key or a token credential, not both.");
            return null;
        }

        if (string.IsNullOrWhiteSpace(key) || (!string.IsNullOrEmpty(Credential.CredentialSource) &&
            !string.Equals(Credential.CredentialSource, "ApiKeyCredential", StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Configure a resolved token credential or an ApiKeyCredential with a key.");
        return key;
    }

    private static CosmosRoutingStrategy ReadRouting(IConfigurationSection section)
    {
        if (!section.Exists()) return null;
        CheckKeys(section, "PreferredRegions", "ProximityTo");
        string[] regions = Regions(section.GetSection("PreferredRegions"));
        string proximity = section["ProximityTo"];
        if (regions != null && proximity == null) return CosmosRoutingStrategy.PreferredRegions(regions);
        if (regions == null && !string.IsNullOrWhiteSpace(proximity)) return CosmosRoutingStrategy.ProximityTo(proximity);
        throw Invalid(section);
    }

    private static CosmosOperationOptions ReadOperation(IConfigurationSection section)
    {
        if (!section.Exists()) return null;
        CheckKeys(section, "ConsistencyStrategy", "EnableContentResponseOnWrite", "ExcludedRegions", "EndToEndTimeout",
            "PatchStrategy", "SessionCapturingDisabled", "MaxFailoverRetryCount", "MaxSessionRetryCount",
            "EndpointUnavailabilityTtl", "CustomHeaders", "BinaryEncoding", "ThroughputControl", "ThrottlingRetry",
            "HedgingEnabled", "AvailabilityStrategy");

        IConfigurationSection throttle = section.GetSection("ThrottlingRetry");
        IConfigurationSection throughput = section.GetSection("ThroughputControl");
        IConfigurationSection binary = section.GetSection("BinaryEncoding");
        CheckKeys(throttle, "MaxRetryCount", "MaxRetryWaitTime");
        CheckKeys(throughput, "ThroughputBucket", "PriorityLevel");
        CheckKeys(binary, "Disabled");
        IConfigurationSection headers = section.GetSection("CustomHeaders");
        if (headers.Value != null) throw Invalid(headers);

        // Leave absent groups and nullable fields unset. Zero and false are explicit native overrides.
        return new CosmosOperationOptions
        {
            ConsistencyStrategy = EnumValue<CosmosReadConsistencyStrategy>(section, "ConsistencyStrategy"),
            EnableContentResponseOnWrite = Value<bool>(section, "EnableContentResponseOnWrite"),
            ExcludedRegions = Regions(section.GetSection("ExcludedRegions")),
            EndToEndTimeout = Value<TimeSpan>(section, "EndToEndTimeout"),
            PatchStrategy = EnumValue<CosmosPatchStrategy>(section, "PatchStrategy"),
            SessionCapturingDisabled = Value<bool>(section, "SessionCapturingDisabled"),
            MaxFailoverRetryCount = Value<uint>(section, "MaxFailoverRetryCount"),
            MaxSessionRetryCount = Value<uint>(section, "MaxSessionRetryCount"),
            EndpointUnavailabilityTtl = Value<TimeSpan>(section, "EndpointUnavailabilityTtl"),
            CustomHeaders = headers.Exists() ? headers.GetChildren().ToDictionary(h => h.Key, h => h.Value ?? throw Invalid(h)) : null,
            BinaryEncoding = binary.Exists() ? new() { Disabled = Value<bool>(binary, "Disabled") ?? throw Invalid(binary) } : null,
            ThroughputControl = throughput.Exists() ? new()
            {
                ThroughputBucket = Value<uint>(throughput, "ThroughputBucket"),
                PriorityLevel = EnumValue<CosmosPriorityLevel>(throughput, "PriorityLevel"),
            } : null,
            ThrottlingRetry = throttle.Exists() ? new()
            {
                MaxRetryCount = Value<uint>(throttle, "MaxRetryCount"),
                MaxRetryWaitTime = Value<TimeSpan>(throttle, "MaxRetryWaitTime"),
            } : null,
            HedgingEnabled = Value<bool>(section, "HedgingEnabled"),
            AvailabilityStrategy = ReadAvailability(section.GetSection("AvailabilityStrategy")),
        };
    }

    private static CosmosAvailabilityStrategy ReadAvailability(IConfigurationSection section)
    {
        if (!section.Exists()) return null;
        CheckKeys(section, "Disabled", "HedgeThreshold");
        bool? disabled = Value<bool>(section, "Disabled");
        TimeSpan? threshold = Value<TimeSpan>(section, "HedgeThreshold");
        if (disabled == true && threshold == null) return CosmosAvailabilityStrategy.Disabled;
        if (disabled == null && threshold > TimeSpan.Zero) return CosmosAvailabilityStrategy.Hedging(threshold.Value);
        throw Invalid(section);
    }

    private static string[] Regions(IConfigurationSection section)
    {
        if (!section.Exists()) return null;
        if (section.Value != null) throw Invalid(section);
        return section.GetChildren().Select((child, index) =>
            child.Key == index.ToString(CultureInfo.InvariantCulture) && !string.IsNullOrWhiteSpace(child.Value)
                ? child.Value : throw Invalid(child)).ToArray();
    }

    private static T? Value<T>(IConfigurationSection section, string name) where T : struct, IParsable<T>
    {
        IConfigurationSection field = section.GetSection(name);
        if (!field.Exists()) return null;
        if (!T.TryParse(field.Value, CultureInfo.InvariantCulture, out T value)) throw Invalid(field);
        return value;
    }

    private static T EnumValue<T>(IConfigurationSection section, string name) where T : struct, Enum
    {
        IConfigurationSection field = section.GetSection(name);
        if (!field.Exists()) return default;
        if (!Enum.TryParse(field.Value, true, out T value) || !Enum.IsDefined(value)) throw Invalid(field);
        return value;
    }

    private static void CheckKeys(IConfigurationSection section, params string[] allowed)
    {
        if (section.Value != null) throw Invalid(section);
        foreach (IConfigurationSection child in section.GetChildren())
        {
            if (!allowed.Contains(child.Key, StringComparer.OrdinalIgnoreCase)) throw Invalid(child);
        }
    }

    private static InvalidOperationException Invalid(IConfigurationSection section) =>
        new($"Invalid or unsupported Cosmos configuration at '{section.Path}'.");
}