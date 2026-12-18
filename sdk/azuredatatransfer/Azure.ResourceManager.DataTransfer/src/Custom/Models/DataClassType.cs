// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.DataTransfer.Models
{
    public readonly partial struct DataClassType
    {
        /// <summary> API data class type. </summary>
        [CodeGenMember("API")]
        public static DataClassType Api { get; } = new DataClassType(APIValue);
    }
}
