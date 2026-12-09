// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.HybridCompute.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.HybridCompute.Tests
{
    public class VmApplicationTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";
        private const string MachineId = "/subscriptions/" + SubscriptionId + "/resourceGroups/rg/providers/Microsoft.HybridCompute/machines/machine";
        private const string ApplicationId = MachineId + "/applications/app";
        private const string PollingUrl = "https://management.azure.com/operations/application?api-version=2026-09-01";
        private const string ApplicationJson = "{\"id\":\"" + ApplicationId + "\",\"name\":\"app\",\"type\":\"Microsoft.HybridCompute/machines/applications\",\"location\":\"eastus\",\"properties\":{\"order\":1,\"treatFailureAsDeploymentFailure\":false,\"provisioningState\":\"Succeeded\",\"instanceView\":{\"name\":\"app\",\"version\":\"1.0.0\",\"result\":\"Succeeded\",\"actionsPerformed\":[{\"operation\":\"Install\",\"result\":\"Succeeded\"}]}}}";

        [TestCase(false)]
        [TestCase(true)]
        public async Task GetInstanceViewDeserializesApplication(bool async)
        {
            var transport = new MockTransport(new MockResponse(200).SetContent(ApplicationJson));
            VmApplicationResource application = CreateClient(transport).GetVmApplicationResource(new ResourceIdentifier(ApplicationId));

            var response = async ? await application.GetInstanceViewAsync() : application.GetInstanceView();

            Assert.That(response.Value.Id.ToString(), Is.EqualTo(ApplicationId));
            Assert.That(response.Value.Data.Properties.InstanceView.Version, Is.EqualTo("1.0.0"));
            Assert.That(response.Value.Data.Properties.InstanceView.ActionsPerformed[0].Operation, Is.EqualTo("Install"));
            Assert.That(response.Value.Data.Properties.ShouldTreatFailureAsDeploymentFailure, Is.False);
            Assert.That(transport.SingleRequest.Method, Is.EqualTo(RequestMethod.Get));
            Assert.That(transport.SingleRequest.Uri.ToUri().AbsolutePath, Is.EqualTo(ApplicationId + "/instanceView"));
            Assert.That(transport.SingleRequest.Uri.ToUri().Query, Is.EqualTo("?api-version=2026-09-01"));
        }

        [Test]
        public void SerializationPreservesWireNameAndReadOnlyState()
        {
            VmApplicationData data = ModelReaderWriter.Read<VmApplicationData>(BinaryData.FromString(ApplicationJson));
            using (JsonDocument wire = JsonDocument.Parse(ModelReaderWriter.Write(data, new ModelReaderWriterOptions("W"))))
            {
                JsonElement properties = wire.RootElement.GetProperty("properties");
                Assert.That(properties.GetProperty("treatFailureAsDeploymentFailure").GetBoolean(), Is.False);
                Assert.That(properties.TryGetProperty("provisioningState", out _), Is.False);
                Assert.That(properties.TryGetProperty("instanceView", out _), Is.False);
            }

            VmApplicationData persisted = ModelReaderWriter.Read<VmApplicationData>(ModelReaderWriter.Write(data));
            Assert.That(persisted.Properties.ProvisioningState, Is.EqualTo(HybridComputeProvisioningState.Succeeded));
            Assert.That(persisted.Properties.InstanceView.ActionsPerformed[0].Result, Is.EqualTo("Succeeded"));

            var patch = new VmApplicationPatch
            {
                Properties = new VmApplicationUpdateProperties { Order = 2, ShouldTreatFailureAsDeploymentFailure = false }
            };
            patch.Tags.Add("key", "value");
            using JsonDocument patchJson = JsonDocument.Parse(ModelReaderWriter.Write(patch, new ModelReaderWriterOptions("W")));
            Assert.That(patchJson.RootElement.GetProperty("tags").GetProperty("key").GetString(), Is.EqualTo("value"));
            Assert.That(patchJson.RootElement.GetProperty("properties").GetProperty("order").GetInt32(), Is.EqualTo(2));
            Assert.That(patchJson.RootElement.GetProperty("properties").GetProperty("treatFailureAsDeploymentFailure").GetBoolean(), Is.False);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task CreatePollsStatusThenReadsOriginalResource(bool async)
        {
            var transport = new MockTransport(
                new MockResponse(201).AddHeader("Azure-AsyncOperation", PollingUrl).SetContent(ApplicationJson.Replace("Succeeded", "Creating")),
                new MockResponse(200).SetContent("{\"status\":\"InProgress\"}"),
                new MockResponse(200).SetContent("{\"status\":\"Succeeded\"}"),
                new MockResponse(200).SetContent(ApplicationJson));
            VmApplicationCollection applications = GetApplications(CreateClient(transport));
            var data = new VmApplicationData(AzureLocation.EastUS)
            {
                Properties = new VmApplicationProperties { SharedGalleryApplicationId = "/sharedGalleries/gallery/applications/app/versions/latest" }
            };

            ArmOperation<VmApplicationResource> operation = async
                ? await applications.CreateOrUpdateAsync(WaitUntil.Started, "app", data)
                : applications.CreateOrUpdate(WaitUntil.Started, "app", data);

            Assert.That(operation.HasCompleted, Is.False);
            if (async)
                await operation.UpdateStatusAsync();
            else
                operation.UpdateStatus();
            Assert.That(operation.HasCompleted, Is.False);
            if (async)
                await operation.UpdateStatusAsync();
            else
                operation.UpdateStatus();

            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(operation.Value.Id.ToString(), Is.EqualTo(ApplicationId));
            Assert.That(transport.Requests, Has.Count.EqualTo(4));
            Assert.That(transport.Requests[0].Method, Is.EqualTo(RequestMethod.Put));
            Assert.That(transport.Requests[1].Uri.ToUri().AbsoluteUri, Is.EqualTo(PollingUrl));
            Assert.That(transport.Requests[2].Uri.ToUri().AbsoluteUri, Is.EqualTo(PollingUrl));
            Assert.That(transport.Requests[3].Method, Is.EqualTo(RequestMethod.Get));
            Assert.That(transport.Requests[3].Uri.ToUri().AbsolutePath, Is.EqualTo(ApplicationId));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task UpdatePollsLocationAndReturnsApplication(bool async)
        {
            var transport = new MockTransport(
                new MockResponse(202).AddHeader("Location", PollingUrl),
                new MockResponse(202),
                new MockResponse(200).SetContent(ApplicationJson));
            VmApplicationResource application = CreateClient(transport).GetVmApplicationResource(new ResourceIdentifier(ApplicationId));
            var patch = new VmApplicationPatch { Properties = new VmApplicationUpdateProperties { Order = 1 } };
            ArmOperation<VmApplicationResource> operation = async
                ? await application.UpdateAsync(WaitUntil.Started, patch)
                : application.Update(WaitUntil.Started, patch);

            if (async)
                await operation.UpdateStatusAsync();
            else
                operation.UpdateStatus();
            Assert.That(operation.HasCompleted, Is.False);
            if (async)
                await operation.UpdateStatusAsync();
            else
                operation.UpdateStatus();

            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(operation.Value.Data.Properties.Order, Is.EqualTo(1));
            Assert.That(transport.Requests, Has.Count.EqualTo(3));
            Assert.That(transport.Requests[0].Method, Is.EqualTo(RequestMethod.Patch));
            Assert.That(transport.Requests[1].Uri.ToUri().AbsoluteUri, Is.EqualTo(PollingUrl));
            Assert.That(transport.Requests[2].Uri.ToUri().AbsoluteUri, Is.EqualTo(PollingUrl));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task DeletePollsUntilNoContent(bool async)
        {
            var transport = new MockTransport(
                new MockResponse(202).AddHeader("Location", PollingUrl),
                new MockResponse(202),
                new MockResponse(204));
            VmApplicationResource application = CreateClient(transport).GetVmApplicationResource(new ResourceIdentifier(ApplicationId));
            ArmOperation operation = async
                ? await application.DeleteAsync(WaitUntil.Started)
                : application.Delete(WaitUntil.Started);

            if (async)
                await operation.UpdateStatusAsync();
            else
                operation.UpdateStatus();
            Assert.That(operation.HasCompleted, Is.False);
            if (async)
                await operation.UpdateStatusAsync();
            else
                operation.UpdateStatus();

            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(transport.Requests, Has.Count.EqualTo(3));
            Assert.That(transport.Requests[0].Method, Is.EqualTo(RequestMethod.Delete));
            Assert.That(transport.Requests[1].Uri.ToUri().AbsoluteUri, Is.EqualTo(PollingUrl));
            Assert.That(transport.Requests[2].Uri.ToUri().AbsoluteUri, Is.EqualTo(PollingUrl));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task GetAndMissingApplicationResponses(bool async)
        {
            const string notFound = "{\"error\":{\"code\":\"NotFound\",\"message\":\"Missing\"}}";
            var transport = new MockTransport(
                new MockResponse(200).SetContent(ApplicationJson),
                new MockResponse(404).SetContent(notFound),
                new MockResponse(404).SetContent(notFound));
            VmApplicationCollection applications = GetApplications(CreateClient(transport));

            VmApplicationResource application = (async ? await applications.GetAsync("app") : applications.Get("app")).Value;
            Assert.That(application.Data.Name, Is.EqualTo("app"));
            Assert.That((async ? await applications.ExistsAsync("missing") : applications.Exists("missing")).Value, Is.False);
            Assert.That((async ? await applications.GetIfExistsAsync("missing") : applications.GetIfExists("missing")).HasValue, Is.False);
            Assert.That(transport.Requests, Has.Count.EqualTo(3));
            Assert.That(transport.Requests[0].Uri.ToUri().AbsolutePath, Is.EqualTo(ApplicationId));
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public async Task ListFollowsAbsoluteAndRelativeNextLinks(bool async, bool relative)
        {
            string path = MachineId + "/applications?api-version=2026-09-01&$skipToken=next";
            string nextLink = relative ? path : "https://management.azure.com" + path;
            var transport = new MockTransport(
                new MockResponse(200).SetContent("{\"value\":[" + ApplicationJson + "],\"nextLink\":" + JsonSerializer.Serialize(nextLink) + "}"),
                new MockResponse(200).SetContent("{\"value\":[" + ApplicationJson + "]}"));
            VmApplicationCollection applications = GetApplications(CreateClient(transport));
            int count = 0;

            if (async)
            {
                await foreach (VmApplicationResource application in applications.GetAllAsync(2, "first token"))
                {
                    Assert.That(application.Id.ToString(), Is.EqualTo(ApplicationId));
                    count++;
                }
            }
            else
            {
                foreach (VmApplicationResource application in applications.GetAll(2, "first token"))
                {
                    Assert.That(application.Id.ToString(), Is.EqualTo(ApplicationId));
                    count++;
                }
            }

            Assert.That(count, Is.EqualTo(2));
            Assert.That(transport.Requests, Has.Count.EqualTo(2));
            Assert.That(transport.Requests[0].Uri.ToUri().Query, Does.Contain("$top=2").And.Contain("$skipToken=first%20token"));
            Assert.That(transport.Requests[1].Uri.ToUri().PathAndQuery, Is.EqualTo(path));
        }

        private static ArmClient CreateClient(MockTransport transport)
        {
            var options = new ArmClientOptions { Transport = transport };
            options.Retry.MaxRetries = 0;
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }

        private static VmApplicationCollection GetApplications(ArmClient client)
            => client.GetHybridComputeMachineResource(new ResourceIdentifier(MachineId)).GetVmApplications();
    }
}
