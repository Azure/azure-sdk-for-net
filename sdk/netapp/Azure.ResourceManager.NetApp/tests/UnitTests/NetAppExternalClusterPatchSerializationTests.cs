// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Net;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.NetApp.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.NetApp.Tests
{
    public class NetAppExternalClusterPatchSerializationTests
    {
        private const string UserAssignedIdentityId = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/group/providers/Microsoft.ManagedIdentity/userAssignedIdentities/id";

        [TestCase("W")]
        [TestCase("J")]
        public void SerializeRenamedPropertiesPreservesWireNames(string format)
        {
            var properties = new NetAppExternalClusterUpdateProperties
            {
                ClusterPeerPassphraseKeyVault = new NetAppKeyVaultClusterPeerPassphrasePatchProperties
                {
                    KeyVaultUri = new Uri("https://example.vault.azure.net"),
                    SecretName = "peering-secret",
                    UserAssignedIdentity = new ResourceIdentifier(UserAssignedIdentityId)
                }
            };
            properties.InterclusterLifsIPAddresses.Add(IPAddress.Parse("192.0.2.1"));
            properties.InterclusterLifsIPAddresses.Add(IPAddress.Parse("2001:db8::1"));
            var patch = new NetAppExternalClusterPatch { Properties = properties };

            BinaryData data = ModelReaderWriter.Write(patch, new ModelReaderWriterOptions(format), AzureResourceManagerNetAppContext.Default);

            using JsonDocument document = JsonDocument.Parse(data);
            JsonElement serialized = document.RootElement.GetProperty("properties");
            Assert.That(serialized.GetProperty("interclusterLifsIpAddresses").GetArrayLength(), Is.EqualTo(2));
            Assert.That(serialized.GetProperty("interclusterLifsIpAddresses")[0].GetString(), Is.EqualTo("192.0.2.1"));
            Assert.That(serialized.GetProperty("interclusterLifsIpAddresses")[1].GetString(), Is.EqualTo("2001:db8::1"));
            JsonElement keyVault = serialized.GetProperty("clusterPeerPassphraseKeyVault");
            Assert.That(keyVault.GetProperty("keyVaultUri").GetString(), Is.EqualTo("https://example.vault.azure.net/"));
            Assert.That(keyVault.GetProperty("secretName").GetString(), Is.EqualTo("peering-secret"));
            Assert.That(keyVault.GetProperty("userAssignedIdentityResourceId").GetString(), Is.EqualTo(UserAssignedIdentityId));
        }

        [TestCase("W")]
        [TestCase("J")]
        public void DeserializePatchPopulatesRenamedProperties(string format)
        {
            BinaryData data = BinaryData.FromString(
                "{\"properties\":{\"interclusterLifsIpAddresses\":[\"192.0.2.1\",\"2001:db8::1\"]," +
                "\"clusterPeerPassphraseKeyVault\":{\"keyVaultUri\":\"https://example.vault.azure.net\",\"secretName\":\"peering-secret\"," +
                "\"userAssignedIdentityResourceId\":\"" + UserAssignedIdentityId + "\"}}}");

            var patch = ModelReaderWriter.Read<NetAppExternalClusterPatch>(data, new ModelReaderWriterOptions(format), AzureResourceManagerNetAppContext.Default);

            Assert.That(patch.Properties.InterclusterLifsIPAddresses, Is.EqualTo(new[]
            {
                IPAddress.Parse("192.0.2.1"),
                IPAddress.Parse("2001:db8::1")
            }));
            Assert.That(patch.Properties.ClusterPeerPassphraseKeyVault.KeyVaultUri, Is.EqualTo(new Uri("https://example.vault.azure.net")));
            Assert.That(patch.Properties.ClusterPeerPassphraseKeyVault.SecretName, Is.EqualTo("peering-secret"));
            Assert.That(patch.Properties.ClusterPeerPassphraseKeyVault.UserAssignedIdentity, Is.EqualTo(new ResourceIdentifier(UserAssignedIdentityId)));
        }
    }
}
