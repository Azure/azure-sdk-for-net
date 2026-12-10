// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using Azure.AI.AgentServer.Core;
using Azure.AI.AgentServer.Invocations.Internal;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using NUnit.Framework;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Trace;

namespace Azure.AI.AgentServer.Invocations.Tests;

/// <summary>
/// Regression tests verifying Invocations HTTP (POST/SSE/GET/Cancel) and WebSocket
/// (<c>/invocations_ws</c>) telemetry reports the platform public session ID
/// (header → incoming baggage → operational fallback) while preserving handler-visible
/// <see cref="InvocationContext.SessionId"/> and <c>x-agent-session-id</c> response headers
/// (plan I1–I5).
/// </summary>
[TestFixture]
[NonParallelizable]
public sealed class InvocationTelemetrySessionTests
{
    private const string SessionBaggageKey = "azure.ai.agentserver.session_id";
    private const string SessionTagName = "microsoft.session.id";
    private const string PublicSessionId = "cust-public-01";
    private const string OtherSessionId = "other-value-01";
    private const string QuerySessionId = "query-session-X";
    private const string NativeEnvSessionId = "wp-native-01";

    private string? _previousSessionEnv;

    [SetUp]
    public void SetUp()
    {
        _previousSessionEnv = Environment.GetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID");
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", null);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT", null);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_PROTOCOL", null);
        FoundryEnvironment.Reload();
    }

    [TearDown]
    public void TearDown()
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", _previousSessionEnv);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT", null);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_PROTOCOL", null);
        FoundryEnvironment.Reload();
    }

    // ── I1: POST (non-streaming and SSE) pooled + query X + header ──────

    [TestCase(false, false)]
    [TestCase(false, true)]
    [TestCase(true, false)]
    [TestCase(true, true)]
    public async Task I1_PostInvocations_PooledWithQueryAndHeader_TelemetryPublic_ContextAndResponseHeaderQuery(
        bool sse, bool includeConflictingBaggage)
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT", "http://localhost:4318");
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_PROTOCOL", "http/protobuf");
        FoundryEnvironment.Reload();

        var childSourceName = $"Test.Invocations.I1.{Guid.NewGuid():N}";
        using var childSource = new ActivitySource(childSourceName);
        using var otlpHandler = new NoOpOtlpHandler();
        using var logProvider = new ScopeCapturingLoggerProvider();
        var captured = new TaskCompletionSource<PostObservation>(TaskCreationOptions.RunContinuationsAsynchronously);

        var builder = AgentHost.CreateBuilder();
        builder.WebApplicationBuilder.WebHost.UseTestServer();
        builder.WebApplicationBuilder.Logging.AddProvider(logProvider);
        builder.ConfigureTracing(tracing => tracing
            .SetSampler(new AlwaysOnSampler())
            .AddSource("Microsoft.AspNetCore")
            .AddSource(childSourceName));
        builder.Services.ConfigureAll<OtlpExporterOptions>(options =>
        {
            options.Protocol = OtlpExportProtocol.HttpProtobuf;
            options.ExportProcessorType = ExportProcessorType.Simple;
            options.HttpClientFactory = () => new HttpClient(otlpHandler, disposeHandler: false);
        });
        builder.AddInvocations<ObservingInvocationHandler>();
        builder.Services.AddSingleton(new ObservingInvocationHandler(captured, childSource, sse));
        builder.Services.AddSingleton<InvocationHandler>(sp => sp.GetRequiredService<ObservingInvocationHandler>());

        var host = builder.Build();
        await host.App.StartAsync();
        try
        {
            var client = host.App.GetTestClient();
            using var request = new HttpRequestMessage(HttpMethod.Post, $"/invocations?agent_session_id={QuerySessionId}")
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json"),
            };
            request.Headers.Add(PlatformHeaders.SessionId, PublicSessionId);
            if (includeConflictingBaggage)
            {
                request.Headers.Add("baggage", $"{SessionBaggageKey}={OtherSessionId}");
            }

            using var response = await client.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Headers.GetValues(PlatformHeaders.SessionId).Single(), Is.EqualTo(QuerySessionId));
            Assert.That(body, Is.Not.Empty);

            var obs = await captured.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.Multiple(() =>
            {
                Assert.That(obs.ContextSessionId, Is.EqualTo(QuerySessionId));
                Assert.That(obs.ActivityBaggageSessionId, Is.EqualTo(PublicSessionId));
                Assert.That(obs.SessionBaggageEntriesCount, Is.EqualTo(1),
                    "SetBaggage must replace rather than prepend a duplicate session baggage entry");
                Assert.That(obs.ChildSpanSessionTag, Is.EqualTo(PublicSessionId));
            });

            var handlingLog = logProvider.Entries.FirstOrDefault(e =>
                e.Message is not null && e.Message.StartsWith("Handling invocation", StringComparison.Ordinal));
            Assert.That(handlingLog, Is.Not.Null);
            Assert.That(handlingLog!.ScopeValues.TryGetValue("SessionId", out var scopeSession), Is.True);
            Assert.That(scopeSession, Is.EqualTo(PublicSessionId));
        }
        finally
        {
            await host.App.StopAsync();
            await host.App.DisposeAsync();
        }
    }

    // ── I1b: baggage-only + query X -> baggage stays public ─────────────

    [Test]
    public async Task I1b_PostInvocations_BaggageOnlyWithQuery_PreservesPublicBaggageAndLogScope()
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT", "http://localhost:4318");
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_PROTOCOL", "http/protobuf");
        FoundryEnvironment.Reload();

        var childSourceName = $"Test.Invocations.I1b.{Guid.NewGuid():N}";
        using var childSource = new ActivitySource(childSourceName);
        using var otlpHandler = new NoOpOtlpHandler();
        using var logProvider = new ScopeCapturingLoggerProvider();
        var captured = new TaskCompletionSource<PostObservation>(TaskCreationOptions.RunContinuationsAsynchronously);

        var builder = AgentHost.CreateBuilder();
        builder.WebApplicationBuilder.WebHost.UseTestServer();
        builder.WebApplicationBuilder.Logging.AddProvider(logProvider);
        builder.ConfigureTracing(tracing => tracing
            .SetSampler(new AlwaysOnSampler())
            .AddSource("Microsoft.AspNetCore")
            .AddSource(childSourceName));
        builder.Services.ConfigureAll<OtlpExporterOptions>(options =>
        {
            options.Protocol = OtlpExportProtocol.HttpProtobuf;
            options.ExportProcessorType = ExportProcessorType.Simple;
            options.HttpClientFactory = () => new HttpClient(otlpHandler, disposeHandler: false);
        });
        builder.AddInvocations<ObservingInvocationHandler>();
        builder.Services.AddSingleton(new ObservingInvocationHandler(captured, childSource, sse: false));
        builder.Services.AddSingleton<InvocationHandler>(sp => sp.GetRequiredService<ObservingInvocationHandler>());

        var host = builder.Build();
        await host.App.StartAsync();
        try
        {
            var client = host.App.GetTestClient();
            using var request = new HttpRequestMessage(HttpMethod.Post, $"/invocations?agent_session_id={QuerySessionId}")
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json"),
            };
            request.Headers.Add("baggage", $"{SessionBaggageKey}={PublicSessionId}");

            using var response = await client.SendAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Headers.GetValues(PlatformHeaders.SessionId).Single(), Is.EqualTo(QuerySessionId));

            var obs = await captured.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.Multiple(() =>
            {
                Assert.That(obs.ContextSessionId, Is.EqualTo(QuerySessionId));
                Assert.That(obs.ActivityBaggageSessionId, Is.EqualTo(PublicSessionId));
                Assert.That(obs.ChildSpanSessionTag, Is.EqualTo(PublicSessionId));
            });

            var handlingLog = logProvider.Entries.FirstOrDefault(e =>
                e.Message is not null && e.Message.StartsWith("Handling invocation", StringComparison.Ordinal));
            Assert.That(handlingLog, Is.Not.Null);
            Assert.That(handlingLog!.ScopeValues["SessionId"], Is.EqualTo(PublicSessionId));
        }
        finally
        {
            await host.App.StopAsync();
            await host.App.DisposeAsync();
        }
    }

    // ── I1c: POST & WebSocket without UseAgentServerCore, Activity.Current forced null ──

    [TestCase("header")]
    [TestCase("baggage")]
    public async Task I1c_PostWithoutCoreMiddleware_AndNullActivity_HeaderOrRawBaggageDrivesLogScope(string source)
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        FoundryEnvironment.Reload();

        using var logProvider = new ScopeCapturingLoggerProvider();
        var captured = new TaskCompletionSource<PostObservation>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var childSource = new ActivitySource($"Test.Invocations.I1c.Post.{Guid.NewGuid():N}");

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Logging.AddProvider(logProvider);
        builder.Services.AddInvocationsServer();
        builder.Services.AddSingleton<InvocationHandler>(new ObservingInvocationHandler(captured, childSource, sse: false));

        await using var app = builder.Build();
        app.Use(async (_, next) =>
        {
            var previous = Activity.Current;
            Activity.Current = null;
            try
            {
                await next();
            }
            finally
            {
                Activity.Current = previous;
            }
        });
        app.MapInvocationsServer();
        await app.StartAsync();
        try
        {
            var client = app.GetTestClient();
            using var request = new HttpRequestMessage(HttpMethod.Post, $"/invocations?agent_session_id={QuerySessionId}")
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json"),
            };
            if (source == "header")
            {
                request.Headers.Add(PlatformHeaders.SessionId, PublicSessionId);
            }
            else
            {
                request.Headers.Add("baggage", $"other=1,{SessionBaggageKey}={PublicSessionId};prop=v");
            }

            using var response = await client.SendAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Headers.GetValues(PlatformHeaders.SessionId).Single(), Is.EqualTo(QuerySessionId));

            var obs = await captured.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.That(obs.ContextSessionId, Is.EqualTo(QuerySessionId));

            var handlingLog = logProvider.Entries.FirstOrDefault(e =>
                e.Message is not null && e.Message.StartsWith("Handling invocation", StringComparison.Ordinal));
            Assert.That(handlingLog, Is.Not.Null);
            Assert.That(handlingLog!.ScopeValues["SessionId"], Is.EqualTo(PublicSessionId));
        }
        finally
        {
            await app.StopAsync();
        }
    }

    [TestCase("header")]
    [TestCase("baggage")]
    public async Task I1c_WebSocketWithoutCoreMiddleware_AndNullActivity_HeaderOrRawBaggageDrivesScopeAndCloseEvent(string source)
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        FoundryEnvironment.Reload();

        using var logProvider = new ScopeCapturingLoggerProvider();
        var observedContextSession = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Logging.AddProvider(logProvider);
        builder.Services.AddInvocationsServer();
        builder.Services.AddSingleton<InvocationHandler>(new ObservingWebSocketHandler(observedContextSession));

        await using var app = builder.Build();
        app.Use(async (_, next) =>
        {
            var previous = Activity.Current;
            Activity.Current = null;
            try
            {
                await next();
            }
            finally
            {
                Activity.Current = previous;
            }
        });
        app.UseWebSockets();
        app.MapInvocationsServer();
        await app.StartAsync();
        try
        {
            var server = app.GetTestServer();
            var wsClient = server.CreateWebSocketClient();
            wsClient.ConfigureRequest = req =>
            {
                if (source == "header")
                {
                    req.Headers[PlatformHeaders.SessionId] = PublicSessionId;
                }
                else
                {
                    req.Headers["baggage"] = $"other=1,{SessionBaggageKey}={PublicSessionId};k=v";
                }
            };

            string? upgradeResponseSession = null;
            using (var ws = await wsClient.ConnectAsync(new Uri(server.BaseAddress, "invocations_ws"), CancellationToken.None))
            {
                upgradeResponseSession = await observedContextSession.Task.WaitAsync(TimeSpan.FromSeconds(5));
                await ws.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "done", CancellationToken.None);
                var buf = new byte[32];
                await ws.ReceiveAsync(buf, CancellationToken.None);
            }

            var closeEvent = await logProvider.WaitForMatchAsync(
                e => e.Message is not null && e.Message.Contains("invocations_ws connection closed", StringComparison.Ordinal),
                TimeSpan.FromSeconds(5));

            Assert.Multiple(() =>
            {
                Assert.That(upgradeResponseSession, Is.EqualTo(NativeEnvSessionId));
                Assert.That(closeEvent.State[InvocationsWebSocketConstants.AttrSpanSessionId], Is.EqualTo(PublicSessionId));
                Assert.That(closeEvent.ScopeValues["SessionId"], Is.EqualTo(PublicSessionId));
            });
        }
        finally
        {
            await app.StopAsync();
        }
    }

    // ── I2: GET and Cancel with header under AgentHost ──────────────────

    [TestCase("GET")]
    [TestCase("CANCEL")]
    public async Task I2_GetAndCancel_WithHeader_HandlerBaggagePublic_ResponseHeaderAndContextNative(string op)
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT", "http://localhost:4318");
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_PROTOCOL", "http/protobuf");
        FoundryEnvironment.Reload();

        using var otlpHandler = new NoOpOtlpHandler();
        var observed = new TaskCompletionSource<(string? ContextSession, string? BaggageSession)>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        var builder = AgentHost.CreateBuilder();
        builder.WebApplicationBuilder.WebHost.UseTestServer();
        builder.ConfigureTracing(t => t.SetSampler(new AlwaysOnSampler()).AddSource("Microsoft.AspNetCore"));
        builder.Services.ConfigureAll<OtlpExporterOptions>(options =>
        {
            options.Protocol = OtlpExportProtocol.HttpProtobuf;
            options.ExportProcessorType = ExportProcessorType.Simple;
            options.HttpClientFactory = () => new HttpClient(otlpHandler, disposeHandler: false);
        });
        builder.AddInvocations<GetCancelObservingHandler>();
        builder.Services.AddSingleton<InvocationHandler>(new GetCancelObservingHandler(observed));

        var host = builder.Build();
        await host.App.StartAsync();
        try
        {
            var client = host.App.GetTestClient();
            using var request = op == "GET"
                ? new HttpRequestMessage(HttpMethod.Get, "/invocations/inv-123")
                : new HttpRequestMessage(HttpMethod.Post, "/invocations/inv-123/cancel");
            request.Headers.Add(PlatformHeaders.SessionId, PublicSessionId);

            using var response = await client.SendAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Headers.GetValues(PlatformHeaders.SessionId).Single(), Is.EqualTo(NativeEnvSessionId));

            var (contextSession, baggageSession) = await observed.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.Multiple(() =>
            {
                Assert.That(contextSession, Is.EqualTo(NativeEnvSessionId));
                Assert.That(baggageSession, Is.EqualTo(PublicSessionId));
            });
        }
        finally
        {
            await host.App.StopAsync();
            await host.App.DisposeAsync();
        }
    }

    // ── I3: raw invocations_ws (header, header-over-baggage, baggage-only, accept failure, handler throw) ──

    [TestCase("header")]
    [TestCase("header-over-baggage")]
    [TestCase("baggage-only")]
    public async Task I3_RawWebSocket_LogScopeCloseEventAndBaggagePublic_ContextAndUpgradeHeaderNative(string mode)
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT", "http://localhost:4318");
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_PROTOCOL", "http/protobuf");
        FoundryEnvironment.Reload();

        using var otlpHandler = new NoOpOtlpHandler();
        using var logProvider = new ScopeCapturingLoggerProvider();
        var observedContextSession = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var observedBaggage = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        string? upgradeResponseHeader = null;

        var builder = AgentHost.CreateBuilder();
        builder.WebApplicationBuilder.WebHost.UseTestServer();
        builder.WebApplicationBuilder.Logging.AddProvider(logProvider);
        builder.ConfigureTracing(t => t.SetSampler(new AlwaysOnSampler()).AddSource("Microsoft.AspNetCore"));
        builder.Services.ConfigureAll<OtlpExporterOptions>(options =>
        {
            options.Protocol = OtlpExportProtocol.HttpProtobuf;
            options.ExportProcessorType = ExportProcessorType.Simple;
            options.HttpClientFactory = () => new HttpClient(otlpHandler, disposeHandler: false);
        });
        builder.AddInvocations<ObservingWebSocketHandler>();
        builder.Services.AddSingleton<InvocationHandler>(
            new ObservingWebSocketHandler(observedContextSession, observedBaggage, ctx => upgradeResponseHeader = ctx.Response.Headers[PlatformHeaders.SessionId].ToString()));

        var host = builder.Build();
        await host.App.StartAsync();
        try
        {
            var server = host.App.GetTestServer();
            var wsClient = server.CreateWebSocketClient();
            wsClient.ConfigureRequest = req =>
            {
                if (mode == "header")
                {
                    req.Headers[PlatformHeaders.SessionId] = PublicSessionId;
                }
                else if (mode == "header-over-baggage")
                {
                    req.Headers[PlatformHeaders.SessionId] = PublicSessionId;
                    req.Headers["baggage"] = $"{SessionBaggageKey}={OtherSessionId}";
                }
                else
                {
                    req.Headers["baggage"] = $"{SessionBaggageKey}={PublicSessionId}";
                }
            };

            using (var ws = await wsClient.ConnectAsync(new Uri(server.BaseAddress, "invocations_ws"), CancellationToken.None))
            {
                await ws.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "done", CancellationToken.None);
                var buf = new byte[32];
                await ws.ReceiveAsync(buf, CancellationToken.None);
            }

            var closeEvent = await logProvider.WaitForMatchAsync(
                e => e.Message is not null && e.Message.Contains("invocations_ws connection closed", StringComparison.Ordinal),
                TimeSpan.FromSeconds(5));

            Assert.Multiple(() =>
            {
                Assert.That(observedContextSession.Task.Result, Is.EqualTo(NativeEnvSessionId));
                Assert.That(upgradeResponseHeader, Is.EqualTo(NativeEnvSessionId));
                Assert.That(observedBaggage.Task.Result, Is.EqualTo(PublicSessionId));
                Assert.That(closeEvent.State[InvocationsWebSocketConstants.AttrSpanSessionId], Is.EqualTo(PublicSessionId));
                Assert.That(closeEvent.ScopeValues["SessionId"], Is.EqualTo(PublicSessionId));
            });
        }
        finally
        {
            await host.App.StopAsync();
            await host.App.DisposeAsync();
        }
    }

    [Test]
    public async Task I3_WebSocketAcceptFailure_LogsPublicSessionId_WhileUpgradeResponseHeaderKeepsNative()
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        FoundryEnvironment.Reload();

        using var logProvider = new ScopeCapturingLoggerProvider();
        using var loggerFactory = LoggerFactory.Create(b => b.AddProvider(logProvider));
        var endpointHandler = new WebSocketEndpointHandler(
            new InvocationsActivitySource(),
            loggerFactory.CreateLogger<WebSocketEndpointHandler>());

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers[PlatformHeaders.SessionId] = PublicSessionId;
        httpContext.Features.Set<IHttpWebSocketFeature>(new FailingAcceptWebSocketFeature());

        var ex = Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await endpointHandler.HandleAsync(httpContext, new ObservingWebSocketHandler(new TaskCompletionSource<string?>())));
        Assert.That(ex!.Message, Does.Contain("accept boom"));

        var acceptLog = logProvider.Entries.FirstOrDefault(e =>
            e.Message is not null && e.Message.Contains("WebSocket accept failed", StringComparison.Ordinal));
        var closeEvent = logProvider.Entries.FirstOrDefault(e =>
            e.Message is not null && e.Message.Contains("invocations_ws connection closed", StringComparison.Ordinal));

        Assert.Multiple(() =>
        {
            Assert.That(httpContext.Response.Headers[PlatformHeaders.SessionId].ToString(), Is.EqualTo(NativeEnvSessionId));
            Assert.That(acceptLog, Is.Not.Null);
            Assert.That(acceptLog!.State["SessionId"], Is.EqualTo(PublicSessionId));
            Assert.That(acceptLog.ScopeValues["SessionId"], Is.EqualTo(PublicSessionId));
            Assert.That(closeEvent, Is.Not.Null);
            Assert.That(closeEvent!.State[InvocationsWebSocketConstants.AttrSpanSessionId], Is.EqualTo(PublicSessionId));
        });
    }

    // ── I5: invalid shapes, local unchanged, and default-baggage null guard ──

    [TestCase("")]
    [TestCase(" cust-public-01 ")]
    [TestCase("cust-public-01\n")]
    [TestCase("cust\npublic")]
    [TestCase("cust+public")]
    [TestCase("cust-é-01")]
    public void I5_InvalidHeaderShapes_FallBackToBaggageThenOperationalSession(string invalidHeader)
    {
        var saved = Activity.Current;
        Activity.Current = null;
        try
        {
            var context = new InvocationContext(
                "inv-1",
                QuerySessionId,
                new Dictionary<string, string>(),
                new Dictionary<string, StringValues>(),
                PlatformContext.Empty);

            var headersWithBaggage = new HeaderDictionary
            {
                [PlatformHeaders.SessionId] = invalidHeader,
                ["baggage"] = $"{SessionBaggageKey}={PublicSessionId}",
            };
            var withBaggage = InvocationCorrelationBaggage.Create(context, headersWithBaggage);
            Assert.That(withBaggage.SessionId, Is.EqualTo(PublicSessionId));

            var headersWithoutBaggage = new HeaderDictionary
            {
                [PlatformHeaders.SessionId] = invalidHeader,
            };
            var withoutBaggage = InvocationCorrelationBaggage.Create(context, headersWithoutBaggage);
            Assert.That(withoutBaggage.SessionId, Is.EqualTo(QuerySessionId));
        }
        finally
        {
            Activity.Current = saved;
        }
    }

    [Test]
    public void I5_RepeatedAndOverlengthHeaders_Rejected_And256CharAccepted_AndLocalUnchanged()
    {
        var saved = Activity.Current;
        Activity.Current = null;
        try
        {
            var context = new InvocationContext(
                "inv-1",
                QuerySessionId,
                new Dictionary<string, string>(),
                new Dictionary<string, StringValues>(),
                PlatformContext.Empty);

            var repeated = new HeaderDictionary
            {
                [PlatformHeaders.SessionId] = new StringValues(new[] { PublicSessionId, OtherSessionId }),
            };
            Assert.That(InvocationCorrelationBaggage.Create(context, repeated).SessionId, Is.EqualTo(QuerySessionId));

            var tooLong = new HeaderDictionary
            {
                [PlatformHeaders.SessionId] = new string('a', 257),
            };
            Assert.That(InvocationCorrelationBaggage.Create(context, tooLong).SessionId, Is.EqualTo(QuerySessionId));

            var maxValid = new string('a', 256);
            var atLimit = new HeaderDictionary
            {
                [PlatformHeaders.SessionId] = maxValid,
            };
            Assert.That(InvocationCorrelationBaggage.Create(context, atLimit).SessionId, Is.EqualTo(maxValid));

            // Local: neither header nor baggage -> operational session unchanged.
            Assert.That(InvocationCorrelationBaggage.Create(context, new HeaderDictionary()).SessionId, Is.EqualTo(QuerySessionId));
        }
        finally
        {
            Activity.Current = saved;
        }
    }

    [Test]
    public async Task I5_MockedActivitySourceReturningDefaultBaggage_FallsBackToOperationalSessionWithoutThrowing()
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        FoundryEnvironment.Reload();

        using var logProvider = new ScopeCapturingLoggerProvider();
        using var loggerFactory = LoggerFactory.Create(b => b.AddProvider(logProvider));
        var handler = new InvocationEndpointHandler(
            new DefaultReturningActivitySource(),
            loggerFactory.CreateLogger<InvocationEndpointHandler>());

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Method = HttpMethods.Post;
        httpContext.Request.Headers[PlatformHeaders.SessionId] = PublicSessionId;
        httpContext.Response.Body = new MemoryStream();

        await handler.HandleInvokeAsync(httpContext, new NoOpInvocationHandler());

        var handlingLog = logProvider.Entries.FirstOrDefault(e =>
            e.Message is not null && e.Message.StartsWith("Handling invocation", StringComparison.Ordinal));
        Assert.That(handlingLog, Is.Not.Null);
        Assert.That(handlingLog!.ScopeValues["SessionId"], Is.EqualTo(NativeEnvSessionId));
    }

    // ── Test helpers ────────────────────────────────────────────────────

    private sealed record PostObservation(
        string? ContextSessionId,
        string? ActivityBaggageSessionId,
        int SessionBaggageEntriesCount,
        string? ChildSpanSessionTag);

    private sealed class ObservingInvocationHandler : InvocationHandler
    {
        private readonly TaskCompletionSource<PostObservation> _captured;
        private readonly ActivitySource _childSource;
        private readonly bool _sse;

        public ObservingInvocationHandler(
            TaskCompletionSource<PostObservation> captured,
            ActivitySource childSource,
            bool sse)
        {
            _captured = captured;
            _childSource = childSource;
            _sse = sse;
        }

        public override async Task HandleAsync(
            HttpRequest request,
            HttpResponse response,
            InvocationContext context,
            CancellationToken cancellationToken)
        {
            var current = Activity.Current;
            using var child = _childSource.StartActivity("inv-child");
            var sessionEntries = current?.Baggage.Count(kv => kv.Key == SessionBaggageKey) ?? 0;

            _captured.TrySetResult(new PostObservation(
                context.SessionId,
                current?.GetBaggageItem(SessionBaggageKey),
                sessionEntries,
                child?.GetTagItem(SessionTagName)?.ToString()));

            if (_sse)
            {
                response.ContentType = "text/event-stream";
                await response.WriteAsync("data: {\"ok\":true}\n\n", cancellationToken);
                await response.Body.FlushAsync(cancellationToken);
            }
            else
            {
                response.ContentType = "application/json";
                await response.WriteAsync("{\"ok\":true}", cancellationToken);
            }
        }
    }

    private sealed class GetCancelObservingHandler : InvocationHandler
    {
        private readonly TaskCompletionSource<(string? ContextSession, string? BaggageSession)> _observed;

        public GetCancelObservingHandler(TaskCompletionSource<(string? ContextSession, string? BaggageSession)> observed)
            => _observed = observed;

        public override Task HandleAsync(
            HttpRequest request, HttpResponse response, InvocationContext context, CancellationToken cancellationToken)
            => Task.CompletedTask;

        public override async Task GetAsync(
            string invocationId, HttpRequest request, HttpResponse response, InvocationContext context, CancellationToken cancellationToken)
        {
            _observed.TrySetResult((context.SessionId, Activity.Current?.GetBaggageItem(SessionBaggageKey)));
            response.StatusCode = StatusCodes.Status200OK;
            await response.WriteAsync("ok", cancellationToken);
        }

        public override async Task CancelAsync(
            string invocationId, HttpRequest request, HttpResponse response, InvocationContext context, CancellationToken cancellationToken)
        {
            _observed.TrySetResult((context.SessionId, Activity.Current?.GetBaggageItem(SessionBaggageKey)));
            response.StatusCode = StatusCodes.Status200OK;
            await response.WriteAsync("ok", cancellationToken);
        }
    }

    private sealed class ObservingWebSocketHandler : InvocationWebSocketHandler
    {
        private readonly TaskCompletionSource<string?> _observedContextSession;
        private readonly TaskCompletionSource<string?>? _observedBaggage;
        private readonly Action<HttpContext>? _onLifecycle;

        public ObservingWebSocketHandler(
            TaskCompletionSource<string?> observedContextSession,
            TaskCompletionSource<string?>? observedBaggage = null,
            Action<HttpContext>? onLifecycle = null)
        {
            _observedContextSession = observedContextSession;
            _observedBaggage = observedBaggage;
            _onLifecycle = onLifecycle;
        }

        internal override IInvocationsWebSocketEndpointLifecycle? CreateEndpointLifecycle(
            HttpContext httpContext,
            InvocationCorrelationBaggage correlationBaggage)
        {
            _onLifecycle?.Invoke(httpContext);
            return null;
        }

        public override async Task HandleWebSocketAsync(
            WebSocket webSocket,
            InvocationContext context,
            CancellationToken cancellationToken)
        {
            _observedContextSession.TrySetResult(context.SessionId);
            _observedBaggage?.TrySetResult(Activity.Current?.GetBaggageItem(SessionBaggageKey));
            var buffer = new byte[64];
            var result = await webSocket.ReceiveAsync(buffer, cancellationToken);
            if (result.MessageType == WebSocketMessageType.Close)
            {
                await webSocket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "bye", cancellationToken);
            }
        }
    }

    private sealed class FailingAcceptWebSocketFeature : IHttpWebSocketFeature
    {
        public bool IsWebSocketRequest => true;

        public Task<WebSocket> AcceptAsync(WebSocketAcceptContext context)
            => throw new InvalidOperationException("accept boom");
    }

    private sealed class DefaultReturningActivitySource : InvocationsActivitySource
    {
        public override InvocationCorrelationBaggage PropagateInvocationBaggage(
            InvocationContext context,
            IHeaderDictionary headers)
            => default;
    }

    private sealed class NoOpInvocationHandler : InvocationHandler
    {
        public override Task HandleAsync(
            HttpRequest request, HttpResponse response, InvocationContext context, CancellationToken cancellationToken)
            => Task.CompletedTask;
    }

    private sealed record CapturedEntry(
        string Category,
        LogLevel Level,
        string? Message,
        IReadOnlyDictionary<string, object?> State,
        IReadOnlyDictionary<string, object?> ScopeValues);

    private sealed class ScopeCapturingLoggerProvider : ILoggerProvider
    {
        private readonly object _gate = new();
        private readonly List<CapturedEntry> _entries = new();
        private readonly List<(Func<CapturedEntry, bool> Predicate, TaskCompletionSource<CapturedEntry> Tcs)> _waiters = new();
        private readonly AsyncLocal<ScopeNode?> _currentScope = new();

        public IReadOnlyList<CapturedEntry> Entries
        {
            get
            {
                lock (_gate)
                {
                    return _entries.ToArray();
                }
            }
        }

        public ILogger CreateLogger(string categoryName) => new ScopeCapturingLogger(categoryName, this);

        public Task<CapturedEntry> WaitForMatchAsync(Func<CapturedEntry, bool> predicate, TimeSpan timeout)
        {
            lock (_gate)
            {
                var existing = _entries.FirstOrDefault(predicate);
                if (existing is not null)
                {
                    return Task.FromResult(existing);
                }

                var tcs = new TaskCompletionSource<CapturedEntry>(TaskCreationOptions.RunContinuationsAsynchronously);
                _waiters.Add((predicate, tcs));
                return tcs.Task.WaitAsync(timeout);
            }
        }

        internal IDisposable PushScope(object state)
        {
            var prior = _currentScope.Value;
            _currentScope.Value = new ScopeNode(state, prior);
            return new ScopePopper(this, prior);
        }

        internal Dictionary<string, object?> SnapshotScopeValues()
        {
            var dict = new Dictionary<string, object?>(StringComparer.Ordinal);
            var nodes = new List<ScopeNode>();
            for (var n = _currentScope.Value; n is not null; n = n.Parent)
            {
                nodes.Add(n);
            }

            // Outer -> inner so inner scopes override outer ones.
            for (int i = nodes.Count - 1; i >= 0; i--)
            {
                if (nodes[i].State is IEnumerable<KeyValuePair<string, object>> pairs)
                {
                    foreach (var kv in pairs)
                    {
                        dict[kv.Key] = kv.Value;
                    }
                }
                else if (nodes[i].State is IEnumerable<KeyValuePair<string, object?>> nullablePairs)
                {
                    foreach (var kv in nullablePairs)
                    {
                        dict[kv.Key] = kv.Value;
                    }
                }
            }

            return dict;
        }

        internal void Record(CapturedEntry entry)
        {
            lock (_gate)
            {
                _entries.Add(entry);
                for (int i = _waiters.Count - 1; i >= 0; i--)
                {
                    if (_waiters[i].Predicate(entry))
                    {
                        _waiters[i].Tcs.TrySetResult(entry);
                        _waiters.RemoveAt(i);
                    }
                }
            }
        }

        public void Dispose() { }

        private sealed record ScopeNode(object State, ScopeNode? Parent);

        private sealed class ScopePopper : IDisposable
        {
            private readonly ScopeCapturingLoggerProvider _owner;
            private readonly ScopeNode? _prior;
            private int _disposed;

            public ScopePopper(ScopeCapturingLoggerProvider owner, ScopeNode? prior)
            {
                _owner = owner;
                _prior = prior;
            }

            public void Dispose()
            {
                if (Interlocked.Exchange(ref _disposed, 1) == 0)
                {
                    _owner._currentScope.Value = _prior;
                }
            }
        }

        private sealed class ScopeCapturingLogger : ILogger
        {
            private readonly string _category;
            private readonly ScopeCapturingLoggerProvider _provider;

            public ScopeCapturingLogger(string category, ScopeCapturingLoggerProvider provider)
            {
                _category = category;
                _provider = provider;
            }

            public IDisposable BeginScope<TState>(TState state) where TState : notnull
                => _provider.PushScope(state);

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(
                LogLevel logLevel,
                EventId eventId,
                TState state,
                Exception? exception,
                Func<TState, Exception?, string> formatter)
            {
                var message = formatter(state, exception);
                var stateDict = new Dictionary<string, object?>(StringComparer.Ordinal);
                if (state is IEnumerable<KeyValuePair<string, object?>> pairs)
                {
                    foreach (var kv in pairs)
                    {
                        stateDict[kv.Key] = kv.Value;
                    }
                }

                _provider.Record(new CapturedEntry(
                    _category,
                    logLevel,
                    message,
                    stateDict,
                    _provider.SnapshotScopeValues()));
            }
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
