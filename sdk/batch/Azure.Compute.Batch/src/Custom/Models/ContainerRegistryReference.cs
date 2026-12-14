// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ComponentModel;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Compute.Batch
{
    public partial class ContainerRegistryReference
    {
        /// <summary> Gets or sets the registry server, such as <c>myregistry.azurecr.io</c>. If omitted, the default is <c>docker.io</c>. </summary>
        [CodeGenMember("RegistryServerUri")]
        public string RegistryServer { get; set; }

        /// <summary> Gets or sets the registry server as a <see cref="Uri"/>. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Uri RegistryServerUri
        {
            get => RegistryServer == null ? null : new Uri(RegistryServer, UriKind.RelativeOrAbsolute);
            set => RegistryServer = value?.OriginalString;
        }
    }
}
