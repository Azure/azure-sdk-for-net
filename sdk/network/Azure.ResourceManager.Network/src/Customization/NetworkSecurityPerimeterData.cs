// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Azure.ResourceManager.Network.Models;

namespace Azure.ResourceManager.Network
{
    // Expose the remote ARM ID consistently with the perimeter link models without changing the service's empty-string representation.
    public partial class NetworkSecurityPerimeterData
    {
        // Keep string wire storage so primary perimeters with an empty ID still round-trip without constructing an invalid ResourceIdentifier.
        /// <summary> Gets or sets the resource ID of the primary network security perimeter in another region. Required for a geo-linked perimeter and immutable after creation. </summary>
        /// <remarks> An absent or empty service value is exposed as <see langword="null"/> for a primary perimeter. </remarks>
        [WirePath("properties.remotePerimeterId")]
        public ResourceIdentifier RemotePerimeterId
        {
            get => string.IsNullOrEmpty(Properties?.RemotePerimeterId) ? null : new ResourceIdentifier(Properties.RemotePerimeterId);
            set
            {
                Properties ??= new NetworkSecurityPerimeterProperties();
                Properties.RemotePerimeterId = value;
            }
        }
    }
}
