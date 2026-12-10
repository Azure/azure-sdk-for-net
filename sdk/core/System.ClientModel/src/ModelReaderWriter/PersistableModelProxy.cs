// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Internal;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace System.ClientModel.Primitives;

/// <summary>
/// A proxy that reads and writes <typeparamref name="T"/> and the types derived from it in place of the
/// models' own serialization.
/// </summary>
/// <remarks>
/// Implement <see cref="Write(Utf8JsonWriter, ModelReaderWriterOptions)"/> and
/// <see cref="Create(ref Utf8JsonReader, ModelReaderWriterOptions)"/> to write and read JSON. They are used on every
/// path, including nested models, collections, and <see cref="JsonModelConverter"/>, and by default
/// <see cref="Write(ModelReaderWriterOptions)"/> and <see cref="Create(BinaryData, ModelReaderWriterOptions)"/> use
/// them too. To support another format, override those methods and <see cref="GetFormatFromOptions"/>.
/// <para>
/// Add a proxy with <see cref="ModelReaderWriterOptions.AddProxy{T}(PersistableModelProxy{T})"/>, or with
/// <see cref="ClientPipelineOptions.AddProxy{T}(PersistableModelProxy{T})"/> for clients constructed with those
/// options. A proxy is considered for <typeparamref name="T"/> and every type derived from it. By default it handles
/// every such model and payload; override the <c>CanHandle</c> methods to select the models and payloads it
/// handles. Proxy implementations must not retain per-operation state. While a proxy reads or writes,
/// <see cref="ModelReaderWriterOptions.ProxiedModel"/> returns the model it is handling. To fall back to a model's
/// own serialization, call the model's methods directly: passing the model or payload a proxy is handling back
/// to <see cref="ModelReaderWriter"/> with the same options throws <see cref="InvalidOperationException"/>,
/// because it would select the same proxy again.
/// </para>
/// <para>
/// Every method receives the options supplied by the caller, so derived options types and custom flags are
/// preserved.
/// </para>
/// <para>
/// This class is unrelated to <see cref="PersistableModelProxyAttribute"/>, which names the type to create when
/// reading an abstract model.
/// </para>
/// </remarks>
/// <typeparam name="T">The model type this proxy handles.</typeparam>
[Experimental("SCME0007")]
public abstract class PersistableModelProxy<T> : IJsonModel<T>, IPersistableModelProxy
{
    /// <summary>
    /// Initializes a new instance of <see cref="PersistableModelProxy{T}"/>.
    /// </summary>
    protected PersistableModelProxy() { }

    /// <summary>
    /// Writes the original model supplied through <see cref="ModelReaderWriterOptions.ProxiedModel"/> as JSON.
    /// </summary>
    /// <param name="writer">The writer to write the JSON to.</param>
    /// <param name="options">The options for the operation.</param>
    public abstract void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options);

    /// <summary>
    /// Creates a model from the JSON value at the current position of the reader.
    /// </summary>
    /// <param name="reader">The reader, positioned at the start of the value.</param>
    /// <param name="options">The options for the operation.</param>
    /// <returns>The deserialized model.</returns>
    public abstract T Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options);

    /// <summary>
    /// Writes the original model supplied through <see cref="ModelReaderWriterOptions.ProxiedModel"/>.
    /// </summary>
    /// <remarks>
    /// The default implementation writes JSON with <see cref="Write(Utf8JsonWriter, ModelReaderWriterOptions)"/> and
    /// throws <see cref="FormatException"/> for other formats.
    /// </remarks>
    /// <param name="options">The options for the operation.</param>
    /// <returns>The serialized model.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="FormatException">The proxy does not support the requested <see cref="ModelReaderWriterOptions.Format"/>.</exception>
    public virtual BinaryData Write(ModelReaderWriterOptions options)
    {
        Argument.AssertNotNull(options, nameof(options));
        ValidateJsonFormat(options, "writing");
        using UnsafeBufferSequence.Reader reader = new ModelWriter<T>(this, options).ExtractReader();
        return reader.ToBinaryData();
    }

    /// <summary>
    /// Creates a model from the supplied data.
    /// </summary>
    /// <remarks>
    /// The default implementation reads JSON with <see cref="Create(ref Utf8JsonReader, ModelReaderWriterOptions)"/>,
    /// passing a reader positioned at the start of the value, and throws <see cref="FormatException"/> for other formats.
    /// </remarks>
    /// <param name="data">The serialized model.</param>
    /// <param name="options">The options for the operation.</param>
    /// <returns>The deserialized model.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="data"/> or <paramref name="options"/> is null.</exception>
    /// <exception cref="FormatException">The proxy does not support the requested <see cref="ModelReaderWriterOptions.Format"/>.</exception>
    public virtual T Create(BinaryData data, ModelReaderWriterOptions options)
    {
        Argument.AssertNotNull(data, nameof(data));
        Argument.AssertNotNull(options, nameof(options));
        ValidateJsonFormat(options, "reading");
        Utf8JsonReader reader = new(data.ToMemory().Span);
        reader.Read();
        // Calls through the interface, as the JSON paths do, so a proxy that reimplements IJsonModel<T> reads the same way on every path.
        // The interface method is annotated T?, so the null-forgiving operator matches this method's T return type.
        return ((IJsonModel<T>)this).Create(ref reader, options)!;
    }

    /// <summary>
    /// Gets the format used by the proxy for the supplied options.
    /// </summary>
    /// <remarks>
    /// The default implementation returns <c>"J"</c>, the JSON format.
    /// </remarks>
    /// <param name="options">The options for the operation.</param>
    /// <returns>The serialization format.</returns>
    public virtual string GetFormatFromOptions(ModelReaderWriterOptions options) => "J";

    /// <summary>
    /// Determines whether this proxy handles the specified model instance on the write path.
    /// Default returns true.
    /// </summary>
    /// <param name="model">The model instance to check.</param>
    /// <param name="options">The <see cref="ModelReaderWriterOptions"/> in effect for the current operation.</param>
    /// <returns>True if this proxy handles the model; otherwise, false.</returns>
    public virtual bool CanHandle(T model, ModelReaderWriterOptions options) => true;

    /// <summary>
    /// Determines whether this proxy handles reading from the specified binary data.
    /// </summary>
    /// <remarks>
    /// Reads through <see cref="ModelReaderWriter"/> call this overload. For JSON, the default implementation creates a
    /// reader positioned at the start of the value and returns the result of
    /// <see cref="CanHandle(Utf8JsonReader, ModelReaderWriterOptions)"/>, so a JSON proxy overrides only that overload to
    /// select payloads on every read path. For other formats, and for empty data, it returns true. Override this
    /// overload to inspect payloads in another format.
    /// </remarks>
    /// <param name="data">The data to inspect.</param>
    /// <param name="options">The <see cref="ModelReaderWriterOptions"/> in effect for the current operation.</param>
    /// <returns>True if this proxy handles the data; otherwise, false.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    public virtual bool CanHandle(ReadOnlyMemory<byte> data, ModelReaderWriterOptions options)
    {
        Argument.AssertNotNull(options, nameof(options));
        if (data.IsEmpty || ResolveFormat(options) != "J")
        {
            return true;
        }

        Utf8JsonReader reader = new(data.Span);
        return !reader.Read() || CanHandle(reader, options);
    }

    /// <summary>
    /// Determines whether this proxy handles reading from the specified JSON reader.
    /// Override to inspect the JSON (e.g. check a discriminator property) and return false
    /// if this proxy should not handle deserialization.
    /// Default returns true.
    /// </summary>
    /// <remarks>
    /// Every JSON read path consults this overload: collection items and <see cref="JsonModelConverter"/> call it
    /// directly, and other reads through <see cref="ModelReaderWriter"/> call it through the default
    /// <see cref="CanHandle(ReadOnlyMemory{byte}, ModelReaderWriterOptions)"/>. The reader is passed by value, so
    /// advancing it to inspect the JSON doesn't change the position of the caller's reader.
    /// </remarks>
    /// <param name="reader">A copy of the JSON reader, positioned at the start of the element.</param>
    /// <param name="options">The <see cref="ModelReaderWriterOptions"/> in effect for the current operation.</param>
    /// <returns>True if this proxy handles the data; otherwise, false.</returns>
    public virtual bool CanHandle(Utf8JsonReader reader, ModelReaderWriterOptions options) => true;

    // Resolves the wire format through the interface, as ModelReaderWriter does, so "W" is supported when
    // GetFormatFromOptions returns "J".
    private string ResolveFormat(ModelReaderWriterOptions options)
        => options.Format == "W" ? ((IPersistableModel<T>)this).GetFormatFromOptions(options) : options.Format;

    private void ValidateJsonFormat(ModelReaderWriterOptions options, string operation)
    {
        if (ResolveFormat(options) != "J")
        {
            throw new FormatException($"The proxy for {typeof(T).Name} does not support {operation} '{options.Format}' format.");
        }
    }

    // Serialization calls go through IJsonModel<T>, as they do for models, so a proxy that reimplements
    // IPersistableModel<T> or IJsonModel<T> is called the same way on every path.
    Type IPersistableModelProxy.ModelType => typeof(T);

    bool IPersistableModelProxy.CanHandleModel(object model, ModelReaderWriterOptions options)
        => model is T typed && CanHandle(typed, options);

    bool IPersistableModelProxy.CanHandleData(ReadOnlyMemory<byte> data, ModelReaderWriterOptions options)
        => CanHandle(data, options);

    bool IPersistableModelProxy.CanHandleReader(Utf8JsonReader reader, ModelReaderWriterOptions options)
        => CanHandle(reader, options);

    object? IPersistableModelProxy.Create(BinaryData data, ModelReaderWriterOptions options)
        => ((IJsonModel<T>)this).Create(data, options);

    object? IPersistableModelProxy.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
        => ((IJsonModel<T>)this).Create(ref reader, options);

    IJsonModel<TRequested> IPersistableModelProxy.Bind<TRequested>(object model) => new BoundProxy<TRequested>(this, model);

    // Each call runs in a proxy scope, so ModelReaderWriterOptions.ProxiedModel returns the bound model to the proxy
    // without changing the options instance the caller supplied. Only writes are checked for re-entry; format queries
    // and reads don't serialize the bound model.
    private sealed class BoundProxy<TRequested> : IJsonModel<TRequested>
    {
        private readonly PersistableModelProxy<T> _proxy;
        private readonly object _model;

        internal BoundProxy(PersistableModelProxy<T> proxy, object model)
        {
            _proxy = proxy;
            _model = model;
        }

        private IJsonModel<T> JsonProxy => _proxy;

        public void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            using ProxyScope scope = ProxyScope.EnterWrite(options, _proxy, _model);
            JsonProxy.Write(writer, options);
        }

        public BinaryData Write(ModelReaderWriterOptions options)
        {
            using ProxyScope scope = ProxyScope.EnterWrite(options, _proxy, _model);
            return JsonProxy.Write(options);
        }

        public string GetFormatFromOptions(ModelReaderWriterOptions options)
        {
            using ProxyScope scope = ProxyScope.Enter(options, _proxy, _model);
            return JsonProxy.GetFormatFromOptions(options);
        }

        public TRequested Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
        {
            using ProxyScope scope = ProxyScope.Enter(options, _proxy, _model);
            return CastResult(JsonProxy.Create(ref reader, options));
        }

        public TRequested Create(BinaryData data, ModelReaderWriterOptions options)
        {
            using ProxyScope scope = ProxyScope.Enter(options, _proxy, _model);
            return CastResult(JsonProxy.Create(data, options));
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
