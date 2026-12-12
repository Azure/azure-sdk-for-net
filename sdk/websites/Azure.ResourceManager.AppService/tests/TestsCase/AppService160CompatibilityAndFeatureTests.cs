// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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

        [Test]
        public void ModelFactory_RestoredGa150NamedArgOverloads_CompileAndPreserveProperties()
        {
            DateTimeOffset expiresAt = new DateTimeOffset(2026, 12, 31, 0, 0, 0, TimeSpan.Zero);
            byte[] pfxBytes = new byte[] { 1, 2, 3 };
            byte[] cerBytes = new byte[] { 4, 5, 6 };
            byte[] pubBytes = new byte[] { 7, 8, 9 };
            Uri apiUri = new Uri("https://contoso.example/swagger.json");
            Uri vpnUri = new Uri("https://contoso.example/vpn.zip");
            Uri certUri = new Uri("https://contoso.vault.azure.net/secrets/cert");
            Uri metricUri = new Uri("https://contoso.example/metrics");

            // Group A: 9 kind-first overloads restored with GA 1.5.0 defaults
            AppServiceVirtualNetworkGatewayData vnetGw = ArmAppServiceModelFactory.AppServiceVirtualNetworkGatewayData(
                name: "gw1",
                vnetName: "vnet1",
                vpnPackageUri: vpnUri,
                kind: "vnetgw");
            Assert.AreEqual("gw1", vnetGw.Name);
            Assert.AreEqual("vnet1", vnetGw.VnetName);
            Assert.AreEqual(vpnUri, vnetGw.VpnPackageUri);
            Assert.AreEqual("vnetgw", vnetGw.Kind);

            ContinuousWebJobData webJob = ArmAppServiceModelFactory.ContinuousWebJobData(
                name: "job1",
                status: ContinuousWebJobStatus.Running,
                detailedStatus: "healthy",
                kind: "webjob");
            Assert.AreEqual("job1", webJob.Name);
            Assert.AreEqual(ContinuousWebJobStatus.Running, webJob.Status);
            Assert.AreEqual("healthy", webJob.DetailedStatus);
            Assert.AreEqual("webjob", webJob.Kind);

            CsmPublishingCredentialsPoliciesEntityData pubCred = ArmAppServiceModelFactory.CsmPublishingCredentialsPoliciesEntityData(
                name: "ftp",
                allow: true,
                kind: "cred");
            Assert.AreEqual("ftp", pubCred.Name);
            Assert.AreEqual(true, pubCred.Allow);
            Assert.AreEqual("cred", pubCred.Kind);

            AppServiceDetectorData detector = ArmAppServiceModelFactory.AppServiceDetectorData(
                name: "det1",
                kind: "detector");
            Assert.AreEqual("det1", detector.Name);
            Assert.AreEqual("detector", detector.Kind);

            AppServiceSourceControlData sourceControl = ArmAppServiceModelFactory.AppServiceSourceControlData(
                name: "github",
                expireOn: expiresAt,
                kind: "sc");
            Assert.AreEqual("github", sourceControl.Name);
            Assert.AreEqual(expiresAt, sourceControl.ExpireOn);
            Assert.AreEqual("sc", sourceControl.Kind);

            AseV3NetworkingConfigurationData aseNet = ArmAppServiceModelFactory.AseV3NetworkingConfigurationData(
                name: "ase-net",
                windowsOutboundIPAddresses: new[] { IPAddress.Loopback },
                isFtpEnabled: true,
                kind: "ase");
            Assert.AreEqual("ase-net", aseNet.Name);
            Assert.AreEqual(IPAddress.Loopback, aseNet.WindowsOutboundIPAddresses.Single());
            Assert.AreEqual(true, aseNet.IsFtpEnabled);
            Assert.AreEqual("ase", aseNet.Kind);

            SiteContainerData container = ArmAppServiceModelFactory.SiteContainerData(
                name: "main",
                image: "mcr.microsoft.com/appsvc/app:1",
                targetPort: "8080",
                isMain: true,
                inheritAppSettingsAndConnectionStrings: true,
                kind: "container");
            Assert.AreEqual("main", container.Name);
            Assert.AreEqual("mcr.microsoft.com/appsvc/app:1", container.Image);
            Assert.AreEqual("8080", container.TargetPort);
            Assert.AreEqual(true, container.IsMain);
            Assert.AreEqual(true, container.InheritAppSettingsAndConnectionStrings);
            Assert.AreEqual("container", container.Kind);

            CustomDnsSuffixConfigurationData dnsSuffix = ArmAppServiceModelFactory.CustomDnsSuffixConfigurationData(
                name: "dns1",
                dnsSuffix: "apps.contoso.com",
                certificateUri: certUri,
                kind: "dns");
            Assert.AreEqual("dns1", dnsSuffix.Name);
            Assert.AreEqual("apps.contoso.com", dnsSuffix.DnsSuffix);
            Assert.AreEqual(certUri, dnsSuffix.CertificateUri);
            Assert.AreEqual("dns", dnsSuffix.Kind);

            AppServiceEnvironmentData ase = ArmAppServiceModelFactory.AppServiceEnvironmentData(
                name: "ase1",
                location: AzureLocation.EastUS,
                dnsSuffix: "ase.contoso.com",
                kind: "ASEV3");
            Assert.AreEqual("ase1", ase.Name);
            Assert.AreEqual(AzureLocation.EastUS, ase.Location);
            Assert.AreEqual("ase.contoso.com", ase.DnsSuffix);
            Assert.AreEqual("ASEV3", ase.Kind);

            // Group B: 6 customized-property factory methods restored with GA 1.5.0 defaults and data-loss fixes
            AppCertificateData cert = ArmAppServiceModelFactory.AppCertificateData(
                name: "cert1",
                location: AzureLocation.WestUS2,
                password: "secret",
                friendlyName: "friendly",
                pfxBlob: pfxBytes,
                expireOn: expiresAt,
                cerBlob: cerBytes,
                kind: "cert");
            Assert.AreEqual("cert1", cert.Name);
            Assert.AreEqual("secret", cert.Password);
            Assert.AreEqual("friendly", cert.FriendlyName);
            CollectionAssert.AreEqual(pfxBytes, cert.PfxBlob);
            Assert.AreEqual(expiresAt, cert.ExpireOn);
            CollectionAssert.AreEqual(cerBytes, cert.CerBlob);
            Assert.AreEqual("cert", cert.Kind);

            AppCertificatePatch certPatch = ArmAppServiceModelFactory.AppCertificatePatch(
                name: "cert-patch",
                password: "patch-secret",
                pfxBlob: pfxBytes,
                expireOn: expiresAt,
                cerBlob: cerBytes,
                kind: "patch");
            Assert.AreEqual("cert-patch", certPatch.Name);
            Assert.AreEqual("patch-secret", certPatch.Password);
            CollectionAssert.AreEqual(pfxBytes, certPatch.PfxBlob);
            Assert.AreEqual(expiresAt, certPatch.ExpireOn);
            CollectionAssert.AreEqual(cerBytes, certPatch.CerBlob);
            Assert.AreEqual("patch", certPatch.Kind);

            PublicCertificateData pubCert = ArmAppServiceModelFactory.PublicCertificateData(
                name: "pub1",
                blob: pubBytes,
                publicCertificateLocation: PublicCertificateLocation.CurrentUserMy,
                thumbprintString: "ABCD",
                kind: "pub");
            Assert.AreEqual("pub1", pubCert.Name);
            CollectionAssert.AreEqual(pubBytes, pubCert.Blob);
            Assert.AreEqual(PublicCertificateLocation.CurrentUserMy, pubCert.PublicCertificateLocation);
            Assert.AreEqual("ABCD", pubCert.ThumbprintString);
            Assert.AreEqual("pub", pubCert.Kind);

            PublicCertificateData pubCertLegacy = ArmAppServiceModelFactory.PublicCertificateData(
                null,
                "pub-legacy",
                default,
                null,
                "pub-k",
                pubBytes,
                PublicCertificateLocation.LocalMachineMy,
                "EFGH");
            Assert.AreEqual("pub-legacy", pubCertLegacy.Name);
            Assert.AreEqual("pub-k", pubCertLegacy.Kind);
            CollectionAssert.AreEqual(pubBytes, pubCertLegacy.Blob);

            ResourceMetricDefinition metricDef = ArmAppServiceModelFactory.ResourceMetricDefinition(
                name: "cpu",
                unit: "Percent",
                primaryAggregationType: "Average",
                metricAvailabilities: new[] { ArmAppServiceModelFactory.ResourceMetricAvailability("PT1M", "P30D") },
                resourceUri: metricUri,
                properties: new Dictionary<string, string> { ["k"] = "v" },
                kind: "metric");
            Assert.AreEqual("cpu", metricDef.Name);
            Assert.AreEqual("Percent", metricDef.Unit);
            Assert.AreEqual("Average", metricDef.PrimaryAggregationType);
            Assert.AreEqual(1, metricDef.MetricAvailabilities.Count);
            Assert.AreEqual(metricUri, metricDef.ResourceUri);
            Assert.AreEqual("v", metricDef.Properties["k"]);
            Assert.AreEqual("metric", metricDef.Kind);

            SiteConfigData siteConfigData = ArmAppServiceModelFactory.SiteConfigData(
                name: "web",
                numberOfWorkers: 3,
                apiDefinitionUri: apiUri,
                http20ProxyFlag: 2,
                kind: "app");
            Assert.AreEqual("web", siteConfigData.Name);
            Assert.AreEqual(3, siteConfigData.NumberOfWorkers);
            Assert.AreEqual(apiUri, siteConfigData.ApiDefinitionUri);
            Assert.AreEqual(apiUri.AbsoluteUri, siteConfigData.ApiDefinitionUriStringValue);
            Assert.AreEqual(2, siteConfigData.Http20ProxyFlag);
            Assert.AreEqual("app", siteConfigData.Kind);

            SiteConfigProperties siteConfigProps = ArmAppServiceModelFactory.SiteConfigProperties(
                numberOfWorkers: 4,
                apiDefinitionUri: apiUri,
                http20ProxyFlag: 1);
            Assert.AreEqual(4, siteConfigProps.NumberOfWorkers);
            Assert.AreEqual(apiUri, siteConfigProps.ApiDefinitionUri);
            Assert.AreEqual(apiUri.AbsoluteUri, siteConfigProps.ApiDefinitionUriStringValue);
            Assert.AreEqual(1, siteConfigProps.Http20ProxyFlag);
        }
    }
}
