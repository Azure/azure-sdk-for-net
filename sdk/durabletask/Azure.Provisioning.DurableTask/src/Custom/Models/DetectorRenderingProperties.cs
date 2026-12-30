// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.Provisioning;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Provisioning.DurableTask
{
    public partial class DetectorRenderingProperties
    {
        private BicepValue<int> _type;

        // The service contract uses integer rendering codes, while provisioning enums serialize as strings.
        /// <summary> Gets the Type. </summary>
        [CodeGenMember("Type")]
        public BicepValue<int> Type
        {
            get
            {
                Initialize();
                return _type;
            }
        }

        partial void DefineAdditionalProperties()
        {
            _type = DefineProperty<int>(nameof(Type), new string[] { "type" }, isOutput: true);
        }
    }
}
