// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ClientModel.Primitives;
using System.ComponentModel;
using System.Text.Json;
using Microsoft.TypeSpec.Generator.Customizations;

// NOTE: The following customization is intentionally retained for backward compatibility.
namespace Azure.ResourceManager.ContainerRegistry.Models
{
    // Serialize relative URIs (such as bare hostnames like 'mcr.microsoft.com' set via RegistryAddress)
    // using OriginalString instead of AbsoluteUri, which throws InvalidOperationException on relative URIs.
    [CodeGenSerialization(nameof(RegistryUri), "registryUri", SerializationValueHook = nameof(WriteRegistryUri))]
    public partial class ContainerRegistryImportSource
    {
        /// <summary> The address of the source registry (e.g. 'mcr.microsoft.com'). </summary>
        [WirePath("registryUri")]
        [Obsolete("RegistryUri is deprecated, use RegistryAddress instead")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Uri RegistryUri { get; set; }

        /// <summary> The address of the source registry (e.g. 'mcr.microsoft.com'). </summary>
        [WirePath("registryUri")]
        public string RegistryAddress
        {
            // Legacy factories accept registry addresses such as 'mcr.microsoft.com',
            // not just absolute URIs. Keep the supplied text for compatibility.
            get => RegistryUri?.OriginalString;
            set => RegistryUri = value == null ? null : new Uri(value, UriKind.RelativeOrAbsolute);
        }

        private void WriteRegistryUri(Utf8JsonWriter writer, ModelReaderWriterOptions options) =>
            writer.WriteStringValue(RegistryUri.IsAbsoluteUri ? RegistryUri.AbsoluteUri : RegistryUri.OriginalString);
    }
}
