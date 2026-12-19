// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.AIGateway.Models;
using Azure.ResourceManager.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.AIGateway.Tests
{
    public class AIGatewayModelTests
    {
        [Test]
        public void DefaultProviderNamespaceResolvesToApiManagement()
        {
            Assert.That(ProviderConstants.DefaultProviderNamespace, Is.EqualTo("Microsoft.ApiManagement"));
        }

        [Test]
        public void ResourceTypeAndCreateResourceIdentifier()
        {
            Assert.That(ApiManagementAIGatewayResource.ResourceType, Is.EqualTo(new ResourceType("Microsoft.ApiManagement/aigateways")));

            ResourceIdentifier id = ApiManagementAIGatewayResource.CreateResourceIdentifier(
                "00000000-0000-0000-0000-000000000000",
                "rg-aigateway",
                "my-gateway");

            Assert.That(
                id.ToString(),
                Is.EqualTo("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg-aigateway/providers/Microsoft.ApiManagement/aigateways/my-gateway"));
            Assert.That(id.ResourceType, Is.EqualTo(ApiManagementAIGatewayResource.ResourceType));
            Assert.That(id.Name, Is.EqualTo("my-gateway"));
        }

        [Test]
        public void ModelFactoryCreatesExpectedModelsWithTypedETag()
        {
            ResourceIdentifier id = ApiManagementAIGatewayResource.CreateResourceIdentifier(
                "00000000-0000-0000-0000-000000000000",
                "rg-aigateway",
                "my-gateway");
            ResourceIdentifier subnetId = new ResourceIdentifier(
                "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg-net/providers/Microsoft.Network/virtualNetworks/vnet1/subnets/subnet1");
            ETag expectedETag = new ETag("\"etag-value-1\"");

            ApiManagementAIGatewayProperties properties = ArmAIGatewayModelFactory.ApiManagementAIGatewayProperties(
                provisioningState: ApiManagementAIGatewayProvisioningState.Succeeded,
                frontendDefaultHostname: "my-gateway.azure-api.net",
                backendSubnetId: subnetId);

            ApiManagementAIGatewaySku sku = ArmAIGatewayModelFactory.ApiManagementAIGatewaySku(
                name: "Standard",
                tier: ApiManagementAIGatewaySkuTier.Standard,
                size: "S1",
                family: "A",
                capacity: 2);

            ApiManagementAIGatewayData data = ArmAIGatewayModelFactory.ApiManagementAIGatewayData(
                id: id,
                name: "my-gateway",
                resourceType: ApiManagementAIGatewayResource.ResourceType,
                tags: new Dictionary<string, string> { ["env"] = "test" },
                location: AzureLocation.EastUS,
                properties: properties,
                identity: new ManagedServiceIdentity(ManagedServiceIdentityType.SystemAssigned),
                sku: sku,
                eTag: expectedETag);

            Assert.That(data.Id, Is.EqualTo(id));
            Assert.That(data.Name, Is.EqualTo("my-gateway"));
            Assert.That(data.Location, Is.EqualTo(AzureLocation.EastUS));
            Assert.That(data.Tags["env"], Is.EqualTo("test"));
            Assert.That(data.ETag, Is.EqualTo(expectedETag));
            Assert.That(data.Properties.ProvisioningState, Is.EqualTo(ApiManagementAIGatewayProvisioningState.Succeeded));
            Assert.That(data.Properties.FrontendDefaultHostname, Is.EqualTo("my-gateway.azure-api.net"));
            Assert.That(data.Properties.BackendSubnetId, Is.EqualTo(subnetId));
            Assert.That(data.Sku.Name, Is.EqualTo("Standard"));
            Assert.That(data.Sku.Tier, Is.EqualTo(ApiManagementAIGatewaySkuTier.Standard));
            Assert.That(data.Sku.Capacity, Is.EqualTo(2));

            ApiManagementAIGatewaySkuPatch skuPatch = ArmAIGatewayModelFactory.ApiManagementAIGatewaySkuPatch(
                name: "Premium",
                tier: ApiManagementAIGatewaySkuTier.Premium,
                size: "P1",
                family: "B",
                capacity: 4);

            ApiManagementAIGatewayPatch patch = ArmAIGatewayModelFactory.ApiManagementAIGatewayPatch(
                tags: new Dictionary<string, string> { ["tier"] = "premium" },
                identity: new ManagedServiceIdentity(ManagedServiceIdentityType.None),
                sku: skuPatch);

            Assert.That(patch.Tags["tier"], Is.EqualTo("premium"));
            Assert.That(patch.Identity.ManagedServiceIdentityType, Is.EqualTo(ManagedServiceIdentityType.None));
            Assert.That(patch.Sku.Name, Is.EqualTo("Premium"));
            Assert.That(patch.Sku.Tier, Is.EqualTo(ApiManagementAIGatewaySkuTier.Premium));
            Assert.That(patch.Sku.Capacity, Is.EqualTo(4));
        }

        [Test]
        public void ApiManagementAIGatewayDataJsonRoundTripPreservesETagAndProperties()
        {
            const string json = """
                {
                  "id": "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg-aigateway/providers/Microsoft.ApiManagement/aigateways/gw-1",
                  "name": "gw-1",
                  "type": "Microsoft.ApiManagement/aigateways",
                  "location": "eastus",
                  "tags": {
                    "owner": "platform"
                  },
                  "eTag": "\"abc-123\"",
                  "sku": {
                    "name": "Standard",
                    "tier": "Standard",
                    "capacity": 3
                  },
                  "properties": {
                    "provisioningState": "Succeeded",
                    "frontend": {
                      "defaultHostname": "gw-1.azure-api.net"
                    },
                    "backend": {
                      "subnet": {
                        "id": "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg-net/providers/Microsoft.Network/virtualNetworks/vnet1/subnets/s1"
                      }
                    }
                  }
                }
                """;

            ApiManagementAIGatewayData data = ModelReaderWriter.Read<ApiManagementAIGatewayData>(
                BinaryData.FromString(json),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerAIGatewayContext.Default);

            Assert.That(data, Is.Not.Null);
            Assert.That(data.Name, Is.EqualTo("gw-1"));
            Assert.That(data.Location, Is.EqualTo(AzureLocation.EastUS));
            Assert.That(data.ETag, Is.EqualTo(new ETag("\"abc-123\"")));
            Assert.That(data.Properties.ProvisioningState, Is.EqualTo(ApiManagementAIGatewayProvisioningState.Succeeded));
            Assert.That(data.Properties.FrontendDefaultHostname, Is.EqualTo("gw-1.azure-api.net"));
            Assert.That(
                data.Properties.BackendSubnetId.ToString(),
                Is.EqualTo("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg-net/providers/Microsoft.Network/virtualNetworks/vnet1/subnets/s1"));
            Assert.That(data.Sku.Name, Is.EqualTo("Standard"));
            Assert.That(data.Sku.Tier, Is.EqualTo(ApiManagementAIGatewaySkuTier.Standard));
            Assert.That(data.Sku.Capacity, Is.EqualTo(3));

            BinaryData serializedJson = ModelReaderWriter.Write(
                data,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerAIGatewayContext.Default);
            using (JsonDocument doc = JsonDocument.Parse(serializedJson))
            {
                Assert.That(doc.RootElement.GetProperty("eTag").GetString(), Is.EqualTo("\"abc-123\""));
                Assert.That(doc.RootElement.GetProperty("location").GetString(), Is.EqualTo("eastus"));
                Assert.That(doc.RootElement.GetProperty("sku").GetProperty("name").GetString(), Is.EqualTo("Standard"));
            }

            BinaryData wireJson = ModelReaderWriter.Write(
                data,
                new ModelReaderWriterOptions("W"),
                AzureResourceManagerAIGatewayContext.Default);
            using (JsonDocument wireDoc = JsonDocument.Parse(wireJson))
            {
                Assert.That(wireDoc.RootElement.TryGetProperty("eTag", out _), Is.False);
                Assert.That(wireDoc.RootElement.GetProperty("properties").TryGetProperty("provisioningState", out _), Is.False);
                Assert.That(wireDoc.RootElement.GetProperty("properties").TryGetProperty("backend", out _), Is.True);
            }
        }

        [Test]
        public void ApiManagementAIGatewayPatchJsonRoundTrip()
        {
            ApiManagementAIGatewayPatch patch = new ApiManagementAIGatewayPatch
            {
                Sku = new ApiManagementAIGatewaySkuPatch
                {
                    Name = "Basic",
                    Tier = ApiManagementAIGatewaySkuTier.Basic,
                    Capacity = 1
                }
            };
            patch.Tags["env"] = "dev";

            BinaryData serialized = ModelReaderWriter.Write(
                patch,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerAIGatewayContext.Default);

            ApiManagementAIGatewayPatch deserialized = ModelReaderWriter.Read<ApiManagementAIGatewayPatch>(
                serialized,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerAIGatewayContext.Default);

            Assert.That(deserialized, Is.Not.Null);
            Assert.That(deserialized.Tags["env"], Is.EqualTo("dev"));
            Assert.That(deserialized.Sku.Name, Is.EqualTo("Basic"));
            Assert.That(deserialized.Sku.Tier, Is.EqualTo(ApiManagementAIGatewaySkuTier.Basic));
            Assert.That(deserialized.Sku.Capacity, Is.EqualTo(1));
        }

        [Test]
        public void ProvisioningStateEqualityAndImplicitConversion()
        {
            ApiManagementAIGatewayProvisioningState fromString = "succeeded";
            Assert.That(fromString == ApiManagementAIGatewayProvisioningState.Succeeded, Is.True);
            Assert.That(fromString != ApiManagementAIGatewayProvisioningState.Succeeded, Is.False);
            Assert.That(fromString, Is.Not.EqualTo(ApiManagementAIGatewayProvisioningState.Failed));
            Assert.That(ApiManagementAIGatewayProvisioningState.Canceled.ToString(), Is.EqualTo("Canceled"));
        }
    }
}
