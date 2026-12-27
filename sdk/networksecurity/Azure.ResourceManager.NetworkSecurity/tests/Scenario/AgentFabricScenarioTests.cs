// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.NetworkSecurity.Models;
using Azure.ResourceManager.Resources;
using NUnit.Framework;
using ArmModels = Azure.ResourceManager.Models;

namespace Azure.ResourceManager.NetworkSecurity.Tests
{
    public class AgentFabricScenarioTests : NetworkSecurityManagementTestBase
    {
        private static readonly AzureLocation s_location = new("centraluseuap");

        public AgentFabricScenarioTests(bool isAsync)
            : base(isAsync)
        {
            JsonPathSanitizers.Add("$..apiKey");
        }

        [TestCase]
        [RecordedTest]
        public async Task ClusterAssociationUpdateWaitsForSkuUpgrade()
        {
            ResourceGroupResource rg = await CreateResourceGroup(DefaultSubscription, "rg-netsec-", s_location);
            AgentFabricResource fabric = await CreateFabricAsync(rg, Recording.GenerateAssetName("fabric"), contentInspectionProfile: null);
            var clusterId = new ResourceIdentifier(TestEnvironment.AksClusterResourceId);
            string associationName = Recording.GenerateAssetName("assoc");

            var associationData = new ClusterAssociationData(s_location)
            {
                Properties = new ClusterAssociationProperties(clusterId)
                {
                    Sku = ClusterAssociationSkuName.Standard,
                },
            };
            ClusterAssociationResource association = (await fabric.GetClusterAssociations()
                .CreateOrUpdateAsync(WaitUntil.Completed, associationName, associationData)).Value;
            Assert.That(association.Data.Properties.Sku, Is.EqualTo(ClusterAssociationSkuName.Standard));
            Assert.That(association.Data.Properties.ProvisioningState, Is.EqualTo(AgentFabricProvisioningState.Succeeded));

            // The upgrade is asynchronous: the service answers 202 and the SDK must poll until it is done.
            var patch = new ClusterAssociationPatch(new ClusterAssociationUpdateProperties
            {
                ClusterResourceId = clusterId,
                Sku = ClusterAssociationSkuName.Premium,
            });
            ArmOperation<ClusterAssociationResource> update = await association.UpdateAsync(WaitUntil.Completed, patch);

            Assert.That(update.HasCompleted, Is.True);
            Assert.That(update.Value.Data.Properties.Sku, Is.EqualTo(ClusterAssociationSkuName.Premium));
            Assert.That(update.Value.Data.Properties.ProvisioningState, Is.EqualTo(AgentFabricProvisioningState.Succeeded));

            ClusterAssociationResource current = await association.GetAsync();
            Assert.That(current.Data.Properties.Sku, Is.EqualTo(ClusterAssociationSkuName.Premium));
            Assert.That(current.Data.Properties.ProvisioningState, Is.EqualTo(AgentFabricProvisioningState.Succeeded));

            await current.DeleteAsync(WaitUntil.Completed);
            await fabric.DeleteAsync(WaitUntil.Completed);
        }

        [TestCase]
        [RecordedTest]
        public async Task FabricGetModifyPutKeepsContentSafetyConnection()
        {
            ResourceGroupResource rg = await CreateResourceGroup(DefaultSubscription, "rg-netsec-", s_location);
            var endpoint = new Uri(TestEnvironment.ContentSafetyEndpoint);
            AgentFabricResource fabric = await CreateFabricAsync(
                rg,
                Recording.GenerateAssetName("fabric"),
                new ContentInspectionProfile { Endpoint = endpoint, ApiKey = TestEnvironment.ContentSafetyApiKey });

            // GET returns the endpoint only; the key is write-only.
            AgentFabricResource fetched = await fabric.GetAsync();
            Assert.That(fetched.Data.Properties.ContentInspectionProfile.Endpoint, Is.EqualTo(endpoint));
            Assert.That(fetched.Data.Properties.ContentInspectionProfile.ApiKey, Is.Null);

            // Change an unrelated field and PUT the fetched data back, as a GET-modify-PUT client does.
            AgentFabricData data = fetched.Data;
            data.Tags["sdk-test"] = "get-modify-put";
            AgentFabricResource updated = (await rg.GetAgentFabrics()
                .CreateOrUpdateAsync(WaitUntil.Completed, fabric.Data.Name, data)).Value;

            Assert.That(updated.Data.Tags["sdk-test"], Is.EqualTo("get-modify-put"));
            Assert.That(updated.Data.Properties.ProvisioningState, Is.EqualTo(AgentFabricProvisioningState.Succeeded));
            Assert.That(updated.Data.Properties.ContentInspectionProfile?.Endpoint, Is.EqualTo(endpoint));

            AgentFabricResource afterUpdate = await fabric.GetAsync();
            Assert.That(afterUpdate.Data.Properties.ContentInspectionProfile?.Endpoint, Is.EqualTo(endpoint));

            await afterUpdate.DeleteAsync(WaitUntil.Completed);
        }

        private static async Task<AgentFabricResource> CreateFabricAsync(
            ResourceGroupResource rg, string name, ContentInspectionProfile contentInspectionProfile)
        {
            var data = new AgentFabricData(s_location)
            {
                Identity = new ArmModels.ManagedServiceIdentity(ArmModels.ManagedServiceIdentityType.SystemAssigned),
                Properties = new AgentFabricProperties { ContentInspectionProfile = contentInspectionProfile },
            };
            AgentFabricResource fabric = (await rg.GetAgentFabrics().CreateOrUpdateAsync(WaitUntil.Completed, name, data)).Value;
            Assert.That(fabric.Data.Properties.ProvisioningState, Is.EqualTo(AgentFabricProvisioningState.Succeeded));
            return fabric;
        }
    }
}
