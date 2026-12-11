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
| [Get an entity diagnostic snapshot](#get-an-entity-diagnostic-snapshot) | Inspect an entity's health state, impact, and contributing inputs. |
| [Diagnose an entity and its dependencies](#diagnose-an-entity-and-its-dependencies) | Inspect the evidence explaining an entity's health. |
| [Analyze health over lookback windows](#analyze-health-over-lookback-windows) | Calculate health-state durations and evaluate health objectives. |
| [List health state periods](#list-health-state-periods) | Retrieve health-state periods active during a time window. |
| [List health state transitions](#list-health-state-transitions) | Retrieve recorded changes in an entity's health state. |
| [Submit a health report](#submit-a-health-report) | Submit a health observation for an existing entity's signal. |
| [Check health model status](#check-health-model-status) | Check whether a health model exists and retrieve its health state. |
| [List signal history](#list-signal-history) | Retrieve recorded signal values and health states. |

## Getting started

### Currently supported environments

This library supports [.NET Standard 2.0](https://learn.microsoft.com/dotnet/standard/net-standard) and runtimes that implement it.

The service is available in Azure public cloud only.

See the [Azure SDK support policy](https://azure.github.io/azure-sdk/policies_support.html) for more details.

### Install the package

Install the client library for .NET and Azure Identity with [NuGet](https://www.nuget.org/):

```dotnetcli
dotnet add package Azure.Monitor.CloudHealth --prerelease
dotnet add package Azure.Identity
```

### Prerequisites

- An [Azure subscription](https://azure.microsoft.com/free/dotnet/) and an Azure Monitor health models resource provisioned in the Azure portal.
- A Microsoft Entra credential, such as `DefaultAzureCredential` from the [Azure.Identity](https://www.nuget.org/packages/Azure.Identity) package.
- The data-plane URL for your health model and Microsoft Entra authorization to access its data plane. Retrieve the URL as described in [Get the data-plane endpoint](#get-the-data-plane-endpoint).

### Get the data-plane endpoint

Retrieve your health model with the control-plane [Health Models - Get](https://learn.microsoft.com/rest/api/health-models/health-models/get) operation using API version `2026-12-01-preview`, and use the returned `properties.dataPlaneUri` as the endpoint for this SDK. Earlier control-plane API versions do not expose this property.

For example, use the Azure CLI to retrieve the endpoint. Replace `<health-model-resource-id>` with the model's full ARM resource ID, beginning with `/subscriptions/`:

```azurecli
az rest --method get \
  --url "https://management.azure.com<health-model-resource-id>?api-version=2026-12-01-preview" \
  --query properties.dataPlaneUri --output tsv
```

This control-plane API version is for endpoint discovery and is separate from the data-plane API version used by this client.

The data-plane URL looks like `https://contoso-1f33ba.eastus.data.cloudhealth.azure.com`. The hostname in the examples is illustrative; replace it with the URL returned for your health model.

Do not pass an Azure Resource Manager resource ID or a `management.azure.com` URL to this client. Resource provisioning and configuration use the separate control-plane APIs.

The SDK does not discover the endpoint. `GetStatusAsync()` queries health model status only after you have configured the correct data-plane endpoint.

### Authenticate the client

Import the namespaces used by the examples:

```C# Snippet:CloudHealth_Namespaces
using System;
using Azure;
using Azure.Identity;
using Azure.Monitor.CloudHealth;
```

Create a `CloudHealthDataPlaneClient` with your data-plane endpoint and a credential. The following example uses [DefaultAzureCredential](https://learn.microsoft.com/dotnet/azure/sdk/authentication/credential-chains?tabs=dac), which supports developer credentials locally and managed identities in Azure:

```C# Snippet:CloudHealth_Authenticate
var endpoint = new Uri("https://contoso-1f33ba.eastus.data.cloudhealth.azure.com");
var client = new CloudHealthDataPlaneClient(endpoint, new DefaultAzureCredential());
```

Use an identity with the required data-plane permissions. For authentication options and configuration, see the [Azure Identity authentication guidance](https://learn.microsoft.com/dotnet/azure/sdk/authentication/).

## Key concepts

The Azure Monitor health models data plane provides health-model status, entity health and diagnosis queries, historical health data, and health-report ingestion. A health model and its entities are configured through the control plane before they can be queried; submitting a health report does not create an entity.

## Examples

The examples below follow the operation-group and operation order in the [data-plane REST API reference](https://learn.microsoft.com/rest/api/health-models/data-plane/operation-groups). They cover every data-plane operation, all available directly on `CloudHealthDataPlaneClient` without subclients.

The examples use the `client` created in [Authenticate the client](#authenticate-the-client). Reuse an authenticated client in your application. They use asynchronous methods; synchronous counterparts are also available without the `Async` suffix. For synchronous collection queries, use `foreach` instead of `await foreach`.

Replace the example entity and signal names with values from your health model. Time ranges use `DateTimeOffset`, and the history examples query the last 24 hours:

```C# Snippet:CloudHealth_QueryParameters
string entityName = "frontend-web-app";
string signalName = "request-latency-p95";
DateTimeOffset endsOn = DateTimeOffset.UtcNow;
DateTimeOffset startsOn = endsOn.AddDays(-1);
```

Collection queries return `AsyncPageable<T>`. Iterating with `await foreach` automatically retrieves subsequent pages, while `AsPages()` yields `Page<T>` objects. The optional `maxPageSize` parameter limits each service page, not the total number of results. See [Resume a paged query](#resume-a-paged-query) to continue from a saved continuation token.

### List data annotations

Retrieve annotations recorded for an entity, newest first, with `GetDataAnnotationsAsync`. This corresponds to [Data Annotations - List](https://learn.microsoft.com/rest/api/health-models/data-plane/data-annotations/list). Descriptions and additional details are optional.

```C# Snippet:CloudHealth_DataAnnotations
await foreach (CloudHealthAnnotation annotation in client.GetDataAnnotationsAsync(
    entityName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
{
    Console.WriteLine($"{annotation.CreatedOn:O}: {annotation.AnnotationId}");
    Console.WriteLine($"Description: {annotation.Description}");
}
```

### Get an entity diagnostic snapshot

Use `GetEntityAsync` for [Entity - Get](https://learn.microsoft.com/rest/api/health-models/data-plane/entity/get) to retrieve the entity's health state, impact, and contributing inputs. `CloudHealthState` represents the service's health states. Omit `timestamp` for the latest snapshot, or supply it to retrieve the entity at a point in time.

```C# Snippet:CloudHealth_EntitySnapshot
var snapshotResponse = await client.GetEntityAsync(entityName);
EntityDiagnosticSnapshot snapshot = snapshotResponse.Value;

Console.WriteLine($"{snapshot.EntityName}: {snapshot.HealthState}");
Console.WriteLine($"Impact: {snapshot.Impact}");
Console.WriteLine($"Signal inputs: {snapshot.SignalInputs.Count}");
Console.WriteLine($"Dependency inputs: {snapshot.DependencyInputs.Count}");
```

### Diagnose an entity and its dependencies

Use `GetEntityDiagnosisAsync` for [Entity - List Diagnosis](https://learn.microsoft.com/rest/api/health-models/data-plane/entity/list-diagnosis) to inspect the evidence explaining an entity's health. One bounded diagnosis can span multiple pages. `maxDepth: 1` bounds the entire diagnosis to the root and its immediate dependencies, not each page. An optional `timestamp` selects an earlier point in time.

```C# Snippet:CloudHealth_EntityDiagnosis
await foreach (EntityDiagnosisFragment fragment in client.GetEntityDiagnosisAsync(
    entityName, maxDepth: 1))
{
    Console.WriteLine($"{fragment.EntityName}: {fragment.Evidence.HealthState}");
    Console.WriteLine($"Diagnosis outcome: {fragment.Evidence.Outcome}");
    Console.WriteLine($"Azure resource: {fragment.AzureResourceId}");
}
```

Azure resource IDs in diagnosis results are exposed as `Azure.Core.ResourceIdentifier` values.

### Analyze health over lookback windows

Use `GetHealthAnalysisAsync` for [Entity Health Analysis - Get Health Analysis](https://learn.microsoft.com/rest/api/health-models/data-plane/entity-health-analysis/get-health-analysis) to calculate health-state durations and evaluate the entity's configured health objective. Lookbacks must be unique, positive fixed ISO 8601 durations whose windows start within the last 30 days. This example requests one-hour and one-day windows ending at `endsOn`.

```C# Snippet:CloudHealth_HealthAnalysis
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
```

In this preview, the input is a collection of strings such as `"PT1H"` and `"P1D"`, not `TimeSpan` values. The response's `Value` contains an `EntityHealthAnalysisQueryResult`, whose `Value` collection contains one result per requested lookback, in the same order; it is not paged.

The optional `timestamp` selects the entity configuration used for the health objective, not the history window. `ObjectiveResolvedOn` identifies when that configuration was resolved; it is not the end of the analysis window. `IsMet` is absent when the objective evaluation is not conclusive. Check `EvaluationStatus` rather than treating an absent result as success or failure.

### List health state periods

Retrieve the health-state periods active during the requested window with `GetHealthStateHistoryAsync`. This corresponds to [Entity Health State History - List](https://learn.microsoft.com/rest/api/health-models/data-plane/entity-health-state-history/list). `startsOn` and `endsOn` in the request are UTC window bounds.

```C# Snippet:CloudHealth_HealthStateHistory
await foreach (EntityHealthStatePeriod period in client.GetHealthStateHistoryAsync(
    entityName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
{
    Console.WriteLine($"{period.StartsOn:O} - {period.EndsOn:O}: {period.HealthState}");
}
```

A returned period's `StartsOn` can be absent when its true start is outside the observable history, and `EndsOn` is absent when that state is still active.

### List health state transitions

Retrieve recorded changes in an entity's health state, newest first, with `GetHealthStateTransitionsAsync`. This corresponds to [Entity Transition History - List](https://learn.microsoft.com/rest/api/health-models/data-plane/entity-transition-history/list).

```C# Snippet:CloudHealth_HealthStateTransitions
await foreach (HealthStateTransition transition in client.GetHealthStateTransitionsAsync(
    entityName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
{
    Console.WriteLine(
        $"{transition.OccurredOn:O}: {transition.PreviousState} -> {transition.NewState}");
    Console.WriteLine($"Reason: {transition.Reason}");
}
```

Unlike health-state periods, each transition has an occurrence time, a previous state, and a new state. Its optional `Reason` is descriptive historical text, not the typed current-state reason on a diagnostic snapshot.

### Submit a health report

Use `IngestHealthReportAsync` for [Health Report Ingestion - Ingest Health Report](https://learn.microsoft.com/rest/api/health-models/data-plane/health-report-ingestion/ingest-health-report) to submit a `HealthReport` for an existing entity's signal. An unknown signal name creates an external signal instance, not an entity.

```C# Snippet:CloudHealth_IngestHealthReport
var report = new HealthReport(signalName, CloudHealthState.Healthy)
{
    DisplayName = "Request latency (95th percentile)",
    Value = 180.5,
    ExpiresInMinutes = 5,
    AdditionalContext = "p95 latency is below the degraded threshold."
};

var ingestionResponse = await client.IngestHealthReportAsync(entityName, report);
Console.WriteLine($"Report accepted: {ingestionResponse.Value.IsAccepted}");
```

The submitted `CloudHealthState` is authoritative; the service does not recalculate it from `Value`. `IsAccepted` means the report is durably queued for asynchronous processing, not that health evaluation has finished. Query the signal history or entity snapshot later to observe the result.

Use a dedicated test entity and external signal when trying ingestion: a later report for the same signal replaces its current observation.

### Check health model status

Use `GetStatusAsync` for [Model - Status](https://learn.microsoft.com/rest/api/health-models/data-plane/model/status) to check whether the health model exists and identify its root entity. No entity name is required; use the returned `RootEntityName` directly rather than deriving it from the endpoint or resource name. `HealthModelStatus` describes model existence and current health, not resource provisioning status.

```C# Snippet:CloudHealth_Status
var statusResponse = await client.GetStatusAsync();
HealthModelStatus status = statusResponse.Value;

Console.WriteLine($"Health model exists: {status.HasHealthModel}");
if (status.HasHealthModel)
{
    Console.WriteLine($"Root entity: {status.RootEntityName}");
    Console.WriteLine($"Health state: {status.HealthModelState}");
}
```

### List signal history

Retrieve recorded values and health states for an entity's signal, newest first, with `GetSignalHistoryAsync`. This corresponds to [Signal History - List](https://learn.microsoft.com/rest/api/health-models/data-plane/signal-history/list). This example reads the results one page at a time.

```C# Snippet:CloudHealth_SignalHistory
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
```

An empty history does not mean an accepted report was rejected; processing might still be in progress.

### Resume a paged query

Read one page of signal history, then resume at the next page without repeating the first. Keep the original endpoint, entity and signal names, and time window when resuming later. `Page<T>.ContinuationToken` is opaque: pass it unchanged to `AsPages(continuationToken)`. An absent token means there are no more pages; calling `AsPages()` without a token would start over.

Set `maxPageSize` on `GetSignalHistoryAsync` to limit each service page, not the total number of items.

```C# Snippet:CloudHealth_ResumeQuery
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
```

## Troubleshooting

Service failures raise `Azure.RequestFailedException`. Inspect its `Status`, `ErrorCode`, and `Message` when diagnosing a failed request.

| Symptom | Action |
| --- | --- |
| Authentication fails or the service returns HTTP 401/403 | Check the selected Microsoft Entra identity and its data-plane permissions. For local development, follow the [Azure Identity authentication guidance](https://learn.microsoft.com/dotnet/azure/sdk/authentication/credential-chains?tabs=dac). |
| The request targets the wrong service or resource | Verify the data-plane endpoint and the entity or signal name. Do not use a `management.azure.com` endpoint. |
| Health report ingestion returns HTTP 413 | Reduce the JSON request body to at most 32 KiB. |
| The service returns HTTP 429 or 503 | The service can return a `Retry-After` header. Avoid tight retry loops and account for throttling or temporary unavailability. |

### Logging

Enabling logging may help uncover useful information about failures. Use `AzureEventSourceListener` to log HTTP requests and responses to the console:

```C# Snippet:CloudHealth_Logging
using var listener = Azure.Core.Diagnostics.AzureEventSourceListener.CreateConsoleLogger();
```

For more detailed instructions on how to enable logs, see [Azure SDK for .NET logging](https://learn.microsoft.com/dotnet/azure/sdk/logging).

## Next steps

- Explore the [health models documentation](https://learn.microsoft.com/azure/azure-monitor/health-models/overview) for concepts and configuration.
- Find the library's [source code](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/monitor/Azure.Monitor.CloudHealth/src).

## Contributing

If you'd like to contribute to this library, please read the [contributing guide](https://github.com/Azure/azure-sdk-for-net/blob/main/CONTRIBUTING.md) to learn more about how to build and test the code.

For package-specific live test instructions, see [Testing](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/monitor/Azure.Monitor.CloudHealth/CONTRIBUTING.md#testing).