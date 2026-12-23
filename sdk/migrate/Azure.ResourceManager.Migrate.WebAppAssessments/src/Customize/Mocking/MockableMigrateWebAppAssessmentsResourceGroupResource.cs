// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Migrate.WebAppAssessments.Mocking
{
    // The generated singleton accessor drops the skipped assessment-project parent.
    // Generator tracking: https://github.com/Azure/azure-sdk-for-net/issues/65857.
    [CodeGenSuppress("GetWebAppGraphAssessmentOptions")]
    public partial class MockableMigrateWebAppAssessmentsResourceGroupResource
    {
        // Use the full singleton identifier rather than appending "default" to assessmentProjects.
        /// <summary> Gets the web app assessment options for an assessment project. </summary>
        /// <param name="projectName"> The assessment project name. </param>
        /// <returns> The assessment options resource. </returns>
        public virtual WebAppGraphAssessmentOptionsResource GetWebAppGraphAssessmentOptions(string projectName)
        {
            Argument.AssertNotNullOrEmpty(projectName, nameof(projectName));
            ResourceIdentifier id = WebAppGraphAssessmentOptionsResource.CreateResourceIdentifier(
                Id.SubscriptionId, Id.ResourceGroupName, projectName);
            return new WebAppGraphAssessmentOptionsResource(Client, id);
        }
    }
}
