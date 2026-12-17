// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Diagnostics;
using Azure.Monitor.OpenTelemetry.Exporter.Internals;
using OpenTelemetry.Trace;
using Xunit;

namespace Azure.Monitor.OpenTelemetry.Exporter.Tests;

public class ApplicationInsightsSamplerTests
{
    [Fact]
    public void VerifyHashAlgorithmCorrectness()
    {
        byte[] testBytes1 = new byte[] // hex string: 8fffffffffffffff0000000000000000
        {
            0x8F, 0xFF, 0xFF, 0xFF,
            0xFF, 0xFF, 0xFF, 0xFF,
            0, 0, 0, 0,
            0, 0, 0, 0,
        };
        byte[] testBytes2 = new byte[] // hex string: 0f1f2f3f4f5f6f7f8f9fafbfcfdfefff
        {
            0x0F, 0x1F, 0x2F, 0x3F,
            0x4F, 0x5F, 0x6F, 0x7F,
            0x8F, 0x9F, 0xAF, 0xBF,
            0xCF, 0xDF, 0xEF, 0xFF,
        };
        ActivityTraceId testId1 = ActivityTraceId.CreateFromBytes(testBytes1);
        ActivityTraceId testId2 = ActivityTraceId.CreateFromBytes(testBytes2);

        ActivityContext parentContext = default;
        SamplingParameters testParams1 = new SamplingParameters(parentContext, testId1, "TestActivity", ActivityKind.Internal);
        SamplingParameters testParams2 = new SamplingParameters(parentContext, testId2, "TestActivity", ActivityKind.Internal);

        // Verify sample ratio: 0
        ApplicationInsightsSampler zeroSampler = new ApplicationInsightsSampler(samplingRatio: 0);
        Assert.Equal(SamplingDecision.RecordOnly, zeroSampler.ShouldSample(testParams1).Decision);
        Assert.Equal(SamplingDecision.RecordOnly, zeroSampler.ShouldSample(testParams2).Decision);

        // Verify sample ratio: 1
        ApplicationInsightsSampler oneSampler = new ApplicationInsightsSampler(samplingRatio: 1);
        Assert.Equal(SamplingDecision.RecordAndSample, oneSampler.ShouldSample(testParams1).Decision);
        Assert.Equal(SamplingDecision.RecordAndSample, oneSampler.ShouldSample(testParams2).Decision);

        // Verify sample ratio: 0.5.
        // Both lowercase trace IDs have sample scores above 0.5.
        ApplicationInsightsSampler ratioSampler = new ApplicationInsightsSampler(samplingRatio: 0.5F);
        Assert.Equal(SamplingDecision.RecordOnly, ratioSampler.ShouldSample(testParams1).Decision);
        Assert.Equal(SamplingDecision.RecordOnly, ratioSampler.ShouldSample(testParams2).Decision);
    }

    [Theory]
    [InlineData("4bf92f3577b34da6a3ce929d0e0e4736", SamplingDecision.RecordAndSample)]
    [InlineData("d2ca5af420cf4fce9004d8d414c62432", SamplingDecision.RecordOnly)]
    public void SamplesUsingOpenTelemetryTraceId(string traceId, SamplingDecision expectedDecision)
    {
        var parameters = new SamplingParameters(
            default,
            ActivityTraceId.CreateFromString(traceId.AsSpan()),
            "TestActivity",
            ActivityKind.Internal);

        var result = new ApplicationInsightsSampler(samplingRatio: 0.5F).ShouldSample(parameters);

        Assert.Equal(expectedDecision, result.Decision);
    }

    [Fact]
    public void ApplicationInsightsSamplerGoodArgs()
    {
        ApplicationInsightsSampler pointFiveSampler = new ApplicationInsightsSampler(samplingRatio: 0.5F);
        Assert.NotNull(pointFiveSampler);

        ApplicationInsightsSampler zeroSampler = new ApplicationInsightsSampler(samplingRatio: 0F);
        Assert.NotNull(zeroSampler);

        ApplicationInsightsSampler oneSampler = new ApplicationInsightsSampler(samplingRatio: 1F);
        Assert.NotNull(oneSampler);
    }

    [Fact]
    public void ApplicationInsightsSamplerBadArgs()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ApplicationInsightsSampler(samplingRatio: -2F));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ApplicationInsightsSampler(samplingRatio: 2F));
    }

    [Fact]
    public void GetDescriptionMatchesSpec()
    {
        var expectedDescription = "ApplicationInsightsSampler{0.5}";
        Assert.Equal(expectedDescription, new ApplicationInsightsSampler(samplingRatio: 0.5F).Description);
    }

    [Fact]
    public void SampledInSpanCarriesSampleRateWhenRatioIsBelowOne()
    {
        // The lowercase trace ID's score is below 0.5.
        var traceId = ActivityTraceId.CreateFromString("4bf92f3577b34da6a3ce929d0e0e4736".AsSpan());
        var parameters = new SamplingParameters(default, traceId, "TestActivity", ActivityKind.Internal);

        var result = new ApplicationInsightsSampler(samplingRatio: 0.5F).ShouldSample(parameters);

        Assert.Equal(SamplingDecision.RecordAndSample, result.Decision);
        var attribute = Assert.Single(result.Attributes);
        Assert.Equal(SemanticConventions.AttributeMicrosoftSampleRate, attribute.Key);
        Assert.Equal(50.0, attribute.Value);
    }

    [Fact]
    public void SampledInSpanCarriesNoSampleRateWhenRatioIsOne()
    {
        var parameters = new SamplingParameters(default, ActivityTraceId.CreateRandom(), "TestActivity", ActivityKind.Internal);

        var result = new ApplicationInsightsSampler(samplingRatio: 1F).ShouldSample(parameters);

        Assert.Equal(SamplingDecision.RecordAndSample, result.Decision);
        Assert.Empty(result.Attributes);
    }
}
