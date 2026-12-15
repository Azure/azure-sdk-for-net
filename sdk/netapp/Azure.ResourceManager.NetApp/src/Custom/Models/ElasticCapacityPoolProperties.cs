// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA all-optional constructor (allowing null subnetResourceId and parameterless construction) and mutable property setters.
    [CodeGenSuppress(
        "ElasticCapacityPoolProperties",
        typeof(long),
        typeof(ElasticServiceLevel),
        typeof(NetAppProvisioningState?),
        typeof(ElasticEncryptionConfiguration),
        typeof(double?),
        typeof(ResourceIdentifier),
        typeof(string),
        typeof(ElasticResourceAvailabilityStatus?),
        typeof(ResourceIdentifier))]
    public partial class ElasticCapacityPoolProperties
    {
        // Preserve 1.21.0 GA optional parameter defaults and null-accepting initialization without chaining to the non-null overload.
        /// <summary> Initializes a new instance of <see cref="ElasticCapacityPoolProperties"/>. </summary>
        /// <param name="size"> Provisioned size of the pool (in bytes). Allowed values are 512GiB (549755813888 bytes) or in 1TiB chunks (value in multiple of 1099511627776 bytes). </param>
        /// <param name="serviceLevel"> The service level of the file system. </param>
        /// <param name="provisioningState"> Azure lifecycle management. </param>
        /// <param name="encryption"> Encryption settings for the pool. </param>
        /// <param name="totalThroughputMibps"> Total throughput of the pool in MiB/s. </param>
        /// <param name="subnetResourceId"> The Azure Resource URI for a delegated subnet. Must have the delegation Microsoft.NetApp/elasticVolumes. </param>
        /// <param name="currentZone"> Indicates the current zone of the pool. This can be changed for zoneRedundant service level pool with the changeZone action. </param>
        /// <param name="availabilityStatus"> Current availability status of the resource. </param>
        /// <param name="activeDirectoryConfigResourceId"> The Azure Resource URI for an Active Directory configuration. This is used by all the SMB volumes within the pool. </param>
        public ElasticCapacityPoolProperties(
            long size = 0,
            ElasticServiceLevel serviceLevel = default,
            NetAppProvisioningState? provisioningState = default,
            ElasticEncryptionConfiguration encryption = null,
            double? totalThroughputMibps = default,
            ResourceIdentifier subnetResourceId = null,
            string currentZone = null,
            ElasticResourceAvailabilityStatus? availabilityStatus = default,
            ResourceIdentifier activeDirectoryConfigResourceId = null)
        {
            Size = size;
            ServiceLevel = serviceLevel;
            ProvisioningState = provisioningState;
            Encryption = encryption;
            TotalThroughputMibps = totalThroughputMibps;
            SubnetResourceId = subnetResourceId;
            CurrentZone = currentZone;
            AvailabilityStatus = availabilityStatus;
            ActiveDirectoryConfigResourceId = activeDirectoryConfigResourceId;
        }

        // Preserve 1.21.0 GA mutable setters on read-only-in-spec properties.
        /// <summary> Azure lifecycle management. </summary>
        public NetAppProvisioningState? ProvisioningState { get; set; }

        /// <summary> Total throughput of the pool in MiB/s. </summary>
        public double? TotalThroughputMibps { get; set; }

        /// <summary> Indicates the current zone of the pool. This can be changed for zoneRedundant service level pool with the changeZone action. </summary>
        public string CurrentZone { get; set; }

        /// <summary> Current availability status of the resource. </summary>
        public ElasticResourceAvailabilityStatus? AvailabilityStatus { get; set; }
    }
}
