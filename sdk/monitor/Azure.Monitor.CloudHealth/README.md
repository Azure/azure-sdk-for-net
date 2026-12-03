# Azure Monitor Health Models client library for .NET

The Azure Monitor Cloud Health client library lets .NET applications query health models, inspect entity health, and submit health reports.

## Getting started

### Install the package

Install the client library for .NET with [NuGet](https://www.nuget.org/):

```dotnetcli
dotnet add package Azure.Monitor.CloudHealth --prerelease
```

### Prerequisites

- An Azure subscription and a Cloud Health health model provisioned in the Azure portal.
- A [TokenCredential](https://learn.microsoft.com/dotnet/api/azure.core.tokencredential?view=azure-dotnet) implementation, such as `DefaultAzureCredential` from the [Azure.Identity](https://www.nuget.org/packages/Azure.Identity) package.
- The endpoint for your health model and Microsoft Entra authorization to access its data plane. Obtain the endpoint from the health model's configuration in the Azure portal.

### Authenticate the client

Create a `CloudHealthClient` with your health model endpoint and a `TokenCredential`. The following example uses `DefaultAzureCredential`:

```csharp
using Azure.Identity;
using Azure.Monitor.CloudHealth;

var endpoint = new Uri("https://<health-model>.<region>.data.cloudhealth.azure.com");
var client = new CloudHealthClient(endpoint, new DefaultAzureCredential());
```

## Key concepts

The Cloud Health data plane provides health-model status, entity health and diagnosis queries, historical health data, and health-report ingestion. A health model and its entities are configured through the Cloud Health management plane before they can be queried.

## Examples

### Check health model status

```csharp
var response = await client.GetHealthModelClient().StatusAsync();
Console.WriteLine($"Health model exists: {response.Value.HasHealthModel}");
```

## Troubleshooting

## Next steps

## Contributing

This project welcomes contributions and suggestions. Most contributions require you to agree to a Contributor License Agreement (CLA) declaring that you have the right to, and actually do, grant us the rights to use your contribution. For details, visit <https://cla.microsoft.com>.

When you submit a pull request, a CLA-bot will automatically determine whether you need to provide a CLA and decorate the PR appropriately (for example, label, comment). Follow the instructions provided by the bot. You'll only need to do this action once across all repositories using our CLA.

This project has adopted the [Microsoft Open Source Code of Conduct](https://opensource.microsoft.com/codeofconduct/). For more information, see the [Code of Conduct FAQ](https://opensource.microsoft.com/codeofconduct/faq/) or contact [opencode@microsoft.com](mailto:opencode@microsoft.com) with any other questions or comments.