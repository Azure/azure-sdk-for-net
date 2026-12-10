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
        private const string PropertiesJson = "{\"language\":\"utf8mb4\",\"largeVolumeType\":\"ExtraLargeVolume7Dot2PiB\"}";

        [TestCase("W")]
        [TestCase("J")]
        public void SerializeVolumeOmitsLegacyLanguageAndLargeVolumeType(string format)
        {
            var volume = new NetAppVolumeData(AzureLocation.WestUS2, "volume", 100, new ResourceIdentifier(SubnetId))
            {
                Language = new NetAppVolumeLanguage("utf8mb4"),
                LargeVolumeType = LargeVolumeType.ExtraLargeVolume7Dot2PiB
            };

            BinaryData data = ModelReaderWriter.Write(volume, new ModelReaderWriterOptions(format), AzureResourceManagerNetAppContext.Default);

            AssertLegacyPropertiesOmitted(data);
            Assert.That(volume.Language, Is.EqualTo(new NetAppVolumeLanguage("utf8mb4")));
            Assert.That(volume.LargeVolumeType, Is.EqualTo(LargeVolumeType.ExtraLargeVolume7Dot2PiB));
        }

        [TestCase("W")]
        [TestCase("J")]
        public void DeserializeVolumeDoesNotPopulateLegacyLanguageAndLargeVolumeType(string format)
        {
            BinaryData data = BinaryData.FromString("{\"location\":\"westus2\",\"properties\":" + PropertiesJson + "}");

            var volume = ModelReaderWriter.Read<NetAppVolumeData>(data, new ModelReaderWriterOptions(format), AzureResourceManagerNetAppContext.Default);

            Assert.That(volume.Language, Is.Null);
            Assert.That(volume.LargeVolumeType, Is.Null);
        }

        [TestCase("W")]
        [TestCase("J")]
        public void SerializeVolumeGroupVolumeOmitsLegacyLanguageAndLargeVolumeType(string format)
        {
            var volume = new NetAppVolumeGroupVolume("volume", 100, new ResourceIdentifier(SubnetId))
            {
                Language = new NetAppVolumeLanguage("utf8mb4"),
                LargeVolumeType = LargeVolumeType.ExtraLargeVolume7Dot2PiB
            };

            BinaryData data = ModelReaderWriter.Write(volume, new ModelReaderWriterOptions(format), AzureResourceManagerNetAppContext.Default);

            AssertLegacyPropertiesOmitted(data);
            Assert.That(volume.Language, Is.EqualTo(new NetAppVolumeLanguage("utf8mb4")));
            Assert.That(volume.LargeVolumeType, Is.EqualTo(LargeVolumeType.ExtraLargeVolume7Dot2PiB));
        }

        [TestCase("W")]
        [TestCase("J")]
        public void DeserializeVolumeGroupVolumeDoesNotPopulateLegacyLanguageAndLargeVolumeType(string format)
        {
            BinaryData data = BinaryData.FromString("{\"properties\":" + PropertiesJson + "}");

            var volume = ModelReaderWriter.Read<NetAppVolumeGroupVolume>(data, new ModelReaderWriterOptions(format), AzureResourceManagerNetAppContext.Default);

            Assert.That(volume.Language, Is.Null);
            Assert.That(volume.LargeVolumeType, Is.Null);
        }

        private static void AssertLegacyPropertiesOmitted(BinaryData data)
        {
            using JsonDocument document = JsonDocument.Parse(data);
            JsonElement properties = document.RootElement.GetProperty("properties");
            Assert.That(properties.TryGetProperty("language", out _), Is.False);
            Assert.That(properties.TryGetProperty("largeVolumeType", out _), Is.False);
        }
    }
}
