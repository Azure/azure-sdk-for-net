// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.HorizonDB.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.HorizonDB.Tests
{
    [TestFixture]
    [Parallelizable(ParallelScope.All)]
    public class HorizonDBRegressionTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";

        [Test]
        public void SourceClusterLocationPreservesWireValue()
        {
            var properties = new HorizonDBClusterProperties { CreationSourceClusterLocation = AzureLocation.WestUS2 };
            AzureLocation? location = properties.CreationSourceClusterLocation;
            Assert.That(location, Is.EqualTo(AzureLocation.WestUS2));
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(properties, new ModelReaderWriterOptions("W")));
            Assert.That(json.RootElement.GetProperty("creationSourceClusterLocation").GetString(), Is.EqualTo("westus2"));
            var roundTrip = ModelReaderWriter.Read<HorizonDBClusterProperties>(BinaryData.FromString("{\"creationSourceClusterLocation\":\"future-region\"}"));
            Assert.That(roundTrip.CreationSourceClusterLocation, Is.EqualTo(new AzureLocation("future-region")));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task NamedAuthenticationPagingPreservesRoute(bool async)
        {
            var response = new MockResponse(200);
            response.SetContent("{\"value\":[]}");
            var transport = new MockTransport(response);
            var cluster = CreateClient(transport).GetHorizonDBClusterResource(
                HorizonDBClusterResource.CreateResourceIdentifier(SubscriptionId, "rg", "cluster"));
            if (async)
            {
                await foreach (var item in cluster.GetHorizonDBAuthenticationsAsync())
                {
                    Assert.Fail("Expected an empty authentication listing.");
                }
            }
            else
            {
                Assert.That(cluster.GetHorizonDBAuthentications(), Is.Empty);
            }
            Assert.That(transport.Requests.Single().Uri.ToUri().AbsolutePath, Is.EqualTo(
                $"/subscriptions/{SubscriptionId}/resourceGroups/rg/providers/Microsoft.HorizonDb/clusters/cluster/authentications"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task DownloadUriPreservesActionRoute(bool async)
        {
            var response = new MockResponse(200);
            response.SetContent("{\"downloadUri\":\"https://example.com/log\",\"expiresAtUtc\":\"2026-12-10T00:00:00Z\"}");
            var transport = new MockTransport(response);
            var logFile = CreateClient(transport).GetHorizonDBLogFileResource(
                HorizonDBLogFileResource.CreateResourceIdentifier(SubscriptionId, "rg", "cluster", "log"));
            var result = async ? await logFile.GetDownloadUriAsync() : logFile.GetDownloadUri();
            Assert.That(result.Value.DownloadUri, Is.EqualTo(new Uri("https://example.com/log")));
            Assert.That(transport.Requests.Single().Uri.ToUri().AbsolutePath, Does.EndWith("/logFiles/log/listDownloadUrls"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task ActivateIdentityPreservesETagHeader(bool async)
        {
            var response = new MockResponse(200);
            response.SetContent("{}");
            var transport = new MockTransport(response);
            var destination = CreateClient(transport).GetChangeDataCaptureDestinationResource(
                ChangeDataCaptureDestinationResource.CreateResourceIdentifier(SubscriptionId, "rg", "cluster", "destination"));
            var identity = ChangeDataCaptureIdentityAssignmentResource.CreateResourceIdentifier(SubscriptionId, "rg", "cluster", "destination", "assignment");
            var content = new HorizonDBActivateChangeDataCaptureIdentityContent(identity);
            var tag = new ETag("\"destination-version\"");
            if (async)
            {
                await destination.ActivateIdentityAsync(WaitUntil.Started, tag, content);
            }
            else
            {
                destination.ActivateIdentity(WaitUntil.Started, tag, content);
            }
            var request = transport.Requests.Single();
            Assert.That(request.Headers.TryGetValue("If-Match", out string header), Is.True);
            Assert.That(header, Is.EqualTo(tag.ToString()));
            Assert.That(request.Uri.ToUri().AbsolutePath, Does.EndWith("/changeDataCaptureDestinations/destination/activateIdentity"));
        }

        [Test]
        public void AdministratorContentPropertiesPreserveWireShape()
        {
            var content = new MicrosoftEntraAdministratorContent(
                new MicrosoftEntraAdministratorContentProperties("administrator", HorizonDBPrincipalType.User));
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(content, new ModelReaderWriterOptions("W")));
            Assert.That(json.RootElement.GetProperty("properties").GetProperty("principalType").GetString(), Is.EqualTo("User"));
        }

        [TestCase("Provisioned")]
        [TestCase("FutureComputeModel")]
        public void CapabilityDiscriminatorIsPubliclyReadableAndRoundTrips(string type)
        {
            var capability = ModelReaderWriter.Read<HorizonDBComputeModelCapability>(BinaryData.FromString($"{{\"type\":\"{type}\"}}"));

            Assert.That(capability.Type.ToString(), Is.EqualTo(type));
            Assert.That(typeof(HorizonDBComputeModelCapability).GetProperty(nameof(HorizonDBComputeModelCapability.Type)).GetSetMethod(), Is.Null);
            if (type == "Provisioned")
            {
                Assert.That(capability, Is.InstanceOf<HorizonDBProvisionedComputeModelCapability>());
            }
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(capability));
            Assert.That(json.RootElement.GetProperty("type").GetString(), Is.EqualTo(type));
        }

        [Test]
        public void CapabilityFactoryInitializesKnownDiscriminator()
        {
            var capability = ArmHorizonDBModelFactory.HorizonDBProvisionedComputeModelCapability();
            Assert.That(capability.Type, Is.EqualTo(PoolComputeModelType.Provisioned));
        }

        [TestCase("00000000-0000-4000-8000-000000000001")]
        [TestCase("future-opaque-stream-id")]
        public void LogicalStreamIdPreservesStringContract(string logicalStreamId)
        {
            var model = ArmHorizonDBModelFactory.ChangeDataCaptureConfigurationProperties(
                databaseName: "database",
                usageProfile: ChangeDataCaptureUsageProfile.Mirroring,
                destinationResourceId: new ResourceIdentifier($"/subscriptions/{SubscriptionId}/resourceGroups/rg/providers/Microsoft.Fabric/capacities/capacity"),
                logicalStreamId: logicalStreamId,
                desiredState: ChangeDataCaptureDesiredState.Enabled,
                effectiveState: ChangeDataCaptureEffectiveState.Enabled);
            string publishedValue = model.LogicalStreamId;
            Assert.That(publishedValue, Is.EqualTo(logicalStreamId));

            var roundTrip = ModelReaderWriter.Read<ChangeDataCaptureConfigurationProperties>(ModelReaderWriter.Write(model));
            Assert.That(roundTrip.LogicalStreamId, Is.EqualTo(logicalStreamId));
        }

        private static ArmClient CreateClient(MockTransport transport)
            => new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = transport });
    }
}
