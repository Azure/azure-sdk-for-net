// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Resources;
using NUnit.Framework;

namespace Azure.ResourceManager.Tests
{
    [Parallelizable]
    public class ResourceProviderApiVersionTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000000";
        private static readonly ResourceType StorageAccountType = new("Microsoft.Storage/storageAccounts");

        [TestCase(false)]
        [TestCase(true)]
        public async Task PrefersAndCachesDefaultApiVersion(bool isAsync)
        {
            var transport = CreateTransport("2024-01-01", ["2025-01-01", "2024-01-01"]);
            var providers = CreateProviders(transport);

            Assert.AreEqual("2024-01-01", await GetApiVersion(providers, isAsync));
            Assert.AreEqual(1, transport.Requests.Count);
        }

        [TestCase(false, null)]
        [TestCase(true, null)]
        [TestCase(false, "")]
        [TestCase(true, "")]
        public async Task FallsBackToFirstAdvertisedVersionWithoutDefault(bool isAsync, string defaultApiVersion)
        {
            var transport = CreateTransport(defaultApiVersion, ["2025-01-01", "2024-01-01"]);
            var providers = CreateProviders(transport);

            Assert.AreEqual("2025-01-01", await GetApiVersion(providers, isAsync));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task UsesDefaultWhenAdvertisedVersionsAreEmpty(bool isAsync)
        {
            var transport = CreateTransport("2024-01-01", []);
            var providers = CreateProviders(transport);

            Assert.AreEqual("2024-01-01", await GetApiVersion(providers, isAsync));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task ExplicitOverrideTakesPrecedenceWithoutProviderDiscovery(bool isAsync)
        {
            var transport = CreateTransport("2024-01-01", ["2025-01-01", "2024-01-01"]);
            var options = new ArmClientOptions { Transport = transport };
            options.SetApiVersion(StorageAccountType, "2023-01-01");
            var providers = CreateProviders(transport, options);

            Assert.AreEqual("2023-01-01", await GetApiVersion(providers, isAsync));
            Assert.IsEmpty(transport.Requests);
        }

        private static ResourceProviderCollection CreateProviders(MockTransport transport, ArmClientOptions options = null)
        {
            var client = new ArmClient(new MockCredential(), SubscriptionId, options ?? new ArmClientOptions { Transport = transport });
            return client.GetSubscriptionResource(new ResourceIdentifier($"/subscriptions/{SubscriptionId}")).GetResourceProviders();
        }

        private static async Task<string> GetApiVersion(ResourceProviderCollection providers, bool isAsync)
        {
            return isAsync
                ? await providers.GetApiVersionAsync(StorageAccountType)
                : providers.GetApiVersion(StorageAccountType);
        }

        private static MockTransport CreateTransport(string defaultApiVersion, string[] apiVersions)
        {
            var json = JsonSerializer.Serialize(new
            {
                id = $"/subscriptions/{SubscriptionId}/providers/Microsoft.Storage",
                @namespace = "Microsoft.Storage",
                resourceTypes = new[]
                {
                    new
                    {
                        resourceType = "storageAccounts",
                        apiVersions,
                        defaultApiVersion
                    }
                }
            });
            return new MockTransport(new MockResponse(200).WithContent(json));
        }
    }
}
