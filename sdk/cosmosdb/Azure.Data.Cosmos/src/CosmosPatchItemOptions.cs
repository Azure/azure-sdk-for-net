// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;

namespace Azure.Data.Cosmos;

/// <summary>How the driver executes a patch.</summary>
public enum CosmosPatchStrategy
{
    /// <summary>Inherit the configured driver strategy.</summary>
    Unset = 0,
    /// <summary>Let the driver choose between server PATCH and client-side read-modify-write.</summary>
    Auto = 1,
    /// <summary>Use client-side read-modify-write.</summary>
    ClientSide = 2,
    /// <summary>Send PATCH directly to the service, subject to its instruction limits.</summary>
    ServerSide = 3,
}

/// <summary>Execution and bounded duplicate-suppression settings for a patch.</summary>
/// <remarks>Tracked client-side patches may add the reserved <c>_azsdkPatchTracking</c> property to the item.</remarks>
public sealed class CosmosPatchItemOptions : CosmosItemOptions
{
    /// <summary>Patch-specific strategy override. Unset inherits the common operation or driver setting.</summary>
    public CosmosPatchStrategy Strategy { get; init; }
    /// <summary>Maximum client-side attempts (1–255); null inherits.</summary>
    public int? MaxAttempts { get; init; }
    /// <summary>Stable identity for retries of the same logical patch; null lets the driver generate one when needed.</summary>
    public Guid? TrackingId { get; init; }
    /// <summary>Maximum retained tracking entries (1–65535); null inherits. Capacity pressure may evict entries early.</summary>
    public int? TrackingCapacity { get; init; }
    /// <summary>Retention, floored to whole seconds and clamped to 1–4294967295 seconds. Null inherits.</summary>
    public TimeSpan? TrackingRetention { get; init; }

    internal uint RetentionSeconds => TrackingRetention is TimeSpan duration
        ? (uint)Math.Clamp(duration.Ticks / TimeSpan.TicksPerSecond, 1L, uint.MaxValue) : 0;

    internal void ValidatePatch()
    {
        if (!Enum.IsDefined(Strategy)) throw new ArgumentOutOfRangeException(nameof(Strategy));
        if (MaxAttempts is < 1 or > byte.MaxValue) throw new ArgumentOutOfRangeException(nameof(MaxAttempts));
        if (TrackingCapacity is < 1 or > ushort.MaxValue) throw new ArgumentOutOfRangeException(nameof(TrackingCapacity));
        if (TrackingRetention < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(TrackingRetention));
    }
}