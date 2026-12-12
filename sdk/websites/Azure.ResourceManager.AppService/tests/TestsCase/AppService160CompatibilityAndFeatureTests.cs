// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Linq;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.AppService.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.AppService.Tests.TestsCase
{
    public class AppService160CompatibilityAndFeatureTests
    {
        [Test]
        public void CustomHostnameAnalysisResult_ModelFactory_AcceptsResponseError()
        {
            var responseError = new ResponseError("DnsError", "TXT record missing");
            CustomHostnameAnalysisResult hostAnalysis = ArmAppServiceModelFactory.CustomHostnameAnalysisResult(
                name: "analysis",
                isHostnameAlreadyVerified: false,
                customDomainVerificationFailureInfo: responseError);
            Assert.AreEqual("analysis", hostAnalysis.Name);
            Assert.AreEqual(false, hostAnalysis.IsHostnameAlreadyVerified);
            Assert.AreEqual("DnsError", hostAnalysis.CustomDomainVerificationFailureInfo?.Code);
        }

        [Test]
        public void GaRestoredProperties_ApplicationStackNameAndSiteExtensionProvisioningState_RoundTrip()
        {
            var stack = new ApplicationStack
            {
                Name = "dotnet",
                Display = ".NET"
            };
            BinaryData stackJson = ModelReaderWriter.Write(stack, ModelReaderWriterOptions.Json, AzureResourceManagerAppServiceContext.Default);
            ApplicationStack roundTrippedStack = ModelReaderWriter.Read<ApplicationStack>(stackJson, ModelReaderWriterOptions.Json, AzureResourceManagerAppServiceContext.Default);
            Assert.AreEqual("dotnet", roundTrippedStack.Name);
            Assert.AreEqual(".NET", roundTrippedStack.Display);

            var stackResource = new ApplicationStackResource
            {
                StackName = "dotnet",
                Display = ".NET"
            };
            Assert.AreEqual("dotnet", stackResource.StackName);
            Assert.AreEqual(".NET", stackResource.Display);

            var ext = new SiteExtensionInfoData
            {
                ProvisioningState = "Succeeded",
                Title = "SampleExt"
            };
            Assert.AreEqual("Succeeded", ext.ProvisioningState);
            Assert.AreEqual("SampleExt", ext.Title);
        }

        [Test]
        public void ModelFactory_ApplicationStackResourceAndSiteExtensionInfoData_PreserveGaBehavior()
        {
            ApplicationStackResource stackOnlyName = ArmAppServiceModelFactory.ApplicationStackResource(stackName: "dotnet");
            Assert.AreEqual("dotnet", stackOnlyName.StackName);
            Assert.IsNull(stackOnlyName.Display);

            ApplicationStackResource stackWithDisplay = ArmAppServiceModelFactory.ApplicationStackResource(
                name: "stack-res",
                stackName: "node",
                display: "Node.js",
                kind: "linux");
            Assert.AreEqual("stack-res", stackWithDisplay.Name);
            Assert.AreEqual("node", stackWithDisplay.StackName);
            Assert.AreEqual("Node.js", stackWithDisplay.Display);
            Assert.AreEqual("linux", stackWithDisplay.Kind);

            SiteExtensionInfoData extOptional = ArmAppServiceModelFactory.SiteExtensionInfoData(
                name: "x",
                title: "y",
                provisioningState: "Succeeded",
                kind: "siteextension");
            Assert.AreEqual("x", extOptional.Name);
            Assert.AreEqual("y", extOptional.Title);
            Assert.AreEqual("Succeeded", extOptional.ProvisioningState);
            Assert.AreEqual("siteextension", extOptional.Kind);

            SiteExtensionInfoData extPositional = ArmAppServiceModelFactory.SiteExtensionInfoData(
                null,
                "pos",
                default,
                null,
                "ext-1",
                "PositionalExt",
                SiteExtensionType.Gallery,
                null,
                null,
                "1.0.0",
                null,
                null,
                null,
                null,
                null,
                new[] { "Microsoft" },
                null,
                null,
                5,
                true,
                null,
                null,
                "Succeeded",
                "ok",
                "k1");
            Assert.AreEqual("pos", extPositional.Name);
            Assert.AreEqual("ext-1", extPositional.ExtensionId);
            Assert.AreEqual("PositionalExt", extPositional.Title);
            Assert.AreEqual("Succeeded", extPositional.ProvisioningState);
            Assert.AreEqual("k1", extPositional.Kind);
            Assert.AreEqual("Microsoft", extPositional.Authors.Single());

            SiteExtensionInfoData extLegacyKindFirst = ArmAppServiceModelFactory.SiteExtensionInfoData(
                null,
                "legacy",
                default,
                null,
                "k2",
                "ext-2",
                "LegacyExt",
                SiteExtensionType.WebRoot,
                null,
                null,
                "2.0.0",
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
                null,
                "Accepted",
                "legacy-comment");
            Assert.AreEqual("legacy", extLegacyKindFirst.Name);
            Assert.AreEqual("k2", extLegacyKindFirst.Kind);
            Assert.AreEqual("ext-2", extLegacyKindFirst.ExtensionId);
            Assert.AreEqual("Accepted", extLegacyKindFirst.ProvisioningState);
        }

        [Test]
        public void New160Models_AIGatewayAndAIIntegration_SerializeAndDeserialize()
        {
            var gatewayData = ArmAppServiceModelFactory.AIGatewayData(
                name: "my-ai-gw",
                location: AzureLocation.EastUS,
                aiGatewayId: "gw-123");
            Assert.AreEqual("my-ai-gw", gatewayData.Name);
            Assert.AreEqual("gw-123", gatewayData.AIGatewayId);

            var gatewayPatch = new AIGatewayPatch();
            gatewayPatch.Tags["env"] = "prod";
            BinaryData patchJson = ModelReaderWriter.Write(gatewayPatch, ModelReaderWriterOptions.Json, AzureResourceManagerAppServiceContext.Default);
            AIGatewayPatch roundTrippedPatch = ModelReaderWriter.Read<AIGatewayPatch>(patchJson, ModelReaderWriterOptions.Json, AzureResourceManagerAppServiceContext.Default);
            Assert.AreEqual("prod", roundTrippedPatch.Tags["env"]);

            var mcpServer = new McpServerConfig
            {
                Name = "docs-mcp",
                Description = "Docs MCP server",
                IsEnabled = true,
                Endpoint = "/mcp"
            };
            mcpServer.ToolList.Add("search");

            var siteAuth = new SiteAuthenticationConfig
            {
                JwksUri = new Uri("https://auth.contoso.com/.well-known/jwks.json"),
                Issuer = "https://auth.contoso.com/",
                Audience = "api://mcp",
                WellKnownOpenIdConfigurationUri = new Uri("https://auth.contoso.com/.well-known/openid-configuration")
            };
            siteAuth.Scopes.Add("mcp.read");

            var aiIntegration = new AIIntegration
            {
                ApiSpecPath = "/home/site/openapi.json",
                SiteAuthentication = siteAuth
            };
            aiIntegration.McpServers.Add(mcpServer);

            var siteData = new WebSiteData(AzureLocation.EastUS)
            {
                AIIntegration = aiIntegration,
                PlatformReleaseChannel = PlatformReleaseChannel.Standard,
                IsSiteScopedCertificatesEnabled = true,
                OutboundVnetRouting = new OutboundVnetRouting
                {
                    IsManagedIdentityTrafficEnabled = true
                },
                SiteConfig = new SiteConfigProperties
                {
                    MinTlsVersion = AppServiceSupportedTlsVersion.Tls1_3
                }
            };

            BinaryData siteJson = ModelReaderWriter.Write(siteData, ModelReaderWriterOptions.Json, AzureResourceManagerAppServiceContext.Default);
            using (JsonDocument doc = JsonDocument.Parse(siteJson))
            {
                JsonElement props = doc.RootElement.GetProperty("properties");
                JsonElement ai = props.GetProperty("aiIntegration");
                Assert.AreEqual("/home/site/openapi.json", ai.GetProperty("apiSpecPath").GetString());
                Assert.IsTrue(ai.GetProperty("mcp").GetProperty("servers")[0].GetProperty("enabled").GetBoolean());
                Assert.AreEqual(
                    "https://auth.contoso.com/.well-known/openid-configuration",
                    ai.GetProperty("siteAuth").GetProperty("wellKnownOpenIdConfiguration").GetString());
                Assert.AreEqual("1.3", props.GetProperty("siteConfig").GetProperty("minTlsVersion").GetString());
            }

            WebSiteData roundTrippedSite = ModelReaderWriter.Read<WebSiteData>(siteJson, ModelReaderWriterOptions.Json, AzureResourceManagerAppServiceContext.Default);
            Assert.AreEqual(PlatformReleaseChannel.Standard, roundTrippedSite.PlatformReleaseChannel);
            Assert.AreEqual(true, roundTrippedSite.IsSiteScopedCertificatesEnabled);
            Assert.AreEqual(true, roundTrippedSite.OutboundVnetRouting.IsManagedIdentityTrafficEnabled);
            Assert.AreEqual(AppServiceSupportedTlsVersion.Tls1_3, roundTrippedSite.SiteConfig.MinTlsVersion);
            Assert.AreEqual(true, roundTrippedSite.AIIntegration.McpServers.Single().IsEnabled);
            Assert.AreEqual(
                new Uri("https://auth.contoso.com/.well-known/openid-configuration"),
                roundTrippedSite.AIIntegration.SiteAuthentication.WellKnownOpenIdConfigurationUri);
        }

        [Test]
        public void New160Models_NspResourceIdentifiersAndCsmDeploymentStatusErrors_Deserialize()
        {
            string nspJson = @"{
                ""id"": ""/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Web/sites/app1/networkSecurityPerimeterConfigurations/cfg1"",
                ""name"": ""cfg1"",
                ""type"": ""Microsoft.Web/sites/networkSecurityPerimeterConfigurations"",
                ""properties"": {
                    ""provisioningState"": ""Succeeded"",
                    ""networkSecurityPerimeter"": {
                        ""id"": ""/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Network/networkSecurityPerimeters/nsp1"",
                        ""perimeterGuid"": ""11111111-1111-1111-1111-111111111111"",
                        ""location"": ""eastus""
                    },
                    ""resourceAssociations"": {
                        ""name"": ""assoc1"",
                        ""accessMode"": ""Learning""
                    },
                    ""provisioningIssues"": [
                        {
                            ""name"": ""issue1"",
                            ""properties"": {
                                ""issueType"": ""MissingPerimeterConfiguration"",
                                ""severity"": ""Warning"",
                                ""suggestedResourceIds"": [
                                    ""/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Network/networkSecurityPerimeters/nsp1""
                                ]
                            }
                        }
                    ],
                    ""profile"": {
                        ""name"": ""defaultProfile"",
                        ""accessRules"": [
                            {
                                ""name"": ""rule1"",
                                ""properties"": {
                                    ""subscriptions"": [
                                        { ""id"": ""/subscriptions/00000000-0000-0000-0000-000000000000"" }
                                    ]
                                }
                            }
                        ]
                    }
                }
            }";

            AppServiceNetworkSecurityPerimeterConfiguration nspConfig = ModelReaderWriter.Read<AppServiceNetworkSecurityPerimeterConfiguration>(
                BinaryData.FromString(nspJson),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerAppServiceContext.Default);

            Assert.AreEqual(
                new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Network/networkSecurityPerimeters/nsp1"),
                nspConfig.Properties.NetworkSecurityPerimeter.Id);
            Assert.AreEqual("assoc1", nspConfig.Properties.ResourceAssociation.Name);
            Assert.AreEqual(
                new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Network/networkSecurityPerimeters/nsp1"),
                nspConfig.Properties.ProvisioningIssues.Single().Properties.SuggestedResourceIds.Single());
            Assert.AreEqual(
                new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000"),
                nspConfig.Properties.Profile.AccessRules.Single().Properties.Subscriptions.Single().Id);

            string deploymentStatusJson = @"{
                ""id"": ""/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Web/sites/app1/deploymentStatus/dep1"",
                ""name"": ""dep1"",
                ""type"": ""Microsoft.Web/sites/deploymentStatus"",
                ""properties"": {
                    ""deploymentId"": ""dep1"",
                    ""errors"": [
                        { ""code"": ""DeployFailed"", ""message"": ""Deployment failed"" }
                    ]
                }
            }";

            CsmDeploymentStatusData deploymentStatus = ModelReaderWriter.Read<CsmDeploymentStatusData>(
                BinaryData.FromString(deploymentStatusJson),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerAppServiceContext.Default);

            Assert.AreEqual("dep1", deploymentStatus.DeploymentId);
            Assert.AreEqual(1, deploymentStatus.Errors.Count);
            Assert.AreEqual("DeployFailed", deploymentStatus.Errors[0].Code);
            Assert.AreEqual("Deployment failed", deploymentStatus.Errors[0].Message);
        }
    }
}
