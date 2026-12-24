# Azure Cosmos DB client library for .NET

Azure Cosmos DB is a fully managed NoSQL and relational database for modern app development. This library is the next-generation .NET client for Azure Cosmos DB for NoSQL. Requests are executed by the Azure Cosmos DB Rust driver through a native interop layer, and only Gateway mode is supported.

> This package is under active development. The public APIs in this checkout are experimental and haven't been published to NuGet. For production workloads, use [Microsoft.Azure.Cosmos](https://www.nuget.org/packages/Microsoft.Azure.Cosmos).

[Source code](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/cosmosdb/Azure.Data.Cosmos/src) | [Product documentation](https://learn.microsoft.com/azure/cosmos-db/)

## Getting started

### Install the package

The package isn't published to NuGet yet.

### Prerequisites

- .NET 10 or later. .NET Standard and .NET Framework aren't supported.
- An [Azure subscription](https://azure.microsoft.com/free/dotnet/) and an [Azure Cosmos DB for NoSQL account](https://learn.microsoft.com/azure/cosmos-db/nosql/quickstart-portal), or the [Azure Cosmos DB emulator](https://learn.microsoft.com/azure/cosmos-db/emulator).

### Authenticate the client

Use `new CosmosClient(endpoint, credential, options)` with the account endpoint (`Uri`) and either a `TokenCredential` for Microsoft Entra authentication or an `AzureKeyCredential` for account-key authentication. Both constructors validate and snapshot the optional `CosmosClientOptions` without performing I/O.

The first service operation loads account metadata and initializes routing. To do this at startup instead, await `CosmosClient.CreateAsync` with either credential type. In either case, cancellation bounds the caller's wait; native initialization can continue after cancellation.

The [runnable create and point-read example](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/cosmosdb/Azure.Data.Cosmos/samples/CreateAndRead/README.md) shows how to use a developer credential or a managed identity. In Azure, the example uses Azure Resource Manager to create the database and container, then the native data-plane client to create and read items.

### Get a container without a service call

```csharp
using CosmosClient client = new CosmosClient(endpoint, credential);
CosmosContainer orders = client.GetContainer("sales", "orders");
// Equivalent: client.GetDatabase("sales").GetContainer("orders")
CosmosItemResponse result = await orders.ReadItemAsync(
		"order-1", new CosmosPartitionKey("tenant-42"), cancellationToken: cancellationToken);
```

Getting the reference validates the IDs locally. It does not create the container or check that it exists. Here the read triggers account discovery. Use `await client.GetContainerAsync("sales", "orders", cancellationToken)` when you want to resolve the container before issuing the first item request.

### Register a singleton with the .NET host

The experimental configuration APIs use the Azure client settings contract (`SCME0002`). This example uses managed identity on an Azure host. Grant the identity Cosmos DB data-plane permissions for the account and items it needs.

```json
{
	"AzureClients": {
		"CosmosClient": {
			"Endpoint": "https://example.documents.azure.com/",
			"Credential": { "CredentialSource": "ManagedIdentityCredential" },
			"Options": {
				"Routing": { "PreferredRegions": ["eastus", "westus"] },
				"DiagnosticsVerbosity": "Summary",
				"Operation": {
					"EndToEndTimeout": "00:00:08",
					"ThrottlingRetry": { "MaxRetryCount": 3, "MaxRetryWaitTime": "00:00:04" }
				}
			}
		}
	}
}
```

```csharp
using Azure.Data.Cosmos;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
#pragma warning disable SCME0002 // Opt in to experimental client configuration.
builder.AddCosmosClient("AzureClients:CosmosClient");
// Alternatively, register under a key:
// builder.AddKeyedCosmosClient("sales", "AzureClients:CosmosClient");
#pragma warning restore SCME0002
using IHost host = builder.Build();
CosmosClient client = host.Services.GetRequiredService<CosmosClient>();
// Keyed alternative: host.Services.GetRequiredKeyedService<CosmosClient>("sales")
CosmosContainer orders = client.GetContainer("sales", "orders");
```

The host owns the singleton. Registration, resolution and local references do not start native discovery. Without DI, use `configuration.GetAzureClientSettings<CosmosClientSettings>("AzureClients:CosmosClient")` from `Azure.Identity` and pass the result to `new CosmosClient(settings)`. Dispose clients you create directly.

Use exactly one credential. If account-key authentication is required, provide `Credential:CredentialSource` as `ApiKeyCredential` and supply `Credential:Key` through a secure configuration provider. Never commit a key. A DI key does not isolate authentication caches: use separate `CosmosRuntime` instances for different identities on the same account.

See the [configuration schema](schema/ConfigurationSchema.json) for supported fields. Configure a runtime or diagnostics delegate in code via the settings callback; assigning `settings.Options` replaces the bound options. Omitted retry limits inherit; an explicit zero throttle count disables 429 retries only. `Options:RetryPolicy`, `Options:Transport` and other Azure.Core HTTP pipeline controls are not supported.

## Key concepts

A point read addresses an item by its `id` and its complete partition key. Configure retry and timeout defaults in `CosmosClientOptions.Operation` and override individual settings on an item request with `CosmosItemOptions.Operation`.

### Thread safety

We guarantee that all client instance methods are thread-safe and independent of each other ([guideline](https://azure.github.io/azure-sdk/dotnet_introduction.html#dotnet-service-methods-thread-safety)). This ensures that the recommendation of reusing client instances is always safe, even across threads.

## Examples

- [Create a database and container, insert documents, and point-read them](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/cosmosdb/Azure.Data.Cosmos/samples/CreateAndRead/README.md) — a runnable .NET 10 console example with Azure and local emulator modes. All application code is in [Example.cs](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/cosmosdb/Azure.Data.Cosmos/samples/CreateAndRead/Example.cs).

## Troubleshooting

Troubleshooting guidance will be added along with the client APIs.

## Next steps

- [Azure Cosmos DB documentation](https://learn.microsoft.com/azure/cosmos-db/)

## Contributing

This project welcomes contributions and suggestions. Most contributions require you to agree to a Contributor License Agreement (CLA) declaring that you have the right to, and actually do, grant us the rights to use your contribution. For details, visit [cla.microsoft.com][cla].

This project has adopted the [Microsoft Open Source Code of Conduct][coc]. For more information see the [Code of Conduct FAQ][coc_faq] or contact [opencode@microsoft.com][coc_contact] with any additional questions or comments.

<!-- LINKS -->
[cla]: https://cla.microsoft.com
[coc]: https://opensource.microsoft.com/codeofconduct/
[coc_faq]: https://opensource.microsoft.com/codeofconduct/faq/
[coc_contact]: mailto:opencode@microsoft.com
