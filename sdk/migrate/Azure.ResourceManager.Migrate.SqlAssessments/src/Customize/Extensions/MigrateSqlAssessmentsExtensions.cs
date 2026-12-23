// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.ResourceManager.Migrate.SqlAssessments.Mocking;
using Azure.ResourceManager.Resources;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Migrate.SqlAssessments
{
    // The generated singleton factory omits the assessment project's name and ID segment.
    [CodeGenSuppress("GetSqlGraphAssessmentOptions", typeof(ResourceGroupResource))]
    public static partial class MigrateSqlAssessmentsExtensions
    {
        // Route through the mockable client while requiring the missing parent name.
        /// <summary> Gets the SQL assessment options for an assessment project. </summary>
        /// <param name="resourceGroupResource"> The resource group containing the project. </param>
        /// <param name="projectName"> The assessment project name. </param>
        /// <returns> The SQL assessment options resource. </returns>
        public static SqlGraphAssessmentOptionsResource GetSqlGraphAssessmentOptions(
            this ResourceGroupResource resourceGroupResource, string projectName)
        {
            Argument.AssertNotNull(resourceGroupResource, nameof(resourceGroupResource));
            return GetMockableMigrateSqlAssessmentsResourceGroupResource(resourceGroupResource)
                .GetSqlGraphAssessmentOptions(projectName);
        }
    }
}
