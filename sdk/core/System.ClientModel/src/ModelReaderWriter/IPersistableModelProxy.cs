// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Text.Json;

namespace System.ClientModel.Primitives;

// The non-generic view of PersistableModelProxy<T>, which lets ModelReaderWriterOptions store and call proxies for any
// model type. PersistableModelProxy<T> implements it explicitly, so it isn't part of the public API.
internal interface IPersistableModelProxy
{
    Type ModelType { get; }
    bool CanHandleModel(object model, ModelReaderWriterOptions options);
    bool CanHandleData(ReadOnlyMemory<byte> data, ModelReaderWriterOptions options);
    bool CanHandleReader(Utf8JsonReader reader, ModelReaderWriterOptions options);
    object? Create(BinaryData data, ModelReaderWriterOptions options);
    object? Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);

    // Returns a serializer that writes the model through this proxy.
    IJsonModel<TRequested> Bind<TRequested>(object model);
}
