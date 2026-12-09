// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.HorizonDB.Models
{
    public partial class ChangeDataCaptureConfigurationPatch
    {
        // Keep the internal properties-wrapper name out of the public patch API.
        /// <summary> Gets or sets the requested configuration state. </summary>
        [CodeGenMember("ChangeDataCaptureConfigurationPropertiesForPatchUpdateDesiredState")]
        public ChangeDataCaptureDesiredState? DesiredState
        {
            get => Properties?.DesiredState;
            set
            {
                Properties ??= new ChangeDataCaptureConfigurationPropertiesForPatchUpdate();
                Properties.DesiredState = value;
            }
        }
    }
}
