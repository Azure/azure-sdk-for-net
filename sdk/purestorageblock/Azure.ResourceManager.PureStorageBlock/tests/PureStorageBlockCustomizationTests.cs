// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;
using Azure.Core;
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

        [Test]
        public void PureStorageVolumeGroupSnapshotPostListResult_Value_IsReadOnlyList()
        {
            PureStorageVolumeGroupSnapshotData snapshot = ArmPureStorageBlockModelFactory.PureStorageVolumeGroupSnapshotData(
                id: new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/PureStorage.Block/storagePools/pool1/volumeGroups/vg1/snapshots/snap1"),
                name: "snap1");

            PureStorageVolumeGroupSnapshotPostListResult mocked = ArmPureStorageBlockModelFactory.PureStorageVolumeGroupSnapshotPostListResult(
                value: new[] { snapshot },
                count: 1,
                totalCount: 1);

            IReadOnlyList<PureStorageVolumeGroupSnapshotData> mockedValue = mocked.Value;
            Assert.AreEqual(typeof(IReadOnlyList<PureStorageVolumeGroupSnapshotData>), typeof(PureStorageVolumeGroupSnapshotPostListResult).GetProperty(nameof(PureStorageVolumeGroupSnapshotPostListResult.Value)).PropertyType);
            Assert.AreEqual(1, mockedValue.Count);
            Assert.AreEqual("snap1", mockedValue[0].Name);
            Assert.AreEqual(1, mocked.Count);
            Assert.AreEqual(1, mocked.TotalCount);

            BinaryData json = BinaryData.FromString("{\"value\":[{\"name\":\"snap2\"}],\"count\":1,\"totalCount\":2}");
            PureStorageVolumeGroupSnapshotPostListResult deserialized = ModelReaderWriter.Read<PureStorageVolumeGroupSnapshotPostListResult>(
                json,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerPureStorageBlockContext.Default);

            Assert.IsNotNull(deserialized);
            Assert.AreEqual(1, deserialized.Value.Count);
            Assert.AreEqual("snap2", deserialized.Value[0].Name);
            Assert.AreEqual(1, deserialized.Count);
            Assert.AreEqual(2, deserialized.TotalCount);
        }

        [Test]
        public void PureStorageBlockConnectionParametersResult_IscsiEndpoints_IsReadOnlyList()
        {
            PureStorageIscsiEndpoint endpoint = ArmPureStorageBlockModelFactory.PureStorageIscsiEndpoint(
                ip: "10.0.0.1",
                port: 3260,
                iqn: "iqn.2010-06.com.purestorage:flasharray.test");

            PureStorageBlockConnectionParametersResult mocked = ArmPureStorageBlockModelFactory.PureStorageBlockConnectionParametersResult(
                iscsiEndpoints: new[] { endpoint });

            IReadOnlyList<PureStorageIscsiEndpoint> mockedEndpoints = mocked.IscsiEndpoints;
            Assert.AreEqual(typeof(IReadOnlyList<PureStorageIscsiEndpoint>), typeof(PureStorageBlockConnectionParametersResult).GetProperty(nameof(PureStorageBlockConnectionParametersResult.IscsiEndpoints)).PropertyType);
            Assert.AreEqual(1, mockedEndpoints.Count);
            Assert.AreEqual("10.0.0.1", mockedEndpoints[0].IP);
            Assert.AreEqual(3260, mockedEndpoints[0].Port);
            Assert.AreEqual("iqn.2010-06.com.purestorage:flasharray.test", mockedEndpoints[0].Iqn);

            PureStorageBlockConnectionParametersResult emptyMocked = ArmPureStorageBlockModelFactory.PureStorageBlockConnectionParametersResult();
            Assert.IsNotNull(emptyMocked.IscsiEndpoints);
            Assert.IsEmpty(emptyMocked.IscsiEndpoints);

            BinaryData json = BinaryData.FromString("{\"iscsi\":{\"endpoints\":[{\"ip\":\"10.0.0.2\",\"port\":3260,\"iqn\":\"iqn.test\"}]}}");
            PureStorageBlockConnectionParametersResult deserialized = ModelReaderWriter.Read<PureStorageBlockConnectionParametersResult>(
                json,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerPureStorageBlockContext.Default);

            Assert.IsNotNull(deserialized);
            Assert.AreEqual(1, deserialized.IscsiEndpoints.Count);
            Assert.AreEqual("10.0.0.2", deserialized.IscsiEndpoints[0].IP);
            Assert.AreEqual(3260, deserialized.IscsiEndpoints[0].Port);
            Assert.AreEqual("iqn.test", deserialized.IscsiEndpoints[0].Iqn);
        }

        [Test]
        public void PureStorageVolumeGroupPatch_ExposesPureStorageVolumeGroupUpdateProperties()
        {
            PureStorageVolumeGroupUpdateProperties properties = ArmPureStorageBlockModelFactory.PureStorageVolumeGroupUpdateProperties();
            PureStorageVolumeGroupPatch patch = new PureStorageVolumeGroupPatch
            {
                Properties = properties,
            };

            Assert.AreEqual(typeof(PureStorageVolumeGroupUpdateProperties), typeof(PureStorageVolumeGroupPatch).GetProperty(nameof(PureStorageVolumeGroupPatch.Properties)).PropertyType);
            Assert.AreSame(properties, patch.Properties);

            PureStorageVolumeGroupPatch mocked = ArmPureStorageBlockModelFactory.PureStorageVolumeGroupPatch(properties: properties);
            Assert.AreSame(properties, mocked.Properties);
        }
    }
}
