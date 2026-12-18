// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.DataTransfer.Models
{
    public readonly partial struct DataClass
    {
        /// <summary> API SDK data class. </summary>
        [CodeGenMember("ApiSDK")]
        public static DataClass ApiSdk { get; } = new DataClass(ApiSDKValue);
    }
}
