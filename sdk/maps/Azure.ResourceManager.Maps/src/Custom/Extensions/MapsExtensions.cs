// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#pragma warning disable CS0618

using System;
using System.ComponentModel;
using Azure.Core;

namespace Azure.ResourceManager.Maps
{
    public static partial class MapsExtensions
    {
        // Backward compat: Azure Maps Creator was retired on September 30, 2025 and removed in API version 2026-12-01.
        // Preserves the GA 1.1.0 extension method as obsolete so existing callers remain binary- and source-compatible.
        /// <summary>
        /// Gets an object representing a <see cref="MapsCreatorResource"/> along with the instance operations that can be performed on it but with no data.
        /// You can use <see cref="MapsCreatorResource.CreateResourceIdentifier"/> to create a <see cref="MapsCreatorResource"/> <see cref="ResourceIdentifier"/> from its components.
        /// </summary>
        /// <param name="client"> The <see cref="ArmClient"/> instance the method will execute against. </param>
        /// <param name="id"> The resource ID of the resource to get. </param>
        /// <returns> Returns a <see cref="MapsCreatorResource"/> object. </returns>
        [Obsolete("This method is obsolete and will be removed in a future version. Azure Maps Creator was retired on September 30, 2025.", false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static MapsCreatorResource GetMapsCreatorResource(this ArmClient client, ResourceIdentifier id)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");
    }
}
