// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ComponentModel;

// NOTE: The following customization is intentionally retained for backward compatibility.
namespace Azure.ResourceManager.ServiceFabricManagedClusters.Models
{
    public readonly partial struct ServiceFabricManagedDataDiskType
    {
        // Preserve the GA spelling without reading an uninitialized generated static member.
        /// <summary> Premium SSD V2 locally redundant storage. Best for production and performance sensitive workloads that consistently require low latency and high IOPS and throughput. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static ServiceFabricManagedDataDiskType PremiumV2LRS => PremiumV2Lrs;

        // Preserve the normalized preview spelling while restoring PremiumZrs's GA wire value.
        /// <summary> Standard SSD zone redundant storage. Best for web servers, lightly used enterprise applications and dev/test that need storage resiliency against zone failures. </summary>
        public static ServiceFabricManagedDataDiskType StandardSsdZrs => PremiumZrs;
    }
}
