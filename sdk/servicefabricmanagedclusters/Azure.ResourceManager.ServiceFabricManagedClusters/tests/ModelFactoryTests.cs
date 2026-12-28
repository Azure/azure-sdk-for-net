// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using Azure.Core;
using Azure.ResourceManager.ServiceFabricManagedClusters.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.ServiceFabricManagedClusters.Tests
{
    public class ModelFactoryTests
    {
        [Test]
        public void FaultSimulationFactoriesPreserveDiscriminator()
        {
            FaultSimulationContent genericContent = ArmServiceFabricManagedClustersModelFactory.FaultSimulationContent("Zone");
            ZoneFaultSimulationContent zoneContent = ArmServiceFabricManagedClustersModelFactory.ZoneFaultSimulationContent();

            Assert.That(ModelReaderWriter.Write(genericContent).ToString(), Does.Contain("\"faultKind\":\"Zone\""));
            Assert.That(ModelReaderWriter.Write(zoneContent).ToString(), Does.Contain("\"faultKind\":\"Zone\""));
        }

        [Test]
        public void InstanceMixAndDiskSettingsUseExpectedWireNames()
        {
            var vmSize = new ServiceFabricManagedNodeTypeVmSize("Standard_D4s_v5") { Rank = 1 };
            var dataDisk = new NodeTypeVmssDataDisk(1, 128, ServiceFabricManagedDataDiskType.PremiumLrs, "E")
            {
                Caching = ServiceFabricManagedDiskCachingType.ReadOnly,
                IsWriteAcceleratorEnabled = true,
                DiskIopsReadWrite = 5000,
                DiskMBpsReadWrite = 200,
            };
            var data = new ServiceFabricManagedNodeTypeData
            {
                SkuProfile = new ServiceFabricManagedNodeTypeSkuProfile(new[] { vmSize })
                {
                    AllocationStrategy = ServiceFabricManagedNodeTypeAllocationStrategy.Prioritized,
                },
                DataDiskCaching = ServiceFabricManagedDiskCachingType.ReadWrite,
                IsDataDiskWriteAcceleratorEnabled = true,
                DataDiskIopsReadWrite = 10000,
                DataDiskMBpsReadWrite = 400,
            };
            data.AdditionalDataDisks.Add(dataDisk);

            string json = ModelReaderWriter.Write(data).ToString();

            Assert.That(json, Does.Contain("\"skuProfile\":{\"vmSizes\":[{\"name\":\"Standard_D4s_v5\",\"rank\":1}],\"allocationStrategy\":\"Prioritized\"}"));
            Assert.That(json, Does.Contain("\"dataDiskCaching\":\"ReadWrite\""));
            Assert.That(json, Does.Contain("\"dataDiskWriteAcceleratorEnabled\":true"));
            Assert.That(json, Does.Contain("\"dataDiskIOPSReadWrite\":10000"));
            Assert.That(json, Does.Contain("\"dataDiskMBpsReadWrite\":400"));
            Assert.That(json, Does.Contain("\"caching\":\"ReadOnly\""));
            Assert.That(json, Does.Contain("\"writeAcceleratorEnabled\":true"));
            Assert.That(json, Does.Contain("\"diskIOPSReadWrite\":5000"));
            Assert.That(json, Does.Contain("\"diskMBpsReadWrite\":200"));

            var roundTrip = ModelReaderWriter.Read<ServiceFabricManagedNodeTypeData>(BinaryData.FromString(json));

            Assert.That(roundTrip.DataDiskMBpsReadWrite, Is.EqualTo(400));
            Assert.That(roundTrip.AdditionalDataDisks[0].DiskMBpsReadWrite, Is.EqualTo(200));
        }

        [Test]
        public void DiskThroughputFactoriesUseMegabytesPerSecond()
        {
            var disk = ArmServiceFabricManagedClustersModelFactory.NodeTypeVmssDataDisk(diskMBpsReadWrite: 200);
            var data = ArmServiceFabricManagedClustersModelFactory.ServiceFabricManagedNodeTypeData(
                proxyAgentSettings: null,
                dataDiskMBpsReadWrite: 400,
                additionalDataDisks: new[] { disk });

            string json = ModelReaderWriter.Write(data).ToString();

            Assert.That(json, Does.Contain("\"dataDiskMBpsReadWrite\":400"));
            Assert.That(json, Does.Contain("\"diskMBpsReadWrite\":200"));
        }

        [Test]
        public void ReimageAllDisksContentUsesExpectedWireNames()
        {
            var content = new ReimageAllDisksContent(new[] { "BE_0" })
            {
                IsForced = true,
            };

            Assert.That(ModelReaderWriter.Write(content).ToString(), Is.EqualTo("{\"nodes\":[\"BE_0\"],\"force\":true}"));
        }

        [Test]
        public void NodeTypeDataFactoryPreservesOptionalParameters()
        {
            ServiceFabricManagedNodeTypeData data = ArmServiceFabricManagedClustersModelFactory.ServiceFabricManagedNodeTypeData(
                isPrimary: true);

            Assert.That(data.IsPrimary, Is.True);
        }

        [Test]
        public void GaModelFactoryCallsRemainSourceCompatible()
        {
            ServiceFabricManagedClusterData omittedClusterData = ArmServiceFabricManagedClustersModelFactory.ServiceFabricManagedClusterData();
            ServiceFabricManagedClusterData nullSkuClusterData = ArmServiceFabricManagedClustersModelFactory.ServiceFabricManagedClusterData(skuName: null);
            ServiceFabricManagedNodeTypeData omittedNodeTypeData = ArmServiceFabricManagedClustersModelFactory.ServiceFabricManagedNodeTypeData();
            ServiceFabricManagedNodeTypeData namedTailNodeTypeData = ArmServiceFabricManagedClustersModelFactory.ServiceFabricManagedNodeTypeData(
                vmManagedIdentityUserAssignedIdentities: null);
            ServiceFabricManagedNodeTypeData positionalTailNodeTypeData = ArmServiceFabricManagedClustersModelFactory.ServiceFabricManagedNodeTypeData(
                default(ResourceIdentifier), // id
                default, // name
                default, // resourceType
                default, // systemData
                default, // isPrimary
                default, // vmInstanceCount
                default, // dataDiskSizeInGB
                default, // dataDiskType
                default, // dataDiskLetter
                default, // placementProperties
                default, // capacities
                default, // applicationPorts
                default, // ephemeralPorts
                default, // vmSize
                default, // vmImagePublisher
                default, // vmImageOffer
                default, // vmImageSku
                default, // vmImageVersion
                default, // vmSecrets
                default, // vmExtensions
                default, // isStateless
                default, // hasMultiplePlacementGroups
                default, // frontendConfigurations
                default, // networkSecurityRules
                default, // additionalDataDisks
                default, // isEncryptionAtHostEnabled
                default, // provisioningState
                default, // isAcceleratedNetworkingEnabled
                default, // useDefaultPublicLoadBalancer
                default, // useTempDataDisk
                default, // isOverProvisioningEnabled
                default, // zones
                default, // isSpotVm
                default, // hostGroupId
                default, // useEphemeralOSDisk
                default, // spotRestoreTimeout
                default, // evictionPolicy
                default, // vmImageResourceId
                default, // subnetId
                default, // vmSetupActions
                default, // securityType
                default, // securityEncryptionType
                default, // isSecureBootEnabled
                default, // isNodePublicIPEnabled
                default, // isNodePublicIPv6Enabled
                default, // vmSharedGalleryImageId
                default, // natGatewayId
                default, // natConfigurations
                default, // vmImagePlan
                default, // serviceArtifactReferenceId
                default, // dscpConfigurationId
                default, // additionalNetworkInterfaceConfigurations
                default, // computerNamePrefix
                default, // vmApplications
                default, // isZoneBalanceEnabled
                default, // isOutboundOnly
                default, // enableResilientEphemeralOsDisk
                default); // vmManagedIdentityUserAssignedIdentities

            Assert.That(omittedClusterData, Is.Not.Null);
            Assert.That(nullSkuClusterData, Is.Not.Null);
            Assert.That(omittedNodeTypeData, Is.Not.Null);
            Assert.That(namedTailNodeTypeData, Is.Not.Null);
            Assert.That(positionalTailNodeTypeData, Is.Not.Null);
        }

        [Test]
        public void ApplicationDataFactoryPreservesOptionalParameters()
        {
            ServiceFabricManagedApplicationData data = ArmServiceFabricManagedClustersModelFactory.ServiceFabricManagedApplicationData(
                location: AzureLocation.SouthCentralUS);

            Assert.That(data.Location, Is.EqualTo(AzureLocation.SouthCentralUS));
        }

        [Test]
        public void UnsupportedVmSizeFactoryPreservesOptionalParameters()
        {
            ServiceFabricManagedUnsupportedVmSize data = ArmServiceFabricManagedClustersModelFactory.ServiceFabricManagedUnsupportedVmSize(
                serviceFabricManagedVmSize: "Standard_D4s_v5");

            Assert.That(data.VmSize, Is.EqualTo("Standard_D4s_v5"));
        }
    }
}
