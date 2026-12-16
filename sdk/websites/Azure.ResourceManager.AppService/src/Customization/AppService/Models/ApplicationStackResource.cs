// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.AppService.Models
{
    public partial class ApplicationStackResource
    {
        // ApplicationStackResource inherits ResourceData (which defines Name) and flattens
        // ApplicationStack (whose Name property must remain ApplicationStack.Name for GA 1.5.0 compatibility,
        // so @@clientName(ApplicationStack.name, "StackName", "csharp") cannot be used).
        // Rename the flattened Name property to StackName via [CodeGenMember] to avoid CS0108 hiding ResourceData.Name.
        /// <summary> Application stack name. </summary>
        [CodeGenMember("Name")]
        [WirePath("properties.name")]
        public string StackName
        {
            get
            {
                return Properties is null ? default : Properties.Name;
            }
            set
            {
                if (Properties is null)
                {
                    Properties = new ApplicationStack();
                }
                Properties.Name = value;
            }
        }
    }
}
