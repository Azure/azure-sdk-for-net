// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Text.Json;

#pragma warning disable SCME0007 // Type is for evaluation purposes only and is subject to change or removal in future updates.

namespace System.ClientModel.Primitives;

internal abstract class ProxyEntry
{
    internal abstract Type ModelType { get; }
    internal abstract bool CanHandleModel(object model, ModelReaderWriterOptions options);
    internal abstract bool CanHandleData(ReadOnlyMemory<byte> data, ModelReaderWriterOptions options);
    internal abstract bool CanHandleReader(Utf8JsonReader reader, ModelReaderWriterOptions options);
    internal abstract object? Create(BinaryData data, ModelReaderWriterOptions options);
    internal abstract object? Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);

    // Returns a serializer that writes the model through this proxy.
    internal abstract IJsonModel<TRequested> Bind<TRequested>(object model);
}

// The closed generic registration fixes the serializer specialization, even when callers
// subsequently use a different base/derived interface. No runtime generic activation is needed.
internal sealed class ModelProxyEntry<T> : ProxyEntry
{
    private readonly PersistableModelProxy<T> _proxy;
    // Serialization calls go through the interfaces, as they do for models, so a proxy that
    // reimplements IPersistableModel<T> or IJsonModel<T> is called the same way on every path.
    private readonly IJsonModel<T> _jsonProxy;

    internal ModelProxyEntry(PersistableModelProxy<T> proxy)
    {
        _proxy = proxy;
        _jsonProxy = proxy;
    }

    internal override Type ModelType => typeof(T);

    internal override bool CanHandleModel(object model, ModelReaderWriterOptions options)
        => model is T typed && _proxy.CanHandle(typed, options);

    internal override bool CanHandleData(ReadOnlyMemory<byte> data, ModelReaderWriterOptions options)
        => _proxy.CanHandle(data, options);

    internal override bool CanHandleReader(Utf8JsonReader reader, ModelReaderWriterOptions options)
        => _proxy.CanHandle(reader, options);

    internal override object? Create(BinaryData data, ModelReaderWriterOptions options)
        => _jsonProxy.Create(data, options);

    internal override object? Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
        => _jsonProxy.Create(ref reader, options);

    internal override IJsonModel<TRequested> Bind<TRequested>(object model) => new BoundProxy<TRequested>(this, model);

    // Each call runs in a proxy scope, so ModelReaderWriterOptions.ProxiedModel returns the bound model
    // to the proxy without changing the options instance the caller supplied. Only writes are checked
    // for re-entry; format queries and reads don't serialize the bound model.
    private sealed class BoundProxy<TRequested> : IJsonModel<TRequested>
    {
        private readonly ModelProxyEntry<T> _entry;
        private readonly object _model;

        internal BoundProxy(ModelProxyEntry<T> entry, object model)
        {
            _entry = entry;
            _model = model;
        }

        public void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            using ProxyScope scope = ProxyScope.EnterWrite(options, _entry, _model);
            _entry._jsonProxy.Write(writer, options);
        }

        public BinaryData Write(ModelReaderWriterOptions options)
        {
            using ProxyScope scope = ProxyScope.EnterWrite(options, _entry, _model);
            return _entry._jsonProxy.Write(options);
        }

        public string GetFormatFromOptions(ModelReaderWriterOptions options)
        {
            using ProxyScope scope = ProxyScope.Enter(options, _entry, _model);
            return _entry._jsonProxy.GetFormatFromOptions(options);
        }

        public TRequested Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
        {
            using ProxyScope scope = ProxyScope.Enter(options, _entry, _model);
            return CastResult(_entry._jsonProxy.Create(ref reader, options));
        }

        public TRequested Create(BinaryData data, ModelReaderWriterOptions options)
        {
            using ProxyScope scope = ProxyScope.Enter(options, _entry, _model);
            return CastResult(_entry._jsonProxy.Create(data, options));
        }

        private static TRequested CastResult(object? result)
        {
            if (result is TRequested typed)
            {
                return typed;
            }
            if (result is null && default(TRequested) is null)
            {
                return default!;
            }
            throw new InvalidOperationException($"The proxy returned a model that is not assignable to {typeof(TRequested).Name}.");
        }
    }
}
