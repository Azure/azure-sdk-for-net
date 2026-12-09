// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.AppService.Models
{
    [CodeGenSuppress("Name")]
    public partial class ApplicationStackResource
    {
        // ApplicationStackResource inherits ResourceData (which defines Name) and flattens
        // ApplicationStack (whose Name property is preserved for GA 1.5.0 compatibility).
        // Suppress the flattened Name property to avoid CS0108 hiding ResourceData.Name and
        // expose the GA 1.5.0 StackName property forwarding to Properties.Name.
        /// <summary> Application stack name. </summary>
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
