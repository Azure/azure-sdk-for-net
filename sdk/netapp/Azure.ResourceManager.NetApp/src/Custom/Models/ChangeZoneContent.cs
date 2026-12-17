// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional-default constructor (allowing null / parameterless construction) and mutable NewZone setter.
    [CodeGenSuppress("ChangeZoneContent", typeof(string))]
    public partial class ChangeZoneContent
    {
        // Preserve 1.21.0 GA optional parameter default and null-accepting initialization.
        /// <summary> Initializes a new instance of <see cref="ChangeZoneContent"/>. </summary>
        /// <param name="newZone"> Availability zone to move Zone Redundant elastic capacity pool to. </param>
        public ChangeZoneContent(string newZone = null)
        {
            NewZone = newZone;
        }

        // Preserve 1.21.0 GA mutable setter on NewZone.
        /// <summary> Availability zone to move Zone Redundant elastic capacity pool to. </summary>
        public string NewZone { get; set; }
    }
}
