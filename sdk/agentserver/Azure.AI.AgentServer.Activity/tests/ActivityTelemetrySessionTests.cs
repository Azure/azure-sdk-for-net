// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Text;
using Azure.AI.AgentServer.Activity.Internal;
using Azure.AI.AgentServer.Core;
using Microsoft.Agents.Builder;
using Microsoft.Agents.Builder.App;
using Microsoft.Agents.Builder.State;
using Microsoft.Agents.Core.Models;
using Microsoft.Agents.Hosting.AspNetCore;
using Microsoft.Agents.Storage;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using NUnit.Framework;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Trace;

namespace Azure.AI.AgentServer.Activity.Tests;

/// <summary>
/// Regression tests verifying Activity protocol telemetry reports the public session ID
/// (header -> incoming baggage -> resolved fallback) while keeping response headers and
/// handler-visible session IDs unchanged (plan AC1–AC3).
/// </summary>
[TestFixture]
[NonParallelizable]
public sealed class ActivityTelemetrySessionTests
{
    private const string SessionBaggageKey = "azure.ai.agentserver.session_id";
    private const string SessionTagName = "microsoft.session.id";
    private const string PublicSessionId = "cust-public-01";
    private const string OtherSessionId = "other-value-01";
    private const string QuerySessionId = "query-session-X";
    private const string NativeEnvSessionId = "wp-native-01";

    private const string InvokeBody =
        """{"type":"invoke","name":"probe","from":{"id":"u1"},"recipient":{"id":"b1"},"conversation":{"id":"c1"},"channelId":"msteams","serviceUrl":"http://localhost:1/","id":"act-invoke-1"}""";

    private const string MessageBody =
        """{"type":"message","text":"hello","from":{"id":"u1"},"recipient":{"id":"b1"},"conversation":{"id":"c1"},"channelId":"msteams","serviceUrl":"http://localhost:1/","id":"act-msg-1"}""";

    [SetUp]
    public void SetUp()
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", null);
        FoundryEnvironment.Reload();
    }

    [TearDown]
    public void TearDown()
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", null);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT", null);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_PROTOCOL", null);
        FoundryEnvironment.Reload();
    }

    private sealed class CapturingInvokeAgent : AgentApplication
    {
        public CapturingInvokeAgent(
            AgentApplicationOptions options,
            TaskCompletionSource<TurnTelemetry> captured,
            ActivitySource childSource,
            ILogger logger) : base(options)
        {
            OnActivity(ActivityTypes.Invoke, async (ITurnContext turnContext, ITurnState _, CancellationToken cancellationToken) =>
            {
                var current = System.Diagnostics.Activity.Current;
                using var child = childSource.StartActivity("agent-child");
                logger.LogInformation("activity-invoke-turn");
                captured.TrySetResult(new TurnTelemetry(
                    current?.GetBaggageItem(SessionBaggageKey),
                    current?.GetTagItem(SessionTagName)?.ToString(),
                    child?.GetBaggageItem(SessionBaggageKey),
                    child?.GetTagItem(SessionTagName)?.ToString(),
                    FoundryAgentRequestContext.Current.SessionId));
                await turnContext.SendActivityAsync(
                    new Microsoft.Agents.Core.Models.Activity
                    {
                        Type = ActivityTypes.InvokeResponse,
                        Value = new InvokeResponse { Status = StatusCodes.Status200OK },
                    },
                    cancellationToken);
            });
        }
    }

    private sealed class CapturingMessageAgent : AgentApplication
    {
        public CapturingMessageAgent(
            AgentApplicationOptions options,
            TaskCompletionSource<TurnTelemetry> captured,
            ActivitySource childSource,
            ILogger logger) : base(options)
        {
            OnActivity(ActivityTypes.Message, (ITurnContext _, ITurnState _, CancellationToken _) =>
            {
                var current = System.Diagnostics.Activity.Current;
                using var child = childSource.StartActivity("queued-child");
                logger.LogInformation("activity-queued-message-turn");
                captured.TrySetResult(new TurnTelemetry(
                    current?.GetBaggageItem(SessionBaggageKey),
                    current?.GetTagItem(SessionTagName)?.ToString(),
                    child?.GetBaggageItem(SessionBaggageKey),
                    child?.GetTagItem(SessionTagName)?.ToString(),
                    FoundryAgentRequestContext.Current.SessionId));
                return Task.CompletedTask;
            });
        }
    }

    private sealed record TurnTelemetry(
        string? CurrentBaggage,
        string? CurrentTag,
        string? ChildBaggage,
        string? ChildTag,
        string? HandlerContextSessionId);

    // ── AC1: query X + header (with and without conflicting baggage), native adapter path ──

    [TestCase(false)]
    [TestCase(true)]
    public async Task AC1_NativeAdapter_QueryAndHeader_TelemetryPublic_ResponseHeaderAndContextQuery(
        bool includeConflictingBaggage)
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        FoundryEnvironment.Reload();

        var childSourceName = $"Test.Activity.AC1.{Guid.NewGuid():N}";
        using var childSource = new ActivitySource(childSourceName);
        var spanCapture = new StoppedSpanCapture();
        using var listener = new ActivityListener
        {
            ShouldListenTo = s => s.Name == ActivityProtocolActivitySource.SourceName
                || s.Name == "Microsoft.AspNetCore"
                || s.Name == childSourceName,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = spanCapture.Record,
        };
        ActivitySource.AddActivityListener(listener);

        var captured = new TaskCompletionSource<TurnTelemetry>(TaskCreationOptions.RunContinuationsAsynchronously);
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton<IStorage, MemoryStorage>();
        builder.AddAgent(sp => new CapturingInvokeAgent(
            sp.GetRequiredService<AgentApplicationOptions>(),
            captured,
            childSource,
            sp.GetRequiredService<ILogger<CapturingInvokeAgent>>()));
        builder.AddFoundryActivity();

        await using var app = builder.Build();
        app.MapFoundryActivity();
        await app.StartAsync();
        try
        {
            var client = app.GetTestClient();
            using var request = new HttpRequestMessage(HttpMethod.Post, $"/activity/messages?agent_session_id={QuerySessionId}")
            {
                Content = new StringContent(InvokeBody, Encoding.UTF8, "application/json"),
            };
            request.Headers.Add(PlatformHeaders.SessionId, PublicSessionId);
            if (includeConflictingBaggage)
            {
                request.Headers.Add("baggage", $"{SessionBaggageKey}={OtherSessionId}");
            }

            using var response = await client.SendAsync(request);
            Assert.That((int)response.StatusCode, Is.LessThan(500));

            // Response header stays operational query X.
            Assert.That(response.Headers.GetValues(PlatformHeaders.SessionId).Single(), Is.EqualTo(QuerySessionId));

            var turn = await captured.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.That(turn.CurrentBaggage, Is.EqualTo(PublicSessionId));
            Assert.That(turn.CurrentTag, Is.EqualTo(PublicSessionId));
            Assert.That(turn.HandlerContextSessionId, Is.EqualTo(NativeEnvSessionId));

            var invokeSpan = await spanCapture.WaitForMatchAsync(
                a => a.Source.Name == ActivityProtocolActivitySource.SourceName,
                TimeSpan.FromSeconds(5));
            Assert.That(invokeSpan.GetTagItem(SessionTagName), Is.EqualTo(PublicSessionId));
            Assert.That(invokeSpan.GetBaggageItem(SessionBaggageKey), Is.EqualTo(PublicSessionId));

            // Parent request span tag and baggage are also public.
            var requestSpan = await spanCapture.WaitForMatchAsync(
                a => a.SpanId == invokeSpan.ParentSpanId,
                TimeSpan.FromSeconds(5));
            Assert.That(requestSpan.GetTagItem(SessionTagName), Is.EqualTo(PublicSessionId));
            Assert.That(requestSpan.GetBaggageItem(SessionBaggageKey), Is.EqualTo(PublicSessionId));
        }
        finally
        {
            await app.StopAsync();
        }
    }

    // ── AC1b: raw MapFoundryActivity(RequestDelegate) route (no invoke_agent span) ──

    [TestCase(false)]
    [TestCase(true)]
    public async Task AC1b_RawRoute_QueryAndHeader_TelemetryPublic_ResponseHeaderQuery(
        bool includeConflictingBaggage)
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        FoundryEnvironment.Reload();

        using var listener = new ActivityListener
        {
            ShouldListenTo = s => s.Name == "Microsoft.AspNetCore",
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
        };
        ActivitySource.AddActivityListener(listener);

        string? handlerBaggage = null;
        string? handlerSpanTag = null;

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddAgentServerCore();
        builder.Services.AddActivityServer();

        await using var app = builder.Build();
        app.UseAgentServerCore();
        ((Microsoft.AspNetCore.Routing.IEndpointRouteBuilder)app).MapFoundryActivity(async ctx =>
        {
            handlerBaggage = System.Diagnostics.Activity.Current?.GetBaggageItem(SessionBaggageKey);
            handlerSpanTag = System.Diagnostics.Activity.Current?.GetTagItem(SessionTagName)?.ToString();
            ctx.Response.StatusCode = StatusCodes.Status200OK;
            await ctx.Response.WriteAsync("ok");
        });
        await app.StartAsync();
        try
        {
            var client = app.GetTestClient();
            using var request = new HttpRequestMessage(HttpMethod.Post, $"/activity/messages?agent_session_id={QuerySessionId}")
            {
                Content = new StringContent(InvokeBody, Encoding.UTF8, "application/json"),
            };
            request.Headers.Add(PlatformHeaders.SessionId, PublicSessionId);
            if (includeConflictingBaggage)
            {
                request.Headers.Add("baggage", $"{SessionBaggageKey}={OtherSessionId}");
            }

            using var response = await client.SendAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Headers.GetValues(PlatformHeaders.SessionId).Single(), Is.EqualTo(QuerySessionId));
            Assert.That(handlerBaggage, Is.EqualTo(PublicSessionId));
            Assert.That(handlerSpanTag, Is.EqualTo(PublicSessionId));
        }
        finally
        {
            await app.StopAsync();
        }
    }

    // ── AC1c: normal message delivery queued (202 Accepted) ──

    [Test]
    public async Task AC1c_QueuedMessageDelivery_202Accepted_QueuedTurnSpansAndLogsCarryPublicSession()
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT", "http://localhost:4318");
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_PROTOCOL", "http/protobuf");
        FoundryEnvironment.Reload();

        var childSourceName = $"Test.Activity.AC1c.{Guid.NewGuid():N}";
        using var childSource = new ActivitySource(childSourceName);
        using var logExporter = new CapturingLogExporter();
        using var otlpHandler = new NoOpOtlpHandler();

        var captured = new TaskCompletionSource<TurnTelemetry>(TaskCreationOptions.RunContinuationsAsynchronously);
        var builder = AgentHost.CreateBuilder();
        builder.WebApplicationBuilder.WebHost.UseTestServer();
        builder.ConfigureTracing(tracing => tracing
            .SetSampler(new AlwaysOnSampler())
            .AddSource("Microsoft.AspNetCore")
            .AddSource(ActivityProtocolActivitySource.SourceName)
            .AddSource(childSourceName));
        builder.Services.ConfigureAll<OtlpExporterOptions>(options =>
        {
            options.Protocol = OtlpExportProtocol.HttpProtobuf;
            options.ExportProcessorType = ExportProcessorType.Simple;
            options.HttpClientFactory = () => new HttpClient(otlpHandler, disposeHandler: false);
        });
        builder.Services.PostConfigure<OpenTelemetryLoggerOptions>(options =>
            options.AddProcessor(new SimpleLogRecordExportProcessor(logExporter)));
        builder.Services.AddSingleton<IStorage, MemoryStorage>();
        builder.AddActivity(sp => new CapturingMessageAgent(
            sp.GetRequiredService<AgentApplicationOptions>(),
            captured,
            childSource,
            sp.GetRequiredService<ILogger<CapturingMessageAgent>>()));

        var host = builder.Build();
        await host.App.StartAsync();
        try
        {
            var client = host.App.GetTestClient();
            using var request = new HttpRequestMessage(HttpMethod.Post, $"/activity/messages?agent_session_id={QuerySessionId}")
            {
                Content = new StringContent(MessageBody, Encoding.UTF8, "application/json"),
            };
            request.Headers.Add(PlatformHeaders.SessionId, PublicSessionId);

            using var response = await client.SendAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Accepted));
            Assert.That(response.Headers.GetValues(PlatformHeaders.SessionId).Single(), Is.EqualTo(QuerySessionId));

            var turn = await captured.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.That(turn.CurrentBaggage, Is.EqualTo(PublicSessionId));
            Assert.That(turn.ChildBaggage, Is.EqualTo(PublicSessionId));
            Assert.That(turn.ChildTag, Is.EqualTo(PublicSessionId));
            // Queued 202 turns execute on the M365 SDK's background worker outside RequestContextMiddleware's scope.
            Assert.That(turn.HandlerContextSessionId, Is.Null);

            var turnLog = await logExporter.WaitForMatchAsync(
                l => l.Message == "activity-queued-message-turn",
                TimeSpan.FromSeconds(5));
            Assert.That(turnLog.Attributes[SessionBaggageKey], Is.EqualTo(PublicSessionId));
        }
        finally
        {
            await host.App.StopAsync();
            await host.App.DisposeAsync();
        }
    }

    // ── AC1d: baggage-only with no request Activity (forced by middleware) ──

    [Test]
    public async Task AC1d_BaggageOnly_WithForcedNullRequestActivity_DrivesInvokeAgentTagFromRawBaggageHeader()
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        FoundryEnvironment.Reload();

        var childSourceName = $"Test.Activity.AC1d.{Guid.NewGuid():N}";
        using var childSource = new ActivitySource(childSourceName);
        var spanCapture = new StoppedSpanCapture();
        using var listener = new ActivityListener
        {
            ShouldListenTo = s => s.Name == ActivityProtocolActivitySource.SourceName || s.Name == childSourceName,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = spanCapture.Record,
        };
        ActivitySource.AddActivityListener(listener);

        var captured = new TaskCompletionSource<TurnTelemetry>(TaskCreationOptions.RunContinuationsAsynchronously);
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton<IStorage, MemoryStorage>();
        builder.AddAgent(sp => new CapturingInvokeAgent(
            sp.GetRequiredService<AgentApplicationOptions>(),
            captured,
            childSource,
            sp.GetRequiredService<ILogger<CapturingInvokeAgent>>()));
        builder.AddFoundryActivity();

        await using var app = builder.Build();
        // Force Activity.Current = null before endpoint execution (no request Activity).
        app.Use(async (ctx, next) =>
        {
            var prior = System.Diagnostics.Activity.Current;
            System.Diagnostics.Activity.Current = null;
            try
            {
                await next(ctx);
            }
            finally
            {
                System.Diagnostics.Activity.Current = prior;
            }
        });
        ((Microsoft.AspNetCore.Routing.IEndpointRouteBuilder)app).MapFoundryActivity();
        await app.StartAsync();
        try
        {
            var client = app.GetTestClient();
            using var request = new HttpRequestMessage(HttpMethod.Post, $"/activity/messages?agent_session_id={QuerySessionId}")
            {
                Content = new StringContent(InvokeBody, Encoding.UTF8, "application/json"),
            };
            request.Headers.Add("baggage", $"other=1,{SessionBaggageKey}={PublicSessionId};prop=v");

            using var response = await client.SendAsync(request);
            Assert.That((int)response.StatusCode, Is.LessThan(500));
            Assert.That(response.Headers.GetValues(PlatformHeaders.SessionId).Single(), Is.EqualTo(QuerySessionId));

            var turn = await captured.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.That(turn.CurrentTag, Is.EqualTo(PublicSessionId));
            Assert.That(turn.CurrentBaggage, Is.EqualTo(PublicSessionId));

            var invokeSpan = await spanCapture.WaitForMatchAsync(
                a => a.Source.Name == ActivityProtocolActivitySource.SourceName,
                TimeSpan.FromSeconds(5));
            Assert.That(invokeSpan.GetTagItem(SessionTagName), Is.EqualTo(PublicSessionId));
        }
        finally
        {
            await app.StopAsync();
        }
    }

    // ── AC2: baggage-only + query X -> public ──

    [Test]
    public async Task AC2_BaggageOnlyAndQueryX_TelemetryPublic_ResponseHeaderQuery()
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        FoundryEnvironment.Reload();

        var childSourceName = $"Test.Activity.AC2.{Guid.NewGuid():N}";
        using var childSource = new ActivitySource(childSourceName);
        var stoppedSpans = new ConcurrentBag<System.Diagnostics.Activity>();
        using var listener = new ActivityListener
        {
            ShouldListenTo = s => s.Name == ActivityProtocolActivitySource.SourceName
                || s.Name == "Microsoft.AspNetCore"
                || s.Name == childSourceName,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = a => stoppedSpans.Add(a),
        };
        ActivitySource.AddActivityListener(listener);

        var captured = new TaskCompletionSource<TurnTelemetry>(TaskCreationOptions.RunContinuationsAsynchronously);
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton<IStorage, MemoryStorage>();
        builder.AddAgent(sp => new CapturingInvokeAgent(
            sp.GetRequiredService<AgentApplicationOptions>(),
            captured,
            childSource,
            sp.GetRequiredService<ILogger<CapturingInvokeAgent>>()));
        builder.AddFoundryActivity();

        await using var app = builder.Build();
        app.MapFoundryActivity();
        await app.StartAsync();
        try
        {
            var client = app.GetTestClient();
            using var request = new HttpRequestMessage(HttpMethod.Post, $"/activity/messages?agent_session_id={QuerySessionId}")
            {
                Content = new StringContent(InvokeBody, Encoding.UTF8, "application/json"),
            };
            request.Headers.Add("baggage", $"{SessionBaggageKey}={PublicSessionId}");

            using var response = await client.SendAsync(request);
            Assert.That((int)response.StatusCode, Is.LessThan(500));
            Assert.That(response.Headers.GetValues(PlatformHeaders.SessionId).Single(), Is.EqualTo(QuerySessionId));

            var turn = await captured.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.That(turn.CurrentBaggage, Is.EqualTo(PublicSessionId));
            Assert.That(turn.CurrentTag, Is.EqualTo(PublicSessionId));
            Assert.That(turn.HandlerContextSessionId, Is.EqualTo(NativeEnvSessionId));
        }
        finally
        {
            await app.StopAsync();
        }
    }

    // ── AC3: local (no header, no baggage) unchanged ──

    [Test]
    public async Task AC3_LocalWithoutHeaderOrBaggage_UsesResolvedSessionForBothResponseAndTelemetry()
    {
        var childSourceName = $"Test.Activity.AC3.{Guid.NewGuid():N}";
        using var childSource = new ActivitySource(childSourceName);
        using var listener = new ActivityListener
        {
            ShouldListenTo = s => s.Name == ActivityProtocolActivitySource.SourceName
                || s.Name == "Microsoft.AspNetCore"
                || s.Name == childSourceName,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
        };
        ActivitySource.AddActivityListener(listener);

        var captured = new TaskCompletionSource<TurnTelemetry>(TaskCreationOptions.RunContinuationsAsynchronously);
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton<IStorage, MemoryStorage>();
        builder.AddAgent(sp => new CapturingInvokeAgent(
            sp.GetRequiredService<AgentApplicationOptions>(),
            captured,
            childSource,
            sp.GetRequiredService<ILogger<CapturingInvokeAgent>>()));
        builder.AddFoundryActivity();

        await using var app = builder.Build();
        app.MapFoundryActivity();
        await app.StartAsync();
        try
        {
            var client = app.GetTestClient();
            using var request = new HttpRequestMessage(HttpMethod.Post, $"/activity/messages?agent_session_id={QuerySessionId}")
            {
                Content = new StringContent(InvokeBody, Encoding.UTF8, "application/json"),
            };

            using var response = await client.SendAsync(request);
            Assert.That((int)response.StatusCode, Is.LessThan(500));
            Assert.That(response.Headers.GetValues(PlatformHeaders.SessionId).Single(), Is.EqualTo(QuerySessionId));

            var turn = await captured.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.That(turn.CurrentBaggage, Is.EqualTo(QuerySessionId));
            Assert.That(turn.CurrentTag, Is.EqualTo(QuerySessionId));
            Assert.That(turn.HandlerContextSessionId, Is.Null);
        }
        finally
        {
            await app.StopAsync();
        }
    }

    // ── Resolver invalid-shape tests (trailing newline, non-ASCII, +, empty, whitespace, repeated, 257 chars) ──

    [TestCase("")]
    [TestCase(" cust-public-01 ")]
    [TestCase("cust-public-01\n")]
    [TestCase("cust\npublic")]
    [TestCase("cust+public")]
    [TestCase("cust-é-01")]
    public void Resolver_InvalidHeaderValues_FallBackToBaggageThenFallback(string invalidHeader)
    {
        var headers = new HeaderDictionary
        {
            [PlatformHeaders.SessionId] = invalidHeader,
            ["baggage"] = $"{SessionBaggageKey}={PublicSessionId}",
        };

        var saved = System.Diagnostics.Activity.Current;
        System.Diagnostics.Activity.Current = null;
        try
        {
            Assert.That(ActivityTelemetrySession.Resolve(headers, QuerySessionId), Is.EqualTo(PublicSessionId));

            headers.Remove("baggage");
            Assert.That(ActivityTelemetrySession.Resolve(headers, QuerySessionId), Is.EqualTo(QuerySessionId));
        }
        finally
        {
            System.Diagnostics.Activity.Current = saved;
        }
    }

    [Test]
    public void Resolver_RepeatedAndOverlengthHeaders_AreRejected()
    {
        var saved = System.Diagnostics.Activity.Current;
        System.Diagnostics.Activity.Current = null;
        try
        {
            var repeated = new HeaderDictionary
            {
                [PlatformHeaders.SessionId] = new StringValues(new[] { PublicSessionId, OtherSessionId }),
            };
            Assert.That(ActivityTelemetrySession.Resolve(repeated, QuerySessionId), Is.EqualTo(QuerySessionId));

            var tooLong = new HeaderDictionary
            {
                [PlatformHeaders.SessionId] = new string('a', 257),
            };
            Assert.That(ActivityTelemetrySession.Resolve(tooLong, QuerySessionId), Is.EqualTo(QuerySessionId));

            var maxValid = new string('a', 256);
            var atLimit = new HeaderDictionary
            {
                [PlatformHeaders.SessionId] = maxValid,
            };
            Assert.That(ActivityTelemetrySession.Resolve(atLimit, QuerySessionId), Is.EqualTo(maxValid));
        }
        finally
        {
            System.Diagnostics.Activity.Current = saved;
        }
    }

    private sealed class StoppedSpanCapture
    {
        private readonly object _gate = new();
        private readonly List<System.Diagnostics.Activity> _spans = new();
        private readonly List<(Func<System.Diagnostics.Activity, bool> Predicate, TaskCompletionSource<System.Diagnostics.Activity> Tcs)> _waiters = new();

        public void Record(System.Diagnostics.Activity activity)
        {
            lock (_gate)
            {
                _spans.Add(activity);
                for (int i = _waiters.Count - 1; i >= 0; i--)
                {
                    if (_waiters[i].Predicate(activity))
                    {
                        _waiters[i].Tcs.TrySetResult(activity);
                        _waiters.RemoveAt(i);
                    }
                }
            }
        }

        public Task<System.Diagnostics.Activity> WaitForMatchAsync(
            Func<System.Diagnostics.Activity, bool> predicate,
            TimeSpan timeout)
        {
            lock (_gate)
            {
                var existing = _spans.FirstOrDefault(predicate);
                if (existing is not null)
                {
                    return Task.FromResult(existing);
                }

                var tcs = new TaskCompletionSource<System.Diagnostics.Activity>(
                    TaskCreationOptions.RunContinuationsAsynchronously);
                _waiters.Add((predicate, tcs));
                return tcs.Task.WaitAsync(timeout);
            }
        }
    }

    private sealed record CapturedLog(string? Message, Dictionary<string, object?> Attributes);

    private sealed class CapturingLogExporter : BaseExporter<LogRecord>
    {
        private readonly object _gate = new();
        private readonly List<CapturedLog> _logs = new();
        private readonly List<(Func<CapturedLog, bool> Predicate, TaskCompletionSource<CapturedLog> Tcs)> _waiters = new();

        public Task<CapturedLog> WaitForMatchAsync(Func<CapturedLog, bool> predicate, TimeSpan timeout)
        {
            lock (_gate)
            {
                var existing = _logs.FirstOrDefault(predicate);
                if (existing is not null)
                {
                    return Task.FromResult(existing);
                }

                var tcs = new TaskCompletionSource<CapturedLog>(TaskCreationOptions.RunContinuationsAsynchronously);
                _waiters.Add((predicate, tcs));
                return tcs.Task.WaitAsync(timeout);
            }
        }

        public override ExportResult Export(in Batch<LogRecord> batch)
        {
            foreach (var record in batch)
            {
                var attrs = new Dictionary<string, object?>(StringComparer.Ordinal);
                if (record.Attributes is not null)
                {
                    foreach (var kvp in record.Attributes)
                    {
                        attrs[kvp.Key] = kvp.Value;
                    }
                }

                var captured = new CapturedLog(record.FormattedMessage, attrs);
                lock (_gate)
                {
                    _logs.Add(captured);
                    for (int i = _waiters.Count - 1; i >= 0; i--)
                    {
                        if (_waiters[i].Predicate(captured))
                        {
                            _waiters[i].Tcs.TrySetResult(captured);
                            _waiters.RemoveAt(i);
                        }
                    }
                }
            }

            return ExportResult.Success;
        }
    }

    private sealed class NoOpOtlpHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
            => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
    }
}
