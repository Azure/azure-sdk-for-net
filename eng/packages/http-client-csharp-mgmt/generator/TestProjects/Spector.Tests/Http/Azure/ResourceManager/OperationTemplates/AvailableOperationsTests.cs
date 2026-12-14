// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.Threading.Tasks;
using Azure.ResourceManager.Resources;
using Azure.ResourceManager.Resources.Models;
using NUnit.Framework;

namespace TestProjects.Spector.Tests.Http.Azure.ResourceManager.OperationTemplates
{
    public class AvailableOperationsTests : OperationTemplatesTestBase
    {
        [SpectorTest]
        public Task ListAvailableOperations() => Test(async host =>
        {
            var requests = new RequestRecorder();
            // ARM operations are supplied by the shared ResourceManager client, not the generated package.
            var client = GetClient(host, requests, configureOperationsApiVersion: true);
            var subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
            var operations = new List<ArmRestApi>();
            await foreach (var operation in subscription.GetArmRestApis("Azure.ResourceManager.OperationTemplates").GetAllAsync())
            {
                operations.Add(operation);
            }

            Assert.That(requests.Count, Is.EqualTo(1));
            requests.AssertRequest(0, "GET", "/providers/Azure.ResourceManager.OperationTemplates/operations", "");
            Assert.That(operations, Has.Count.EqualTo(1));
            Assert.That(operations[0].Name, Is.EqualTo("Microsoft.Compute/virtualMachines/write"));
            Assert.That(operations[0].Origin, Is.EqualTo("user,system"));
            Assert.That(operations[0].Provider, Is.EqualTo("Microsoft Compute"));
            Assert.That(operations[0].Resource, Is.EqualTo("Virtual Machines"));
            Assert.That(operations[0].Operation, Is.EqualTo("Create or Update Virtual Machine."));
            Assert.That(operations[0].Description, Is.EqualTo("Add or modify virtual machines."));
        });
    }
}
