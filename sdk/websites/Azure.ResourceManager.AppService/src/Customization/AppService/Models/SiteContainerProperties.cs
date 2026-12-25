// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.AppService.Models
{
    // Retain the nullable IsMain contract shipped in GA 1.5.0.
    /// <summary> SiteContainer resource specific properties. </summary>
    internal partial class SiteContainerProperties
    {
        // GA 1.5.0 allowed omission and clearing; the current required TypeSpec bool otherwise defaults to false.
        /// <summary> Whether the container is the main site container. </summary>
        [CodeGenMember("IsMain")]
        [WirePath("isMain")]
        public bool? IsMain { get; set; }
    }
}
