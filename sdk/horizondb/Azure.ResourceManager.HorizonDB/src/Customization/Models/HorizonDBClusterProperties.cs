// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.HorizonDB.Models
{
    public partial class HorizonDBClusterProperties
    {
        // A cluster without a designated pool omits the readWritePool wrapper.
        /// <summary> Gets the resource ID of the designated pool, or null when no pool is designated. </summary>
        [CodeGenMember("DesignatedPoolResourceId")]
        public ResourceIdentifier DesignatedPoolResourceId => ReadWritePool?.DesignatedPoolResourceId;
    }
}
