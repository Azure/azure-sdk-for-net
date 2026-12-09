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
using Azure.ResourceManager.Resources;
using NUnit.Framework;

namespace Azure.ResourceManager.HorizonDB.Tests
{
    [TestFixture]
    [Parallelizable(ParallelScope.All)]
    public class HorizonDBRegressionTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";

        [TestCase(false)]
        [TestCase(true)]
        public async Task RegionalCapabilityUsesCompleteIdentifier(bool async)
        {
            string expectedPath = $"/subscriptions/{SubscriptionId}/providers/Microsoft.HorizonDb/locations/westus2/capabilities/default";
            var response = new MockResponse(200);
            response.SetContent($"{{\"id\":\"{expectedPath}\",\"name\":\"default\",\"type\":\"Microsoft.HorizonDb/locations/capabilities\"}}");
            var transport = new MockTransport(response);
            var client = CreateClient(transport);
            var subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
            var capability = subscription.GetHorizonDBCapability(AzureLocation.WestUS2);
            Assert.That(capability.Id.ToString(), Is.EqualTo(expectedPath));
            if (async)
            {
                await capability.GetAsync();
            }
            else
            {
                capability.Get();
            }
            Assert.That(transport.Requests.Single().Uri.ToUri().AbsolutePath, Is.EqualTo(expectedPath));
        }

        [Test]
        public void DesignatedPoolGetterToleratesMissingWrapper()
        {
            Assert.That(new HorizonDBClusterProperties().DesignatedPoolResourceId, Is.Null);
            Assert.That(ArmHorizonDBModelFactory.HorizonDBClusterProperties().DesignatedPoolResourceId, Is.Null);
            Assert.That(ModelReaderWriter.Read<HorizonDBClusterProperties>(BinaryData.FromString("{}")).DesignatedPoolResourceId, Is.Null);

            var id = HorizonDBPoolResource.CreateResourceIdentifier(SubscriptionId, "rg", "cluster", "pool");
            Assert.That(ArmHorizonDBModelFactory.HorizonDBClusterProperties(designatedPoolResourceId: id).DesignatedPoolResourceId, Is.EqualTo(id));
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public void NullMaintenanceOmitsEmptyWrapper(bool previouslyAssigned, bool useFactory)
        {
            HorizonDBScheduledMaintenanceManagementType? maintenanceType =
                previouslyAssigned ? HorizonDBScheduledMaintenanceManagementType.System : default(HorizonDBScheduledMaintenanceManagementType?);
            var patch = useFactory
                ? ArmHorizonDBModelFactory.HorizonDBPoolPatchProperties(nodeCount: 2, maintenanceManagementType: maintenanceType)
                : new HorizonDBPoolPatchProperties { NodeCount = 2, MaintenanceManagementType = maintenanceType };
            using var initial = JsonDocument.Parse(ModelReaderWriter.Write(patch, new ModelReaderWriterOptions("W")));
            if (previouslyAssigned)
            {
                Assert.That(initial.RootElement.GetProperty("scheduledMaintenance").GetProperty("maintenanceManagementType").GetString(), Is.EqualTo("System"));
            }
            else
            {
                Assert.That(initial.RootElement.TryGetProperty("scheduledMaintenance", out _), Is.False);
            }

            patch.MaintenanceManagementType = null;
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(patch, new ModelReaderWriterOptions("W")));
            Assert.That(json.RootElement.TryGetProperty("scheduledMaintenance", out _), Is.False);
            Assert.That(json.RootElement.GetProperty("nodeCount").GetInt32(), Is.EqualTo(2));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ConfigurationPatchExposesDesiredState(bool useFactory)
        {
            var patch = useFactory
                ? ArmHorizonDBModelFactory.ChangeDataCaptureConfigurationPatch(desiredState: ChangeDataCaptureDesiredState.Enabled)
                : new ChangeDataCaptureConfigurationPatch { DesiredState = ChangeDataCaptureDesiredState.Enabled };
            var roundTrip = AssertPatchStateRoundTrip(patch, "desiredState");
            Assert.That(roundTrip.DesiredState, Is.EqualTo(ChangeDataCaptureDesiredState.Enabled));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void DestinationPatchExposesDesiredState(bool useFactory)
        {
            var patch = useFactory
                ? ArmHorizonDBModelFactory.ChangeDataCaptureDestinationPatch(desiredState: ChangeDataCaptureDesiredState.Enabled)
                : new ChangeDataCaptureDestinationPatch { DesiredState = ChangeDataCaptureDesiredState.Enabled };
            var roundTrip = AssertPatchStateRoundTrip(patch, "desiredState");
            Assert.That(roundTrip.DesiredState, Is.EqualTo(ChangeDataCaptureDesiredState.Enabled));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void EntraAuthenticationPatchExposesState(bool useFactory)
        {
            var patch = useFactory
                ? ArmHorizonDBModelFactory.MicrosoftEntraAuthenticationPatch(state: HorizonDBAuthenticationState.Enabled)
                : new MicrosoftEntraAuthenticationPatch { State = HorizonDBAuthenticationState.Enabled };
            var roundTrip = AssertPatchStateRoundTrip(patch, "state");
            Assert.That(roundTrip.State, Is.EqualTo(HorizonDBAuthenticationState.Enabled));
        }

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

        [Test]
        public void ClearingMaintenancePreservesUnknownWrapperProperties()
        {
            var patch = ModelReaderWriter.Read<HorizonDBPoolPatchProperties>(BinaryData.FromString(
                "{\"nodeCount\":2,\"scheduledMaintenance\":{\"maintenanceManagementType\":\"System\",\"futureSetting\":true}}"));
            patch.MaintenanceManagementType = null;

            using var json = JsonDocument.Parse(ModelReaderWriter.Write(patch));
            Assert.That(json.RootElement.GetProperty("nodeCount").GetInt32(), Is.EqualTo(2));
            Assert.That(json.RootElement.GetProperty("scheduledMaintenance").GetProperty("futureSetting").GetBoolean(), Is.True);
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

        private static T AssertPatchStateRoundTrip<T>(T patch, string propertyName)
        {
            var data = ModelReaderWriter.Write(patch, new ModelReaderWriterOptions("W"));
            using var json = JsonDocument.Parse(data);
            var properties = json.RootElement.GetProperty("properties");
            Assert.That(properties.EnumerateObject().Select(p => p.Name), Is.EqualTo(new[] { propertyName }));
            Assert.That(properties.GetProperty(propertyName).GetString(), Is.EqualTo("Enabled"));
            return ModelReaderWriter.Read<T>(data);
        }
    }
}
