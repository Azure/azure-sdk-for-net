// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#if NET8_0_OR_GREATER

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using Azure.AI.AgentServer.Core.Internal;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Trace;

namespace Azure.AI.AgentServer.Core.Tests;

/// <summary>
/// End-to-end tests for session ID baggage propagation and request-span stamping
/// across HTTP requests, WebSocket upgrades, and concurrent requests.
/// </summary>
[TestFixture]
[NonParallelizable]
public class SessionIdBaggagePropagationE2ETests
{
    private const string SessionBaggageKey = "azure.ai.agentserver.session_id";
    private const string SessionTagName = "microsoft.session.id";
    private const string PublicSessionId = "cust-public-01";
    private const string OtherSessionId = "other-value-01";
    private const string SampleTraceParent = "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01";

    [SetUp]
    public void SetUp()
    {
        Environment.SetEnvironmentVariable("APPLICATIONINSIGHTS_CONNECTION_STRING", null);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT", "http://localhost:4318");
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_PROTOCOL", "http/protobuf");
        FoundryEnvironment.Reload();
    }

    [TearDown]
    public void TearDown()
    {
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT", null);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_PROTOCOL", null);
        FoundryEnvironment.Reload();
    }

    [TestCase("header-only", false)]
    [TestCase("header-only", true)]
    [TestCase("baggage-only", false)]
    [TestCase("baggage-only", true)]
    [TestCase("header-over-baggage", false)]
    [TestCase("header-over-baggage", true)]
    public async Task SessionPropagation_SetsHandlerBaggageServerSpanTagAndInboundLogs(
        string mode, bool includeTraceParent)
    {
        using var spanExporter = new CapturingSpanExporter();
        using var logExporter = new CapturingLogExporter();
        string? handlerBaggage = null;
        ActivitySpanId? handlerSpanId = null;

        using var otlpHandler = new NoOpOtlpHandler();
        var builder = AgentHost.CreateBuilder();
        builder.WebApplicationBuilder.WebHost.UseTestServer();
        builder.ConfigureTracing(tracing => tracing
            .AddSource("Microsoft.AspNetCore")
            .AddProcessor(new SimpleActivityExportProcessor(spanExporter)));
        builder.Services.ConfigureAll<OtlpExporterOptions>(options =>
        {
            options.Protocol = OtlpExportProtocol.HttpProtobuf;
            options.ExportProcessorType = ExportProcessorType.Simple;
            options.HttpClientFactory = () => new HttpClient(otlpHandler, disposeHandler: false);
        });
        builder.Services.PostConfigure<OpenTelemetryLoggerOptions>(options =>
            options.AddProcessor(new SimpleLogRecordExportProcessor(logExporter)));
        builder.RegisterProtocol("Probe", endpoints =>
        {
            endpoints.MapGet("/probe", () =>
            {
                handlerBaggage = Activity.Current?.GetBaggageItem(SessionBaggageKey);
                handlerSpanId = Activity.Current?.SpanId;
                return Results.Ok("ok");
            });
        });

        var app = builder.Build();
        await app.App.StartAsync();
        try
        {
            var client = app.App.GetTestClient();
            using var request = new HttpRequestMessage(HttpMethod.Get, "/probe");
            if (includeTraceParent)
            {
                request.Headers.Add("traceparent", SampleTraceParent);
            }

            if (mode == "header-only")
            {
                request.Headers.Add(PlatformHeaders.SessionId, PublicSessionId);
            }
            else if (mode == "baggage-only")
            {
                request.Headers.Add("baggage", $"{SessionBaggageKey}={PublicSessionId}");
            }
            else if (mode == "header-over-baggage")
            {
                request.Headers.Add(PlatformHeaders.SessionId, PublicSessionId);
                request.Headers.Add("baggage", $"{SessionBaggageKey}={OtherSessionId}");
            }

            using var response = await client.SendAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(handlerSpanId, Is.Not.Null, "Expected an active request Activity inside /probe");

            // TestServer resolves SendAsync as soon as the response body flushes, before
            // HostingApplication stops the server Activity and InboundRequestLoggingMiddleware's
            // finally block logs completion. Wait deterministically before stopping the host.
            var probeSpan = await spanExporter.WaitForSpanAsync(handlerSpanId!.Value, TimeSpan.FromSeconds(5));
            await logExporter.WaitForMatchAsync(
                l => string.Equals(l.CategoryName, typeof(InboundRequestLoggingMiddleware).FullName, StringComparison.Ordinal)
                    && l.FormattedMessage is not null
                    && l.FormattedMessage.Contains("/probe", StringComparison.Ordinal)
                    && l.FormattedMessage.Contains("completed", StringComparison.Ordinal),
                TimeSpan.FromSeconds(5));

            Assert.That(handlerBaggage, Is.EqualTo(PublicSessionId),
                $"Handler baggage should be '{PublicSessionId}' for mode={mode}, traceparent={includeTraceParent}");
            Assert.That(probeSpan.Tags.TryGetValue(SessionTagName, out var spanSessionId), Is.True,
                $"Server span must carry '{SessionTagName}'");
            Assert.That(spanSessionId, Is.EqualTo(PublicSessionId));
        }
        finally
        {
            await app.App.StopAsync();
            await app.App.DisposeAsync();
        }

        var inboundCategory = typeof(InboundRequestLoggingMiddleware).FullName;
        var inboundLogs = logExporter.Logs
            .Where(l => string.Equals(l.CategoryName, inboundCategory, StringComparison.Ordinal)
                && l.FormattedMessage is not null
                && l.FormattedMessage.Contains("/probe", StringComparison.Ordinal))
            .ToList();
        Assert.That(inboundLogs, Has.Count.EqualTo(2),
            "Expected both 'starting' and 'completed' logs from InboundRequestLoggingMiddleware");
        Assert.That(
            inboundLogs.Any(l => l.FormattedMessage!.Contains("starting", StringComparison.Ordinal)),
            Is.True,
            "Expected inbound starting log");
        Assert.That(
            inboundLogs.Any(l => l.FormattedMessage!.Contains("completed", StringComparison.Ordinal)),
            Is.True,
            "Expected inbound completed log");
        foreach (var log in inboundLogs)
        {
            Assert.That(log.Attributes.TryGetValue(SessionBaggageKey, out var logSessionId), Is.True,
                $"Inbound log '{log.FormattedMessage}' should carry '{SessionBaggageKey}'");
            Assert.That(logSessionId, Is.EqualTo(PublicSessionId));
        }
    }

    [Test]
    public async Task WebSocketUpgrade_WithSessionHeader_PropagatesBaggageIntoHandler()
    {
        var handlerObserved = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);

        using var otlpHandler = new NoOpOtlpHandler();
        var builder = AgentHost.CreateBuilder();
        builder.WebApplicationBuilder.WebHost.UseTestServer();
        builder.Services.ConfigureAll<OtlpExporterOptions>(options =>
        {
            options.Protocol = OtlpExportProtocol.HttpProtobuf;
            options.ExportProcessorType = ExportProcessorType.Simple;
            options.HttpClientFactory = () => new HttpClient(otlpHandler, disposeHandler: false);
        });
        builder.RegisterProtocol("WsProbe", endpoints =>
        {
            endpoints.Map("/ws-probe", async context =>
            {
                if (!context.WebSockets.IsWebSocketRequest)
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    return;
                }

                using var ws = await context.WebSockets.AcceptWebSocketAsync();
                handlerObserved.TrySetResult(Activity.Current?.GetBaggageItem(SessionBaggageKey));
                var buffer = new byte[64];
                var result = await ws.ReceiveAsync(buffer, context.RequestAborted);
                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await ws.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "bye", context.RequestAborted);
                }
            });
        });

        var app = builder.Build();
        await app.App.StartAsync();
        try
        {
            var wsClient = app.App.GetTestServer().CreateWebSocketClient();
            wsClient.ConfigureRequest = req =>
            {
                req.Headers[PlatformHeaders.SessionId] = PublicSessionId;
            };

            using var socket = await wsClient.ConnectAsync(new Uri("ws://localhost/ws-probe"), CancellationToken.None);
            var observedSession = await handlerObserved.Task.WaitAsync(TimeSpan.FromSeconds(5));
            await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "done", CancellationToken.None);

            Assert.That(observedSession, Is.EqualTo(PublicSessionId));
        }
        finally
        {
            await app.App.StopAsync();
            await app.App.DisposeAsync();
        }
    }

    [Test]
    public async Task ConcurrentRequests_WithDifferentSessionHeaders_StayIsolated()
    {
        var bothEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int enteredCount = 0;

        using var otlpHandler = new NoOpOtlpHandler();
        var builder = AgentHost.CreateBuilder();
        builder.WebApplicationBuilder.WebHost.UseTestServer();
        builder.Services.ConfigureAll<OtlpExporterOptions>(options =>
        {
            options.Protocol = OtlpExportProtocol.HttpProtobuf;
            options.ExportProcessorType = ExportProcessorType.Simple;
            options.HttpClientFactory = () => new HttpClient(otlpHandler, disposeHandler: false);
        });
        builder.RegisterProtocol("ConcurrencyProbe", endpoints =>
        {
            endpoints.MapGet("/concurrent", async (HttpContext ctx) =>
            {
                var beforeBarrier = Activity.Current?.GetBaggageItem(SessionBaggageKey);
                var spanTagBefore = Activity.Current?.GetTagItem(SessionTagName)?.ToString();
                if (Interlocked.Increment(ref enteredCount) == 2)
                {
                    bothEntered.TrySetResult();
                }

                await release.Task.WaitAsync(TimeSpan.FromSeconds(5));
                var afterBarrier = Activity.Current?.GetBaggageItem(SessionBaggageKey);
                var spanTagAfter = Activity.Current?.GetTagItem(SessionTagName)?.ToString();
                await ctx.Response.WriteAsync($"{beforeBarrier}|{afterBarrier}|{spanTagBefore}|{spanTagAfter}");
            });
        });

        var app = builder.Build();
        await app.App.StartAsync();
        try
        {
            var client = app.App.GetTestClient();
            using var req1 = new HttpRequestMessage(HttpMethod.Get, "/concurrent");
            req1.Headers.Add(PlatformHeaders.SessionId, "cust-public-01");
            using var req2 = new HttpRequestMessage(HttpMethod.Get, "/concurrent");
            req2.Headers.Add(PlatformHeaders.SessionId, "cust-public-02");

            var task1 = client.SendAsync(req1);
            var task2 = client.SendAsync(req2);

            await bothEntered.Task.WaitAsync(TimeSpan.FromSeconds(5));
            release.TrySetResult();

            using var resp1 = await task1;
            using var resp2 = await task2;

            Assert.That(resp1.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(resp2.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(await resp1.Content.ReadAsStringAsync(), Is.EqualTo("cust-public-01|cust-public-01|cust-public-01|cust-public-01"));
            Assert.That(await resp2.Content.ReadAsStringAsync(), Is.EqualTo("cust-public-02|cust-public-02|cust-public-02|cust-public-02"));
        }
        finally
        {
            await app.App.StopAsync();
            await app.App.DisposeAsync();
        }
    }

    private sealed record CapturedSpan(ActivitySpanId SpanId, string DisplayName, ActivityKind Kind, Dictionary<string, object?> Tags);

    private sealed record CapturedLog(string? CategoryName, string? FormattedMessage, Dictionary<string, object?> Attributes);

    private sealed class CapturingSpanExporter : BaseExporter<Activity>
    {
        private readonly object _gate = new();
        private readonly List<CapturedSpan> _spans = new();
        private readonly List<(ActivitySpanId SpanId, TaskCompletionSource<CapturedSpan> Tcs)> _waiters = new();

        public Task<CapturedSpan> WaitForSpanAsync(ActivitySpanId spanId, TimeSpan timeout)
        {
            lock (_gate)
            {
                var existing = _spans.FirstOrDefault(s => s.SpanId == spanId);
                if (existing is not null)
                {
                    return Task.FromResult(existing);
                }

                var tcs = new TaskCompletionSource<CapturedSpan>(TaskCreationOptions.RunContinuationsAsynchronously);
                _waiters.Add((spanId, tcs));
                return tcs.Task.WaitAsync(timeout);
            }
        }

        public override ExportResult Export(in Batch<Activity> batch)
        {
            foreach (var activity in batch)
            {
                var tags = new Dictionary<string, object?>(StringComparer.Ordinal);
                foreach (var tag in activity.TagObjects)
                {
                    tags[tag.Key] = tag.Value;
                }

                var captured = new CapturedSpan(activity.SpanId, activity.DisplayName, activity.Kind, tags);
                lock (_gate)
                {
                    _spans.Add(captured);
                    for (int i = _waiters.Count - 1; i >= 0; i--)
                    {
                        if (_waiters[i].SpanId == captured.SpanId)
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

    private sealed class CapturingLogExporter : BaseExporter<LogRecord>
    {
        private readonly object _gate = new();
        private readonly List<CapturedLog> _logs = new();
        private readonly List<(Func<CapturedLog, bool> Predicate, TaskCompletionSource<CapturedLog> Tcs)> _waiters = new();

        public IReadOnlyList<CapturedLog> Logs
        {
            get
            {
                lock (_gate)
                {
                    return _logs.ToArray();
                }
            }
        }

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

                var captured = new CapturedLog(record.CategoryName, record.FormattedMessage, attrs);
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

#endif
