// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Globalization;
using System.Text.Json;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Compute.Batch
{
    [CodeGenSerialization(nameof(DiskReadIops), DeserializationValueHook = nameof(DeserializeDiskIops))]
    [CodeGenSerialization(nameof(DiskWriteIops), DeserializationValueHook = nameof(DeserializeDiskIops))]
    public partial class BatchPoolResourceStatistics
    {
        private static void DeserializeDiskIops(JsonProperty property, ref long value)
        {
            value = property.Value.ValueKind == JsonValueKind.String
                ? long.Parse(property.Value.GetString(), CultureInfo.InvariantCulture)
                : property.Value.GetInt64();
        }
    }
}
