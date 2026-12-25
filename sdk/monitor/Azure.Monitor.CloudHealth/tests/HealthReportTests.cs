// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.IO;
using System.Linq;
using System.Text.Json;
using Azure.Core;
using NUnit.Framework;

namespace Azure.Monitor.CloudHealth.Tests
{
    public class HealthReportTests
    {
        [Test]
        public void MinimalReportOmitsOptionalProperties()
        {
            var report = new HealthReport("signal", CloudHealthState.Healthy);

            using JsonDocument document = SerializeRequest(report);

            Assert.That(document.RootElement.EnumerateObject().Select(property => property.Name),
                Is.EquivalentTo(new[] { "signalName", "healthState" }));
            Assert.That(document.RootElement.GetProperty("signalName").GetString(), Is.EqualTo("signal"));
            Assert.That(document.RootElement.GetProperty("healthState").GetString(), Is.EqualTo("Healthy"));
        }

        [Test]
        public void ReportSerializesAndRoundTripsOptionalPropertiesAndRules()
        {
            var report = new HealthReport("request-latency-p95", CloudHealthState.Healthy)
            {
                DisplayName = "Request latency (95th percentile)",
                Value = 0,
                ExpiresInMinutes = 5,
                AdditionalContext = "Latency < 250 ms; \"healthy\".",
                EvaluationRules = new HealthReportEvaluationRule(
                    new HealthReportThresholdRule(SignalOperator.GreaterThanOrEqual) { Threshold = 500 })
                {
                    DegradedRule = new HealthReportThresholdRule(SignalOperator.GreaterThan) { Threshold = 250 }
                }
            };

            using JsonDocument document = SerializeRequest(report);
            JsonElement root = document.RootElement;

            Assert.That(root.GetProperty("signalName").GetString(), Is.EqualTo("request-latency-p95"));
            Assert.That(root.GetProperty("healthState").GetString(), Is.EqualTo("Healthy"));
            Assert.That(root.GetProperty("displayName").GetString(), Is.EqualTo(report.DisplayName));
            Assert.That(root.GetProperty("value").GetDouble(), Is.Zero);
            Assert.That(root.GetProperty("expiresInMinutes").GetInt32(), Is.EqualTo(5));
            Assert.That(root.GetProperty("additionalContext").GetString(), Is.EqualTo(report.AdditionalContext));
            JsonElement rules = root.GetProperty("evaluationRules");
            Assert.That(rules.GetProperty("unhealthyRule").GetProperty("operator").GetString(), Is.EqualTo("GreaterThanOrEqual"));
            Assert.That(rules.GetProperty("unhealthyRule").GetProperty("threshold").GetDouble(), Is.EqualTo(500));
            Assert.That(rules.GetProperty("degradedRule").GetProperty("operator").GetString(), Is.EqualTo("GreaterThan"));
            Assert.That(rules.GetProperty("degradedRule").GetProperty("threshold").GetDouble(), Is.EqualTo(250));

            HealthReport roundTrip = ModelReaderWriter.Read<HealthReport>(ModelReaderWriter.Write(report));
            using JsonDocument roundTripDocument = SerializeRequest(roundTrip);

            Assert.That(roundTripDocument.RootElement.GetRawText(), Is.EqualTo(root.GetRawText()));
        }

        [Test]
        public void UnknownPropertiesArePreservedForPersistenceButOmittedFromRequests()
        {
            HealthReport report = ModelReaderWriter.Read<HealthReport>(new System.BinaryData(
                """
                {
                    "signalName": "signal",
                    "healthState": "FutureState",
                    "value": null,
                    "expiresInMinutes": null,
                    "futureProperty": { "nested": [1, true] }
                }
                """));

            using JsonDocument persisted = JsonDocument.Parse(ModelReaderWriter.Write(report));
            using JsonDocument request = SerializeRequest(report);

            Assert.That(persisted.RootElement.GetProperty("futureProperty").GetProperty("nested")[1].GetBoolean(), Is.True);
            Assert.That(request.RootElement.TryGetProperty("futureProperty", out _), Is.False);
            Assert.That(request.RootElement.TryGetProperty("value", out _), Is.False);
            Assert.That(request.RootElement.TryGetProperty("expiresInMinutes", out _), Is.False);
            Assert.That(request.RootElement.GetProperty("healthState").GetString(), Is.EqualTo("FutureState"));
        }

        private static JsonDocument SerializeRequest(HealthReport report)
        {
            using RequestContent content = report;
            using var stream = new MemoryStream();
            content.WriteTo(stream, default);
            return JsonDocument.Parse(stream.ToArray());
        }
    }
}
