// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Diagnostics;
using System.Text.Json.Nodes;
using Azure.AI.AgentServer.Core.Internal;
using Azure.AI.AgentServer.Core.Tasks;
using Azure.AI.AgentServer.Core.Tasks.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using NUnit.Framework;
using OpenTelemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Trace;

namespace Azure.AI.AgentServer.Core.Tests;

/// <summary>
/// Unit tests for <see cref="PlatformSessionTelemetry"/> (plan C5b) and processor
/// override / fallback / precedence hygiene (plan C8).
/// </summary>
[TestFixture]
public sealed class PlatformSessionTelemetryTests
{
    private const string PublicSessionId = "cust-public-01";
    private const string OtherSessionId = "other-value-01";

    [TestCase("a", true)]
    [TestCase("cust-public-01", true)]
    [TestCase("AZ_az-09.:test", true)]
    [TestCase("", false)]
    [TestCase(null, false)]
    [TestCase(" cust-public-01", false)]
    [TestCase("cust-public-01 ", false)]
    [TestCase("cust-public-01\n", false)]
    [TestCase("cust\npublic", false)]
    [TestCase("cust+public", false)]
    [TestCase("cust-é-01", false)]
    public void Validate_String_AppliesStrictCharacterAndLengthRules(string? input, bool expectedValid)
    {
        var result = PlatformSessionTelemetry.Validate(input);
        Assert.That(result, Is.EqualTo(expectedValid ? input : null));
    }

    [Test]
    public void Validate_LengthBoundary_256Accepted_257Rejected()
    {
        var maxValid = new string('x', 256);
        var tooLong = new string('x', 257);

        Assert.That(PlatformSessionTelemetry.Validate(maxValid), Is.EqualTo(maxValid));
        Assert.That(PlatformSessionTelemetry.Validate(tooLong), Is.Null);
    }

    [Test]
    public void Validate_StringValues_RequiresSingleValidValue()
    {
        Assert.That(PlatformSessionTelemetry.Validate(StringValues.Empty), Is.Null);
        Assert.That(PlatformSessionTelemetry.Validate(new StringValues(PublicSessionId)), Is.EqualTo(PublicSessionId));
        Assert.That(PlatformSessionTelemetry.Validate(new StringValues(new[] { PublicSessionId, PublicSessionId })), Is.Null);
        Assert.That(PlatformSessionTelemetry.Validate(new StringValues(new[] { PublicSessionId, OtherSessionId })), Is.Null);
        Assert.That(PlatformSessionTelemetry.Validate(new StringValues("bad+value")), Is.Null);
    }

    [TestCase("""{"telemetry_session_id":"cust-public-01"}""", "cust-public-01")]
    [TestCase("""{"telemetry_session_id":""}""", null)]
    [TestCase("""{"telemetry_session_id":" bad "}""", null)]
    [TestCase("""{"telemetry_session_id":"bad+char"}""", null)]
    [TestCase("""{"telemetry_session_id":"bad\nchar"}""", null)]
    [TestCase("""{"telemetry_session_id":12345}""", null)]
    [TestCase("""{"telemetry_session_id":true}""", null)]
    [TestCase("""{"telemetry_session_id":["cust-public-01"]}""", null)]
    [TestCase("""{"telemetry_session_id":{"id":"cust-public-01"}}""", null)]
    [TestCase("""{"telemetry_session_id":null}""", null)]
    [TestCase("""{"input":"hello"}""", null)]
    [TestCase("""["not-an-object"]""", null)]
    [TestCase("""123""", null)]
    [TestCase("\"plain-string\"", null)]
    public void ReadSlot_HandlesAllPayloadShapesWithoutThrowing(string json, string? expected)
    {
        JsonNode? payload = JsonNode.Parse(json);
        Assert.That(PlatformSessionTelemetry.ReadSlot(payload), Is.EqualTo(expected));
    }

    [Test]
    public void ReadSlot_NullAndTooLongString_ReturnNull()
    {
        Assert.That(PlatformSessionTelemetry.ReadSlot(null), Is.Null);

        var payload = new JsonObject
        {
            [TaskWireKeys.PayloadTelemetrySessionId] = new string('a', 257),
        };
        Assert.That(PlatformSessionTelemetry.ReadSlot(payload), Is.Null);
    }

    [TestCase(EntryMode.Fresh, "slot-01", "amb-01", "amb-01")]
    [TestCase(EntryMode.Fresh, "slot-01", null, "slot-01")]
    [TestCase(EntryMode.Fresh, null, "amb-01", "amb-01")]
    [TestCase(EntryMode.Fresh, null, null, null)]
    [TestCase(EntryMode.Resumed, "slot-01", "amb-01", "amb-01")]
    [TestCase(EntryMode.Resumed, "slot-01", null, "slot-01")]
    [TestCase(EntryMode.Resumed, null, "amb-01", "amb-01")]
    [TestCase(EntryMode.Resumed, null, null, null)]
    [TestCase(EntryMode.Recovered, "slot-01", "amb-01", "slot-01")]
    [TestCase(EntryMode.Recovered, "slot-01", null, "slot-01")]
    [TestCase(EntryMode.Recovered, null, "amb-01", "amb-01")]
    [TestCase(EntryMode.Recovered, null, null, null)]
    public void Select_RespectsEntryModePrecedence(
        EntryMode mode, string? slot, string? ambient, string? expected)
    {
        Assert.That(PlatformSessionTelemetry.Select(slot, ambient, mode), Is.EqualTo(expected));
    }

    [Test]
    public void EnterScope_NoOpWhenNullInvalidOrEqualToAmbient_AndRestoresPreviousOnDispose()
    {
        Assert.That(PlatformSessionTelemetry.Override, Is.Null);

        // Null and invalid are no-ops.
        using (PlatformSessionTelemetry.EnterScope(null))
        {
            Assert.That(PlatformSessionTelemetry.Override, Is.Null);
        }

        using (PlatformSessionTelemetry.EnterScope("invalid+session"))
        {
            Assert.That(PlatformSessionTelemetry.Override, Is.Null);
        }

        // Equal to Activity baggage ambient is a no-op.
        using (var activity = new Activity("req").Start())
        {
            activity.SetBaggage(PlatformSessionTelemetry.BaggageKey, PublicSessionId);
            Assert.That(PlatformSessionTelemetry.Ambient, Is.EqualTo(PublicSessionId));

            using (PlatformSessionTelemetry.EnterScope(PublicSessionId))
            {
                Assert.That(PlatformSessionTelemetry.Override, Is.Null);
            }

            // Differing value activates override and restores prior on dispose.
            var outer = PlatformSessionTelemetry.EnterScope(OtherSessionId);
            try
            {
                Assert.That(PlatformSessionTelemetry.Override, Is.EqualTo(OtherSessionId));
                Assert.That(PlatformSessionTelemetry.Ambient, Is.EqualTo(OtherSessionId));

                // Nested scope equal to current override is a no-op.
                using (PlatformSessionTelemetry.EnterScope(OtherSessionId))
                {
                    Assert.That(PlatformSessionTelemetry.Override, Is.EqualTo(OtherSessionId));
                }

                Assert.That(PlatformSessionTelemetry.Override, Is.EqualTo(OtherSessionId));

                // Nested differing scope overrides and restores outer on dispose.
                using (PlatformSessionTelemetry.EnterScope("nested-03"))
                {
                    Assert.That(PlatformSessionTelemetry.Override, Is.EqualTo("nested-03"));
                }

                Assert.That(PlatformSessionTelemetry.Override, Is.EqualTo(OtherSessionId));

                // Idempotent double-dispose.
                outer.Dispose();
                Assert.That(PlatformSessionTelemetry.Override, Is.Null);
                outer.Dispose();
                Assert.That(PlatformSessionTelemetry.Override, Is.Null);
            }
            finally
            {
                outer.Dispose();
            }
        }
    }

    [Test]
    public void FoundryEnrichmentProcessor_OverrideStampsTagAndFillsMissingBaggageOnly()
    {
        var sourceName = $"Test.Override.{Guid.NewGuid():N}";
        using var source = new ActivitySource(sourceName);
        using var provider = Sdk.CreateTracerProviderBuilder()
            .AddSource(sourceName)
            .AddProcessor(new FoundryEnrichmentProcessor())
            .Build()!;

        // 1. No parent baggage -> tag stamped AND baggage filled (option 2).
        using (PlatformSessionTelemetry.EnterScope(PublicSessionId))
        {
            using var span = source.StartActivity("no-parent-baggage")!;
            Assert.That(span.GetTagItem(PlatformSessionTelemetry.TagName), Is.EqualTo(PublicSessionId));
            Assert.That(span.GetBaggageItem(PlatformSessionTelemetry.BaggageKey), Is.EqualTo(PublicSessionId));
        }

        // 2. Empty parent baggage -> tag stamped AND baggage filled on child (parent untouched).
        using (var parent = source.StartActivity("empty-parent-baggage")!)
        {
            parent.SetBaggage(PlatformSessionTelemetry.BaggageKey, string.Empty);
            using (PlatformSessionTelemetry.EnterScope(PublicSessionId))
            {
                using var child = source.StartActivity("child")!;
                Assert.That(child.GetTagItem(PlatformSessionTelemetry.TagName), Is.EqualTo(PublicSessionId));
                Assert.That(child.GetBaggageItem(PlatformSessionTelemetry.BaggageKey), Is.EqualTo(PublicSessionId));
            }

            Assert.That(parent.GetBaggageItem(PlatformSessionTelemetry.BaggageKey), Is.EqualTo(string.Empty));
        }

        // 3. Differing non-empty parent baggage -> tag stamped with override; baggage stays parent's (option 2).
        using (var parent = source.StartActivity("conflicting-parent")!)
        {
            parent.SetBaggage(PlatformSessionTelemetry.BaggageKey, OtherSessionId);
            using (PlatformSessionTelemetry.EnterScope(PublicSessionId))
            {
                using var child = source.StartActivity("child")!;
                Assert.That(child.GetTagItem(PlatformSessionTelemetry.TagName), Is.EqualTo(PublicSessionId));
                Assert.That(child.GetBaggageItem(PlatformSessionTelemetry.BaggageKey), Is.EqualTo(OtherSessionId));
            }

            Assert.That(parent.GetBaggageItem(PlatformSessionTelemetry.BaggageKey), Is.EqualTo(OtherSessionId));
        }

        // 4. Outside override -> falls back to baggage.
        using (var parent = source.StartActivity("baggage-fallback")!)
        {
            parent.SetBaggage(PlatformSessionTelemetry.BaggageKey, OtherSessionId);
            using var child = source.StartActivity("child")!;
            Assert.That(child.GetTagItem(PlatformSessionTelemetry.TagName), Is.EqualTo(OtherSessionId));
        }
    }

    [Test]
    public void BaggageToLogProcessor_OverrideWinsOverBaggage_CallSiteWinsOverOverride_FallbackWhenUnset()
    {
        using var exporter = new CapturingLogExporter();
        using var factory = LoggerFactory.Create(logging => logging.AddOpenTelemetry(options =>
        {
            options.AddProcessor(new BaggageToLogProcessor());
            options.AddProcessor(new SimpleLogRecordExportProcessor(exporter));
        }));
        var logger = factory.CreateLogger("test");

        // 1. No Activity, with override -> log carries override.
        var savedActivity = Activity.Current;
        Activity.Current = null;
        try
        {
            using (PlatformSessionTelemetry.EnterScope(PublicSessionId))
            {
                logger.LogInformation("no-activity-override");
            }
        }
        finally
        {
            Activity.Current = savedActivity;
        }

        // 2. Conflicting Activity baggage + override -> override wins; other baggage preserved.
        using (var activity = new Activity("req").Start())
        {
            activity.SetBaggage(PlatformSessionTelemetry.BaggageKey, OtherSessionId);
            activity.SetBaggage("x-request-id", "req-99");

            using (PlatformSessionTelemetry.EnterScope(PublicSessionId))
            {
                logger.LogInformation("override-beats-baggage");

                // 3. Call-site attribute still wins over override.
                var state = new List<KeyValuePair<string, object?>>
                {
                    new(PlatformSessionTelemetry.BaggageKey, "call-site-session"),
                };
                logger.Log(LogLevel.Information, default, state, null, static (_, _) => "call-site-wins");
            }

            // 4. After override disposed -> falls back to Activity baggage.
            logger.LogInformation("fallback-to-baggage");
        }

        Assert.That(exporter.Attributes, Has.Count.EqualTo(4));
        Assert.That(
            exporter.Attributes[0]!.Single(kv => kv.Key == PlatformSessionTelemetry.BaggageKey).Value,
            Is.EqualTo(PublicSessionId));

        Assert.That(
            exporter.Attributes[1]!.Single(kv => kv.Key == PlatformSessionTelemetry.BaggageKey).Value,
            Is.EqualTo(PublicSessionId));
        Assert.That(
            exporter.Attributes[1]!.Single(kv => kv.Key == "x-request-id").Value,
            Is.EqualTo("req-99"));

        Assert.That(
            exporter.Attributes[2]!.Single(kv => kv.Key == PlatformSessionTelemetry.BaggageKey).Value,
            Is.EqualTo("call-site-session"));

        Assert.That(
            exporter.Attributes[3]!.Single(kv => kv.Key == PlatformSessionTelemetry.BaggageKey).Value,
            Is.EqualTo(OtherSessionId));
    }

    private sealed class CapturingLogExporter : BaseExporter<LogRecord>
    {
        public List<KeyValuePair<string, object?>[]?> Attributes { get; } = new();

        public override ExportResult Export(in Batch<LogRecord> batch)
        {
            foreach (var record in batch)
            {
                Attributes.Add(record.Attributes?.ToArray());
            }

            return ExportResult.Success;
        }
    }
}
