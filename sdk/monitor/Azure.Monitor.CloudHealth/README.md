# Azure Monitor Health Models client library for .NET

The Azure Monitor Health Models data-plane client library lets .NET applications query health model status, inspect entity health and diagnoses, retrieve historical health data, and submit external health reports.

This preview uses data-plane API version `2026-10-01-preview`.

## Documentation

| Resource | Description |
| --- | --- |
| [Control-plane REST API](https://learn.microsoft.com/rest/api/health-models/operation-groups) | Create and manage health models, entities, relationships, signal definitions, and discovery rules. |
| [Control-plane .NET SDK](https://www.nuget.org/packages/Azure.ResourceManager.CloudHealth) | Manage health model resources with the separate `Azure.ResourceManager.CloudHealth` package. |
| [Data-plane REST API](https://learn.microsoft.com/rest/api/health-models/data-plane/operation-groups) | Query health data and submit health reports. |
| [Health models product documentation](https://learn.microsoft.com/azure/azure-monitor/health-models/overview) | Learn about health models, concepts, and configuration. |

## Available functions

All nine operations are available directly on `CloudHealthDataPlaneClient`; no subclients are required.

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

### Install the package

The first preview of this package is not yet available on NuGet. To try the unreleased library, follow the repository's [build-from-source instructions](https://github.com/Azure/azure-sdk-for-net/blob/main/CONTRIBUTING.md) and add a project reference to `sdk/monitor/Azure.Monitor.CloudHealth/src/Azure.Monitor.CloudHealth.csproj` in your local checkout.

Once a preview is published, install the client library and Azure Identity with [NuGet](https://www.nuget.org/):

```dotnetcli
dotnet add package Azure.Monitor.CloudHealth --prerelease
dotnet add package Azure.Identity
```

### Prerequisites

- An [Azure subscription](https://azure.microsoft.com/free/dotnet/) and a provisioned Azure Monitor Health Models resource.
- The HTTPS data-plane endpoint assigned to your health model.
- A [TokenCredential](https://learn.microsoft.com/dotnet/api/azure.core.tokencredential?view=azure-dotnet) implementation, such as `DefaultAzureCredential` from [Azure.Identity](https://www.nuget.org/packages/Azure.Identity), with Microsoft Entra authorization to access the health model's data plane.

### Get the data-plane endpoint

Retrieve your health model with the control-plane [Health Models - Get](https://learn.microsoft.com/rest/api/health-models/health-models/get) operation and use the data-plane URL returned by that response as the endpoint for this SDK. The endpoint URL will be exposed in the next control-plane API version; use a version that includes it.

The data-plane URL looks like `https://contoso-1f33ba.eastus.data.cloudhealth.azure.com`. The hostname in the examples is illustrative; replace it with the URL returned for your health model.

Do not pass an Azure Resource Manager resource ID or a `management.azure.com` URL to this client. Resource provisioning and configuration use the separate control-plane APIs.

The SDK does not discover the endpoint. `GetStatusAsync()` queries health model status only after you have configured the correct data-plane endpoint.

### Authenticate the client

Import the namespaces used by the examples:

```csharp
using System;
using Azure.Identity;
using Azure.Monitor.CloudHealth;
```

Create a `CloudHealthDataPlaneClient` with your data-plane endpoint and a credential. The following example uses [DefaultAzureCredential](https://learn.microsoft.com/dotnet/azure/sdk/authentication/credential-chains?tabs=dac), which supports developer credentials locally and managed identities in Azure:

```C# Snippet:CloudHealth_CreateClient
var endpoint = new Uri("https://contoso-1f33ba.eastus.data.cloudhealth.azure.com");
var client = new CloudHealthDataPlaneClient(endpoint, new DefaultAzureCredential());
```

## Key concepts

- **Data plane and control plane:** A health model and its entities are configured through the control plane before they can be queried. Submitting a health report does not create an entity.
- **Health state:** `CloudHealthState` represents the service's health states. `HealthModelStatus` describes model existence and current health, not resource provisioning status.
- **Diagnostic resource IDs:** Azure resource IDs in diagnosis results are exposed as `Azure.Core.ResourceIdentifier` values.
- **Historical queries:** Time ranges use `DateTimeOffset`. Health analysis takes ISO 8601 lookback strings and returns typed durations. `ObjectiveResolvedOn` identifies when the entity configuration supplying the health objective was resolved; it is not the end of the analysis window.

## Examples

The examples follow the operation-group order in the [data-plane REST API reference](https://learn.microsoft.com/rest/api/health-models/data-plane/operation-groups) and use the `client` created in [Authenticate the client](#authenticate-the-client). They use asynchronous methods; synchronous counterparts are also available without the `Async` suffix. For synchronous collection queries, use `foreach` instead of `await foreach`.

Replace the example entity and signal names with values from your health model. The history examples query the last hour:

```C# Snippet:CloudHealth_ExampleParameters
string entityName = "frontend-web-app";
string signalName = "request-latency-p95";
DateTimeOffset endsOn = DateTimeOffset.UtcNow;
DateTimeOffset startsOn = endsOn.AddHours(-1);
```

Collection queries return `AsyncPageable<T>`. Iterating with `await foreach` automatically retrieves subsequent pages. The optional `maxPageSize` parameter requests a maximum number of items per page; it does not limit the total number of results.

### List data annotations

Retrieve annotations recorded for an entity, newest first, with `GetDataAnnotationsAsync`. This corresponds to [Data Annotations - List](https://learn.microsoft.com/rest/api/health-models/data-plane/data-annotations/list).

```C# Snippet:CloudHealth_GetDataAnnotations
await foreach (CloudHealthAnnotation annotation in client.GetDataAnnotationsAsync(
    entityName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
{
    Console.WriteLine($"{annotation.CreatedOn:O}: {annotation.AnnotationId}");
    Console.WriteLine($"Description: {annotation.Description}");
}
```

### Get an entity diagnostic snapshot

Use `GetEntityAsync` for [Entity - Get](https://learn.microsoft.com/rest/api/health-models/data-plane/entity/get) to retrieve the entity's health state, impact, and contributing inputs. Omit `timestamp` for the latest snapshot, or supply it to retrieve the entity at a point in time.

```C# Snippet:CloudHealth_GetEntity
var snapshotResponse = await client.GetEntityAsync(entityName);
EntityDiagnosticSnapshot snapshot = snapshotResponse.Value;

Console.WriteLine($"{snapshot.EntityName}: {snapshot.HealthState}");
Console.WriteLine($"Impact: {snapshot.Impact}");
Console.WriteLine($"Signal inputs: {snapshot.SignalInputs.Count}");
Console.WriteLine($"Dependency inputs: {snapshot.DependencyInputs.Count}");
```

### Diagnose an entity and its dependencies

Use `GetEntityDiagnosisAsync` for [Entity - List Diagnosis](https://learn.microsoft.com/rest/api/health-models/data-plane/entity/list-diagnosis) to inspect the evidence explaining an entity's health. One bounded diagnosis can span multiple pages. `maxDepth` bounds dependency traversal across the entire diagnosis, not each page, and accepts values from 0 through 10.

```C# Snippet:CloudHealth_GetEntityDiagnosis
await foreach (EntityDiagnosisFragment fragment in client.GetEntityDiagnosisAsync(
    entityName, maxDepth: 3))
{
    Console.WriteLine($"{fragment.EntityName}: {fragment.Evidence.HealthState}");
    Console.WriteLine($"Diagnosis outcome: {fragment.Evidence.Outcome}");
    Console.WriteLine($"Azure resource: {fragment.AzureResourceId}");
}
```

### Analyze health over lookback windows

Use `GetHealthAnalysisAsync` for [Entity Health Analysis - Get Health Analysis](https://learn.microsoft.com/rest/api/health-models/data-plane/entity-health-analysis/get-health-analysis) to calculate health-state durations and evaluate the entity's configured health objective. Lookbacks must be unique, positive fixed ISO 8601 durations whose windows start within the last 30 days. This example requests one-hour and one-day windows ending at `endsOn`.

```C# Snippet:CloudHealth_GetHealthAnalysis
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

In this preview, the input is a collection of strings such as `"PT1H"` and `"P1D"`, not `TimeSpan` values. The response's `Value` contains an `EntityHealthAnalysisQueryResult`, whose `Value` collection contains the individual windows.

`IsMet` is absent when the objective evaluation is not conclusive. Check `EvaluationStatus` rather than treating an absent result as success or failure.

### List health state periods

Retrieve the health-state periods active during the requested window with `GetHealthStateHistoryAsync`. This corresponds to [Entity Health State History - List](https://learn.microsoft.com/rest/api/health-models/data-plane/entity-health-state-history/list). An ongoing period can have no `EndsOn` value.

```C# Snippet:CloudHealth_GetHealthStateHistory
await foreach (EntityHealthStatePeriod period in client.GetHealthStateHistoryAsync(
    entityName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
{
    Console.WriteLine($"{period.StartsOn:O} - {period.EndsOn:O}: {period.HealthState}");
}
```

### List health state transitions

Retrieve recorded changes in an entity's health state, newest first, with `GetHealthStateTransitionsAsync`. This corresponds to [Entity Transition History - List](https://learn.microsoft.com/rest/api/health-models/data-plane/entity-transition-history/list).

```C# Snippet:CloudHealth_GetHealthStateTransitions
await foreach (HealthStateTransition transition in client.GetHealthStateTransitionsAsync(
    entityName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
{
    Console.WriteLine(
        $"{transition.OccurredOn:O}: {transition.PreviousState} -> {transition.NewState}");
    Console.WriteLine($"Reason: {transition.Reason}");
}
```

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

### Check health model status

Use `GetStatusAsync` for [Model - Status](https://learn.microsoft.com/rest/api/health-models/data-plane/model/status) to check whether the health model exists and identify its root entity. Use the returned `RootEntityName` directly rather than deriving it from the endpoint or resource name.

```C# Snippet:CloudHealth_GetStatus
var statusResponse = await client.GetStatusAsync();
HealthModelStatus status = statusResponse.Value;

Console.WriteLine($"Health model exists: {status.HasHealthModel}");
Console.WriteLine($"Root entity: {status.RootEntityName}");
Console.WriteLine($"Health state: {status.HealthModelState}");
```

### List signal history

Retrieve recorded values and health states for an entity's signal, newest first, with `GetSignalHistoryAsync`. This corresponds to [Signal History - List](https://learn.microsoft.com/rest/api/health-models/data-plane/signal-history/list).

```C# Snippet:CloudHealth_GetSignalHistory
await foreach (SignalHistoryDataPoint point in client.GetSignalHistoryAsync(
    entityName, signalName, startsOn: startsOn, endsOn: endsOn, maxPageSize: 100))
{
    Console.WriteLine($"{point.OccurredOn:O}: {point.HealthState}, value: {point.Value}");
    Console.WriteLine($"Context: {point.AdditionalContext}");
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

For request diagnostics, see [Azure SDK for .NET logging](https://learn.microsoft.com/dotnet/azure/sdk/logging).

## Next steps

Explore the [health models documentation](https://learn.microsoft.com/azure/azure-monitor/health-models/overview) and the [data-plane REST API reference](https://learn.microsoft.com/rest/api/health-models/data-plane/operation-groups). The README examples are maintained as [compiled sample tests](tests/Samples/ReadmeSamples.cs).

## Contributing

This project welcomes contributions and suggestions. Most contributions require you to agree to a Contributor License Agreement (CLA) declaring that you have the right to, and actually do, grant us the rights to use your contribution. For details, visit <https://cla.microsoft.com>.

When you submit a pull request, a CLA-bot will automatically determine whether you need to provide a CLA and decorate the PR appropriately (for example, label, comment). Follow the instructions provided by the bot. You'll only need to do this action once across all repositories using our CLA.

This project has adopted the [Microsoft Open Source Code of Conduct](https://opensource.microsoft.com/codeofconduct/). For more information, see the [Code of Conduct FAQ](https://opensource.microsoft.com/codeofconduct/faq/) or contact [opencode@microsoft.com](mailto:opencode@microsoft.com) with any other questions or comments.