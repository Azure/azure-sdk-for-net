// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.ResourceManager.Compute.Models;

namespace Azure.ResourceManager.Compute.BulkActions.Models
{
    internal static class BulkCreateProfileValidation
    {
        internal static void Validate(BulkActionVMProperties profile, string path)
        {
            if (profile is null)
            {
                return;
            }

            if (profile.Priority == VirtualMachinePriorityType.Low || profile.Priority == VirtualMachinePriorityType.SpotPlus)
            {
                throw new ArgumentException($"'{profile.Priority}' is not supported for '{path}.Priority' in BulkActions bulk-create requests.", "data");
            }

            if (profile.SecurityProfile?.SecurityType == SecurityType.Standard)
            {
                throw new ArgumentException($"'Standard' is not supported for '{path}.SecurityProfile.SecurityType' in BulkActions bulk-create requests. Leave SecurityType unset to use the service default.", "data");
            }

            if (profile.StorageProfile is { } storage)
            {
                ValidateStorage(storage, $"{path}.StorageProfile");
            }

            RejectIfSet(profile.AdditionalCapabilities?.EnableFips1403Encryption is not null, $"{path}.AdditionalCapabilities.EnableFips1403Encryption");
            RejectIfSet(profile.HardwareProfile?.ProcessorMode is not null, $"{path}.HardwareProfile.ProcessorMode");
            RejectIfSet(profile.HardwareProfile?.VmSizeProperties?.AdditionalProperties.Count > 0, $"{path}.HardwareProfile.VmSizeProperties.AdditionalProperties");
            if (profile.SecurityProfile?.ProxyAgentSettings is { } proxy)
            {
                RejectIfSet(proxy.WireServer?.UseLocalFileRules is not null, $"{path}.SecurityProfile.ProxyAgentSettings.WireServer.UseLocalFileRules");
                RejectIfSet(proxy.Imds?.UseLocalFileRules is not null, $"{path}.SecurityProfile.ProxyAgentSettings.Imds.UseLocalFileRules");
            }

            if (profile.NetworkProfile is { } network)
            {
                ValidateNetwork(network, $"{path}.NetworkProfile");
            }
        }

        private static void ValidateStorage(VirtualMachineStorageProfile storage, string path)
        {
            RejectIfSet(storage.AlignRegionalDisksToVmZone is not null, $"{path}.AlignRegionalDisksToVmZone");
            RejectIfSet(storage.DiskApiVersion is not null, $"{path}.DiskApiVersion");
            if (storage.OSDisk is { } osDisk)
            {
                RejectIfSet(osDisk.StorageFaultDomainAlignment is not null, $"{path}.OSDisk.StorageFaultDomainAlignment");
                RejectIfSet(osDisk.ManagedDisk?.ManagedDiskProperties is not null, $"{path}.OSDisk.ManagedDisk.ManagedDiskProperties");
                RejectIfSet(osDisk.DiffDiskSettings?.EnableFullCaching is not null, $"{path}.OSDisk.DiffDiskSettings.EnableFullCaching");
            }

            for (int i = 0; i < storage.DataDisks.Count; i++)
            {
                var disk = storage.DataDisks[i];
                RejectIfSet(disk?.StorageFaultDomainAlignment is not null, $"{path}.DataDisks[{i}].StorageFaultDomainAlignment");
                RejectIfSet(disk?.DiskIopsReadWrite is not null, $"{path}.DataDisks[{i}].DiskIopsReadWrite");
                RejectIfSet(disk?.DiskMBpsReadWrite is not null, $"{path}.DataDisks[{i}].DiskMBpsReadWrite");
                RejectIfSet(disk?.ManagedDisk?.ManagedDiskProperties is not null, $"{path}.DataDisks[{i}].ManagedDisk.ManagedDiskProperties");
            }
        }

        private static void ValidateNetwork(NetworkProfile network, string path)
        {
            for (int i = 0; i < network.NetworkInterfaceConfigurations.Count; i++)
            {
                var configurations = network.NetworkInterfaceConfigurations[i]?.IPConfigurations;
                if (configurations is null)
                {
                    continue;
                }

                for (int j = 0; j < configurations.Count; j++)
                {
                    var config = configurations[j];
                    var configPath = $"{path}.NetworkInterfaceConfigurations[{i}].IPConfigurations[{j}]";
                    RejectIfSet(config?.PrivateIPAddressPrefixLength is not null, $"{configPath}.PrivateIPAddressPrefixLength");
                    var tags = config?.PublicIPAddressConfiguration?.IPTags;
                    if (tags is null)
                    {
                        continue;
                    }

                    for (int k = 0; k < tags.Count; k++)
                    {
                        RejectIfSet(tags[k]?.FirstPartyServiceTagId is not null, $"{configPath}.PublicIPAddressConfiguration.IPTags[{k}].FirstPartyServiceTagId");
                    }
                }
            }
        }

        private static void RejectIfSet(bool isSet, string path)
        {
            if (isSet)
            {
                throw new ArgumentException($"'{path}' is not supported by BulkActions bulk-create requests. Leave this property unset.", "data");
            }
        }
    }
}
