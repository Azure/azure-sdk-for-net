// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.HorizonDB.Models
{
    public partial class ChangeDataCaptureDestinationPatch
    {
        // Keep the internal properties-wrapper name out of the public patch API.
        /// <summary> Gets or sets the requested destination state. </summary>
        [CodeGenMember("ChangeDataCaptureDestinationPropertiesForPatchUpdateDesiredState")]
        public ChangeDataCaptureDesiredState? DesiredState
        {
            get => Properties?.DesiredState;
            set
            {
                Properties ??= new ChangeDataCaptureDestinationPropertiesForPatchUpdate();
                Properties.DesiredState = value;
            }
        }
    }
}
