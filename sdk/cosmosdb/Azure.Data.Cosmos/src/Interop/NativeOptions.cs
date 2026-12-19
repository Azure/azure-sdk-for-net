// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Reflection;
using View = Azure.Data.Cosmos.Interop.NativeMethods.StringView;

namespace Azure.Data.Cosmos.Interop;

internal sealed unsafe partial class NativeArena
{
    internal void SetOptions(ref NativeMethods.OperationRequest request, CosmosOperationOptions options) =>
        request.Options = BuildOperationOptions(options);

    // Shared by request, account and runtime construction. Never initialize OperationOptions with default(T):
    // retry counts, durations, throughput bucket and hedge threshold use negative inherit sentinels.
    private IntPtr BuildOperationOptions(CosmosOperationOptions options, bool? binaryFallback = null)
    {
        if (options == null && binaryFallback == null) return IntPtr.Zero;
        options?.Validate();
        var data = (NativeMethods.OperationOptions*)Alloc(sizeof(NativeMethods.OperationOptions));
        *data = NativeMethods.OperationOptionsDefault();
        OverlayOperationOptions(ref *data, options, binaryFallback);
        return (IntPtr)data;
    }

    internal void OverlayOperationOptions(ref NativeMethods.OperationOptions native, CosmosOperationOptions options, bool? binaryFallback = null)
    {
        bool? binary = options?.BinaryEncoding is { } encoding ? !encoding.Disabled : binaryFallback;
        if (binary.HasValue)
        {
            native.BinaryEncodingEnabled = Bool(binary.Value);
            native.BinaryEncodingRequestTextResponse = Bool(binary.Value);
        }
        if (options == null) return;
        if (options.ConsistencyStrategy != CosmosReadConsistencyStrategy.Unset) native.ReadConsistencyStrategy = (int)options.ConsistencyStrategy;
        if (options.PatchStrategy != CosmosPatchStrategy.Unset) native.PatchStrategy = (int)options.PatchStrategy;
        if (options.EnableContentResponseOnWrite is bool content) native.ContentResponseOnWrite = Bool(content);
        if (options.SessionCapturingDisabled is bool session) native.SessionCapturingDisabled = Bool(session);
        if (options.MaxFailoverRetryCount is uint failovers) native.MaxFailoverRetryCount = failovers;
        if (options.MaxSessionRetryCount is uint retries) native.MaxSessionRetryCount = retries;
        if (options.EndToEndTimeout is TimeSpan timeout)
            native.EndToEndTimeoutMilliseconds = CosmosOperationOptions.Milliseconds(timeout, nameof(options.EndToEndTimeout), 1000);
        if (options.EndpointUnavailabilityTtl is TimeSpan ttl)
            native.EndpointUnavailabilityTtlMilliseconds = CosmosOperationOptions.Milliseconds(ttl, nameof(options.EndpointUnavailabilityTtl));
        if (options.ThroughputControl is { } throughput)
        {
            if (throughput.ThroughputBucket is uint bucket) native.ThroughputBucket = bucket;
            if (throughput.PriorityLevel != CosmosPriorityLevel.Unset) native.PriorityLevel = (int)throughput.PriorityLevel;
        }
        if (options.ThrottlingRetry is { } throttling)
        {
            if (throttling.MaxRetryCount is uint count) native.MaxThrottleRetryCount = count;
            if (throttling.MaxRetryWaitTime is TimeSpan wait)
                native.MaxThrottleRetryWaitTimeMilliseconds = CosmosOperationOptions.Milliseconds(wait, nameof(throttling.MaxRetryWaitTime));
        }
        if (options.HedgingEnabled is bool hedge) native.HedgingEnabled = Bool(hedge);
        if (options.AvailabilityStrategy is { } availability)
        {
            if (availability.Threshold is TimeSpan threshold)
            {
                native.AvailabilityStrategy = 2;
                native.HedgeThresholdMilliseconds = CosmosOperationOptions.Milliseconds(threshold, nameof(availability.Threshold));
            }
            else native.AvailabilityStrategy = 1;
        }
        if (options.ExcludedRegions is { } excluded)
        {
            native.ExcludedRegions = RegionViews(excluded);
            native.ExcludedRegionsLength = (nuint)excluded.Count;
        }
        if (options.CustomHeaders is { } headers)
        {
            var entries = (NativeMethods.OptionHeader*)Alloc(checked(Math.Max(headers.Count, 1) * sizeof(NativeMethods.OptionHeader)));
            int i = 0;
            foreach ((string name, string value) in headers)
                entries[i++] = new() { Name = String(name.ToLowerInvariant()), Value = RequiredView(value) };
            native.CustomHeaders = (IntPtr)entries;
            native.CustomHeadersLength = (nuint)headers.Count;
        }
    }

    // A non-null zero-length view denotes an empty string, not a missing value.
    private View RequiredView(string value) => value.Length == 0 ? new View { Data = (IntPtr)Alloc(1) } : String(value);

    private IntPtr RegionViews(IReadOnlyList<string> regions)
    {
        // A non-null zero-length array clears inherited exclusions.
        var entries = (View*)Alloc(checked(Math.Max(regions.Count, 1) * sizeof(View)));
        for (int i = 0; i < regions.Count; i++) entries[i] = RequiredView(regions[i]);
        return (IntPtr)entries;
    }

    private static sbyte Bool(bool value) => value ? (sbyte)2 : (sbyte)1;

    internal NativeMethods.DriverOptionsConfigV2 DriverConfig(CosmosClientOptions options)
    {
        var config = NativeMethods.DriverOptionsConfigV2Default();
        config.OperationOptions = BuildOperationOptions(options?.Operation);
        if (options?.ResourceNameValidation is bool validate) config.ResourceNameValidationEnabled = Bool(validate);
        if (options?.Routing?.RegionOrder is { Count: > 0 } order)
        {
            config.PreferredRegions = RegionViews(order);
            config.PreferredRegionsLength = (nuint)order.Count;
        }
        return config;
    }

    internal NativeMethods.RuntimeOptions RuntimeConfig(CosmosRuntimeOptions options)
    {
        var config = NativeMethods.RuntimeOptionsDefault();
        config.WrappingSdkIdentifier = String(SdkIdentity.Value);
        if (!string.IsNullOrEmpty(options.ApplicationId)) config.UserAgentSuffix = String(options.ApplicationId);
        if (options.CpuRefreshInterval is TimeSpan interval)
            config.CpuRefreshIntervalMilliseconds = (ulong)(interval.Ticks / TimeSpan.TicksPerMillisecond);
        // A runtime always establishes the text-response convention; higher layers never fill in an inherited flag.
        config.OperationOptions = BuildOperationOptions(options.Operation,
            BinaryEnvironmentDefault(Environment.GetEnvironmentVariable("AZURE_COSMOS_BINARY_ENCODING_ENABLED")));
        return config;
    }

    internal static bool BinaryEnvironmentDefault(string value) => value == null || value.Trim().ToLowerInvariant() is "1" or "true" or "yes" or "on";

    private static class SdkIdentity
    {
        internal static readonly string Value = "azsdk-net-Data.Cosmos/" +
            typeof(CosmosRuntime).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion.Split('+')[0];
    }
}

internal sealed unsafe partial class NativeCosmosClient
{
    // On success the caller owns the returned driver options. The native builder copies every arena-backed view.
    internal static IntPtr BuildPublicDriverOptions(IntPtr account, CosmosClientOptions options)
    {
        using var arena = new NativeArena();
        var config = arena.DriverConfig(options);
        int status = NativeMethods.DriverOptionsBuildV2(account, ref config, out IntPtr result);
        if (status != NativeMethods.StatusSuccess && result != IntPtr.Zero) NativeMethods.DriverOptionsFree(result);
        ThrowIfFailed(status, IntPtr.Zero, "cosmos_driver_options_build_v2");
        return result != IntPtr.Zero ? result : throw new InvalidOperationException("Driver options build returned no handle.");
    }

    internal static IntPtr BuildPublicRuntime(CosmosRuntimeOptions options)
    {
        ValidateNativeVersion(); // Must precede even a by-value default-struct ABI call.
        using var arena = new NativeArena();
        var config = arena.RuntimeConfig(options);
        int status = NativeMethods.RuntimeBuild((IntPtr)(&config), out IntPtr result, out IntPtr error);
        if (status != NativeMethods.StatusSuccess && result != IntPtr.Zero) NativeMethods.RuntimeFree(result);
        ThrowIfFailed(status, error, "cosmos_runtime_build");
        return result != IntPtr.Zero ? result : throw new InvalidOperationException("Runtime build returned no handle.");
    }
}