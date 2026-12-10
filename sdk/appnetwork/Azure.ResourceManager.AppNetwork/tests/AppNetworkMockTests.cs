// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.AppNetwork.Models;
using Azure.ResourceManager.Models;
using Azure.ResourceManager.Resources;
using NUnit.Framework;

namespace Azure.ResourceManager.AppNetwork.Tests
{
    [Parallelizable(ParallelScope.All)]
    public class AppNetworkMockTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000000";
        private const string ResourceGroupName = "test-rg";
        private const string AppLinkName = "test-applink";
        private const string AppLinkMemberName = "test-member";
        private const string ExpectedApiVersion = "2026-11-01";
        private const string ControlPlaneFqdnValue = "cp-test.eastus.applink.azure.com";
        private const string MetricsEndpointString = "https://metrics.eastus.applink.azure.com/prometheus";

        private static readonly ResourceIdentifier ClusterResourceId = new ResourceIdentifier(
            $"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.ContainerService/managedClusters/test-aks");

        private static readonly ResourceIdentifier SubnetResourceId = new ResourceIdentifier(
            $"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.Network/virtualNetworks/test-vnet/subnets/delegated");

        private static ArmClient CreateMockArmClient(MockTransport transport)
        {
            var options = new ArmClientOptions
            {
                Transport = transport
            };
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }

        private static MockResponse CreateJsonResponse(int status, string json)
        {
            var response = new MockResponse(status);
            response.AddHeader("Content-Type", "application/json");
            response.SetContent(json);
            return response;
        }

        private static string CreateAppLinkJson(string name = AppLinkName, string provisioningState = "Succeeded")
        {
            ResourceIdentifier id = AppLinkResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, name);
            return $$"""
                {
                  "id": "{{id}}",
                  "name": "{{name}}",
                  "type": "Microsoft.AppLink/appLinks",
                  "location": "eastus",
                  "tags": {
                    "env": "test"
                  },
                  "identity": {
                    "type": "SystemAssigned"
                  },
                  "properties": {
                    "provisioningState": "{{provisioningState}}"
                  }
                }
                """;
        }

        private static string CreateAppLinkMemberJson(
            string memberName = AppLinkMemberName,
            string network = "mesh-net",
            string controlPlaneFqdn = ControlPlaneFqdnValue,
            string metricsEndpoint = MetricsEndpointString,
            string visibility = "Internal")
        {
            ResourceIdentifier id = AppLinkMemberResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, AppLinkName, memberName);
            string metricsJson = metricsEndpoint is null ? "null" : $"\"{metricsEndpoint}\"";
            return $$"""
                {
                  "id": "{{id}}",
                  "name": "{{memberName}}",
                  "type": "Microsoft.AppLink/appLinks/appLinkMembers",
                  "location": "eastus",
                  "tags": {
                    "tier": "mesh"
                  },
                  "properties": {
                    "clusterType": "AKS",
                    "metadata": {
                      "resourceId": "{{ClusterResourceId}}"
                    },
                    "upgradeProfile": {
                      "mode": "FullyManaged",
                      "fullyManagedUpgradeProfile": {
                        "releaseChannel": "Stable"
                      }
                    },
                    "observabilityProfile": {
                      "metrics": {
                        "metricsEndpoint": {{metricsJson}}
                      }
                    },
                    "connectivityProfile": {
                      "eastWestGateway": {
                        "visibility": "{{visibility}}"
                      },
                      "privateConnect": {
                        "subnetResourceId": "{{SubnetResourceId}}"
                      },
                      "network": "{{network}}",
                      "controlPlaneFqdn": "{{controlPlaneFqdn}}"
                    },
                    "provisioningState": "Succeeded"
                  }
                }
                """;
        }

        private static string ReadRequestBody(MockRequest request)
        {
            using var stream = new MemoryStream();
            request.Content.WriteTo(stream, default);
            stream.Position = 0;
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }

        [Test]
        public async Task AppLink_GetCreateListDelete_UsesExpectedRoutesAndApiVersion()
        {
            string listJson = $$"""{ "value": [ {{CreateAppLinkJson()}} ] }""";
            var transport = new MockTransport(
                CreateJsonResponse(200, CreateAppLinkJson()),
                CreateJsonResponse(200, CreateAppLinkJson()),
                CreateJsonResponse(200, listJson),
                new MockResponse(204));

            ArmClient client = CreateMockArmClient(transport);
            ResourceIdentifier rgId = ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName);
            ResourceGroupResource rg = client.GetResourceGroupResource(rgId);

            // GET AppLink
            Response<AppLinkResource> getResponse = await rg.GetAppLinkAsync(AppLinkName);
            Assert.That(getResponse.Value.Data.Name, Is.EqualTo(AppLinkName));
            Assert.That(getResponse.Value.Data.Location, Is.EqualTo(AzureLocation.EastUS));
            Assert.That(getResponse.Value.Data.AppLinkProvisioningState, Is.EqualTo(AppLinkProvisioningState.Succeeded));
            Assert.That(getResponse.Value.Data.Identity.ManagedServiceIdentityType, Is.EqualTo(ManagedServiceIdentityType.SystemAssigned));
            Assert.That(getResponse.Value.Data.Tags["env"], Is.EqualTo("test"));

            // PUT CreateOrUpdate AppLink
            var createData = new AppLinkData(AzureLocation.EastUS)
            {
                Identity = new ManagedServiceIdentity(ManagedServiceIdentityType.SystemAssigned)
            };
            createData.Tags.Add("env", "test");
            ArmOperation<AppLinkResource> createOp = await rg.GetAppLinks().CreateOrUpdateAsync(WaitUntil.Completed, AppLinkName, createData);
            Assert.That(createOp.HasValue, Is.True);
            Assert.That(createOp.Value.Data.Name, Is.EqualTo(AppLinkName));

            // GET List AppLinks
            var listed = new List<AppLinkResource>();
            await foreach (AppLinkResource item in rg.GetAppLinks().GetAllAsync())
            {
                listed.Add(item);
            }
            Assert.That(listed.Count, Is.EqualTo(1));
            Assert.That(listed[0].Data.Name, Is.EqualTo(AppLinkName));

            // DELETE AppLink
            await getResponse.Value.DeleteAsync(WaitUntil.Completed);

            Assert.That(transport.Requests.Count, Is.EqualTo(4));
            Assert.That(transport.Requests[0].Method, Is.EqualTo(RequestMethod.Get));
            Assert.That(transport.Requests[0].Uri.Path, Is.EqualTo($"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.AppLink/appLinks/{AppLinkName}"));
            Assert.That(transport.Requests[0].Uri.Query, Does.Contain($"api-version={ExpectedApiVersion}"));

            Assert.That(transport.Requests[1].Method, Is.EqualTo(RequestMethod.Put));
            Assert.That(transport.Requests[1].Uri.Query, Does.Contain($"api-version={ExpectedApiVersion}"));
            Assert.That(ReadRequestBody(transport.Requests[1]), Does.Contain("\"location\":\"eastus\""));

            Assert.That(transport.Requests[2].Method, Is.EqualTo(RequestMethod.Get));
            Assert.That(transport.Requests[2].Uri.Path, Is.EqualTo($"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.AppLink/appLinks"));
            Assert.That(transport.Requests[2].Uri.Query, Does.Contain($"api-version={ExpectedApiVersion}"));

            Assert.That(transport.Requests[3].Method, Is.EqualTo(RequestMethod.Delete));
            Assert.That(transport.Requests[3].Uri.Query, Does.Contain($"api-version={ExpectedApiVersion}"));
        }

        [Test]
        public async Task AppLinkMember_GetListUpdate_DeserializesControlPlaneFqdnAndMetricsUri()
        {
            string listJson = $$"""{ "value": [ {{CreateAppLinkMemberJson()}} ] }""";
            string updatedJson = CreateAppLinkMemberJson(network: "updated-net", visibility: "External");

            var transport = new MockTransport(
                CreateJsonResponse(200, CreateAppLinkMemberJson()),
                CreateJsonResponse(200, listJson),
                CreateJsonResponse(200, updatedJson));

            ArmClient client = CreateMockArmClient(transport);
            ResourceIdentifier appLinkId = AppLinkResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, AppLinkName);
            AppLinkResource appLink = client.GetAppLinkResource(appLinkId);

            // GET AppLinkMember
            Response<AppLinkMemberResource> getResponse = await appLink.GetAppLinkMemberAsync(AppLinkMemberName);
            AppLinkMemberProperties props = getResponse.Value.Data.Properties;
            Assert.That(props.ClusterType, Is.EqualTo(AppLinkClusterType.Aks));
            Assert.That(props.MetadataResourceId, Is.EqualTo(ClusterResourceId));
            Assert.That(props.ProvisioningState, Is.EqualTo(AppLinkProvisioningState.Succeeded));
            Assert.That(props.ObservabilityMetricsEndpoint, Is.EqualTo(new Uri(MetricsEndpointString)));
            Assert.That(props.ConnectivityProfile.ControlPlaneFqdn, Is.EqualTo(ControlPlaneFqdnValue));
            Assert.That(props.ConnectivityProfile.Network, Is.EqualTo("mesh-net"));
            Assert.That(props.ConnectivityProfile.EastWestGatewayVisibility, Is.EqualTo(AppLinkEastWestGatewayVisibility.Internal));
            Assert.That(props.ConnectivityProfile.PrivateConnectSubnetResourceId, Is.EqualTo(SubnetResourceId));

            // GET List AppLinkMembers
            var members = new List<AppLinkMemberResource>();
            await foreach (AppLinkMemberResource member in appLink.GetAppLinkMembers().GetAllAsync())
            {
                members.Add(member);
            }
            Assert.That(members.Count, Is.EqualTo(1));
            Assert.That(members[0].Data.Properties.ObservabilityMetricsEndpoint, Is.EqualTo(new Uri(MetricsEndpointString)));

            // PATCH Update AppLinkMember
            var patch = new AppLinkMemberPatch
            {
                Properties = new AppLinkMemberUpdateProperties
                {
                    ConnectivityProfile = new AppLinkConnectivityProfilePatch
                    {
                        Network = "updated-net",
                        EastWestGatewayVisibility = AppLinkEastWestGatewayVisibility.External
                    }
                }
            };
            ArmOperation<AppLinkMemberResource> updateOp = await getResponse.Value.UpdateAsync(WaitUntil.Completed, patch);
            Assert.That(updateOp.HasValue, Is.True);
            Assert.That(updateOp.Value.Data.Properties.ConnectivityProfile.Network, Is.EqualTo("updated-net"));
            Assert.That(updateOp.Value.Data.Properties.ConnectivityProfile.EastWestGatewayVisibility, Is.EqualTo(AppLinkEastWestGatewayVisibility.External));

            Assert.That(transport.Requests.Count, Is.EqualTo(3));
            Assert.That(transport.Requests[0].Uri.Path, Is.EqualTo($"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.AppLink/appLinks/{AppLinkName}/appLinkMembers/{AppLinkMemberName}"));
            Assert.That(transport.Requests[0].Uri.Query, Does.Contain($"api-version={ExpectedApiVersion}"));

            Assert.That(transport.Requests[2].Method, Is.EqualTo(RequestMethod.Patch));
            Assert.That(transport.Requests[2].Uri.Query, Does.Contain($"api-version={ExpectedApiVersion}"));
            string patchBody = ReadRequestBody(transport.Requests[2]);
            Assert.That(patchBody, Does.Contain("\"network\":\"updated-net\""));
            Assert.That(patchBody, Does.Contain("\"visibility\":\"External\""));
        }

        [Test]
        public void ModelFactory_PopulatesAppLinkAndMemberProperties()
        {
            var metricsUri = new Uri(MetricsEndpointString);
            ResourceIdentifier appLinkId = AppLinkResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, AppLinkName);
            ResourceIdentifier memberId = AppLinkMemberResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, AppLinkName, AppLinkMemberName);

            AppLinkData appLinkData = ArmAppNetworkModelFactory.AppLinkData(
                id: appLinkId,
                name: AppLinkName,
                resourceType: AppLinkResource.ResourceType,
                location: AzureLocation.EastUS,
                appLinkProvisioningState: AppLinkProvisioningState.Succeeded);

            Assert.That(appLinkData.Id, Is.EqualTo(appLinkId));
            Assert.That(appLinkData.AppLinkProvisioningState, Is.EqualTo(AppLinkProvisioningState.Succeeded));

            AppLinkConnectivityProfile connectivity = ArmAppNetworkModelFactory.AppLinkConnectivityProfile(
                eastWestGatewayVisibility: AppLinkEastWestGatewayVisibility.Internal,
                privateConnectSubnetResourceId: SubnetResourceId,
                network: "mesh-net",
                controlPlaneFqdn: ControlPlaneFqdnValue);

            Assert.That(connectivity.EastWestGatewayVisibility, Is.EqualTo(AppLinkEastWestGatewayVisibility.Internal));
            Assert.That(connectivity.PrivateConnectSubnetResourceId, Is.EqualTo(SubnetResourceId));
            Assert.That(connectivity.Network, Is.EqualTo("mesh-net"));
            Assert.That(connectivity.ControlPlaneFqdn, Is.EqualTo(ControlPlaneFqdnValue));

            AppLinkMemberProperties memberProps = ArmAppNetworkModelFactory.AppLinkMemberProperties(
                clusterType: AppLinkClusterType.Aks,
                metadataResourceId: ClusterResourceId,
                upgradeProfile: ArmAppNetworkModelFactory.AppLinkUpgradeProfile(
                    mode: AppLinkUpgradeMode.FullyManaged,
                    fullyManagedUpgradeReleaseChannel: AppLinkUpgradeReleaseChannel.Stable),
                observabilityMetricsEndpoint: metricsUri,
                connectivityProfile: connectivity,
                provisioningState: AppLinkProvisioningState.Succeeded);

            AppLinkMemberData memberData = ArmAppNetworkModelFactory.AppLinkMemberData(
                id: memberId,
                name: AppLinkMemberName,
                resourceType: AppLinkMemberResource.ResourceType,
                location: AzureLocation.EastUS,
                properties: memberProps);

            Assert.That(memberData.Id, Is.EqualTo(memberId));
            Assert.That(memberData.Properties.ObservabilityMetricsEndpoint, Is.EqualTo(metricsUri));
            Assert.That(memberData.Properties.ConnectivityProfile.ControlPlaneFqdn, Is.EqualTo(ControlPlaneFqdnValue));
        }

        [Test]
        public void AppLinkMemberData_JsonRoundTrip_PreservesControlPlaneFqdnAndMetricsEndpointUri()
        {
            var metricsUri = new Uri(MetricsEndpointString);
            AppLinkConnectivityProfile connectivity = ArmAppNetworkModelFactory.AppLinkConnectivityProfile(
                eastWestGatewayVisibility: AppLinkEastWestGatewayVisibility.Internal,
                privateConnectSubnetResourceId: SubnetResourceId,
                network: "mesh-net",
                controlPlaneFqdn: ControlPlaneFqdnValue);

            AppLinkMemberProperties memberProps = ArmAppNetworkModelFactory.AppLinkMemberProperties(
                clusterType: AppLinkClusterType.Aks,
                metadataResourceId: ClusterResourceId,
                observabilityMetricsEndpoint: metricsUri,
                connectivityProfile: connectivity,
                provisioningState: AppLinkProvisioningState.Succeeded);

            AppLinkMemberData original = ArmAppNetworkModelFactory.AppLinkMemberData(
                id: AppLinkMemberResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, AppLinkName, AppLinkMemberName),
                name: AppLinkMemberName,
                resourceType: AppLinkMemberResource.ResourceType,
                location: AzureLocation.EastUS,
                properties: memberProps);

            // "J" format preserves read-only properties and serializes metricsEndpoint as a JSON string.
            BinaryData jsonPayload = ModelReaderWriter.Write(original, ModelReaderWriterOptions.Json, AzureResourceManagerAppNetworkContext.Default);
            using (JsonDocument doc = JsonDocument.Parse(jsonPayload))
            {
                JsonElement propsElement = doc.RootElement.GetProperty("properties");
                JsonElement metricsElement = propsElement.GetProperty("observabilityProfile").GetProperty("metrics").GetProperty("metricsEndpoint");
                Assert.That(metricsElement.ValueKind, Is.EqualTo(JsonValueKind.String));
                Assert.That(metricsElement.GetString(), Is.EqualTo(MetricsEndpointString));

                JsonElement fqdnElement = propsElement.GetProperty("connectivityProfile").GetProperty("controlPlaneFqdn");
                Assert.That(fqdnElement.GetString(), Is.EqualTo(ControlPlaneFqdnValue));
            }

            AppLinkMemberData roundTripped = ModelReaderWriter.Read<AppLinkMemberData>(jsonPayload, ModelReaderWriterOptions.Json, AzureResourceManagerAppNetworkContext.Default);
            Assert.That(roundTripped.Properties.ObservabilityMetricsEndpoint, Is.EqualTo(metricsUri));
            Assert.That(roundTripped.Properties.ConnectivityProfile.ControlPlaneFqdn, Is.EqualTo(ControlPlaneFqdnValue));
            Assert.That(roundTripped.Properties.ConnectivityProfile.Network, Is.EqualTo("mesh-net"));

            // "W" wire format omits read-only metricsEndpoint and controlPlaneFqdn.
            BinaryData wirePayload = ModelReaderWriter.Write(original, new ModelReaderWriterOptions("W"), AzureResourceManagerAppNetworkContext.Default);
            using (JsonDocument wireDoc = JsonDocument.Parse(wirePayload))
            {
                JsonElement propsElement = wireDoc.RootElement.GetProperty("properties");
                Assert.That(propsElement.GetProperty("connectivityProfile").TryGetProperty("controlPlaneFqdn", out _), Is.False);
                Assert.That(propsElement.GetProperty("connectivityProfile").GetProperty("network").GetString(), Is.EqualTo("mesh-net"));
                if (propsElement.TryGetProperty("observabilityProfile", out JsonElement obs) && obs.TryGetProperty("metrics", out JsonElement metrics))
                {
                    Assert.That(metrics.TryGetProperty("metricsEndpoint", out _), Is.False);
                }
            }
        }

        [TestCase(null)]
        [TestCase("")]
        public void AppLinkMemberData_DeserializeNullOrEmptyMetricsEndpoint_ReturnsNullUri(string metricsEndpoint)
        {
            string json = CreateAppLinkMemberJson(metricsEndpoint: metricsEndpoint);
            AppLinkMemberData deserialized = ModelReaderWriter.Read<AppLinkMemberData>(
                BinaryData.FromString(json),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerAppNetworkContext.Default);

            Assert.That(deserialized.Properties.ObservabilityMetricsEndpoint, Is.Null);
            Assert.That(deserialized.Properties.ConnectivityProfile.ControlPlaneFqdn, Is.EqualTo(ControlPlaneFqdnValue));
        }
    }
}
