// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Anyscale.Models
{
    public partial class AnyscaleServicePatch
    {
        // Rename flattened property from ServiceUpdateDeploymentConfiguration to DeploymentConfiguration
        // so it matches AnyscaleServiceProperties.DeploymentConfiguration.
        /// <summary> Deployment config of the Anyscale service. </summary>
        [CodeGenMember("ServiceUpdateDeploymentConfiguration")]
        public AnyscaleServiceDeploymentConfiguration DeploymentConfiguration
        {
            get => Properties is null ? default : Properties.DeploymentConfiguration;
            set
            {
                if (Properties is null)
                {
                    Properties = new ServiceUpdateProperties();
                }
                Properties.DeploymentConfiguration = value;
            }
        }
    }
}
