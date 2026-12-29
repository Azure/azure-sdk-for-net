// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;
using Azure.ResourceManager.Models;
using Azure.ResourceManager.PureStorageBlock.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.PureStorageBlock.Tests
{
    public class PureStoragePatchCompatibilityTests
    {
        private static readonly ModelReaderWriterOptions Wire = new ModelReaderWriterOptions("W");

        [Test]
        public void ReservationPropertyAndFactoryPreserveUser()
        {
            var user = new PureStorageUserDetails("first", "last", "test@example.com");
            var tags = new Dictionary<string, string> { ["env"] = "test" };
            var patch = ArmPureStorageBlockModelFactory.PureStorageReservationPatch(tags: tags, reservationUpdateUser: user);
            Assert.That(patch.ReservationUpdateUser, Is.SameAs(user));
            Assert.That(patch.Tags, Is.EquivalentTo(tags));
            Assert.That(ArmPureStorageBlockModelFactory.PureStorageReservationPatch(tags, user).ReservationUpdateUser, Is.SameAs(user));

            BinaryData data = ModelReaderWriter.Write(patch, Wire, AzureResourceManagerPureStorageBlockContext.Default);
            using JsonDocument doc = JsonDocument.Parse(data);
            Assert.That(doc.RootElement.GetProperty("properties").GetProperty("user").GetProperty("firstName").GetString(), Is.EqualTo("first"));
            var roundTrip = ModelReaderWriter.Read<PureStorageReservationPatch>(data, Wire, AzureResourceManagerPureStorageBlockContext.Default);
            Assert.That(roundTrip.ReservationUpdateUser.EmailAddress, Is.EqualTo("test@example.com"));

            var empty = ArmPureStorageBlockModelFactory.PureStorageReservationPatch();
            Assert.That(empty.Tags, Is.Not.Null.And.Empty);
            empty.Tags.Add("key", "value");
            using JsonDocument emptyDoc = JsonDocument.Parse(ModelReaderWriter.Write(empty, Wire, AzureResourceManagerPureStorageBlockContext.Default));
            Assert.That(emptyDoc.RootElement.TryGetProperty("properties", out _), Is.False);
        }

        [Test]
        public void PoolPropertyAndFactoryPreserveZeroBandwidth()
        {
            var identity = new ManagedServiceIdentity(ManagedServiceIdentityType.SystemAssigned);
            var tags = new Dictionary<string, string> { ["env"] = "test" };
            var patch = ArmPureStorageBlockModelFactory.PureStoragePoolPatch(identity: identity, tags: tags, storagePoolUpdateProvisionedBandwidthMbPerSec: 0);
            Assert.That(patch.Identity, Is.SameAs(identity));
            Assert.That(patch.Tags, Is.EquivalentTo(tags));
            Assert.That(patch.StoragePoolUpdateProvisionedBandwidthMbPerSec, Is.EqualTo(0));
            Assert.That(ArmPureStorageBlockModelFactory.PureStoragePoolPatch(identity, tags, 0).StoragePoolUpdateProvisionedBandwidthMbPerSec, Is.EqualTo(0));

            BinaryData data = ModelReaderWriter.Write(patch, Wire, AzureResourceManagerPureStorageBlockContext.Default);
            using JsonDocument doc = JsonDocument.Parse(data);
            Assert.That(doc.RootElement.GetProperty("properties").GetProperty("provisionedBandwidthMbPerSec").GetInt64(), Is.EqualTo(0));
            var roundTrip = ModelReaderWriter.Read<PureStoragePoolPatch>(data, Wire, AzureResourceManagerPureStorageBlockContext.Default);
            Assert.That(roundTrip.StoragePoolUpdateProvisionedBandwidthMbPerSec, Is.EqualTo(0));

            var empty = ArmPureStorageBlockModelFactory.PureStoragePoolPatch();
            Assert.That(empty.Tags, Is.Not.Null.And.Empty);
            empty.Tags.Add("key", "value");
            using JsonDocument emptyDoc = JsonDocument.Parse(ModelReaderWriter.Write(empty, Wire, AzureResourceManagerPureStorageBlockContext.Default));
            Assert.That(emptyDoc.RootElement.TryGetProperty("properties", out _), Is.False);
        }

        [Test]
        public void PoolFactoryPreservesNullAndDefaultLiteralBinding()
        {
            var identity = new ManagedServiceIdentity(ManagedServiceIdentityType.SystemAssigned);
            var tags = new Dictionary<string, string> { ["env"] = "test" };
            foreach (var patch in new[]
            {
                ArmPureStorageBlockModelFactory.PureStoragePoolPatch(identity, tags, null),
                ArmPureStorageBlockModelFactory.PureStoragePoolPatch(identity, tags, default),
            })
            {
                Assert.That(patch.Identity, Is.SameAs(identity));
                Assert.That(patch.Tags, Is.EquivalentTo(tags));
                Assert.That(patch.Properties, Is.Null);
                patch.Properties = ArmPureStorageBlockModelFactory.PureStoragePoolUpdateProperties(
                    platformConsoleSettings: new PlatformConsoleSettings());
                using JsonDocument doc = JsonDocument.Parse(ModelReaderWriter.Write(patch, Wire, AzureResourceManagerPureStorageBlockContext.Default));
                Assert.That(doc.RootElement.GetProperty("properties").TryGetProperty("platformConsoleSettings", out _), Is.True);
            }
        }

        [Test]
        public void PoolBandwidthSpellingsShareStateAndWireProperty()
        {
            var patch = new PureStoragePoolPatch();
            Assert.That(patch.PureStoragePoolUpdateProvisionedBandwidthMbPerSec, Is.Null);
            Assert.That(patch.Properties, Is.Null);

            patch.PureStoragePoolUpdateProvisionedBandwidthMbPerSec = 0;
            Assert.That(patch.StoragePoolUpdateProvisionedBandwidthMbPerSec, Is.EqualTo(0));
            patch.StoragePoolUpdateProvisionedBandwidthMbPerSec = 512;
            Assert.That(patch.PureStoragePoolUpdateProvisionedBandwidthMbPerSec, Is.EqualTo(512));

            BinaryData data = ModelReaderWriter.Write(patch, Wire, AzureResourceManagerPureStorageBlockContext.Default);
            using JsonDocument doc = JsonDocument.Parse(data);
            Assert.That(doc.RootElement.GetProperty("properties").GetProperty("provisionedBandwidthMbPerSec").GetInt64(), Is.EqualTo(512));
            var roundTrip = ModelReaderWriter.Read<PureStoragePoolPatch>(data, Wire, AzureResourceManagerPureStorageBlockContext.Default);
            Assert.That(roundTrip.PureStoragePoolUpdateProvisionedBandwidthMbPerSec, Is.EqualTo(512));
            Assert.That(roundTrip.StoragePoolUpdateProvisionedBandwidthMbPerSec, Is.EqualTo(512));

            roundTrip.PureStoragePoolUpdateProvisionedBandwidthMbPerSec = null;
            Assert.That(roundTrip.StoragePoolUpdateProvisionedBandwidthMbPerSec, Is.Null);
            Assert.That(roundTrip.Properties.ProvisionedBandwidthMbPerSec, Is.Null);
        }

        [Test]
        public void AvsPatchPropertiesPreserveSoftDeletionWirePayload()
        {
            var state = new PureStorageSoftDeletionState(true);
            var vm = new PureStorageAvsVmPatch { AvsVmUpdateSoftDeletion = state };
            var vmVolume = new PureStorageAvsVmVolumePatch { AvsVmVolumeUpdateSoftDeletion = state };
            var storageVolume = new PureStorageAvsStorageContainerVolumePatch { AvsStorageContainerVolumeUpdateSoftDeletion = state };

            Assert.That(vm.AvsVmUpdateSoftDeletion, Is.SameAs(state));
            Assert.That(vmVolume.AvsVmVolumeUpdateSoftDeletion, Is.SameAs(state));
            Assert.That(storageVolume.AvsStorageContainerVolumeUpdateSoftDeletion, Is.SameAs(state));

            BinaryData vmData = ModelReaderWriter.Write(vm, Wire, AzureResourceManagerPureStorageBlockContext.Default);
            BinaryData vmVolumeData = ModelReaderWriter.Write(vmVolume, Wire, AzureResourceManagerPureStorageBlockContext.Default);
            BinaryData storageVolumeData = ModelReaderWriter.Write(storageVolume, Wire, AzureResourceManagerPureStorageBlockContext.Default);
            foreach (BinaryData data in new[] { vmData, vmVolumeData, storageVolumeData })
            {
                using JsonDocument doc = JsonDocument.Parse(data);
                Assert.That(doc.RootElement.GetProperty("properties").GetProperty("softDeletion").GetProperty("destroyed").GetBoolean(), Is.True);
            }
            Assert.That(ModelReaderWriter.Read<PureStorageAvsVmPatch>(vmData, Wire, AzureResourceManagerPureStorageBlockContext.Default).AvsVmUpdateSoftDeletion.IsDestroyed, Is.True);
            Assert.That(ModelReaderWriter.Read<PureStorageAvsVmVolumePatch>(vmVolumeData, Wire, AzureResourceManagerPureStorageBlockContext.Default).AvsVmVolumeUpdateSoftDeletion.IsDestroyed, Is.True);
            Assert.That(ModelReaderWriter.Read<PureStorageAvsStorageContainerVolumePatch>(storageVolumeData, Wire, AzureResourceManagerPureStorageBlockContext.Default).AvsStorageContainerVolumeUpdateSoftDeletion.IsDestroyed, Is.True);
        }

        [Test]
        public void AvsPatchFactoriesPreserveArgumentsAndDefaults()
        {
            var state = new PureStorageSoftDeletionState(true);
            Assert.That(ArmPureStorageBlockModelFactory.PureStorageAvsVmPatch(state).AvsVmUpdateSoftDeletion, Is.SameAs(state));
            Assert.That(ArmPureStorageBlockModelFactory.PureStorageAvsVmPatch(pureStorageAvsVmUpdateSoftDeletion: state).AvsVmUpdateSoftDeletion, Is.SameAs(state));
            Assert.That(ArmPureStorageBlockModelFactory.PureStorageAvsVmVolumePatch(state).AvsVmVolumeUpdateSoftDeletion, Is.SameAs(state));
            Assert.That(ArmPureStorageBlockModelFactory.PureStorageAvsVmVolumePatch(pureStorageAvsVmVolumeUpdateSoftDeletion: state).AvsVmVolumeUpdateSoftDeletion, Is.SameAs(state));
            Assert.That(ArmPureStorageBlockModelFactory.PureStorageAvsStorageContainerVolumePatch(state).AvsStorageContainerVolumeUpdateSoftDeletion, Is.SameAs(state));
            Assert.That(ArmPureStorageBlockModelFactory.PureStorageAvsStorageContainerVolumePatch(pureStorageAvsStorageContainerVolumeUpdateSoftDeletion: state).AvsStorageContainerVolumeUpdateSoftDeletion, Is.SameAs(state));

            foreach (object patch in new object[]
            {
                ArmPureStorageBlockModelFactory.PureStorageAvsVmPatch(),
                ArmPureStorageBlockModelFactory.PureStorageAvsVmVolumePatch(),
                ArmPureStorageBlockModelFactory.PureStorageAvsStorageContainerVolumePatch(),
            })
            {
                using JsonDocument doc = JsonDocument.Parse(ModelReaderWriter.Write(patch, Wire, AzureResourceManagerPureStorageBlockContext.Default));
                Assert.That(doc.RootElement.TryGetProperty("properties", out _), Is.False);
            }
        }
    }
}
