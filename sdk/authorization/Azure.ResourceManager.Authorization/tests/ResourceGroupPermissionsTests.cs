// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Linq;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Resources;
using NUnit.Framework;

namespace Azure.ResourceManager.Authorization.Tests
{
    public class ResourceGroupPermissionsTests
    {
        [TestCase(false, "")]
        [TestCase(true, "")]
        [TestCase(false, "/gateway")]
        [TestCase(true, "/gateway")]
        public async Task PermissionsRequestPreservesEndpointPath(bool async, string endpointPath)
        {
            var transport = new MockTransport(new MockResponse(200).SetContent("{\"value\":[]}"));
            var options = new ArmClientOptions
            {
                Environment = new ArmEnvironment(new Uri($"https://example.test{endpointPath}"), "https://example.test"),
                Transport = transport
            };
            var client = new ArmClient(new MockCredential(), "00000000-0000-0000-0000-000000000001", options);
            ResourceGroupResource resourceGroup = client.GetResourceGroupResource(new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/group"));

            if (async)
            {
                await foreach (var item in resourceGroup.GetAzurePermissionsForResourcesAsync("Microsoft.Example", "parents/parent", "widgets", "name"))
                {
                }
            }
            else
            {
                _ = resourceGroup.GetAzurePermissionsForResources("Microsoft.Example", "parents/parent", "widgets", "name").ToArray();
            }

            Assert.That(transport.Requests, Has.Count.EqualTo(1));
            Assert.That(transport.Requests[0].Uri.ToUri().AbsolutePath, Is.EqualTo($"{endpointPath}/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/group/providers/Microsoft.Example/parents/parent/widgets/name/providers/Microsoft.Authorization/permissions"));
        }
    }
}
