// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Core;
using Azure.Data.Cosmos;
using Azure.Identity;
using Azure.ResourceManager;
using Azure.ResourceManager.CosmosDB;
using Azure.ResourceManager.CosmosDB.Models;

namespace Azure.Data.Cosmos.Samples;

internal static class Example
{
    private const string PartitionPath = "/tenantId";
    private const string Usage = """
        CreateAndRead [--existing | --emulator] [--detailed]
          Default:    Set COSMOS_ACCOUNT_RESOURCE_ID to the Azure Cosmos DB account's ARM ID.
                      Create missing resources using Entra authentication and Azure Resource Manager.
          --existing: Set COSMOS_ENDPOINT. Skip provisioning; use Entra only for item access.
          --emulator: Set COSMOS_EMULATOR_KEY for a running local emulator. COSMOS_ENDPOINT
                      defaults to https://localhost:8081/ and must be an HTTPS loopback address.
          --detailed: Print detailed diagnostic JSON as well as status, RU charge and timing.
          Optional:   COSMOS_DATABASE (sales), COSMOS_CONTAINER (orders), COSMOS_PREFERRED_REGION.
          Identity:   COSMOS_IDENTITY=default for development, or managed for Azure hosting.
                      In managed mode, set AZURE_CLIENT_ID for a user-assigned managed identity.
        All modes insert two new documents per run. No resources are deleted.
        """;

    private static async Task<int> Main(string[] args)
    {
        if (args.Contains("--help") || args.Contains("-h")) { Console.WriteLine(Usage); return 0; }
        bool existing = args.Contains("--existing"), emulator = args.Contains("--emulator"), detailed = args.Contains("--detailed");
        if ((existing && emulator) || args.Any(a => a is not ("--existing" or "--emulator" or "--detailed")))
        {
            Console.Error.WriteLine(Usage);
            return 2;
        }

        using var stop = new CancellationTokenSource();
        ConsoleCancelEventHandler cancel = (_, e) => { e.Cancel = true; stop.Cancel(); };
        Console.CancelKeyPress += cancel;
        try
        {
            string db = Environment.GetEnvironmentVariable("COSMOS_DATABASE") ?? "sales";
            string collection = Environment.GetEnvironmentVariable("COSMOS_CONTAINER") ?? "orders";
            var options = ClientOptions(detailed);
            using CosmosClient client = await ConnectAsync(db, collection, existing, emulator, options, stop.Token);
            if (emulator) await EnsureEmulatorResourcesAsync(client, db, collection, stop.Token);

            CosmosContainer container = await client.GetContainerAsync(db, collection, stop.Token);
            var definition = (await container.ReadAsync(cancellationToken: stop.Token)).Properties?.PartitionKeyDefinition;
            if (definition?.Paths is not [PartitionPath])
                throw new InvalidOperationException($"Container '{db}/{collection}' must have exactly one partition key path: {PartitionPath}. No items were written.");

            string run = Guid.NewGuid().ToString("N");
            await CreateAndReadAsync(container, new Order($"{run}-1", "tenant-42", 25m), stop.Token);
            await CreateAndReadAsync(container, new Order($"{run}-2", "tenant-43", 49.95m), stop.Token);
            return 0;
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested) { Console.Error.WriteLine("Cancelled. An admitted write may already have completed."); return 130; }
        catch (CosmosException ex)
        {
            Console.Error.WriteLine($"Cosmos DB: HTTP {ex.Status}/{ex.SubStatusCode}, code={ex.ErrorCode}, activity={ex.ActivityId}, retryAfter={ex.RetryAfter}.");
        }
        catch (RequestFailedException ex) { Console.Error.WriteLine($"Azure Resource Manager: HTTP {ex.Status}, code={ex.ErrorCode}."); }
        catch (DllNotFoundException) { Console.Error.WriteLine("Set COSMOS_NATIVE_DRIVER_DIR to the directory containing azurecosmosdriver 0.4.0 for this OS and architecture, then rebuild."); }
        catch (Exception ex) { Console.Error.WriteLine(ex.Message); }
        finally { Console.CancelKeyPress -= cancel; }
        return 1;
    }

    private static CosmosClientOptions ClientOptions(bool detailed)
    {
        string region = Environment.GetEnvironmentVariable("COSMOS_PREFERRED_REGION");
        return new CosmosClientOptions
        {
            Routing = string.IsNullOrWhiteSpace(region) ? null : CosmosRoutingStrategy.PreferredRegions(region),
            Operation = new CosmosOperationOptions
            {
                ConsistencyStrategy = CosmosReadConsistencyStrategy.Session,
                EndToEndTimeout = TimeSpan.FromSeconds(8),
                ThrottlingRetry = new CosmosThrottlingRetryOptions { MaxRetryCount = 3, MaxRetryWaitTime = TimeSpan.FromSeconds(4) },
            },
            DiagnosticsVerbosity = detailed ? CosmosDiagnosticsVerbosity.Detailed : CosmosDiagnosticsVerbosity.Summary,
            DiagnosticsHandler = e =>
            {
                if (e.DiagnosticsSnapshot is not { } d) return;
                Console.WriteLine($"  {e.Operation}: HTTP {d.StatusCode}, {d.TotalRequestCharge:F2} RU, {d.AttemptCount} attempt(s), {d.Elapsed.TotalMilliseconds:F0} ms");
                if (detailed) Console.WriteLine(d.Json);
            },
        };
    }

    private static async Task<CosmosClient> ConnectAsync(string db, string container, bool existing, bool emulator, CosmosClientOptions options, CancellationToken token)
    {
        if (emulator)
        {
            var endpoint = new Uri(Environment.GetEnvironmentVariable("COSMOS_ENDPOINT") ?? "https://localhost:8081/");
            if (!endpoint.IsAbsoluteUri || endpoint.Scheme != Uri.UriSchemeHttps || !endpoint.IsLoopback || endpoint.UserInfo.Length != 0)
                throw new ArgumentException("--emulator requires an HTTPS loopback endpoint. Never send emulator credentials to a remote host.");
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
            timeout.CancelAfter(TimeSpan.FromSeconds(30));
            return await CosmosClient.CreateAsync(endpoint, new AzureKeyCredential(Required("COSMOS_EMULATOR_KEY")), options, timeout.Token);
        }

        TokenCredential credential = (Environment.GetEnvironmentVariable("COSMOS_IDENTITY") ?? "default").ToLowerInvariant() switch
        {
            "default" => new DefaultAzureCredential(),
            "managed" => new ManagedIdentityCredential(Environment.GetEnvironmentVariable("AZURE_CLIENT_ID") is { Length: > 0 } id
                ? ManagedIdentityId.FromUserAssignedClientId(id) : ManagedIdentityId.SystemAssigned),
            _ => throw new ArgumentException("COSMOS_IDENTITY must be 'default' or 'managed'."),
        };
        Uri accountEndpoint = existing ? new Uri(Required("COSMOS_ENDPOINT")) : await EnsureAzureResourcesAsync(credential, db, container, token);
        using var startup = CancellationTokenSource.CreateLinkedTokenSource(token);
        startup.CancelAfter(TimeSpan.FromSeconds(30)); // Operation.EndToEndTimeout does not bound account bootstrap.
        return await CosmosClient.CreateAsync(accountEndpoint, credential, options, startup.Token);
    }

    private static async Task<Uri> EnsureAzureResourcesAsync(TokenCredential credential, string db, string container, CancellationToken token)
    {
        // Token clients can write items, but cannot create databases/containers through the SQL data plane.
        var id = new ResourceIdentifier(Required("COSMOS_ACCOUNT_RESOURCE_ID"));
        var arm = new ArmClient(credential, id.SubscriptionId);
        var account = (await arm.GetCosmosDBAccountResource(id).GetAsync(token)).Value;
        var databases = account.GetCosmosDBSqlDatabases();
        var found = await databases.GetIfExistsAsync(db, token);
        CosmosDBSqlDatabaseResource database;
        if (found.HasValue) database = found.Value;
        else
        {
            var spec = new CosmosDBSqlDatabaseCreateOrUpdateContent(account.Data.Location, new CosmosDBSqlDatabaseResourceInfo(db));
            database = (await databases.CreateOrUpdateAsync(WaitUntil.Completed, db, spec, token)).Value;
            Console.WriteLine($"Created database '{db}'.");
        }

        var containers = database.GetCosmosDBSqlContainers();
        if (!(await containers.ExistsAsync(container, token)).Value)
        {
            var resource = new CosmosDBSqlContainerResourceInfo(container)
            {
                PartitionKey = new CosmosDBContainerPartitionKey { Kind = CosmosDBPartitionKind.Hash, Version = 2, Paths = { PartitionPath } },
            };
            await containers.CreateOrUpdateAsync(WaitUntil.Completed, container, new CosmosDBSqlContainerCreateOrUpdateContent(account.Data.Location, resource), token);
            Console.WriteLine($"Created container '{db}/{container}'.");
        }
        return new Uri(account.Data.DocumentEndpoint);
    }

    private static async Task EnsureEmulatorResourcesAsync(CosmosClient client, string db, string container, CancellationToken token)
    {
        try { await client.CreateDatabaseAsync(new CosmosDatabaseProperties { Id = db }, cancellationToken: token); }
        catch (CosmosException ex) when (ex.Status == 409) { /* Already exists. */ }
        try
        {
            await client.GetDatabase(db).CreateContainerAsync(new CosmosContainerProperties
            {
                Id = container, PartitionKeyDefinition = new CosmosPartitionKeyDefinition { Paths = [PartitionPath] },
            }, cancellationToken: token);
        }
        catch (CosmosException ex) when (ex.Status == 409) { /* The caller checks the existing partition key before writing. */ }
    }

    private static async Task CreateAndReadAsync(CosmosContainer container, Order order, CancellationToken token)
    {
        var pk = new CosmosPartitionKey(order.TenantId); // The value, not the path "/tenantId".
        Console.WriteLine($"Creating id={order.Id}, tenantId={order.TenantId}"); // Also identifies a write if its outcome is ambiguous.
        var created = await container.CreateItemAsync(OrderJson.Default.Order, order.Id, pk, order, new CosmosItemOptions
        {
            Operation = new CosmosOperationOptions { EnableContentResponseOnWrite = false },
        }, token);

        // No query: a point read takes the item ID and the *same* complete logical partition key.
        var read = await container.ReadItemAsync(order.Id, pk, new CosmosItemOptions
        {
            SessionToken = created.SessionToken, // Optional on a single client; illustrates carrying session consistency across clients.
            Operation = new CosmosOperationOptions
            {
                EndToEndTimeout = TimeSpan.FromSeconds(2),
                ThrottlingRetry = new CosmosThrottlingRetryOptions { MaxRetryCount = 0 }, // Only this read skips 429 retries.
            },
        }, token);
        Order saved = read.ReadContent(OrderJson.Default.Order);
        if (saved != order) throw new InvalidOperationException($"Point read did not return the order that was written: {order.Id}.");
        Console.WriteLine($"Verified {saved.Id}: tenant={saved.TenantId}, total={saved.Total}, create HTTP {created.Status}, read HTTP {read.Status}.");
    }

    private static string Required(string name) => Environment.GetEnvironmentVariable(name) is { Length: > 0 } value
        ? value : throw new ArgumentException($"Set {name}. Run with --help for configuration.");
}

internal sealed record Order([property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("tenantId")] string TenantId, [property: JsonPropertyName("total")] decimal Total);

[JsonSerializable(typeof(Order))]
internal partial class OrderJson : JsonSerializerContext { }