# Azure Monitor Cloud Health client library for .NET

The Azure Monitor Cloud Health client library lets applications query health models, inspect entity health and diagnosis history, manage annotations, and submit health reports.

## Getting started

### Prerequisites

- An Azure subscription and a provisioned Cloud Health resource.
- The data-plane endpoint returned for the Cloud Health resource. Use the service endpoint, not the Azure Resource Manager resource URI.
- An Entra ID identity with permission to access the Cloud Health data plane. For local development, sign in with Azure CLI (`az login`) and use `DefaultAzureCredential`; in Azure, use a managed identity.

### Install the package

Install the client library and Azure Identity with [NuGet](https://www.nuget.org/):

```dotnetcli
dotnet add package Azure.Monitor.CloudHealth --prerelease
dotnet add package Azure.Identity
```

### Authenticate the client

Use `DefaultAzureCredential` to authenticate with Microsoft Entra ID. For local development, sign in with Azure CLI (`az login`); in Azure, use a managed identity.

## Key concepts

- **Health model status:** Check the model's existence and current health state.
- **Entity diagnosis and history:** Query health analysis, diagnosis, state transitions, and signal history for an entity.
- **Health report ingestion:** Submit a health observation for asynchronous processing. A successful response confirms acceptance, not completion of downstream health evaluation.

## Examples

### Query health model status

The following example creates an authenticated client and checks whether a health model exists at the configured endpoint:

```C# Snippet:CloudHealthQueryHealthModelStatus
var endpoint = new Uri("<cloud_health_data_plane_endpoint>");
var credential = new DefaultAzureCredential();
var client = new DataPlaneClient(endpoint, credential);

var status = client.GetHealthModelClient().Status();
Console.WriteLine($"Root entity: {status.Value.RootEntityName}");
Console.WriteLine($"Health model exists: {status.Value.HealthModelExists}");
```

Obtain the endpoint from the Cloud Health resource's deployment output or resource configuration. The identity used by `DefaultAzureCredential` must be granted the service's required data-plane access.

## Troubleshooting

## Next steps

## Contributing

This project welcomes contributions and suggestions. Most contributions require you to agree to a Contributor License Agreement (CLA) declaring that you have the right to, and actually do, grant us the rights to use your contribution. For details, visit <https://cla.microsoft.com>.

When you submit a pull request, a CLA-bot will automatically determine whether you need to provide a CLA and decorate the PR appropriately (for example, label, comment). Follow the instructions provided by the bot. You'll only need to do this action once across all repositories using our CLA.

This project has adopted the [Microsoft Open Source Code of Conduct](https://opensource.microsoft.com/codeofconduct/). For more information, see the [Code of Conduct FAQ](https://opensource.microsoft.com/codeofconduct/faq/) or contact [opencode@microsoft.com](mailto:opencode@microsoft.com) with any other questions or comments.