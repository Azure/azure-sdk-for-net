// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // NetAppElasticVolumeUpdateProperties is generated from the instantiated
    // Azure.ResourceManager.Foundations.ResourceUpdateModel used by the PATCH operation,
    // not from an addressable service model in the NetApp TypeSpec files. Because there is
    // no TypeSpec declaration to target with @@clientName, use CodeGenType to keep the
    // shorter v1.15-compatible SDK name.
    [CodeGenType("NetAppElasticVolumeUpdateProperties")]
    public partial class NetAppElasticVolumePatchProperties
    {
        // Preserve the 1.21.0 GA backward-compatibility constructor accepting flattened exportRules and smbEncryption parameters.
        /// <summary> Initializes a new instance of <see cref="NetAppElasticVolumePatchProperties"/>. </summary>
        /// <param name="size"> Maximum size allowed for a volume in bytes. Valid values are in the range 1GiB to 16TiB. Values expressed in bytes as multiples of 1 GiB. </param>
        /// <param name="exportRules"> Export policy rule. </param>
        /// <param name="dataProtection"> Data protection configuration option for the volume, including snapshot policies and backup. </param>
        /// <param name="snapshotDirectoryVisibility"> Controls the visibility of the volume's read-only snapshot directory, which provides access to each of the volume's snapshots. </param>
        /// <param name="smbEncryption"> Used to enable or disable encryption for in-flight SMB data volume. This flag can be modified during Elastic volume update operation as well. Only applicable for SMB protocol Elastic volumes. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public NetAppElasticVolumePatchProperties(
            long? size = default,
            IEnumerable<ElasticExportPolicyRule> exportRules = null,
            ElasticVolumeDataProtectionPatchProperties dataProtection = null,
            SnapshotDirectoryVisibility? snapshotDirectoryVisibility = default,
            ElasticSmbEncryption? smbEncryption = default)
        {
            Size = size;
            if (exportRules is not null)
            {
                ExportPolicy = new ElasticExportPolicy(exportRules.ToList(), additionalBinaryDataProperties: null);
            }
            DataProtection = dataProtection;
            SnapshotDirectoryVisibility = snapshotDirectoryVisibility;
            if (smbEncryption.HasValue)
            {
                SmbProperties = new ElasticSmbPatchProperties(smbEncryption, additionalBinaryDataProperties: null);
            }
        }
    }
}
