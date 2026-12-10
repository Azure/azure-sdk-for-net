// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Linq;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.Identity;
using NUnit.Framework;

namespace Azure.Monitor.CloudHealth.Tests.Samples
{
    public class ReadmeSamples
    {
        [Test]
        public async Task ReadmeExamples()
        {
            #region Snippet:CloudHealth_CreateClient
            var endpoint = new Uri("https://contoso-1f33ba.eastus.data.cloudhealth.azure.com");
            var client = new CloudHealthDataPlaneClient(endpoint, new DefaultAzureCredential());
            #endregion

            var transport = new MockTransport(
                CreateResponse("""
                    {
                      "value": [
                        {
                          "annotationId": "maintenance",
                          "createdAt": "2026-06-05T12:00:00Z",
                          "description": "Planned maintenance."
                        }
                      ],
                      "nextLink": "https://contoso-1f33ba.eastus.data.cloudhealth.azure.com/api/entities/frontend-web-app/dataAnnotations?api-version=2026-10-01-preview&nextMarker=page2"
                    }
                    """),
                CreateResponse("""
                    {
                      "value": [
                        {
                          "annotationId": "deployment",
                          "createdAt": "2026-06-05T11:30:00Z",
                          "description": "Deployment completed."
                        }
                      ]
                    }
                    """),
                CreateResponse("""
                    {
                      "entityName": "frontend-web-app",
                      "healthState": "Degraded",
                      "lastHealthTransitionAt": "2026-06-05T12:00:00Z",
                      "lastHealthTransitionReason": "SignalTransition",
                      "impact": "Limited",
                      "signalInputs": [
                        { "name": "request-latency-p95", "effectiveHealthState": "Degraded" }
                      ],
                      "dependencyInputs": [
                        { "name": "backend-api", "effectiveHealthState": "Healthy" }
                      ]
                    }
                    """),
                CreateResponse("""
                    {
                      "value": [
                        {
                          "entityName": "frontend-web-app",
                          "azureResourceId": "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/contoso-rg/providers/Microsoft.Web/sites/frontend-web-app",
                          "evidence": {
                            "healthState": "Degraded",
                            "lastHealthTransitionAt": "2026-06-05T12:00:00Z",
                            "outcome": "ContributingInputsAndAggregation"
                          }
                        }
                      ]
                    }
                    """),
                CreateResponse("""
                    {
                      "value": [
                        {
                          "lookback": "PT1H",
                          "startAt": "2026-06-05T11:00:00Z",
                          "endAt": "2026-06-05T12:00:00Z",
                          "stateDurations": {
                            "healthy": "PT45M", "degraded": "PT15M", "unhealthy": "PT0S", "unknown": "PT0S"
                          },
                          "objective": {
                            "timestamp": "2026-06-05T12:00:00Z",
                            "evaluationStatus": "Complete",
                            "healthObjective": 95,
                            "actualNonHealthyDuration": "PT15M",
                            "isMet": false
                          }
                        },
                        {
                          "lookback": "P1D",
                          "startAt": "2026-06-04T12:00:00Z",
                          "endAt": "2026-06-05T12:00:00Z",
                          "stateDurations": {
                            "healthy": "PT23H45M", "degraded": "PT15M", "unhealthy": "PT0S", "unknown": "PT0S"
                          },
                          "objective": {
                            "timestamp": "2026-06-05T12:00:00Z",
                            "evaluationStatus": "Complete",
                            "healthObjective": 95,
                            "actualNonHealthyDuration": "PT15M",
                            "isMet": true
                          }
                        }
                      ]
                    }
                    """),
                CreateResponse("""
                    {
                      "value": [
                        { "healthState": "Healthy", "startAt": "2026-06-05T12:00:00Z" }
                      ]
                    }
                    """),
                CreateResponse("""
                    {
                      "value": [
                        {
                          "previousState": "Degraded",
                          "newState": "Healthy",
                          "occurredAt": "2026-06-05T12:00:00Z",
                          "reason": "SignalTransition"
                        }
                      ]
                    }
                    """),
                CreateResponse("""{ "accepted": true }"""),
                CreateResponse("""
                    {
                      "rootEntityName": "contoso-health-model",
                      "healthModelExists": true,
                      "healthModelState": "Healthy"
                    }
                    """),
                CreateResponse("""
                    {
                      "value": [
                        {
                          "occurredAt": "2026-06-05T12:00:00Z",
                          "value": 180.5,
                          "healthState": "Healthy",
                          "additionalContext": "p95 latency is below the degraded threshold."
                        }
                      ]
                    }
                    """));

            // Exercise the README operations without contacting a live health model.
            client = new CloudHealthDataPlaneClient(endpoint, new MockCredential(),
                new CloudHealthDataPlaneClientOptions { Transport = transport });

            #region Snippet:CloudHealth_ExampleParameters
            string entityName = "frontend-web-app";
            string signalName = "request-latency-p95";
            DateTimeOffset endsOn = DateTimeOffset.UtcNow;
            DateTimeOffset startsOn = endsOn.AddDays(-1);
            #endregion

            #region Snippet:CloudHealth_GetDataAnnotations
            await foreach (CloudHealthAnnotation annotation in client.GetDataAnnotationsAsync(
                entityName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
            {
                Console.WriteLine($"{annotation.CreatedOn:O}: {annotation.AnnotationId}");
                Console.WriteLine($"Description: {annotation.Description}");
            }
            #endregion

            #region Snippet:CloudHealth_GetEntity
            var snapshotResponse = await client.GetEntityAsync(entityName);
            EntityDiagnosticSnapshot snapshot = snapshotResponse.Value;

            Console.WriteLine($"{snapshot.EntityName}: {snapshot.HealthState}");
            Console.WriteLine($"Impact: {snapshot.Impact}");
            Console.WriteLine($"Signal inputs: {snapshot.SignalInputs.Count}");
            Console.WriteLine($"Dependency inputs: {snapshot.DependencyInputs.Count}");
            #endregion

            #region Snippet:CloudHealth_GetEntityDiagnosis
            await foreach (EntityDiagnosisFragment fragment in client.GetEntityDiagnosisAsync(
                entityName, maxDepth: 1))
            {
                Console.WriteLine($"{fragment.EntityName}: {fragment.Evidence.HealthState}");
                Console.WriteLine($"Diagnosis outcome: {fragment.Evidence.Outcome}");
                Console.WriteLine($"Azure resource: {fragment.AzureResourceId}");
            }
            #endregion

            #region Snippet:CloudHealth_GetHealthAnalysis
            var analysisResponse = await client.GetHealthAnalysisAsync(
                entityName,
                lookbacks: new[] { "PT1H", "P1D" },
                endsOn: endsOn);

            foreach (EntityHealthAnalysisResult window in analysisResponse.Value.Value)
            {
                Console.WriteLine($"Lookback: {window.Lookback}");
                Console.WriteLine($"Healthy: {window.StateDurations.Healthy}");
                Console.WriteLine($"Degraded: {window.StateDurations.Degraded}");
                Console.WriteLine($"Unhealthy: {window.StateDurations.Unhealthy}");
                Console.WriteLine($"Unknown: {window.StateDurations.Unknown}");
                Console.WriteLine($"Objective resolved on: {window.Objective.ObjectiveResolvedOn:O}");
                Console.WriteLine($"Objective evaluation: {window.Objective.EvaluationStatus}");

                if (window.Objective.IsMet is bool isMet)
                {
                    Console.WriteLine($"Objective met: {isMet}");
                }
            }
            #endregion

            #region Snippet:CloudHealth_GetHealthStateHistory
            await foreach (EntityHealthStatePeriod period in client.GetHealthStateHistoryAsync(
                entityName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
            {
                Console.WriteLine($"{period.StartsOn:O} - {period.EndsOn:O}: {period.HealthState}");
            }
            #endregion

            #region Snippet:CloudHealth_GetHealthStateTransitions
            await foreach (HealthStateTransition transition in client.GetHealthStateTransitionsAsync(
                entityName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
            {
                Console.WriteLine(
                    $"{transition.OccurredOn:O}: {transition.PreviousState} -> {transition.NewState}");
                Console.WriteLine($"Reason: {transition.Reason}");
            }
            #endregion

            #region Snippet:CloudHealth_IngestHealthReport
            var report = new HealthReport(signalName, CloudHealthState.Healthy)
            {
                DisplayName = "Request latency (95th percentile)",
                Value = 180.5,
                ExpiresInMinutes = 5,
                AdditionalContext = "p95 latency is below the degraded threshold."
            };

            var ingestionResponse = await client.IngestHealthReportAsync(entityName, report);
            Console.WriteLine($"Report accepted: {ingestionResponse.Value.IsAccepted}");
            #endregion

            #region Snippet:CloudHealth_GetStatus
            var statusResponse = await client.GetStatusAsync();
            HealthModelStatus status = statusResponse.Value;

            Console.WriteLine($"Health model exists: {status.HasHealthModel}");
            if (status.HasHealthModel)
            {
                Console.WriteLine($"Root entity: {status.RootEntityName}");
                Console.WriteLine($"Health state: {status.HealthModelState}");
            }
            #endregion

            #region Snippet:CloudHealth_GetSignalHistory
            await foreach (Page<SignalHistoryDataPoint> page in client.GetSignalHistoryAsync(
                entityName, signalName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100).AsPages())
            {
                Console.WriteLine($"Data points in this page: {page.Values.Count}");
                foreach (SignalHistoryDataPoint point in page.Values)
                {
                    Console.WriteLine($"{point.OccurredOn:O}: {point.HealthState}, value: {point.Value}");
                    Console.WriteLine($"Context: {point.AdditionalContext}");
                }
            }
            #endregion

            Assert.That(snapshot.EntityName, Is.EqualTo(entityName));
            Assert.That(snapshot.HealthState, Is.EqualTo(CloudHealthState.Degraded));
            Assert.That(analysisResponse.Value.Value.Count, Is.EqualTo(2));
            Assert.That(analysisResponse.Value.Value[0].Objective.IsMet, Is.False);
            Assert.That(analysisResponse.Value.Value[1].Objective.IsMet, Is.True);
            Assert.That(analysisResponse.Value.Value[0].Objective.ObjectiveResolvedOn,
                Is.EqualTo(new DateTimeOffset(2026, 6, 5, 12, 0, 0, TimeSpan.Zero)));
            Assert.That(ingestionResponse.Value.IsAccepted, Is.True);
            Assert.That(status.HasHealthModel, Is.True);
            Assert.That(status.RootEntityName, Is.EqualTo("contoso-health-model"));
            Assert.That(transport.Requests.Select(request => request.Uri.ToUri().AbsolutePath), Is.EqualTo(new[]
            {
                "/api/entities/frontend-web-app/dataAnnotations",
                "/api/entities/frontend-web-app/dataAnnotations",
                "/api/entities/frontend-web-app",
                "/api/entities/frontend-web-app/diagnosis",
                "/api/entities/frontend-web-app/healthAnalysis",
                "/api/entities/frontend-web-app/healthStateHistory",
                "/api/entities/frontend-web-app/transitions",
                "/api/entities/frontend-web-app/healthReports",
                "/api",
                "/api/entities/frontend-web-app/signals/request-latency-p95/history"
            }));
            Assert.That(transport.Requests[1].Uri.ToUri().Query, Does.Contain("nextMarker=page2"));
            Assert.That(Uri.UnescapeDataString(transport.Requests[4].Uri.ToUri().Query),
                Does.Contain("lookbacks=PT1H,P1D"));
            Assert.That(transport.Requests[7].Method, Is.EqualTo(RequestMethod.Post));

            #region Snippet:CloudHealth_Logging
            using var listener = Azure.Core.Diagnostics.AzureEventSourceListener.CreateConsoleLogger();
            #endregion
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task ResumeSignalHistory(bool hasContinuationToken)
        {
            var endpoint = new Uri("https://contoso-1f33ba.eastus.data.cloudhealth.azure.com");
            string nextLink = hasContinuationToken
                ? "\"https://contoso-1f33ba.eastus.data.cloudhealth.azure.com/api/entities/frontend-web-app/signals/request-latency-p95/history?api-version=2026-10-01-preview&nextMarker=page2\""
                : "null";
            var transport = new MockTransport(
                CreateResponse($$"""
                    {
                      "value": [
                        {
                          "occurredAt": "2026-06-05T12:00:00Z",
                          "value": 180.5,
                          "healthState": "Healthy"
                        }
                      ],
                      "nextLink": {{nextLink}}
                    }
                    """),
                CreateResponse("""
                    {
                      "value": [
                        {
                          "occurredAt": "2026-06-05T11:30:00Z",
                          "value": 250,
                          "healthState": "Healthy"
                        }
                      ]
                    }
                    """));
            var client = new CloudHealthDataPlaneClient(endpoint, new MockCredential(),
                new CloudHealthDataPlaneClientOptions { Transport = transport });

            string entityName = "frontend-web-app";
            string signalName = "request-latency-p95";
            DateTimeOffset endsOn = DateTimeOffset.UtcNow;
            DateTimeOffset startsOn = endsOn.AddDays(-1);

            #region Snippet:CloudHealth_ResumeSignalHistory
            AsyncPageable<SignalHistoryDataPoint> history = client.GetSignalHistoryAsync(
                entityName, signalName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100);

            await using var pages = history.AsPages().GetAsyncEnumerator();
            if (await pages.MoveNextAsync())
            {
                Page<SignalHistoryDataPoint> firstPage = pages.Current;
                Console.WriteLine($"Data points in first page: {firstPage.Values.Count}");
                string continuationToken = firstPage.ContinuationToken;
                if (!string.IsNullOrEmpty(continuationToken))
                {
                    await foreach (Page<SignalHistoryDataPoint> page in history.AsPages(continuationToken))
                    {
                        Console.WriteLine($"Data points in next page: {page.Values.Count}");
                    }
                }
            }
            #endregion

            Assert.That(transport.Requests, Has.Count.EqualTo(hasContinuationToken ? 2 : 1));
            if (hasContinuationToken)
            {
                Assert.That(transport.Requests[1].Uri.ToUri().Query, Does.Contain("nextMarker=page2"));
            }
        }

        private static MockResponse CreateResponse(string json) =>
            new MockResponse(200).AddHeader("Content-Type", "application/json").SetContent(json);
    }
}
