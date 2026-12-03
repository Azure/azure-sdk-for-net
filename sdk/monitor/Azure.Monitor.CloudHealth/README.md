# Azure Monitor Health Models data-plane client library for .NET

The Azure Monitor Health Models data-plane client library lets .NET applications query health models, inspect entity health, and submit health reports.

For control-plane operations, such as creating and managing health model resources, use the separate [`Azure.ResourceManager.CloudHealth`](https://www.nuget.org/packages/Azure.ResourceManager.CloudHealth/1.0.0) package.

## Getting started

### Install the package

Install the client library for .NET with [NuGet](https://www.nuget.org/):

```dotnetcli
dotnet add package Azure.Monitor.CloudHealth --prerelease
dotnet add package Azure.Identity
```

### Prerequisites

- An Azure subscription and a Cloud Health health model provisioned in the Azure portal.
- A [TokenCredential](https://learn.microsoft.com/dotnet/api/azure.core.tokencredential?view=azure-dotnet) implementation, such as `DefaultAzureCredential` from the [Azure.Identity](https://www.nuget.org/packages/Azure.Identity) package.
- The data-plane URL for your health model and Microsoft Entra authorization to access its data plane. Retrieve the URL as described in [Get the data-plane endpoint](#get-the-data-plane-endpoint).

### Get the data-plane endpoint

Before using this SDK, call the Azure Monitor Health Models control-plane [Health Models - Get](https://learn.microsoft.com/rest/api/health-models/health-models/get?view=rest-health-models-2026-11-01) operation to retrieve your health model resource:

```http
GET https://management.azure.com/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.CloudHealth/healthmodels/{healthModelName}?api-version=2026-11-01
```

Use the data-plane URL returned in the health model response as the `endpoint` when constructing `CloudHealthClient`. The `management.azure.com` URL above is the control-plane URL, not the endpoint to pass to this SDK.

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

The Cloud Health data plane provides health-model status, entity health and diagnosis queries, historical health data, and health-report ingestion. A health model and its entities are configured through the Cloud Health management plane before they can be queried.

## Examples

The examples below cover every data-plane operation and use the `client` created in [Authenticate the client](#authenticate-the-client). They use asynchronous methods; synchronous counterparts are also available without the `Async` suffix. For synchronous collection queries, use `foreach` instead of `await foreach`.

For entity and history queries, replace the placeholders with an entity and signal in your health model. The history examples query the last hour:

```csharp
string entityName = "<entity-name>";
string signalName = "<signal-name>";
DateTimeOffset endsOn = DateTimeOffset.UtcNow;
DateTimeOffset startsOn = endsOn.AddHours(-1);
```

Collection queries return `AsyncPageable<T>`. Iterating with `await foreach` automatically retrieves subsequent pages. The optional `maxPageSize` parameter is a page-size hint, not a limit on the total number of results.

### Check health model status

Use `HealthModel.StatusAsync` (or `Status`) to check whether the health model exists and identify its root entity.

```csharp
var statusResponse = await client.GetHealthModelClient().StatusAsync();
Console.WriteLine($"Health model exists: {statusResponse.Value.HasHealthModel}");
Console.WriteLine($"Root entity: {statusResponse.Value.RootEntityName}");
```

### Get an entity's diagnostic snapshot

Use `HealthEntity.GetAsync` (or `Get`) to retrieve the entity's health state, impact, and contributing inputs. Omit `timestamp` for the latest snapshot, or supply it to retrieve the entity at a point in time.

```csharp
var snapshotResponse = await client.GetHealthEntityClient().GetAsync(entityName);
EntityDiagnosticSnapshot snapshot = snapshotResponse.Value;

Console.WriteLine($"{snapshot.EntityName}: {snapshot.HealthState}");
Console.WriteLine($"Impact: {snapshot.Impact}");
Console.WriteLine($"Signal inputs: {snapshot.SignalInputs.Count}");
Console.WriteLine($"Dependency inputs: {snapshot.DependencyInputs.Count}");
```

### Diagnose an entity and its dependencies

Use `HealthEntity.GetDiagnosisAsync` (or `GetDiagnosis`) to inspect the evidence explaining an entity's health. `maxDepth` bounds dependency traversal across the entire diagnosis, not each page, and accepts values from 0 through 10.

```csharp
await foreach (EntityDiagnosisFragment fragment in client.GetHealthEntityClient()
    .GetDiagnosisAsync(entityName, maxDepth: 3))
{
    Console.WriteLine($"{fragment.EntityName}: {fragment.Evidence.HealthState}");
    Console.WriteLine($"Diagnosis outcome: {fragment.Evidence.Outcome}");
}
```

### List health state transitions

Use `EntityTransitionHistory.GetAllAsync` (or `GetAll`) to retrieve changes from one health state to another within a time range.

```csharp
await foreach (HealthStateTransition transition in client.GetEntityTransitionHistoryClient()
    .GetAllAsync(entityName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
{
    Console.WriteLine(
        $"{transition.OccurredOn:O}: {transition.PreviousState} -> {transition.NewState}");
    Console.WriteLine($"Reason: {transition.Reason}");
}
```

### List health state periods

Use `EntityHealthStateHistory.GetAllAsync` (or `GetAll`) to retrieve the periods during which an entity remained in a particular health state.

```csharp
await foreach (EntityHealthStatePeriod period in client.GetEntityHealthStateHistoryClient()
    .GetAllAsync(entityName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
{
    Console.WriteLine($"{period.StartsOn:O} - {period.EndsOn:O}: {period.HealthState}");
}
```

### Analyze health over lookback windows

Use `EntityHealthAnalysis.GetHealthAnalysisAsync` (or `GetHealthAnalysis`) to calculate time spent in each health state and evaluate the entity's configured Health Objective. Lookbacks must be unique, positive fixed ISO 8601 durations whose windows start within the last 30 days. This example requests one-hour and one-day windows ending at `endsOn`.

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

### List signal history

Use `SignalHistory.GetAllAsync` (or `GetAll`) to retrieve the recorded values and health states for a signal on an entity.

```csharp
await foreach (SignalHistoryDataPoint point in client.GetSignalHistoryClient()
    .GetAllAsync(entityName, signalName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
{
    Console.WriteLine($"{point.OccurredOn:O}: {point.HealthState}, value: {point.Value}");
    Console.WriteLine($"Context: {point.AdditionalContext}");
}
```

### List data annotations

Use `DataAnnotations.GetAllAsync` (or `GetAll`) to retrieve annotations recorded for an entity during a time range.

```csharp
await foreach (DataAnnotation annotation in client.GetDataAnnotationsClient()
    .GetAllAsync(entityName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
{
    Console.WriteLine($"{annotation.CreatedOn:O}: {annotation.AnnotationId}");
    Console.WriteLine($"Description: {annotation.Description}");
}
```

### Submit a health report

Use `HealthReportIngestion.IngestHealthReportAsync` (or `IngestHealthReport`) to submit a health observation for an entity's signal. Unlike the preceding query examples, this operation writes data. An unknown signal name creates an external signal instance.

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

## Troubleshooting

## Next steps

## Contributing

This project welcomes contributions and suggestions. Most contributions require you to agree to a Contributor License Agreement (CLA) declaring that you have the right to, and actually do, grant us the rights to use your contribution. For details, visit <https://cla.microsoft.com>.

When you submit a pull request, a CLA-bot will automatically determine whether you need to provide a CLA and decorate the PR appropriately (for example, label, comment). Follow the instructions provided by the bot. You'll only need to do this action once across all repositories using our CLA.

This project has adopted the [Microsoft Open Source Code of Conduct](https://opensource.microsoft.com/codeofconduct/). For more information, see the [Code of Conduct FAQ](https://opensource.microsoft.com/codeofconduct/faq/) or contact [opencode@microsoft.com](mailto:opencode@microsoft.com) with any other questions or comments.