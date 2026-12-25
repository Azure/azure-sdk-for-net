// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Azure.Core;
using Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.DeviceRegistry.SoftwareUpdate.Tests
{
    [TestFixture]
    public class UpdateInstanceModelTests
    {
        [Test]
        public void AssemblyHasCorrectAzureResourceProviderNamespaceAttribute()
        {
            var attributes = typeof(UpdateInstanceResource).Assembly
                .GetCustomAttributes<AzureResourceProviderNamespaceAttribute>()
                .Select(a => a.ResourceProviderNamespace)
                .ToArray();

            Assert.That(attributes, Is.EqualTo(new[] { "Microsoft.DeviceUpdate" }));
        }

        [Test]
        public void ModelFactoryCreatesExpectedModels()
        {
            ResourceIdentifier id = UpdateInstanceResource.CreateResourceIdentifier(
                "00000000-0000-0000-0000-000000000000", "rg", "inst");
            ResourceIdentifier nsId = new ResourceIdentifier(
                "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.DeviceRegistry/namespaces/ns");

            AccountLinking linking = ArmDeviceRegistrySoftwareUpdateModelFactory.AccountLinking(nsId, AccountLinkingState.Succeeded);
            UpdateInstanceProperties props = ArmDeviceRegistrySoftwareUpdateModelFactory.UpdateInstanceProperties(
                UpdateInstanceProvisioningState.Succeeded,
                "contoso.api.adu.microsoft.com",
                linking);
            UpdateInstanceData data = ArmDeviceRegistrySoftwareUpdateModelFactory.UpdateInstanceData(
                id: id,
                name: "inst",
                resourceType: UpdateInstanceResource.ResourceType,
                location: AzureLocation.WestUS2,
                properties: props);
            UpdateInstancePatch patch = ArmDeviceRegistrySoftwareUpdateModelFactory.UpdateInstancePatch(
                tags: new Dictionary<string, string> { ["k"] = "v" });
            UpdateInstanceNameAvailabilityContent content = ArmDeviceRegistrySoftwareUpdateModelFactory.UpdateInstanceNameAvailabilityContent(
                name: "inst",
                resourceType: UpdateInstanceResource.ResourceType);
            UpdateInstanceNameAvailabilityResult result = ArmDeviceRegistrySoftwareUpdateModelFactory.UpdateInstanceNameAvailabilityResult(
                isNameAvailable: true,
                reason: UpdateInstanceNameUnavailableReason.Invalid,
                message: "ok");

            Assert.That(data.Id, Is.EqualTo(id));
            Assert.That(data.Properties.ProvisioningState, Is.EqualTo(UpdateInstanceProvisioningState.Succeeded));
            Assert.That(data.Properties.ServiceAddress, Is.EqualTo("contoso.api.adu.microsoft.com"));
            Assert.That(data.Properties.Linking.NamespaceResourceId, Is.EqualTo(nsId));
            Assert.That(patch.Tags["k"], Is.EqualTo("v"));
            Assert.That(content.ResourceType, Is.EqualTo(UpdateInstanceResource.ResourceType));
            Assert.That(result.IsNameAvailable, Is.True);
            Assert.That(result.Reason, Is.EqualTo(UpdateInstanceNameUnavailableReason.Invalid));
        }

        [Test]
        public void ModelReaderWriterRoundTripsKeyModels()
        {
            var content = new UpdateInstanceNameAvailabilityContent
            {
                Name = "my-instance",
                ResourceType = UpdateInstanceResource.ResourceType,
            };

            BinaryData serializedContent = ModelReaderWriter.Write(content, ModelReaderWriterOptions.Json, AzureResourceManagerDeviceRegistrySoftwareUpdateContext.Default);
            UpdateInstanceNameAvailabilityContent roundTrippedContent = ModelReaderWriter.Read<UpdateInstanceNameAvailabilityContent>(
                serializedContent, ModelReaderWriterOptions.Json, AzureResourceManagerDeviceRegistrySoftwareUpdateContext.Default);

            Assert.That(roundTrippedContent.Name, Is.EqualTo("my-instance"));
            Assert.That(roundTrippedContent.ResourceType, Is.EqualTo(UpdateInstanceResource.ResourceType));

            BinaryData rawResult = BinaryData.FromString("""{"nameAvailable":false,"reason":"Invalid","message":"Invalid name"}""");
            UpdateInstanceNameAvailabilityResult result = ModelReaderWriter.Read<UpdateInstanceNameAvailabilityResult>(
                rawResult, ModelReaderWriterOptions.Json, AzureResourceManagerDeviceRegistrySoftwareUpdateContext.Default);
            Assert.That(result.IsNameAvailable, Is.False);
            Assert.That(result.Reason, Is.EqualTo(UpdateInstanceNameUnavailableReason.Invalid));
            Assert.That(result.Message, Is.EqualTo("Invalid name"));
        }
    }
}
