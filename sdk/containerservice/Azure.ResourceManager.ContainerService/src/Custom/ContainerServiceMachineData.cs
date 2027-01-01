// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Collections.Generic;
using System.Linq;
using Azure.Core;
using Azure.ResourceManager.ContainerService.Models;
using Azure.ResourceManager.Models;
using Microsoft.TypeSpec.Generator.Customizations;

// NOTE: The following customization is intentionally retained for backward compatibility.
namespace Azure.ResourceManager.ContainerService
{
    public partial class ContainerServiceMachineData : ResourceData
    {
        /// <summary> Initializes a new instance of <see cref="ContainerServiceMachineData"/>. </summary>
        public ContainerServiceMachineData()
        {
            Zones = new ChangeTrackingList<string>();
        }

        // The preview makes zones writable on machine requests, but the GA
        // property is read-only. Add construction without changing that contract
        // or retaining a mutable list owned by the caller.
        // https://github.com/Azure/azure-sdk-for-net/pull/65886#discussion_r5044938545
        /// <summary> Initializes a new instance of <see cref="ContainerServiceMachineData"/> with availability zones. </summary>
        /// <param name="zones"> Availability zones for the machine. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="zones"/> is null. </exception>
        public ContainerServiceMachineData(IEnumerable<string> zones)
        {
            Argument.AssertNotNull(zones, nameof(zones));
            Zones = zones.ToList();
        }

        /// <summary> The properties of the machine. </summary>
        [WirePath("properties")]
        public ContainerServiceMachineProperties Properties { get; set; }
    }
}
