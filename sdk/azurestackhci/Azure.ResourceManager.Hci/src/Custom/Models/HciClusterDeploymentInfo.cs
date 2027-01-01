// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ComponentModel;

namespace Azure.ResourceManager.Hci.Models
{
    public partial class HciClusterDeploymentInfo
    {
        /// <summary> Storage configuration mode. </summary>
        [Obsolete("This property is no longer supported in the current API version.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [WirePath("storage.configurationMode")]
        public string StorageConfigurationMode { get; set; }

        /// <summary> The name of custom location. </summary>
        // Preserves GA 1.4.0 flattened property after OptionalServices gained additional properties and stopped flattening.
        [EditorBrowsable(EditorBrowsableState.Never)]
        [WirePath("optionalServices.customLocation")]
        public string OptionalServicesCustomLocation
        {
            get
            {
                return OptionalServices is null ? default : OptionalServices.CustomLocation;
            }
            set
            {
                if (OptionalServices is null)
                {
                    OptionalServices = new OptionalServices();
                }
                OptionalServices.CustomLocation = value;
            }
        }
    }
}
