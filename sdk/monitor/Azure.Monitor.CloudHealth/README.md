# Azure Monitor health models data-plane client library for .NET

The Azure Monitor health models data-plane client library lets .NET applications query health model status, inspect entity health and diagnoses, retrieve historical health data, and submit external health reports.

## Documentation

| Resource | Description |
| --- | --- |
| [Control-plane REST API](https://learn.microsoft.com/rest/api/health-models/operation-groups) | Create and manage health models, entities, relationships, signal definitions, and discovery rules. |
| [Control-plane .NET SDK](https://www.nuget.org/packages/Azure.ResourceManager.CloudHealth) | Manage health model resources with the separate `Azure.ResourceManager.CloudHealth` package. |
| [Data-plane REST API](https://learn.microsoft.com/rest/api/health-models/data-plane/operation-groups) | Query health data and submit health reports. |
| [Health models product documentation](https://learn.microsoft.com/azure/azure-monitor/health-models/overview) | Learn about health models, concepts, and configuration. |

## Available functions

| Function | Description |
| --- | --- |
| [List data annotations](#list-data-annotations) | Retrieve annotations recorded for an entity. |
| [Get an entity's diagnostic snapshot](#get-an-entitys-diagnostic-snapshot) | Inspect an entity's health state, impact, and contributing inputs. |
| [Diagnose an entity and its dependencies](#diagnose-an-entity-and-its-dependencies) | Inspect the evidence explaining an entity's health. |
| [Analyze health over lookback windows](#analyze-health-over-lookback-windows) | Calculate health-state durations and evaluate health objectives. |
| [List health state periods](#list-health-state-periods) | Retrieve health-state periods active during a time window. |
| [List health state transitions](#list-health-state-transitions) | Retrieve recorded changes in an entity's health state. |
| [Submit a health report](#submit-a-health-report) | Submit a health observation for an existing entity's signal. |
| [Check health model status](#check-health-model-status) | Check whether a health model exists and retrieve its health state. |
| [List signal history](#list-signal-history) | Retrieve recorded signal values and health states. |

## Getting started

### Install the package

Install the client library for .NET with [NuGet](https://www.nuget.org/):

```dotnetcli
dotnet add package Azure.Monitor.CloudHealth --prerelease
dotnet add package Azure.Identity
```

### Prerequisites

- An Azure subscription and an Azure Monitor health models resource provisioned in the Azure portal.
- A [TokenCredential](https://learn.microsoft.com/dotnet/api/azure.core.tokencredential?view=azure-dotnet) implementation, such as `DefaultAzureCredential` from the [Azure.Identity](https://www.nuget.org/packages/Azure.Identity) package.
- The data-plane URL for your health model and Microsoft Entra authorization to access its data plane. Retrieve the URL as described in [Get the data-plane endpoint](#get-the-data-plane-endpoint).

### Get the data-plane endpoint

Before using this SDK, call the Azure Monitor health models control-plane [Health Models - Get](https://learn.microsoft.com/rest/api/health-models/health-models/get) operation to retrieve your health model resource.

Use the data-plane URL returned in the health model response as the `endpoint` when constructing `CloudHealthClient`. The `management.azure.com` control-plane URL is not the endpoint to pass to this SDK.

The SDK's `GetHealthModelClient().StatusAsync()` method is a data-plane status query; it does not discover the data-plane URL.

### Authenticate the client

Create a `CloudHealthClient` with the data-plane URL returned by the control-plane GET operation and a `TokenCredential`. The following example uses `DefaultAzureCredential`:

```csharp
using System;
using Azure.Identity;
using Azure.Monitor.CloudHealth;

var endpoint = new Uri("<data-plane-url-returned-by-health-model-get>");
var client = new CloudHealthClient(endpoint, new DefaultAzureCredential());
```

## Key concepts

The Azure Monitor health models data plane provides health-model status, entity health and diagnosis queries, historical health data, and health-report ingestion. A health model and its entities are configured through the control plane before they can be queried; submitting a health report does not create an entity.

## Examples

The examples below follow the operation-group and operation order in the [data-plane REST API reference](https://learn.microsoft.com/rest/api/health-models/data-plane/operation-groups). They cover every data-plane operation and use the `client` created in [Authenticate the client](#authenticate-the-client). They use asynchronous methods; synchronous counterparts are also available without the `Async` suffix. For synchronous collection queries, use `foreach` instead of `await foreach`.

For entity and history queries, replace the placeholders with an entity and signal in your health model. The history examples query the last hour:

```csharp
string entityName = "<entity-name>";
string signalName = "<signal-name>";
DateTimeOffset endsOn = DateTimeOffset.UtcNow;
DateTimeOffset startsOn = endsOn.AddHours(-1);
```

Collection queries return `AsyncPageable<T>`. Iterating with `await foreach` automatically retrieves subsequent pages. The optional `maxPageSize` parameter is a page-size hint, not a limit on the total number of results.

### List data annotations

Return the data annotations recorded for an entity, newest first. Use `DataAnnotations.GetAllAsync` (or `GetAll`) for the [Data Annotations - List](https://learn.microsoft.com/rest/api/health-models/data-plane/data-annotations/list) operation.

```csharp
await foreach (DataAnnotation annotation in client.GetDataAnnotationsClient()
    .GetAllAsync(entityName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
{
    Console.WriteLine($"{annotation.CreatedOn:O}: {annotation.AnnotationId}");
    Console.WriteLine($"Description: {annotation.Description}");
}
```

### Get an entity's diagnostic snapshot

Return the current diagnostic snapshot for an entity. Use `HealthEntity.GetAsync` (or `Get`) for the [Entity - Get](https://learn.microsoft.com/rest/api/health-models/data-plane/entity/get) operation to retrieve the entity's health state, impact, and contributing inputs. Omit `timestamp` for the latest snapshot, or supply it to retrieve the entity at a point in time.

```csharp
var snapshotResponse = await client.GetHealthEntityClient().GetAsync(entityName);
EntityDiagnosticSnapshot snapshot = snapshotResponse.Value;

Console.WriteLine($"{snapshot.EntityName}: {snapshot.HealthState}");
Console.WriteLine($"Impact: {snapshot.Impact}");
Console.WriteLine($"Signal inputs: {snapshot.SignalInputs.Count}");
Console.WriteLine($"Dependency inputs: {snapshot.DependencyInputs.Count}");
```

### Diagnose an entity and its dependencies

Return one bounded diagnosis for an entity, paged through `nextLink`. Use `HealthEntity.GetDiagnosisAsync` (or `GetDiagnosis`) for the [Entity - List Diagnosis](https://learn.microsoft.com/rest/api/health-models/data-plane/entity/list-diagnosis) operation to inspect the evidence explaining an entity's health. `maxDepth` bounds dependency traversal across the entire diagnosis, not each page, and accepts values from 0 through 10.

```csharp
await foreach (EntityDiagnosisFragment fragment in client.GetHealthEntityClient()
    .GetDiagnosisAsync(entityName, maxDepth: 3))
{
    Console.WriteLine($"{fragment.EntityName}: {fragment.Evidence.HealthState}");
    Console.WriteLine($"Diagnosis outcome: {fragment.Evidence.Outcome}");
}
```

### Analyze health over lookback windows

Calculate health-state durations and evaluate the entity's configured Health Objective over one or more lookback windows. Use `EntityHealthAnalysis.GetHealthAnalysisAsync` (or `GetHealthAnalysis`) for the [Entity Health Analysis - Get Health Analysis](https://learn.microsoft.com/rest/api/health-models/data-plane/entity-health-analysis/get-health-analysis) operation. Lookbacks must be unique, positive fixed ISO 8601 durations whose windows start within the last 30 days. This example requests one-hour and one-day windows ending at `endsOn`.

```csharp
var analysisResponse = await client.GetEntityHealthAnalysisClient().GetHealthAnalysisAsync(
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
    Console.WriteLine($"Objective evaluation: {window.Objective.EvaluationStatus}");

    if (window.Objective.IsMet is bool isMet)
    {
        Console.WriteLine($"Objective met: {isMet}");
    }
}
```

`IsMet` is absent when the objective evaluation is not conclusive. Check `EvaluationStatus` rather than treating an absent result as success or failure.

### List health state periods

Return the health-state periods active during the requested window for an entity. Use `EntityHealthStateHistory.GetAllAsync` (or `GetAll`) for the [Entity Health State History - List](https://learn.microsoft.com/rest/api/health-models/data-plane/entity-health-state-history/list) operation.

```csharp
await foreach (EntityHealthStatePeriod period in client.GetEntityHealthStateHistoryClient()
    .GetAllAsync(entityName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
{
    Console.WriteLine($"{period.StartsOn:O} - {period.EndsOn:O}: {period.HealthState}");
}
```

### List health state transitions

Return the health-state transitions recorded for an entity, newest first. Use `EntityTransitionHistory.GetAllAsync` (or `GetAll`) for the [Entity Transition History - List](https://learn.microsoft.com/rest/api/health-models/data-plane/entity-transition-history/list) operation to query a time range.

```csharp
await foreach (HealthStateTransition transition in client.GetEntityTransitionHistoryClient()
    .GetAllAsync(entityName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
{
    Console.WriteLine(
        $"{transition.OccurredOn:O}: {transition.PreviousState} -> {transition.NewState}");
    Console.WriteLine($"Reason: {transition.Reason}");
}
```

### Submit a health report

Durably accept a health report for asynchronous processing. Use `HealthReportIngestion.IngestHealthReportAsync` (or `IngestHealthReport`) for the [Health Report Ingestion - Ingest Health Report](https://learn.microsoft.com/rest/api/health-models/data-plane/health-report-ingestion/ingest-health-report) operation. This data-plane operation writes a health observation for an existing entity's signal. An unknown signal name creates an external signal instance, not an entity.

```csharp
var report = new HealthReportPayload(signalName, HealthState.Healthy)
{
    DisplayName = "Availability check",
    Value = 1.0,
    ExpiresInMinutes = 5,
    AdditionalContext = "The external availability check succeeded."
};

var ingestionResponse = await client.GetHealthReportIngestionClient()
    .IngestHealthReportAsync(entityName, report);
Console.WriteLine($"Report accepted: {ingestionResponse.Value.IsAccepted}");
```

The submitted `HealthState` is authoritative; the service does not recalculate it from `Value`. Acceptance means the report is durably queued for asynchronous processing, not that health evaluation has finished. Query the signal history or entity snapshot later to observe the result.

### Check health model status

Return whether the health model exists and its current health state. Use `HealthModel.StatusAsync` (or `Status`) for the [Model - Status](https://learn.microsoft.com/rest/api/health-models/data-plane/model/status) operation to check status and identify the root entity.

```csharp
var statusResponse = await client.GetHealthModelClient().StatusAsync();
Console.WriteLine($"Health model exists: {statusResponse.Value.HasHealthModel}");
Console.WriteLine($"Root entity: {statusResponse.Value.RootEntityName}");
Console.WriteLine($"Health state: {statusResponse.Value.HealthModelState}");
```

### List signal history

Return the data points recorded for an entity's signal, newest first. Use `SignalHistory.GetAllAsync` (or `GetAll`) for the [Signal History - List](https://learn.microsoft.com/rest/api/health-models/data-plane/signal-history/list) operation to retrieve the recorded values and health states.

```csharp
await foreach (SignalHistoryDataPoint point in client.GetSignalHistoryClient()
    .GetAllAsync(entityName, signalName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
{
    Console.WriteLine($"{point.OccurredOn:O}: {point.HealthState}, value: {point.Value}");
    Console.WriteLine($"Context: {point.AdditionalContext}");
}
```

## Troubleshooting

## Next steps

## Contributing

This project welcomes contributions and suggestions. Most contributions require you to agree to a Contributor License Agreement (CLA) declaring that you have the right to, and actually do, grant us the rights to use your contribution. For details, visit <https://cla.microsoft.com>.

When you submit a pull request, a CLA-bot will automatically determine whether you need to provide a CLA and decorate the PR appropriately (for example, label, comment). Follow the instructions provided by the bot. You'll only need to do this action once across all repositories using our CLA.

This project has adopted the [Microsoft Open Source Code of Conduct](https://opensource.microsoft.com/codeofconduct/). For more information, see the [Code of Conduct FAQ](https://opensource.microsoft.com/codeofconduct/faq/) or contact [opencode@microsoft.com](mailto:opencode@microsoft.com) with any other questions or comments.