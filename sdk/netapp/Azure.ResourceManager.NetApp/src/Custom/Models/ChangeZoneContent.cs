// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

namespace Azure.ResourceManager.NetApp.Models
{
    public partial class ChangeZoneContent
    {
        /// <summary> Availability zone to move Zone Redundant elastic capacity pool to. </summary>
        public string NewZone { get; set; }
    }
}
