// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Text.Json;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Compute.BulkActions
{
    [CodeGenSerialization(nameof(Identity), SerializationValueHook = nameof(WriteIdentity))]
    public partial class LocationBasedBulkCreateCustomData
    {
        private void WriteIdentity(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            => BulkCreateIdentitySerialization.Write(writer, Identity, options);
    }
}
