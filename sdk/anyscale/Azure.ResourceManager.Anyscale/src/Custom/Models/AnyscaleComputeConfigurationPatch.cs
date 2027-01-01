// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Anyscale.Models
{
    public partial class AnyscaleComputeConfigurationPatch
    {
        // Rename flattened property from ComputeConfigUpdateSpecificationOptions to SpecificationOptions
        // so it matches AnyscaleComputeConfigurationProperties.SpecificationOptions.
        /// <summary> A list of the compute config options. </summary>
        [CodeGenMember("ComputeConfigUpdateSpecificationOptions")]
        public IList<AnyscaleComputeConfigurationProfile> SpecificationOptions
        {
            get
            {
                if (Properties is null)
                {
                    Properties = new ComputeConfigUpdateProperties();
                }
                return Properties.SpecificationOptions;
            }
        }
    }
}
