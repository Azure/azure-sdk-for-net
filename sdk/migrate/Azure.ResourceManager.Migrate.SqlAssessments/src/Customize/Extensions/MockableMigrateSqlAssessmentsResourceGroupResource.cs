// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Migrate.SqlAssessments.Mocking
{
    // The generated singleton factory omits the assessment project's name and ID segment.
    [CodeGenSuppress("GetSqlGraphAssessmentOptions")]
    public partial class MockableMigrateSqlAssessmentsResourceGroupResource
    {
        // Build the complete singleton resource ID rather than an assessment-project ID.
        /// <summary> Gets the SQL assessment options for an assessment project. </summary>
        /// <param name="projectName"> The assessment project name. </param>
        /// <returns> The SQL assessment options resource. </returns>
        public virtual SqlGraphAssessmentOptionsResource GetSqlGraphAssessmentOptions(string projectName)
        {
            Argument.AssertNotNullOrEmpty(projectName, nameof(projectName));
            return new SqlGraphAssessmentOptionsResource(Client,
                SqlGraphAssessmentOptionsResource.CreateResourceIdentifier(
                    Id.SubscriptionId, Id.ResourceGroupName, projectName));
        }
    }
}
