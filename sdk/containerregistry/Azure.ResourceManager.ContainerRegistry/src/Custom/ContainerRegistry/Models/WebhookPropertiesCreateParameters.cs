// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Microsoft.TypeSpec.Generator.Customizations;

// NOTE: The following customization is intentionally retained for backward compatibility.
namespace Azure.ResourceManager.ContainerRegistry.Models
{
    // Guard null ServiceUri during serialization so webhook creation models constructed with
    // unset ServiceUri (via the GA 1.4.0 model factory or property initializers) do not throw NullReferenceException.
    [CodeGenSerialization(nameof(ServiceUri), "serviceUri", SerializationValueHook = nameof(WriteServiceUri))]
    internal partial class WebhookPropertiesCreateParameters
    {
        /// <summary> The service URI for the webhook to post notifications. </summary>
        [WirePath("serviceUri")]
        public Uri ServiceUri { get; set; }

        private void WriteServiceUri(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            if (ServiceUri is null)
            {
                writer.WriteNullValue();
                return;
            }

            writer.WriteStringValue(ServiceUri.IsAbsoluteUri ? ServiceUri.AbsoluteUri : ServiceUri.OriginalString);
        }
    }
}
