// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#if NET8_0_OR_GREATER

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Azure.AI.AgentServer.Core.Internal;
using Azure.AI.AgentServer.Core.Streaming;
using Azure.AI.AgentServer.Core.Tasks;
using Azure.AI.AgentServer.Core.Tasks.Engine;
using Azure.AI.AgentServer.Core.Tasks.Providers;
using Azure.AI.AgentServer.Core.Tasks.Serialization;
using Azure.Core;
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

namespace Azure.AI.AgentServer.Core.Tests.Tasks;

/// <summary>
/// Regression tests for durable-task telemetry session persistence, recovery,
/// resume refresh/backfill, steering, retries, and scope hygiene (plan C5–C8).
/// </summary>
[TestFixture]
[NonParallelizable]
public sealed class TaskTelemetrySessionTests
{
    private const string PublicSessionId = "cust-public-01";
    private const string UpdatedSessionId = "cust-public-02";
    private const string ConflictingRequestSession = "req-conflict-99";
    private const string NativeEnvSessionId = "wp-native-01";

    private string _sourceName = null!;
    private ActivitySource _handlerSource = null!;
    private CapturingSpanExporter _spanExporter = null!;
    private CapturingLogExporter _logExporter = null!;
    private TracerProvider _tracerProvider = null!;
    private ILoggerFactory _loggerFactory = null!;
    private ILogger _engineLogger = null!;
    private ILogger _handlerLogger = null!;

    [SetUp]
    public void SetUp()
    {
        _sourceName = $"Test.TaskTelemetry.{Guid.NewGuid():N}";
        _handlerSource = new ActivitySource(_sourceName);
        _spanExporter = new CapturingSpanExporter();
        _logExporter = new CapturingLogExporter();
        _tracerProvider = Sdk.CreateTracerProviderBuilder()
            .SetSampler(new AlwaysOnSampler())
            .AddSource(_sourceName)
            .AddProcessor(new FoundryEnrichmentProcessor())
            .AddProcessor(new SimpleActivityExportProcessor(_spanExporter))
            .Build()!;
        _loggerFactory = LoggerFactory.Create(logging => logging.AddOpenTelemetry(options =>
        {
            options.IncludeFormattedMessage = true;
            options.AddProcessor(new BaggageToLogProcessor());
            options.AddProcessor(new SimpleLogRecordExportProcessor(_logExporter));
        }));
        _engineLogger = _loggerFactory.CreateLogger(TaskTelemetry.Category);
        _handlerLogger = _loggerFactory.CreateLogger("Test.Handler");
    }

    [TearDown]
    public void TearDown()
    {
        _loggerFactory?.Dispose();
        _tracerProvider?.Dispose();
        _logExporter?.Dispose();
        _spanExporter?.Dispose();
        _handlerSource?.Dispose();
        Environment.SetEnvironmentVariable("FOUNDRY_MEMORY_SNAPSHOT_ENABLED", null);
        Environment.SetEnvironmentVariable("FOUNDRY_AGENT_SESSION_ID", null);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT", null);
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_PROTOCOL", null);
        FoundryEnvironment.Reload();
    }

    // ── C5: create persists telemetry_session_id iff ambient is present ──

    [Test]
    public async Task C5_OneShotCreate_PersistsSlotWhenAmbientPresent_AndOmitsWhenAbsent()
    {
        using var host = TaskTestHost.Create(sessionId: NativeEnvSessionId, logger: _engineLogger);
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        host.Builder.AddTask<string, string>("one-shot", async (ctx, ct) =>
        {
            entered.TrySetResult();
            await release.Task.WaitAsync(ct);
            return ctx.Input;
        });

        // With ambient session baggage -> slot persisted; envelope session_id unchanged.
        using (var req = new Activity("request").Start())
        {
            req.SetBaggage(PlatformSessionTelemetry.BaggageKey, PublicSessionId);
            var run = await host.Invoker.StartAsync<string, string>(
                "one-shot", "hello", new RunOptions { TaskId = "t-oneshot-with-slot" });
            await entered.Task.WaitAsync(TimeSpan.FromSeconds(5));

            var record = await host.Store.GetAsync("t-oneshot-with-slot");
            Assert.That(record, Is.Not.Null);
            Assert.That(record!.SessionId, Is.EqualTo(NativeEnvSessionId));
            Assert.That(PlatformSessionTelemetry.ReadSlot(record.Payload), Is.EqualTo(PublicSessionId));

            release.TrySetResult();
            await run.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        }

        // Without ambient session baggage -> no telemetry_session_id key in payload.
        var entered2 = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release2 = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        host.Builder.AddTask<string, string>("one-shot-noslot", async (ctx, ct) =>
        {
            entered2.TrySetResult();
            await release2.Task.WaitAsync(ct);
            return ctx.Input;
        });

        var saved = Activity.Current;
        Activity.Current = null;
        try
        {
            var run2 = await host.Invoker.StartAsync<string, string>(
                "one-shot-noslot", "hello", new RunOptions { TaskId = "t-oneshot-no-slot" });
            await entered2.Task.WaitAsync(TimeSpan.FromSeconds(5));

            var record2 = await host.Store.GetAsync("t-oneshot-no-slot");
            Assert.That(record2, Is.Not.Null);
            Assert.That(((JsonObject)record2!.Payload).ContainsKey(TaskWireKeys.PayloadTelemetrySessionId), Is.False);

            release2.TrySetResult();
            await run2.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        }
        finally
        {
            Activity.Current = saved;
        }
    }

    [Test]
    public async Task C5_MultiTurnCreate_PersistsSlotWhenAmbientPresent_AndOmitsWhenAbsent()
    {
        using var host = TaskTestHost.Create(sessionId: NativeEnvSessionId, logger: _engineLogger);
        host.Builder.AddMultiTurnTask<string, string>("mt", (ctx, _) => Task.FromResult("ok:" + ctx.Input));

        using (var req = new Activity("request").Start())
        {
            req.SetBaggage(PlatformSessionTelemetry.BaggageKey, PublicSessionId);
            var run = await host.Invoker.StartAsync<string, string>(
                "mt", "turn-1", new RunOptions { TaskId = "t-mt-with-slot" });
            await run.Completion.WaitAsync(TimeSpan.FromSeconds(5));

            var record = await host.Store.GetAsync("t-mt-with-slot");
            Assert.That(record, Is.Not.Null);
            Assert.That(record!.SessionId, Is.EqualTo(NativeEnvSessionId));
            Assert.That(PlatformSessionTelemetry.ReadSlot(record.Payload), Is.EqualTo(PublicSessionId));
        }

        var saved = Activity.Current;
        Activity.Current = null;
        try
        {
            var run2 = await host.Invoker.StartAsync<string, string>(
                "mt", "turn-1", new RunOptions { TaskId = "t-mt-no-slot" });
            await run2.Completion.WaitAsync(TimeSpan.FromSeconds(5));

            var record2 = await host.Store.GetAsync("t-mt-no-slot");
            Assert.That(record2, Is.Not.Null);
            Assert.That(((JsonObject)record2!.Payload).ContainsKey(TaskWireKeys.PayloadTelemetrySessionId), Is.False);
        }
        finally
        {
            Activity.Current = saved;
        }
    }

    // ── C6: recovery paths ──────────────────────────────────────────────

    [Test]
    public async Task C6_RecoveryScanner_NoActivity_FillsSpanTagBaggageAndLogs_WithoutRewritingSlot()
    {
        using var host1 = TaskTestHost.Create(sessionId: NativeEnvSessionId, logger: _engineLogger);
        host1.Builder.AddMultiTurnTask<string, string>("rec-scan", async (ctx, ct) =>
        {
            if (ctx.EntryMode == EntryMode.Fresh)
            {
                await ctx.ExitForRecoveryAsync(ct);
            }

            return "done";
        });

        using (var req = new Activity("create-req").Start())
        {
            req.SetBaggage(PlatformSessionTelemetry.BaggageKey, PublicSessionId);
            host1.SignalShutdown();
            var run1 = await host1.Invoker.StartAsync<string, string>(
                "rec-scan", "p1", new RunOptions { TaskId = "t-rec-scan" });
            await host1.WaitUntilInactiveAsync(run1.TaskId, TimeSpan.FromSeconds(5));
        }

        // Restart with a fresh engine and run RecoveryScanner with Activity.Current == null.
        var recoveredDone = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        string? childBaggage = null;
        string? childTag = null;
        using var host2 = host1.Restart(new TaskRegistry(), logger: _engineLogger);
        host2.Builder.AddMultiTurnTask<string, string>("rec-scan", (ctx, _) =>
        {
            using var child = _handlerSource.StartActivity("recovered-child")!;
            childBaggage = child.GetBaggageItem(PlatformSessionTelemetry.BaggageKey);
            childTag = child.GetTagItem(PlatformSessionTelemetry.TagName)?.ToString();
            _handlerLogger.LogInformation("handler-recovered-scan");
            recoveredDone.TrySetResult();
            return Task.FromResult("recovered");
        });

        var saved = Activity.Current;
        Activity.Current = null;
        try
        {
            var scanner = new RecoveryScanner(host2.Engine);
            int dispatched = await scanner.ScanAsync();
            Assert.That(dispatched, Is.EqualTo(1));
            Assert.That(PlatformSessionTelemetry.Override, Is.Null, "Override must not leak to scanner caller");

            await recoveredDone.Task.WaitAsync(TimeSpan.FromSeconds(5));
            await host2.WaitForStatusAsync("t-rec-scan", TaskWireKeys.StatusSuspended, TimeSpan.FromSeconds(5));
        }
        finally
        {
            Activity.Current = saved;
        }

        Assert.That(childTag, Is.EqualTo(PublicSessionId));
        Assert.That(childBaggage, Is.EqualTo(PublicSessionId), "Option 2: missing baggage filled on new span");

        var reclaimedLog = _logExporter.Logs.FirstOrDefault(l => l.Message?.Contains("Reclaimed stale task t-rec-scan", StringComparison.Ordinal) == true);
        var recoveredLog = _logExporter.Logs.FirstOrDefault(l => l.Message?.Contains("Recovered task t-rec-scan", StringComparison.Ordinal) == true);
        var handlerLog = _logExporter.Logs.FirstOrDefault(l => l.Message == "handler-recovered-scan");

        Assert.That(reclaimedLog, Is.Not.Null);
        Assert.That(recoveredLog, Is.Not.Null);
        Assert.That(handlerLog, Is.Not.Null);
        Assert.That(reclaimedLog!.Attributes[PlatformSessionTelemetry.BaggageKey], Is.EqualTo(PublicSessionId));
        Assert.That(recoveredLog!.Attributes[PlatformSessionTelemetry.BaggageKey], Is.EqualTo(PublicSessionId));
        Assert.That(handlerLog!.Attributes[PlatformSessionTelemetry.BaggageKey], Is.EqualTo(PublicSessionId));

        // Slot remained intact (recovered never overwrote or dropped it).
        var after = await host2.Store.GetAsync("t-rec-scan");
        Assert.That(PlatformSessionTelemetry.ReadSlot(after!.Payload), Is.EqualTo(PublicSessionId));
    }

    [Test]
    public async Task C6_GetActiveRunReclaim_UnderConflictingRequestBaggage_UsesSlotForAttributesKeepsParentBaggageUntouched()
    {
        using var host1 = TaskTestHost.Create(sessionId: NativeEnvSessionId, logger: _engineLogger);
        host1.Builder.AddTask<string, string>("reclaim-job", async (ctx, ct) =>
        {
            if (ctx.EntryMode == EntryMode.Fresh)
            {
                await ctx.ExitForRecoveryAsync(ct);
            }

            return "done";
        });

        using (var createReq = new Activity("create-req").Start())
        {
            createReq.SetBaggage(PlatformSessionTelemetry.BaggageKey, PublicSessionId);
            host1.SignalShutdown();
            var run1 = await host1.Invoker.StartAsync<string, string>(
                "reclaim-job", "payload", new RunOptions { TaskId = "t-reclaim-conflict" });
            await host1.WaitUntilInactiveAsync(run1.TaskId, TimeSpan.FromSeconds(5));
        }

        string? childTag = null;
        string? childBaggage = null;
        using var host2 = host1.Restart(new TaskRegistry(), logger: _engineLogger);
        host2.Builder.AddTask<string, string>("reclaim-job", (ctx, _) =>
        {
            using var child = _handlerSource.StartActivity("reclaim-child")!;
            childTag = child.GetTagItem(PlatformSessionTelemetry.TagName)?.ToString();
            childBaggage = child.GetBaggageItem(PlatformSessionTelemetry.BaggageKey);
            _handlerLogger.LogInformation("handler-reclaim-conflict");
            return Task.FromResult("done");
        });

        using (var callerReq = new Activity("caller-req").Start())
        {
            callerReq.SetBaggage(PlatformSessionTelemetry.BaggageKey, ConflictingRequestSession);
            callerReq.SetTag(PlatformSessionTelemetry.TagName, ConflictingRequestSession);

            var active = await host2.Invoker.GetActiveRunAsync<string>("reclaim-job", "t-reclaim-conflict");
            Assert.That(active, Is.Not.Null);

            // Caller's Activity and Override must remain untouched immediately after GetActiveRunAsync returns.
            Assert.That(PlatformSessionTelemetry.Override, Is.Null);
            Assert.That(callerReq.GetBaggageItem(PlatformSessionTelemetry.BaggageKey), Is.EqualTo(ConflictingRequestSession));
            Assert.That(callerReq.GetTagItem(PlatformSessionTelemetry.TagName), Is.EqualTo(ConflictingRequestSession));

            await active!.Completion.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.That(callerReq.GetBaggageItem(PlatformSessionTelemetry.BaggageKey), Is.EqualTo(ConflictingRequestSession));
            Assert.That(callerReq.GetTagItem(PlatformSessionTelemetry.TagName), Is.EqualTo(ConflictingRequestSession));
        }

        Assert.That(childTag, Is.EqualTo(PublicSessionId));
        Assert.That(childBaggage, Is.EqualTo(ConflictingRequestSession),
            "Option 2: differing dispatcher baggage is preserved; attributes carry the task's slot");

        var handlerLog = _logExporter.Logs.FirstOrDefault(l => l.Message == "handler-reclaim-conflict");
        var reclaimedLog = _logExporter.Logs.FirstOrDefault(l => l.Message?.Contains("Reclaimed stale task t-reclaim-conflict", StringComparison.Ordinal) == true);
        Assert.That(handlerLog, Is.Not.Null);
        Assert.That(reclaimedLog, Is.Not.Null);
        Assert.That(handlerLog!.Attributes[PlatformSessionTelemetry.BaggageKey], Is.EqualTo(PublicSessionId));
        Assert.That(reclaimedLog!.Attributes[PlatformSessionTelemetry.BaggageKey], Is.EqualTo(PublicSessionId));
    }

    [Test]
    public async Task C6_OneShot409Collision_UsesPersistedSlotAndLeavesCallerUntouched()
    {
        using var host1 = TaskTestHost.Create(sessionId: NativeEnvSessionId, logger: _engineLogger);
        host1.Builder.AddTask<string, string>("collide-job", async (ctx, ct) =>
        {
            if (ctx.EntryMode == EntryMode.Fresh)
            {
                await ctx.ExitForRecoveryAsync(ct);
            }

            return "done";
        });

        using (var createReq = new Activity("create-req").Start())
        {
            createReq.SetBaggage(PlatformSessionTelemetry.BaggageKey, PublicSessionId);
            host1.SignalShutdown();
            var run1 = await host1.Invoker.StartAsync<string, string>(
                "collide-job", "payload", new RunOptions { TaskId = "t-409-collide" });
            await host1.WaitUntilInactiveAsync(run1.TaskId, TimeSpan.FromSeconds(5));
        }

        string? childTag = null;
        using var host2 = host1.Restart(new TaskRegistry(), logger: _engineLogger);
        host2.Builder.AddTask<string, string>("collide-job", (ctx, _) =>
        {
            using var child = _handlerSource.StartActivity("collide-child")!;
            childTag = child.GetTagItem(PlatformSessionTelemetry.TagName)?.ToString();
            _handlerLogger.LogInformation("handler-409-collide");
            return Task.FromResult("done");
        });

        using (var callerReq = new Activity("caller-req").Start())
        {
            callerReq.SetBaggage(PlatformSessionTelemetry.BaggageKey, ConflictingRequestSession);
            callerReq.SetTag(PlatformSessionTelemetry.TagName, ConflictingRequestSession);

            var run2 = await host2.Invoker.StartAsync<string, string>(
                "collide-job", "payload", new RunOptions { TaskId = "t-409-collide" });

            Assert.That(PlatformSessionTelemetry.Override, Is.Null);
            Assert.That(callerReq.GetBaggageItem(PlatformSessionTelemetry.BaggageKey), Is.EqualTo(ConflictingRequestSession));
            Assert.That(callerReq.GetTagItem(PlatformSessionTelemetry.TagName), Is.EqualTo(ConflictingRequestSession));

            await run2.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        }

        Assert.That(childTag, Is.EqualTo(PublicSessionId));
        var handlerLog = _logExporter.Logs.FirstOrDefault(l => l.Message == "handler-409-collide");
        Assert.That(handlerLog, Is.Not.Null);
        Assert.That(handlerLog!.Attributes[PlatformSessionTelemetry.BaggageKey], Is.EqualTo(PublicSessionId));
    }

    [Test]
    public async Task C6_MultiTurnInlineInProgressReclaim_UsesPersistedSlotWithoutRewritingSlot()
    {
        using var host1 = TaskTestHost.Create(sessionId: NativeEnvSessionId, logger: _engineLogger);
        host1.Builder.AddMultiTurnTask<string, string>("mt-reclaim", async (ctx, ct) =>
        {
            if (ctx.EntryMode == EntryMode.Fresh)
            {
                await ctx.ExitForRecoveryAsync(ct);
            }

            return "done";
        });

        using (var createReq = new Activity("create-req").Start())
        {
            createReq.SetBaggage(PlatformSessionTelemetry.BaggageKey, PublicSessionId);
            host1.SignalShutdown();
            var run1 = await host1.Invoker.StartAsync<string, string>(
                "mt-reclaim", "turn-1", new RunOptions { TaskId = "t-mt-inline-reclaim" });
            await host1.WaitUntilInactiveAsync(run1.TaskId, TimeSpan.FromSeconds(5));
        }

        string? childTag = null;
        using var host2 = host1.Restart(new TaskRegistry(), logger: _engineLogger);
        host2.Builder.AddMultiTurnTask<string, string>("mt-reclaim", (ctx, _) =>
        {
            using var child = _handlerSource.StartActivity("mt-inline-child")!;
            childTag = child.GetTagItem(PlatformSessionTelemetry.TagName)?.ToString();
            _handlerLogger.LogInformation("handler-mt-inline-reclaim");
            return Task.FromResult("recovered");
        });

        using (var callerReq = new Activity("caller-req").Start())
        {
            callerReq.SetBaggage(PlatformSessionTelemetry.BaggageKey, ConflictingRequestSession);
            var run2 = await host2.Invoker.StartAsync<string, string>(
                "mt-reclaim", "turn-2", new RunOptions { TaskId = "t-mt-inline-reclaim" });
            Assert.That(PlatformSessionTelemetry.Override, Is.Null);
            await run2.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        }

        Assert.That(childTag, Is.EqualTo(PublicSessionId));
        var handlerLog = _logExporter.Logs.FirstOrDefault(l => l.Message == "handler-mt-inline-reclaim");
        Assert.That(handlerLog, Is.Not.Null);
        Assert.That(handlerLog!.Attributes[PlatformSessionTelemetry.BaggageKey], Is.EqualTo(PublicSessionId));

        // Recovered entry must NOT overwrite the slot with ConflictingRequestSession.
        var record = await host2.Store.GetAsync("t-mt-inline-reclaim");
        Assert.That(PlatformSessionTelemetry.ReadSlot(record!.Payload), Is.EqualTo(PublicSessionId));
    }

    [Test]
    public async Task C6_SnapshotAfterRestoreRecovery_UsesPersistedSlotAndLeavesRestoreRequestUntouched()
    {
        Environment.SetEnvironmentVariable("FOUNDRY_MEMORY_SNAPSHOT_ENABLED", "true");
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT", "http://localhost:4318");
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_PROTOCOL", "http/protobuf");
        FoundryEnvironment.Reload();

        string tempDir = Path.Combine(Path.GetTempPath(), "agentserver-snap-tel-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            var store = new LocalTaskStore(tempDir);
            // Seed an in_progress record with an expired lease matching the restored session owner.
            var agentName = FoundryEnvironment.AgentName ?? TaskEngineConstants.DefaultAgentName;
            var restoredOwner = LeaseManager.FormatOwner(agentName, "restored-session");
            await store.CreateAsync(new TaskCreateRequest
            {
                Id = "t-snap-rec",
                AgentName = agentName,
                SessionId = "restored-session",
                Title = "snapshot task",
                Status = TaskWireKeys.StatusInProgress,
                LeaseOwner = restoredOwner,
                LeaseInstanceId = "old-worker",
                LeaseDurationSeconds = 60,
                Payload = new JsonObject
                {
                    [TaskWireKeys.PayloadInput] = "work",
                    [TaskWireKeys.PayloadTurnStartedAt] = DateTimeOffset.UtcNow.ToString("O"),
                    [TaskWireKeys.PayloadSchemaVersion] = TaskWireKeys.SchemaVersionValue,
                    [TaskWireKeys.PayloadTelemetrySessionId] = PublicSessionId,
                },
                Source = new JsonObject
                {
                    [TaskWireKeys.SourceType] = TaskWireKeys.SourceTypeValue,
                    [TaskWireKeys.SourceName] = "snap-job",
                    [TaskWireKeys.SourceServerVersion] = "test",
                    [TaskWireKeys.SourceHostingEnvironment] = string.Empty,
                },
                Tags = new Dictionary<string, string> { [TaskWireKeys.TagTaskName] = "snap-job" },
            });
            await store.PatchAsync(
                "t-snap-rec",
                new TaskPatchRequest
                {
                    LeaseOwner = restoredOwner,
                    LeaseInstanceId = "old-worker",
                    LeaseDurationSeconds = 0,
                },
                ifMatch: null);

            var recoveredDone = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            string? childTag = null;
            using var appLogExporter = new CapturingLogExporter();
            using var otlpHandler = new NoOpOtlpHandler();

            var builder = AgentHost.CreateBuilder();
            builder.WebApplicationBuilder.WebHost.UseTestServer();
            builder.ConfigureTracing(t => t.AddSource(_sourceName));
            builder.Services.ConfigureAll<OtlpExporterOptions>(options =>
            {
                options.Protocol = OtlpExportProtocol.HttpProtobuf;
                options.ExportProcessorType = ExportProcessorType.Simple;
                options.HttpClientFactory = () => new HttpClient(otlpHandler, disposeHandler: false);
            });
            builder.Services.PostConfigure<OpenTelemetryLoggerOptions>(options =>
                options.AddProcessor(new SimpleLogRecordExportProcessor(appLogExporter)));
            builder.SetResilientTasksEnabled();
            builder.Services.AddSingleton<ITaskStore>(store);
            builder.Services.AddResilientTask<string, string>(
                "snap-job",
                (ctx, _) =>
                {
                    using var child = _handlerSource.StartActivity("snap-recovered-child")!;
                    childTag = child.GetTagItem(PlatformSessionTelemetry.TagName)?.ToString();
                    _handlerLogger.LogInformation("handler-snap-recovered");
                    recoveredDone.TrySetResult();
                    return Task.FromResult("ok");
                });

            var app = builder.Build();
            await app.App.StartAsync();
            try
            {
                var client = app.App.GetTestClient();
                using var req = new HttpRequestMessage(HttpMethod.Post, "/_agent/after-restore")
                {
                    Content = new StringContent(
                        """{"session_context":{"session_id":"restored-session","restore_id":"r-1"}}""",
                        Encoding.UTF8,
                        "application/json"),
                };
                req.Headers.Add(PlatformHeaders.SessionId, ConflictingRequestSession);

                using var resp = await client.SendAsync(req);
                Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                await recoveredDone.Task.WaitAsync(TimeSpan.FromSeconds(5));
                await appLogExporter.WaitForMatchAsync(
                    l => l.Message is not null
                        && l.Message.Contains("/_agent/after-restore", StringComparison.Ordinal)
                        && l.Message.Contains("completed", StringComparison.Ordinal),
                    TimeSpan.FromSeconds(5));
            }
            finally
            {
                await app.App.StopAsync();
                await app.App.DisposeAsync();
            }

            Assert.That(childTag, Is.EqualTo(PublicSessionId));
            var handlerLog = _logExporter.Logs.FirstOrDefault(l => l.Message == "handler-snap-recovered");
            Assert.That(handlerLog, Is.Not.Null);
            Assert.That(handlerLog!.Attributes[PlatformSessionTelemetry.BaggageKey], Is.EqualTo(PublicSessionId));

            // The after-restore request's own completion log keeps the restore request's session.
            var restoreCompleteLog = appLogExporter.Logs.First(l =>
                l.Message is not null
                && l.Message.Contains("/_agent/after-restore", StringComparison.Ordinal)
                && l.Message.Contains("completed", StringComparison.Ordinal));
            Assert.That(restoreCompleteLog.Attributes[PlatformSessionTelemetry.BaggageKey], Is.EqualTo(ConflictingRequestSession));
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    [TestCase("absent", false)]
    [TestCase("absent", true)]
    [TestCase("malformed-number", false)]
    [TestCase("malformed-number", true)]
    [TestCase("malformed-string", false)]
    [TestCase("malformed-string", true)]
    public async Task C6_Recovery_LegacyOrMalformedSlot_IgnoredAndFallsBackToAmbientOrNone(
        string slotKind, bool withAmbient)
    {
        using var host = TaskTestHost.Create(sessionId: NativeEnvSessionId, logger: _engineLogger);
        var taskId = $"t-legacy-{slotKind}-{withAmbient}";
        var payload = new JsonObject
        {
            [TaskWireKeys.PayloadInput] = "work",
            [TaskWireKeys.PayloadTurnStartedAt] = DateTimeOffset.UtcNow.ToString("O"),
            [TaskWireKeys.PayloadSchemaVersion] = TaskWireKeys.SchemaVersionValue,
        };
        if (slotKind == "malformed-number")
        {
            payload[TaskWireKeys.PayloadTelemetrySessionId] = 12345;
        }
        else if (slotKind == "malformed-string")
        {
            payload[TaskWireKeys.PayloadTelemetrySessionId] = "bad+slot";
        }

        await host.Store.CreateAsync(new TaskCreateRequest
        {
            Id = taskId,
            AgentName = host.AgentName,
            SessionId = host.SessionId,
            Title = "legacy",
            Status = TaskWireKeys.StatusInProgress,
            LeaseOwner = $"{host.AgentName}|session:{host.SessionId}",
            LeaseInstanceId = "old-worker",
            LeaseDurationSeconds = 60,
            Payload = payload,
            Source = new JsonObject
            {
                [TaskWireKeys.SourceType] = TaskWireKeys.SourceTypeValue,
                [TaskWireKeys.SourceName] = "legacy-job",
                [TaskWireKeys.SourceServerVersion] = "test",
                [TaskWireKeys.SourceHostingEnvironment] = string.Empty,
            },
            Tags = new Dictionary<string, string> { [TaskWireKeys.TagTaskName] = "legacy-job" },
        });
        await host.Store.PatchAsync(
            taskId,
            new TaskPatchRequest
            {
                LeaseOwner = $"{host.AgentName}|session:{host.SessionId}",
                LeaseInstanceId = "old-worker",
                LeaseDurationSeconds = 0,
            },
            ifMatch: null);

        string? childTag = null;
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        host.Builder.AddTask<string, string>("legacy-job", (ctx, _) =>
        {
            using var child = _handlerSource.StartActivity("legacy-child")!;
            childTag = child.GetTagItem(PlatformSessionTelemetry.TagName)?.ToString();
            done.TrySetResult();
            return Task.FromResult("ok");
        });

        var saved = Activity.Current;
        Activity.Current = null;
        try
        {
            if (withAmbient)
            {
                using var req = new Activity("reclaim-req").Start();
                req.SetBaggage(PlatformSessionTelemetry.BaggageKey, PublicSessionId);
                var active = await host.Invoker.GetActiveRunAsync<string>("legacy-job", taskId);
                Assert.That(active, Is.Not.Null);
                await done.Task.WaitAsync(TimeSpan.FromSeconds(5));
                await active!.Completion.WaitAsync(TimeSpan.FromSeconds(5));
            }
            else
            {
                var scanner = new RecoveryScanner(host.Engine);
                await scanner.ScanAsync();
                await done.Task.WaitAsync(TimeSpan.FromSeconds(5));
            }
        }
        finally
        {
            Activity.Current = saved;
        }

        Assert.That(childTag, Is.EqualTo(withAmbient ? PublicSessionId : null));
    }

    // ── C6b: resumed turn refresh, backfill, no-ambient, and ETag conflict retry ──

    [Test]
    public async Task C6b_ResumedSuspendedAndPending_RefreshSlotBackfillLegacyAndPreserveWhenNoAmbient()
    {
        using var host = TaskTestHost.Create(sessionId: NativeEnvSessionId, logger: _engineLogger);
        var observedTags = new ConcurrentQueue<string?>();
        host.Builder.AddMultiTurnTask<string, string>("mt-resume", (ctx, _) =>
        {
            using var child = _handlerSource.StartActivity("resume-child")!;
            observedTags.Enqueue(child.GetTagItem(PlatformSessionTelemetry.TagName)?.ToString());
            return Task.FromResult("r:" + ctx.Input);
        });

        // 1. Create under PublicSessionId -> suspends with slot = PublicSessionId.
        using (var req1 = new Activity("t1").Start())
        {
            req1.SetBaggage(PlatformSessionTelemetry.BaggageKey, PublicSessionId);
            var r1 = await host.Invoker.StartAsync<string, string>("mt-resume", "turn-1", new RunOptions { TaskId = "t-res-1" });
            await r1.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        }

        // 2. Resume suspended under UpdatedSessionId -> ambient wins & PATCH refreshes slot.
        using (var req2 = new Activity("t2").Start())
        {
            req2.SetBaggage(PlatformSessionTelemetry.BaggageKey, UpdatedSessionId);
            var r2 = await host.Invoker.StartAsync<string, string>("mt-resume", "turn-2", new RunOptions { TaskId = "t-res-1" });
            await r2.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        }

        var recAfterRefresh = await host.Store.GetAsync("t-res-1");
        Assert.That(PlatformSessionTelemetry.ReadSlot(recAfterRefresh!.Payload), Is.EqualTo(UpdatedSessionId));

        // 3. Resume suspended with NO ambient -> slot (UpdatedSessionId) used & NOT cleared.
        var saved = Activity.Current;
        Activity.Current = null;
        try
        {
            var r3 = await host.Invoker.StartAsync<string, string>("mt-resume", "turn-3", new RunOptions { TaskId = "t-res-1" });
            Assert.That(PlatformSessionTelemetry.Override, Is.Null);
            await r3.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        }
        finally
        {
            Activity.Current = saved;
        }

        var recAfterNoAmbient = await host.Store.GetAsync("t-res-1");
        Assert.That(PlatformSessionTelemetry.ReadSlot(recAfterNoAmbient!.Payload), Is.EqualTo(UpdatedSessionId));

        Assert.That(observedTags.ToArray(), Is.EqualTo(new[] { PublicSessionId, UpdatedSessionId, UpdatedSessionId }));

        // 4. Legacy pending record with NO slot -> resumed under PublicSessionId backfills slot.
        await host.Store.CreateAsync(new TaskCreateRequest
        {
            Id = "t-pending-legacy",
            AgentName = host.AgentName,
            SessionId = host.SessionId,
            Title = "pending-legacy",
            Status = TaskWireKeys.StatusPending,
            Payload = new JsonObject
            {
                [TaskWireKeys.PayloadInput] = "initial",
                [TaskWireKeys.PayloadSchemaVersion] = TaskWireKeys.SchemaVersionValue,
            },
            Source = new JsonObject
            {
                [TaskWireKeys.SourceType] = TaskWireKeys.SourceTypeValue,
                [TaskWireKeys.SourceName] = "mt-resume",
                [TaskWireKeys.SourceServerVersion] = "test",
                [TaskWireKeys.SourceHostingEnvironment] = string.Empty,
            },
            Tags = new Dictionary<string, string> { [TaskWireKeys.TagTaskName] = "mt-resume" },
        });

        using (var req4 = new Activity("t4").Start())
        {
            req4.SetBaggage(PlatformSessionTelemetry.BaggageKey, PublicSessionId);
            var r4 = await host.Invoker.StartAsync<string, string>("mt-resume", "turn-pending", new RunOptions { TaskId = "t-pending-legacy" });
            await r4.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        }

        var backfilled = await host.Store.GetAsync("t-pending-legacy");
        Assert.That(PlatformSessionTelemetry.ReadSlot(backfilled!.Payload), Is.EqualTo(PublicSessionId));
    }

    [Test]
    public async Task C6b_DriveTurnAsync_EtagConflictRetry_DeepClonesAndReevaluatesSlotAgainstLatestRecord()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "agentserver-etag-slot-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            var innerStore = new LocalTaskStore(tempDir);
            var conflictStore = new DriveTurnConflictStore(innerStore, UpdatedSessionId);
            var registry = new TaskRegistry();
            var streams = new InMemoryEventStreamRegistry(new AgentEventStreamOptions());
            var accessor = new TaskEngineAccessor();
            var builder = new DefaultResilientTaskBuilder(registry, accessor);
            using var engine = new TaskEngine(conflictStore, registry, "agent-a", NativeEnvSessionId, streams, _engineLogger);
            accessor.Bind(engine);

            builder.AddMultiTurnTask<string, string>("mt-etag", (ctx, _) => Task.FromResult("ok:" + ctx.Input));

            // Turn 1: create with PublicSessionId.
            using (var req1 = new Activity("t1").Start())
            {
                req1.SetBaggage(PlatformSessionTelemetry.BaggageKey, PublicSessionId);
                var r1 = await engine.StartAsync<string, string>("mt-etag", "turn-1", new RunOptions { TaskId = "t-etag" });
                await r1.Completion.WaitAsync(TimeSpan.FromSeconds(5));
            }

            // Arm the store to inject one 412 conflict on the next DriveTurnAsync PATCH while
            // updating the persisted record's telemetry_session_id to UpdatedSessionId.
            // Attempt 1 sees slot=PublicSessionId != UpdatedSessionId -> includes slot in PATCH -> 412.
            // Attempt 2 deep-clones base payload, sees latest slot==UpdatedSessionId -> omits slot in PATCH -> succeeds!
            conflictStore.ArmNextResumeConflict();

            using (var req2 = new Activity("t2").Start())
            {
                req2.SetBaggage(PlatformSessionTelemetry.BaggageKey, UpdatedSessionId);
                var r2 = await engine.StartAsync<string, string>("mt-etag", "turn-2", new RunOptions { TaskId = "t-etag" });
                await r2.Completion.WaitAsync(TimeSpan.FromSeconds(5));
            }

            Assert.That(conflictStore.ResumePatchPayloads, Has.Count.EqualTo(2),
                "Expected two PATCH attempts (initial 412 + retry)");
            Assert.That(
                conflictStore.ResumePatchPayloads[0].ContainsKey(TaskWireKeys.PayloadTelemetrySessionId),
                Is.True,
                "First attempt should include telemetry_session_id because persisted slot differed");
            Assert.That(
                conflictStore.ResumePatchPayloads[1].ContainsKey(TaskWireKeys.PayloadTelemetrySessionId),
                Is.False,
                "Retried attempt must re-evaluate against latest persisted payload and omit redundant slot");
            Assert.That((string?)conflictStore.ResumePatchPayloads[1][TaskWireKeys.PayloadInput], Is.EqualTo("turn-2"));
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    // ── C7: steered turn and retried turn keep worker session and slot ──

    [Test]
    public async Task C7_SteeredTurn_KeepsWorkerSessionAndPersistedSlot()
    {
        using var host = TaskTestHost.Create(sessionId: NativeEnvSessionId, logger: _engineLogger);
        var turn1Entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var steerTags = new ConcurrentQueue<string?>();

        host.Builder.AddMultiTurnTask<string, string>(
            "mt-steer",
            async (ctx, ct) =>
            {
                using var child = _handlerSource.StartActivity("steer-child")!;
                steerTags.Enqueue(child.GetTagItem(PlatformSessionTelemetry.TagName)?.ToString());
                if (ctx.Input == "turn-1")
                {
                    turn1Entered.TrySetResult();
                    try
                    {
                        await Task.Delay(Timeout.InfiniteTimeSpan, ct);
                    }
                    catch (OperationCanceledException) when (ctx.PendingInputCount > 0)
                    {
                        return "yielded";
                    }
                }

                return "steered:" + ctx.Input;
            },
            steerable: true);

        TaskRun<string> run1;
        using (var req1 = new Activity("t1").Start())
        {
            req1.SetBaggage(PlatformSessionTelemetry.BaggageKey, PublicSessionId);
            run1 = await host.Invoker.StartAsync<string, string>("mt-steer", "turn-1", new RunOptions { TaskId = "t-steer" });
            await turn1Entered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        }

        // Enqueue steering input under a DIFFERENT ambient session.
        TaskRun<string> run2;
        using (var req2 = new Activity("t2").Start())
        {
            req2.SetBaggage(PlatformSessionTelemetry.BaggageKey, ConflictingRequestSession);
            run2 = await host.Invoker.StartAsync<string, string>("mt-steer", "steer-input", new RunOptions { TaskId = "t-steer" });
        }

        await run1.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.That(await run2.Completion.WaitAsync(TimeSpan.FromSeconds(5)), Is.EqualTo("steered:steer-input"));

        Assert.That(steerTags.ToArray(), Is.EqualTo(new[] { PublicSessionId, PublicSessionId }));
        var record = await host.Store.GetAsync("t-steer");
        Assert.That(PlatformSessionTelemetry.ReadSlot(record!.Payload), Is.EqualTo(PublicSessionId));
    }

    [Test]
    public async Task C7_RetriedTurn_AfterRecovery_KeepsTaskSlotAcrossAttemptsAndFailureLog()
    {
        using var host1 = TaskTestHost.Create(sessionId: NativeEnvSessionId, logger: _engineLogger);
        host1.Builder.AddTask<string, string>(
            "retry-job",
            async (ctx, ct) =>
            {
                if (ctx.EntryMode == EntryMode.Fresh)
                {
                    await ctx.ExitForRecoveryAsync(ct);
                }

                return "ok";
            },
            options => options.Retry = new TaskRetryPolicy
            {
                MaxAttempts = 2,
                Delay = DelayStrategy.CreateFixedDelayStrategy(TimeSpan.FromMilliseconds(1)),
            });

        using (var req = new Activity("create").Start())
        {
            req.SetBaggage(PlatformSessionTelemetry.BaggageKey, PublicSessionId);
            host1.SignalShutdown();
            var run1 = await host1.Invoker.StartAsync<string, string>("retry-job", "p", new RunOptions { TaskId = "t-retry" });
            await host1.WaitUntilInactiveAsync(run1.TaskId, TimeSpan.FromSeconds(5));
        }

        var attemptTags = new ConcurrentQueue<string?>();
        int attempts = 0;
        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var host2 = host1.Restart(new TaskRegistry(), logger: _engineLogger);
        host2.Builder.AddTask<string, string>(
            "retry-job",
            (ctx, _) =>
            {
                using var child = _handlerSource.StartActivity("retry-child")!;
                attemptTags.Enqueue(child.GetTagItem(PlatformSessionTelemetry.TagName)?.ToString());
                if (Interlocked.Increment(ref attempts) == 1)
                {
                    throw new InvalidOperationException("transient");
                }

                completed.TrySetResult();
                return Task.FromResult("ok");
            },
            options => options.Retry = new TaskRetryPolicy
            {
                MaxAttempts = 2,
                Delay = DelayStrategy.CreateFixedDelayStrategy(TimeSpan.FromMilliseconds(1)),
            });

        var saved = Activity.Current;
        Activity.Current = null;
        try
        {
            var scanner = new RecoveryScanner(host2.Engine);
            await scanner.ScanAsync();
            await completed.Task.WaitAsync(TimeSpan.FromSeconds(5));
        }
        finally
        {
            Activity.Current = saved;
        }

        Assert.That(attemptTags.ToArray(), Is.EqualTo(new[] { PublicSessionId, PublicSessionId }));
        var failLog = _logExporter.Logs.FirstOrDefault(l =>
            l.Message?.Contains("Resilient task handler failed for task t-retry", StringComparison.Ordinal) == true);
        Assert.That(failLog, Is.Not.Null);
        Assert.That(failLog!.Attributes[PlatformSessionTelemetry.BaggageKey], Is.EqualTo(PublicSessionId));
    }

    // ── C8: end-to-end GetActiveRun reclaim inside an HTTP request ──

    [Test]
    public async Task C8_EndToEnd_GetActiveRunReclaimInsideRequest_LeavesRequestCompletionLogWithRequestSession()
    {
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT", "http://localhost:4318");
        Environment.SetEnvironmentVariable("OTEL_EXPORTER_OTLP_PROTOCOL", "http/protobuf");
        FoundryEnvironment.Reload();

        string tempDir = Path.Combine(Path.GetTempPath(), "agentserver-c8-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            var store = new LocalTaskStore(tempDir);
            var agentName = FoundryEnvironment.AgentName ?? TaskEngineConstants.DefaultAgentName;
            var sessionId = FoundryEnvironment.SessionId ?? TaskEngineConstants.DefaultSessionId;
            var owner = LeaseManager.FormatOwner(agentName, sessionId);

            var handlerRan = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            using var appLogExporter = new CapturingLogExporter();
            using var otlpHandler = new NoOpOtlpHandler();
            TaskDefinition<string, string>? definition = null;

            var builder = AgentHost.CreateBuilder();
            builder.WebApplicationBuilder.WebHost.UseTestServer();
            builder.Services.ConfigureAll<OtlpExporterOptions>(options =>
            {
                options.Protocol = OtlpExportProtocol.HttpProtobuf;
                options.ExportProcessorType = ExportProcessorType.Simple;
                options.HttpClientFactory = () => new HttpClient(otlpHandler, disposeHandler: false);
            });
            builder.Services.PostConfigure<OpenTelemetryLoggerOptions>(options =>
                options.AddProcessor(new SimpleLogRecordExportProcessor(appLogExporter)));
            builder.SetResilientTasksEnabled();
            builder.Services.AddSingleton<ITaskStore>(store);
            definition = builder.Services.AddResilientTask<string, string>(
                "c8-job",
                (ctx, _) =>
                {
                    _handlerLogger.LogInformation("c8-recovered-handler");
                    handlerRan.TrySetResult();
                    return Task.FromResult("ok");
                });
            builder.RegisterProtocol("C8Probe", endpoints =>
            {
                endpoints.MapGet("/reclaim-probe", async () =>
                {
                    var run = await definition!.GetActiveRunAsync("t-c8-reclaim");
                    return Results.Ok(run is not null ? "reclaimed" : "none");
                });
            });

            var app = builder.Build();
            await app.App.StartAsync();
            try
            {
                // Seed after startup so the cold-start recovery scan does not reclaim it before the HTTP request.
                await store.CreateAsync(new TaskCreateRequest
                {
                    Id = "t-c8-reclaim",
                    AgentName = agentName,
                    SessionId = sessionId,
                    Title = "c8",
                    Status = TaskWireKeys.StatusInProgress,
                    LeaseOwner = owner,
                    LeaseInstanceId = "old-worker",
                    LeaseDurationSeconds = 60,
                    Payload = new JsonObject
                    {
                        [TaskWireKeys.PayloadInput] = "work",
                        [TaskWireKeys.PayloadTurnStartedAt] = DateTimeOffset.UtcNow.ToString("O"),
                        [TaskWireKeys.PayloadSchemaVersion] = TaskWireKeys.SchemaVersionValue,
                        [TaskWireKeys.PayloadTelemetrySessionId] = PublicSessionId,
                    },
                    Source = new JsonObject
                    {
                        [TaskWireKeys.SourceType] = TaskWireKeys.SourceTypeValue,
                        [TaskWireKeys.SourceName] = "c8-job",
                        [TaskWireKeys.SourceServerVersion] = "test",
                        [TaskWireKeys.SourceHostingEnvironment] = string.Empty,
                    },
                    Tags = new Dictionary<string, string> { [TaskWireKeys.TagTaskName] = "c8-job" },
                });
                await store.PatchAsync(
                    "t-c8-reclaim",
                    new TaskPatchRequest
                    {
                        LeaseOwner = owner,
                        LeaseInstanceId = "old-worker",
                        LeaseDurationSeconds = 0,
                    },
                    ifMatch: null);

                var client = app.App.GetTestClient();
                using var req = new HttpRequestMessage(HttpMethod.Get, "/reclaim-probe");
                req.Headers.Add(PlatformHeaders.SessionId, ConflictingRequestSession);

                using var resp = await client.SendAsync(req);
                Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(await resp.Content.ReadAsStringAsync(), Does.Contain("reclaimed"));

                await handlerRan.Task.WaitAsync(TimeSpan.FromSeconds(5));
                await appLogExporter.WaitForMatchAsync(
                    l => l.Message is not null
                        && l.Message.Contains("/reclaim-probe", StringComparison.Ordinal)
                        && l.Message.Contains("completed", StringComparison.Ordinal),
                    TimeSpan.FromSeconds(5));
            }
            finally
            {
                await app.App.StopAsync();
                await app.App.DisposeAsync();
            }

            var handlerLog = _logExporter.Logs.FirstOrDefault(l => l.Message == "c8-recovered-handler");
            Assert.That(handlerLog, Is.Not.Null);
            Assert.That(handlerLog!.Attributes[PlatformSessionTelemetry.BaggageKey], Is.EqualTo(PublicSessionId));

            var completionLog = appLogExporter.Logs.First(l =>
                l.Message is not null
                && l.Message.Contains("/reclaim-probe", StringComparison.Ordinal)
                && l.Message.Contains("completed", StringComparison.Ordinal));
            Assert.That(completionLog.Attributes[PlatformSessionTelemetry.BaggageKey], Is.EqualTo(ConflictingRequestSession));
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    // ── Test helpers ────────────────────────────────────────────────────

    private sealed class DriveTurnConflictStore : ITaskStore
    {
        private readonly LocalTaskStore _inner;
        private readonly string _concurrentSlot;
        private int _armed;

        public DriveTurnConflictStore(LocalTaskStore inner, string concurrentSlot)
        {
            _inner = inner;
            _concurrentSlot = concurrentSlot;
        }

        public List<JsonObject> ResumePatchPayloads { get; } = new();

        public void ArmNextResumeConflict() => Interlocked.Exchange(ref _armed, 1);

        public Task<TaskRecord> CreateAsync(TaskCreateRequest request, CancellationToken cancellationToken = default)
            => _inner.CreateAsync(request, cancellationToken);

        public Task<TaskRecord?> GetAsync(string taskId, CancellationToken cancellationToken = default)
            => _inner.GetAsync(taskId, cancellationToken);

        public async Task<TaskRecord> PatchAsync(
            string taskId,
            TaskPatchRequest request,
            string? ifMatch = null,
            CancellationToken cancellationToken = default)
        {
            if (request.PayloadSupplied
                && request.Payload is JsonObject patchObj
                && patchObj.ContainsKey(TaskWireKeys.PayloadTurnStartedAt))
            {
                ResumePatchPayloads.Add((JsonObject)patchObj.DeepClone());

                if (Interlocked.Exchange(ref _armed, 0) == 1)
                {
                    // Simulate a concurrent writer updating the slot before our PATCH lands,
                    // advancing the ETag and triggering a 412 retry in TaskWriteSerializer.
                    await _inner.PatchAsync(
                        taskId,
                        new TaskPatchRequest
                        {
                            Payload = new JsonObject
                            {
                                [TaskWireKeys.PayloadTelemetrySessionId] = _concurrentSlot,
                            },
                            PayloadSupplied = true,
                        },
                        ifMatch: null,
                        cancellationToken).ConfigureAwait(false);

                    throw new TaskStoreException(
                        TaskStoreException.CodeEtagMismatch,
                        412,
                        "Simulated ETag mismatch on DriveTurnAsync.",
                        taskId);
                }
            }

            return await _inner.PatchAsync(taskId, request, ifMatch, cancellationToken).ConfigureAwait(false);
        }

        public Task DeleteAsync(
            string taskId,
            string? ifMatch = null,
            bool force = false,
            bool cascade = false,
            CancellationToken cancellationToken = default)
            => _inner.DeleteAsync(taskId, ifMatch, force, cascade, cancellationToken);

        public Task<TaskListResult> ListAsync(TaskListQuery query, CancellationToken cancellationToken = default)
            => _inner.ListAsync(query, cancellationToken);
    }

    private sealed record CapturedLog(string? Message, Dictionary<string, object?> Attributes);

    private sealed class CapturingSpanExporter : BaseExporter<Activity>
    {
        public override ExportResult Export(in Batch<Activity> batch) => ExportResult.Success;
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

#endif
