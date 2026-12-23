// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional-default constructor (allowing null / parameterless construction) and mutable FilePath setter.
    [CodeGenSuppress("CheckElasticVolumeFilePathAvailabilityContent", typeof(string))]
    public partial class CheckElasticVolumeFilePathAvailabilityContent
    {
        // Preserve 1.21.0 GA optional parameter default and null-accepting initialization.
        /// <summary> Initializes a new instance of <see cref="CheckElasticVolumeFilePathAvailabilityContent"/>. </summary>
        /// <param name="filePath"> A unique file path for the volume. Used when creating mount targets. This needs to be unique within the elastic capacity pool. </param>
        public CheckElasticVolumeFilePathAvailabilityContent(string filePath = null)
        {
            FilePath = filePath;
        }

        // Preserve 1.21.0 GA mutable setter on FilePath.
        /// <summary> A unique file path for the volume. Used when creating mount targets. This needs to be unique within the elastic capacity pool. </summary>
        public string FilePath { get; set; }
    }
}
