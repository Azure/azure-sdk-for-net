// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Monitor.CloudHealth
{
    [CodeGenSuppress("CloudHealthClientOptions", typeof(ServiceVersion))]
    public partial class CloudHealthClientOptions
    {
        /// <summary> Initializes a new instance of CloudHealthClientOptions. </summary>
        /// <param name="version"> The service version. </param>
        public CloudHealthClientOptions(ServiceVersion version = LatestVersion)
        {
            Version = version switch
            {
                ServiceVersion.V2026_10_01_Preview => "2026-10-01-preview",
                _ => throw new ArgumentOutOfRangeException(nameof(version), version, "The service version is not supported.")
            };
            ConfigureLogging();
        }
    }
}
