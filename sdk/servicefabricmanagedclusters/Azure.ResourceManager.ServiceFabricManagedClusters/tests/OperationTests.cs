// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.ServiceFabricManagedClusters.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.ServiceFabricManagedClusters.Tests
{
    public class OperationTests
    {
        [TestCase(false)]
        [TestCase(true)]
        public async Task ReimageAllDisksSendsContentAndPollsLocation(bool isAsync)
        {
            const string subscriptionId = "00000000-0000-0000-0000-000000000000";
            const string pollingUri = "https://management.azure.com/operations/reimage";
            ResourceIdentifier id = ServiceFabricManagedNodeTypeResource.CreateResourceIdentifier(subscriptionId, "group", "cluster", "nodeType");
            int requestCount = 0;
            var transport = MockTransport.FromMessageCallback(message =>
            {
                if (requestCount++ == 0)
                {
                    Assert.That(message.Request.Method, Is.EqualTo(RequestMethod.Post));
                    Assert.That(message.Request.Uri.ToUri().AbsolutePath, Is.EqualTo(id + "/reimageAllDisks"));
                    Assert.That(message.Request.Uri.ToUri().Query, Is.EqualTo("?api-version=2026-09-01-preview"));
                    using var stream = new MemoryStream();
                    message.Request.Content.WriteTo(stream, CancellationToken.None);
                    using JsonDocument document = JsonDocument.Parse(stream.ToArray());
                    Assert.That(document.RootElement.GetProperty("nodes").GetArrayLength(), Is.EqualTo(1));
                    Assert.That(document.RootElement.GetProperty("nodes")[0].GetString(), Is.EqualTo("node1"));
                    Assert.That(document.RootElement.GetProperty("force").GetBoolean(), Is.False);
                    return new MockResponse(202).AddHeader("Location", pollingUri).AddHeader("Retry-After", "0");
                }

                Assert.That(message.Request.Method, Is.EqualTo(RequestMethod.Get));
                Assert.That(message.Request.Uri.ToUri().AbsoluteUri, Is.EqualTo(pollingUri + "?api-version=2026-09-01-preview"));
                return new MockResponse(200).SetContent("{\"status\":\"Succeeded\"}");
            });
            var client = new ArmClient(new MockCredential(), subscriptionId, new ArmClientOptions { Transport = transport });
            ServiceFabricManagedNodeTypeResource resource = client.GetServiceFabricManagedNodeTypeResource(id);
            var content = new ServiceFabricManagedNodeTypeReimageAllDisksContent(new[] { "node1" }) { IsForced = false };

            ArmOperation operation = isAsync
                ? await resource.ReimageAllDisksAsync(WaitUntil.Completed, content)
                : resource.ReimageAllDisks(WaitUntil.Completed, content);

            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(requestCount, Is.EqualTo(2));
        }
    }
}
