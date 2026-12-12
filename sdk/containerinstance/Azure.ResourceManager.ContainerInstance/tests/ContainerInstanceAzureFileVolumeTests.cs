// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.ResourceManager.ContainerInstance.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.ContainerInstance.Tests
{
    public class ContainerInstanceAzureFileVolumeTests
    {
        [Test]
        public void SerializesAndDeserializesUserAssignedIdentityClientIdUsingWireName()
        {
            const string clientId = "00000000-0000-0000-0000-000000000001";
            var volume = new ContainerInstanceAzureFileVolume("myshare", "mystorageaccount")
            {
                UserAssignedIdentityClientId = clientId,
            };

            BinaryData serialized = ModelReaderWriter.Write(volume, ModelReaderWriterOptions.Json, AzureResourceManagerContainerInstanceContext.Default);
            using (JsonDocument doc = JsonDocument.Parse(serialized))
            {
                Assert.IsTrue(doc.RootElement.TryGetProperty("userManagedIdentityClientId", out JsonElement wireProperty));
                Assert.AreEqual(clientId, wireProperty.GetString());
                Assert.IsFalse(doc.RootElement.TryGetProperty("userAssignedIdentityClientId", out _));
            }

            ContainerInstanceAzureFileVolume deserialized = ModelReaderWriter.Read<ContainerInstanceAzureFileVolume>(
                serialized,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerContainerInstanceContext.Default);
            Assert.IsNotNull(deserialized);
            Assert.AreEqual(clientId, deserialized.UserAssignedIdentityClientId);
        }

        [Test]
        public void ModelFactoryPreservesUserAssignedIdentityClientId()
        {
            const string clientId = "00000000-0000-0000-0000-000000000002";
            ContainerInstanceAzureFileVolume volume = ArmContainerInstanceModelFactory.ContainerInstanceAzureFileVolume(
                shareName: "myshare",
                isReadOnly: true,
                storageAccountName: "mystorageaccount",
                storageAccountKey: null,
                storageAccountKeyReference: null,
                userAssignedIdentityClientId: clientId);

            Assert.AreEqual(clientId, volume.UserAssignedIdentityClientId);
        }
    }
}
