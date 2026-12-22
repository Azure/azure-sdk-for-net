// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Azure.ResourceManager.ContainerRegistry.Models;

// NOTE: The following customization is intentionally retained for backward compatibility.
namespace Azure.ResourceManager.ContainerRegistry
{
    public partial class ConnectedRegistryData
    {
        // Preserve the GA 1.4.0 nullable Mode property type while forwarding to Properties.Mode for serialization and model factories.
        /// <summary> The mode of the connected registry resource that indicates the permissions of the registry. </summary>
        [WirePath("properties.mode")]
        public ConnectedRegistryMode? Mode
        {
            get
            {
                return Properties is null || Properties.Mode == default ? default(ConnectedRegistryMode?) : Properties.Mode;
            }
            set
            {
                if (value is null && Properties is null)
                {
                    return;
                }
                if (Properties is null)
                {
                    Properties = new ConnectedRegistryProperties();
                }
                Properties.Mode = value.GetValueOrDefault();
            }
        }
    }
}
