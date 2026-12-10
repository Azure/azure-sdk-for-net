// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Internal;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading;

namespace System.ClientModel.Primitives;

/// <summary>
/// Provides the client options for reading and writing models.
/// </summary>
public class ModelReaderWriterOptions
{
    private const string FrozenProxiesMessage =
        "Proxies cannot be added to the shared ModelReaderWriterOptions.Json or ModelReaderWriterOptions.Xml instances. Create a new options instance to add proxies.";
    private const string UsedProxiesMessage =
        "Proxies cannot be added after the ModelReaderWriterOptions have been used to read or write a model. Add proxies before using the options.";

    private static readonly Dictionary<Type, List<IPersistableModelProxy>> s_noProxies = new();

    private List<IPersistableModelProxy>? _proxies;
    // Lookup built from _proxies the first time the options are used. Proxies can't be added afterward, so it never
    // changes and concurrent operations can share it.
    private Dictionary<Type, List<IPersistableModelProxy>>? _index;
    private bool _isFrozen;

    private static ModelReaderWriterOptions? s_jsonOptions;
    /// <summary>
    /// Default options for writing models into JSON format.
    /// </summary>
    public static ModelReaderWriterOptions Json => s_jsonOptions ??= new ModelReaderWriterOptions("J") { _isFrozen = true };

    private static ModelReaderWriterOptions? s_xmlOptions;
    /// <summary>
    /// Default options for writing models into XML format.
    /// </summary>
    public static ModelReaderWriterOptions Xml => s_xmlOptions ??= new ModelReaderWriterOptions("X") { _isFrozen = true };

    /// <summary>
    /// Initializes a new instance of <see cref="ModelReaderWriterOptions"/>.
    /// </summary>
    /// <param name="format">The format to read and write models.  Pass in 'W' to use the service defined wire format.</param>
    public ModelReaderWriterOptions(string format)
    {
        Format = format;
    }

    internal bool HasProxies => GetProxyIndex().Count > 0;

    /// <summary>
    /// Gets the format to read and write the model.
    /// </summary>
    public string Format { get; }

    /// <summary>
    /// Adds a proxy that reads and writes models of type <typeparamref name="T"/>, and the types derived from it,
    /// with these options.
    /// </summary>
    /// <remarks>
    /// A proxy is considered for any model whose type is <typeparamref name="T"/> or derives from it, regardless of the
    /// static type used to read or write it. Proxies for the most derived type are consulted first, then each base
    /// class in turn; proxies for the same type are consulted in the order they were added. A proxy declines models
    /// and payloads it does not handle through its <c>CanHandle</c> methods. Interfaces implemented by a model are
    /// not consulted. Serializers must resolve nested model proxies and forward the received options.
    /// <para>
    /// Add proxies before using these options. Once they have been used to read or write a model, the proxies can't
    /// change, so the options can be shared by concurrent operations.
    /// </para>
    /// </remarks>
    /// <typeparam name="T">The model type the proxy handles.</typeparam>
    /// <param name="proxy">The proxy to add.</param>
    /// <exception cref="ArgumentNullException"><paramref name="proxy"/> is null.</exception>
    /// <exception cref="InvalidOperationException">These options are the shared <see cref="Json"/> or
    /// <see cref="Xml"/> instance, or they have been used to read or write a model.</exception>
    [Experimental("SCME0007")]
    public void AddProxy<T>(PersistableModelProxy<T> proxy)
    {
        Argument.AssertNotNull(proxy, nameof(proxy));
        AssertCanAddProxies();
        (_proxies ??= []).Add(proxy);
    }

    // Adds proxies collected elsewhere, such as the ones added to client options, keeping their order.
    internal void AddProxies(IEnumerable<IPersistableModelProxy> proxies)
    {
        AssertCanAddProxies();
        (_proxies ??= []).AddRange(proxies);
    }

    private void AssertCanAddProxies()
    {
        if (_isFrozen)
        {
            throw new InvalidOperationException(FrozenProxiesMessage);
        }
        if (Volatile.Read(ref _index) is not null)
        {
            throw new InvalidOperationException(UsedProxiesMessage);
        }
    }

    // Building the lookup marks the options as used, so later AddProxy calls throw instead of changing it.
    private Dictionary<Type, List<IPersistableModelProxy>> GetProxyIndex()
    {
        Dictionary<Type, List<IPersistableModelProxy>>? index = Volatile.Read(ref _index);
        if (index is null)
        {
            index = _proxies is null ? s_noProxies : BuildProxyIndex(_proxies);
            Volatile.Write(ref _index, index);
        }
        return index;
    }

    private static Dictionary<Type, List<IPersistableModelProxy>> BuildProxyIndex(List<IPersistableModelProxy> proxies)
    {
        var index = new Dictionary<Type, List<IPersistableModelProxy>>();
        foreach (IPersistableModelProxy proxy in proxies)
        {
            if (!index.TryGetValue(proxy.ModelType, out List<IPersistableModelProxy>? entries))
            {
                entries = [];
                index.Add(proxy.ModelType, entries);
            }
            entries.Add(proxy);
        }
        return index;
    }

    /// <summary>
    /// Gets the model that a proxy is reading or writing with these options on the current thread, or null when
    /// no proxy is running.
    /// </summary>
    /// <remarks>
    /// While a proxy writes, this is the original model being written. While a proxy reads, it is an empty instance
    /// of the requested model type. The value is tracked for each running proxy call rather than stored on these
    /// options, so it is not affected by nested proxy calls that have completed or by concurrent operations that
    /// share these options.
    /// </remarks>
    [Experimental("SCME0007")]
    public object? ProxiedModel => ProxyScope.GetProxiedModel(this);

    /// <summary>
    /// Resolves the writer for a model: an object that writes it through the first proxy that handles it,
    /// or the model itself if every candidate declines.
    /// </summary>
    /// <remarks>
    /// Serializers call this method to apply proxies to nested models. Forward the received options to the
    /// returned writer. While it writes through a proxy, <see cref="ProxiedModel"/> returns
    /// <paramref name="model"/>. Resolving does not change these options.
    /// </remarks>
    /// <typeparam name="T">The model contract of the caller.</typeparam>
    /// <param name="model">The original model.</param>
    /// <returns>An object that writes the model through the selected proxy, or the original model.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="model"/> is null.</exception>
    [Experimental("SCME0007")]
    public IPersistableModel<T> ResolveProxy<T>(IPersistableModel<T> model)
    {
        Argument.AssertNotNull(model, nameof(model));
        IPersistableModelProxy? proxy = FindWriteProxy(model);
        return proxy is null ? model : proxy.Bind<T>(model);
    }

    /// <summary>
    /// Resolves the JSON writer for a model: an object that writes it through the first proxy that handles it,
    /// or the model itself if every candidate declines.
    /// </summary>
    /// <remarks>
    /// Serializers call this method to apply proxies to nested models. Forward the received options to the
    /// returned writer. While it writes through a proxy, <see cref="ProxiedModel"/> returns
    /// <paramref name="model"/>. Resolving does not change these options.
    /// </remarks>
    /// <typeparam name="T">The model contract of the caller.</typeparam>
    /// <param name="model">The original model.</param>
    /// <returns>An object that writes the model through the selected proxy, or the original model.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="model"/> is null.</exception>
    [Experimental("SCME0007")]
    public IJsonModel<T> ResolveProxy<T>(IJsonModel<T> model)
    {
        Argument.AssertNotNull(model, nameof(model));
        IPersistableModelProxy? proxy = FindWriteProxy(model);
        return proxy is null ? model : proxy.Bind<T>(model);
    }

    private IPersistableModelProxy? FindWriteProxy(object model)
    {
        if (!HasProxies)
        {
            return null;
        }

        foreach (IPersistableModelProxy proxy in GetCandidates(model.GetType()))
        {
            if (proxy.CanHandleModel(model, this))
            {
                return proxy;
            }
        }
        return null;
    }

    internal object? ReadWithProxies(IPersistableModel<object> model, BinaryData data, Type requestedType)
        => TryReadWithProxy(requestedType, model, data, out object? result) ? result : model.Create(data, this);

    // Reads from a reader have no payload to compare, so unlike TryReadWithProxy, this path can't detect a proxy that
    // reads the value it's handling again. Through a JsonModelConverter with these options, that recurses until the
    // stack overflows; the samples guide warns proxies not to do it.
    internal object? ReadWithProxies(Type modelType, IJsonModel<object> model, ref Utf8JsonReader reader)
    {
        foreach (IPersistableModelProxy proxy in GetCandidates(modelType))
        {
            if (proxy.CanHandleReader(reader, this))
            {
                using ProxyScope scope = ProxyScope.Enter(this, proxy, model);
                return ValidateResult(proxy.Create(ref reader, this), modelType);
            }
        }
        return model.Create(ref reader, this);
    }

    // Reads with the first proxy for the requested type, or one of its base classes, that accepts the payload.
    // The model is the empty instance of the requested type that ProxiedModel returns to the proxy.
    private bool TryReadWithProxy(Type requestedType, object model, BinaryData data, out object? result)
    {
        ReadOnlyMemory<byte> memory = data.ToMemory();
        foreach (IPersistableModelProxy proxy in GetCandidates(requestedType))
        {
            if (proxy.CanHandleData(memory, this))
            {
                using ProxyScope scope = ProxyScope.EnterRead(this, proxy, model, memory);
                result = ValidateResult(proxy.Create(data, this), requestedType);
                return true;
            }
        }
        result = null;
        return false;
    }

    private static object? ValidateResult(object? result, Type requestedType)
    {
        if (result is not null ? !requestedType.IsInstanceOfType(result) : requestedType.IsValueType)
        {
            throw new InvalidOperationException($"The proxy returned a model that is not assignable to {requestedType.Name}.");
        }
        return result;
    }

    // Walks the model type and then each base class, so a registration for a base type applies to
    // derived models without reflection-based type discovery. Type.BaseType is preserved under trimming and NativeAOT.
    private ProxyCandidates GetCandidates(Type type) => new(GetProxyIndex(), type);

    private struct ProxyCandidates
    {
        private readonly Dictionary<Type, List<IPersistableModelProxy>> _proxies;
        private Type? _next;
        private List<IPersistableModelProxy>? _entries;
        private int _index;

        internal ProxyCandidates(Dictionary<Type, List<IPersistableModelProxy>> proxies, Type type)
        {
            _proxies = proxies;
            _next = proxies.Count == 0 ? null : type;
            _entries = null;
            _index = 0;
            Current = null!;
        }

        public readonly ProxyCandidates GetEnumerator() => this;

        public IPersistableModelProxy Current { get; private set; }

        public bool MoveNext()
        {
            while (true)
            {
                if (_entries is not null && _index < _entries.Count)
                {
                    Current = _entries[_index++];
                    return true;
                }
                if (_next is null)
                {
                    return false;
                }
                _proxies.TryGetValue(_next, out _entries);
                _index = 0;
                _next = _next.BaseType;
            }
        }
    }
}
