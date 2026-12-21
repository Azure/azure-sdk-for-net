// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.NetApp.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.NetApp.Tests
{
    public class VolumePropertiesSerializationTests
    {
        private const string SubnetId = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/group/providers/Microsoft.Network/virtualNetworks/network/subnets/subnet";
        private const string PropertiesJson = "{\"language\":\"utf8mb4\",\"largeVolumeType\":\"PremExtraLargeVolume7Dot2PiB\",\"ldapServerType\":\"ActiveDirectory\",\"breakthroughMode\":\"Enabled\"}";

        [TestCase("W")]
        [TestCase("J")]
        public void SerializeVolumeRoundTripsLanguageLargeVolumeTypeLdapServerTypeAndBreakthroughMode(string format)
        {
            var volume = new NetAppVolumeData(AzureLocation.WestUS2, "volume", 100, new ResourceIdentifier(SubnetId))
            {
                Language = new NetAppVolumeLanguage("utf8mb4"),
                LargeVolumeType = LargeVolumeType.ExtraLargeVolume7Dot2PiB,
                LdapServerType = NetAppLdapServerType.ActiveDirectory,
                BreakthroughMode = BreakthroughMode.Enabled
            };

            BinaryData data = ModelReaderWriter.Write(volume, new ModelReaderWriterOptions(format), AzureResourceManagerNetAppContext.Default);

            AssertWireProperties(data);
        }

        [TestCase("W")]
        [TestCase("J")]
        public void DeserializeVolumePopulatesLanguageLargeVolumeTypeLdapServerTypeAndBreakthroughMode(string format)
        {
            BinaryData data = BinaryData.FromString("{\"location\":\"westus2\",\"properties\":" + PropertiesJson + "}");

            var volume = ModelReaderWriter.Read<NetAppVolumeData>(data, new ModelReaderWriterOptions(format), AzureResourceManagerNetAppContext.Default);

            Assert.That(volume.Language, Is.EqualTo(new NetAppVolumeLanguage("utf8mb4")));
            Assert.That(volume.LargeVolumeType, Is.EqualTo(LargeVolumeType.ExtraLargeVolume7Dot2PiB));
            Assert.That(volume.LdapServerType, Is.EqualTo(NetAppLdapServerType.ActiveDirectory));
            Assert.That(volume.BreakthroughMode, Is.EqualTo(BreakthroughMode.Enabled));
        }

        [TestCase("W")]
        [TestCase("J")]
        public void SerializeVolumeGroupVolumeRoundTripsLanguageLargeVolumeTypeLdapServerTypeAndBreakthroughMode(string format)
        {
            var volume = new NetAppVolumeGroupVolume("volume", 100, new ResourceIdentifier(SubnetId))
            {
                Language = new NetAppVolumeLanguage("utf8mb4"),
                LargeVolumeType = LargeVolumeType.ExtraLargeVolume7Dot2PiB,
                LdapServerType = NetAppLdapServerType.ActiveDirectory,
                BreakthroughMode = BreakthroughMode.Enabled
            };

            BinaryData data = ModelReaderWriter.Write(volume, new ModelReaderWriterOptions(format), AzureResourceManagerNetAppContext.Default);

            AssertWireProperties(data);
        }

        [TestCase("W")]
        [TestCase("J")]
        public void DeserializeVolumeGroupVolumePopulatesLanguageLargeVolumeTypeLdapServerTypeAndBreakthroughMode(string format)
        {
            BinaryData data = BinaryData.FromString("{\"properties\":" + PropertiesJson + "}");

            var volume = ModelReaderWriter.Read<NetAppVolumeGroupVolume>(data, new ModelReaderWriterOptions(format), AzureResourceManagerNetAppContext.Default);

            Assert.That(volume.Language, Is.EqualTo(new NetAppVolumeLanguage("utf8mb4")));
            Assert.That(volume.LargeVolumeType, Is.EqualTo(LargeVolumeType.ExtraLargeVolume7Dot2PiB));
            Assert.That(volume.LdapServerType, Is.EqualTo(NetAppLdapServerType.ActiveDirectory));
            Assert.That(volume.BreakthroughMode, Is.EqualTo(BreakthroughMode.Enabled));
        }

        private static void AssertWireProperties(BinaryData data)
        {
            using JsonDocument document = JsonDocument.Parse(data);
            JsonElement properties = document.RootElement.GetProperty("properties");
            Assert.That(properties.GetProperty("language").GetString(), Is.EqualTo("utf8mb4"));
            Assert.That(properties.GetProperty("largeVolumeType").GetString(), Is.EqualTo("PremExtraLargeVolume7Dot2PiB"));
            Assert.That(properties.GetProperty("ldapServerType").GetString(), Is.EqualTo("ActiveDirectory"));
            Assert.That(properties.GetProperty("breakthroughMode").GetString(), Is.EqualTo("Enabled"));
        }
    }
}
