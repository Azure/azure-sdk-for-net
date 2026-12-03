// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.ResourceManager.PureStorageBlock.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.PureStorageBlock.Tests
{
    public class PureStorageBlockCustomizationTests
    {
        [Test]
        public void PureStoragePoolPatch_StoragePoolUpdateProvisionedBandwidthMbPerSec_ForwardsToProperties()
        {
            PureStoragePoolPatch patch = new PureStoragePoolPatch();

            Assert.IsNull(patch.Properties);
            Assert.IsNull(patch.StoragePoolUpdateProvisionedBandwidthMbPerSec);
            Assert.IsNull(patch.Properties);

            patch.StoragePoolUpdateProvisionedBandwidthMbPerSec = 512;
            Assert.IsNotNull(patch.Properties);
            Assert.AreEqual(512, patch.Properties.ProvisionedBandwidthMbPerSec);
            Assert.AreEqual(512, patch.StoragePoolUpdateProvisionedBandwidthMbPerSec);

            patch.Properties.ProvisionedBandwidthMbPerSec = 1024;
            Assert.AreEqual(1024, patch.StoragePoolUpdateProvisionedBandwidthMbPerSec);

            patch.StoragePoolUpdateProvisionedBandwidthMbPerSec = null;
            Assert.IsNull(patch.Properties.ProvisionedBandwidthMbPerSec);
            Assert.IsNull(patch.StoragePoolUpdateProvisionedBandwidthMbPerSec);
        }

        [Test]
        public void PureStorageVolumePatch_ProvisionedSize_ForwardsAndSerializes()
        {
            PureStorageVolumePatch patch = new PureStorageVolumePatch();
            Assert.IsNull(patch.ProvisionedSize);

            patch.ProvisionedSize = 4096;
            Assert.AreEqual(4096, patch.ProvisionedSize);

            BinaryData serialized = ModelReaderWriter.Write(patch, ModelReaderWriterOptions.Json, AzureResourceManagerPureStorageBlockContext.Default);
            using JsonDocument doc = JsonDocument.Parse(serialized);
            Assert.AreEqual(4096, doc.RootElement.GetProperty("properties").GetProperty("provisionedSize").GetInt64());
        }

        [Test]
        public void ArmPureStorageBlockModelFactory_PureStorageVolumePatch_UsesProvisionedSizeParameter()
        {
            PureStorageVolumePatch defaultPatch = ArmPureStorageBlockModelFactory.PureStorageVolumePatch();
            Assert.IsNull(defaultPatch.ProvisionedSize);

            PureStorageVolumePatch nullPatch = ArmPureStorageBlockModelFactory.PureStorageVolumePatch(provisionedSize: null);
            Assert.IsNull(nullPatch.ProvisionedSize);

            PureStorageVolumePatch sizedPatch = ArmPureStorageBlockModelFactory.PureStorageVolumePatch(provisionedSize: 8192);
            Assert.AreEqual(8192, sizedPatch.ProvisionedSize);
        }
    }
}
