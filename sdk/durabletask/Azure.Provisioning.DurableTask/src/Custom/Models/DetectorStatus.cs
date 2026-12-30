// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.Provisioning;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Provisioning.DurableTask
{
    public partial class DetectorStatus
    {
        private BicepValue<int> _statusId;

        // The service contract uses integer status codes, while provisioning enums serialize as strings.
        /// <summary> Gets the StatusId. </summary>
        [CodeGenMember("StatusId")]
        public BicepValue<int> StatusId
        {
            get
            {
                Initialize();
                return _statusId;
            }
        }

        partial void DefineAdditionalProperties()
        {
            _statusId = DefineProperty<int>(nameof(StatusId), new string[] { "statusId" }, isOutput: true);
        }
    }
}
