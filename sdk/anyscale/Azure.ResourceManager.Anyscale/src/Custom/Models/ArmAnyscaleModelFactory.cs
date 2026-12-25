// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.Linq;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Anyscale.Models
{
    // Align model factory parameter names with the renamed flattened Patch properties.
    [CodeGenSuppress("AnyscaleCloudPatch", typeof(IDictionary<string, string>), typeof(ResourceIdentifier))]
    [CodeGenSuppress("AnyscaleComputeConfigurationPatch", typeof(IEnumerable<AnyscaleComputeConfigurationProfile>))]
    [CodeGenSuppress("AnyscaleJobPatch", typeof(AnyscaleJobConfiguration))]
    [CodeGenSuppress("AnyscaleServicePatch", typeof(AnyscaleServiceDeploymentConfiguration))]
    public static partial class ArmAnyscaleModelFactory
    {
        /// <summary> Initializes a new instance of <see cref="Models.AnyscaleCloudPatch"/>. </summary>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="acrResourceId"> Optional Azure Container Registry resource ID for image builds. </param>
        /// <returns> A new <see cref="Models.AnyscaleCloudPatch"/> instance for mocking. </returns>
        public static AnyscaleCloudPatch AnyscaleCloudPatch(IDictionary<string, string> tags = default, ResourceIdentifier acrResourceId = default)
        {
            tags ??= new ChangeTrackingDictionary<string, string>();

            return new AnyscaleCloudPatch(tags, acrResourceId is null ? default : new CloudUpdateProperties(acrResourceId, default), default);
        }

        /// <summary> Initializes a new instance of <see cref="Models.AnyscaleComputeConfigurationPatch"/>. </summary>
        /// <param name="specificationOptions"> A list of the compute config options. </param>
        /// <returns> A new <see cref="Models.AnyscaleComputeConfigurationPatch"/> instance for mocking. </returns>
        public static AnyscaleComputeConfigurationPatch AnyscaleComputeConfigurationPatch(IEnumerable<AnyscaleComputeConfigurationProfile> specificationOptions = default)
        {
            return new AnyscaleComputeConfigurationPatch(
                specificationOptions is null ? default : new ComputeConfigUpdateProperties(new AnyscaleComputeConfigurationSpecification(specificationOptions.ToList(), default), default),
                default);
        }

        /// <summary> Initializes a new instance of <see cref="Models.AnyscaleJobPatch"/>. </summary>
        /// <param name="configuration"> The configuration for the job. </param>
        /// <returns> A new <see cref="Models.AnyscaleJobPatch"/> instance for mocking. </returns>
        public static AnyscaleJobPatch AnyscaleJobPatch(AnyscaleJobConfiguration configuration = default)
        {
            return new AnyscaleJobPatch(configuration is null ? default : new JobUpdateProperties(configuration, default), default);
        }

        /// <summary> Initializes a new instance of <see cref="Models.AnyscaleServicePatch"/>. </summary>
        /// <param name="deploymentConfiguration"> Deployment config of the Anyscale service. </param>
        /// <returns> A new <see cref="Models.AnyscaleServicePatch"/> instance for mocking. </returns>
        public static AnyscaleServicePatch AnyscaleServicePatch(AnyscaleServiceDeploymentConfiguration deploymentConfiguration = default)
        {
            return new AnyscaleServicePatch(deploymentConfiguration is null ? default : new ServiceUpdateProperties(deploymentConfiguration, default), default);
        }
    }
}
