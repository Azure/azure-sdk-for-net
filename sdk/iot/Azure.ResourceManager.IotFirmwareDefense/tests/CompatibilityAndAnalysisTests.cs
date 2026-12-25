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
using Azure.ResourceManager.IotFirmwareDefense.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.IotFirmwareDefense.Tests
{
    public class CompatibilityAndAnalysisTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";
        private const string WorkspaceId = "/subscriptions/" + SubscriptionId + "/resourceGroups/rg/providers/Microsoft.IoTFirmwareDefense/workspaces/workspace";
        private const string FirmwareId = WorkspaceId + "/firmwares/firmware";

        [TestCase(false)]
        [TestCase(true)]
        public async Task LatestCvesFollowsNextLink(bool isAsync)
        {
            int calls = 0;
            string nextLink = "https://management.azure.com" + FirmwareId + "/latestCves?api-version=2026-10-01-preview&skipToken=second";
            var transport = new MockTransport(request =>
            {
                calls++;
                if (calls == 1)
                {
                    Assert.AreEqual(FirmwareId + "/latestCves", request.Uri.ToUri().AbsolutePath);
                    StringAssert.Contains("api-version=2026-10-01-preview", request.Uri.ToUri().Query);
                }
                else
                {
                    Assert.AreEqual(nextLink, request.Uri.ToString());
                }
                return AnalysisPage("latestCves", calls, calls == 1 ? nextLink : null);
            });
            IotFirmwareResource firmware = CreateClient(transport).GetIotFirmwareResource(new ResourceIdentifier(FirmwareId));
            var results = new List<LatestCveData>();
            if (isAsync)
            {
                await foreach (LatestCveData result in firmware.GetLatestCvesAsync())
                {
                    results.Add(result);
                }
            }
            else
            {
                results.AddRange(firmware.GetLatestCves());
            }

            Assert.AreEqual(2, calls);
            Assert.AreEqual(2, results.Count);
            Assert.AreEqual("CVE-1", results[0].Properties.CveId);
            Assert.AreEqual("CVE-2", results[1].Properties.CveId);
            Assert.AreEqual(ChangeStatus.New, results[0].Properties.ChangeStatus);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task UnsafeFunctionCallsFollowsNextLink(bool isAsync)
        {
            int calls = 0;
            string nextLink = "https://management.azure.com" + FirmwareId + "/unsafeFunctionCalls?api-version=2026-10-01-preview&skipToken=second";
            var transport = new MockTransport(request =>
            {
                calls++;
                if (calls == 1)
                {
                    Assert.AreEqual(FirmwareId + "/unsafeFunctionCalls", request.Uri.ToUri().AbsolutePath);
                    StringAssert.Contains("api-version=2026-10-01-preview", request.Uri.ToUri().Query);
                }
                else
                {
                    Assert.AreEqual(nextLink, request.Uri.ToString());
                }
                return AnalysisPage("unsafeFunctionCalls", calls, calls == 1 ? nextLink : null);
            });
            IotFirmwareResource firmware = CreateClient(transport).GetIotFirmwareResource(new ResourceIdentifier(FirmwareId));
            var results = new List<UnsafeFunctionCallsData>();
            if (isAsync)
            {
                await foreach (UnsafeFunctionCallsData result in firmware.GetUnsafeFunctionCallsAsync())
                {
                    results.Add(result);
                }
            }
            else
            {
                results.AddRange(firmware.GetUnsafeFunctionCalls());
            }

            Assert.AreEqual(2, calls);
            Assert.AreEqual(2, results.Count);
            Assert.AreEqual("binary-1", results[0].Properties.FileName);
            Assert.AreEqual(2, results[1].Properties.TotalUnsafeCallCount);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task UploadPreservesFirmwareIdAndReturnsUri(bool isAsync)
        {
            var transport = new MockTransport(request =>
            {
                Assert.AreEqual(RequestMethod.Post, request.Method);
                Assert.AreEqual(WorkspaceId + "/generateUploadUrl", request.Uri.ToUri().AbsolutePath);
                using var content = new MemoryStream();
                request.Content.WriteTo(content, CancellationToken.None);
                content.Position = 0;
                using JsonDocument document = JsonDocument.Parse(content);
                Assert.AreEqual("firmware", document.RootElement.GetProperty("firmwareId").GetString());
                var response = new MockResponse(200);
                response.SetContent("""{"url":"https://storage.example/firmware"}""");
                return response;
            });
            FirmwareAnalysisWorkspaceResource workspace = CreateClient(transport).GetFirmwareAnalysisWorkspaceResource(new ResourceIdentifier(WorkspaceId));
            var content = new FirmwareUploadUriContent { FirmwareId = "firmware" };

            Response<FirmwareUriToken> result = isAsync
                ? await workspace.GenerateUploadUriAsync(content)
                : workspace.GenerateUploadUri(content);

            Assert.AreEqual(new Uri("https://storage.example/firmware"), result.Value.Uri);
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public async Task LegacyDownloadEndpointsRemainCallable(bool isAsync, bool filesystem)
        {
            var transport = new MockTransport(request =>
            {
                Assert.AreEqual(RequestMethod.Post, request.Method);
                Assert.AreEqual(FirmwareId + (filesystem ? "/generateFilesystemDownloadUrl" : "/generateDownloadUrl"), request.Uri.ToUri().AbsolutePath);
                var response = new MockResponse(200);
                response.SetContent("""{"url":"https://storage.example/download"}""");
                return response;
            });
            IotFirmwareResource firmware = CreateClient(transport).GetIotFirmwareResource(new ResourceIdentifier(FirmwareId));
            Response<FirmwareUriToken> result;
            if (isAsync)
            {
                result = filesystem
                    ? await firmware.GenerateFilesystemDownloadUriAsync()
                    : await firmware.GenerateDownloadUriAsync();
            }
            else
            {
                result = filesystem
                    ? firmware.GenerateFilesystemDownloadUri()
                    : firmware.GenerateDownloadUri();
            }

            Assert.AreEqual(new Uri("https://storage.example/download"), result.Value.Uri);
        }

        [Test]
        public void GaFactoriesPreserveOptionalAndPositionalArguments()
        {
            CveResult named = ArmIotFirmwareDefenseModelFactory.CveResult(cveId: "CVE-named", componentName: "component");
            CveResult positional = ArmIotFirmwareDefenseModelFactory.CveResult(null, null, default, null, "CVE-positional", null, "component", null, null, null, null, null, null, null, null, 4.5f, 3, null, null, "description", FirmwareProvisioningState.Succeeded);
            var sku = new IotFirmwareDefenseSku("standard");
            FirmwareAnalysisWorkspaceData workspace = ArmIotFirmwareDefenseModelFactory.FirmwareAnalysisWorkspaceData(sku: sku, provisioningState: FirmwareProvisioningState.Succeeded);
            FirmwareAnalysisWorkspaceData positionalWorkspace = ArmIotFirmwareDefenseModelFactory.FirmwareAnalysisWorkspaceData(null, null, default, null, null, AzureLocation.EastUS, sku, FirmwareProvisioningState.Succeeded);
            FirmwareAnalysisWorkspaceData defaultWorkspace = ArmIotFirmwareDefenseModelFactory.FirmwareAnalysisWorkspaceData();
            CveSummary summary = ArmIotFirmwareDefenseModelFactory.CveSummary(critical: 3);

            Assert.AreEqual("CVE-named", named.CveId);
            Assert.AreEqual("component", named.ComponentName);
            Assert.AreEqual("CVE-positional", positional.CveId);
            Assert.AreEqual(4.5f, positional.EffectiveCvssScore);
            Assert.AreEqual("description", positional.Description);
            Assert.AreSame(sku, workspace.Sku);
            Assert.AreSame(sku, positionalWorkspace.Sku);
            Assert.AreEqual(FirmwareProvisioningState.Succeeded, workspace.ProvisioningState);
            Assert.IsNotNull(defaultWorkspace.Tags);
            Assert.AreEqual(3, summary.CriticalCveCount);
        }

        [Test]
        public void NewFieldNamesRetainServiceWireNames()
        {
            KevProperties kev = ModelReaderWriter.Read<KevProperties>(BinaryData.FromString("""{"dateAdded":"2026-10-01T00:00:00Z"}"""));
            LatestCveSummary summary = ModelReaderWriter.Read<LatestCveSummary>(BinaryData.FromString("""
                {"summaryType":"LatestCve","lastCveDatabaseUpdate":"2026-10-02T00:00:00Z","diffCriticalCveCount":2,"diffCisaKevCount":3}
                """));

            Assert.AreEqual(new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero), kev.AddedOn);
            Assert.AreEqual(new DateTimeOffset(2026, 10, 2, 0, 0, 0, TimeSpan.Zero), summary.LastCveDatabaseUpdatedOn);
            Assert.AreEqual(2, summary.CriticalCveCountChange);
            Assert.AreEqual(3, summary.CisaKevCountChange);
            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(summary));
            Assert.AreEqual(2, document.RootElement.GetProperty("diffCriticalCveCount").GetInt64());
            Assert.IsTrue(document.RootElement.TryGetProperty("lastCveDatabaseUpdate", out _));
        }

        [Test]
        public void WorkspacePatchKeepsSkuNameOptional()
        {
            var patch = new FirmwareAnalysisWorkspacePatch
            {
                Sku = new IotFirmwareDefenseSkuUpdate { Capacity = 2 }
            };

            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(patch));
            JsonElement sku = document.RootElement.GetProperty("sku");
            Assert.AreEqual(2, sku.GetProperty("capacity").GetInt32());
            Assert.IsFalse(sku.TryGetProperty("name", out _));
        }

        private static ArmClient CreateClient(MockTransport transport) =>
            new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = transport });

        private static MockResponse AnalysisPage(string kind, int page, string nextLink)
        {
            var response = new MockResponse(200);
            response.SetContent($$"""
                {
                  "value": [{
                    "id": "{{FirmwareId}}/{{kind}}/result-{{page}}",
                    "name": "result-{{page}}",
                    "type": "Microsoft.IoTFirmwareDefense/workspaces/firmwares/{{kind}}",
                    "properties": {
                      "cveId": "CVE-{{page}}",
                      "changeStatus": "New",
                      "fileName": "binary-{{page}}",
                      "totalUnsafeCallCount": {{page}}
                    }
                  }],
                  "nextLink": {{JsonSerializer.Serialize(nextLink)}}
                }
                """);
            return response;
        }
    }
}
