// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.Core;
using Azure.ResourceManager.Models;
using Azure.ResourceManager.Resources.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Resources
{
    // Preserve the ResourceData base type and constructor that does not expose the discriminator.
    [CodeGenSuppress(".ctor", typeof(AzureLocation), typeof(ScriptType))]
    public partial class ArmDeploymentScriptData : ResourceData
    {
        /// <summary> Initializes a new instance of <see cref="ArmDeploymentScriptData"/>. </summary>
        /// <param name="location"> The location of the ACI and the storage account for the deployment script. </param>
        public ArmDeploymentScriptData(AzureLocation location) : this(location, default)
        {
        }

        internal ArmDeploymentScriptData(AzureLocation location, ScriptType kind)
        {
            Location = location;
            Tags = new ChangeTrackingDictionary<string, string>();
            Kind = kind;
        }
    }
}
