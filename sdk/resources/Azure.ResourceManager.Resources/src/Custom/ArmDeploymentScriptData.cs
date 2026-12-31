// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using Azure.Core;
using Azure.ResourceManager.Resources.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Resources
{
    // Preserve the published constructor without exposing the script discriminator.
    [CodeGenSuppress(".ctor", typeof(ScriptType), typeof(AzureLocation))]
    public partial class ArmDeploymentScriptData
    {
        /// <summary> Initializes a new instance of <see cref="ArmDeploymentScriptData"/>. </summary>
        /// <param name="location"> The location of the ACI and the storage account for the deployment script. </param>
        public ArmDeploymentScriptData(AzureLocation location) : this(default, location)
        {
        }

        internal ArmDeploymentScriptData(ScriptType kind, AzureLocation location)
        {
            Kind = kind;
            Tags = new ChangeTrackingDictionary<string, string>();
            Location = location;
        }
    }
}
