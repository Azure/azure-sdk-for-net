// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Anyscale.Models
{
    public partial class AnyscaleJobPatch
    {
        // Rename flattened property from JobUpdateConfiguration to Configuration so it matches
        // AnyscaleJobProperties.Configuration.
        /// <summary> The configuration for the job. </summary>
        [CodeGenMember("JobUpdateConfiguration")]
        public AnyscaleJobConfiguration Configuration
        {
            get => Properties is null ? default : Properties.Configuration;
            set
            {
                if (Properties is null)
                {
                    Properties = new JobUpdateProperties();
                }
                Properties.Configuration = value;
            }
        }
    }
}
