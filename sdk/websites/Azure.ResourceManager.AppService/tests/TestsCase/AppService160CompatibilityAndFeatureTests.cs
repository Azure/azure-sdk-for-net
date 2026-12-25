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
using Azure.ResourceManager.Models;
using Azure.ResourceManager.Resources.Models;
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
        public void ModelFactory_ApiKeyVaultReferenceData_PreservesGaOptionalSuffixes()
        {
            ApiKeyVaultReferenceData referenceOnly = ArmAppServiceModelFactory.ApiKeyVaultReferenceData(
                null, "kv", default, null, "app", "secret-ref");
            Assert.AreEqual("app", referenceOnly.Kind);
            Assert.AreEqual("secret-ref", referenceOnly.Reference);
            Assert.IsNull(referenceOnly.Status);

            ApiKeyVaultReferenceData resolved = ArmAppServiceModelFactory.ApiKeyVaultReferenceData(
                null, "kv", default, null, "app", "secret-ref", ResolveStatus.Resolved);
            Assert.AreEqual("kv", resolved.Name);
            Assert.AreEqual("app", resolved.Kind);
            Assert.AreEqual("secret-ref", resolved.Reference);
            Assert.AreEqual(ResolveStatus.Resolved, resolved.Status);
            Assert.IsNull(resolved.VaultName);

            ApiKeyVaultReferenceData named = ArmAppServiceModelFactory.ApiKeyVaultReferenceData(
                reference: "named-ref", status: ResolveStatus.Resolved, activeVersion: "v1", kind: "app");
            Assert.AreEqual("named-ref", named.Reference);
            Assert.AreEqual("v1", named.ActiveVersion);
            Assert.AreEqual("app", named.Kind);
            Assert.IsNull(ArmAppServiceModelFactory.ApiKeyVaultReferenceData().Reference);
        }

        [Test]
        public void ModelFactory_SiteSourceControlData_PreservesGaOptionalSuffixes()
        {
            Uri repoUri = new Uri("https://contoso.example/repo");
            SiteSourceControlData kindOnly = ArmAppServiceModelFactory.SiteSourceControlData(
                null, "source", default, null, "app");
            Assert.AreEqual("app", kindOnly.Kind);
            Assert.IsNull(kindOnly.RepoUri);

            SiteSourceControlData source = ArmAppServiceModelFactory.SiteSourceControlData(
                null, "source", default, null, "app", repoUri, "main", true);
            Assert.AreEqual("source", source.Name);
            Assert.AreEqual("app", source.Kind);
            Assert.AreEqual(repoUri, source.RepoUri);
            Assert.AreEqual("main", source.Branch);
            Assert.AreEqual(true, source.IsManualIntegration);
            Assert.IsNull(source.GitHubActionConfiguration);

            SiteSourceControlData named = ArmAppServiceModelFactory.SiteSourceControlData(
                repoUri: repoUri, branch: "named", kind: "app");
            Assert.AreEqual(repoUri, named.RepoUri);
            Assert.AreEqual("named", named.Branch);
            Assert.AreEqual("app", named.Kind);
            Assert.IsNull(ArmAppServiceModelFactory.SiteSourceControlData().RepoUri);
        }

        [Test]
        public void ModelFactory_TriggeredWebJobData_PreservesGaOptionalSuffixes()
        {
            TriggeredJobRun latestRun = ArmAppServiceModelFactory.TriggeredJobRun(webJobId: "run1");
            Uri historyUri = new Uri("https://contoso.example/history");
            TriggeredWebJobData kindOnly = ArmAppServiceModelFactory.TriggeredWebJobData(
                null, "job", default, null, "triggered");
            Assert.AreEqual("triggered", kindOnly.Kind);
            Assert.IsNull(kindOnly.LatestRun);

            TriggeredWebJobData job = ArmAppServiceModelFactory.TriggeredWebJobData(
                null, "job", default, null, "triggered", latestRun, historyUri);
            Assert.AreEqual("job", job.Name);
            Assert.AreEqual("triggered", job.Kind);
            Assert.AreSame(latestRun, job.LatestRun);
            Assert.AreEqual(historyUri, job.HistoryUri);
            Assert.IsNull(job.SchedulerLogsUri);
            Assert.IsEmpty(job.Settings);

            TriggeredWebJobData named = ArmAppServiceModelFactory.TriggeredWebJobData(
                latestRun: latestRun, historyUri: historyUri, kind: "triggered");
            Assert.AreSame(latestRun, named.LatestRun);
            Assert.AreEqual(historyUri, named.HistoryUri);
            Assert.AreEqual("triggered", named.Kind);
            Assert.IsNull(ArmAppServiceModelFactory.TriggeredWebJobData().LatestRun);
        }

        [Test]
        public void ModelFactory_AppServiceVirtualNetworkRoute_PreservesGaPositionalBinding()
        {
            AppServiceVirtualNetworkRoute route = ArmAppServiceModelFactory.AppServiceVirtualNetworkRoute(
                null, "route", default, null, "vnet", "10.0.0.1", "10.0.0.5");
            Assert.AreEqual("vnet", route.Kind);
            Assert.AreEqual("10.0.0.1", route.StartAddress);
            Assert.AreEqual("10.0.0.5", route.EndAddress);
            Assert.IsNull(route.RouteType);

            AppServiceVirtualNetworkRoute named = ArmAppServiceModelFactory.AppServiceVirtualNetworkRoute(
                startAddress: "10.1.0.1", kind: "vnet");
            Assert.AreEqual("vnet", named.Kind);
            Assert.AreEqual("10.1.0.1", named.StartAddress);
            Assert.IsNull(ArmAppServiceModelFactory.AppServiceVirtualNetworkRoute().StartAddress);

            StaticSiteData site = ArmAppServiceModelFactory.StaticSiteData(
                null, "static", default, null, null, AzureLocation.WestUS, "staticapp");
            Assert.AreEqual("staticapp", site.Kind);
            Assert.IsNull(site.DefaultHostname);
        }

        [Test]
        public void ModelFactory_GaCanonicalOverloads_PreservePositionalAndNamedCalls()
        {
            var sku = new AppServiceSkuDescription { Name = "S1" };
            AppServicePlanData positional = ArmAppServiceModelFactory.AppServicePlanData(
                null, "plan", default, null, null, AzureLocation.WestUS, sku);
            Assert.AreSame(sku, positional.Sku);

            AppServicePlanData named = ArmAppServiceModelFactory.AppServicePlanData(
                id: null, name: "plan", resourceType: default, systemData: null,
                tags: null, location: AzureLocation.WestUS, sku: sku);
            Assert.AreSame(sku, named.Sku);
            Assert.IsNull(ArmAppServiceModelFactory.AppServicePlanData().Sku);

            var identity = new ManagedServiceIdentity(Azure.ResourceManager.Models.ManagedServiceIdentityType.SystemAssigned);
            SitePatchInfo patch = ArmAppServiceModelFactory.SitePatchInfo(
                id: null, name: "patch", resourceType: default, systemData: null, identity: identity);
            Assert.AreSame(identity, patch.Identity);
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
            Assert.IsNull(ext.ProvisioningState);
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

            var mcpServer = new McpServerConfiguration
            {
                Name = "docs-mcp",
                Description = "Docs MCP server",
                IsEnabled = true,
                EndpointPath = "/mcp"
            };
            mcpServer.Tools.Add("search");

            var siteAuth = new SiteAuthenticationConfiguration
            {
                JwksUri = new Uri("https://auth.contoso.com/.well-known/jwks.json"),
                Issuer = "https://auth.contoso.com/",
                Audience = "api://mcp",
                WellKnownOpenIdConfigurationUri = new Uri("https://auth.contoso.com/.well-known/openid-configuration")
            };
            siteAuth.Scopes.Add("mcp.read");

            var aiIntegration = new AIIntegration
            {
                ApiSpecificationPath = "/home/site/openapi.json",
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
            Assert.AreEqual("/home/site/openapi.json", roundTrippedSite.AIIntegration.ApiSpecificationPath);
            Assert.AreEqual(true, roundTrippedSite.AIIntegration.McpServers.Single().IsEnabled);
            Assert.AreEqual("/mcp", roundTrippedSite.AIIntegration.McpServers.Single().EndpointPath);
            CollectionAssert.AreEqual(new[] { "search" }, roundTrippedSite.AIIntegration.McpServers.Single().Tools);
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

        [Test]
        public void AppCertificateDataAndPatch_Password_RoundTripsAndStaysInSyncWithProperties()
        {
            byte[] pfxBytes = new byte[] { 10, 20, 30 };

            // AppCertificateData wire and JSON serialization round-trip
            var certData = new AppCertificateData(AzureLocation.EastUS)
            {
                PfxBlob = pfxBytes,
                Password = "wire-password"
            };
            BinaryData wireCert = ModelReaderWriter.Write(certData, new ModelReaderWriterOptions("W"), AzureResourceManagerAppServiceContext.Default);
            using (JsonDocument doc = JsonDocument.Parse(wireCert))
            {
                Assert.AreEqual("wire-password", doc.RootElement.GetProperty("properties").GetProperty("password").GetString());
            }

            AppCertificateData roundTrippedCert = ModelReaderWriter.Read<AppCertificateData>(wireCert, ModelReaderWriterOptions.Json, AzureResourceManagerAppServiceContext.Default);
            Assert.AreEqual("wire-password", roundTrippedCert.Password);
            CollectionAssert.AreEqual(pfxBytes, roundTrippedCert.PfxBlob);

            // Deserialization from raw JSON populates Password
            string rawCertJson = @"{ ""location"": ""westus2"", ""properties"": { ""password"": ""from-json-cert"" } }";
            AppCertificateData deserializedCert = ModelReaderWriter.Read<AppCertificateData>(
                BinaryData.FromString(rawCertJson),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerAppServiceContext.Default);
            Assert.AreEqual("from-json-cert", deserializedCert.Password);

            // Factory creation + subsequent mutation keeps Properties.Password in sync
            AppCertificateData factoryCert = ArmAppServiceModelFactory.AppCertificateData(
                name: "cert-mut",
                location: AzureLocation.EastUS,
                password: "initial-password");
            Assert.AreEqual("initial-password", factoryCert.Password);
            factoryCert.Password = "mutated-password";
            BinaryData mutatedWireCert = ModelReaderWriter.Write(factoryCert, new ModelReaderWriterOptions("W"), AzureResourceManagerAppServiceContext.Default);
            using (JsonDocument doc = JsonDocument.Parse(mutatedWireCert))
            {
                Assert.AreEqual("mutated-password", doc.RootElement.GetProperty("properties").GetProperty("password").GetString());
            }

            // AppCertificatePatch honors @visibility(Lifecycle.Read) on password: wire ("W") omits password (matching GA 1.5.0),
            // while JSON ("J") round-trips password and deserialization populates Password.
            var certPatch = new AppCertificatePatch
            {
                PfxBlob = pfxBytes,
                Password = "patch-password"
            };
            BinaryData wirePatch = ModelReaderWriter.Write(certPatch, new ModelReaderWriterOptions("W"), AzureResourceManagerAppServiceContext.Default);
            using (JsonDocument doc = JsonDocument.Parse(wirePatch))
            {
                Assert.IsFalse(doc.RootElement.GetProperty("properties").TryGetProperty("password", out _));
                Assert.IsTrue(doc.RootElement.GetProperty("properties").TryGetProperty("pfxBlob", out _));
            }

            BinaryData patchJson = ModelReaderWriter.Write(certPatch, ModelReaderWriterOptions.Json, AzureResourceManagerAppServiceContext.Default);
            using (JsonDocument doc = JsonDocument.Parse(patchJson))
            {
                Assert.AreEqual("patch-password", doc.RootElement.GetProperty("properties").GetProperty("password").GetString());
            }

            AppCertificatePatch roundTrippedPatch = ModelReaderWriter.Read<AppCertificatePatch>(patchJson, ModelReaderWriterOptions.Json, AzureResourceManagerAppServiceContext.Default);
            Assert.AreEqual("patch-password", roundTrippedPatch.Password);
            CollectionAssert.AreEqual(pfxBytes, roundTrippedPatch.PfxBlob);

            // Unset Password is omitted from wire payload
            var patchWithoutPassword = new AppCertificatePatch
            {
                KeyVaultSecretName = "my-secret"
            };
            BinaryData wirePatchWithoutPassword = ModelReaderWriter.Write(patchWithoutPassword, new ModelReaderWriterOptions("W"), AzureResourceManagerAppServiceContext.Default);
            using (JsonDocument doc = JsonDocument.Parse(wirePatchWithoutPassword))
            {
                Assert.IsFalse(doc.RootElement.GetProperty("properties").TryGetProperty("password", out _));
                Assert.AreEqual("my-secret", doc.RootElement.GetProperty("properties").GetProperty("keyVaultSecretName").GetString());
            }

            string rawPatchJson = @"{ ""properties"": { ""password"": ""from-json-patch"" } }";
            AppCertificatePatch deserializedPatch = ModelReaderWriter.Read<AppCertificatePatch>(
                BinaryData.FromString(rawPatchJson),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerAppServiceContext.Default);
            Assert.AreEqual("from-json-patch", deserializedPatch.Password);

            AppCertificatePatch factoryPatch = ArmAppServiceModelFactory.AppCertificatePatch(
                name: "patch-mut",
                password: "initial-patch-password");
            Assert.AreEqual("initial-patch-password", factoryPatch.Password);
            factoryPatch.Password = "mutated-patch-password";
            BinaryData mutatedPatchJson = ModelReaderWriter.Write(factoryPatch, ModelReaderWriterOptions.Json, AzureResourceManagerAppServiceContext.Default);
            using (JsonDocument doc = JsonDocument.Parse(mutatedPatchJson))
            {
                Assert.AreEqual("mutated-patch-password", doc.RootElement.GetProperty("properties").GetProperty("password").GetString());
            }
        }

        [Test]
        public void DefaultIdentity_IdentityType_MapsAllValuesByNameWithoutOrdinalMismatch()
        {
#pragma warning disable CS0618
            (Models.ManagedServiceIdentityType Legacy, AppServiceManagedServiceIdentityType NewType)[] mappings =
            {
                (Models.ManagedServiceIdentityType.None, AppServiceManagedServiceIdentityType.None),
                (Models.ManagedServiceIdentityType.SystemAssigned, AppServiceManagedServiceIdentityType.SystemAssigned),
                (Models.ManagedServiceIdentityType.UserAssigned, AppServiceManagedServiceIdentityType.UserAssigned),
                (Models.ManagedServiceIdentityType.SystemAssignedUserAssigned, AppServiceManagedServiceIdentityType.SystemAssignedUserAssigned),
            };

            foreach (var (legacy, newType) in mappings)
            {
                var identity = new DefaultIdentity { IdentityType = legacy };
                Assert.AreEqual(newType, identity.ManagedServiceIdentityType, $"Setting IdentityType={legacy} should map to ManagedServiceIdentityType={newType}.");
                Assert.AreEqual(legacy, identity.IdentityType, $"Reading IdentityType after setting {legacy} should round-trip.");

                BinaryData json = ModelReaderWriter.Write(identity, new ModelReaderWriterOptions("W"), AzureResourceManagerAppServiceContext.Default);
                DefaultIdentity roundTripped = ModelReaderWriter.Read<DefaultIdentity>(json, ModelReaderWriterOptions.Json, AzureResourceManagerAppServiceContext.Default);
                Assert.AreEqual(newType, roundTripped.ManagedServiceIdentityType);
                Assert.AreEqual(legacy, roundTripped.IdentityType);

                var fromNew = new DefaultIdentity { ManagedServiceIdentityType = newType };
                Assert.AreEqual(legacy, fromNew.IdentityType, $"Setting ManagedServiceIdentityType={newType} should map to IdentityType={legacy}.");
            }

            var nullIdentity = new DefaultIdentity { IdentityType = Models.ManagedServiceIdentityType.SystemAssigned };
            nullIdentity.IdentityType = null;
            Assert.IsNull(nullIdentity.ManagedServiceIdentityType);
            Assert.IsNull(nullIdentity.IdentityType);
#pragma warning restore CS0618
        }

        [Test]
        public void WorkflowRunActionData_RetryHistory_DeserializesAndFactoryPreservesItems()
        {
            string actionJson = @"{
                ""id"": ""/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Web/sites/app1/workflows/wf1/runs/run1/actions/act1"",
                ""name"": ""act1"",
                ""type"": ""Microsoft.Web/sites/workflows/runs/actions"",
                ""properties"": {
                    ""retryHistory"": [
                        {
                            ""code"": ""503"",
                            ""clientRequestId"": ""client-req-1"",
                            ""serviceRequestId"": ""svc-req-1""
                        }
                    ]
                }
            }";

            WorkflowRunActionData deserialized = ModelReaderWriter.Read<WorkflowRunActionData>(
                BinaryData.FromString(actionJson),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerAppServiceContext.Default);
            Assert.IsNotNull(deserialized.RetryHistory);
            Assert.AreEqual(1, deserialized.RetryHistory.Count);
            Assert.AreEqual("503", deserialized.RetryHistory[0].Code);
            Assert.AreEqual("client-req-1", deserialized.RetryHistory[0].ClientRequestId);
            Assert.AreEqual("svc-req-1", deserialized.RetryHistory[0].ServiceRequestId);

            WorkflowRunActionData fromFactory = ArmAppServiceModelFactory.WorkflowRunActionData(
                name: "act2",
                retryHistory: new[]
                {
                    new WebAppRetryHistory
                    {
                        Code = "429",
                        ClientRequestId = "client-req-2",
                        ServiceRequestId = "svc-req-2"
                    }
                });
            Assert.IsNotNull(fromFactory.RetryHistory);
            Assert.AreEqual(1, fromFactory.RetryHistory.Count);
            Assert.AreEqual("429", fromFactory.RetryHistory[0].Code);
            Assert.AreEqual("client-req-2", fromFactory.RetryHistory[0].ClientRequestId);

            WorkflowRunActionData emptyAction = ArmAppServiceModelFactory.WorkflowRunActionData(name: "act-empty");
            Assert.IsNotNull(emptyAction.RetryHistory);
            Assert.AreEqual(0, emptyAction.RetryHistory.Count);
        }

        [Test]
        public void ModelFactory_HiddenGa150Shims_ForwardLegacyParameters()
        {
            DateTimeOffset t1 = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);
            DateTimeOffset t2 = new DateTimeOffset(2026, 2, 3, 4, 5, 6, TimeSpan.Zero);
            DateTimeOffset t3 = new DateTimeOffset(2026, 3, 4, 5, 6, 7, TimeSpan.Zero);

            // Visible all-optional overloads remain callable with named args
            WebSiteData visibleSite = ArmAppServiceModelFactory.WebSiteData(name: "vis-site");
            Assert.AreEqual("vis-site", visibleSite.Name);
            AppServicePlanData visiblePlan = ArmAppServiceModelFactory.AppServicePlanData(name: "vis-plan");
            Assert.AreEqual("vis-plan", visiblePlan.Name);
            AppServicePlanPatch visiblePlanPatch = ArmAppServiceModelFactory.AppServicePlanPatch(name: "vis-patch");
            Assert.AreEqual("vis-patch", visiblePlanPatch.Name);

            // 1. WebSiteData 65-param shim (isVnetRouteAllEnabled/isVnetImagePullEnabled/isVnetContentShareEnabled/isVnetBackupRestoreEnabled)
            WebSiteData site65 = ArmAppServiceModelFactory.WebSiteData(
                null, "site65", default, null, null, AzureLocation.EastUS, null, null,
                null, null, null, null, null, null, null, null,
                null, null, null, null, null, null,
                true, true, true, true,
                null, null, null, null, null, null, null, null,
                null, null, null, null, null, null, null, null,
                null, null, null, null, null, null, null, null,
                null, null, null, null, null, null, null, null,
                null, null, null, null, null, null, "app");
            Assert.AreEqual("site65", site65.Name);
            Assert.AreEqual(true, site65.IsVnetRouteAllEnabled);
            Assert.AreEqual(true, site65.IsVnetImagePullEnabled);
            Assert.AreEqual(true, site65.IsVnetContentShareEnabled);
            Assert.AreEqual(true, site65.IsVnetBackupRestoreEnabled);
            Assert.AreEqual("app", site65.Kind);

            // 2. WebSiteData 61-param shim
            WebSiteData site61 = ArmAppServiceModelFactory.WebSiteData(
                null, "site61", default, null, null, AzureLocation.EastUS, null, null,
                null, null, null, null, null, null, null, null,
                null, null, null, null, null, null,
                true, false, true, false,
                null, null, null, null, null, null, null, null,
                null, null, null, null, null, null, null, null,
                null, null, null, null, null, null, null, null,
                null, null, null, null, null, null, null, null,
                null, null, "linux");
            Assert.AreEqual("site61", site61.Name);
            Assert.AreEqual(true, site61.IsVnetRouteAllEnabled);
            Assert.AreEqual(false, site61.IsVnetImagePullEnabled);
            Assert.AreEqual(true, site61.IsVnetContentShareEnabled);
            Assert.AreEqual(false, site61.IsVnetBackupRestoreEnabled);
            Assert.AreEqual("linux", site61.Kind);

            // 3. AppServicePlanData 41-param shim
            AppServicePlanData plan41 = ArmAppServiceModelFactory.AppServicePlanData(
                null, "plan41", default, null, null, AzureLocation.EastUS, (AppServiceSkuDescription)null, (ExtendedLocation)null,
                "app", (ManagedServiceIdentity)null, null, null, null, null, null, null,
                null, null, null, null, null, null, t1, t2,
                null, null, null, null, null, null, null, null,
                null, null, null, null, null, null, null, null, null);
            Assert.AreEqual("plan41", plan41.Name);
            Assert.AreEqual("app", plan41.Kind);
            Assert.AreEqual(t1, plan41.SpotExpireOn);
            Assert.AreEqual(t2, plan41.FreeOfferExpireOn);

            // 4. AppServicePlanData 33-param shim
            AppServicePlanData plan33 = ArmAppServiceModelFactory.AppServicePlanData(
                null, "plan33", default, null, null, AzureLocation.EastUS, (AppServiceSkuDescription)null, (ExtendedLocation)null,
                null, null, null, null, null, null, null, null,
                null, null, null, null, t1, t2,
                null, null, null, null, null, null, null, null,
                null, null, "plan33-kind");
            Assert.AreEqual("plan33", plan33.Name);
            Assert.AreEqual(t1, plan33.SpotExpireOn);
            Assert.AreEqual(t2, plan33.FreeOfferExpireOn);
            Assert.AreEqual("plan33-kind", plan33.Kind);

            // 5. AppServicePlanData 32-param shim
            AppServicePlanData plan32 = ArmAppServiceModelFactory.AppServicePlanData(
                null, "plan32", default, null, null, AzureLocation.EastUS, (AppServiceSkuDescription)null, (ExtendedLocation)null,
                null, null, null, null, null, null, null, null,
                null, null, null, null, t1, t2,
                null, null, null, null, null, null, null, null,
                null, "plan32-kind");
            Assert.AreEqual("plan32", plan32.Name);
            Assert.AreEqual(t1, plan32.SpotExpireOn);
            Assert.AreEqual(t2, plan32.FreeOfferExpireOn);
            Assert.AreEqual("plan32-kind", plan32.Kind);

            // 6. AppServicePlanPatch 29-param shim
            AppServicePlanPatch planPatch29 = ArmAppServiceModelFactory.AppServicePlanPatch(
                null, "patch29", default, null, (ManagedServiceIdentity)null,
                null, null, null, null, null, null, null, null, null, null, null, null,
                t1, t2,
                null, null, null, null, null, null, null, null, null, "patch29-kind");
            Assert.AreEqual("patch29", planPatch29.Name);
            Assert.AreEqual(t1, planPatch29.SpotExpirationOn);
            Assert.AreEqual(t2, planPatch29.FreeOfferExpirationOn);
            Assert.AreEqual("patch29-kind", planPatch29.Kind);

            // 7. AppServicePlanPatch 28-param shim
            AppServicePlanPatch planPatch28 = ArmAppServiceModelFactory.AppServicePlanPatch(
                null, "patch28", default, null,
                null, null, null, null, null, null, null, null, null, null, null, null,
                t1, t2,
                null, null, null, null, null, null, null, null, null, "patch28-kind");
            Assert.AreEqual("patch28", planPatch28.Name);
            Assert.AreEqual(t1, planPatch28.SpotExpirationOn);
            Assert.AreEqual(t2, planPatch28.FreeOfferExpirationOn);
            Assert.AreEqual("patch28-kind", planPatch28.Kind);

            // 8. WebAppDeploymentData 14-param shim
            WebAppDeploymentData deployment = ArmAppServiceModelFactory.WebAppDeploymentData(
                null, "dep1", default, null, "dep-kind", (int?)1, null, null, null, null, t1, t2, true, "details");
            Assert.AreEqual("dep1", deployment.Name);
            Assert.AreEqual("dep-kind", deployment.Kind);
            Assert.AreEqual(t1, deployment.StartOn);
            Assert.AreEqual(t2, deployment.EndOn);

            // 9. MSDeployStatusData 10-param shim
            MSDeployStatusData msDeploy = ArmAppServiceModelFactory.MSDeployStatusData(
                null, "msd1", default, null, "msd-kind", "deployer1", (MSDeployProvisioningState?)MSDeployProvisioningState.Succeeded, t1, t2, true);
            Assert.AreEqual("msd1", msDeploy.Name);
            Assert.AreEqual("msd-kind", msDeploy.Kind);
            Assert.AreEqual(t1, msDeploy.StartOn);
            Assert.AreEqual(t2, msDeploy.EndOn);

            // 10. WorkflowRunData 16-param shim
            WorkflowRunData wfRun = ArmAppServiceModelFactory.WorkflowRunData(
                null, "run1", default, null, t1, t2, t3, (WorkflowStatus?)WorkflowStatus.Succeeded,
                "200", null, "corr-1", "track-1", null, null, null, null);
            Assert.AreEqual("run1", wfRun.Name);
            Assert.AreEqual(t1, wfRun.WaitEndOn);
            Assert.AreEqual(t2, wfRun.StartOn);
            Assert.AreEqual(t3, wfRun.EndOn);

            // 11. WorkflowTriggerHistoryData 16-param shim
            WorkflowTriggerHistoryData wfHist = ArmAppServiceModelFactory.WorkflowTriggerHistoryData(
                null, "hist1", default, null, t1, t2, t3, (WorkflowStatus?)WorkflowStatus.Succeeded,
                "200", null, "track-1", "client-track-1", null, null, true, null);
            Assert.AreEqual("hist1", wfHist.Name);
            Assert.AreEqual(t1, wfHist.StartOn);
            Assert.AreEqual(t2, wfHist.EndOn);

            // 12. ProcessInfoData 41-param shim
            ProcessInfoData procInfo = ArmAppServiceModelFactory.ProcessInfoData(
                null, "proc1", default, null, "proc-kind", (int?)42, "dep", null, null,
                null, null, null, null, null, null, null, null,
                null, null, null, null, null, null, t1,
                null, null, null, null, null, null, null, null,
                null, null, null, null, null, null, null, null, "desc");
            Assert.AreEqual("proc1", procInfo.Name);
            Assert.AreEqual("proc-kind", procInfo.Kind);
            Assert.AreEqual(t1, procInfo.StartOn);
        }

        [Test]
        public void ModelFactory_AppServiceWorkerPoolData_PreservesGaPartialDefaultsAndPrimaryNamedArgs()
        {
            var sku = new AppServiceSkuDescription { Name = "I1v2", Tier = "IsolatedV2" };

            // GA 1.5.0 partial-default overload with 7 positional args (4 trailing defaults omitted)
            AppServiceWorkerPoolData pool7 = ArmAppServiceModelFactory.AppServiceWorkerPoolData(
                null, "pool7", default, null, sku, 1, ComputeModeOption.Dedicated);
            Assert.AreEqual("pool7", pool7.Name);
            Assert.AreEqual("I1v2", pool7.Sku?.Name);
            Assert.AreEqual(1, pool7.WorkerSizeId);
            Assert.AreEqual(ComputeModeOption.Dedicated, pool7.ComputeMode);
            Assert.IsNull(pool7.WorkerSize);
            Assert.IsNull(pool7.WorkerCount);
            Assert.IsNull(pool7.Kind);

            // GA 1.5.0 partial-default overload with 9 positional args
            AppServiceWorkerPoolData pool9 = ArmAppServiceModelFactory.AppServiceWorkerPoolData(
                null, "pool9", default, null, sku, 2, ComputeModeOption.Shared, "Medium", 3);
            Assert.AreEqual("pool9", pool9.Name);
            Assert.AreEqual("Medium", pool9.WorkerSize);
            Assert.AreEqual(3, pool9.WorkerCount);
            Assert.IsNull(pool9.Kind);

            // GA 1.5.0 partial-default overload with all 11 positional args
            AppServiceWorkerPoolData pool11 = ArmAppServiceModelFactory.AppServiceWorkerPoolData(
                null, "pool11", default, null, sku, 3, ComputeModeOption.Dedicated, "Large", 4, new[] { "inst-1" }, "workerpool");
            Assert.AreEqual("pool11", pool11.Name);
            Assert.AreEqual("Large", pool11.WorkerSize);
            Assert.AreEqual(4, pool11.WorkerCount);
            Assert.AreEqual("inst-1", pool11.InstanceNames.Single());
            Assert.AreEqual("workerpool", pool11.Kind);

            // Primary all-optional overload remains callable with named args
            AppServiceWorkerPoolData poolNamed = ArmAppServiceModelFactory.AppServiceWorkerPoolData(
                name: "pool-named",
                workerCount: 5,
                sku: sku,
                kind: "named-kind");
            Assert.AreEqual("pool-named", poolNamed.Name);
            Assert.AreEqual(5, poolNamed.WorkerCount);
            Assert.AreEqual("I1v2", poolNamed.Sku?.Name);
            Assert.AreEqual("named-kind", poolNamed.Kind);
        }

        [Test]
        public void FunctionAppScaleAndConcurrency_ModelFactory_PreservesAlwaysReadyDefinedState([Values("J", "W")] string format)
        {
            var options = new ModelReaderWriterOptions(format);
            FunctionAppScaleAndConcurrency omitted = ArmAppServiceModelFactory.FunctionAppScaleAndConcurrency(
                concurrentHttpPerInstanceConcurrency: 8);
            using (JsonDocument doc = JsonDocument.Parse(ModelReaderWriter.Write(omitted, options, AzureResourceManagerAppServiceContext.Default)))
            {
                Assert.IsFalse(doc.RootElement.TryGetProperty("alwaysReady", out _));
                Assert.AreEqual(8, doc.RootElement.GetProperty("triggers").GetProperty("http").GetProperty("perInstanceConcurrency").GetInt32());
            }

            FunctionAppScaleAndConcurrency empty = ArmAppServiceModelFactory.FunctionAppScaleAndConcurrency(
                alwaysReady: Array.Empty<FunctionAppAlwaysReadyConfig>());
            using (JsonDocument doc = JsonDocument.Parse(ModelReaderWriter.Write(empty, options, AzureResourceManagerAppServiceContext.Default)))
            {
                Assert.AreEqual(0, doc.RootElement.GetProperty("alwaysReady").GetArrayLength());
            }

            omitted.AlwaysReady.Add(new FunctionAppAlwaysReadyConfig { Name = "http", AlwaysReadyInstanceCount = 2 });
            using (JsonDocument doc = JsonDocument.Parse(ModelReaderWriter.Write(omitted, options, AzureResourceManagerAppServiceContext.Default)))
            {
                Assert.AreEqual(1, doc.RootElement.GetProperty("alwaysReady").GetArrayLength());
                Assert.AreEqual("http", doc.RootElement.GetProperty("alwaysReady")[0].GetProperty("name").GetString());
                Assert.AreEqual(2, doc.RootElement.GetProperty("alwaysReady")[0].GetProperty("instanceCount").GetInt32());
            }
        }

        [Test]
        public void SiteContainerData_PreservesNullableIsMain([Values(null, false, true)] bool? isMain, [Values("J", "W")] string format)
        {
            var options = new ModelReaderWriterOptions(format);
            string isMainJson = isMain.HasValue ? ",\"isMain\":" + (isMain.Value ? "true" : "false") : string.Empty;
            SiteContainerData[] containers =
            {
                isMain.HasValue
                    ? ArmAppServiceModelFactory.SiteContainerData(image: "x", isMain: isMain)
                    : ArmAppServiceModelFactory.SiteContainerData(image: "x"),
                new SiteContainerData { Image = "x", IsMain = isMain },
                ModelReaderWriter.Read<SiteContainerData>(
                    BinaryData.FromString("{\"properties\":{\"image\":\"x\"" + isMainJson + "}}"),
                    options, AzureResourceManagerAppServiceContext.Default)
            };

            foreach (SiteContainerData container in containers)
            {
                Assert.AreEqual(isMain, container.IsMain);
                BinaryData json = ModelReaderWriter.Write(container, options, AzureResourceManagerAppServiceContext.Default);
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    JsonElement properties = doc.RootElement.GetProperty("properties");
                    Assert.AreEqual("x", properties.GetProperty("image").GetString());
                    Assert.AreEqual(isMain.HasValue, properties.TryGetProperty("isMain", out JsonElement value));
                    if (isMain.HasValue)
                    {
                        Assert.AreEqual(isMain.Value, value.GetBoolean());
                    }
                }
                SiteContainerData roundTripped = ModelReaderWriter.Read<SiteContainerData>(json, options, AzureResourceManagerAppServiceContext.Default);
                Assert.AreEqual(isMain, roundTripped.IsMain);

                container.IsMain = null;
                Assert.IsNull(container.IsMain);
                using (JsonDocument doc = JsonDocument.Parse(ModelReaderWriter.Write(container, options, AzureResourceManagerAppServiceContext.Default)))
                {
                    JsonElement properties = doc.RootElement.GetProperty("properties");
                    Assert.AreEqual("x", properties.GetProperty("image").GetString());
                    Assert.IsFalse(properties.TryGetProperty("isMain", out _));
                }
            }
        }

        [TestCase("definition.json", UriKind.Relative, false)]
        [TestCase("definition.json", UriKind.Relative, true)]
        [TestCase("https://contoso.example/definition.json", UriKind.Absolute, false)]
        [TestCase("https://contoso.example/definition.json", UriKind.Absolute, true)]
        public void SiteConfigData_ModelFactory_AcceptsGaUriInputs(string value, UriKind kind, bool legacyOverload)
        {
            var uri = new Uri(value, kind);
            SiteConfigData data;
            if (legacyOverload)
            {
                var factory = typeof(ArmAppServiceModelFactory).GetMethods().Single(method =>
                    method.Name == nameof(ArmAppServiceModelFactory.SiteConfigData) &&
                    method.GetParameters().Any(parameter => parameter.Name == "apiDefinitionUri") &&
                    method.GetParameters().All(parameter => parameter.Name != "http20ProxyFlag"));
                object[] arguments = factory.GetParameters().Select(parameter =>
                    parameter.Name == "apiDefinitionUri" ? uri :
                    parameter.ParameterType.IsValueType ? Activator.CreateInstance(parameter.ParameterType) : null).ToArray();
                data = (SiteConfigData)factory.Invoke(null, arguments);
            }
            else
            {
                data = ArmAppServiceModelFactory.SiteConfigData(apiDefinitionUri: uri);
            }
            Assert.AreEqual(uri.IsAbsoluteUri ? uri.AbsoluteUri : uri.OriginalString, data.ApiDefinitionUriStringValue);
            Assert.AreEqual(uri.IsAbsoluteUri ? uri : null, data.ApiDefinitionUri);

            foreach (string format in new[] { "J", "W" })
            {
                using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(
                    data, new ModelReaderWriterOptions(format), AzureResourceManagerAppServiceContext.Default));
                Assert.AreEqual(data.ApiDefinitionUriStringValue,
                    json.RootElement.GetProperty("properties").GetProperty("apiDefinition").GetProperty("url").GetString());
            }
        }

        // Bicep generation moved to provisioning libraries: https://github.com/Azure/azure-sdk-for-net/issues/65843#issuecomment-7980993716.
        [Test]
        public void ResourceData_BicepPersistenceRequiresProvisioningLibraries()
        {
            var options = new ModelReaderWriterOptions("bicep");
            var container = new SiteContainerData { Image = "x" };
            var site = new WebSiteData(AzureLocation.EastUS);
            var plan = new AppServicePlanData(AzureLocation.EastUS);

            Assert.Throws<FormatException>(() => ((IPersistableModel<SiteContainerData>)container).Write(options));
            Assert.Throws<FormatException>(() => ((IPersistableModel<WebSiteData>)site).Write(options));
            Assert.Throws<FormatException>(() => ((IPersistableModel<AppServicePlanData>)plan).Write(options));
            Assert.Throws<FormatException>(() => ModelReaderWriter.Write(container, options, AzureResourceManagerAppServiceContext.Default));
        }

        [Test]
        public void SiteContainerData_OmitsUndefinedImage([Values("J", "W")] string format)
        {
            var options = new ModelReaderWriterOptions(format);
            SiteContainerData[] containers =
            {
                new SiteContainerData { TargetPort = "80" },
                new SiteContainerData { IsMain = null },
                ArmAppServiceModelFactory.SiteContainerData(targetPort: "80"),
                new SiteContainerData { Image = "x", TargetPort = "80" }
            };
            containers[3].Image = null;

            foreach (SiteContainerData container in containers)
            {
                BinaryData json = ModelReaderWriter.Write(container, options, AzureResourceManagerAppServiceContext.Default);
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    JsonElement properties = doc.RootElement.GetProperty("properties");
                    Assert.IsFalse(properties.TryGetProperty("image", out _));
                    if (container.TargetPort != null)
                    {
                        Assert.AreEqual("80", properties.GetProperty("targetPort").GetString());
                    }
                }
                SiteContainerData roundTripped = ModelReaderWriter.Read<SiteContainerData>(json, options, AzureResourceManagerAppServiceContext.Default);
                Assert.IsNull(roundTripped.Image);
                Assert.AreEqual(container.TargetPort, roundTripped.TargetPort);
            }
        }

        [Test]
        public void SiteContainerData_ReadsExplicitNullIsMain([Values("J", "W")] string format)
        {
            var options = new ModelReaderWriterOptions(format);
            SiteContainerData container = ModelReaderWriter.Read<SiteContainerData>(
                BinaryData.FromString("{\"properties\":{\"image\":\"x\",\"isMain\":null}}"),
                options, AzureResourceManagerAppServiceContext.Default);

            Assert.IsNull(container.IsMain);
            Assert.AreEqual("x", container.Image);
            BinaryData json = ModelReaderWriter.Write(container, options, AzureResourceManagerAppServiceContext.Default);
            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                JsonElement properties = doc.RootElement.GetProperty("properties");
                Assert.AreEqual("x", properties.GetProperty("image").GetString());
                Assert.IsFalse(properties.TryGetProperty("isMain", out _));
            }
            SiteContainerData roundTripped = ModelReaderWriter.Read<SiteContainerData>(json, options, AzureResourceManagerAppServiceContext.Default);
            Assert.IsNull(roundTripped.IsMain);
        }

        [Test]
        public void FunctionAppScaleAndConcurrency_ExposesSingleConcurrencyPropertyAndAlignedModelFactory()
        {
            Assert.IsNull(typeof(FunctionAppScaleAndConcurrency).GetProperty("TriggersConcurrentHttpPerInstanceConcurrency"));
            Assert.IsNotNull(typeof(FunctionAppScaleAndConcurrency).GetProperty(nameof(FunctionAppScaleAndConcurrency.ConcurrentHttpPerInstanceConcurrency)));

            FunctionAppScaleAndConcurrency created = ArmAppServiceModelFactory.FunctionAppScaleAndConcurrency(
                alwaysReady: new[] { new FunctionAppAlwaysReadyConfig { Name = "http", AlwaysReadyInstanceCount = 2 } },
                functionAppMaximumInstanceCount: 100,
                functionAppInstanceMemoryMB: 2048,
                concurrentHttpPerInstanceConcurrency: 16);
            Assert.AreEqual(1, created.AlwaysReady.Count);
            Assert.AreEqual(100, created.FunctionAppMaximumInstanceCount);
            Assert.AreEqual(2048, created.FunctionAppInstanceMemoryMB);
            Assert.AreEqual(16, created.ConcurrentHttpPerInstanceConcurrency);

            BinaryData wireJson = ModelReaderWriter.Write(created, ModelReaderWriterOptions.Json, AzureResourceManagerAppServiceContext.Default);
            using JsonDocument doc = JsonDocument.Parse(wireJson);
            Assert.AreEqual(16, doc.RootElement.GetProperty("triggers").GetProperty("http").GetProperty("perInstanceConcurrency").GetInt32());

            FunctionAppScaleAndConcurrency roundTripped = ModelReaderWriter.Read<FunctionAppScaleAndConcurrency>(wireJson, ModelReaderWriterOptions.Json, AzureResourceManagerAppServiceContext.Default);
            Assert.AreEqual(16, roundTripped.ConcurrentHttpPerInstanceConcurrency);
        }
    }
}
