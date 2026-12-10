// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#region Snippet:CloudHealth_Namespaces
using System;
using Azure;
using Azure.Identity;
using Azure.Monitor.CloudHealth;
#endregion

namespace Azure.Monitor.CloudHealth.Tests.Samples
{
    public class ReadmeSamples
    {
        public void Authenticate()
        {
            #region Snippet:CloudHealth_Authenticate
            var endpoint = new Uri("https://contoso-1f33ba.eastus.data.cloudhealth.azure.com");
            var client = new CloudHealthDataPlaneClient(endpoint, new DefaultAzureCredential());
            #endregion
        }

        public async System.Threading.Tasks.Task QueryAndIngestAsync(CloudHealthDataPlaneClient client)
        {
            #region Snippet:CloudHealth_QueryParameters
            string entityName = "frontend-web-app";
            string signalName = "request-latency-p95";
            DateTimeOffset endsOn = DateTimeOffset.UtcNow;
            DateTimeOffset startsOn = endsOn.AddDays(-1);
            #endregion

            #region Snippet:CloudHealth_DataAnnotations
            await foreach (CloudHealthAnnotation annotation in client.GetDataAnnotationsAsync(
                entityName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
            {
                Console.WriteLine($"{annotation.CreatedOn:O}: {annotation.AnnotationId}");
                Console.WriteLine($"Description: {annotation.Description}");
            }
            #endregion

            #region Snippet:CloudHealth_EntitySnapshot
            var snapshotResponse = await client.GetEntityAsync(entityName);
            EntityDiagnosticSnapshot snapshot = snapshotResponse.Value;

            Console.WriteLine($"{snapshot.EntityName}: {snapshot.HealthState}");
            Console.WriteLine($"Impact: {snapshot.Impact}");
            Console.WriteLine($"Signal inputs: {snapshot.SignalInputs.Count}");
            Console.WriteLine($"Dependency inputs: {snapshot.DependencyInputs.Count}");
            #endregion

            #region Snippet:CloudHealth_EntityDiagnosis
            await foreach (EntityDiagnosisFragment fragment in client.GetEntityDiagnosisAsync(
                entityName, maxDepth: 1))
            {
                Console.WriteLine($"{fragment.EntityName}: {fragment.Evidence.HealthState}");
                Console.WriteLine($"Diagnosis outcome: {fragment.Evidence.Outcome}");
                Console.WriteLine($"Azure resource: {fragment.AzureResourceId}");
            }
            #endregion

            #region Snippet:CloudHealth_HealthAnalysis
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

            #region Snippet:CloudHealth_HealthStateHistory
            await foreach (EntityHealthStatePeriod period in client.GetHealthStateHistoryAsync(
                entityName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
            {
                Console.WriteLine($"{period.StartsOn:O} - {period.EndsOn:O}: {period.HealthState}");
            }
            #endregion

            #region Snippet:CloudHealth_HealthStateTransitions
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

            #region Snippet:CloudHealth_Status
            var statusResponse = await client.GetStatusAsync();
            HealthModelStatus status = statusResponse.Value;

            Console.WriteLine($"Health model exists: {status.HasHealthModel}");
            if (status.HasHealthModel)
            {
                Console.WriteLine($"Root entity: {status.RootEntityName}");
                Console.WriteLine($"Health state: {status.HealthModelState}");
            }
            #endregion

            #region Snippet:CloudHealth_SignalHistory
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

            #region Snippet:CloudHealth_ResumeQuery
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
        }

        public void EnableLogging()
        {
            #region Snippet:CloudHealth_Logging
            using var listener = Azure.Core.Diagnostics.AzureEventSourceListener.CreateConsoleLogger();
            #endregion
        }
    }
}
