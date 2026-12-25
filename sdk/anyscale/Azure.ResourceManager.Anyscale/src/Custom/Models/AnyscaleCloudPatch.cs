// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Anyscale.Models
{
    public partial class AnyscaleCloudPatch
    {
        // Rename flattened property from CloudUpdateAcrResourceId to AcrResourceId so it matches
        // AnyscaleCloudProperties.AcrResourceId (generator prefixes flattened Properties with internal type name).
        /// <summary> Optional Azure Container Registry resource ID for image builds. </summary>
        [CodeGenMember("CloudUpdateAcrResourceId")]
        public ResourceIdentifier AcrResourceId
        {
            get => Properties is null ? default : Properties.AcrResourceId;
            set
            {
                if (Properties is null)
                {
                    Properties = new CloudUpdateProperties();
                }
                Properties.AcrResourceId = value;
            }
        }
    }
}
