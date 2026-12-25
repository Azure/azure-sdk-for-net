// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Data.Common;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Azure.Identity;
using NUnit.Framework;

namespace Azure.Data.Cosmos.Tests;

internal sealed record LiveItem(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("tenantId")] string TenantId,
    [property: JsonPropertyName("message")] string Message);

public class CosmosItemLiveTests
{
    private const string DatabaseId = "cosmos-v4-live-tests";
    private const string ContainerId = "items";
    private const string PartitionPath = "/tenantId";

    [Test, Category("Live"), NonParallelizable]
    [Explicit("Writes to a Cosmos DB account and can provision billable resources. Select this test by name.")]
    public async Task CreateAndReadItem_LiveAsync()
    {
        string connectionString = Environment.GetEnvironmentVariable("COSMOS_CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(connectionString))
            Assert.Ignore("Set COSMOS_CONNECTION_STRING to a writable test account's connection string.");

        (Uri endpoint, AzureKeyCredential credential) = ParseConnectionString(connectionString);
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        using var runtime = new CosmosRuntime(); // Do not share account authentication caches with other tests.
        using var client = new CosmosClient(endpoint, credential, CreateOptions(runtime));
        await EnsureResourcesAsync(client, timeout.Token);
        await CreateAndReadItemAsync(client, timeout.Token);
    }

    [Test, Category("Live"), NonParallelizable]
    [Explicit("Writes and retains an item in an existing Cosmos DB container using Microsoft Entra ID.")]
    public async Task CreateAndReadItem_Aad_LiveAsync()
    {
        string address = Environment.GetEnvironmentVariable("COSMOS_ENDPOINT");
        if (string.IsNullOrWhiteSpace(address))
            Assert.Ignore("Set COSMOS_ENDPOINT to the HTTPS endpoint of a writable Cosmos DB test account.");

        if (!TryParseAccountEndpoint(address, out Uri endpoint))
            throw new FormatException("COSMOS_ENDPOINT must be an HTTPS account endpoint, not a connection string.");

        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        using var runtime = new CosmosRuntime();
        using var client = new CosmosClient(endpoint, new DefaultAzureCredential(), CreateOptions(runtime));
        // Data-plane provisioning requires a key. Use only the Entra identity for this test.
        await CreateAndReadItemAsync(client, timeout.Token);
    }

    private static CosmosClientOptions CreateOptions(CosmosRuntime runtime) => new()
    {
        Runtime = runtime,
        Operation = new CosmosOperationOptions
        {
            ConsistencyStrategy = CosmosReadConsistencyStrategy.Session,
            EndToEndTimeout = TimeSpan.FromSeconds(30),
        },
        DiagnosticsVerbosity = CosmosDiagnosticsVerbosity.Detailed,
        DiagnosticsHandler = LogDiagnostics,
    };

    private static async Task CreateAndReadItemAsync(CosmosClient client, CancellationToken token)
    {
        CosmosContainer container = client.GetContainer(DatabaseId, ContainerId);
        CosmosContainerResponse metadata = await container.ReadAsync(cancellationToken: token);
        Assert.That(metadata.Properties?.PartitionKeyDefinition?.Paths, Is.EqualTo(new[] { PartitionPath }),
            $"Expected {DatabaseId}/{ContainerId} to be partitioned by {PartitionPath}. No item was written.");

        var item = new LiveItem(Guid.NewGuid().ToString("N"), "test-tenant", "Cosmos V4 round trip");
        var partitionKey = new CosmosPartitionKey(item.TenantId);
        TestContext.Out.WriteLine($"Creating {DatabaseId}/{ContainerId}: id={item.Id}, tenantId={item.TenantId}");
        CosmosItemResponse created = await container.CreateItemAsync(SerializationTestContext.Default.LiveItem,
            item.Id, partitionKey, item, cancellationToken: token);
        LogResponse("Create", created);
        Assert.That(created.Status, Is.EqualTo(201));
        Assert.That(created.ETag, Is.Not.Null.And.Not.Empty);

        CosmosItemResponse read = await container.ReadItemAsync(item.Id, partitionKey,
            new CosmosItemOptions { SessionToken = created.SessionToken }, token);
        LogResponse("Read", read);
        Assert.That(read.Status, Is.EqualTo(200));
        Assert.That(read.ReadContent(SerializationTestContext.Default.LiveItem), Is.EqualTo(item));
    }

    private static async Task EnsureResourcesAsync(CosmosClient client, CancellationToken token)
    {
        try
        {
            await client.CreateDatabaseAsync(new CosmosDatabaseProperties { Id = DatabaseId }, cancellationToken: token);
        }
        catch (CosmosException ex) when (ex.Status == 409) { /* Reuse the existing database. */ }

        try
        {
            await client.GetDatabase(DatabaseId).CreateContainerAsync(new CosmosContainerProperties
            {
                Id = ContainerId,
                PartitionKeyDefinition = new CosmosPartitionKeyDefinition { Paths = [PartitionPath] },
            }, cancellationToken: token);
        }
        catch (CosmosException ex) when (ex.Status == 409) { /* Check the existing container before writing. */ }
    }

    // NUnit captures Out in the individual test result; Progress is not retained there.
    private static void LogDiagnostics(CosmosOperationDiagnostic diagnostic) =>
        TestContext.Out.WriteLine($"{diagnostic.Operation} diagnostics: {diagnostic.Diagnostics?.ToString() ?? "unavailable"}");

    private static void LogResponse(string operation, CosmosItemResponse response)
    {
        TestContext.Out.WriteLine($"{operation}: HTTP {response.Status}, {response.RequestCharge:F2} RU, " +
            $"{response.AttemptCount} attempt(s), elapsed={response.DiagnosticsSnapshot?.Elapsed}, activity={response.ActivityId}");
    }

    private static bool TryParseAccountEndpoint(string address, out Uri endpoint) =>
        Uri.TryCreate(address, UriKind.Absolute, out endpoint) &&
        endpoint.Scheme == Uri.UriSchemeHttps && endpoint.UserInfo.Length == 0 &&
        endpoint.AbsolutePath == "/" && endpoint.Query.Length == 0 && endpoint.Fragment.Length == 0;

    private static (Uri Endpoint, AzureKeyCredential Credential) ParseConnectionString(string value)
    {
        const string error = "COSMOS_CONNECTION_STRING must include an HTTPS AccountEndpoint and a nonempty AccountKey.";
        var settings = new DbConnectionStringBuilder();
        try
        {
            settings.ConnectionString = value;
        }
        catch (ArgumentException)
        {
            // Parser errors can contain parts of the connection string. Never include them in test output.
            throw new FormatException(error);
        }

        if (!settings.TryGetValue("AccountEndpoint", out object address) ||
            !TryParseAccountEndpoint(address as string, out Uri endpoint) ||
            !settings.TryGetValue("AccountKey", out object key) || string.IsNullOrWhiteSpace(key as string))
            throw new FormatException(error);

        return (endpoint, new AzureKeyCredential((string)key));
    }

    [Test]
    public void ConnectionStringPreservesKeyPaddingAndAcceptsEitherFieldOrder()
    {
        var parsed = ParseConnectionString("accountkey=test==;AccountEndpoint=https://example.invalid:443/;");
        Assert.That(parsed.Endpoint, Is.EqualTo(new Uri("https://example.invalid/")));
        Assert.That(parsed.Credential.Key, Is.EqualTo("test=="));
    }

    [TestCase("AccountKey=placeholder;")]
    [TestCase("AccountEndpoint=https://example.invalid/;")]
    [TestCase("AccountEndpoint=http://example.invalid/;AccountKey=placeholder;")]
    [TestCase("AccountEndpoint=https://example.invalid/;AccountKey=placeholder;invalid")]
    public void InvalidConnectionStringDoesNotDiscloseKey(string value)
    {
        var error = Assert.Throws<FormatException>(() => ParseConnectionString(value));
        Assert.That(error.ToString(), Does.Not.Contain("placeholder"));
    }
}
