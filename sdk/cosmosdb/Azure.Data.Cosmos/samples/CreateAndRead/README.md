# Create a database and container, then insert and point-read orders

[Example.cs](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/cosmosdb/Azure.Data.Cosmos/samples/CreateAndRead/Example.cs) is a console app built against the `Azure.Data.Cosmos` project in this checkout. Each run inserts two orders in different logical partitions. It reads each one by ID and tenant ID, deserializes it, and checks that it matches the original. It does not query, overwrite existing orders, or delete resources.

## Run against Azure

1. Use an existing **Azure Cosmos DB for NoSQL account**. An identity that needs to create resources must have **both** ARM permissions to read the account and read/write its SQL databases and containers, **and** [Cosmos DB data-plane permissions](https://learn.microsoft.com/azure/cosmos-db/reference-data-plane-security) for metadata, item create, and point read (for example, *Cosmos DB Built-in Data Contributor* at the appropriate scope). An Azure subscription *Contributor* role alone does not grant item access. If the identity has only data access, use `--existing` below.
2. Use the repository's .NET SDK, and build or obtain the matching **64-bit native shared library, version 0.4.0**, for your OS and architecture. The prototype does not download the binary. Set `COSMOS_NATIVE_DRIVER_DIR` to the directory containing `azurecosmosdriver.dll`, `libazurecosmosdriver.so`, or `libazurecosmosdriver.dylib`. The sample project copies it to the output directory at build time.
3. From `sdk/cosmosdb`, run the following in PowerShell. Use your own account ID and native build directory. The account ID is the **resource ID** in the account's Azure portal Properties, not its HTTPS endpoint.

   ```powershell
   $project = (Resolve-Path './Azure.Data.Cosmos/samples/CreateAndRead/Azure.Data.Cosmos.Samples.csproj').Path
   $env:COSMOS_NATIVE_DRIVER_DIR = 'C:\path\to\native\driver'  # Omit if already set
   $env:COSMOS_ACCOUNT_RESOURCE_ID = '/subscriptions/<subscription-id>/resourceGroups/<group>/providers/Microsoft.DocumentDB/databaseAccounts/<account>'
   dotnet run --project $project --framework net10.0 -- --detailed
   ```

   For development, sign in with a developer tool supported by `DefaultAzureCredential`. On an Azure host, set `COSMOS_IDENTITY=managed` to explicitly use its managed identity. Set `AZURE_CLIENT_ID` in that mode for a user-assigned identity; otherwise the system-assigned identity is used. **No account key is needed for either Azure mode.**

The default mode reads the account endpoint from ARM, creates `sales` and `orders` only if missing, then switches to the Cosmos data plane. It does not change settings on an existing container. It checks that the container's partition key path is exactly `/tenantId` before inserting. **Running this against Azure can incur charges**, including ongoing throughput charges if new resources are provisioned. Resources are intentionally left in place for inspection; remove resources you created when finished.

## Other run modes

| Mode | Configuration | What happens |
| --- | --- | --- |
| `--existing` | Set `COSMOS_ENDPOINT` to the HTTPS account endpoint, e.g. `https://<account>.documents.azure.com/`. No resource ID needed. | Skip ARM entirely. Verify the existing database/container and insert and read the two orders using Entra. |
| `--emulator` | Start a local emulator compatible with the native Gateway driver, trust its TLS certificate, and supply its local key through `COSMOS_EMULATOR_KEY`. `COSMOS_ENDPOINT` defaults to `https://localhost:8081/` and must be an HTTPS loopback address. | Use the local emulator's key for the SDK's own `CreateDatabaseAsync` and `CreateContainerAsync` calls and for item operations. Reuse resources on HTTP 409. No Azure sign-in or ARM access. |
| `--help` | None | Print configuration and exit without authenticating or writing data. |

Append `--detailed` to either data mode to print retained diagnostic attempts. `COSMOS_DATABASE` and `COSMOS_CONTAINER` override the sample names; `COSMOS_PREFERRED_REGION` optionally specifies a region short name such as `eastus`. Never put keys in source, command-line arguments, or committed configuration.

## What the options demonstrate

- `new CosmosClient(endpoint, credential, options)` validates and snapshots the options without I/O. Use a `TokenCredential` in Azure or an `AzureKeyCredential` for the emulator. The first service operation (`GetContainerAsync` in Azure or `CreateDatabaseAsync` in the emulator) loads account metadata and initializes routing. To do this eagerly, use `CosmosClient.CreateAsync`. In either case, the cancellation token bounds the wait for bootstrap, independently of the item deadline.
- The client uses session consistency, an eight-second item deadline, and up to three retries after the initial attempt for a throttled transport invocation. The cumulative throttle-wait budget is four seconds. The native driver owns retries.
- The create suppresses the response body but still returns status, request charge, and session token. The read passes that session token explicitly (normally optional on the same client) and overrides **only that call** to use a two-second deadline and no 429 retries.
- The diagnostics handler prints operation, HTTP status, RU charge, attempts, and elapsed time. Each verified document also prints its ID, tenant, total, and the create/read status codes. Cancellation or timeout does not roll back an admitted write; the example prints its item ID before submitting it.

If the .NET CLI reports that the **repository-pinned SDK** is missing, install the pinned SDK for normal repository work. To try the sample with an already installed compatible .NET 10 SDK, resolve `$project` as above first, then run `dotnet run --project $project --framework net10.0` from outside the repository (for example, after `Push-Location $env:TEMP`; use `Pop-Location` afterwards).