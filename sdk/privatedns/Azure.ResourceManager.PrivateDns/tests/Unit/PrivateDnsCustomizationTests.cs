// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.PrivateDns.Models;
using Azure.ResourceManager.Resources;
using NUnit.Framework;

namespace Azure.ResourceManager.PrivateDns.Tests
{
    public class PrivateDnsCustomizationTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";
        private const string ProfileId = "/subscriptions/" + SubscriptionId + "/resourceGroups/test/providers/Microsoft.Network/privateTrafficManagerProfiles/profile";

        [Test]
        public void RecordPropertiesRoundTrip()
        {
            var record = new PrivateDnsARecordData { TrafficManagementProfileId = new ResourceIdentifier(ProfileId) };
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(record));
            Assert.AreEqual(ProfileId, json.RootElement.GetProperty("properties").GetProperty("trafficManagementProfile").GetProperty("id").GetString());

            var response = ModelReaderWriter.Read<PrivateDnsARecordData>(BinaryData.FromString("{\"properties\":{\"trafficManagementProfile\":{\"id\":\"" + ProfileId + "\"},\"provisioningState\":\"Succeeded\"}}"));
            Assert.AreEqual(ProfileId, response.TrafficManagementProfileId.ToString());
            Assert.AreEqual(PrivateDnsProvisioningState.Succeeded, response.ProvisioningState);
            Assert.IsNull(new PrivateDnsARecordData().ProvisioningState);
        }

        [TestCase("{}")]
        [TestCase("{\"properties\":null}")]
        [TestCase("{\"properties\":{}}")]
        [TestCase("{\"properties\":{\"privateDnsResourceReferences\":null}}")]
        public void MissingResourceReferencesRemainMutableAndRoundTrip(string json)
        {
            var result = ModelReaderWriter.Read<PrivateDnsResourceReferenceResult>(BinaryData.FromString(json));
            Assert.IsEmpty(result.PrivateDnsResourceReferences);
            result.PrivateDnsResourceReferences.Add(ArmPrivateDnsModelFactory.PrivateDnsResourceReference(targetResourceId: new ResourceIdentifier(ProfileId)));

            var roundTrip = ModelReaderWriter.Read<PrivateDnsResourceReferenceResult>(ModelReaderWriter.Write(result));
            Assert.AreEqual(ProfileId, roundTrip.PrivateDnsResourceReferences[0].TargetResourceId.ToString());
        }

        [Test]
        public void ModelFactoryResourceReferencesAreEmptyAndIndependent()
        {
            var first = ArmPrivateDnsModelFactory.PrivateDnsResourceReferenceResult();
            var second = ArmPrivateDnsModelFactory.PrivateDnsResourceReferenceResult();
            Assert.IsEmpty(first.PrivateDnsResourceReferences);
            first.PrivateDnsResourceReferences.Add(ArmPrivateDnsModelFactory.PrivateDnsResourceReference());
            Assert.IsEmpty(second.PrivateDnsResourceReferences);
        }

        [TestCase(false, 200)]
        [TestCase(true, 200)]
        [TestCase(false, 400)]
        [TestCase(true, 400)]
        [TestCase(false, 0)]
        [TestCase(true, 0)]
        public async Task LookupDisposesRequestAndPreservesResponse(bool isAsync, int status)
        {
            var response = new MockResponse(status == 0 ? 200 : status);
            response.SetContent("{}");
            var transport = new MockTransport(_ => status == 0 ? throw new OperationCanceledException() : response);
            var options = new ArmClientOptions { Transport = transport };
            options.Retry.MaxRetries = 0;
            var client = new ArmClient(new MockCredential(), SubscriptionId, options);
            var subscription = client.GetSubscriptionResource(new ResourceIdentifier("/subscriptions/" + SubscriptionId));
            var content = new PrivateDnsResourceReferenceContent();
            Func<Task<Response<PrivateDnsResourceReferenceResult>>> invoke = async () => isAsync
                ? await subscription.GetPrivateDnsResourceReferencesByTargetResourcesAsync(content)
                : subscription.GetPrivateDnsResourceReferencesByTargetResources(content);

            if (status == 0)
            {
                Assert.ThrowsAsync<OperationCanceledException>(async () => await invoke());
            }
            else if (status == 400)
            {
                Assert.ThrowsAsync<RequestFailedException>(async () => await invoke());
            }
            else
            {
                var result = await invoke();
                Assert.AreSame(response, result.GetRawResponse());
                Assert.IsFalse(response.IsDisposed);
                Assert.IsEmpty(result.Value.PrivateDnsResourceReferences);
                result.GetRawResponse().Dispose();
                Assert.IsTrue(response.IsDisposed);
            }
            Assert.IsTrue(transport.SingleRequest.IsDisposed);
        }
    }
}
