// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.DataProtectionBackup.Models;
using Azure.ResourceManager.Resources;
using NUnit.Framework;

namespace Azure.ResourceManager.DataProtectionBackup.Tests.Unit
{
    public class ReviewRegressionTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";
        private static readonly ResourceIdentifier VaultId = DataProtectionBackupVaultResource.CreateResourceIdentifier(SubscriptionId, "group", "vault");
        private static readonly ResourceIdentifier JobId = new ResourceIdentifier($"{VaultId}/backupJobs/job");

        [Test]
        public void RemoveContentPreservesNestedWireEnvelope()
        {
            var content = new CrossTenantVaultMappingRemoveContent();
            content.ResourceGuardOperationRequests.Add("remove");
            var fromFactory = ArmDataProtectionBackupModelFactory.CrossTenantVaultMappingRemoveContent(resourceGuardOperationRequests: new[] { "remove" });
            foreach (var value in new[] { content, fromFactory })
            {
                using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(value, new ModelReaderWriterOptions("W")));
                Assert.AreEqual("remove", json.RootElement.GetProperty("properties").GetProperty("resourceGuardOperationRequests")[0].GetString());
                Assert.IsFalse(json.RootElement.TryGetProperty("resourceGuardOperationRequests", out _));
            }
        }

        [Test]
        public async Task OperationStatusPreservesTypedExtendedInformation([Values] bool isAsync)
        {
            var response = new MockResponse(200).SetContent("{\"status\":\"Succeeded\",\"properties\":{\"objectType\":\"OperationJobExtendedInfo\",\"jobId\":\"job\"}}");
            var transport = new MockTransport(response);
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = transport });
            var resource = client.GetCrossTenantBackupInstanceResource(
                CrossTenantBackupInstanceResource.CreateResourceIdentifier(SubscriptionId, "group", "vault", "mapping", "instance"));
            Response<DataProtectionOperationStatusResult> result = isAsync
                ? await resource.GetOperationStatusAsync("operation")
                : resource.GetOperationStatus("operation");
            Assert.AreEqual("Succeeded", result.Value.Status);
            Assert.AreEqual("job", ((DataProtectionOperationJobExtendedInfo)result.Value.Properties).JobIdentifier);
            StringAssert.EndsWith("/crossTenantVaultMappings/mapping/backupInstances/instance/operationStatus/operation", transport.SingleRequest.Uri.ToUri().AbsolutePath);
        }

        [Test]
        public async Task CrossRegionJobRetainsResourceWrapper([Values] bool isAsync)
        {
            var response = new MockResponse(200).SetContent(JobJson);
            var transport = new MockTransport(response);
            ResourceGroupResource group = CreateGroup(transport);
            var content = new CrossRegionRestoreJobContent(AzureLocation.EastUS, VaultId, Guid.Empty);
            Response<DataProtectionBackupJobResource> result = isAsync
                ? await group.GetCrossRegionRestoreJobAsync(AzureLocation.WestUS, content)
                : group.GetCrossRegionRestoreJob(AzureLocation.WestUS, content);
            Assert.AreEqual(JobId, result.Value.Id);
            Assert.IsTrue(result.Value.HasData);
            Assert.AreSame(response, result.GetRawResponse());
            StringAssert.EndsWith("/locations/westus/fetchCrossRegionRestoreJob", transport.SingleRequest.Uri.ToUri().AbsolutePath);
        }

        [Test]
        public async Task CrossRegionJobsRetainPagesAndResourceWrappers([Values] bool isAsync)
        {
            var first = new MockResponse(200).SetContent($"{{\"value\":[{JobJson}],\"nextLink\":\"https://management.azure.com/next\"}}");
            var second = new MockResponse(200).SetContent($"{{\"value\":[{JobJson}]}}");
            var transport = new MockTransport(first, second);
            ResourceGroupResource group = CreateGroup(transport);
            var content = new CrossRegionRestoreJobsContent(AzureLocation.EastUS, VaultId);
            var pages = new List<Page<DataProtectionBackupJobResource>>();
            if (isAsync)
            {
                await foreach (var page in group.GetCrossRegionRestoreJobsAsync(AzureLocation.WestUS, content, "status eq 'Succeeded'").AsPages())
                {
                    pages.Add(page);
                }
            }
            else
            {
                pages.AddRange(group.GetCrossRegionRestoreJobs(AzureLocation.WestUS, content, "status eq 'Succeeded'").AsPages());
            }
            Assert.AreEqual(2, pages.Count);
            Assert.AreSame(first, pages[0].GetRawResponse());
            Assert.AreSame(second, pages[1].GetRawResponse());
            Assert.AreEqual("https://management.azure.com/next", pages[0].ContinuationToken);
            Assert.IsTrue(pages.SelectMany(page => page.Values).All(job => job.HasData && job.Id == JobId));
            Assert.AreEqual("/next", transport.Requests[1].Uri.ToUri().AbsolutePath);
            StringAssert.Contains("$filter=status eq 'Succeeded'", Uri.UnescapeDataString(transport.Requests[0].Uri.ToUri().Query));
        }

        [Test]
        public async Task SecondaryRecoveryPointsRetainResourceWrappers([Values] bool isAsync)
        {
            var pointId = new ResourceIdentifier($"{VaultId}/backupInstances/instance/recoveryPoints/point");
            var response = new MockResponse(200).SetContent(
                $"{{\"value\":[{{\"id\":\"{pointId}\",\"name\":\"point\",\"type\":\"Microsoft.DataProtection/backupVaults/backupInstances/recoveryPoints\",\"properties\":{{\"objectType\":\"AzureBackupDiscreteRecoveryPoint\"}}}}]}}");
            var transport = new MockTransport(response);
            ResourceGroupResource group = CreateGroup(transport);
            var content = new FetchSecondaryRPsRequestContent
            {
                SourceRegion = AzureLocation.EastUS,
                SourceBackupInstanceId = new ResourceIdentifier($"{VaultId}/backupInstances/instance")
            };
            var points = new List<DataProtectionBackupRecoveryPointResource>();
            if (isAsync)
            {
                await foreach (var point in group.GetSecondaryRecoveryPointsAsync(AzureLocation.WestUS, content, skipToken: "token"))
                {
                    points.Add(point);
                }
            }
            else
            {
                points.AddRange(group.GetSecondaryRecoveryPoints(AzureLocation.WestUS, content, skipToken: "token"));
            }
            Assert.AreEqual(pointId, points.Single().Id);
            Assert.IsTrue(points.Single().HasData);
            StringAssert.Contains("$skipToken=token", Uri.UnescapeDataString(transport.SingleRequest.Uri.ToUri().Query));
            StringAssert.EndsWith("/locations/westus/fetchSecondaryRecoveryPoints", transport.SingleRequest.Uri.ToUri().AbsolutePath);
        }

        private static ResourceGroupResource CreateGroup(MockTransport transport)
        {
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = transport });
            return client.GetResourceGroupResource(ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, "group"));
        }

        private static string JobJson => $"{{\"id\":\"{JobId}\",\"name\":\"job\",\"type\":\"Microsoft.DataProtection/backupVaults/backupJobs\",\"properties\":{{}}}}";
    }
}
