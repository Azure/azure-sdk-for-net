// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.ServiceFabricManagedClusters.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.ServiceFabricManagedClusters.Tests
{
    public class ModelFactoryTests
    {
        [TestCase("PremiumZrs", "StandardSSD_ZRS")]
        [TestCase("PremiumZRS", "Premium_ZRS")]
        [TestCase("PremiumV2LRS", "PremiumV2_LRS")]
        [TestCase("StandardSsdZrs", "StandardSSD_ZRS")]
        public void DiskTypesPreserveGaWireValues(string memberName, string expectedWireValue)
        {
            ServiceFabricManagedDataDiskType diskType = memberName switch
            {
                "PremiumZrs" => ServiceFabricManagedDataDiskType.PremiumZrs,
                "PremiumZRS" => ServiceFabricManagedDataDiskType.PremiumZRS,
                "PremiumV2LRS" => ServiceFabricManagedDataDiskType.PremiumV2LRS,
                "StandardSsdZrs" => ServiceFabricManagedDataDiskType.StandardSsdZrs,
                _ => throw new ArgumentException("Unknown disk type member.", nameof(memberName))
            };
            var data = new ServiceFabricManagedNodeTypeData { DataDiskType = diskType };
            BinaryData serialized = ModelReaderWriter.Write(data);

            Assert.That(diskType.ToString(), Is.EqualTo(expectedWireValue));
            using JsonDocument document = JsonDocument.Parse(serialized);
            Assert.That(document.RootElement.GetProperty("properties").GetProperty("dataDiskType").GetString(),
                Is.EqualTo(expectedWireValue));
            Assert.That(ModelReaderWriter.Read<ServiceFabricManagedNodeTypeData>(serialized).DataDiskType,
                Is.EqualTo(diskType));
        }

        [Test]
        public void FaultSimulationFactoriesPreserveDiscriminator()
        {
            ServiceFabricManagedFaultSimulationContent genericContent = ArmServiceFabricManagedClustersModelFactory.ServiceFabricManagedFaultSimulationContent("Zone");
            ServiceFabricManagedZoneFaultSimulationContent zoneContent = ArmServiceFabricManagedClustersModelFactory.ServiceFabricManagedZoneFaultSimulationContent();

            Assert.That(ModelReaderWriter.Write(genericContent).ToString(), Does.Contain("\"faultKind\":\"Zone\""));
            Assert.That(ModelReaderWriter.Write(zoneContent).ToString(), Does.Contain("\"faultKind\":\"Zone\""));
        }

        [TestCase(null)]
        [TestCase("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/group/providers/Microsoft.Compute/galleries/gallery/inVMAccessControlProfiles/profile/versions/1")]
        public void ProxyAgentProfileReferencePreservesArmIdentifierWireValue(string resourceId)
        {
            var settings = new ServiceFabricManagedProxyAgentHostEndpointSettings
            {
                InVmAccessControlProfileReferenceId = resourceId is null ? null : new ResourceIdentifier(resourceId)
            };
            BinaryData serialized = ModelReaderWriter.Write(settings);

            using JsonDocument document = JsonDocument.Parse(serialized);
            bool isDefined = document.RootElement.TryGetProperty("inVMAccessControlProfileReferenceId", out JsonElement property);
            Assert.That(isDefined, Is.EqualTo(resourceId is not null));
            if (isDefined)
            {
                Assert.That(property.GetString(), Is.EqualTo(resourceId));
            }
            Assert.That(ModelReaderWriter.Read<ServiceFabricManagedProxyAgentHostEndpointSettings>(serialized).InVmAccessControlProfileReferenceId,
                Is.EqualTo(settings.InVmAccessControlProfileReferenceId));
        }
    }
}
