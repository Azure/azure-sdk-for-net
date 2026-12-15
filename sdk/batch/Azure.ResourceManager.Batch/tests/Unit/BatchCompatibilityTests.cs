// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Batch.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Batch.Tests
{
    public class BatchCompatibilityTests
    {
        [Test]
        public void LegacyPoolUpdateRejectsUntypedNullOrDefault()
        {
            const string subscriptionId = "11111111-1111-1111-1111-111111111111";
            ResourceIdentifier poolId = BatchAccountPoolResource.CreateResourceIdentifier(subscriptionId, "group", "account", "pool");
            ArmClient client = new ArmClient(new MockCredential(), subscriptionId);
            BatchAccountPoolResource pool = client.GetBatchAccountPoolResource(poolId);

            Assert.That(Assert.Throws<ArgumentNullException>(() => pool.Update(null)).ParamName, Is.EqualTo("data"));
            Assert.That(Assert.Throws<ArgumentNullException>(() => pool.Update(default)).ParamName, Is.EqualTo("data"));
            Assert.That(Assert.ThrowsAsync<ArgumentNullException>(async () => await pool.UpdateAsync(null)).ParamName, Is.EqualTo("data"));
            Assert.That(Assert.ThrowsAsync<ArgumentNullException>(async () => await pool.UpdateAsync(default)).ParamName, Is.EqualTo("data"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task PoolUpdateSettingsSendsPatch(bool useAsync)
        {
            string subscriptionId = Guid.NewGuid().ToString();
            ResourceIdentifier poolId = BatchAccountPoolResource.CreateResourceIdentifier(subscriptionId, "group", "account", "pool");
            MockTransport transport = new MockTransport(request =>
            {
                Assert.That(request.Method, Is.EqualTo(RequestMethod.Patch));
                Assert.That(request.Uri.ToUri().AbsolutePath, Is.EqualTo(poolId.ToString()));
                Assert.That(request.Uri.ToUri().Query, Is.EqualTo("?api-version=2026-10-01"));
                Assert.That(request.Headers.TryGetValue("If-Match", out string ifMatch), Is.True);
                Assert.That(ifMatch, Is.EqualTo("\"pool-etag\""));

                using MemoryStream stream = new MemoryStream();
                request.Content.WriteTo(stream, CancellationToken.None);
                using JsonDocument body = JsonDocument.Parse(stream.ToArray());
                JsonElement properties = body.RootElement.GetProperty("properties");
                Assert.That(properties.GetProperty("displayName").GetString(), Is.EqualTo("Updated pool"));
                Assert.That(properties.TryGetProperty("vmSize", out _), Is.False);
                Assert.That(properties.TryGetProperty("metadata", out _), Is.False);
                JsonElement configuration = properties.GetProperty("deploymentConfiguration").GetProperty("virtualMachineConfiguration");
                JsonElement zonePolicy = configuration.GetProperty("resiliencyPolicy").GetProperty("zoneAllocationPolicy");
                Assert.That(zonePolicy.GetProperty("maxZoneCount").GetInt32(), Is.EqualTo(2));
                Assert.That(zonePolicy.GetProperty("maxInstancePercentPerZonePolicy").GetProperty("value").GetInt32(), Is.EqualTo(60));
                Assert.That(zonePolicy.GetProperty("maxInstancePercentPerZonePolicy").TryGetProperty("enabled", out _), Is.False);
                Assert.That(configuration.TryGetProperty("zonePlacementPolicy", out _), Is.False);
                return new MockResponse(200).SetContent($"{{\"id\":\"{poolId}\",\"properties\":{{\"displayName\":\"Updated pool\"}}}}");
            });
            ArmClient client = new ArmClient(new MockCredential(), subscriptionId, new ArmClientOptions { Transport = transport });
            BatchAccountPoolResource pool = client.GetBatchAccountPoolResource(poolId);
            BatchAccountPoolPatch patch = new BatchAccountPoolPatch
            {
                Properties = new PoolPatchProperties
                {
                    DisplayName = "Updated pool",
                    DeploymentVirtualMachineConfiguration = new VirtualMachineConfigurationPatch(new BatchImageReference(), "batch.node.ubuntu 22.04")
                    {
                        ResiliencyZoneAllocationPolicy = new ZoneAllocationPolicyPatch
                        {
                            MaxZoneCount = 2,
                            MaxInstancePercentPerZonePolicy = new MaxInstancePercentPerZonePolicyPatch { Value = 60 }
                        }
                    }
                }
            };

            Response<BatchAccountPoolResource> result = useAsync
                ? await pool.UpdateSettingsAsync(patch, ifMatch: new ETag("\"pool-etag\""))
                : pool.UpdateSettings(patch, ifMatch: new ETag("\"pool-etag\""));

            Assert.That(result.Value.Id, Is.EqualTo(poolId));
            Assert.That(result.Value.Data.DisplayName, Is.EqualTo("Updated pool"));
            Assert.That(result.GetRawResponse().Status, Is.EqualTo(200));
        }

        [Test]
        public void PoolUpdateSettingsRejectsNull()
        {
            const string subscriptionId = "11111111-1111-1111-1111-111111111111";
            ResourceIdentifier poolId = BatchAccountPoolResource.CreateResourceIdentifier(subscriptionId, "group", "account", "pool");
            ArmClient client = new ArmClient(new MockCredential(), subscriptionId);
            BatchAccountPoolResource pool = client.GetBatchAccountPoolResource(poolId);

            Assert.That(Assert.Throws<ArgumentNullException>(() => pool.UpdateSettings(null)).ParamName, Is.EqualTo("patch"));
            Assert.That(Assert.ThrowsAsync<ArgumentNullException>(async () => await pool.UpdateSettingsAsync(null)).ParamName, Is.EqualTo("patch"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task PoolTagFallbackUsesPatchBridge(bool useAsync)
        {
            string subscriptionId = Guid.NewGuid().ToString();
            ResourceIdentifier poolId = BatchAccountPoolResource.CreateResourceIdentifier(subscriptionId, "group", "account", "pool");
            int requests = 0;
            MockTransport transport = new MockTransport(request =>
            {
                requests++;
                Assert.That(request.Uri.ToUri().AbsolutePath, Is.EqualTo(poolId.ToString()));
                if (requests == 1)
                {
                    Assert.That(request.Method, Is.EqualTo(RequestMethod.Get));
                    return new MockResponse(200).SetContent($"{{\"id\":\"{poolId}\",\"tags\":{{\"existing\":\"value\"}}}}");
                }

                Assert.That(request.Method, Is.EqualTo(RequestMethod.Patch));
                using MemoryStream stream = new MemoryStream();
                request.Content.WriteTo(stream, CancellationToken.None);
                using JsonDocument body = JsonDocument.Parse(stream.ToArray());
                JsonElement tags = body.RootElement.GetProperty("tags");
                Assert.That(tags.GetProperty("existing").GetString(), Is.EqualTo("value"));
                Assert.That(tags.GetProperty("added").GetString(), Is.EqualTo("new value"));
                Assert.That(body.RootElement.TryGetProperty("properties", out _), Is.False);
                return new MockResponse(200).SetContent($"{{\"id\":\"{poolId}\",\"tags\":{tags.GetRawText()}}}");
            });
            ArmClient client = new ArmClient(new MockCredential(), subscriptionId, new ArmClientOptions { Transport = transport });
            BatchAccountPoolResource pool = new PoolWithoutTagResource(client, poolId);

            Response<BatchAccountPoolResource> result = useAsync
                ? await pool.AddTagAsync("added", "new value")
                : pool.AddTag("added", "new value");

            Assert.That(requests, Is.EqualTo(2));
            Assert.That(result.Value.Data.Tags["added"], Is.EqualTo("new value"));
            Assert.That(result.Value.Data.Tags["existing"], Is.EqualTo("value"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task PoolUpdateAcceptsLegacyData(bool useAsync)
        {
            string subscriptionId = Guid.NewGuid().ToString();
            ResourceIdentifier poolId = BatchAccountPoolResource.CreateResourceIdentifier(subscriptionId, "group", "account", "pool");
            MockTransport transport = new MockTransport(request =>
            {
                Assert.That(request.Method, Is.EqualTo(RequestMethod.Patch));
                Assert.That(request.Uri.ToUri().AbsolutePath, Is.EqualTo(poolId.ToString()));
                Assert.That(request.Headers.TryGetValue("If-Match", out string ifMatch), Is.True);
                Assert.That(ifMatch, Is.EqualTo("*"));

                using MemoryStream stream = new MemoryStream();
                request.Content.WriteTo(stream, CancellationToken.None);
                using JsonDocument body = JsonDocument.Parse(stream.ToArray());
                Assert.That(body.RootElement.GetProperty("properties").GetProperty("displayName").GetString(), Is.EqualTo("Updated pool"));
                return new MockResponse(200).SetContent($"{{\"id\":\"{poolId}\",\"properties\":{{\"displayName\":\"Updated pool\"}}}}");
            });
            ArmClient client = new ArmClient(new MockCredential(), subscriptionId, new ArmClientOptions { Transport = transport });
            BatchAccountPoolResource pool = client.GetBatchAccountPoolResource(poolId);
            BatchAccountPoolData poolData = new BatchAccountPoolData { DisplayName = "Updated pool" };

            Response<BatchAccountPoolResource> result = useAsync
                ? await pool.UpdateAsync(data: poolData, ifMatch: ETag.All)
                : pool.Update(data: poolData, ifMatch: ETag.All);

            Assert.That(result.Value.Data.DisplayName, Is.EqualTo("Updated pool"));
            Assert.That(result.GetRawResponse().Status, Is.EqualTo(200));
        }

        [Test]
        public void LegacyTaskAuthenticationModeRetainsWireValue()
        {
            const string wireValue = "TaskAuthenticationToken";
            MockResponse response = new MockResponse(200).SetContent($"{{\"properties\":{{\"allowedAuthenticationModes\":[\"{wireValue}\"]}}}}");
            BatchAccountData account = BatchAccountData.FromResponse(response);
            CollectionAssert.AreEqual(new[] { BatchAuthenticationMode.TaskAuthenticationToken }, account.AllowedAuthenticationModes);

            BatchAccountPatch patch = new BatchAccountPatch
            {
                Properties = new BatchAccountUpdateProperties { AllowedAuthenticationModes = { BatchAuthenticationMode.TaskAuthenticationToken } }
            };
            using RequestContent content = BatchAccountPatch.ToRequestContent(patch);
            using MemoryStream stream = new MemoryStream();
            content.WriteTo(stream, CancellationToken.None);
            using JsonDocument body = JsonDocument.Parse(stream.ToArray());
            Assert.That(body.RootElement.GetProperty("properties").GetProperty("allowedAuthenticationModes")[0].GetString(), Is.EqualTo(wireValue));
        }

        private sealed class PoolWithoutTagResource : BatchAccountPoolResource
        {
            public PoolWithoutTagResource(ArmClient client, ResourceIdentifier id) : base(client, id)
            {
            }

            protected override bool CanUseTagResource(CancellationToken cancellationToken = default) => false;

            protected override Task<bool> CanUseTagResourceAsync(CancellationToken cancellationToken = default) => Task.FromResult(false);
        }
    }
}
