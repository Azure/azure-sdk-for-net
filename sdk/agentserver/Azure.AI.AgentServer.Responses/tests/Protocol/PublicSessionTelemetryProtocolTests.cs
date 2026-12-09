// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Azure.AI.AgentServer.Core;
using Azure.AI.AgentServer.Core.Internal;
using Azure.AI.AgentServer.Core.Tasks.Engine;
using Azure.AI.AgentServer.Core.Tasks.Providers;
using Azure.AI.AgentServer.Core.Tasks.Serialization;
using Azure.AI.AgentServer.Responses.Internal;
using Azure.AI.AgentServer.Responses.Internal.Resilience;
using Azure.AI.AgentServer.Responses.Models;
using Azure.AI.AgentServer.Responses.Tests.E2E.ResilienceContract;
using Azure.AI.AgentServer.Responses.Tests.Helpers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Trace;

namespace Azure.AI.AgentServer.Responses.Tests.Protocol;

/// <summary>
/// E2E protocol tests verifying Responses inherits Core's public-session telemetry
/// across non-streaming, streaming, background, resilient create, recovery, and
/// span enrichment without changing handler-visible session IDs or headers (plan R1–R6).
/// </summary>
[TestFixture]
[NonParallelizable]
public sealed class PublicSessionTelemetryProtocolTests : CrashRecoveryE2ETestBase
{
    private const string PublicSessionId = "cust-public-01";
    private const string NativeEnvSessionId = "wp-native-01";
    private const string BodySessionId = "body-session-X";

    [SetUp]
    public void SetUp()
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", null);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT", null);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_PROTOCOL", null);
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

    private static ActivityListener ListenAll()
    {
        var listener = new ActivityListener
        {
            ShouldListenTo = _ => true,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
        };
        ActivitySource.AddActivityListener(listener);
        return listener;
    }

    private static async IAsyncEnumerable<ResponseStreamEvent> CompleteImmediately(
        ResponseContext context,
        string model,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        await Task.Yield();
        var response = new ResponseObject { Id = context.ResponseId, Model = model };
        yield return new ResponseCreatedEvent { SequenceNumber = 0, Response = response };
        response.SetCompleted();
        yield return new ResponseCompletedEvent { SequenceNumber = 1, Response = response };
    }

    // ── R1: pooled non-stream create ──

    [Test]
    public async Task R1_PooledNonStreamCreate_TelemetryPublic_OperationalSessionIdsUnchanged()
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        FoundryEnvironment.Reload();

        using var listener = ListenAll();
        string? observedBaggage = null;
        string? observedRequestSession = null;
        string? observedContextSession = null;

        var handler = new TestHandler
        {
            EventFactory = (req, ctx, ct) =>
            {
                observedBaggage = Activity.Current?.GetBaggageItem(PlatformSessionTelemetry.BaggageKey);
                observedRequestSession = req.AgentSessionId;
                observedContextSession = FoundryAgentRequestContext.Current.SessionId;
                return CompleteImmediately(ctx, req.Model ?? "test-model", ct);
            },
        };

        using var factory = new TestWebApplicationFactory(handler);
        using var client = factory.CreateClient();

        using var request = new HttpRequestMessage(HttpMethod.Post, "/responses")
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new { model = "test-model", store = true }),
                Encoding.UTF8,
                "application/json"),
        };
        request.Headers.Add(PlatformHeaders.SessionId, PublicSessionId);

        using var response = await client.SendAsync(request);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(response.Headers.GetValues(PlatformHeaders.SessionId).Single(), Is.EqualTo(NativeEnvSessionId));

        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var responseId = body.RootElement.GetProperty("id").GetString()!;
        Assert.That(body.RootElement.GetProperty("agent_session_id").GetString(), Is.EqualTo(NativeEnvSessionId));

        // Verify saved response keeps operational session ID.
        using var getResponse = await client.GetAsync($"/responses/{responseId}");
        Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        using var savedDoc = JsonDocument.Parse(await getResponse.Content.ReadAsStringAsync());
        Assert.That(savedDoc.RootElement.GetProperty("agent_session_id").GetString(), Is.EqualTo(NativeEnvSessionId));

        Assert.Multiple(() =>
        {
            Assert.That(observedBaggage, Is.EqualTo(PublicSessionId));
            Assert.That(observedRequestSession, Is.EqualTo(NativeEnvSessionId));
            Assert.That(observedContextSession, Is.EqualTo(NativeEnvSessionId));
        });
    }

    // ── R2: body agent_session_id=X + header ──

    [Test]
    public async Task R2_BodyAgentSessionIdWithHeader_TelemetryPublic_HandlerAndHeaderBodyValue()
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        FoundryEnvironment.Reload();

        using var listener = ListenAll();
        string? observedBaggage = null;
        string? observedRequestSession = null;
        string? observedContextSession = null;

        var handler = new TestHandler
        {
            EventFactory = (req, ctx, ct) =>
            {
                observedBaggage = Activity.Current?.GetBaggageItem(PlatformSessionTelemetry.BaggageKey);
                observedRequestSession = req.AgentSessionId;
                observedContextSession = FoundryAgentRequestContext.Current.SessionId;
                return CompleteImmediately(ctx, req.Model ?? "test-model", ct);
            },
        };

        using var factory = new TestWebApplicationFactory(handler);
        using var client = factory.CreateClient();

        using var request = new HttpRequestMessage(HttpMethod.Post, "/responses")
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new { model = "test-model", agent_session_id = BodySessionId }),
                Encoding.UTF8,
                "application/json"),
        };
        request.Headers.Add(PlatformHeaders.SessionId, PublicSessionId);

        using var response = await client.SendAsync(request);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(response.Headers.GetValues(PlatformHeaders.SessionId).Single(), Is.EqualTo(BodySessionId));

        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.That(body.RootElement.GetProperty("agent_session_id").GetString(), Is.EqualTo(BodySessionId));

        Assert.Multiple(() =>
        {
            Assert.That(observedBaggage, Is.EqualTo(PublicSessionId));
            Assert.That(observedRequestSession, Is.EqualTo(BodySessionId));
            Assert.That(observedContextSession, Is.EqualTo(NativeEnvSessionId));
        });
    }

    // ── R3: streaming and background=true ──

    [TestCase(true, false)]
    [TestCase(false, true)]
    [TestCase(true, true)]
    public async Task R3_StreamingAndBackground_PropagatePublicSessionBaggageToHandler(
        bool stream, bool background)
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        FoundryEnvironment.Reload();

        using var listener = ListenAll();
        var observedBaggage = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);

        var handler = new TestHandler
        {
            EventFactory = (req, ctx, ct) =>
            {
                observedBaggage.TrySetResult(Activity.Current?.GetBaggageItem(PlatformSessionTelemetry.BaggageKey));
                return CompleteImmediately(ctx, req.Model ?? "test-model", ct);
            },
        };

        using var factory = new TestWebApplicationFactory(handler);
        using var client = factory.CreateClient();

        using var request = new HttpRequestMessage(HttpMethod.Post, "/responses")
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new { model = "test-model", stream, background, store = true }),
                Encoding.UTF8,
                "application/json"),
        };
        request.Headers.Add(PlatformHeaders.SessionId, PublicSessionId);

        using var response = await client.SendAsync(request);
        await response.Content.ReadAsStringAsync();

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(response.Headers.GetValues(PlatformHeaders.SessionId).Single(), Is.EqualTo(NativeEnvSessionId));
        Assert.That(await observedBaggage.Task.WaitAsync(TimeSpan.FromSeconds(5)), Is.EqualTo(PublicSessionId));
    }

    // ── R4: resilient path persists telemetry_session_id in task payload ──

    [Test]
    public async Task R4_ResilientBackground_PersistsTelemetrySessionSlotInTaskPayload()
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        FoundryEnvironment.Reload();

        using var listener = ListenAll();
        var handlerStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseHandler = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        var handler = new TestHandler
        {
            EventFactory = (req, ctx, ct) => WaitThenComplete(ctx, handlerStarted, releaseHandler, ct),
        };

        using var factory = NewRecoveringHost(handler);
        using var client = factory.CreateClient();

        using var request = new HttpRequestMessage(HttpMethod.Post, "/responses")
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new { model = "test-model", background = true, store = true }),
                Encoding.UTF8,
                "application/json"),
        };
        request.Headers.Add(PlatformHeaders.SessionId, PublicSessionId);

        using var response = await client.SendAsync(request);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var responseId = body.RootElement.GetProperty("id").GetString()!;

        await handlerStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));

        var store = new LocalTaskStore(TasksDir);
        var record = await store.GetAsync(responseId);
        Assert.That(record, Is.Not.Null, "Expected durable Core task record for resilient background response");
        Assert.That(record!.SessionId, Is.EqualTo(NativeEnvSessionId), "Task storage owner stays operational session");
        Assert.That(PlatformSessionTelemetry.ReadSlot(record.Payload), Is.EqualTo(PublicSessionId));

        releaseHandler.TrySetResult();
        await WaitForStatusAsync(client, responseId, "completed");
    }

    // ── R5: recovery of a seeded record with slot in a no-Activity context ──

    [Test]
    public async Task R5_RecoveryInNoActivityContext_CarriesPublicSessionOnChildSpanTagBaggageAndLogs()
    {
        var responseId = IdGenerator.NewResponseId();
        await SeedDurableEnvelopeAsync(responseId);

        var recoveryPayload = new ResponseRecoveryPayload(
            responseId: responseId,
            disposition: ResponseRecoveryPayload.DispositionReinvoke,
            request: new CreateResponse
            {
                Model = "test-model",
                BackgroundModeEnabled = true,
                StoredOutputEnabled = true,
                StreamingEnabled = false,
            });

        // Seed task record carrying telemetry_session_id = PublicSessionId.
        var store = new LocalTaskStore(TasksDir);
        var taskPayload = new JsonObject
        {
            [TaskWireKeys.PayloadInput] = JsonNode.Parse(recoveryPayload.ToTaskInput().ToString()),
            [TaskWireKeys.PayloadLastInputId] = responseId,
            [TaskWireKeys.PayloadTurnStartedAt] = DateTimeOffset.UtcNow.ToString("O"),
            [TaskWireKeys.PayloadSchemaVersion] = TaskWireKeys.SchemaVersionValue,
            [TaskWireKeys.PayloadTelemetrySessionId] = PublicSessionId,
        };
        await store.CreateAsync(new TaskCreateRequest
        {
            Id = responseId,
            AgentName = TaskEngineConstants.DefaultAgentName,
            SessionId = TaskEngineConstants.DefaultSessionId,
            Title = ResponsesResilientTaskHandler.OneShotTaskName,
            Status = TaskWireKeys.StatusInProgress,
            Payload = taskPayload,
            Source = new JsonObject
            {
                [TaskWireKeys.SourceType] = TaskWireKeys.SourceTypeValue,
                [TaskWireKeys.SourceName] = ResponsesResilientTaskHandler.OneShotTaskName,
                [TaskWireKeys.SourceServerVersion] = "test",
                [TaskWireKeys.SourceHostingEnvironment] = string.Empty,
            },
            Tags = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                [TaskWireKeys.TagTaskName] = ResponsesResilientTaskHandler.OneShotTaskName,
            },
        });

        var childSourceName = $"Test.Responses.R5.{Guid.NewGuid():N}";
        using var childSource = new ActivitySource(childSourceName);
        using var tracerProvider = Sdk.CreateTracerProviderBuilder()
            .SetSampler(new AlwaysOnSampler())
            .AddSource(childSourceName)
            .AddProcessor(new FoundryEnrichmentProcessor())
            .Build()!;
        using var logExporter = new CapturingLogExporter();
        using var loggerFactory = LoggerFactory.Create(logging => logging.AddOpenTelemetry(options =>
        {
            options.IncludeFormattedMessage = true;
            options.AddProcessor(new BaggageToLogProcessor());
            options.AddProcessor(new SimpleLogRecordExportProcessor(logExporter));
        }));
        var handlerLogger = loggerFactory.CreateLogger("Test.R5.Handler");

        var observed = new TaskCompletionSource<(string? Tag, string? Baggage)>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        var handler = new TestHandler
        {
            EventFactory = (req, ctx, ct) =>
            {
                using var child = childSource.StartActivity("r5-recovered-child")!;
                handlerLogger.LogInformation("r5-recovered-log");
                observed.TrySetResult((
                    child.GetTagItem(PlatformSessionTelemetry.TagName)?.ToString(),
                    child.GetBaggageItem(PlatformSessionTelemetry.BaggageKey)));
                return CompleteImmediately(ctx, req.Model ?? "test-model", ct);
            },
        };

        var savedActivity = Activity.Current;
        Activity.Current = null;
        try
        {
            using var factory = NewRecoveringHost(handler);
            using var client = factory.CreateClient();

            var (tag, baggage) = await observed.Task.WaitAsync(TimeSpan.FromSeconds(10));
            await WaitForStatusAsync(client, responseId, "completed");

            Assert.That(tag, Is.EqualTo(PublicSessionId));
            Assert.That(baggage, Is.EqualTo(PublicSessionId));

            var log = await logExporter.WaitForMatchAsync(
                l => l.Message == "r5-recovered-log",
                TimeSpan.FromSeconds(5));
            Assert.That(log.Attributes[PlatformSessionTelemetry.BaggageKey], Is.EqualTo(PublicSessionId));
        }
        finally
        {
            Activity.Current = savedActivity;
        }
    }

    // ── R6: with FoundryEnrichmentProcessor, framework child span and request span carry public microsoft.session.id ──

    [Test]
    public async Task R6_WithFoundryEnrichmentProcessor_RequestAndFrameworkChildSpansCarryPublicSessionTag()
    {
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", NativeEnvSessionId);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT", "http://localhost:4318");
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_PROTOCOL", "http/protobuf");
        FoundryEnvironment.Reload();

        var childSourceName = $"Test.Responses.R6.{Guid.NewGuid():N}";
        using var childSource = new ActivitySource(childSourceName);
        using var spanExporter = new CapturingSpanExporter();
        using var otlpHandler = new NoOpOtlpHandler();
        ActivitySpanId? serverSpanId = null;
        ActivitySpanId? childSpanId = null;

        var handler = new TestHandler
        {
            EventFactory = (req, ctx, ct) =>
            {
                serverSpanId = Activity.Current?.SpanId;
                using var child = childSource.StartActivity("framework-child")!;
                childSpanId = child.SpanId;
                return CompleteImmediately(ctx, req.Model ?? "test-model", ct);
            },
        };

        var builder = AgentHost.CreateBuilder();
        builder.WebApplicationBuilder.WebHost.UseTestServer();
        builder.ConfigureTracing(tracing => tracing
            .SetSampler(new AlwaysOnSampler())
            .AddSource("Microsoft.AspNetCore")
            .AddSource(childSourceName)
            .AddProcessor(new SimpleActivityExportProcessor(spanExporter)));
        builder.Services.ConfigureAll<OtlpExporterOptions>(options =>
        {
            options.Protocol = OtlpExportProtocol.HttpProtobuf;
            options.ExportProcessorType = ExportProcessorType.Simple;
            options.HttpClientFactory = () => new HttpClient(otlpHandler, disposeHandler: false);
        });
        builder.AddResponses<TestHandler>();
        // Replace the DI registration so our EventFactory instance runs.
        builder.Services.AddSingleton<ResponseHandler>(handler);

        var app = builder.Build();
        await app.App.StartAsync();
        try
        {
            var client = app.App.GetTestClient();
            using var request = new HttpRequestMessage(HttpMethod.Post, "/responses")
            {
                Content = new StringContent(
                    JsonSerializer.Serialize(new { model = "test-model" }),
                    Encoding.UTF8,
                    "application/json"),
            };
            request.Headers.Add(PlatformHeaders.SessionId, PublicSessionId);

            using var response = await client.SendAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Headers.GetValues(PlatformHeaders.SessionId).Single(), Is.EqualTo(NativeEnvSessionId));
            Assert.That(serverSpanId, Is.Not.Null);
            Assert.That(childSpanId, Is.Not.Null);

            var serverSpan = await spanExporter.WaitForSpanAsync(serverSpanId!.Value, TimeSpan.FromSeconds(5));
            var childSpan = await spanExporter.WaitForSpanAsync(childSpanId!.Value, TimeSpan.FromSeconds(5));

            Assert.That(serverSpan.Tags[PlatformSessionTelemetry.TagName], Is.EqualTo(PublicSessionId));
            Assert.That(childSpan.Tags[PlatformSessionTelemetry.TagName], Is.EqualTo(PublicSessionId));
        }
        finally
        {
            await app.App.StopAsync();
            await app.App.DisposeAsync();
        }
    }

    private static async IAsyncEnumerable<ResponseStreamEvent> WaitThenComplete(
        ResponseContext context,
        TaskCompletionSource started,
        TaskCompletionSource release,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        var response = new ResponseObject { Id = context.ResponseId, Model = "test-model" };
        yield return new ResponseCreatedEvent { SequenceNumber = 0, Response = response };
        started.TrySetResult();
        await release.Task.WaitAsync(ct).ConfigureAwait(false);
        response.SetCompleted();
        yield return new ResponseCompletedEvent { SequenceNumber = 1, Response = response };
    }

    private sealed record CapturedSpan(ActivitySpanId SpanId, Dictionary<string, object?> Tags);

    private sealed record CapturedLog(string? Message, Dictionary<string, object?> Attributes);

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

                var captured = new CapturedSpan(activity.SpanId, tags);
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
