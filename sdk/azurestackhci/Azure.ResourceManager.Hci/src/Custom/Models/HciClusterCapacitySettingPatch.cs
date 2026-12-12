// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Hci.Models
{
    public partial class HciClusterCapacitySettingPatch
    {
        /// <summary> Updated placement policy to apply to capacity calculations. </summary>
        // Rename flattened CapacitySettingPatchAppliedPolicy to AppliedPolicy to match CapacitySettingProperties.
        [CodeGenMember("CapacitySettingPatchAppliedPolicy")]
        [WirePath("properties.appliedPolicy")]
        public AppliedCapacityPolicy AppliedPolicy
        {
            get
            {
                return Properties is null ? default : Properties.AppliedPolicy;
            }
            set
            {
                if (Properties is null)
                {
                    Properties = new CapacitySettingPatchProperties();
                }
                Properties.AppliedPolicy = value;
            }
        }
    }
}
