// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Text.Json;
using System.Text.Json.Serialization;

namespace Azure.Data.Cosmos;

[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(CosmosDatabaseProperties))]
[JsonSerializable(typeof(CosmosContainerProperties))]
[JsonSerializable(typeof(CosmosThroughputProperties))]
[JsonSerializable(typeof(JsonElement))]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(long))]
internal partial class CosmosJsonContext : JsonSerializerContext
{
    // Management queries historically match property names case-insensitively; management CRUD does not.
    internal static CosmosJsonContext Feed { get; } = new(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
}