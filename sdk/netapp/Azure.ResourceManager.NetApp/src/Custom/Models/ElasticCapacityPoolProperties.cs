// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

namespace Azure.ResourceManager.NetApp.Models
{
    public partial class ElasticCapacityPoolProperties
    {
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
