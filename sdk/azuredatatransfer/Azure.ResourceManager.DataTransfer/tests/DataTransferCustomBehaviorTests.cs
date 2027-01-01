// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.DataTransfer.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.DataTransfer.Tests
{
    [TestFixture]
    public class DataTransferCustomBehaviorTests
    {
        private const string SubscriptionId = "11111111-1111-1111-1111-111111111111";
        private const string ResourceGroupName = "test-rg";
        private const string PipelineName = "test-pipeline";
        private const string ConnectionName = "test-connection";
        private const string FlowName = "test-flow";

        private sealed class StaticTokenCredential : TokenCredential
        {
            public override AccessToken GetToken(TokenRequestContext requestContext, CancellationToken cancellationToken)
                => new AccessToken("fake-token", DateTimeOffset.UtcNow.AddHours(1));

            public override ValueTask<AccessToken> GetTokenAsync(TokenRequestContext requestContext, CancellationToken cancellationToken)
                => new ValueTask<AccessToken>(new AccessToken("fake-token", DateTimeOffset.UtcNow.AddHours(1)));
        }

        private static ArmClient CreateMockArmClient(MockTransport transport)
        {
            ArmClientOptions options = new ArmClientOptions
            {
                Transport = transport
            };
            return new ArmClient(new StaticTokenCredential(), SubscriptionId, options);
        }

        private static MockResponse CreateJsonResponse(int status, string json)
        {
            MockResponse response = new MockResponse(status);
            response.AddHeader("Content-Type", "application/json");
            response.SetContent(json);
            return response;
        }

        private static string ReadRequestBody(MockRequest request)
        {
            if (request.Content == null)
            {
                return null;
            }

            using MemoryStream stream = new MemoryStream();
            request.Content.WriteTo(stream, CancellationToken.None);
            return Encoding.UTF8.GetString(stream.ToArray());
        }

        [Test]
        public void AssemblyInfoDeclaresCorrectResourceProviderNamespace()
        {
            AzureResourceProviderNamespaceAttribute attr = typeof(DataTransferPipelineResource).Assembly
                .GetCustomAttribute<AzureResourceProviderNamespaceAttribute>();

            Assert.That(attr, Is.Not.Null);
            Assert.That(attr.ResourceProviderNamespace, Is.EqualTo("Microsoft.AzureDataTransfer"));
        }

        [Test]
        public void RenamedExtensibleEnumMembersPreserveWireValues()
        {
            Assert.That(DataClassType.Api.ToString(), Is.EqualTo("API"));
            Assert.That(DataClass.ApiSdk.ToString(), Is.EqualTo("ApiSDK"));
            Assert.That(FlowType.Api.ToString(), Is.EqualTo("API"));
            Assert.That(StreamProtocol.Rtp.ToString(), Is.EqualTo("RTP"));
            Assert.That(StreamProtocol.Srt.ToString(), Is.EqualTo("SRT"));
            Assert.That(StreamProtocol.Udp.ToString(), Is.EqualTo("UDP"));
            Assert.That(DataTransferDirection.Send.ToString(), Is.EqualTo("Send"));
            Assert.That(DataTransferDirection.Receive.ToString(), Is.EqualTo("Receive"));
        }

        [Test]
        public void SemanticTypesSerializeAndDeserializeCleanly()
        {
            Uri endpoint = new Uri("https://api.example.com/v1");
            RemoteEndpointSettings settings = new RemoteEndpointSettings(endpoint);
            BinaryData settingsData = ModelReaderWriter.Write(settings, ModelReaderWriterOptions.Json, AzureResourceManagerDataTransferContext.Default);
            RemoteEndpointSettings roundTrippedSettings = ModelReaderWriter.Read<RemoteEndpointSettings>(settingsData, ModelReaderWriterOptions.Json, AzureResourceManagerDataTransferContext.Default);
            Assert.That(roundTrippedSettings.Endpoint, Is.EqualTo(endpoint));

            ResourceIdentifier resourceId = new ResourceIdentifier($"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.AzureDataTransfer/pipelines/{PipelineName}");
            SelectedResourceInfo selected = new SelectedResourceInfo(resourceId)
            {
                Name = PipelineName,
                Location = AzureLocation.EastUS,
                SubscriptionName = "sub-name"
            };
            BinaryData selectedData = ModelReaderWriter.Write(selected, ModelReaderWriterOptions.Json, AzureResourceManagerDataTransferContext.Default);
            SelectedResourceInfo roundTrippedSelected = ModelReaderWriter.Read<SelectedResourceInfo>(selectedData, ModelReaderWriterOptions.Json, AzureResourceManagerDataTransferContext.Default);
            Assert.That(roundTrippedSelected.Id, Is.EqualTo(resourceId));
            Assert.That(roundTrippedSelected.Location, Is.EqualTo(AzureLocation.EastUS));

            ResourceIdentifier remoteFlowId = new ResourceIdentifier($"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.AzureDataTransfer/messagingTransferFlows/remote-flow");
            ResourceIdentifier eventHubId = new ResourceIdentifier($"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.EventHub/namespaces/ns1/eventhubs/eh1");
            MessagingTransferFlowProperties messagingProps = new MessagingTransferFlowProperties(
                PipelineName,
                TransferRole.Source,
                remoteFlowId,
                "fp1",
                eventHubId)
            {
                ConsumerGroup = "$Default"
            };
            BinaryData messagingData = ModelReaderWriter.Write(messagingProps, ModelReaderWriterOptions.Json, AzureResourceManagerDataTransferContext.Default);
            MessagingTransferFlowProperties roundTrippedMessaging = ModelReaderWriter.Read<MessagingTransferFlowProperties>(messagingData, ModelReaderWriterOptions.Json, AzureResourceManagerDataTransferContext.Default);
            Assert.That(roundTrippedMessaging.RemoteTransferFlowResourceId, Is.EqualTo(remoteFlowId));
            Assert.That(roundTrippedMessaging.MessagingDataResourceId, Is.EqualTo(eventHubId));
            Assert.That(roundTrippedMessaging.ConsumerGroup, Is.EqualTo("$Default"));
        }

        [Test]
        public void SourceAddressesPreserveNestedWireShape()
        {
            FlowProperties properties = new FlowProperties();
            properties.SourceAddresses.Add("192.0.2.1");

            BinaryData data = ModelReaderWriter.Write(properties, ModelReaderWriterOptions.Json, AzureResourceManagerDataTransferContext.Default);
            using (JsonDocument doc = JsonDocument.Parse(data))
            {
                JsonElement addresses = doc.RootElement.GetProperty("sourceAddresses").GetProperty("sourceAddresses");
                Assert.That(addresses.GetArrayLength(), Is.EqualTo(1));
                Assert.That(addresses[0].GetString(), Is.EqualTo("192.0.2.1"));
            }

            FlowProperties roundTripped = ModelReaderWriter.Read<FlowProperties>(data, ModelReaderWriterOptions.Json, AzureResourceManagerDataTransferContext.Default);
            Assert.That(roundTripped.SourceAddresses, Is.EqualTo(new[] { "192.0.2.1" }));

            PendingFlow pending = ModelReaderWriter.Read<PendingFlow>(data, ModelReaderWriterOptions.Json, AzureResourceManagerDataTransferContext.Default);
            Assert.That(pending.SourceAddresses, Is.EqualTo(new[] { "192.0.2.1" }));
        }

        [Test]
        public async Task PipelineGetFlowsByConnectionSerializesOptionalConnectionIds()
        {
            List<string> capturedBodies = new List<string>();
            ResourceIdentifier connId = DataTransferConnectionResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, ConnectionName);
            ResourceIdentifier flowId = DataTransferFlowResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, ConnectionName, FlowName);
            MockTransport transport = new MockTransport(request =>
            {
                Assert.That(request.Method, Is.EqualTo(RequestMethod.Post));
                Assert.That(request.Uri.Path, Does.EndWith($"/pipelines/{PipelineName}/listFlows"));
                capturedBodies.Add(ReadRequestBody(request));
                return CreateJsonResponse(200,
                    $"{{\"value\":[{{\"id\":\"{connId}\",\"flows\":[{{\"id\":\"{flowId}\",\"name\":\"{FlowName}\",\"type\":\"Microsoft.AzureDataTransfer/connections/flows\",\"location\":\"eastus\"}}]}}]}}");
            });

            ArmClient client = CreateMockArmClient(transport);
            DataTransferPipelineResource pipeline = client.GetDataTransferPipelineResource(
                DataTransferPipelineResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, PipelineName));

            // Unfiltered call sends no body
            Response<PipelineFlowsResult> unfiltered = await pipeline.GetFlowsByConnectionAsync();
            Assert.That(capturedBodies[0], Is.Null);
            Assert.That(unfiltered.Value.Value, Has.Count.EqualTo(1));
            Assert.That(unfiltered.Value.Value[0].Id, Is.EqualTo(connId));
            Assert.That(unfiltered.Value.Value[0].Flows, Has.Count.EqualTo(1));
            Assert.That(unfiltered.Value.Value[0].Flows[0].Id, Is.EqualTo(flowId));

            // Filtered call serializes {"value": [...]}
            Response<PipelineFlowsResult> filtered = pipeline.GetFlowsByConnection(new[] { connId });
            Assert.That(capturedBodies[1], Is.Not.Null);
            using (JsonDocument doc = JsonDocument.Parse(capturedBodies[1]))
            {
                JsonElement values = doc.RootElement.GetProperty("value");
                Assert.That(values.GetArrayLength(), Is.EqualTo(1));
                Assert.That(values[0].GetString(), Is.EqualTo(connId.ToString()));
            }
            Assert.That(filtered.Value.Value, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task PipelineGetTransferFlowsSerializesOptionalFilterAndDeserializesSummaries()
        {
            List<string> capturedBodies = new List<string>();
            string flowResourceId = $"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.AzureDataTransfer/storageTransferFlows/tf1";
            string remoteFlowResourceId = $"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.AzureDataTransfer/storageTransferFlows/tf2";
            string dataResourceId = $"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.Storage/storageAccounts/sa1";

            MockTransport transport = new MockTransport(request =>
            {
                Assert.That(request.Method, Is.EqualTo(RequestMethod.Post));
                Assert.That(request.Uri.Path, Does.EndWith($"/pipelines/{PipelineName}/listTransferFlows"));
                capturedBodies.Add(ReadRequestBody(request));
                return CreateJsonResponse(200,
                    $"{{\"value\":[{{\"id\":\"{flowResourceId}\",\"status\":\"Enabled\",\"flowProfileName\":\"fp1\",\"remoteTransferFlowResourceId\":\"{remoteFlowResourceId}\",\"dataResourceId\":\"{dataResourceId}\",\"dataClassType\":\"API\"}}]}}");
            });

            ArmClient client = CreateMockArmClient(transport);
            DataTransferPipelineResource pipeline = client.GetDataTransferPipelineResource(
                DataTransferPipelineResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, PipelineName));

            // Unfiltered async enumeration sends no body
            List<TransferFlowSummary> unfilteredItems = new List<TransferFlowSummary>();
            await foreach (TransferFlowSummary item in pipeline.GetTransferFlowsAsync())
            {
                unfilteredItems.Add(item);
            }
            Assert.That(capturedBodies[0], Is.Null);
            Assert.That(unfilteredItems, Has.Count.EqualTo(1));
            Assert.That(unfilteredItems[0].Id, Is.EqualTo(new ResourceIdentifier(flowResourceId)));
            Assert.That(unfilteredItems[0].RemoteTransferFlowResourceId, Is.EqualTo(new ResourceIdentifier(remoteFlowResourceId)));
            Assert.That(unfilteredItems[0].DataResourceId, Is.EqualTo(new ResourceIdentifier(dataResourceId)));
            Assert.That(unfilteredItems[0].DataClassType, Is.EqualTo(DataClassType.Api));

            // Filtered sync enumeration serializes {"flows": {"status": "Enabled", "dataClassTypes": ["API"]}}
            TransferFlowFilter filter = new TransferFlowFilter
            {
                Status = CommonTransferFlowStatus.Enabled
            };
            filter.DataClassTypes.Add(DataClassType.Api);
            List<TransferFlowSummary> filteredItems = pipeline.GetTransferFlows(filter).ToList();
            Assert.That(capturedBodies[1], Is.Not.Null);
            using (JsonDocument doc = JsonDocument.Parse(capturedBodies[1]))
            {
                JsonElement flows = doc.RootElement.GetProperty("flows");
                Assert.That(flows.GetProperty("status").GetString(), Is.EqualTo("Enabled"));
                Assert.That(flows.GetProperty("dataClassTypes")[0].GetString(), Is.EqualTo("API"));
            }
            Assert.That(filteredItems, Has.Count.EqualTo(1));
        }

        [TestCase(200)]
        [TestCase(202)]
        public async Task PipelineUpdateAndTagHelpersReturnTypedResource(int patchStatus)
        {
            ResourceIdentifier pipelineId = DataTransferPipelineResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, PipelineName);
            string currentTagsJson = "{\"existing\":\"1\"}";
            int resourceGets = 0;

            MockTransport transport = new MockTransport(request =>
            {
                if (request.Method == RequestMethod.Get && request.Uri.Path.Equals($"/subscriptions/{SubscriptionId}", StringComparison.OrdinalIgnoreCase))
                {
                    return CreateJsonResponse(200, $"{{\"id\":\"/subscriptions/{SubscriptionId}\",\"subscriptionId\":\"{SubscriptionId}\"}}");
                }

                if (request.Uri.Path.EndsWith("/providers/Microsoft.Resources", StringComparison.OrdinalIgnoreCase))
                {
                    return CreateJsonResponse(200, $"{{\"id\":\"/subscriptions/{SubscriptionId}/providers/Microsoft.Resources\",\"namespace\":\"Microsoft.Resources\",\"resourceTypes\":[]}}");
                }

                if (request.Method == RequestMethod.Get && request.Uri.Path.EndsWith($"/pipelines/{PipelineName}", StringComparison.OrdinalIgnoreCase))
                {
                    resourceGets++;
                    return CreateJsonResponse(200, $"{{\"id\":\"{pipelineId}\",\"name\":\"{PipelineName}\",\"type\":\"Microsoft.AzureDataTransfer/pipelines\",\"location\":\"eastus\",\"tags\":{currentTagsJson}}}");
                }

                if (request.Method == RequestMethod.Patch && request.Uri.Path.EndsWith($"/pipelines/{PipelineName}", StringComparison.OrdinalIgnoreCase))
                {
                    string body = ReadRequestBody(request);
                    using (JsonDocument doc = JsonDocument.Parse(body))
                    {
                        if (doc.RootElement.TryGetProperty("tags", out JsonElement tagsElement))
                        {
                            currentTagsJson = tagsElement.GetRawText();
                        }
                    }
                    MockResponse response = CreateJsonResponse(patchStatus, $"{{\"id\":\"{pipelineId}\",\"name\":\"{PipelineName}\",\"type\":\"Microsoft.AzureDataTransfer/pipelines\",\"location\":\"eastus\",\"tags\":{currentTagsJson}}}");
                    if (patchStatus == 202)
                    {
                        response.AddHeader("Location", request.Uri.ToString());
                        response.AddHeader("Retry-After", "0");
                    }
                    return response;
                }

                throw new InvalidOperationException($"Unexpected request: {request.Method} {request.Uri}");
            });

            ArmClient client = CreateMockArmClient(transport);
            DataTransferPipelineResource pipeline = client.GetDataTransferPipelineResource(pipelineId);

            ArmOperation<DataTransferPipelineResource> updateOp = await pipeline.UpdateAsync(WaitUntil.Completed, new DataTransferPipelinePatch
            {
                Tags = { ["updated"] = "yes" }
            });
            Assert.That(updateOp.HasValue, Is.True);
            Assert.That(updateOp.Value.Data.Tags["updated"], Is.EqualTo("yes"));
            Assert.That(resourceGets, Is.EqualTo(patchStatus == 202 ? 1 : 0));

            Response<DataTransferPipelineResource> added = await pipeline.AddTagAsync("added", "2");
            Assert.That(added.Value.Data.Tags["updated"], Is.EqualTo("yes"));
            Assert.That(added.Value.Data.Tags["added"], Is.EqualTo("2"));

            Response<DataTransferPipelineResource> replaced = pipeline.SetTags(new Dictionary<string, string> { ["only"] = "3" });
            Assert.That(replaced.Value.Data.Tags, Has.Count.EqualTo(1));
            Assert.That(replaced.Value.Data.Tags["only"], Is.EqualTo("3"));

            Response<DataTransferPipelineResource> removed = await pipeline.RemoveTagAsync("only");
            Assert.That(removed.Value.Data.Tags, Is.Empty);
        }

        [TestCase(200)]
        [TestCase(202)]
        public async Task ConnectionUpdateAndTagHelpersReturnTypedResource(int patchStatus)
        {
            ResourceIdentifier connectionId = DataTransferConnectionResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, ConnectionName);
            string currentTagsJson = "{\"env\":\"dev\"}";
            int resourceGets = 0;

            MockTransport transport = new MockTransport(request =>
            {
                if (request.Method == RequestMethod.Get && request.Uri.Path.Equals($"/subscriptions/{SubscriptionId}", StringComparison.OrdinalIgnoreCase))
                {
                    return CreateJsonResponse(200, $"{{\"id\":\"/subscriptions/{SubscriptionId}\",\"subscriptionId\":\"{SubscriptionId}\"}}");
                }

                if (request.Uri.Path.EndsWith("/providers/Microsoft.Resources", StringComparison.OrdinalIgnoreCase))
                {
                    return CreateJsonResponse(200, $"{{\"id\":\"/subscriptions/{SubscriptionId}/providers/Microsoft.Resources\",\"namespace\":\"Microsoft.Resources\",\"resourceTypes\":[]}}");
                }

                if (request.Method == RequestMethod.Get && request.Uri.Path.EndsWith($"/connections/{ConnectionName}", StringComparison.OrdinalIgnoreCase))
                {
                    resourceGets++;
                    return CreateJsonResponse(200, $"{{\"id\":\"{connectionId}\",\"name\":\"{ConnectionName}\",\"type\":\"Microsoft.AzureDataTransfer/connections\",\"location\":\"eastus\",\"tags\":{currentTagsJson}}}");
                }

                if (request.Method == RequestMethod.Patch && request.Uri.Path.EndsWith($"/connections/{ConnectionName}", StringComparison.OrdinalIgnoreCase))
                {
                    string body = ReadRequestBody(request);
                    using (JsonDocument doc = JsonDocument.Parse(body))
                    {
                        if (doc.RootElement.TryGetProperty("tags", out JsonElement tagsElement))
                        {
                            currentTagsJson = tagsElement.GetRawText();
                        }
                    }
                    MockResponse response = CreateJsonResponse(patchStatus, $"{{\"id\":\"{connectionId}\",\"name\":\"{ConnectionName}\",\"type\":\"Microsoft.AzureDataTransfer/connections\",\"location\":\"eastus\",\"tags\":{currentTagsJson}}}");
                    if (patchStatus == 202)
                    {
                        response.AddHeader("Location", request.Uri.ToString());
                        response.AddHeader("Retry-After", "0");
                    }
                    return response;
                }

                throw new InvalidOperationException($"Unexpected request: {request.Method} {request.Uri}");
            });

            ArmClient client = CreateMockArmClient(transport);
            DataTransferConnectionResource connection = client.GetDataTransferConnectionResource(connectionId);

            ArmOperation<DataTransferConnectionResource> updateOp = await connection.UpdateAsync(WaitUntil.Completed, new DataTransferConnectionPatch
            {
                Tags = { ["env"] = "prod" }
            });
            Assert.That(updateOp.HasValue, Is.True);
            Assert.That(updateOp.Value.Data.Tags["env"], Is.EqualTo("prod"));
            Assert.That(resourceGets, Is.EqualTo(patchStatus == 202 ? 1 : 0));

            Response<DataTransferConnectionResource> added = connection.AddTag("owner", "team");
            Assert.That(added.Value.Data.Tags["owner"], Is.EqualTo("team"));

            Response<DataTransferConnectionResource> removed = await connection.RemoveTagAsync("owner");
            Assert.That(removed.Value.Data.Tags.ContainsKey("owner"), Is.False);
        }

        [TestCase(200)]
        [TestCase(202)]
        public async Task FlowUpdateAndTagHelpersReturnTypedResource(int patchStatus)
        {
            ResourceIdentifier flowId = DataTransferFlowResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, ConnectionName, FlowName);
            string currentTagsJson = "{\"stage\":\"alpha\"}";
            int resourceGets = 0;

            MockTransport transport = new MockTransport(request =>
            {
                if (request.Method == RequestMethod.Get && request.Uri.Path.Equals($"/subscriptions/{SubscriptionId}", StringComparison.OrdinalIgnoreCase))
                {
                    return CreateJsonResponse(200, $"{{\"id\":\"/subscriptions/{SubscriptionId}\",\"subscriptionId\":\"{SubscriptionId}\"}}");
                }

                if (request.Uri.Path.EndsWith("/providers/Microsoft.Resources", StringComparison.OrdinalIgnoreCase))
                {
                    return CreateJsonResponse(200, $"{{\"id\":\"/subscriptions/{SubscriptionId}/providers/Microsoft.Resources\",\"namespace\":\"Microsoft.Resources\",\"resourceTypes\":[]}}");
                }

                if (request.Method == RequestMethod.Get && request.Uri.Path.EndsWith($"/connections/{ConnectionName}/flows/{FlowName}", StringComparison.OrdinalIgnoreCase))
                {
                    resourceGets++;
                    return CreateJsonResponse(200, $"{{\"id\":\"{flowId}\",\"name\":\"{FlowName}\",\"type\":\"Microsoft.AzureDataTransfer/connections/flows\",\"location\":\"eastus\",\"tags\":{currentTagsJson}}}");
                }

                if (request.Method == RequestMethod.Patch && request.Uri.Path.EndsWith($"/connections/{ConnectionName}/flows/{FlowName}", StringComparison.OrdinalIgnoreCase))
                {
                    string body = ReadRequestBody(request);
                    using (JsonDocument doc = JsonDocument.Parse(body))
                    {
                        if (doc.RootElement.TryGetProperty("tags", out JsonElement tagsElement))
                        {
                            currentTagsJson = tagsElement.GetRawText();
                        }
                    }
                    MockResponse response = CreateJsonResponse(patchStatus, $"{{\"id\":\"{flowId}\",\"name\":\"{FlowName}\",\"type\":\"Microsoft.AzureDataTransfer/connections/flows\",\"location\":\"eastus\",\"tags\":{currentTagsJson}}}");
                    if (patchStatus == 202)
                    {
                        response.AddHeader("Location", request.Uri.ToString());
                        response.AddHeader("Retry-After", "0");
                    }
                    return response;
                }

                throw new InvalidOperationException($"Unexpected request: {request.Method} {request.Uri}");
            });

            ArmClient client = CreateMockArmClient(transport);
            DataTransferFlowResource flow = client.GetDataTransferFlowResource(flowId);

            ArmOperation<DataTransferFlowResource> updateOp = flow.Update(WaitUntil.Completed, new DataTransferFlowPatch
            {
                Tags = { ["stage"] = "beta" }
            });
            Assert.That(updateOp.HasValue, Is.True);
            Assert.That(updateOp.Value.Data.Tags["stage"], Is.EqualTo("beta"));
            Assert.That(resourceGets, Is.EqualTo(patchStatus == 202 ? 1 : 0));

            Response<DataTransferFlowResource> setResult = await flow.SetTagsAsync(new Dictionary<string, string> { ["k"] = "v" });
            Assert.That(setResult.Value.Data.Tags, Has.Count.EqualTo(1));
            Assert.That(setResult.Value.Data.Tags["k"], Is.EqualTo("v"));
        }
    }
}
