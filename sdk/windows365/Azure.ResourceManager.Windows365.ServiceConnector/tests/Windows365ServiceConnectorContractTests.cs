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
using Azure.ResourceManager.Models;
using Azure.ResourceManager.Resources;
using Azure.ResourceManager.Windows365.ServiceConnector.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Windows365.ServiceConnector.Tests
{
    public class Windows365ServiceConnectorContractTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";
        private const string ResourceGroupName = "test-rg";
        private const string ConnectorName = "connector1";
        private const string ApiVersion = "2026-11-01-preview";
        private const string ResourceGroupId = "/subscriptions/" + SubscriptionId + "/resourceGroups/" + ResourceGroupName;
        private const string ConnectorId = ResourceGroupId + "/providers/Microsoft.Windows365/serviceConnectors/" + ConnectorName;
        private const string TargetResourceId = ResourceGroupId + "/providers/Microsoft.Storage/storageAccounts/targetsa";
        private const string IdentityId = ResourceGroupId + "/providers/Microsoft.ManagedIdentity/userAssignedIdentities/uami1";
        private static readonly Guid PrincipalId = Guid.Parse("11111111-2222-3333-4444-555555555555");
        private static readonly ModelReaderWriterOptions WireOptions = new ModelReaderWriterOptions("W");

        private static string CreateConnectorJson(string name = ConnectorName, string provisioningState = "Succeeded") =>
            "{" +
            "\"id\":\"" + ResourceGroupId + "/providers/Microsoft.Windows365/serviceConnectors/" + name + "\"," +
            "\"name\":\"" + name + "\"," +
            "\"type\":\"Microsoft.Windows365/serviceConnectors\"," +
            "\"location\":\"eastus\"," +
            "\"tags\":{\"env\":\"test\"}," +
            "\"identity\":{\"type\":\"UserAssigned\",\"userAssignedIdentities\":{\"" + IdentityId + "\":{\"principalId\":\"" + PrincipalId + "\",\"clientId\":\"66666666-7777-8888-9999-aaaaaaaaaaaa\"}}}," +
            "\"properties\":{" +
            "\"provisioningState\":\"" + provisioningState + "\"," +
            "\"targetResourceIdentityMappings\":[{\"targetResourceId\":\"" + TargetResourceId + "\",\"principalId\":\"" + PrincipalId + "\"}]" +
            "}" +
            "}";

        [Test]
        public void PatchOmitsPropertiesWhenMappingsAreNotSet()
        {
            var patch = new Windows365ServiceConnectorPatch();
            patch.Tags["env"] = "prod";

            using JsonDocument document = Write(patch);
            Assert.That(document.RootElement.GetProperty("tags").GetProperty("env").GetString(), Is.EqualTo("prod"));
            Assert.That(document.RootElement.TryGetProperty("properties", out _), Is.False);
            Assert.That(document.RootElement.TryGetProperty("identity", out _), Is.False);
        }

        [Test]
        public void PatchSerializesEmptyMappingsArrayWhenCleared()
        {
            var patch = new Windows365ServiceConnectorPatch();
            patch.TargetResourceIdentityMappings.Clear();

            using JsonDocument document = Write(patch);
            JsonElement properties = document.RootElement.GetProperty("properties");
            JsonElement mappings = properties.GetProperty("targetResourceIdentityMappings");
            Assert.That(mappings.ValueKind, Is.EqualTo(JsonValueKind.Array));
            Assert.That(mappings.GetArrayLength(), Is.EqualTo(0));
            Assert.That(document.RootElement.TryGetProperty("tags", out _), Is.False);
            Assert.That(document.RootElement.TryGetProperty("identity", out _), Is.False);

            var roundTrip = ModelReaderWriter.Read<Windows365ServiceConnectorPatch>(
                BinaryData.FromString(document.RootElement.GetRawText()),
                WireOptions,
                AzureResourceManagerWindows365ServiceConnectorContext.Default);
            Assert.That(roundTrip.TargetResourceIdentityMappings, Is.Empty);
        }

        [Test]
        public void PatchSerializesAndRoundTripsTargetResourceIdentityMappings()
        {
            var patch = new Windows365ServiceConnectorPatch();
            patch.TargetResourceIdentityMappings.Add(new TargetResourceIdentityMapping(new ResourceIdentifier(TargetResourceId), PrincipalId));

            using JsonDocument document = Write(patch);
            JsonElement mappings = document.RootElement.GetProperty("properties").GetProperty("targetResourceIdentityMappings");
            Assert.That(mappings.GetArrayLength(), Is.EqualTo(1));
            JsonElement first = mappings[0];
            Assert.That(first.GetProperty("targetResourceId").GetString(), Is.EqualTo(TargetResourceId));
            Assert.That(first.GetProperty("principalId").GetString(), Is.EqualTo(PrincipalId.ToString()));

            var roundTrip = ModelReaderWriter.Read<Windows365ServiceConnectorPatch>(
                BinaryData.FromString(document.RootElement.GetRawText()),
                WireOptions,
                AzureResourceManagerWindows365ServiceConnectorContext.Default);
            Assert.That(roundTrip.TargetResourceIdentityMappings, Has.Count.EqualTo(1));
            Assert.That(roundTrip.TargetResourceIdentityMappings[0].TargetResourceId, Is.EqualTo(new ResourceIdentifier(TargetResourceId)));
            Assert.That(roundTrip.TargetResourceIdentityMappings[0].PrincipalId, Is.EqualTo(PrincipalId));
        }

        [TestCase("UserAssigned", "UserAssigned")]
        [TestCase("SystemAssigned, UserAssigned", "SystemAssigned,UserAssigned")]
        public void IdentityOnlyPatchPreservesNullRemovalAndOmitsProperties(string identityType, string wireIdentityType)
        {
            var patch = new Windows365ServiceConnectorPatch
            {
                Identity = new ManagedServiceIdentity(new ManagedServiceIdentityType(identityType))
            };
            patch.Identity.UserAssignedIdentities[new ResourceIdentifier(IdentityId)] = null;
            patch.Identity.UserAssignedIdentities[new ResourceIdentifier(IdentityId + "-retained")] = new UserAssignedIdentity();

            using JsonDocument document = Write(patch);
            JsonElement identity = document.RootElement.GetProperty("identity");
            Assert.That(identity.GetProperty("type").GetString(), Is.EqualTo(wireIdentityType));
            JsonElement identities = identity.GetProperty("userAssignedIdentities");
            Assert.That(identities.GetProperty(IdentityId).ValueKind, Is.EqualTo(JsonValueKind.Null));
            Assert.That(identities.GetProperty(IdentityId + "-retained").EnumerateObject().MoveNext(), Is.False);
            Assert.That(document.RootElement.TryGetProperty("properties", out _), Is.False);
            Assert.That(document.RootElement.TryGetProperty("tags", out _), Is.False);
        }

        [Test]
        public void DataSerializationAndModelFactoryPreserveExpectedValues()
        {
            var mapping = ArmWindows365ServiceConnectorModelFactory.TargetResourceIdentityMapping(
                targetResourceId: new ResourceIdentifier(TargetResourceId),
                principalId: PrincipalId);
            var properties = ArmWindows365ServiceConnectorModelFactory.Windows365ServiceConnectorProperties(
                provisioningState: Windows365ServiceConnectorProvisioningState.Succeeded,
                targetResourceIdentityMappings: new[] { mapping });
            var data = ArmWindows365ServiceConnectorModelFactory.Windows365ServiceConnectorData(
                id: new ResourceIdentifier(ConnectorId),
                name: ConnectorName,
                resourceType: Windows365ServiceConnectorResource.ResourceType,
                tags: new Dictionary<string, string> { ["env"] = "test" },
                location: AzureLocation.EastUS,
                properties: properties);

            Assert.That(data.Id, Is.EqualTo(new ResourceIdentifier(ConnectorId)));
            Assert.That(data.ResourceType, Is.EqualTo(Windows365ServiceConnectorResource.ResourceType));
            Assert.That(data.Properties.ProvisioningState, Is.EqualTo(Windows365ServiceConnectorProvisioningState.Succeeded));
            Assert.That(data.Properties.TargetResourceIdentityMappings, Has.Count.EqualTo(1));
            Assert.That(data.Properties.TargetResourceIdentityMappings[0].PrincipalId, Is.EqualTo(PrincipalId));

            var patchFromFactory = ArmWindows365ServiceConnectorModelFactory.Windows365ServiceConnectorPatch(
                tags: new Dictionary<string, string> { ["env"] = "prod" },
                targetResourceIdentityMappings: new[] { mapping });
            Assert.That(patchFromFactory.Tags["env"], Is.EqualTo("prod"));
            Assert.That(patchFromFactory.TargetResourceIdentityMappings, Has.Count.EqualTo(1));
            Assert.That(patchFromFactory.TargetResourceIdentityMappings[0].TargetResourceId, Is.EqualTo(new ResourceIdentifier(TargetResourceId)));

            var deserialized = ModelReaderWriter.Read<Windows365ServiceConnectorData>(
                BinaryData.FromString(CreateConnectorJson()),
                WireOptions,
                AzureResourceManagerWindows365ServiceConnectorContext.Default);
            Assert.That(deserialized.Id, Is.EqualTo(new ResourceIdentifier(ConnectorId)));
            Assert.That(deserialized.Properties.ProvisioningState, Is.EqualTo(Windows365ServiceConnectorProvisioningState.Succeeded));
            Assert.That(deserialized.Properties.TargetResourceIdentityMappings, Has.Count.EqualTo(1));
            Assert.That(deserialized.Properties.TargetResourceIdentityMappings[0].TargetResourceId, Is.EqualTo(new ResourceIdentifier(TargetResourceId)));
            Assert.That(deserialized.Properties.TargetResourceIdentityMappings[0].PrincipalId, Is.EqualTo(PrincipalId));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task CreateOrUpdateSendsExpectedPutRequest(bool isAsync)
        {
            var transport = new MockTransport(request =>
            {
                Assert.That(request.Method, Is.EqualTo(RequestMethod.Put));
                Assert.That(request.Uri.ToUri().PathAndQuery, Is.EqualTo(ConnectorId + "?api-version=" + ApiVersion));

                using var stream = new MemoryStream();
                request.Content.WriteTo(stream, CancellationToken.None);
                using JsonDocument body = JsonDocument.Parse(stream.ToArray());
                Assert.That(body.RootElement.GetProperty("location").GetString(), Is.EqualTo("eastus"));
                JsonElement mappings = body.RootElement.GetProperty("properties").GetProperty("targetResourceIdentityMappings");
                Assert.That(mappings.GetArrayLength(), Is.EqualTo(1));
                Assert.That(mappings[0].GetProperty("targetResourceId").GetString(), Is.EqualTo(TargetResourceId));
                Assert.That(mappings[0].GetProperty("principalId").GetString(), Is.EqualTo(PrincipalId.ToString()));

                return new MockResponse(200).SetContent(CreateConnectorJson());
            });

            ResourceGroupResource resourceGroup = CreateClient(transport).GetResourceGroupResource(new ResourceIdentifier(ResourceGroupId));
            var input = new Windows365ServiceConnectorData(AzureLocation.EastUS)
            {
                Properties = new Windows365ServiceConnectorProperties()
            };
            input.Properties.TargetResourceIdentityMappings.Add(new TargetResourceIdentityMapping(new ResourceIdentifier(TargetResourceId), PrincipalId));

            ArmOperation<Windows365ServiceConnectorResource> operation = isAsync
                ? await resourceGroup.GetWindows365ServiceConnectors().CreateOrUpdateAsync(WaitUntil.Completed, ConnectorName, input)
                : resourceGroup.GetWindows365ServiceConnectors().CreateOrUpdate(WaitUntil.Completed, ConnectorName, input);

            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(operation.Value.Data.Id, Is.EqualTo(new ResourceIdentifier(ConnectorId)));
            Assert.That(operation.Value.Data.Properties.ProvisioningState, Is.EqualTo(Windows365ServiceConnectorProvisioningState.Succeeded));
            Assert.That(transport.Requests, Has.Count.EqualTo(1));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task GetExistsAndGetIfExistsHandleFoundAndNotFound(bool isAsync)
        {
            int call = 0;
            var transport = new MockTransport(request =>
            {
                Assert.That(request.Method, Is.EqualTo(RequestMethod.Get));
                Assert.That(request.Uri.ToUri().PathAndQuery, Is.EqualTo(ConnectorId + "?api-version=" + ApiVersion));
                call++;
                return call <= 2
                    ? new MockResponse(200).SetContent(CreateConnectorJson())
                    : new MockResponse(404).SetContent("{\"error\":{\"code\":\"ResourceNotFound\",\"message\":\"Not found\"}}");
            });

            ResourceGroupResource resourceGroup = CreateClient(transport).GetResourceGroupResource(new ResourceIdentifier(ResourceGroupId));
            Windows365ServiceConnectorCollection collection = resourceGroup.GetWindows365ServiceConnectors();

            Response<Windows365ServiceConnectorResource> getResponse = isAsync
                ? await resourceGroup.GetWindows365ServiceConnectorAsync(ConnectorName)
                : resourceGroup.GetWindows365ServiceConnector(ConnectorName);
            Assert.That(getResponse.Value.Data.Name, Is.EqualTo(ConnectorName));

            Response<bool> existsTrue = isAsync
                ? await collection.ExistsAsync(ConnectorName)
                : collection.Exists(ConnectorName);
            Assert.That(existsTrue.Value, Is.True);

            NullableResponse<Windows365ServiceConnectorResource> notFound = isAsync
                ? await collection.GetIfExistsAsync(ConnectorName)
                : collection.GetIfExists(ConnectorName);
            Assert.That(notFound.HasValue, Is.False);
            Assert.That(transport.Requests, Has.Count.EqualTo(3));
        }

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(true, true)]
        public async Task UpdateDistinguishesOmittedFromClearedMappings(bool isAsync, bool clearMappings)
        {
            var transport = new MockTransport(request =>
            {
                Assert.That(request.Method, Is.EqualTo(RequestMethod.Patch));
                Assert.That(request.Uri.ToUri().PathAndQuery, Is.EqualTo(ConnectorId + "?api-version=" + ApiVersion));

                using var stream = new MemoryStream();
                request.Content.WriteTo(stream, CancellationToken.None);
                using JsonDocument body = JsonDocument.Parse(stream.ToArray());

                if (clearMappings)
                {
                    JsonElement mappings = body.RootElement.GetProperty("properties").GetProperty("targetResourceIdentityMappings");
                    Assert.That(mappings.ValueKind, Is.EqualTo(JsonValueKind.Array));
                    Assert.That(mappings.GetArrayLength(), Is.EqualTo(0));
                }
                else
                {
                    Assert.That(body.RootElement.GetProperty("tags").GetProperty("env").GetString(), Is.EqualTo("updated"));
                    Assert.That(body.RootElement.TryGetProperty("properties", out _), Is.False);
                }

                return new MockResponse(200).SetContent(CreateConnectorJson());
            });

            Windows365ServiceConnectorResource connector = CreateClient(transport)
                .GetWindows365ServiceConnectorResource(Windows365ServiceConnectorResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, ConnectorName));

            var patch = new Windows365ServiceConnectorPatch();
            if (clearMappings)
            {
                patch.TargetResourceIdentityMappings.Clear();
            }
            else
            {
                patch.Tags["env"] = "updated";
            }

            Response<Windows365ServiceConnectorResource> response = isAsync
                ? await connector.UpdateAsync(patch)
                : connector.Update(patch);

            Assert.That(response.Value.Data.Id, Is.EqualTo(new ResourceIdentifier(ConnectorId)));
            Assert.That(transport.Requests, Has.Count.EqualTo(1));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task DeleteSendsExpectedDeleteRequest(bool isAsync)
        {
            var transport = new MockTransport(request =>
            {
                Assert.That(request.Method, Is.EqualTo(RequestMethod.Delete));
                Assert.That(request.Uri.ToUri().PathAndQuery, Is.EqualTo(ConnectorId + "?api-version=" + ApiVersion));
                return new MockResponse(200);
            });

            Windows365ServiceConnectorResource connector = CreateClient(transport)
                .GetWindows365ServiceConnectorResource(new ResourceIdentifier(ConnectorId));

            ArmOperation operation = isAsync
                ? await connector.DeleteAsync(WaitUntil.Completed)
                : connector.Delete(WaitUntil.Completed);

            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(transport.Requests, Has.Count.EqualTo(1));
        }

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(true, true)]
        public async Task ListOperationsFollowNextLink(bool isAsync, bool bySubscription)
        {
            string expectedPath = bySubscription
                ? "/subscriptions/" + SubscriptionId + "/providers/Microsoft.Windows365/serviceConnectors"
                : ResourceGroupId + "/providers/Microsoft.Windows365/serviceConnectors";
            int page = 0;

            var transport = new MockTransport(request =>
            {
                Assert.That(request.Method, Is.EqualTo(RequestMethod.Get));
                Assert.That(request.Uri.ToUri().AbsolutePath, Is.EqualTo(expectedPath));
                Assert.That(request.Uri.ToUri().Query, Does.Contain("api-version=" + ApiVersion));
                page++;
                if (page == 2)
                {
                    Assert.That(request.Uri.ToUri().Query, Does.Contain("skiptoken=next"));
                }

                string nextLink = page == 1
                    ? ",\"nextLink\":\"https://management.azure.com" + expectedPath + "?api-version=" + ApiVersion + "&skiptoken=next\""
                    : string.Empty;
                return new MockResponse(200).SetContent("{\"value\":[" + CreateConnectorJson("connector" + page) + "]" + nextLink + "}");
            });

            ArmClient client = CreateClient(transport);
            var names = new List<string>();

            if (bySubscription)
            {
                SubscriptionResource subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
                if (isAsync)
                {
                    await foreach (Windows365ServiceConnectorResource item in subscription.GetWindows365ServiceConnectorsAsync())
                    {
                        names.Add(item.Data.Name);
                    }
                }
                else
                {
                    foreach (Windows365ServiceConnectorResource item in subscription.GetWindows365ServiceConnectors())
                    {
                        names.Add(item.Data.Name);
                    }
                }
            }
            else
            {
                ResourceGroupResource resourceGroup = client.GetResourceGroupResource(new ResourceIdentifier(ResourceGroupId));
                if (isAsync)
                {
                    await foreach (Windows365ServiceConnectorResource item in resourceGroup.GetWindows365ServiceConnectors().GetAllAsync())
                    {
                        names.Add(item.Data.Name);
                    }
                }
                else
                {
                    foreach (Windows365ServiceConnectorResource item in resourceGroup.GetWindows365ServiceConnectors().GetAll())
                    {
                        names.Add(item.Data.Name);
                    }
                }
            }

            Assert.That(names, Is.EqualTo(new[] { "connector1", "connector2" }));
            Assert.That(transport.Requests, Has.Count.EqualTo(2));
        }

        private static JsonDocument Write(Windows365ServiceConnectorPatch patch) => JsonDocument.Parse(
            ModelReaderWriter.Write(patch, WireOptions, AzureResourceManagerWindows365ServiceConnectorContext.Default));

        private static ArmClient CreateClient(MockTransport transport)
        {
            var options = new ArmClientOptions { Transport = transport };
            options.Retry.MaxRetries = 0;
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }
    }
}
