// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.AppService.SreAgent.Models;
using Azure.ResourceManager.Resources;
using NUnit.Framework;

namespace Azure.ResourceManager.AppService.SreAgent.Tests
{
    public class SreAgentClientTests
    {
        private const string SubscriptionId = "8efdecc5-919e-44eb-b179-915dca89ebf9";
        private const string ResourceGroupName = "examplerg";
        private const string AgentName = "testAgent";
        private const string ConnectorName = "datadog-connector";

        private static ArmClient CreateMockArmClient(MockTransport transport)
        {
            ArmClientOptions options = new ArmClientOptions
            {
                Transport = transport
            };
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }

        private static MockResponse CreateJsonResponse(int status, string json)
        {
            MockResponse response = new MockResponse(status);
            response.SetContent(Encoding.UTF8.GetBytes(json));
            response.AddHeader(new HttpHeader("Content-Type", "application/json"));
            return response;
        }

        [Test]
        public void AssemblyResourceProviderNamespaceIsMicrosoftApp()
        {
            AzureResourceProviderNamespaceAttribute attr = typeof(SreAgentResource).Assembly
                .GetCustomAttribute<AzureResourceProviderNamespaceAttribute>();

            Assert.That(attr, Is.Not.Null);
            Assert.That(attr.ResourceProviderNamespace, Is.EqualTo("Microsoft.App"));
        }

        [Test]
        public void CreateResourceIdentifiersAndClients()
        {
            ResourceIdentifier agentId = SreAgentResource.CreateResourceIdentifier(
                SubscriptionId,
                ResourceGroupName,
                AgentName);
            ResourceIdentifier connectorId = AgentConnectorResource.CreateResourceIdentifier(
                SubscriptionId,
                ResourceGroupName,
                AgentName,
                ConnectorName);

            Assert.That(
                agentId.ToString(),
                Is.EqualTo($"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.App/agents/{AgentName}"));
            Assert.That(
                connectorId.ToString(),
                Is.EqualTo($"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.App/agents/{AgentName}/connectors/{ConnectorName}"));

            ArmClient client = CreateMockArmClient(new MockTransport());
            SreAgentResource agent = client.GetSreAgentResource(agentId);
            AgentConnectorResource connector = client.GetAgentConnectorResource(connectorId);

            Assert.That(agent.Id, Is.EqualTo(agentId));
            Assert.That(connector.Id, Is.EqualTo(connectorId));
        }

        [Test]
        public void ModelSerializationRoundTripPreservesCustomCSharpMappings()
        {
            ResourceIdentifier subnetId = new ResourceIdentifier(
                $"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.Network/virtualNetworks/vnet1/subnets/subnet1");

            AgentProperties properties = new AgentProperties
            {
                VnetSubnetResourceId = subnetId,
                IncidentManagementConfiguration = new AgentIncidentManagementConfiguration
                {
                    Type = "ServiceNow",
                    ConnectionName = "snow-conn",
                    ConnectionUri = new Uri("https://example.service-now.com"),
                    OnBehalfOfUser = "user@contoso.com"
                },
                SandboxConfiguration = new SandboxConfiguration
                {
                    Egress = new SandboxEgressConfiguration
                    {
                        Mode = SandboxEgressMode.AzureVNet,
                        AllowHttpMcpServerNetworkAccess = true,
                        HttpProxy = new SandboxHttpProxyConfiguration
                        {
                            HttpUri = new Uri("http://proxy.internal:8080"),
                            HttpsUri = new Uri("http://proxy.internal:8080")
                        }
                    }
                }
            };
            properties.SandboxConfiguration.Packages.Add(
                new SandboxPackageSpecification("dotnet-trace", SandboxPackageManager.NuGet)
                {
                    Version = "8.0.0"
                });

            BinaryData data = ModelReaderWriter.Write(
                properties,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerAppServiceSreAgentContext.Default);
            string json = data.ToString();

            Assert.That(json, Does.Contain("\"connectionUrl\":\"https://example.service-now.com/\""));
            Assert.That(json, Does.Contain("\"oboUser\":\"user@contoso.com\""));
            Assert.That(json, Does.Contain("\"httpUrl\":\"http://proxy.internal:8080/\""));
            Assert.That(json, Does.Contain("\"httpsUrl\":\"http://proxy.internal:8080/\""));
            Assert.That(json, Does.Contain("\"packageManager\":\"nuget\""));

            AgentProperties roundTripped = ModelReaderWriter.Read<AgentProperties>(
                data,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerAppServiceSreAgentContext.Default);

            Assert.That(roundTripped, Is.Not.Null);
            Assert.That(roundTripped.VnetSubnetResourceId, Is.EqualTo(subnetId));
            Assert.That(roundTripped.IncidentManagementConfiguration.ConnectionUri, Is.EqualTo(new Uri("https://example.service-now.com")));
            Assert.That(roundTripped.IncidentManagementConfiguration.OnBehalfOfUser, Is.EqualTo("user@contoso.com"));
            Assert.That(roundTripped.SandboxConfiguration.Egress.Mode, Is.EqualTo(SandboxEgressMode.AzureVNet));
            Assert.That(roundTripped.SandboxConfiguration.Egress.AllowHttpMcpServerNetworkAccess, Is.EqualTo(true));
            Assert.That(roundTripped.SandboxConfiguration.Egress.HttpProxy.HttpUri, Is.EqualTo(new Uri("http://proxy.internal:8080")));
            Assert.That(roundTripped.SandboxConfiguration.Packages.Count, Is.EqualTo(1));
            Assert.That(roundTripped.SandboxConfiguration.Packages[0].PackageManager, Is.EqualTo(SandboxPackageManager.NuGet));
        }

        [Test]
        public void ModelFactoryConstructsOutputModels()
        {
            SupportedAgentModelProperties modelProps = ArmAppServiceSreAgentModelFactory.SupportedAgentModelProperties(
                providerName: "MicrosoftFoundry",
                providerDisplayName: "Microsoft Foundry",
                modelName: "gpt-5",
                modelDisplayName: "GPT-5",
                multiplier: "1x",
                isDefault: true);
            SupportedAgentModel model = ArmAppServiceSreAgentModelFactory.SupportedAgentModel(
                id: new ResourceIdentifier($"/subscriptions/{SubscriptionId}/providers/Microsoft.App/locations/eastus/supportedAgentModels/gpt-5"),
                name: "gpt-5",
                properties: modelProps);

            Assert.That(model.Properties.IsDefault, Is.True);
            Assert.That(model.Properties.ProviderName, Is.EqualTo("MicrosoftFoundry"));
            Assert.That(model.Properties.ModelName, Is.EqualTo("gpt-5"));

            AgentConnectorPropertiesWithSecrets connectorProps = ArmAppServiceSreAgentModelFactory.AgentConnectorPropertiesWithSecrets(
                endpoint: new Uri("https://api.datadoghq.com"),
                dataSource: "secret-connection-string",
                dataConnectorType: "DataDog");
            AgentConnectorWithSecrets connector = ArmAppServiceSreAgentModelFactory.AgentConnectorWithSecrets(
                name: ConnectorName,
                properties: connectorProps);

            Assert.That(connector.Name, Is.EqualTo(ConnectorName));
            Assert.That(connector.Properties.DataSource, Is.EqualTo("secret-connection-string"));
            Assert.That(connector.Properties.Endpoint, Is.EqualTo(new Uri("https://api.datadoghq.com")));
        }

        [Test]
        public async Task GetSreAgentDeserializesAgentEndpointUri()
        {
            string agentJson =
                "{" +
                "\"id\":\"/subscriptions/8efdecc5-919e-44eb-b179-915dca89ebf9/resourceGroups/examplerg/providers/Microsoft.App/agents/testAgent\"," +
                "\"name\":\"testAgent\"," +
                "\"type\":\"Microsoft.App/agents\"," +
                "\"location\":\"eastus\"," +
                "\"properties\":{" +
                "\"provisioningState\":\"Succeeded\"," +
                "\"agentEndpoint\":\"https://testagent.eastus.sreagent.azure.com\"," +
                "\"outboundIpAddresses\":[\"20.1.2.3\"]," +
                "\"powerState\":\"Running\"" +
                "}" +
                "}";

            MockTransport transport = new MockTransport(request =>
            {
                Assert.That(request.Method, Is.EqualTo(RequestMethod.Get));
                Assert.That(request.Uri.Path, Does.Contain("/providers/Microsoft.App/agents/testAgent"));
                Assert.That(request.Uri.Query, Does.Contain("api-version=2026-07-01"));
                return CreateJsonResponse(200, agentJson);
            });

            ArmClient client = CreateMockArmClient(transport);
            ResourceIdentifier rgId = ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName);
            Response<SreAgentResource> response = await client.GetResourceGroupResource(rgId)
                .GetSreAgentAsync(AgentName);

            Assert.That(response.Value.Data.Properties.AgentEndpoint, Is.EqualTo(new Uri("https://testagent.eastus.sreagent.azure.com")));
            Assert.That(response.Value.Data.Properties.ProvisioningState, Is.EqualTo(AgentProvisioningState.Succeeded));
            Assert.That(response.Value.Data.Properties.PowerState, Is.EqualTo(AgentPowerState.Running));
            Assert.That(response.Value.Data.Properties.OutboundIPAddresses, Is.EqualTo(new[] { "20.1.2.3" }));
        }

        [Test]
        public async Task GetSreAgentSupportedModelsFollowsNextLink()
        {
            string page1Json =
                "{" +
                "\"value\":[{" +
                "\"id\":\"/subscriptions/8efdecc5-919e-44eb-b179-915dca89ebf9/providers/Microsoft.App/locations/eastus/supportedAgentModels/m1\"," +
                "\"name\":\"m1\"," +
                "\"type\":\"Microsoft.App/locations/supportedAgentModels\"," +
                "\"properties\":{\"providerName\":\"MicrosoftFoundry\",\"modelName\":\"gpt-5\",\"default\":true}" +
                "}]," +
                "\"nextLink\":\"https://management.azure.com/subscriptions/8efdecc5-919e-44eb-b179-915dca89ebf9/providers/Microsoft.App/locations/eastus/supportedAgentModels?api-version=2026-07-01&skipToken=page2\"" +
                "}";
            string page2Json =
                "{" +
                "\"value\":[{" +
                "\"id\":\"/subscriptions/8efdecc5-919e-44eb-b179-915dca89ebf9/providers/Microsoft.App/locations/eastus/supportedAgentModels/m2\"," +
                "\"name\":\"m2\"," +
                "\"type\":\"Microsoft.App/locations/supportedAgentModels\"," +
                "\"properties\":{\"providerName\":\"Anthropic\",\"modelName\":\"claude-sonnet-4-5\",\"default\":false}" +
                "}]" +
                "}";

            int callCount = 0;
            MockTransport transport = new MockTransport(request =>
            {
                callCount++;
                Assert.That(request.Method, Is.EqualTo(RequestMethod.Get));
                if (callCount == 1)
                {
                    Assert.That(request.Uri.Path, Does.Contain("/providers/Microsoft.App/locations/eastus/supportedAgentModels"));
                    return CreateJsonResponse(200, page1Json);
                }

                Assert.That(request.Uri.Query, Does.Contain("skipToken=page2"));
                return CreateJsonResponse(200, page2Json);
            });

            ArmClient client = CreateMockArmClient(transport);
            SubscriptionResource subscription = client.GetSubscriptionResource(
                SubscriptionResource.CreateResourceIdentifier(SubscriptionId));

            List<SupportedAgentModel> models = new List<SupportedAgentModel>();
            await foreach (SupportedAgentModel item in subscription.GetSreAgentSupportedModelsAsync(AzureLocation.EastUS))
            {
                models.Add(item);
            }

            Assert.That(callCount, Is.EqualTo(2));
            Assert.That(models.Count, Is.EqualTo(2));
            Assert.That(models[0].Properties.IsDefault, Is.True);
            Assert.That(models[0].Properties.ModelName, Is.EqualTo("gpt-5"));
            Assert.That(models[1].Properties.IsDefault, Is.False);
            Assert.That(models[1].Properties.ModelName, Is.EqualTo("claude-sonnet-4-5"));
        }

        [Test]
        public async Task GetAgentConnectorsWithSecretsAndGetSecretsUseExpectedPostActions()
        {
            string listSecretsJson =
                "{" +
                "\"value\":[{" +
                "\"id\":\"/subscriptions/8efdecc5-919e-44eb-b179-915dca89ebf9/resourceGroups/examplerg/providers/Microsoft.App/agents/testAgent/connectors/datadog-connector\"," +
                "\"name\":\"datadog-connector\"," +
                "\"type\":\"Microsoft.App/agents/connectors\"," +
                "\"properties\":{\"dataConnectorType\":\"DataDog\",\"endpoint\":\"https://api.datadoghq.com\",\"dataSource\":\"dd-secret\"}" +
                "}]" +
                "}";
            string singleSecretJson =
                "{" +
                "\"id\":\"/subscriptions/8efdecc5-919e-44eb-b179-915dca89ebf9/resourceGroups/examplerg/providers/Microsoft.App/agents/testAgent/connectors/datadog-connector\"," +
                "\"name\":\"datadog-connector\"," +
                "\"type\":\"Microsoft.App/agents/connectors\"," +
                "\"properties\":{\"dataConnectorType\":\"DataDog\",\"endpoint\":\"https://api.datadoghq.com\",\"dataSource\":\"dd-secret\"}" +
                "}";

            MockTransport transport = new MockTransport(request =>
            {
                Assert.That(request.Method, Is.EqualTo(RequestMethod.Post));
                if (request.Uri.Path.EndsWith("/listConnectorsWithSecrets", StringComparison.Ordinal))
                {
                    return CreateJsonResponse(200, listSecretsJson);
                }

                if (request.Uri.Path.EndsWith("/listSecrets", StringComparison.Ordinal))
                {
                    return CreateJsonResponse(200, singleSecretJson);
                }

                Assert.Fail($"Unexpected request path: {request.Uri.Path}");
                return CreateJsonResponse(404, "{}");
            });

            ArmClient client = CreateMockArmClient(transport);
            SreAgentResource agent = client.GetSreAgentResource(
                SreAgentResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, AgentName));

            List<AgentConnectorWithSecrets> items = new List<AgentConnectorWithSecrets>();
            await foreach (AgentConnectorWithSecrets connector in agent.GetAgentConnectorsWithSecretsAsync())
            {
                items.Add(connector);
            }

            Assert.That(items.Count, Is.EqualTo(1));
            Assert.That(items[0].Name, Is.EqualTo("datadog-connector"));
            Assert.That(items[0].Properties.DataSource, Is.EqualTo("dd-secret"));
            Assert.That(items[0].Properties.Endpoint, Is.EqualTo(new Uri("https://api.datadoghq.com")));

            AgentConnectorResource connectorResource = client.GetAgentConnectorResource(
                AgentConnectorResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, AgentName, ConnectorName));
            Response<AgentConnectorWithSecrets> singleResponse = await connectorResource.GetSecretsAsync();

            Assert.That(singleResponse.Value.Name, Is.EqualTo("datadog-connector"));
            Assert.That(singleResponse.Value.Properties.DataSource, Is.EqualTo("dd-secret"));
        }
    }
}
