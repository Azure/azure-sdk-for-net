// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;
using Azure.ResourceManager.Hci.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Hci.Tests
{
    public class HciModelCustomizationTests
    {
        [TestCase(false)]
        [TestCase(true)]
        public void ClusterFactoryPreservesGaOptionalArguments(bool namedArguments)
        {
            var sdn = ArmHciModelFactory.ClusterSdnProperties(sdnDomainName: "contoso");
            var billing = ArmHciModelFactory.NextBillingModel(billingModel: "Trial");
            HciClusterData cluster = namedArguments
                ? ArmHciModelFactory.HciClusterData(sdnProperties: sdn, nextBillingModel: billing)
                : ArmHciModelFactory.HciClusterData(
                    default, default, default, default, default, default, default, default,
                    default, default, default, default, default, default, default, default,
                    default, default, default, default, default, default, default, default,
                    default, default, default, default, default, default, default, sdn,
                    default, HciIdentityProvider.LocalIdentity, HciStorageType.SAN, billing);

            Assert.That(cluster.SdnProperties, Is.SameAs(sdn));
            Assert.That(cluster.NextBillingModel, Is.SameAs(billing));
            if (!namedArguments)
            {
                Assert.That(cluster.IdentityProvider, Is.EqualTo(HciIdentityProvider.LocalIdentity));
                Assert.That(cluster.StorageType, Is.EqualTo(HciStorageType.SAN));
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ReportedPropertiesFactoryPreservesGaOptionalArguments(bool namedArguments)
        {
            var network = ArmHciModelFactory.HciNetworkProfile();
            HciReportedProperties reported = namedArguments
                ? ArmHciModelFactory.HciReportedProperties(networkProfile: network)
                : ArmHciModelFactory.HciReportedProperties(default, default, default, network);

            Assert.That(reported.NetworkProfile, Is.SameAs(network));
            Assert.That(reported.ConfidentialVmProfile, Is.Null);
        }

        [TestCase(false, null)]
        [TestCase(false, 0L)]
        [TestCase(false, 7L)]
        [TestCase(true, null)]
        [TestCase(true, 0L)]
        [TestCase(true, 7L)]
        public void EdgeMachineFactoryPreservesGaOptionalStorageCount(bool namedArguments, long? count)
        {
            EdgeMachineReportedProperties reported = namedArguments
                ? ArmHciModelFactory.EdgeMachineReportedProperties(storagePoolableDisksCount: count)
                : ArmHciModelFactory.EdgeMachineReportedProperties(default, default, default, default, count);

            Assert.That(reported.StoragePoolableDisksCount, Is.EqualTo(count));
            Assert.That(reported.StorageProfile?.PoolableDisksCount, Is.EqualTo(count));
            Assert.That(reported.StorageProfile is null, Is.EqualTo(count is null));
            Assert.That(reported.WorkloadInventory, Is.Empty);
            Assert.That(reported.StorageInitiators, Is.Empty);
        }

        [TestCase(false, null)]
        [TestCase(false, "custom-location")]
        [TestCase(true, null)]
        [TestCase(true, "custom-location")]
        public void DeploymentInfoFactoryPreservesGaOptionalCustomLocation(bool namedArguments, string customLocation)
        {
            HciClusterDeploymentInfo info = namedArguments
                ? ArmHciModelFactory.HciClusterDeploymentInfo(optionalServicesCustomLocation: customLocation)
                : ArmHciModelFactory.HciClusterDeploymentInfo(
                    default, default, default, default, default, default, default, default,
                    default, default, default, default, default, default, default, customLocation);

            Assert.That(info.OptionalServicesCustomLocation, Is.EqualTo(customLocation));
            Assert.That(info.OptionalServices?.CustomLocation, Is.EqualTo(customLocation));
            Assert.That(info.OptionalServices is null, Is.EqualTo(customLocation is null));
            Assert.That(info.InfrastructureNetwork, Is.Empty);
            Assert.That(info.PhysicalNodes, Is.Empty);
        }

        [Test]
        public void FactoriesSupportAppendedOptionsWithoutReplacingTypedModels()
        {
            var confidential = ArmHciModelFactory.ConfidentialVmProperties();
            var profile = ArmHciModelFactory.ConfidentialVmProfile();
            var storage = ArmHciModelFactory.EdgeMachineStorageProfile(poolableDisksCount: 9, localAvailabilityZoneName: "zone1");
            var services = new OptionalServices { CustomLocation = "typed-location" };

            HciClusterData cluster = ArmHciModelFactory.HciClusterData(confidentialVmProperties: confidential, useManagedIdentityForWitness: true);
            HciReportedProperties device = ArmHciModelFactory.HciReportedProperties(confidentialVmProfile: profile);
            EdgeMachineReportedProperties machine = ArmHciModelFactory.EdgeMachineReportedProperties(storagePoolableDisksCount: 1, storageProfile: storage, confidentialVmProfile: profile);
            HciClusterDeploymentInfo deployment = ArmHciModelFactory.HciClusterDeploymentInfo(optionalServicesCustomLocation: "legacy-location", optionalServices: services);

            Assert.That(cluster.ConfidentialVmProperties, Is.SameAs(confidential));
            Assert.That(cluster.UseManagedIdentityForWitness, Is.True);
            Assert.That(device.ConfidentialVmProfile, Is.SameAs(profile));
            Assert.That(machine.ConfidentialVmProfile, Is.SameAs(profile));
            Assert.That(machine.StorageProfile, Is.SameAs(storage));
            Assert.That(machine.StoragePoolableDisksCount, Is.EqualTo(9));
            Assert.That(deployment.OptionalServices, Is.SameAs(services));
            Assert.That(deployment.OptionalServicesCustomLocation, Is.EqualTo("typed-location"));
        }

        [Test]
        public void OptionalServicesCustomLocationShimRoundTripsWithOptionalServices()
        {
            var info = new HciClusterDeploymentInfo();
            Assert.That(info.OptionalServices, Is.Null);
            Assert.That(info.OptionalServicesCustomLocation, Is.Null);

            info.OptionalServicesCustomLocation = "my-custom-location";

            Assert.That(info.OptionalServices, Is.Not.Null);
            Assert.That(info.OptionalServices.CustomLocation, Is.EqualTo("my-custom-location"));
            Assert.That(info.OptionalServicesCustomLocation, Is.EqualTo("my-custom-location"));

            BinaryData serialized = ModelReaderWriter.Write(info, ModelReaderWriterOptions.Json, AzureResourceManagerHciContext.Default);
            using JsonDocument doc = JsonDocument.Parse(serialized);
            Assert.That(doc.RootElement.GetProperty("optionalServices").GetProperty("customLocation").GetString(), Is.EqualTo("my-custom-location"));
        }

        [Test]
        public void StoragePoolableDisksCountShimDelegatesToStorageProfile()
        {
            var empty = ModelReaderWriter.Read<EdgeMachineReportedProperties>(
                BinaryData.FromString("{}"),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerHciContext.Default);
            Assert.That(empty.StorageProfile, Is.Null);
            Assert.That(empty.StoragePoolableDisksCount, Is.Null);

            var populated = ModelReaderWriter.Read<EdgeMachineReportedProperties>(
                BinaryData.FromString("""{"storageProfile":{"poolableDisksCount":6}}"""),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerHciContext.Default);
            Assert.That(populated.StorageProfile, Is.Not.Null);
            Assert.That(populated.StorageProfile.PoolableDisksCount, Is.EqualTo(6L));
            Assert.That(populated.StoragePoolableDisksCount, Is.EqualTo(6L));
        }

        [Test]
        public void ConfidentialVmProfileStatusDetailsIsReadOnlyList()
        {
            var profile = ModelReaderWriter.Read<ConfidentialVmProfile>(
                BinaryData.FromString("""{"igvmStatus":"Enabled","statusDetails":[{"component":"IGVM","status":"Ready"}]}"""),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerHciContext.Default);

            IReadOnlyList<IgvmStatusDetail> details = profile.StatusDetails;
            Assert.That(details, Is.Not.Null);
            Assert.That(details.Count, Is.EqualTo(1));
        }

        [Test]
        public void HciClusterCapacitySettingPatchAppliedPolicySerializesUnderProperties()
        {
            var patch = new HciClusterCapacitySettingPatch();
            Assert.That(patch.AppliedPolicy, Is.Null);

            patch.AppliedPolicy = new AppliedCapacityPolicy
            {
                CpuOvercommitRatio = 1.5f,
                FailureDomainReservationCount = 1,
            };

            BinaryData serialized = ModelReaderWriter.Write(patch, ModelReaderWriterOptions.Json, AzureResourceManagerHciContext.Default);
            using JsonDocument doc = JsonDocument.Parse(serialized);
            JsonElement policy = doc.RootElement.GetProperty("properties").GetProperty("appliedPolicy");
            Assert.That(policy.GetProperty("cpuOvercommitRatio").GetSingle(), Is.EqualTo(1.5f));
            Assert.That(policy.GetProperty("failureDomainReservationCount").GetInt32(), Is.EqualTo(1));
        }

        [Test]
        public void ArmHciModelFactoryHciClusterCapacitySettingPatchUsesAppliedPolicyParameter()
        {
            HciClusterCapacitySettingPatch emptyPatch = ArmHciModelFactory.HciClusterCapacitySettingPatch(appliedPolicy: null);
            Assert.That(emptyPatch.AppliedPolicy, Is.Null);

            var policy = new AppliedCapacityPolicy
            {
                CpuOvercommitRatio = 2.0f,
                FailureDomainReservationCount = 1,
            };
            HciClusterCapacitySettingPatch patch = ArmHciModelFactory.HciClusterCapacitySettingPatch(appliedPolicy: policy);
            Assert.That(patch.AppliedPolicy, Is.SameAs(policy));
        }

        [Test]
        public void DecimalStringEncodedGpuNumericPropertiesPreserveWireFormat()
        {
            string groupJson = """{"type":"NVIDIA A16","mode":"GPUP","partitionSizeInMB":"4096","totalAssignableGpuCount":"4","reservedAssignableGpuCount":"1","consumedAssignableGpuCount":"2","totalPartitionableGpuCount":"8","reservedPartitionableGpuCount":"2","consumedPartitionableGpuCount":"3"}""";
            var group = ModelReaderWriter.Read<CapacityGpuGroup>(
                BinaryData.FromString(groupJson),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerHciContext.Default);

            Assert.That(group.Mode, Is.EqualTo(GpuMode.GpuP));
            Assert.That(group.PartitionSizeInMB, Is.EqualTo(4096));
            Assert.That(group.TotalAssignableGpuCount, Is.EqualTo(4));
            Assert.That(group.TotalPartitionableGpuCount, Is.EqualTo(8));

            BinaryData reserializedGroup = ModelReaderWriter.Write(group, ModelReaderWriterOptions.Json, AzureResourceManagerHciContext.Default);
            using JsonDocument groupDoc = JsonDocument.Parse(reserializedGroup);
            Assert.That(groupDoc.RootElement.GetProperty("partitionSizeInMB").ValueKind, Is.EqualTo(JsonValueKind.String));
            Assert.That(groupDoc.RootElement.GetProperty("partitionSizeInMB").GetString(), Is.EqualTo("4096"));
            Assert.That(groupDoc.RootElement.GetProperty("mode").GetString(), Is.EqualTo("GPUP"));

            string gpuJson = """{"assignable":true,"partitionable":true,"gpuMode":"DDA","totalMemoryInBytes":"17179869184","partitionDetails":{"partitionSizeMb":"2048","totalPartitions":8,"availablePartitions":4,"assignedPartitions":4,"validPartitionCount":["1","2","4","8"],"partitions":[{"partitionId":1}]}}""";
            var gpu = ModelReaderWriter.Read<EdgeMachineGpuProperties>(
                BinaryData.FromString(gpuJson),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerHciContext.Default);

            Assert.That(gpu.IsAssignable, Is.True);
            Assert.That(gpu.IsPartitionable, Is.True);
            Assert.That(gpu.GpuMode, Is.EqualTo(GpuMode.Dda));
            Assert.That(gpu.TotalMemoryInBytes, Is.EqualTo(17179869184L));
            Assert.That(gpu.PartitionDetails.PartitionSizeInMB, Is.EqualTo(2048));
            Assert.That(gpu.PartitionDetails.TotalPartitions, Is.EqualTo(8));
            Assert.That(gpu.PartitionDetails.ValidPartitionCounts, Is.EqualTo(new[] { 1, 2, 4, 8 }));
            Assert.That(gpu.PartitionDetails.Partitions[0].PartitionId, Is.EqualTo(1));

            BinaryData reserializedGpu = ModelReaderWriter.Write(gpu, ModelReaderWriterOptions.Json, AzureResourceManagerHciContext.Default);
            using JsonDocument gpuDoc = JsonDocument.Parse(reserializedGpu);
            Assert.That(gpuDoc.RootElement.GetProperty("totalMemoryInBytes").ValueKind, Is.EqualTo(JsonValueKind.String));
            Assert.That(gpuDoc.RootElement.GetProperty("totalMemoryInBytes").GetString(), Is.EqualTo("17179869184"));
            JsonElement validCounts = gpuDoc.RootElement.GetProperty("partitionDetails").GetProperty("validPartitionCount");
            Assert.That(validCounts[2].ValueKind, Is.EqualTo(JsonValueKind.String));
            Assert.That(validCounts[2].GetString(), Is.EqualTo("4"));
        }
    }
}
