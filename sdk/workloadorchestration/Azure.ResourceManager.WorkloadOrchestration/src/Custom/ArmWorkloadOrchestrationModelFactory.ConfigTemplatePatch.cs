// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.WorkloadOrchestration.Models
{
    // Preserve the optional parameters shipped in 1.0.1 when the update wrapper is renamed.
    [CodeGenSuppress("EdgeConfigTemplatePatch", typeof(IDictionary<string, string>), typeof(string))]
    public static partial class ArmWorkloadOrchestrationModelFactory
    {
        /// <summary> Creates a config template patch for mocking. </summary>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="configTemplateUpdateDescription"> Description of config template. </param>
        /// <returns> A new <see cref="Models.EdgeConfigTemplatePatch"/> instance. </returns>
        public static EdgeConfigTemplatePatch EdgeConfigTemplatePatch(IDictionary<string, string> tags = default, string configTemplateUpdateDescription = default)
        {
            return new EdgeConfigTemplatePatch(tags ?? new ChangeTrackingDictionary<string, string>(), configTemplateUpdateDescription is null ? default : new ConfigTemplateUpdateProperties(configTemplateUpdateDescription, default), default);
        }
    }
}
