// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using Azure.Core;
using Azure.ResourceManager.Models;
using Azure.ResourceManager.PaloAltoNetworks.Ngfw.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.PaloAltoNetworks.Ngfw.Tests
{
    public class CloudManagerNameCompatibilityTests
    {
        [Test]
        public void FirewallDataCloudManagerNameForwardsToStrataCloudManagerConfiguration()
        {
            PaloAltoNetworksFirewallData data = ArmPaloAltoNetworksNgfwModelFactory.PaloAltoNetworksFirewallData(
                id: null,
                name: "fw",
                resourceType: PaloAltoNetworksFirewallResource.ResourceType,
                systemData: null,
                tags: null,
                location: AzureLocation.EastUS,
                panETag: null,
                networkProfile: null,
                isPanoramaManaged: null,
                isStrataCloudManaged: null,
                panoramaConfig: null,
                associatedRulestack: null,
                dnsSettings: null,
                frontEndSettings: null,
                provisioningState: null,
                planData: null,
                marketplaceDetails: null,
                cloudManagerName: null,
                identity: null);

            Assert.IsNull(data.CloudManagerName);
            Assert.IsNull(data.StrataCloudManagerConfiguration);

            // Setting null when already unset remains a no-op.
            data.CloudManagerName = null;
            Assert.IsNull(data.CloudManagerName);
            Assert.IsNull(data.StrataCloudManagerConfiguration);

            data.CloudManagerName = "scm-primary";
            Assert.AreEqual("scm-primary", data.CloudManagerName);
            Assert.IsNotNull(data.StrataCloudManagerConfiguration);
            Assert.AreEqual("scm-primary", data.StrataCloudManagerConfiguration.CloudManagerName);

            // Updating CloudManagerName preserves LinkCode on an existing configuration.
            data.StrataCloudManagerConfiguration.LinkCode = "link-123";
            data.CloudManagerName = "scm-updated";
            Assert.AreEqual("scm-updated", data.CloudManagerName);
            Assert.AreEqual("link-123", data.StrataCloudManagerConfiguration.LinkCode);

            // Clearing CloudManagerName while LinkCode is present keeps the configuration object.
            data.CloudManagerName = null;
            Assert.IsNull(data.CloudManagerName);
            Assert.IsNotNull(data.StrataCloudManagerConfiguration);
            Assert.AreEqual("link-123", data.StrataCloudManagerConfiguration.LinkCode);

            // Clearing CloudManagerName when LinkCode is absent clears the configuration object.
            data.StrataCloudManagerConfiguration.LinkCode = null;
            data.CloudManagerName = null;
            Assert.IsNull(data.CloudManagerName);
            Assert.IsNull(data.StrataCloudManagerConfiguration);
        }

        [Test]
        public void FirewallUpdatePropertiesCloudManagerNameForwardsToStrataCloudManagerConfiguration()
        {
            FirewallUpdateProperties properties = new FirewallUpdateProperties();

            Assert.IsNull(properties.CloudManagerName);
            Assert.IsNull(properties.StrataCloudManagerConfiguration);

            properties.CloudManagerName = null;
            Assert.IsNull(properties.StrataCloudManagerConfiguration);

            properties.CloudManagerName = "scm-patch";
            Assert.AreEqual("scm-patch", properties.CloudManagerName);
            Assert.IsNotNull(properties.StrataCloudManagerConfiguration);
            Assert.AreEqual("scm-patch", properties.StrataCloudManagerConfiguration.CloudManagerName);

            properties.StrataCloudManagerConfiguration.LinkCode = "patch-link";
            properties.CloudManagerName = "scm-patch-2";
            Assert.AreEqual("scm-patch-2", properties.CloudManagerName);
            Assert.AreEqual("patch-link", properties.StrataCloudManagerConfiguration.LinkCode);

            properties.CloudManagerName = null;
            Assert.IsNull(properties.CloudManagerName);
            Assert.IsNotNull(properties.StrataCloudManagerConfiguration);
            Assert.AreEqual("patch-link", properties.StrataCloudManagerConfiguration.LinkCode);

            properties.StrataCloudManagerConfiguration.LinkCode = null;
            properties.CloudManagerName = null;
            Assert.IsNull(properties.CloudManagerName);
            Assert.IsNull(properties.StrataCloudManagerConfiguration);
        }

        [Test]
        public void LegacyModelFactoryOverloadsPopulateCloudManagerName()
        {
            PaloAltoNetworksFirewallData data = ArmPaloAltoNetworksNgfwModelFactory.PaloAltoNetworksFirewallData(
                id: null,
                name: "fw",
                resourceType: PaloAltoNetworksFirewallResource.ResourceType,
                systemData: null,
                tags: null,
                location: AzureLocation.EastUS,
                panETag: null,
                networkProfile: null,
                isPanoramaManaged: null,
                isStrataCloudManaged: null,
                panoramaConfig: null,
                associatedRulestack: null,
                dnsSettings: null,
                frontEndSettings: null,
                provisioningState: null,
                planData: null,
                marketplaceDetails: null,
                cloudManagerName: "scm-factory",
                identity: null);

            Assert.AreEqual("scm-factory", data.CloudManagerName);
            Assert.AreEqual("scm-factory", data.StrataCloudManagerConfiguration.CloudManagerName);

            FirewallUpdateProperties update = ArmPaloAltoNetworksNgfwModelFactory.FirewallUpdateProperties(
                panETag: null,
                networkProfile: null,
                isPanoramaManaged: null,
                isStrataCloudManaged: null,
                panoramaConfig: null,
                cloudManagerName: "scm-update-factory",
                associatedRulestack: null,
                dnsSettings: null,
                frontEndSettings: null,
                planData: null,
                marketplaceDetails: null);

            Assert.AreEqual("scm-update-factory", update.CloudManagerName);
            Assert.AreEqual("scm-update-factory", update.StrataCloudManagerConfiguration.CloudManagerName);
        }

        [Test]
        public void FirewallDataModelFactorySupportsOptionalAndNamedParameters()
        {
            PaloAltoNetworksFirewallData empty = ArmPaloAltoNetworksNgfwModelFactory.PaloAltoNetworksFirewallData();
            Assert.IsNull(empty.Name);
            Assert.IsNotNull(empty.Tags);
            Assert.AreEqual(0, empty.Tags.Count);

            PaloAltoNetworksFirewallData partial = ArmPaloAltoNetworksNgfwModelFactory.PaloAltoNetworksFirewallData(
                name: "fw-named",
                location: AzureLocation.EastUS,
                firewallSku: "STANDARD",
                sessionDrainTimeoutInMinutes: 30,
                firewallMode: FirewallMode.Airsm);

            Assert.AreEqual("fw-named", partial.Name);
            Assert.AreEqual(AzureLocation.EastUS, partial.Location);
            Assert.AreEqual("STANDARD", partial.FirewallSku);
            Assert.AreEqual(30, partial.SessionDrainTimeoutInMinutes);
            Assert.AreEqual(FirewallMode.Airsm, partial.FirewallMode);

            // Verify GA 1.2.1 callers passing named `cloudManagerName` with omitted optional arguments compile and populate StrataCloudManagerConfiguration.
            PaloAltoNetworksFirewallData namedCloudManager = ArmPaloAltoNetworksNgfwModelFactory.PaloAltoNetworksFirewallData(
                name: "fw",
                location: AzureLocation.EastUS,
                cloudManagerName: "scm");
            Assert.AreEqual("fw", namedCloudManager.Name);
            Assert.AreEqual(AzureLocation.EastUS, namedCloudManager.Location);
            Assert.AreEqual("scm", namedCloudManager.CloudManagerName);
            Assert.IsNotNull(namedCloudManager.StrataCloudManagerConfiguration);
            Assert.AreEqual("scm", namedCloudManager.StrataCloudManagerConfiguration.CloudManagerName);

            FirewallUpdateProperties emptyUpdate = ArmPaloAltoNetworksNgfwModelFactory.FirewallUpdateProperties();
            Assert.IsNull(emptyUpdate.CloudManagerName);
            Assert.IsNull(emptyUpdate.StrataCloudManagerConfiguration);

            FirewallUpdateProperties namedUpdateCloudManager = ArmPaloAltoNetworksNgfwModelFactory.FirewallUpdateProperties(cloudManagerName: "scm");
            Assert.AreEqual("scm", namedUpdateCloudManager.CloudManagerName);
            Assert.IsNotNull(namedUpdateCloudManager.StrataCloudManagerConfiguration);
            Assert.AreEqual("scm", namedUpdateCloudManager.StrataCloudManagerConfiguration.CloudManagerName);

            // Verify 17-parameter 1.0 positional overload and 19-parameter GA 1.2.1 positional overload stay unambiguous.
            PaloAltoNetworksFirewallData legacy17 = ArmPaloAltoNetworksNgfwModelFactory.PaloAltoNetworksFirewallData(
                null,
                "fw-legacy17",
                PaloAltoNetworksFirewallResource.ResourceType,
                null,
                null,
                AzureLocation.EastUS,
                new ManagedServiceIdentity(ManagedServiceIdentityType.None));
            Assert.AreEqual("fw-legacy17", legacy17.Name);
            Assert.IsNotNull(legacy17.Identity);

            PaloAltoNetworksFirewallData legacy19 = ArmPaloAltoNetworksNgfwModelFactory.PaloAltoNetworksFirewallData(
                null,
                "fw-legacy19",
                PaloAltoNetworksFirewallResource.ResourceType,
                null,
                null,
                AzureLocation.EastUS,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                "scm-positional",
                null);
            Assert.AreEqual("fw-legacy19", legacy19.Name);
            Assert.AreEqual("scm-positional", legacy19.CloudManagerName);
        }

        [Test]
        public void RenamedPreviewTypesSerializeExpectedWireNames()
        {
            Assert.AreEqual("CNGFW", FirewallMode.Cngfw.ToString());
            Assert.AreEqual("AIRSM", FirewallMode.Airsm.ToString());

            PaloAltoNetworksMarketplacePlan plan = ArmPaloAltoNetworksNgfwModelFactory.PaloAltoNetworksMarketplacePlan(
                planId: "pan-plan",
                displayName: "PAN Plan",
                description: "Test plan",
                firewallMode: FirewallMode.Airsm);
            Assert.AreEqual("pan-plan", plan.PlanId);
            Assert.AreEqual("PAN Plan", plan.DisplayName);
            Assert.AreEqual("Test plan", plan.Description);
            Assert.AreEqual(FirewallMode.Airsm, plan.FirewallMode);

            PaloAltoNetworksMarketplaceOfferProperties offerProps = ArmPaloAltoNetworksNgfwModelFactory.PaloAltoNetworksMarketplaceOfferProperties(
                publisherId: "paloaltonetworks",
                offerId: "pan-ngfw",
                plans: new[] { plan });
            Assert.AreEqual(1, offerProps.Plans.Count);
            Assert.AreEqual("pan-plan", offerProps.Plans[0].PlanId);

            StrataCloudManagerLinkCodeContent linkCodeContent = new StrataCloudManagerLinkCodeContent("code-abc");
            string linkCodeJson = ModelReaderWriter.Write(linkCodeContent, ModelReaderWriterOptions.Json, AzureResourceManagerPaloAltoNetworksNgfwContext.Default).ToString();
            StringAssert.Contains("\"scmLinkCode\":\"code-abc\"", linkCodeJson);

            ResourceIdentifier storageId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Storage/storageAccounts/sa");
            AIGatewayLogStorageAccount storageAccount = new AIGatewayLogStorageAccount(storageId, "logs");
            Assert.AreEqual(storageId, storageAccount.Id);
            string storageJson = ModelReaderWriter.Write(storageAccount, ModelReaderWriterOptions.Json, AzureResourceManagerPaloAltoNetworksNgfwContext.Default).ToString();
            StringAssert.Contains("\"armId\":", storageJson);

            FirewallUpdateProperties update = new FirewallUpdateProperties
            {
                AIGatewayConfiguration = new AIGatewayConfigurationPatch
                {
                    Name = "gw",
                    Port = 443
                }
            };
            string updateJson = ModelReaderWriter.Write(update, ModelReaderWriterOptions.Json, AzureResourceManagerPaloAltoNetworksNgfwContext.Default).ToString();
            StringAssert.Contains("\"aigwConfig\":", updateJson);
        }
    }
}
