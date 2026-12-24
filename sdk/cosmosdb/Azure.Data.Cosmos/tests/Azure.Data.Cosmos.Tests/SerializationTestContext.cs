// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Text.Json.Serialization;

namespace Azure.Data.Cosmos.Tests;

internal sealed record TestItem([property: JsonPropertyName("id")] string Id);

[JsonSerializable(typeof(TestItem))]
[JsonSerializable(typeof(LiveItem))]
[JsonSerializable(typeof(CosmosChangeFeedItem<int?>), TypeInfoPropertyName = "NullableIntChange")]
[JsonSerializable(typeof(int[]))]
[JsonSerializable(typeof(bool))]
[JsonSerializable(typeof(string))]
internal partial class SerializationTestContext : JsonSerializerContext { }