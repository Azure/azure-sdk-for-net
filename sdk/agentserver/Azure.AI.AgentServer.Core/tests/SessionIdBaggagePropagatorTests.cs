// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Diagnostics;
using Azure.AI.AgentServer.Core.Internal;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using NUnit.Framework;

namespace Azure.AI.AgentServer.Core.Tests;

/// <summary>
/// Unit tests for <see cref="SessionIdBaggagePropagator"/> (plan C1).
/// </summary>
[TestFixture]
public class SessionIdBaggagePropagatorTests
{
    private const string PublicSessionId = "cust-public-01";
    private const string OtherSessionId = "other-value-01";

    [Test]
    public async Task InvokeAsync_ValidHeader_SetsBaggageAndStampsSpanTag()
    {
        var middleware = new SessionIdBaggagePropagator();
        var context = new DefaultHttpContext();
        context.Request.Headers[PlatformHeaders.SessionId] = PublicSessionId;

        using var activity = new Activity("request").Start();
        activity.SetBaggage("x-request-id", "req-123");
        activity.SetBaggage("other-key", "other-val");

        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        Assert.That(activity.GetBaggageItem(PlatformSessionTelemetry.BaggageKey), Is.EqualTo(PublicSessionId));
        Assert.That(activity.GetTagItem(PlatformSessionTelemetry.TagName), Is.EqualTo(PublicSessionId));
        Assert.That(activity.GetBaggageItem("x-request-id"), Is.EqualTo("req-123"));
        Assert.That(activity.GetBaggageItem("other-key"), Is.EqualTo("other-val"));
    }

    [Test]
    public async Task InvokeAsync_ValidHeaderOverConflictingBaggage_OverridesBaggageAndStampsTag()
    {
        var middleware = new SessionIdBaggagePropagator();
        var context = new DefaultHttpContext();
        context.Request.Headers[PlatformHeaders.SessionId] = PublicSessionId;

        using var activity = new Activity("request").Start();
        activity.SetBaggage(PlatformSessionTelemetry.BaggageKey, OtherSessionId);
        activity.SetBaggage("x-request-id", "req-456");

        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        Assert.That(activity.GetBaggageItem(PlatformSessionTelemetry.BaggageKey), Is.EqualTo(PublicSessionId));
        Assert.That(activity.GetTagItem(PlatformSessionTelemetry.TagName), Is.EqualTo(PublicSessionId));
        Assert.That(activity.GetBaggageItem("x-request-id"), Is.EqualTo("req-456"));
    }

    [Test]
    public async Task InvokeAsync_BaggageOnly_PreservesBaggageAndStampsTag()
    {
        var middleware = new SessionIdBaggagePropagator();
        var context = new DefaultHttpContext();

        using var activity = new Activity("request").Start();
        activity.SetBaggage(PlatformSessionTelemetry.BaggageKey, PublicSessionId);

        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        Assert.That(activity.GetBaggageItem(PlatformSessionTelemetry.BaggageKey), Is.EqualTo(PublicSessionId));
        Assert.That(activity.GetTagItem(PlatformSessionTelemetry.TagName), Is.EqualTo(PublicSessionId));
    }

    [TestCase("")]
    [TestCase(" cust-public-01 ")]
    [TestCase("cust-public-01\n")]
    [TestCase("cust\npublic")]
    [TestCase("cust+public")]
    [TestCase("cust-é-01")]
    public async Task InvokeAsync_InvalidHeaderWithValidBaggage_FallsBackToBaggage(string invalidHeader)
    {
        var middleware = new SessionIdBaggagePropagator();
        var context = new DefaultHttpContext();
        context.Request.Headers[PlatformHeaders.SessionId] = invalidHeader;

        using var activity = new Activity("request").Start();
        activity.SetBaggage(PlatformSessionTelemetry.BaggageKey, PublicSessionId);

        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        Assert.That(activity.GetBaggageItem(PlatformSessionTelemetry.BaggageKey), Is.EqualTo(PublicSessionId));
        Assert.That(activity.GetTagItem(PlatformSessionTelemetry.TagName), Is.EqualTo(PublicSessionId));
    }

    [Test]
    public async Task InvokeAsync_TooLongHeader_257Chars_FallsBackToBaggage()
    {
        var middleware = new SessionIdBaggagePropagator();
        var context = new DefaultHttpContext();
        context.Request.Headers[PlatformHeaders.SessionId] = new string('a', 257);

        using var activity = new Activity("request").Start();
        activity.SetBaggage(PlatformSessionTelemetry.BaggageKey, PublicSessionId);

        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        Assert.That(activity.GetBaggageItem(PlatformSessionTelemetry.BaggageKey), Is.EqualTo(PublicSessionId));
        Assert.That(activity.GetTagItem(PlatformSessionTelemetry.TagName), Is.EqualTo(PublicSessionId));
    }

    [Test]
    public async Task InvokeAsync_MaxLengthHeader_256Chars_IsAccepted()
    {
        var maxValid = new string('a', 256);
        var middleware = new SessionIdBaggagePropagator();
        var context = new DefaultHttpContext();
        context.Request.Headers[PlatformHeaders.SessionId] = maxValid;

        using var activity = new Activity("request").Start();

        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        Assert.That(activity.GetBaggageItem(PlatformSessionTelemetry.BaggageKey), Is.EqualTo(maxValid));
        Assert.That(activity.GetTagItem(PlatformSessionTelemetry.TagName), Is.EqualTo(maxValid));
    }

    [Test]
    public async Task InvokeAsync_RepeatedHeader_IgnoredAndFallsBackToBaggage()
    {
        var middleware = new SessionIdBaggagePropagator();
        var context = new DefaultHttpContext();
        context.Request.Headers[PlatformHeaders.SessionId] = new StringValues(new[] { "first-01", "second-02" });

        using var activity = new Activity("request").Start();
        activity.SetBaggage(PlatformSessionTelemetry.BaggageKey, PublicSessionId);

        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        Assert.That(activity.GetBaggageItem(PlatformSessionTelemetry.BaggageKey), Is.EqualTo(PublicSessionId));
        Assert.That(activity.GetTagItem(PlatformSessionTelemetry.TagName), Is.EqualTo(PublicSessionId));
    }

    [Test]
    public async Task InvokeAsync_InvalidIncomingBaggageWithoutHeader_PassesThroughUnmodified()
    {
        var middleware = new SessionIdBaggagePropagator();
        var context = new DefaultHttpContext();

        using var activity = new Activity("request").Start();
        activity.SetBaggage(PlatformSessionTelemetry.BaggageKey, "raw incoming+value");

        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        Assert.That(activity.GetBaggageItem(PlatformSessionTelemetry.BaggageKey), Is.EqualTo("raw incoming+value"));
        Assert.That(activity.GetTagItem(PlatformSessionTelemetry.TagName), Is.EqualTo("raw incoming+value"));
    }

    [Test]
    public async Task InvokeAsync_NeitherHeaderNorBaggage_LeavesBaggageAndTagUnset()
    {
        var middleware = new SessionIdBaggagePropagator();
        var context = new DefaultHttpContext();

        using var activity = new Activity("request").Start();

        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        Assert.That(activity.GetBaggageItem(PlatformSessionTelemetry.BaggageKey), Is.Null);
        Assert.That(activity.GetTagItem(PlatformSessionTelemetry.TagName), Is.Null);
    }

    [Test]
    public async Task InvokeAsync_WhitespaceBaggageWithoutHeader_DoesNotStampTag()
    {
        var middleware = new SessionIdBaggagePropagator();
        var context = new DefaultHttpContext();

        using var activity = new Activity("request").Start();
        activity.SetBaggage(PlatformSessionTelemetry.BaggageKey, "   ");

        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        Assert.That(activity.GetTagItem(PlatformSessionTelemetry.TagName), Is.Null);
    }

    [Test]
    public async Task InvokeAsync_NoCurrentActivity_NoOpAndCallsNext()
    {
        var middleware = new SessionIdBaggagePropagator();
        var context = new DefaultHttpContext();
        context.Request.Headers[PlatformHeaders.SessionId] = PublicSessionId;
        var previous = Activity.Current;
        Activity.Current = null;
        var nextCalled = false;

        try
        {
            await middleware.InvokeAsync(context, _ =>
            {
                nextCalled = true;
                return Task.CompletedTask;
            });
        }
        finally
        {
            Activity.Current = previous;
        }

        Assert.That(nextCalled, Is.True);
    }
}
