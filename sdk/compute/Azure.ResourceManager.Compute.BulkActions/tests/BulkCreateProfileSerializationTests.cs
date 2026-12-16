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
    public class BulkCreateProfileSerializationTests
    {
        [Test]
        public void CustomCreateSerializesComputeProfileAndOverridesWithoutServiceValidation()
        {
            var data = new LocationBasedBulkCreateCustomData
            {
                Properties = new BulkCreateCustomProperties(1, new ComputeProfile(new BulkActionVMProperties { Priority = "Low" }))
                {
                    OverridesProfile = new BulkCreateCustomOverridesProfile()
                }
            };
            data.Properties.OverridesProfile.Overrides.Add(new BulkCreateCustomOverride
            {
                VirtualMachineName = "vm",
                VirtualMachineProfile = new BulkActionVMProperties { Priority = "SpotPlus" }
            });

            using RequestContent content = LocationBasedBulkCreateCustomData.ToRequestContent(data);
            using var stream = new MemoryStream();
            content.WriteTo(stream, default);
            stream.Position = 0;
            using var request = JsonDocument.Parse(stream);
            var properties = request.RootElement.GetProperty("properties");
            Assert.That(properties.GetProperty("computeProfile").GetProperty("virtualMachineProfile").GetProperty("priority").GetString(), Is.EqualTo("Low"));
            Assert.That(properties.GetProperty("overridesProfile").GetProperty("overrides")[0].GetProperty("virtualMachineProfile").GetProperty("priority").GetString(), Is.EqualTo("SpotPlus"));
        }

        [TestCase("Regular", "TrustedLaunch")]
        [TestCase("Spot", "ConfidentialVM")]
        [TestCase("FuturePriority", "FutureSecurityType")]
        [TestCase("Low", "Standard")]
        public void CreatePreservesPriorityAndSecurityValues(string priority, string securityType)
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
