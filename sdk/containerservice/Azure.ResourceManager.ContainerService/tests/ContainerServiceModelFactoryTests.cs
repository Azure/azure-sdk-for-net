// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text.Json;
using Azure.ResourceManager.ContainerService.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.ContainerService.Tests
{
    public class ContainerServiceModelFactoryTests
    {
        [Test]
        public void StorageFactoryPreservesGaOptionalAndPositionalArguments()
        {
            Assert.IsNull(ArmContainerServiceModelFactory.ManagedClusterStorageProfile().IsDiskCsiDriverEnabled);
            Assert.IsTrue(ArmContainerServiceModelFactory.ManagedClusterStorageProfile(isDiskCsiDriverEnabled: true).IsDiskCsiDriverEnabled);
            Assert.IsTrue(ArmContainerServiceModelFactory.ManagedClusterStorageProfile(isFileCsiDriverEnabled: true).IsFileCsiDriverEnabled);
            Assert.IsNull(ArmContainerServiceModelFactory.ManagedClusterStorageProfile(null).IsDiskCsiDriverEnabled);
            var profile = ArmContainerServiceModelFactory.ManagedClusterStorageProfile(null, true, false, null);
            Assert.IsTrue(profile.IsFileCsiDriverEnabled);
            Assert.IsFalse(profile.IsSnapshotControllerEnabled);
            var disk = new ManagedClusterStorageProfileDiskCsiDriver();
            Assert.AreSame(disk, ArmContainerServiceModelFactory.ManagedClusterStorageProfile(diskCsiDriver: disk).DiskCsiDriver);
            Assert.Throws<ArgumentException>(() => ArmContainerServiceModelFactory.ManagedClusterStorageProfile(isDiskCsiDriverEnabled: true, diskCsiDriver: disk));
        }

        [Test]
        public void MachineFactoryPreservesGaOptionalAndPositionalArguments()
        {
            var address = ArmContainerServiceModelFactory.ContainerServiceMachineIPAddress();
            var addresses = new[] { address };
            Assert.IsNull(ArmContainerServiceModelFactory.ContainerServiceMachineProperties().ResourceId);
            Assert.IsNull(ArmContainerServiceModelFactory.ContainerServiceMachineProperties(null).ResourceId);
            CollectionAssert.AreEqual(addresses, ArmContainerServiceModelFactory.ContainerServiceMachineProperties(networkIPAddresses: addresses).NetworkIPAddresses);
            CollectionAssert.AreEqual(addresses, ArmContainerServiceModelFactory.ContainerServiceMachineProperties(addresses).NetworkIPAddresses);
            var id = new Azure.Core.ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Compute/virtualMachines/vm");
            Assert.AreEqual(id, ArmContainerServiceModelFactory.ContainerServiceMachineProperties(resourceId: id).ResourceId);
            Assert.AreEqual(id, ArmContainerServiceModelFactory.ContainerServiceMachineProperties(addresses, id).ResourceId);
            var network = new ContainerServiceMachineNetworkProperties();
            Assert.AreSame(network, ArmContainerServiceModelFactory.ContainerServiceMachineProperties(network: network).Network);
            Assert.Throws<ArgumentException>(() => ArmContainerServiceModelFactory.ContainerServiceMachineProperties(networkIPAddresses: addresses, network: network));
        }

        [Test]
        public void IdentityAndSecurityFactoriesPreserveGaPrefixes()
        {
            var eTag = new ETag("test");
            var manager = new Azure.Core.ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.ContainerService/managedClusters/cluster");
            Assert.AreEqual(eTag, ArmContainerServiceModelFactory.ManagedClusterIdentityBindingData(
                null, null, default, null, null, eTag).ETag);
            var identity = ArmContainerServiceModelFactory.ManagedClusterIdentityBindingData(eTag: eTag, managedBy: manager);
            Assert.AreEqual(eTag, identity.ETag);
            Assert.AreEqual(manager, identity.ManagedBy);
            Assert.IsNull(ArmContainerServiceModelFactory.ManagedClusterIdentityBindingData().ETag);

            var certificates = new[] { new byte[] { 1, 2, 3 } };
            CollectionAssert.AreEqual(certificates, ArmContainerServiceModelFactory.ManagedClusterSecurityProfile(
                null, null, null, null, null, certificates).CustomCATrustCertificates);
            var security = ArmContainerServiceModelFactory.ManagedClusterSecurityProfile(
                customCATrustCertificates: certificates, isImageIntegrityEnabled: true);
            CollectionAssert.AreEqual(certificates, security.CustomCATrustCertificates);
            Assert.IsTrue(security.IsImageIntegrityEnabled);
        }

        [Test]
        public void NetworkAndProxyFactoriesPreserveGaPositionalPrefixes()
        {
            var port = new AgentPoolNetworkPortRange();
            var profile = ArmContainerServiceModelFactory.AgentPoolNetworkProfile(null, new[] { port });
            CollectionAssert.AreEqual(new[] { port }, profile.AllowedHostPorts);
            var nat = new ManagedClusterNatGatewayProfile();
            var cluster = ArmContainerServiceModelFactory.ContainerServiceNetworkProfile(
                null, null, null, null, null, null, null, null, null, null, null, null, nat);
            Assert.AreSame(nat, cluster.NatGatewayProfile);
            var proxy = ArmContainerServiceModelFactory.ManagedClusterHttpProxyConfig(null, null, null, "certificate");
            Assert.AreEqual("certificate", proxy.TrustedCA);
            Assert.IsEmpty(ArmContainerServiceModelFactory.AgentPoolNetworkProfile(allowedHostPorts: new[] { port }).NodePublicIPPrefixIds);
            Assert.AreSame(nat, ArmContainerServiceModelFactory.ContainerServiceNetworkProfile(natGatewayProfile: nat).NatGatewayProfile);
            Assert.AreEqual("certificate", ArmContainerServiceModelFactory.ManagedClusterHttpProxyConfig(trustedCA: "certificate").TrustedCA);
        }

        [Test]
        public void MachineConstructorCopiesZonesIntoWireRequest()
        {
            var zones = new List<string> { "1", "2" };
            var machine = new ContainerServiceMachineData(zones);
            zones.Clear();

            CollectionAssert.AreEqual(new[] { "1", "2" }, machine.Zones);
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(machine, new ModelReaderWriterOptions("W")).ToString());
            Assert.AreEqual("1", json.RootElement.GetProperty("zones")[0].GetString());
            Assert.IsEmpty(new ContainerServiceMachineData().Zones);
            Assert.Throws<ArgumentNullException>(() => new ContainerServiceMachineData(null));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void LinkedMaintenanceWindowIsComputedOnlyOnWire(bool linked)
        {
            var id = "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.ContainerService/maintenanceWindows/window";
            Assert.IsNull(ArmContainerServiceModelFactory.ContainerServiceMaintenanceConfigurationData().MaintenanceWindow);
            Assert.AreEqual(id, ArmContainerServiceModelFactory.ContainerServiceMaintenanceConfigurationData(
                maintenanceWindowId: new Azure.Core.ResourceIdentifier(id)).MaintenanceWindowId.ToString());
            var configuration = ModelReaderWriter.Read<ContainerServiceMaintenanceConfigurationData>(BinaryData.FromString(
                "{\"properties\":{\"maintenanceWindow\":{\"durationHours\":4},\"timeInWeek\":[{\"day\":\"Monday\",\"hourSlots\":[1]}],\"futureField\":\"preserved\"" +
                (linked ? ",\"maintenanceWindowId\":\"" + id + "\"" : "") + "}}"));

            using var persisted = JsonDocument.Parse(ModelReaderWriter.Write(configuration).ToString());
            Assert.IsTrue(persisted.RootElement.GetProperty("properties").TryGetProperty("maintenanceWindow", out _));
            Assert.AreEqual("preserved", persisted.RootElement.GetProperty("properties").GetProperty("futureField").GetString());
            using var wire = JsonDocument.Parse(ModelReaderWriter.Write(configuration, new ModelReaderWriterOptions("W")).ToString());
            var properties = wire.RootElement.GetProperty("properties");
            Assert.AreEqual(!linked, properties.TryGetProperty("maintenanceWindow", out _));
            Assert.AreEqual(linked, properties.TryGetProperty("maintenanceWindowId", out _));
            Assert.AreEqual(1, properties.GetProperty("timeInWeek")[0].GetProperty("hourSlots")[0].GetInt32());
            Assert.IsFalse(properties.TryGetProperty("futureField", out _));
        }

        [TestCase("Arm", typeof(UpgradeInsightArmImpactedResourceReference))]
        [TestCase("Kubernetes", typeof(UpgradeInsightKubernetesImpactedResourceReference))]
        public void UpgradeInsightPayloadNamesPreserveDiscriminator(string kind, Type expectedType)
        {
            var resourceId = "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Compute/virtualMachines/vm";
            var json = BinaryData.FromString(
                $"{{\"kind\":\"{kind}\",\"resourceType\":\"Pod\",\"resourceId\":\"{resourceId}\",\"namespace\":\"default\",\"name\":\"pod\"}}");
            var payload = ModelReaderWriter.Read<UpgradeInsightImpactedResourceReference>(json);

            Assert.IsInstanceOf(expectedType, payload);
            using var result = JsonDocument.Parse(ModelReaderWriter.Write(payload).ToString());
            Assert.AreEqual(kind, result.RootElement.GetProperty("kind").GetString());
            Assert.AreEqual("Pod", result.RootElement.GetProperty("resourceType").GetString());
            if (payload is UpgradeInsightArmImpactedResourceReference arm)
            {
                Assert.AreEqual(resourceId, arm.ResourceId.ToString());
                Assert.AreEqual(resourceId, result.RootElement.GetProperty("resourceId").GetString());
            }
            else
            {
                var kubernetes = (UpgradeInsightKubernetesImpactedResourceReference)payload;
                Assert.AreEqual("default", kubernetes.Namespace);
                Assert.AreEqual("pod", kubernetes.Name);
                Assert.AreEqual("default", result.RootElement.GetProperty("namespace").GetString());
                Assert.AreEqual("pod", result.RootElement.GetProperty("name").GetString());
            }
        }

        [Test]
        public void UpgradeInsightPayloadPreservesUnknownDiscriminator()
        {
            var payload = ModelReaderWriter.Read<UpgradeInsightImpactedResourceReference>(
                BinaryData.FromString("{\"kind\":\"Future\",\"resourceType\":\"Custom\",\"futureField\":\"value\"}"));

            using var result = JsonDocument.Parse(ModelReaderWriter.Write(payload).ToString());
            Assert.AreEqual("Future", result.RootElement.GetProperty("kind").GetString());
            Assert.AreEqual("Custom", result.RootElement.GetProperty("resourceType").GetString());
            Assert.AreEqual("value", result.RootElement.GetProperty("futureField").GetString());
        }

        [Test]
        public void SecurityProfileFactoryPreservesPositionalNullArguments()
        {
            Expression<Func<ManagedClusterSecurityProfile>> factory =
                () => ArmContainerServiceModelFactory.ManagedClusterSecurityProfile(null, null, null, null, null);
            var call = (MethodCallExpression)factory.Body;
            var profile = factory.Compile()();

            Assert.AreEqual(5, call.Method.GetParameters().Length);
            Assert.IsNull(profile.Defender);
            Assert.IsNull(profile.InfrastructureEncryption);
            Assert.IsNull(profile.IsWorkloadIdentityEnabled);
            Assert.IsEmpty(profile.CustomCATrustCertificates);
        }

        [Test]
        public void ManagedClusterFactoryPreservesPositionalNullArguments()
        {
            Expression<Func<ContainerServiceManagedClusterData>> factory =
                () => ArmContainerServiceModelFactory.ContainerServiceManagedClusterData(
                    null, null, default, null, null, Azure.Core.AzureLocation.EastUS,
                    "Succeeded", null, null, null, null, null, null, null, null,
                    null, null, null, null, null, null, null, null, null, null, true,
                    null, null, null, null, null, null, null, null, null, null, null,
                    null, null, null, null, null, null, null, null, null, null, null,
                    null, null, null, null, null,
                    null, null, null, null, null, null);
            var call = (MethodCallExpression)factory.Body;
            var cluster = factory.Compile()();

            Assert.AreEqual(59, call.Method.GetParameters().Length);
            Assert.AreEqual("Succeeded", cluster.ProvisioningState);
            Assert.AreEqual(true, cluster.IsFipsEnabled);
            Assert.IsNull(cluster.ControlPlaneScalingSize);
            Assert.IsNull(cluster.StatusProvisioningError);
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public void DelegatedIdentityConstructorPreservesOptionalParameters(bool hasResourceId, bool hasReferralResource)
        {
            var resourceId = hasResourceId
                ? new Azure.Core.ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.ManagedIdentity/userAssignedIdentities/identity")
                : null;
            var referralResource = hasReferralResource ? "delegation-id" : null;
            var identity = new ManagedClusterDelegatedIdentity(resourceId, referralResource);

            Assert.AreEqual(resourceId, identity.ResourceId);
            Assert.AreEqual(referralResource, identity.ReferralResource);
            var roundTrip = ModelReaderWriter.Read<ManagedClusterDelegatedIdentity>(ModelReaderWriter.Write(identity));
            Assert.AreEqual(resourceId, roundTrip.ResourceId);
            Assert.AreEqual(referralResource, roundTrip.ReferralResource);
        }

        [TestCase("upgradeOverrideSettings")]
        [TestCase("upgradeSettings")]
        public void ControlPlaneScalingSizePreservesFactoryAndWireValues(string upgradeParameter)
        {
            var overrides = new UpgradeOverrideSettings();
            var factory = typeof(ArmContainerServiceModelFactory).GetMethods()
                .Single(method => method.Name == nameof(ArmContainerServiceModelFactory.ContainerServiceManagedClusterData)
                    && method.GetParameters().Any(parameter => parameter.Name == "controlPlaneScalingSize")
                    && method.GetParameters().Any(parameter => parameter.Name == upgradeParameter));
            var arguments = factory.GetParameters().Select(parameter => parameter.Name switch
            {
                "location" => (object)Azure.Core.AzureLocation.EastUS,
                "upgradeOverrideSettings" => overrides,
                "upgradeSettings" => new ClusterUpgradeSettings { OverrideSettings = overrides },
                "controlPlaneScalingSize" => ManagedClusterControlPlaneScalingSize.H4,
                _ => parameter.HasDefaultValue ? parameter.DefaultValue : null
            }).ToArray();
            var cluster = (ContainerServiceManagedClusterData)factory.Invoke(null, arguments);

            Assert.AreSame(overrides, cluster.UpgradeOverrideSettings);
            Assert.AreEqual(ManagedClusterControlPlaneScalingSize.H4, cluster.ControlPlaneScalingSize);
            cluster.ControlPlaneScalingSize = ManagedClusterControlPlaneScalingSize.Disabled;
            var data = ModelReaderWriter.Write(cluster);
            using var json = JsonDocument.Parse(data.ToString());
            var scalingProfile = json.RootElement.GetProperty("properties").GetProperty("controlPlaneScalingProfile");
            Assert.AreEqual("Disabled", scalingProfile.GetProperty("scalingSize").GetString());
            Assert.IsFalse(scalingProfile.TryGetProperty("controlPlaneScalingSize", out _));
            var roundTrip = ModelReaderWriter.Read<ContainerServiceManagedClusterData>(data);
            Assert.AreEqual(ManagedClusterControlPlaneScalingSize.Disabled, roundTrip.ControlPlaneScalingSize);
        }

        [Test]
        public void ManagedClusterAccessProfilePreservesOptionalFactoryParameters()
        {
            var profile = ArmContainerServiceModelFactory.ManagedClusterAccessProfile();

            Assert.IsNull(profile.KubeConfig);
            Assert.IsNotNull(profile.Tags);
            foreach (var parameter in typeof(ArmContainerServiceModelFactory)
                .GetMethod(nameof(ArmContainerServiceModelFactory.ManagedClusterAccessProfile))
                .GetParameters())
            {
                Assert.IsTrue(parameter.IsOptional, parameter.Name);
            }
        }

        [Test]
        public void ManagedClusterAccessProfilePreservesNamedKubeConfig()
        {
            var kubeConfig = new byte[] { 1, 2, 3 };
            var profile = ArmContainerServiceModelFactory.ManagedClusterAccessProfile(kubeConfig: kubeConfig);

            CollectionAssert.AreEqual(kubeConfig, profile.KubeConfig);
            Assert.IsNotNull(profile.Tags);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void LegacyBooleanNamesPreserveWireNames(bool enabled)
        {
            var cluster = new ContainerServiceManagedClusterData(Azure.Core.AzureLocation.EastUS)
            {
                EnableRbac = enabled,
                DisableLocalAccounts = enabled
            };
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(cluster).ToString());
            var properties = json.RootElement.GetProperty("properties");

            Assert.AreEqual(enabled, properties.GetProperty("enableRBAC").GetBoolean());
            Assert.AreEqual(enabled, properties.GetProperty("disableLocalAccounts").GetBoolean());
            var roundTrip = ModelReaderWriter.Read<ContainerServiceManagedClusterData>(BinaryData.FromString(json.RootElement.GetRawText()));
            Assert.AreEqual(enabled, roundTrip.EnableRbac);
            Assert.AreEqual(enabled, roundTrip.DisableLocalAccounts);
        }

        [Test]
        public void LegacyLinuxProfilePreservesWireValues()
        {
            var profile = ModelReaderWriter.Read<ContainerServiceLinuxProfile>(
                BinaryData.FromString("{\"adminUsername\":\"azureuser\",\"ssh\":{\"publicKeys\":[{\"keyData\":\"ssh-rsa test\"}]}}"));
            var cluster = new ContainerServiceManagedClusterData(Azure.Core.AzureLocation.EastUS)
            {
                LinuxProfile = profile
            };

            Assert.AreSame(profile, cluster.LinuxProfile);
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(cluster).ToString());
            var linux = json.RootElement.GetProperty("properties").GetProperty("linuxProfile");
            Assert.AreEqual("azureuser", linux.GetProperty("adminUsername").GetString());
            Assert.AreEqual("ssh-rsa test", linux.GetProperty("ssh").GetProperty("publicKeys")[0].GetProperty("keyData").GetString());
        }

        [Test]
        public void AgentPoolUpgradeProfileDataDefaults()
        {
            var profile = ArmContainerServiceModelFactory.AgentPoolUpgradeProfileData();

            Assert.IsEmpty(profile.Upgrades);
            Assert.IsEmpty(profile.ComponentsByReleases);
            Assert.IsEmpty(profile.RecentlyUsedVersions);
        }

        [Test]
        public void AgentPoolUpgradeProfileDataPreservesSuppliedVersions()
        {
            var upgrade = ArmContainerServiceModelFactory.AgentPoolUpgradeProfilePropertiesUpgradesItem("1.35.1");
            var recentlyUsedVersion = ArmContainerServiceModelFactory.AgentPoolRecentlyUsedVersion("1.34.3");
            var profile = ArmContainerServiceModelFactory.AgentPoolUpgradeProfileData(
                kubernetesVersion: "1.35.0",
                osType: ContainerServiceOSType.Linux,
                upgrades: new[] { upgrade },
                recentlyUsedVersions: new[] { recentlyUsedVersion },
                latestNodeImageVersion: "AKSUbuntu-2204gen2containerd-202610.20.0");

            Assert.AreEqual("1.35.0", profile.KubernetesVersion);
            Assert.AreEqual(ContainerServiceOSType.Linux, profile.OSType);
            CollectionAssert.AreEqual(new[] { upgrade }, profile.Upgrades);
            CollectionAssert.AreEqual(new[] { recentlyUsedVersion }, profile.RecentlyUsedVersions);
            Assert.AreEqual("AKSUbuntu-2204gen2containerd-202610.20.0", profile.LatestNodeImageVersion);
        }

        [Test]
        public void LegacyGpuManagementModeUsesPreviewProfile()
        {
            var profile = ArmContainerServiceModelFactory.AgentPoolGpuProfile(
                AgentPoolGpuDriver.Install, GpuManagementMode.Managed);

            Assert.AreEqual(GpuManagementMode.Managed, profile.Nvidia.ManagementMode);
            Assert.AreEqual(GpuManagementMode.Managed, profile.NvidiaManagementMode);
            profile.Nvidia.ManagementMode = GpuManagementMode.Unmanaged;
            Assert.AreEqual(GpuManagementMode.Unmanaged, profile.NvidiaManagementMode);
            profile.NvidiaManagementMode = null;
            Assert.IsNull(profile.Nvidia.ManagementMode);
        }

        [Test]
        public void LegacyUpgradeOverrideSettingsPreservesUpgradeGate()
        {
            var cluster = new ContainerServiceManagedClusterData(Azure.Core.AzureLocation.EastUS);
            var settings = new UpgradeOverrideSettings();

            Assert.IsNull(cluster.UpgradeOverrideSettings);
            cluster.UpgradeSettings = new ClusterUpgradeSettings { IsUpgradeGatingEnabled = true };
            cluster.UpgradeOverrideSettings = settings;
            Assert.AreSame(settings, cluster.UpgradeSettings.OverrideSettings);
            Assert.AreSame(settings, cluster.UpgradeOverrideSettings);
            cluster.UpgradeOverrideSettings = null;
            Assert.IsNull(cluster.UpgradeSettings.OverrideSettings);
            Assert.IsTrue(cluster.UpgradeSettings.IsUpgradeGatingEnabled);
        }

        [Test]
        public void UpgradeGatingPreservesExplicitOptOut()
        {
            var pool = new AgentPoolUpgradeSettings { IsUpgradeGatingEnabled = false };
            var data = ModelReaderWriter.Write(pool);
            using var json = JsonDocument.Parse(data.ToString());

            Assert.IsFalse(json.RootElement.GetProperty("upgradeGateSettings").GetProperty("enabled").GetBoolean());
            Assert.IsFalse(ModelReaderWriter.Read<AgentPoolUpgradeSettings>(data).IsUpgradeGatingEnabled);
            Assert.IsFalse(ModelReaderWriter.Read<ClusterUpgradeSettings>(data).IsUpgradeGatingEnabled);
        }

        [Test]
        public void VmSkuAndRestrictionLocationsReadAzureRegions()
        {
            var data = BinaryData.FromString("{\"locations\":[\"eastus\",\"westus2\"]}");
            var sku = ModelReaderWriter.Read<ContainerServiceVmSku>(data);
            var restriction = ModelReaderWriter.Read<ContainerServiceVmSkuRestrictionInfo>(data);
            var expected = new[] { Azure.Core.AzureLocation.EastUS, Azure.Core.AzureLocation.WestUS2 };

            CollectionAssert.AreEqual(expected, sku.Locations);
            CollectionAssert.AreEqual(expected, restriction.Locations);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void LegacyVpaEnabledPreservesAddonAutoscaling(bool enabled)
        {
            var verticalPodAutoscaler = ModelReaderWriter.Read<ManagedClusterVerticalPodAutoscaler>(
                BinaryData.FromString("{\"enabled\":true,\"addonAutoscaling\":\"Enabled\"}"));
            var profile = new ManagedClusterWorkloadAutoScalerProfile
            {
                VerticalPodAutoscaler = verticalPodAutoscaler
            };

            profile.IsVpaEnabled = enabled;

            Assert.AreSame(verticalPodAutoscaler, profile.VerticalPodAutoscaler);
            Assert.AreEqual(enabled, profile.VerticalPodAutoscaler.IsVpaEnabled);
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(profile.VerticalPodAutoscaler).ToString());
            Assert.AreEqual("Enabled", json.RootElement.GetProperty("addonAutoscaling").GetString());
        }

        [Test]
        public void LegacyVpaEnabledCreatesProfileWhenMissing()
        {
            var profile = new ManagedClusterWorkloadAutoScalerProfile();

            profile.IsVpaEnabled = false;

            Assert.IsNotNull(profile.VerticalPodAutoscaler);
            Assert.IsFalse(profile.VerticalPodAutoscaler.IsVpaEnabled);
        }

        [Test]
        public void LegacyVpaEnabledNullClearsProfile()
        {
            var profile = new ManagedClusterWorkloadAutoScalerProfile
            {
                VerticalPodAutoscaler = ModelReaderWriter.Read<ManagedClusterVerticalPodAutoscaler>(
                    BinaryData.FromString("{\"enabled\":true,\"addonAutoscaling\":\"Enabled\"}"))
            };

            profile.IsVpaEnabled = null;

            Assert.IsNull(profile.VerticalPodAutoscaler);
            Assert.IsNull(profile.IsVpaEnabled);
        }

        [Test]
        public void UpgradeOverrideSettingsPreservesWireNames()
        {
            var settings = ModelReaderWriter.Read<UpgradeOverrideSettings>(
                BinaryData.FromString("{\"forceUpgrade\":true,\"until\":\"2026-12-31T00:00:00Z\"}"));
            var cluster = new ContainerServiceManagedClusterData(Azure.Core.AzureLocation.EastUS)
            {
                UpgradeOverrideSettings = settings
            };

            using var json = JsonDocument.Parse(ModelReaderWriter.Write(cluster).ToString());
            var overrides = json.RootElement.GetProperty("properties").GetProperty("upgradeSettings").GetProperty("overrideSettings");
            Assert.IsTrue(overrides.GetProperty("forceUpgrade").GetBoolean());
            var roundTrip = ModelReaderWriter.Read<ContainerServiceManagedClusterData>(BinaryData.FromString(json.RootElement.GetRawText()));
            Assert.IsTrue(roundTrip.UpgradeOverrideSettings.ForceUpgrade);
        }

        [TestCase(nameof(ArmContainerServiceModelFactory.ContainerServiceAgentPoolData))]
        [TestCase(nameof(ArmContainerServiceModelFactory.ManagedClusterAgentPoolProfileProperties))]
        [TestCase(nameof(ArmContainerServiceModelFactory.ManagedClusterAgentPoolProfile))]
        public void AgentPoolFactoriesPreserveGpuProfile(string factoryName)
        {
            var gpuProfile = ArmContainerServiceModelFactory.AgentPoolGpuProfile(
                AgentPoolGpuDriver.Install, GpuManagementMode.Managed);
            var factories = typeof(ArmContainerServiceModelFactory).GetMethods()
                .Where(candidate => candidate.Name == factoryName && candidate.GetParameters().Any(parameter => parameter.Name == "gpuProfile"))
                .ToArray();
            Assert.IsNotEmpty(factories);
            foreach (var method in factories)
            {
                var arguments = method.GetParameters()
                    .Select(parameter => parameter.Name == "gpuProfile" ? (object)gpuProfile : null).ToArray();
                var result = method.Invoke(null, arguments);
                var actual = result switch
                {
                    ContainerServiceAgentPoolData pool => pool.Properties.GpuProfile,
                    ManagedClusterAgentPoolProfileProperties profile => profile.GpuProfile,
                    _ => throw new InvalidOperationException("Unexpected factory result")
                };

                Assert.AreSame(gpuProfile, actual);
                Assert.AreEqual(AgentPoolGpuDriver.Install, actual.Driver);
                Assert.AreEqual(GpuManagementMode.Managed, actual.NvidiaManagementMode);
            }
        }

        [Test]
        public void UpgradeOverrideSettingsPreservesUnknownFields()
        {
            var settings = ModelReaderWriter.Read<UpgradeOverrideSettings>(
                BinaryData.FromString("{\"forceUpgrade\":true,\"futureField\":\"value\"}"));
            var cluster = new ContainerServiceManagedClusterData(Azure.Core.AzureLocation.EastUS)
            {
                UpgradeOverrideSettings = settings
            };

            using var result = JsonDocument.Parse(ModelReaderWriter.Write(cluster).ToString());
            var overrides = result.RootElement.GetProperty("properties").GetProperty("upgradeSettings").GetProperty("overrideSettings");
            Assert.AreEqual("value", overrides.GetProperty("futureField").GetString());
        }
    }
}
