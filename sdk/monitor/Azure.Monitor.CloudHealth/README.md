# Azure Monitor Health Models client library for .NET

Use the Azure Monitor Health Models data-plane client library to query model and entity health, investigate health history and diagnosis, read data annotations, and submit external health reports. This preview supports service API version `2026-10-01-preview`.

## Getting started

### Install the package

Install the client library for .NET with [NuGet](https://www.nuget.org/):

```dotnetcli
dotnet add package Azure.Monitor.CloudHealth --prerelease
```

### Prerequisites

- You must have a [Microsoft Azure subscription](https://azure.microsoft.com/free/dotnet/).
- An existing Azure Monitor Health Models resource. This library does not create health models or configure entities and signals; use the management API for those operations.
- The model-specific data-plane endpoint from the resource's `properties.dataPlaneUri` property, available through management API version `2026-12-01-preview`. Use the complete URI, not an Azure Resource Manager resource ID or management endpoint.
- A Microsoft Entra identity authorized to access the model. Read operations require `Microsoft.CloudHealth/healthmodels/read` or `Microsoft.CloudHealth/healthmodels/entities/read`, depending on the operation. The Reader role at the health-model scope grants these read permissions. Submitting reports additionally requires `Microsoft.CloudHealth/healthmodels/entities/ingestHealthReport/action`.

### Authenticate the client

Use a `TokenCredential`, such as `DefaultAzureCredential` from the [Azure Identity library](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/identity/Azure.Identity), to authenticate with Microsoft Entra ID.

```dotnetcli
dotnet add package Azure.Identity
```

Set `CLOUDHEALTH_ENDPOINT` to the model's data-plane URI. `DefaultAzureCredential` supports local developer sign-in and managed identities in Azure.

```C# Snippet:CloudHealth_Imports
using System;
using Azure;
using Azure.Identity;
using Azure.Monitor.CloudHealth;
```

```C# Snippet:CloudHealth_CreateClient
var endpoint = new Uri(Environment.GetEnvironmentVariable("CLOUDHEALTH_ENDPOINT"));
var client = new CloudHealthClient(endpoint, new DefaultAzureCredential());
```

## Key concepts

- A `CloudHealthClient` is scoped to one health model's data-plane endpoint. Reuse the client and obtain operation-specific subclients from its factory methods.
- `HealthModelClient` reads model status. Use the returned `RootEntityName` when querying the root entity; do not derive it from the model name or endpoint.
- History and annotation operations return `Pageable<T>` or `AsyncPageable<T>`. Enumeration follows continuation links automatically. Protocol overloads expose JSON values as `BinaryData`.
- Health reports submit an authoritative health state for a named signal on an existing entity. They do not configure the health model.

## Examples

### Read model health

```C# Snippet:CloudHealth_ReadModelHealth
Response<QueryEchoResult> response = await client.GetHealthModelClient().StatusAsync();

Console.WriteLine($"Model exists: {response.Value.HealthModelExists}");
Console.WriteLine($"Root entity: {response.Value.RootEntityName}");
Console.WriteLine($"Health state: {response.Value.HealthModelState}");
```

### Enumerate annotations

Use the root entity name returned by the model status operation.

```C# Snippet:CloudHealth_ReadAnnotations
string entityName = response.Value.RootEntityName;

await foreach (DataAnnotation annotation in client.GetDataAnnotationsClient().GetAllAsync(entityName))
{
    Console.WriteLine($"{annotation.CreatedOn:u}: {annotation.Description}");
}
```

## Troubleshooting

Service failures throw `RequestFailedException`, which exposes the HTTP `Status` and service `ErrorCode`. For authentication failures, check the selected Microsoft Entra identity and tenant. For authorization failures, check role assignments at the health-model or entity scope. For a missing model or entity, verify both the endpoint and the entity name.

Enable [Azure SDK diagnostics](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/Azure.Core/samples/Diagnostics.md) to investigate requests. Avoid logging tokens or sensitive health-report content.

## Next steps

See the [compiled samples](tests/Samples) for executable versions of these examples and the [Azure.Core documentation](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/Azure.Core/README.md) for client options, retries, and response handling.

## Contributing

This project welcomes contributions and suggestions. Most contributions require you to agree to a Contributor License Agreement (CLA) declaring that you have the right to, and actually do, grant us the rights to use your contribution. For details, visit <https://cla.microsoft.com>.

When you submit a pull request, a CLA-bot will automatically determine whether you need to provide a CLA and decorate the PR appropriately (for example, label, comment). Follow the instructions provided by the bot. You'll only need to do this action once across all repositories using our CLA.

This project has adopted the [Microsoft Open Source Code of Conduct](https://opensource.microsoft.com/codeofconduct/). For more information, see the [Code of Conduct FAQ](https://opensource.microsoft.com/codeofconduct/faq/) or contact [opencode@microsoft.com](mailto:opencode@microsoft.com) with any other questions or comments.