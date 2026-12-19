// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Azure.Data.Cosmos.Interop;
using NUnit.Framework;

namespace Azure.Data.Cosmos.Tests;

public class OptionsParityTests
{
    [Test]
    public void ClientSnapshotOwnsCollectionInputsIncludingDeferredRequestSettings()
    {
        string[] regions = { CosmosRegions.WestUS, CosmosRegions.EastUS };
        var headers = new Dictionary<string, string> { ["X-Custom"] = "original" };
        var client = new CosmosClientOptions
        {
            Operation = new() { ExcludedRegions = regions, CustomHeaders = headers },
            Routing = CosmosRoutingStrategy.PreferredRegions(regions),
            ResourceNameValidation = false,
            DiagnosticsVerbosity = CosmosDiagnosticsVerbosity.Detailed,
            DiagnosticsHandler = _ => { },
        };
        var snapshot = client.Snapshot();
        regions[0] = "changed";
        headers.Clear();
        Assert.That(snapshot.Operation.CustomHeaders["x-custom"], Is.EqualTo("original"));
        Assert.That(snapshot.Operation.ExcludedRegions, Is.EqualTo(new[] { "westus", "eastus" }));
        Assert.That(snapshot.Routing.RegionOrder, Is.EqualTo(new[] { "westus", "eastus" }));
        Assert.That(snapshot.DiagnosticsHandler, Is.SameAs(client.DiagnosticsHandler));
        Assert.That(snapshot.DiagnosticsVerbosity, Is.EqualTo(CosmosDiagnosticsVerbosity.Detailed));
        Assert.That(snapshot.ResourceNameValidation, Is.False);
        Assert.That(snapshot.Runtime, Is.Null);
        var empty = new CosmosClientOptions().Snapshot();
        Assert.That(empty.Operation, Is.Null);
        Assert.That(empty.Routing, Is.Null);
        Assert.That(empty.ResourceNameValidation, Is.Null);
    }

    [Test]
    public void ProximityMatchesThePinnedUpstreamDigestForEverySourceAndDestination()
    {
        var regions = CosmosRoutingStrategy.ProximityTo("EaSt\u2003\tUS").RegionOrder;
        Assert.That(regions, Has.Count.EqualTo(96));
        Assert.That(regions.Take(8), Is.EqualTo(new[] { "eastus", "eastus2", "eastus3", "northcentralus", "northeastus5", "centralus", "southeastus5", "canadacentral" }));
        var data = new StringBuilder();
        foreach (string source in regions.OrderBy(s => s, StringComparer.Ordinal))
        {
            var row = CosmosRoutingStrategy.ProximityTo(source).RegionOrder;
            Assert.That(row[0], Is.EqualTo(source));
            Assert.That(row, Is.EquivalentTo(regions));
            data.Append(source).Append('\0');
            foreach (string region in row) data.Append(region).Append('\0');
        }
        Assert.That(Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(data.ToString()))),
            Is.EqualTo("0694969409a58ea7881a88f42ac8626227452f331a48da5976aff07159b06bc6"));
        Assert.That(CosmosRoutingStrategy.ProximityTo(CosmosRegions.GermanyCentral).RegionOrder, Is.Empty);
        Assert.That(CosmosRoutingStrategy.ProximityTo("").RegionOrder, Is.Empty);
        Assert.That(CosmosRoutingStrategy.PreferredRegions("future-region").RegionOrder, Is.EqualTo(new[] { "future-region" }));
    }

    [Test]
    public void InvalidCommonOptionsAreRejectedBeforeNativeAccess()
    {
        var negative = TimeSpan.FromTicks(-1);
        using var arena = new NativeArena();
        NativeMethods.OperationRequest request = default;
        foreach (var options in new CosmosOperationOptions[]
        {
            new() { EndToEndTimeout = negative }, new() { EndpointUnavailabilityTtl = negative },
            new() { ThrottlingRetry = new() { MaxRetryWaitTime = negative } },
            new() { ConsistencyStrategy = (CosmosReadConsistencyStrategy)6 }, new() { PatchStrategy = (CosmosPatchStrategy)4 },
            new() { ThroughputControl = new() { PriorityLevel = (CosmosPriorityLevel)3 } },
            new() { ExcludedRegions = new[] { "" } }, new() { ExcludedRegions = new[] { "bad\0region" } },
        })
        {
            Assert.Catch<ArgumentException>(() => arena.SetOptions(ref request, options));
            Assert.Catch<ArgumentException>(() => new CosmosClientOptions { Operation = options }.Snapshot());
        }
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmosAvailabilityStrategy.Hedging(TimeSpan.Zero));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CosmosClientOptions { DiagnosticsVerbosity = (CosmosDiagnosticsVerbosity)3 }.Snapshot());
        Assert.Throws<ArgumentOutOfRangeException>(() => new CosmosRuntime(new() { CpuRefreshInterval = TimeSpan.FromSeconds(1) - TimeSpan.FromTicks(1) }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CosmosRuntime(new() { CpuRefreshInterval = TimeSpan.FromMinutes(1) + TimeSpan.FromTicks(1) }));
        Assert.Throws<ArgumentException>(() => new CosmosRuntime(new() { ApplicationId = "a\0b" }));
    }

    [TestCase("", "value")]
    [TestCase("bad:name", "value")]
    [TestCase("bad name", "value")]
    [TestCase("é", "value")]
    [TestCase("x-test", "a\r\nb")]
    [TestCase("x-test", "\u007f")]
    [TestCase("x-test", null)]
    public void RejectsInvalidCustomHeaders(string name, string value) => Assert.Catch<ArgumentException>(() =>
        new CosmosOperationOptions { CustomHeaders = new Dictionary<string, string> { [name] = value } }.Validate());

    [Test]
    public void RejectsCaseInsensitiveDuplicatesAndUnpairedSurrogates()
    {
        Assert.Throws<ArgumentException>(() => new CosmosOperationOptions
        {
            CustomHeaders = new Dictionary<string, string> { ["X-CUSTOM"] = "one", ["x-custom"] = "two" },
        }.Validate());
        Assert.Throws<EncoderFallbackException>(() => new CosmosOperationOptions
        {
            CustomHeaders = new Dictionary<string, string> { ["x"] = "\ud800" },
        }.Validate());
    }

    [TestCase(null, true)]
    [TestCase("  YeS  ", true)]
    [TestCase("1", true)]
    [TestCase("ON", true)]
    [TestCase("True", true)]
    [TestCase("", false)]
    [TestCase("0", false)]
    [TestCase("off", false)]
    [TestCase("other", false)]
    public void RuntimeBinarySettingUsesGoEnvironmentSemantics(string value, bool expected) =>
        Assert.That(NativeArena.BinaryEnvironmentDefault(value), Is.EqualTo(expected));

    [Test]
    public void OverridesIncludeExplicitZeroFalseAndEmptyWithoutClobberingOtherFields()
    {
        var options = new CosmosOperationOptions
        {
            ConsistencyStrategy = CosmosReadConsistencyStrategy.Default, PatchStrategy = CosmosPatchStrategy.ClientSide,
            EnableContentResponseOnWrite = false, SessionCapturingDisabled = false,
            MaxFailoverRetryCount = uint.MaxValue, MaxSessionRetryCount = 0, EndToEndTimeout = TimeSpan.Zero,
            EndpointUnavailabilityTtl = TimeSpan.FromTicks(1), ExcludedRegions = Array.Empty<string>(),
            CustomHeaders = new Dictionary<string, string> { ["X-Test"] = "", ["X-Other"] = "α\tβ" },
            BinaryEncoding = new(), ThroughputControl = new() { ThroughputBucket = uint.MaxValue, PriorityLevel = CosmosPriorityLevel.Low },
            ThrottlingRetry = new() { MaxRetryCount = 0, MaxRetryWaitTime = TimeSpan.FromTicks(29999) },
            HedgingEnabled = false, AvailabilityStrategy = CosmosAvailabilityStrategy.Hedging(TimeSpan.FromTicks(1)),
        };
        options.Validate();
        using var arena = new NativeArena();
        var native = new NativeMethods.OperationOptions { QueryPlanMode = 7, MaxSessionRetryCount = -1, MaxThrottleRetryCount = -1 };
        arena.OverlayOperationOptions(ref native, options, binaryFallback: false);
        Assert.That(native.QueryPlanMode, Is.EqualTo(7));
        Assert.That(native.ReadConsistencyStrategy, Is.EqualTo(1));
        Assert.That(native.PatchStrategy, Is.EqualTo(2));
        Assert.That(native.ContentResponseOnWrite, Is.EqualTo(1));
        Assert.That(native.SessionCapturingDisabled, Is.EqualTo(1));
        Assert.That(native.MaxFailoverRetryCount, Is.EqualTo((long)uint.MaxValue));
        Assert.That(native.MaxSessionRetryCount, Is.Zero);
        Assert.That(native.EndToEndTimeoutMilliseconds, Is.EqualTo(1000));
        Assert.That(native.EndpointUnavailabilityTtlMilliseconds, Is.EqualTo(1));
        Assert.That(native.ExcludedRegions, Is.Not.EqualTo(IntPtr.Zero));
        Assert.That(native.ExcludedRegionsLength, Is.EqualTo((nuint)0));
        Assert.That(native.CustomHeadersLength, Is.EqualTo((nuint)2));
        var headers = Enumerable.Range(0, 2).Select(i => Marshal.PtrToStructure<NativeMethods.OptionHeader>(
            native.CustomHeaders + i * Marshal.SizeOf<NativeMethods.OptionHeader>())).ToDictionary(h => Text(h.Name), h => h.Value);
        Assert.That(headers["x-test"].Data, Is.Not.EqualTo(IntPtr.Zero));
        Assert.That(headers["x-test"].Length, Is.EqualTo((nuint)0));
        Assert.That(Text(headers["x-other"]), Is.EqualTo("α\tβ"));
        Assert.That(native.BinaryEncodingEnabled, Is.EqualTo(2));
        Assert.That(native.BinaryEncodingRequestTextResponse, Is.EqualTo(2));
        Assert.That(native.ThroughputBucket, Is.EqualTo((long)uint.MaxValue));
        Assert.That(native.PriorityLevel, Is.EqualTo(2));
        Assert.That(native.MaxThrottleRetryCount, Is.Zero);
        Assert.That(native.MaxThrottleRetryWaitTimeMilliseconds, Is.EqualTo(2));
        Assert.That(native.HedgingEnabled, Is.EqualTo(1));
        Assert.That(native.AvailabilityStrategy, Is.EqualTo(2));
        Assert.That(native.HedgeThresholdMilliseconds, Is.EqualTo(1));

        native = new() { HedgeThresholdMilliseconds = -1, ThroughputBucket = -1 };
        arena.OverlayOperationOptions(ref native, new()
        {
            AvailabilityStrategy = CosmosAvailabilityStrategy.Disabled, CustomHeaders = new Dictionary<string, string>(),
            BinaryEncoding = new() { Disabled = true }, ThroughputControl = new() { ThroughputBucket = 0 },
        }, binaryFallback: true);
        Assert.That(native.AvailabilityStrategy, Is.EqualTo(1));
        Assert.That(native.HedgeThresholdMilliseconds, Is.EqualTo(-1));
        Assert.That(native.ThroughputBucket, Is.Zero);
        Assert.That(native.CustomHeaders, Is.Not.EqualTo(IntPtr.Zero));
        Assert.That(native.CustomHeadersLength, Is.EqualTo((nuint)0));
        Assert.That(native.BinaryEncodingEnabled, Is.EqualTo(1));
        Assert.That(native.BinaryEncodingRequestTextResponse, Is.EqualTo(1));
    }

    [Test]
    public void RequestDriverAndRuntimeUseThePinnedNativeDefaults()
    {
        RequirePinnedDriver();
        using var arena = new NativeArena();
        var request = new NativeMethods.OperationRequest { Options = (nint)1 };
        arena.SetOptions(ref request, null);
        Assert.That(request.Options, Is.EqualTo(IntPtr.Zero));
        arena.SetOptions(ref request, new());
        Assert.That(ReadOptions(request.Options), Is.EqualTo(NativeMethods.OperationOptionsDefault()));
        var empty = arena.DriverConfig(null);
        Assert.That(empty, Is.EqualTo(NativeMethods.DriverOptionsConfigV2Default()));

        var options = new CosmosOperationOptions { EndToEndTimeout = TimeSpan.FromTicks(12345678), ExcludedRegions = new[] { "region-β" } };
        var client = arena.DriverConfig(new() { Routing = CosmosRoutingStrategy.PreferredRegions("westus", "eastus"), Operation = options, ResourceNameValidation = false });
        Assert.That(client.Header.StructSize, Is.EqualTo((nuint)Marshal.SizeOf<NativeMethods.DriverOptionsConfigV2>()));
        Assert.That(client.ResourceNameValidationEnabled, Is.EqualTo(1));
        Assert.That(arena.DriverConfig(new() { ResourceNameValidation = true }).ResourceNameValidationEnabled, Is.EqualTo(2));
        Assert.That(client.PreferredRegionsLength, Is.EqualTo((nuint)2));
        Assert.That(Text(Marshal.PtrToStructure<NativeMethods.StringView>(client.PreferredRegions)), Is.EqualTo("westus"));
        Assert.That(Text(Marshal.PtrToStructure<NativeMethods.StringView>(client.PreferredRegions + Marshal.SizeOf<NativeMethods.StringView>())), Is.EqualTo("eastus"));
        var common = ReadOptions(client.OperationOptions);
        Assert.That(common.EndToEndTimeoutMilliseconds, Is.EqualTo(1234));
        Assert.That(common.MaxFailoverRetryCount, Is.EqualTo(-1));
        Assert.That(common.BinaryEncodingEnabled, Is.Zero);
        Assert.That(Text(Marshal.PtrToStructure<NativeMethods.StringView>(common.ExcludedRegions)), Is.EqualTo("region-β"));

        var runtime = arena.RuntimeConfig(new() { ApplicationId = "orders", CpuRefreshInterval = TimeSpan.FromTicks(12345678), Operation = new() { BinaryEncoding = new() } });
        Assert.That(Text(runtime.UserAgentSuffix), Is.EqualTo("orders"));
        Assert.That(Text(runtime.WrappingSdkIdentifier), Does.StartWith("azsdk-net-Data.Cosmos/"));
        Assert.That(runtime.CpuRefreshIntervalMilliseconds, Is.EqualTo(1234));
        Assert.That(ReadOptions(runtime.OperationOptions).BinaryEncodingRequestTextResponse, Is.EqualTo(2));
        Assert.That(ReadOptions(runtime.OperationOptions).EndToEndTimeoutMilliseconds, Is.EqualTo(-1));
        Assert.That(Marshal.SizeOf<NativeMethods.RuntimeOptions>(), Is.EqualTo(72));
        Assert.That(Marshal.OffsetOf<NativeMethods.RuntimeOptions>(nameof(NativeMethods.RuntimeOptions.OperationOptions)).ToInt32(), Is.EqualTo(64));
    }

    [Test]
    public void RuntimeOwnerDisposalKeepsExistingLeasesUsableButForbidsNewAttachments()
    {
        RequirePinnedDriver();
        using var runtime = new CosmosRuntime(new() { Operation = new() { EndToEndTimeout = TimeSpan.FromSeconds(8) } });
        Assert.That(new CosmosClientOptions { Runtime = runtime }.Snapshot().Runtime, Is.SameAs(runtime));
        using var first = CosmosRuntime.Acquire(runtime, out IntPtr firstHandle);
        using var second = CosmosRuntime.Acquire(runtime, out IntPtr secondHandle);
        Assert.That(secondHandle, Is.EqualTo(firstHandle));
        runtime.Dispose();
        first.Dispose();
        first.Dispose();
        Assert.Throws<ObjectDisposedException>(() => CosmosRuntime.Acquire(runtime, out _));

        using var arena = new NativeArena();
        Assert.That(ResolvedTimeout(secondHandle, 0, 0), Is.EqualTo(8000));
        var client = arena.DriverConfig(new() { Operation = new() { EndToEndTimeout = TimeSpan.FromSeconds(4) } });
        Assert.That(ResolvedTimeout(secondHandle, client.OperationOptions, 0), Is.EqualTo(4000));
        NativeMethods.OperationRequest request = default;
        arena.SetOptions(ref request, new() { EndToEndTimeout = TimeSpan.Zero });
        Assert.That(ResolvedTimeout(secondHandle, client.OperationOptions, request.Options), Is.EqualTo(1000));
    }

    [Test]
    public void DefaultRuntimeIsSharedAcrossConcurrentAcquisitionsAndIsolatedFromExplicitRuntimes()
    {
        RequirePinnedDriver();
        using var isolated = new CosmosRuntime();
        using var isolatedLease = CosmosRuntime.Acquire(isolated, out IntPtr isolatedHandle);
        var handles = new IntPtr[12];
        Parallel.For(0, handles.Length, i => { using var lease = CosmosRuntime.Acquire(null, out handles[i]); });
        using var later = CosmosRuntime.Acquire(null, out IntPtr shared);
        Assert.That(handles, Is.All.EqualTo(shared));
        Assert.That(shared, Is.Not.EqualTo(isolatedHandle));
    }

    private static long ResolvedTimeout(IntPtr runtime, IntPtr client, IntPtr request)
    {
        int status = NativeMethods.OperationOptionsSnapshotCreate(runtime, client, request, out IntPtr snapshot, out long timeout);
        try
        {
            Assert.That(status, Is.Zero);
            Assert.That(snapshot, Is.Not.EqualTo(IntPtr.Zero));
            return timeout;
        }
        finally { NativeMethods.OperationOptionsSnapshotFree(snapshot); }
    }

    private static void RequirePinnedDriver()
    {
        try { Assert.That(NativeCosmosClient.NativeVersion, Is.EqualTo("0.4.0")); }
        catch (DllNotFoundException) { Assert.Ignore("The offline native parity tests require azurecosmosdriver 0.4.0."); }
    }

    private static string Text(NativeMethods.StringView view) => Marshal.PtrToStringUTF8(view.Data, checked((int)view.Length));
    private static NativeMethods.OperationOptions ReadOptions(IntPtr address) => Marshal.PtrToStructure<NativeMethods.OperationOptions>(address);
}