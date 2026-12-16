// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.IO;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Compute.BulkActions.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Compute.BulkActions.Tests
{
    public class BulkCreateProfileValidationTests
    {
        [TestCase("""{"priority":"Low"}""", "Priority", "Low")]
        [TestCase("""{"priority":"SpotPlus"}""", "Priority", "SpotPlus")]
        [TestCase("""{"securityProfile":{"securityType":"Standard"}}""", "SecurityProfile.SecurityType", "Standard")]
        [TestCase("""{"storageProfile":{"osDisk":{"createOption":"FromImage","managedDisk":{"additionalDiskProperties":{"managedDiskProperties":{}}}}}}""", "StorageProfile.OSDisk.ManagedDisk.ManagedDiskProperties")]
        [TestCase("""{"storageProfile":{"dataDisks":[{"lun":0,"createOption":"Empty","managedDisk":{"additionalDiskProperties":{"managedDiskProperties":{}}}}]}}""", "StorageProfile.DataDisks[0].ManagedDisk.ManagedDiskProperties")]
        [TestCase("""{"storageProfile":{"osDisk":{"createOption":"FromImage","diffDiskSettings":{"enableFullCaching":false}}}}""", "StorageProfile.OSDisk.DiffDiskSettings.EnableFullCaching")]
        [TestCase("""{"additionalCapabilities":{"enableFips1403Encryption":false}}""", "AdditionalCapabilities.EnableFips1403Encryption")]
        [TestCase("""{"hardwareProfile":{"processorMode":"Deterministic"}}""", "HardwareProfile.ProcessorMode")]
        [TestCase("""{"hardwareProfile":{"vmSizeProperties":{"sdkAuditUnknown":false}}}""", "HardwareProfile.VmSizeProperties.AdditionalProperties")]
        [TestCase("""{"securityProfile":{"proxyAgentSettings":{"wireServer":{"useLocalFileRules":false}}}}""", "SecurityProfile.ProxyAgentSettings.WireServer.UseLocalFileRules")]
        [TestCase("""{"securityProfile":{"proxyAgentSettings":{"imds":{"useLocalFileRules":true}}}}""", "SecurityProfile.ProxyAgentSettings.Imds.UseLocalFileRules")]
        [TestCase("""{"osProfile":{"windowsConfiguration":{"enableVMAgentPlatformUpdates":true}}}""", "OSProfile.WindowsConfiguration.IsVmAgentPlatformUpdatesEnabled")]
        [TestCase("""{"osProfile":{"windowsConfiguration":{"enableVMAgentPlatformUpdates":false}}}""", "OSProfile.WindowsConfiguration.IsVmAgentPlatformUpdatesEnabled")]
        [TestCase("""{"networkProfile":{"interconnectGroupProfile":{}}}""", "NetworkProfile.InterconnectGroupProfile")]
        [TestCase("""{"networkProfile":{"networkInterfaceConfigurations":[{"name":"nic","properties":{"ipConfigurations":[{"name":"ip","properties":{"privateIPAddressPrefixLength":0}}]}}]}}""", "NetworkProfile.NetworkInterfaceConfigurations[0].IPConfigurations[0].PrivateIPAddressPrefixLength")]
        [TestCase("""{"networkProfile":{"networkInterfaceConfigurations":[{"name":"nic","properties":{"ipConfigurations":[{"name":"ip","properties":{"publicIPAddressConfiguration":{"name":"public","properties":{"ipTags":[{"firstPartyServiceTagId":"/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/test/providers/Microsoft.Network/serviceTags/test"}]}}}}]}}]}}""", "NetworkProfile.NetworkInterfaceConfigurations[0].IPConfigurations[0].PublicIPAddressConfiguration.IPTags[0].FirstPartyServiceTagId")]
        public void CreateRejectsUnsupportedFieldsBeforeWritingRequest(string json, string expectedPath, string rejectedValue = null)
        {
            var profile = ModelReaderWriter.Read<BulkActionVMProperties>(BinaryData.FromString(json));
            var shared = new ComputeProfile(profile);
            var basic = new LocationBasedBulkCreateData { Properties = new BulkCreateProperties(1, shared) };
            var custom = new LocationBasedBulkCreateCustomData { Properties = new BulkCreateCustomProperties(1, shared) };

            var basicError = Assert.Throws<ArgumentException>(() => LocationBasedBulkCreateData.ToRequestContent(basic));
            var customError = Assert.Throws<ArgumentException>(() => LocationBasedBulkCreateCustomData.ToRequestContent(custom));
            Assert.That(basicError.Message, Does.Contain($"'Properties.ComputeProfile.VirtualMachineProfile.{expectedPath}'"));
            Assert.That(customError.Message, Is.EqualTo(basicError.Message));

            custom.Properties.ComputeProfile = new ComputeProfile(new BulkActionVMProperties());
            custom.Properties.OverridesProfile = new BulkCreateCustomOverridesProfile();
            custom.Properties.OverridesProfile.Overrides.Add(new BulkCreateCustomOverride { VirtualMachineName = "first" });
            custom.Properties.OverridesProfile.Overrides.Add(new BulkCreateCustomOverride { VirtualMachineName = "second", VirtualMachineProfile = profile });

            var overrideError = Assert.Throws<ArgumentException>(() => LocationBasedBulkCreateCustomData.ToRequestContent(custom));
            Assert.That(overrideError.Message, Does.Contain($"'Properties.OverridesProfile.Overrides[1].VirtualMachineProfile.{expectedPath}'"));
            if (rejectedValue is not null)
            {
                Assert.That(basicError.Message, Does.Contain($"'{rejectedValue}'"));
                Assert.That(overrideError.Message, Does.Contain($"'{rejectedValue}'"));
            }
        }

        [TestCase("Regular", "TrustedLaunch")]
        [TestCase("Spot", "ConfidentialVM")]
        [TestCase("FuturePriority", "FutureSecurityType")]
        public void CreatePreservesOtherPriorityAndSecurityValues(string priority, string securityType)
        {
            var profile = new BulkActionVMProperties
            {
                Priority = priority,
                SecurityProfile = new Compute.Models.SecurityProfile { SecurityType = securityType }
            };
            var data = new LocationBasedBulkCreateData { Properties = new BulkCreateProperties(1, new ComputeProfile(profile)) };
            using RequestContent content = LocationBasedBulkCreateData.ToRequestContent(data);
            using var stream = new MemoryStream();
            content.WriteTo(stream, default);
            stream.Position = 0;
            using var request = JsonDocument.Parse(stream);
            var vm = request.RootElement.GetProperty("properties").GetProperty("computeProfile").GetProperty("virtualMachineProfile");
            Assert.That(vm.GetProperty("priority").GetString(), Is.EqualTo(priority));
            Assert.That(vm.GetProperty("securityProfile").GetProperty("securityType").GetString(), Is.EqualTo(securityType));
        }

        [Test]
        public void CreatePreservesSupportedZeroAndFalseValues()
        {
            var profile = ModelReaderWriter.Read<BulkActionVMProperties>(BinaryData.FromString("""
                {"storageProfile":{"dataDisks":[{"lun":0,"createOption":"Empty","writeAcceleratorEnabled":false}]}}
                """));
            var data = new LocationBasedBulkCreateData { Properties = new BulkCreateProperties(1, new ComputeProfile(profile)) };
            using RequestContent content = LocationBasedBulkCreateData.ToRequestContent(data);
            using var stream = new MemoryStream();
            content.WriteTo(stream, default);
            stream.Position = 0;
            using var request = JsonDocument.Parse(stream);
            var disk = request.RootElement.GetProperty("properties").GetProperty("computeProfile").GetProperty("virtualMachineProfile")
                .GetProperty("storageProfile").GetProperty("dataDisks")[0];
            Assert.That(disk.GetProperty("lun").GetInt32(), Is.Zero);
            Assert.That(disk.GetProperty("writeAcceleratorEnabled").GetBoolean(), Is.False);
            Assert.That(disk.GetProperty("createOption").GetString(), Is.EqualTo("Empty"));
        }

        [Test]
        public void CreatePreservesLinuxVmAgentPlatformUpdatesFalse()
        {
            var profile = ModelReaderWriter.Read<BulkActionVMProperties>(BinaryData.FromString("""
                {"osProfile":{"linuxConfiguration":{"enableVMAgentPlatformUpdates":false}}}
                """));
            var data = new LocationBasedBulkCreateData { Properties = new BulkCreateProperties(1, new ComputeProfile(profile)) };
            using RequestContent content = LocationBasedBulkCreateData.ToRequestContent(data);
            using var stream = new MemoryStream();
            content.WriteTo(stream, default);
            stream.Position = 0;
            using var request = JsonDocument.Parse(stream);
            var linux = request.RootElement.GetProperty("properties").GetProperty("computeProfile").GetProperty("virtualMachineProfile")
                .GetProperty("osProfile").GetProperty("linuxConfiguration");
            Assert.That(linux.GetProperty("enableVMAgentPlatformUpdates").GetBoolean(), Is.False);
        }

        [Test]
        public void CreatePreservesTypedVmSizeProperties()
        {
            var profile = new BulkActionVMProperties
            {
                HardwareProfile = new Compute.Models.VirtualMachineHardwareProfile
                {
                    VmSizeProperties = new Compute.Models.VirtualMachineSizeProperties { VCpusAvailable = 2, VCpusPerCore = 1 }
                }
            };
            var data = new LocationBasedBulkCreateData { Properties = new BulkCreateProperties(1, new ComputeProfile(profile)) };
            using RequestContent content = LocationBasedBulkCreateData.ToRequestContent(data);
            using var stream = new MemoryStream();
            content.WriteTo(stream, default);
            stream.Position = 0;
            using var request = JsonDocument.Parse(stream);
            var size = request.RootElement.GetProperty("properties").GetProperty("computeProfile").GetProperty("virtualMachineProfile")
                .GetProperty("hardwareProfile").GetProperty("vmSizeProperties");
            Assert.That(size.GetProperty("vCPUsAvailable").GetInt32(), Is.EqualTo(2));
            Assert.That(size.GetProperty("vCPUsPerCore").GetInt32(), Is.EqualTo(1));
        }
    }
}
