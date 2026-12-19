// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Azure.Data.Cosmos;

/// <summary>Read strategy, not the consistency level configured on the account.</summary>
public enum CosmosReadConsistencyStrategy
{
    /// <summary>Inherit the lower layer's strategy.</summary>
    Unset = 0,
    /// <summary>Use the account's consistency level instead of an inherited strategy.</summary>
    Default = 1,
    /// <summary>Allow stale reads without ordering guarantees.</summary>
    Eventual = 2,
    /// <summary>Read under a session token.</summary>
    Session = 3,
    /// <summary>Request a globally strong read where the account permits it.</summary>
    GlobalStrong = 4,
    /// <summary>Read the latest committed version using a quorum, without the session token lane.</summary>
    LatestCommitted = 5,
}

/// <summary>Service priority for a request.</summary>
public enum CosmosPriorityLevel
{
    /// <summary>Inherit the priority.</summary>
    Unset = 0,
    /// <summary>Use high priority.</summary>
    High = 1,
    /// <summary>Use low priority.</summary>
    Low = 2,
}

/// <summary>Controls binary JSON on the wire. Responses exposed by the SDK are text JSON.</summary>
public sealed class CosmosBinaryEncodingOptions
{
    /// <summary>Disable binary encoding. An explicitly supplied group with this flag false enables binary.</summary>
    public bool Disabled { get; init; }
}

/// <summary>Service throughput controls. The bucket and priority inherit independently.</summary>
public sealed class CosmosThroughputControlOptions
{
    /// <summary>The bucket, including explicit zero. Null inherits.</summary>
    public uint? ThroughputBucket { get; init; }
    /// <summary>The priority of this request.</summary>
    public CosmosPriorityLevel PriorityLevel { get; init; }
}

/// <summary>429 retry budget for each transport invocation, not the whole operation.</summary>
public sealed class CosmosThrottlingRetryOptions
{
    /// <summary>Retries after the initial attempt. Null inherits; zero disables retries.</summary>
    public uint? MaxRetryCount { get; init; }
    /// <summary>Cumulative delay budget. Zero disables waiting. Positive values truncate to milliseconds, with a minimum of one.</summary>
    public TimeSpan? MaxRetryWaitTime { get; init; }
}

/// <summary>An immutable availability strategy for eligible reads. A null strategy inherits.</summary>
public sealed class CosmosAvailabilityStrategy
{
    private CosmosAvailabilityStrategy(TimeSpan? threshold) => Threshold = threshold;

    internal TimeSpan? Threshold { get; }

    /// <summary>Explicitly select the disabled strategy, subject to the driver's master switch.</summary>
    public static CosmosAvailabilityStrategy Disabled { get; } = new(null);

    /// <summary>Start a hedge after a strictly positive threshold. Positive sub-millisecond values use one millisecond.</summary>
    public static CosmosAvailabilityStrategy Hedging(TimeSpan threshold) => threshold > TimeSpan.Zero
        ? new(threshold) : throw new ArgumentOutOfRangeException(nameof(threshold));
}

/// <summary>Overrides for a request, a client's defaults, or a runtime's defaults.</summary>
/// <remarks>Unset fields inherit individually. The driver resolves layers and its environment policies.
/// Collections are copied so that a deferred request cannot observe a caller's later mutations.</remarks>
public sealed class CosmosOperationOptions
{
    private readonly IReadOnlyList<string> _excludedRegions;
    private readonly IReadOnlyDictionary<string, string> _customHeaders;

    /// <summary>Read consistency strategy. Explicit Default differs from Unset.</summary>
    public CosmosReadConsistencyStrategy ConsistencyStrategy { get; init; }
    /// <summary>Whether a write returns the item content. Null inherits.</summary>
    public bool? EnableContentResponseOnWrite { get; init; }
    /// <summary>Regions to avoid. Null inherits; an empty list clears inherited exclusions. The write hub remains a last resort.</summary>
    public IReadOnlyList<string> ExcludedRegions
    {
        get => _excludedRegions;
        init => _excludedRegions = value == null ? null : Array.AsReadOnly(value.ToArray());
    }
    /// <summary>The operation budget, excluding initial account discovery. Null inherits; zero or a positive value below one second uses one second.</summary>
    public TimeSpan? EndToEndTimeout { get; init; }
    /// <summary>Patch strategy. A patch-specific strategy takes precedence.</summary>
    public CosmosPatchStrategy PatchStrategy { get; init; }
    /// <summary>Disable automatic session capture and resolution, not explicit session tokens. Null inherits.</summary>
    public bool? SessionCapturingDisabled { get; init; }
    /// <summary>Maximum region failover retries. Null inherits; zero disables these retries.</summary>
    public uint? MaxFailoverRetryCount { get; init; }
    /// <summary>Maximum session retries. Null inherits; zero disables these retries.</summary>
    public uint? MaxSessionRetryCount { get; init; }
    /// <summary>How long to avoid an unavailable endpoint. Null inherits; zero is explicit. Positive durations use at least one millisecond.</summary>
    public TimeSpan? EndpointUnavailabilityTtl { get; init; }
    /// <summary>Custom HTTP headers. Null inherits; an empty dictionary clears inherited headers. Header names are case-insensitive.</summary>
    public IReadOnlyDictionary<string, string> CustomHeaders
    {
        get => _customHeaders;
        init => _customHeaders = value == null ? null : new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(value, StringComparer.OrdinalIgnoreCase));
    }
    /// <summary>Binary encoding override. Null inherits. Request settings override client settings, then runtime settings.</summary>
    public CosmosBinaryEncodingOptions BinaryEncoding { get; init; }
    /// <summary>Independently inherited throughput bucket and priority.</summary>
    public CosmosThroughputControlOptions ThroughputControl { get; init; }
    /// <summary>Retry limits for throttled requests.</summary>
    public CosmosThrottlingRetryOptions ThrottlingRetry { get; init; }
    /// <summary>Read hedging master switch. Null inherits; the driver's environment override takes precedence.</summary>
    public bool? HedgingEnabled { get; init; }
    /// <summary>Whole-value override for read availability. Null inherits.</summary>
    public CosmosAvailabilityStrategy AvailabilityStrategy { get; init; }

    internal void Validate()
    {
        if (!Enum.IsDefined(ConsistencyStrategy)) throw new ArgumentOutOfRangeException(nameof(ConsistencyStrategy));
        if (!Enum.IsDefined(PatchStrategy)) throw new ArgumentOutOfRangeException(nameof(PatchStrategy));
        if (ThroughputControl != null && !Enum.IsDefined(ThroughputControl.PriorityLevel))
            throw new ArgumentOutOfRangeException(nameof(ThroughputControl.PriorityLevel));
        if (EndToEndTimeout < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(EndToEndTimeout));
        if (EndpointUnavailabilityTtl < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(EndpointUnavailabilityTtl));
        if (ThrottlingRetry?.MaxRetryWaitTime < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(ThrottlingRetry.MaxRetryWaitTime));

        if (ExcludedRegions != null)
        {
            foreach (string region in ExcludedRegions) CosmosItemJson.ValidateText(region, nameof(ExcludedRegions), true);
        }
        if (CustomHeaders != null)
        {
            foreach ((string name, string value) in CustomHeaders)
            {
                if (name.Length == 0 || name.Any(c => !char.IsAsciiLetterOrDigit(c) && !"!#$%&'*+-.^_`|~".Contains(c)))
                    throw new ArgumentException("Custom header names must be HTTP tokens.", nameof(CustomHeaders));
                if (value == null || value.Any(c => (c < ' ' && c != '\t') || c == '\u007f'))
                    throw new ArgumentException("Custom header values cannot be null or contain HTTP control characters.", nameof(CustomHeaders));
                CosmosItemJson.Utf8.GetByteCount(value); // Do not silently replace unpaired UTF-16 surrogates.
            }
        }
    }

    // Use integer ticks: TotalMilliseconds loses precision for large TimeSpan values.
    internal static long Milliseconds(TimeSpan duration, string name, long minimum = 0)
    {
        if (duration < TimeSpan.Zero) throw new ArgumentOutOfRangeException(name);
        return Math.Max(duration.Ticks / TimeSpan.TicksPerMillisecond, Math.Max(minimum, duration == TimeSpan.Zero ? 0 : 1));
    }
}