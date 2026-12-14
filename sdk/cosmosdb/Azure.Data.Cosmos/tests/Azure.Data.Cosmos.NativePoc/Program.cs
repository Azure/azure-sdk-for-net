// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#pragma warning disable SCME0002 // Type is for evaluation purposes only

using System;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Data.Cosmos.Interop;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Azure.Data.Cosmos.NativePoc
{
    /// <summary>
    /// Creates items through the direct Rust-driver transport. Configure the "Cosmos" section using
    /// standard host configuration, for example Cosmos__Endpoint, Cosmos__Credential__CredentialSource,
    /// Cosmos__Credential__Key, and Cosmos__Options__MaxThrottleRetries.
    /// </summary>
    public static class Program
    {
        private const string DatabaseId = "nativepoc-db";
        private const string ContainerId = "items";
        private const string PartitionKeyPath = "/pk";

        public static async Task<int> Main(string[] args)
        {
            HostApplicationBuilder builder = Host.CreateApplicationBuilder();
            builder.AddCosmosPrototypeClient("Cosmos");

            int itemCount = args.Length > 0 && int.TryParse(args[0], out int parsed) && parsed > 0
                ? parsed
                : 1;

            using ServiceProvider provider = builder.Services.BuildServiceProvider();
            GatewayPrototypeClient client = provider.GetRequiredService<GatewayPrototypeClient>();

            Console.WriteLine(
                $"endpoint {client.Endpoint} | maxThrottleRetries={client.ClientOptions.MaxThrottleRetries}");

            await EnsureCreatedAsync("database", client.CreateDatabaseAsync(DatabaseId));
            Console.WriteLine($"azurecosmosdriver {NativeCosmosClient.NativeVersion}");
            await EnsureCreatedAsync(
                "container",
                client.CreateContainerAsync(DatabaseId, ContainerId, PartitionKeyPath));

            var stopwatch = Stopwatch.StartNew();
            NativeResponse[] responses = await Task.WhenAll(
                Enumerable.Range(0, itemCount).Select(CreateItemAsync));
            stopwatch.Stop();

            foreach (NativeResponse response in responses)
            {
                Console.WriteLine(
                    $"CREATE ITEM -> {response.HttpStatusCode}: {Encoding.UTF8.GetString(response.Body)}");
            }
            Console.WriteLine($"Created {responses.Length} item(s) in {stopwatch.ElapsedMilliseconds} ms.");
            return 0;

            Task<NativeResponse> CreateItemAsync(int index)
            {
                string partitionKey = $"tenant-{index % 3}";
                byte[] item = JsonSerializer.SerializeToUtf8Bytes(
                    new Item(
                        Guid.NewGuid().ToString("N"),
                        partitionKey,
                        $"hello from Azure.Data.Cosmos #{index}"));
                GatewayPrototypeOptions operationOptions = itemCount >= 3 && index == 1
                    ? new GatewayPrototypeOptions { MaxThrottleRetries = 0 }
                    : null;
                return client.CreateItemAsync(
                    DatabaseId,
                    ContainerId,
                    partitionKey,
                    item,
                    operationOptions);
            }
        }

        private static async Task EnsureCreatedAsync(string what, Task<NativeResponse> create)
        {
            try
            {
                NativeResponse response = await create;
                Console.WriteLine($"CREATE {what.ToUpperInvariant()} -> {response.HttpStatusCode}");
            }
            catch (NativeOperationException ex) when (ex.HttpStatusCode == 409)
            {
                Console.WriteLine($"CREATE {what.ToUpperInvariant()} -> 409 (already exists)");
            }
        }

        private sealed record Item(string id, string pk, string name);
    }
}
