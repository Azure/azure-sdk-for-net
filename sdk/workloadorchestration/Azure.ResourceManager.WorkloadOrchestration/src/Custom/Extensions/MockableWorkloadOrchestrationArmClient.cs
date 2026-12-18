// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Threading;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.WorkloadOrchestration.Mocking
{
    // Suppress spurious ArmClient scope methods generated for child resources of extension resources
    // (SolutionMetadataVersion and HierarchyConfigurationMetadataVersion); their parent resources already
    // expose these accessors. Remove once the generator bug tracked in #65689 is fixed and released.
    [CodeGenSuppress("GetSolutionMetadataVersions", typeof(ResourceIdentifier))]
    [CodeGenSuppress("GetSolutionMetadataVersion", typeof(ResourceIdentifier), typeof(string), typeof(CancellationToken))]
    [CodeGenSuppress("GetSolutionMetadataVersionAsync", typeof(ResourceIdentifier), typeof(string), typeof(CancellationToken))]
    [CodeGenSuppress("GetHierarchyConfigurationMetadataVersions", typeof(ResourceIdentifier))]
    [CodeGenSuppress("GetHierarchyConfigurationMetadataVersion", typeof(ResourceIdentifier), typeof(string), typeof(CancellationToken))]
    [CodeGenSuppress("GetHierarchyConfigurationMetadataVersionAsync", typeof(ResourceIdentifier), typeof(string), typeof(CancellationToken))]
    public partial class MockableWorkloadOrchestrationArmClient
    {
    }
}
