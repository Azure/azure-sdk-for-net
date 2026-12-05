// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Monitor.CloudHealth
{
    [CodeGenSuppress("CloudHealthClientOptions", typeof(CloudHealthClientOptions.ServiceVersion))]
    public partial class CloudHealthClientOptions
    {
        /// <summary> Initializes a new instance of <see cref="CloudHealthClientOptions"/>. </summary>
        /// <param name="version"> The service version. </param>
        /// <exception cref="ArgumentOutOfRangeException"> The service version is not supported. </exception>
        public CloudHealthClientOptions(ServiceVersion version = LatestVersion)
        {
            Version = version switch
            {
                ServiceVersion.V2026_10_01_Preview => "2026-10-01-preview",
                _ => throw new ArgumentOutOfRangeException(nameof(version), version, "Unsupported service version.")
            };
            ConfigureLogging();
        }
    }
}
