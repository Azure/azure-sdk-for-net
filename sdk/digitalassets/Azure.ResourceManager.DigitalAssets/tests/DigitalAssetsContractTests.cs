// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.DigitalAssets.Models;
using Azure.ResourceManager.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.DigitalAssets.Tests
{
    public class DigitalAssetsContractTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";
        private const string RollupId = "/subscriptions/" + SubscriptionId + "/resourceGroups/rg/providers/Microsoft.DigitalAssets/zkpRollups/rollup";
        private const string IdentityId = "/subscriptions/" + SubscriptionId + "/resourceGroups/rg/providers/Microsoft.ManagedIdentity/userAssignedIdentities/identity";
        private static readonly ModelReaderWriterOptions WireOptions = new ModelReaderWriterOptions("W");
        private const string RollupResponse = """
            {
              "id": "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg/providers/Microsoft.DigitalAssets/zkpRollups/rollup",
              "name": "rollup",
              "type": "Microsoft.DigitalAssets/zkpRollups",
              "location": "eastus",
              "properties": { "provisioningState": "Succeeded" }
            }
            """;

        [TestCase("UserAssigned", "UserAssigned")]
        [TestCase("SystemAssigned, UserAssigned", "SystemAssigned,UserAssigned")]
        public void IdentityOnlyPatchPreservesNullRemovalAndExplicitType(string identityType, string wireIdentityType)
        {
            var patch = new ZkpRollupPatch { Identity = new ManagedServiceIdentity(new ManagedServiceIdentityType(identityType)) };
            patch.Identity.UserAssignedIdentities[new ResourceIdentifier(IdentityId)] = null;
            patch.Identity.UserAssignedIdentities[new ResourceIdentifier(IdentityId + "-retained")] = new UserAssignedIdentity();

            using JsonDocument document = Write(patch);
            JsonElement identity = document.RootElement.GetProperty("identity");
            Assert.That(identity.GetProperty("type").GetString(), Is.EqualTo(wireIdentityType));
            JsonElement identities = identity.GetProperty("userAssignedIdentities");
            Assert.That(identities.GetProperty(IdentityId).ValueKind, Is.EqualTo(JsonValueKind.Null));
            Assert.That(identities.GetProperty(IdentityId + "-retained").EnumerateObject().MoveNext(), Is.False);
            Assert.That(document.RootElement.TryGetProperty("properties", out _), Is.False);
            Assert.That(document.RootElement.TryGetProperty("tags", out _), Is.False);

            var roundTrip = ModelReaderWriter.Read<ZkpRollupPatch>(
                BinaryData.FromString(document.RootElement.GetRawText()), WireOptions, AzureResourceManagerDigitalAssetsContext.Default);
            IDictionary<ResourceIdentifier, UserAssignedIdentity> identitiesByResourceId = roundTrip.Identity.UserAssignedIdentities;
            Assert.That(roundTrip.Identity.ManagedServiceIdentityType, Is.EqualTo(new ManagedServiceIdentityType(identityType)));
            Assert.That(identitiesByResourceId[new ResourceIdentifier(IdentityId)], Is.Null);
            Assert.That(identitiesByResourceId[new ResourceIdentifier(IdentityId + "-retained")], Is.Not.Null);
        }

        [TestCase("{\"type\":\"UserAssigned\"}")]
        [TestCase("{\"type\":\"UserAssigned\",\"userAssignedIdentities\":null}")]
        public void IdentityPatchAcceptsMissingOrNullIdentities(string json)
        {
            var patch = ModelReaderWriter.Read<ZkpRollupPatch>(
                BinaryData.FromString("{\"identity\":" + json + "}"), WireOptions, AzureResourceManagerDigitalAssetsContext.Default);

            Assert.That(patch.Identity.ManagedServiceIdentityType, Is.EqualTo(ManagedServiceIdentityType.UserAssigned));
            Assert.That(patch.Identity.UserAssignedIdentities, Is.Empty);
        }

        [Test]
        public void OperationalStatusUsesExpiresOnForValidUntilWireField()
        {
            var status = ModelReaderWriter.Read<DigitalAssetsOperationalStatus>(
                BinaryData.FromString("""
                    {"status":"Ready","evaluatedAt":"2026-01-01T00:00:00Z","validUntil":"2026-01-02T00:00:00Z"}
                    """), WireOptions, AzureResourceManagerDigitalAssetsContext.Default);

            Assert.That(status.ExpiresOn, Is.EqualTo(new DateTimeOffset(2026, 1, 2, 0, 0, 0, TimeSpan.Zero)));
        }

        [Test]
        public void ConfigurationPatchOmitsUnchangedProperties()
        {
            var patch = new ZkpRollupPatch
            {
                Properties = new ZkpRollupPatchProperties { BootNodeRpcPort = 8545 }
            };

            using JsonDocument document = Write(patch);
            JsonElement properties = document.RootElement.GetProperty("properties");
            Assert.That(properties.GetProperty("bootNodeRpcPort").GetInt32(), Is.EqualTo(8545));
            Assert.That(properties.TryGetProperty("tokenOwnerAccounts", out _), Is.False);
            Assert.That(properties.TryGetProperty("bootNodeId", out _), Is.False);
            Assert.That(properties.TryGetProperty("bootNodeIp", out _), Is.False);
            Assert.That(properties.TryGetProperty("bootNodeP2pPort", out _), Is.False);
            Assert.That(document.RootElement.TryGetProperty("identity", out _), Is.False);
            Assert.That(document.RootElement.TryGetProperty("tags", out _), Is.False);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task RollupUpdatePollsAndPreservesIdentityRemoval(bool isAsync)
        {
            var transport = new MockTransport(request =>
            {
                if (request.Method == RequestMethod.Patch)
                {
                    Assert.That(request.Uri.ToUri().PathAndQuery, Is.EqualTo(RollupId + "?api-version=2025-09-01-preview"));
                    using var stream = new MemoryStream();
                    request.Content.WriteTo(stream, CancellationToken.None);
                    using JsonDocument document = JsonDocument.Parse(stream.ToArray());
                    JsonElement identity = document.RootElement.GetProperty("identity");
                    Assert.That(identity.GetProperty("type").GetString(), Is.EqualTo("UserAssigned"));
                    Assert.That(identity.GetProperty("userAssignedIdentities").GetProperty(IdentityId).ValueKind, Is.EqualTo(JsonValueKind.Null));
                    return new MockResponse(202)
                        .AddHeader("Azure-AsyncOperation", "https://management.azure.com/operations/update")
                        .AddHeader("Retry-After", "0");
                }

                Assert.That(request.Method, Is.EqualTo(RequestMethod.Get));
                if (request.Uri.ToUri().AbsolutePath == "/operations/update")
                {
                    return new MockResponse(200).SetContent("""{"status":"Succeeded"}""");
                }

                Assert.That(request.Uri.ToUri().PathAndQuery, Is.EqualTo(RollupId + "?api-version=2025-09-01-preview"));
                return new MockResponse(200).SetContent(RollupResponse);
            });
            ZkpRollupResource rollup = CreateClient(transport).GetZkpRollupResource(new ResourceIdentifier(RollupId));
            var patch = new ZkpRollupPatch { Identity = new ManagedServiceIdentity(ManagedServiceIdentityType.UserAssigned) };
            patch.Identity.UserAssignedIdentities[new ResourceIdentifier(IdentityId)] = null;

            ArmOperation<ZkpRollupResource> operation = isAsync
                ? await rollup.UpdateAsync(WaitUntil.Completed, patch)
                : rollup.Update(WaitUntil.Completed, patch);

            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(operation.Value.Data.Id.ToString(), Is.EqualTo(RollupId));
            Assert.That(operation.Value.Data.Properties.ProvisioningState, Is.EqualTo(DigitalAssetsProvisioningState.Succeeded));
            Assert.That(transport.Requests, Has.Count.EqualTo(3));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task PartitionListFollowsNextLinkAndPreservesResourceIds(bool isAsync)
        {
            int page = 0;
            var transport = new MockTransport(request =>
            {
                Assert.That(request.Method, Is.EqualTo(RequestMethod.Get));
                Assert.That(request.Uri.ToUri().AbsolutePath, Is.EqualTo(RollupId + "/partitions"));
                Assert.That(request.Uri.ToUri().Query, Does.Contain("api-version=2025-09-01-preview"));
                page++;
                if (page == 2)
                {
                    Assert.That(request.Uri.ToUri().Query, Does.Contain("skiptoken=next"));
                }

                return new MockResponse(200).SetContent(
                    "{\"value\":[{\"id\":\"" + RollupId + "/partitions/partition" + page +
                    "\",\"name\":\"partition" + page + "\",\"type\":\"Microsoft.DigitalAssets/zkpRollups/partitions\",\"location\":\"eastus\"}]" +
                    (page == 1 ? ",\"nextLink\":\"" + RollupId + "/partitions?skiptoken=next\"" : "") + "}");
            });
            ZkpRollupPartitionCollection partitions = CreateClient(transport).GetZkpRollupResource(new ResourceIdentifier(RollupId)).GetZkpRollupPartitions();
            var ids = new List<string>();

            if (isAsync)
            {
                await foreach (ZkpRollupPartitionResource partition in partitions.GetAllAsync())
                {
                    ids.Add(partition.Data.Id.ToString());
                }
            }
            else
            {
                foreach (ZkpRollupPartitionResource partition in partitions.GetAll())
                {
                    ids.Add(partition.Data.Id.ToString());
                }
            }

            Assert.That(ids, Is.EqualTo(new[] { RollupId + "/partitions/partition1", RollupId + "/partitions/partition2" }));
            Assert.That(transport.Requests, Has.Count.EqualTo(2));
        }

        private static JsonDocument Write(ZkpRollupPatch patch) => JsonDocument.Parse(
            ModelReaderWriter.Write(patch, WireOptions, AzureResourceManagerDigitalAssetsContext.Default));

        private static ArmClient CreateClient(MockTransport transport)
        {
            var options = new ArmClientOptions { Transport = transport };
            options.Retry.MaxRetries = 0;
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }
    }
}
