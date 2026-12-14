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
using Azure.ResourceManager.Models;
using Azure.ResourceManager.Resources;
using NUnit.Framework;

namespace Azure.ResourceManager.DataProtectionBackup.Tests.Unit
{
    public class ReviewRegressionTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";
        private static readonly ResourceIdentifier VaultId = DataProtectionBackupVaultResource.CreateResourceIdentifier(SubscriptionId, "group", "vault");
        private static readonly ResourceIdentifier JobId = new ResourceIdentifier($"{VaultId}/backupJobs/job");
        private static readonly ResourceIdentifier MappingId = new ResourceIdentifier($"{VaultId}/crossTenantVaultMappings/mapping");
        private const string SourceVaultId = "/subscriptions/00000000-0000-0000-0000-000000000002/resourceGroups/source-group/providers/Microsoft.DataProtection/backupVaults/source-vault";

        public enum ProxyAcquisition
        {
            Get,
            GetIfExists,
            Direct
        }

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
        public void CrossTenantVaultMappingPropertiesUsesGuidSourceTenantId()
        {
            Guid tenantId = Guid.Parse("72f988bf-86f1-41af-91ab-2d7cd011db47");
            var fromFactory = ArmDataProtectionBackupModelFactory.CrossTenantVaultMappingProperties(
                sourceVaultId: new ResourceIdentifier(SourceVaultId),
                sourceTenantId: tenantId,
                provisioningState: DataProtectionBackupProvisioningState.Succeeded);
            Assert.AreEqual(tenantId, fromFactory.SourceTenantId);

            string payload = $"{{\"sourceVaultId\":\"{SourceVaultId}\",\"sourceTenantId\":\"{tenantId}\",\"provisioningState\":\"Succeeded\"}}";
            CrossTenantVaultMappingProperties deserialized = ModelReaderWriter.Read<CrossTenantVaultMappingProperties>(BinaryData.FromString(payload));
            Assert.AreEqual(tenantId, deserialized.SourceTenantId);

            using JsonDocument serialized = JsonDocument.Parse(ModelReaderWriter.Write(deserialized, new ModelReaderWriterOptions("J")));
            Assert.AreEqual(tenantId.ToString(), serialized.RootElement.GetProperty("sourceTenantId").GetString());

            string nullTenantPayload = $"{{\"sourceVaultId\":\"{SourceVaultId}\",\"sourceTenantId\":null}}";
            CrossTenantVaultMappingProperties nullTenant = ModelReaderWriter.Read<CrossTenantVaultMappingProperties>(BinaryData.FromString(nullTenantPayload));
            Assert.IsNull(nullTenant.SourceTenantId);
        }

        [Test]
        public async Task CrossTenantRestorePollingHandlesEmptyAcceptedResponses([Values] bool isAsync, [Values] bool validateRestore)
        {
            ResourceIdentifier instanceId = MappingId.AppendChildResource("backupInstances", "requested");
            string resultUri = $"https://management.azure.com{instanceId}/operationResults/operation?api-version=2026-08-31-preview";
            var accepted = new MockResponse(202);
            accepted.AddHeader("Location", resultUri);
            var pending = new MockResponse(202);
            pending.AddHeader("Location", resultUri);
            var completed = new MockResponse(200).SetContent("{\"objectType\":\"OperationJobExtendedInfo\",\"jobId\":\"job\"}");
            var transport = new MockTransport(accepted, pending, completed);
            var resource = CreateClient(transport).GetCrossTenantBackupInstanceResource(instanceId);
            var target = new RestoreFilesTargetInfo(RecoverySetting.FailIfExists,
                new RestoreFilesTargetDetails("restored", "AzureBlobs", new Uri("https://example.test/restore")));
            var content = new BackupRecoveryPointBasedRestoreContent(target, SourceDataStoreType.VaultStore, "point");
            ArmOperation<DataProtectionOperationJobExtendedInfo> operation = validateRestore
                ? isAsync
                    ? await resource.ValidateRestoreAsync(WaitUntil.Started, new BackupValidateRestoreContent(content))
                    : resource.ValidateRestore(WaitUntil.Started, new BackupValidateRestoreContent(content))
                : isAsync
                    ? await resource.TriggerRestoreAsync(WaitUntil.Started, content)
                    : resource.TriggerRestore(WaitUntil.Started, content);
            Assert.IsFalse(operation.HasCompleted);
            Response firstPoll = isAsync ? await operation.UpdateStatusAsync() : operation.UpdateStatus();
            Assert.AreSame(pending, firstPoll);
            Assert.IsFalse(operation.HasCompleted);
            Response finalPoll = isAsync ? await operation.UpdateStatusAsync() : operation.UpdateStatus();
            Assert.AreSame(completed, finalPoll);
            Assert.IsTrue(operation.HasCompleted);
            Assert.AreEqual("job", operation.Value.JobIdentifier);
            Assert.AreEqual(RequestMethod.Post, transport.Requests[0].Method);
            Assert.AreEqual($"{instanceId}/{(validateRestore ? "validateRestore" : "restore")}", transport.Requests[0].Uri.ToUri().AbsolutePath);
            Assert.IsTrue(transport.Requests.Skip(1).All(request => request.Method == RequestMethod.Get && request.Uri.ToUri() == new Uri(resultUri)));
        }

        [Test]
        public async Task BackupInstanceProxyRetainsRequestedIdentity([Values] bool isAsync, [Values] ProxyAcquisition acquisition)
        {
            var responses = Enumerable.Range(0, 3).Select(_ => new MockResponse(200).SetContent(ProxyJson("backupInstances"))).ToArray();
            var transport = new MockTransport(responses);
            ArmClient client = CreateClient(transport);
            var collection = client.GetCrossTenantVaultMappingResource(MappingId).GetCrossTenantBackupInstances();
            ResourceIdentifier requestedId = MappingId.AppendChildResource("backupInstances", "requested");
            NullableResponse<CrossTenantBackupInstanceResource> first = acquisition switch
            {
                ProxyAcquisition.Get => isAsync ? await collection.GetAsync("requested") : collection.Get("requested"),
                ProxyAcquisition.GetIfExists => isAsync ? await collection.GetIfExistsAsync("requested") : collection.GetIfExists("requested"),
                ProxyAcquisition.Direct => isAsync ? await client.GetCrossTenantBackupInstanceResource(requestedId).GetAsync() : client.GetCrossTenantBackupInstanceResource(requestedId).Get(),
                _ => throw new ArgumentOutOfRangeException(nameof(acquisition))
            };
            CrossTenantBackupInstanceResource resource = await AssertProxyRefreshes(
                first, requestedId, responses, value => value.Data, value => isAsync ? value.GetAsync() : Task.FromResult(value.Get()), transport);
            Assert.IsTrue(resource.HasData);
            Assert.AreEqual(requestedId, resource.GetCrossTenantBackupRecoveryPoints().Id);
        }

        [Test]
        public async Task JobProxyRetainsRequestedIdentity([Values] bool isAsync, [Values] ProxyAcquisition acquisition)
        {
            var responses = Enumerable.Range(0, 3).Select(_ => new MockResponse(200).SetContent(ProxyJson("backupJobs"))).ToArray();
            var transport = new MockTransport(responses);
            ArmClient client = CreateClient(transport);
            var collection = client.GetCrossTenantVaultMappingResource(MappingId).GetCrossTenantBackupJobs();
            ResourceIdentifier requestedId = MappingId.AppendChildResource("backupJobs", "requested");
            NullableResponse<CrossTenantBackupJobResource> first = acquisition switch
            {
                ProxyAcquisition.Get => isAsync ? await collection.GetAsync("requested") : collection.Get("requested"),
                ProxyAcquisition.GetIfExists => isAsync ? await collection.GetIfExistsAsync("requested") : collection.GetIfExists("requested"),
                ProxyAcquisition.Direct => isAsync ? await client.GetCrossTenantBackupJobResource(requestedId).GetAsync() : client.GetCrossTenantBackupJobResource(requestedId).Get(),
                _ => throw new ArgumentOutOfRangeException(nameof(acquisition))
            };
            CrossTenantBackupJobResource resource = await AssertProxyRefreshes(
                first, requestedId, responses, value => value.Data, value => isAsync ? value.GetAsync() : Task.FromResult(value.Get()), transport);
            Assert.IsTrue(resource.HasData);
        }

        [Test]
        public async Task RecoveryPointProxyRetainsRequestedIdentity([Values] bool isAsync, [Values] ProxyAcquisition acquisition)
        {
            var responses = Enumerable.Range(0, 3).Select(_ => new MockResponse(200).SetContent(ProxyJson("recoveryPoints"))).ToArray();
            var transport = new MockTransport(responses);
            ArmClient client = CreateClient(transport);
            ResourceIdentifier instanceId = MappingId.AppendChildResource("backupInstances", "instance");
            var collection = client.GetCrossTenantBackupInstanceResource(instanceId).GetCrossTenantBackupRecoveryPoints();
            ResourceIdentifier requestedId = instanceId.AppendChildResource("recoveryPoints", "requested");
            NullableResponse<CrossTenantBackupRecoveryPointResource> first = acquisition switch
            {
                ProxyAcquisition.Get => isAsync ? await collection.GetAsync("requested") : collection.Get("requested"),
                ProxyAcquisition.GetIfExists => isAsync ? await collection.GetIfExistsAsync("requested") : collection.GetIfExists("requested"),
                ProxyAcquisition.Direct => isAsync ? await client.GetCrossTenantBackupRecoveryPointResource(requestedId).GetAsync() : client.GetCrossTenantBackupRecoveryPointResource(requestedId).Get(),
                _ => throw new ArgumentOutOfRangeException(nameof(acquisition))
            };
            CrossTenantBackupRecoveryPointResource resource = await AssertProxyRefreshes(
                first, requestedId, responses, value => value.Data, value => isAsync ? value.GetAsync() : Task.FromResult(value.Get()), transport);
            Assert.IsTrue(resource.HasData);
        }

        [Test]
        public async Task ProxyListsPreservePagesAndModeledNames([Values] bool isAsync, [Values("backupInstances", "backupJobs", "recoveryPoints")] string kind)
        {
            var first = new MockResponse(200).SetContent($"{{\"value\":[{ProxyJson(kind, "first")}],\"nextLink\":\"https://management.azure.com/next\"}}");
            var second = new MockResponse(200).SetContent($"{{\"value\":[{ProxyJson(kind, "second")}]}}");
            var transport = new MockTransport(first, second,
                new MockResponse(200).SetContent(ProxyJson(kind)), new MockResponse(200).SetContent(ProxyJson(kind)));
            ArmClient client = CreateClient(transport);
            var mapping = client.GetCrossTenantVaultMappingResource(MappingId);
            switch (kind)
            {
                case "backupInstances":
                    var instances = mapping.GetCrossTenantBackupInstances();
                    await AssertProxyPages(isAsync, instances.GetAll(), instances.GetAllAsync(), first, second, MappingId, kind,
                        value => value.Data, value => isAsync ? value.GetAsync() : Task.FromResult(value.Get()), transport);
                    break;
                case "backupJobs":
                    var jobs = mapping.GetCrossTenantBackupJobs();
                    await AssertProxyPages(isAsync, jobs.GetAll(), jobs.GetAllAsync(), first, second, MappingId, kind,
                        value => value.Data, value => isAsync ? value.GetAsync() : Task.FromResult(value.Get()), transport);
                    break;
                case "recoveryPoints":
                    ResourceIdentifier instanceId = MappingId.AppendChildResource("backupInstances", "instance");
                    var points = client.GetCrossTenantBackupInstanceResource(instanceId).GetCrossTenantBackupRecoveryPoints();
                    await AssertProxyPages(isAsync, points.GetAll("restore eq true"), points.GetAllAsync("restore eq true"), first, second, instanceId, kind,
                        value => value.Data, value => isAsync ? value.GetAsync() : Task.FromResult(value.Get()), transport);
                    StringAssert.Contains("$filter=restore eq true", Uri.UnescapeDataString(transport.Requests[0].Uri.ToUri().Query));
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        [Test]
        public async Task OptionalProxyGetPreservesNotFoundAndOtherErrors(
            [Values] bool isAsync, [Values("backupInstances", "backupJobs", "recoveryPoints")] string kind, [Values(404, 403)] int status)
        {
            var response = new MockResponse(status).SetContent("{\"error\":{\"code\":\"NotAvailable\",\"message\":\"Unavailable\"}}");
            var transport = new MockTransport(response);
            ArmClient client = CreateClient(transport);
            var mapping = client.GetCrossTenantVaultMappingResource(MappingId);
            async Task<(bool HasValue, Response Raw)> GetIfExists()
            {
                switch (kind)
                {
                    case "backupInstances":
                        var instance = isAsync ? await mapping.GetCrossTenantBackupInstances().GetIfExistsAsync("requested") : mapping.GetCrossTenantBackupInstances().GetIfExists("requested");
                        return (instance.HasValue, instance.GetRawResponse());
                    case "backupJobs":
                        var job = isAsync ? await mapping.GetCrossTenantBackupJobs().GetIfExistsAsync("requested") : mapping.GetCrossTenantBackupJobs().GetIfExists("requested");
                        return (job.HasValue, job.GetRawResponse());
                    case "recoveryPoints":
                        var points = client.GetCrossTenantBackupInstanceResource(MappingId.AppendChildResource("backupInstances", "instance")).GetCrossTenantBackupRecoveryPoints();
                        var point = isAsync ? await points.GetIfExistsAsync("requested") : points.GetIfExists("requested");
                        return (point.HasValue, point.GetRawResponse());
                    default:
                        throw new ArgumentOutOfRangeException(nameof(kind));
                }
            }
            if (status == 404)
            {
                var result = await GetIfExists();
                Assert.IsFalse(result.HasValue);
                Assert.AreSame(response, result.Raw);
            }
            else
            {
                Assert.AreEqual(status, Assert.ThrowsAsync<RequestFailedException>(async () => await GetIfExists()).Status);
            }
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
            string pointJson = $"{{\"id\":\"{pointId}\",\"name\":\"point\",\"type\":\"Microsoft.DataProtection/backupVaults/backupInstances/recoveryPoints\",\"properties\":{{\"objectType\":\"AzureBackupDiscreteRecoveryPoint\"}}}}";
            var first = new MockResponse(200).SetContent($"{{\"value\":[{pointJson}],\"nextLink\":\"/secondary-next?$skipToken=next\"}}");
            var second = new MockResponse(200).SetContent($"{{\"value\":[{pointJson}]}}");
            var transport = new MockTransport(first, second);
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
            CollectionAssert.AreEqual(new[] { pointId, pointId }, points.Select(point => point.Id));
            Assert.IsTrue(points.All(point => point.HasData));
            Assert.AreEqual(RequestMethod.Post, transport.Requests[0].Method);
            StringAssert.Contains("$skipToken=token", Uri.UnescapeDataString(transport.Requests[0].Uri.ToUri().Query));
            StringAssert.EndsWith("/locations/westus/fetchSecondaryRecoveryPoints", transport.Requests[0].Uri.ToUri().AbsolutePath);
            Assert.AreEqual(RequestMethod.Get, transport.Requests[1].Method);
            Assert.AreEqual("/secondary-next", transport.Requests[1].Uri.ToUri().AbsolutePath);
            StringAssert.Contains("$skipToken=next", Uri.UnescapeDataString(transport.Requests[1].Uri.ToUri().Query));
        }

        private static ResourceGroupResource CreateGroup(MockTransport transport)
        {
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = transport });
            return client.GetResourceGroupResource(ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, "group"));
        }

        private static string JobJson => $"{{\"id\":\"{JobId}\",\"name\":\"job\",\"type\":\"Microsoft.DataProtection/backupVaults/backupJobs\",\"properties\":{{}}}}";

        private static ArmClient CreateClient(MockTransport transport)
        {
            var options = new ArmClientOptions { Transport = transport };
            options.Retry.MaxRetries = 0;
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }

        private static string ProxyJson(string kind, string name = "source-name")
        {
            string path = kind == "recoveryPoints" ? $"backupInstances/source-instance/{kind}" : kind;
            string type = kind == "recoveryPoints" ? "backupInstances/recoveryPoints" : kind;
            string properties = kind == "recoveryPoints" ? "{\"objectType\":\"AzureBackupDiscreteRecoveryPoint\"}" : "{}";
            return $"{{\"id\":\"{SourceVaultId}/{path}/different-source-id\",\"name\":\"{name}\",\"type\":\"Microsoft.DataProtection/backupVaults/{type}\",\"properties\":{properties}}}";
        }

        private static async Task<TResource> AssertProxyRefreshes<TResource>(
            NullableResponse<TResource> first, ResourceIdentifier requestedId, MockResponse[] responses,
            Func<TResource, ResourceData> readData, Func<TResource, Task<Response<TResource>>> refresh, MockTransport transport)
            where TResource : ArmResource
        {
            NullableResponse<TResource> result = first;
            for (int i = 0; i < responses.Length; i++)
            {
                Assert.AreEqual(requestedId, result.Value.Id);
                ResourceData data = readData(result.Value);
                StringAssert.StartsWith(SourceVaultId, data.Id.ToString());
                StringAssert.EndsWith("/different-source-id", data.Id.ToString());
                Assert.AreEqual("source-name", data.Name);
                Assert.AreSame(responses[i], result.GetRawResponse());
                Assert.AreEqual(requestedId.ToString(), transport.Requests[i].Uri.ToUri().AbsolutePath);
                if (i + 1 < responses.Length)
                {
                    result = await refresh(result.Value);
                }
            }
            return result.Value;
        }

        private static async Task AssertProxyPages<TResource>(
            bool isAsync, Pageable<TResource> sync, AsyncPageable<TResource> async, MockResponse first, MockResponse second,
            ResourceIdentifier parentId, string kind, Func<TResource, ResourceData> readData,
            Func<TResource, Task<Response<TResource>>> refresh, MockTransport transport)
            where TResource : ArmResource
        {
            var pages = new List<Page<TResource>>();
            if (isAsync)
            {
                await foreach (Page<TResource> page in async.AsPages())
                {
                    pages.Add(page);
                }
            }
            else
            {
                pages.AddRange(sync.AsPages());
            }
            Assert.AreEqual(2, pages.Count);
            Assert.AreSame(first, pages[0].GetRawResponse());
            Assert.AreSame(second, pages[1].GetRawResponse());
            Assert.AreEqual("https://management.azure.com/next", pages[0].ContinuationToken);
            Assert.AreEqual("/next", transport.Requests[1].Uri.ToUri().AbsolutePath);
            TResource[] resources = pages.SelectMany(page => page.Values).ToArray();
            CollectionAssert.AreEqual(new[] { $"{parentId}/{kind}/first", $"{parentId}/{kind}/second" }, resources.Select(value => value.Id.ToString()));
            foreach (TResource resource in resources)
            {
                StringAssert.EndsWith("/different-source-id", readData(resource).Id.ToString());
                Response<TResource> refreshed = await refresh(resource);
                Assert.AreEqual(resource.Id, refreshed.Value.Id);
                StringAssert.StartsWith(SourceVaultId, readData(refreshed.Value).Id.ToString());
            }
            Assert.AreEqual(resources[0].Id.ToString(), transport.Requests[2].Uri.ToUri().AbsolutePath);
            Assert.AreEqual(resources[1].Id.ToString(), transport.Requests[3].Uri.ToUri().AbsolutePath);
        }
    }
}
