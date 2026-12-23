// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Azure.ResourceManager.Resources;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Migrate.WebAppAssessments
{
    // Expose the project parameter omitted by singleton accessor generation.
    // Generator tracking: https://github.com/Azure/azure-sdk-for-net/issues/65857.
    [CodeGenSuppress("GetWebAppGraphAssessmentOptions", typeof(ResourceGroupResource))]
    public static partial class MigrateWebAppAssessmentsExtensions
    {
        // Retain the mockable dispatch used by the generated extension methods.
        /// <summary> Gets the web app assessment options for an assessment project. </summary>
        /// <param name="resourceGroupResource"> The resource group containing the project. </param>
        /// <param name="projectName"> The assessment project name. </param>
        /// <returns> The assessment options resource. </returns>
        public static WebAppGraphAssessmentOptionsResource GetWebAppGraphAssessmentOptions(
            this ResourceGroupResource resourceGroupResource, string projectName)
        {
            Argument.AssertNotNull(resourceGroupResource, nameof(resourceGroupResource));
            return GetMockableMigrateWebAppAssessmentsResourceGroupResource(resourceGroupResource)
                .GetWebAppGraphAssessmentOptions(projectName);
        }
    }
}
