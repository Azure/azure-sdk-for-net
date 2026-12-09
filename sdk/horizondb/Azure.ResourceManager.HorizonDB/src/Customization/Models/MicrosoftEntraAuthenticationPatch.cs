// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.HorizonDB.Models
{
    public partial class MicrosoftEntraAuthenticationPatch
    {
        // Keep the internal properties-wrapper name out of the public patch API.
        /// <summary> Gets or sets the target Microsoft Entra authentication state. Omission preserves the current state. </summary>
        [CodeGenMember("MicrosoftEntraAuthenticationPropertiesForPatchUpdateState")]
        public HorizonDBAuthenticationState? State
        {
            get => Properties?.State;
            set
            {
                Properties ??= new MicrosoftEntraAuthenticationPropertiesForPatchUpdate();
                Properties.State = value;
            }
        }
    }
}
