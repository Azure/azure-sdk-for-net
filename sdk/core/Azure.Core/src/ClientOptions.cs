// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Azure.Core.Pipeline;
using Microsoft.Extensions.Configuration;

namespace Azure.Core
{
    /// <summary>
    /// Base type for all client option types, exposes various common client options like <see cref="Diagnostics"/>, <see cref="Retry"/>, <see cref="Transport"/>.
    /// </summary>
    public abstract class ClientOptions
    {
        private HttpPipelineTransport _transport;
        // Each entry adds one proxy to a ModelReaderWriterOptions instance. The delegate is created by AddProxy<T>,
        // where the model type is known, so TryCreateModelReaderWriterOptions can add the proxies without it.
        private List<Action<ModelReaderWriterOptions>>? _modelProxies;
        // The proxies copied from Default, kept apart from the options' own so that TryCreateModelReaderWriterOptions
        // adds them last. For the same model type, the options' own proxies are then consulted first.
        private List<Action<ModelReaderWriterOptions>>? _defaultModelProxies;
        internal bool IsCustomTransportSet { get; private set; }

        /// <summary>
        /// Gets the default set of <see cref="ClientOptions"/>. Changes to the <see cref="Default"/> options would be reflected
        /// in new instances of <see cref="ClientOptions"/> type created after changes to <see cref="Default"/> were made.
        /// </summary>
        public static ClientOptions Default { get; private set; } = new DefaultClientOptions();

        // For testing
        internal static void ResetDefaultOptions()
        {
            Default = new DefaultClientOptions();
        }

        /// <summary>
        /// Creates a new instance of <see cref="ClientOptions"/>.
        /// </summary>
        protected ClientOptions() : this(Default, null)
        {
        }

        /// <summary>
        /// Creates a new instance of <see cref="ClientOptions"/> with the specified <see cref="DiagnosticsOptions"/>.
        /// </summary>
        /// <param name="diagnostics"><see cref="DiagnosticsOptions"/> to be used for <see cref="Diagnostics"/>.</param>
        protected ClientOptions(DiagnosticsOptions? diagnostics)
            : this(Default, diagnostics)
        {
        }

        internal ClientOptions(ClientOptions? clientOptions, DiagnosticsOptions? diagnostics)
        {
            if (clientOptions != null)
            {
                Retry = new RetryOptions(clientOptions.Retry);
                RetryPolicy = clientOptions.RetryPolicy;
                Diagnostics = diagnostics ?? new DiagnosticsOptions(clientOptions.Diagnostics);
                _transport = clientOptions.Transport;
                if (clientOptions._modelProxies is { Count: > 0 } modelProxies)
                {
                    _defaultModelProxies = new(modelProxies);
                }
                if (clientOptions.Policies != null)
                {
                    Policies = new(clientOptions.Policies);
                }
            }
            else
            {
                // Implementation Note: this code must use the copy constructors on DiagnosticsOptions and RetryOptions specifying
                // null as the argument rather than calling their default constructors. Calling their default constructors would result
                // in a stack overflow as this constructor is called from a static initializer.
                _transport = HttpPipelineTransport.Create();
                Diagnostics = new DiagnosticsOptions((DiagnosticsOptions?)null);
                Retry = new RetryOptions((RetryOptions?)null);
            }
        }

        /// <summary>
        /// Creates a new instance of <see cref="ClientOptions"/> with the specified <see cref="IConfigurationSection"/>.
        /// </summary>
        /// <param name="section">The <see cref="IConfigurationSection"/> to read from.</param>
        /// <param name="diagnostics"><see cref="DiagnosticsOptions"/> to be used for <see cref="Diagnostics"/>.</param>
        [Experimental("SCME0002")]
        protected ClientOptions(IConfigurationSection section, DiagnosticsOptions? diagnostics)
        {
            _transport = HttpPipelineTransport.Create();
            if (section is null || !section.Exists())
            {
                Diagnostics = diagnostics ?? new DiagnosticsOptions((DiagnosticsOptions?)null);
                Retry = new RetryOptions((RetryOptions?)null);
            }
            else
            {
                Diagnostics = diagnostics ?? new DiagnosticsOptions(section.GetSection("Diagnostics"));
                Retry = new RetryOptions(section.GetSection("Retry"));
            }
        }

        /// <summary>
        /// The <see cref="HttpPipelineTransport"/> to be used for this client. Defaults to an instance of <see cref="HttpClientTransport"/>.
        /// </summary>
        public HttpPipelineTransport Transport
        {
            get => _transport;
            set
            {
                _transport = value ?? throw new ArgumentNullException(nameof(value));
                IsCustomTransportSet = true;
            }
        }

        /// <summary>
        /// Gets the client diagnostic options.
        /// </summary>
        public DiagnosticsOptions Diagnostics { get; }

        /// <summary>
        /// Gets or sets the maximum allowed length for <see cref="DiagnosticsOptions.ApplicationId"/>.
        /// </summary>
        /// <remarks>
        /// The default value is 24 characters. SDK authors can increase this
        /// in their derived <see cref="ClientOptions"/> constructor to accommodate longer application identifiers.
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is less than 24.</exception>
        protected int MaxApplicationIdLength
        {
            get => Diagnostics.MaxApplicationIdLength;
            set => Diagnostics.MaxApplicationIdLength = value;
        }

        /// <summary>
        /// Gets the client retry options.
        /// </summary>
        public RetryOptions Retry { get; }

        /// <summary>
        /// Gets or sets the policy to use for retries. If a policy is specified, it will be used in place of the <see cref="Retry"/> property.
        /// The <see cref="Pipeline.RetryPolicy"/> type can be derived from to modify the default behavior without needing to fully implement the retry logic.
        /// If <see cref="RetryPolicy.Process"/> is overridden or a custom <see cref="HttpPipelinePolicy"/> is specified,
        /// it is the implementer's responsibility to update the <see cref="HttpMessage.ProcessingContext"/> values.
        /// </summary>
        public HttpPipelinePolicy? RetryPolicy { get; set; }

        /// <summary>
        /// Adds a proxy that reads and writes models of type <typeparamref name="T"/>, and the types derived from it,
        /// for clients constructed with these options.
        /// </summary>
        /// <remarks>
        /// A client applies these proxies to the <see cref="ModelReaderWriterOptions"/> it uses to read and write models
        /// by calling <see cref="TryCreateModelReaderWriterOptions(string, out ModelReaderWriterOptions?)"/> when it's
        /// constructed; clients that don't call it, such as clients generated before it was added, ignore the proxies. See
        /// <see cref="ModelReaderWriterOptions.AddProxy{T}(PersistableModelProxy{T})"/> for how proxies are matched to models.
        /// Add proxies before constructing a client with these options; clients that were already constructed don't use
        /// proxies added afterward. Proxies added to <see cref="Default"/> are copied into options created afterward,
        /// except options created from an <see cref="IConfigurationSection"/>, which don't copy <see cref="Default"/>. The
        /// copied proxies come after the proxies added to these options, so for the same model type, they're consulted
        /// only for the models and payloads that the proxies added to these options decline.
        /// </remarks>
        /// <typeparam name="T">The model type the proxy handles.</typeparam>
        /// <param name="proxy">The proxy to add.</param>
        /// <exception cref="ArgumentNullException"><paramref name="proxy"/> is null.</exception>
        [Experimental("SCME0007")]
        public void AddProxy<T>(PersistableModelProxy<T> proxy)
        {
            Argument.AssertNotNull(proxy, nameof(proxy));

            (_modelProxies ??= new()).Add(options => options.AddProxy(proxy));
        }

        /// <summary>
        /// Creates the <see cref="ModelReaderWriterOptions"/> a client uses to read and write models, with the proxies
        /// added to these options and the ones copied from <see cref="Default"/>.
        /// </summary>
        /// <remarks>
        /// A client calls this method once, when it's constructed, and uses the returned options for all of its operations.
        /// The options can be shared by concurrent operations, so the client doesn't need to call this method again. When
        /// these options have proxies, it returns <c>true</c> and a new instance with the proxies added to these options, in
        /// the order they were added, followed by the proxies copied from <see cref="Default"/>; proxies added to these
        /// options afterward don't affect that instance. When they have none, it returns <c>false</c>, and the client can
        /// keep using the static options it shares with other clients instead of creating its own.
        /// </remarks>
        /// <param name="format">The format of the new options. Generated clients pass <c>"W"</c>, the wire format.</param>
        /// <param name="options">When this method returns <c>true</c>, the new options; otherwise, <c>null</c>.</param>
        /// <returns>
        /// <c>true</c> if these options have proxies, added to them or copied from <see cref="Default"/>; otherwise,
        /// <c>false</c>.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="format"/> is null.</exception>
        [Experimental("SCME0007")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool TryCreateModelReaderWriterOptions(string format, [NotNullWhen(true)] out ModelReaderWriterOptions? options)
        {
            Argument.AssertNotNull(format, nameof(format));

            if (_modelProxies is not { Count: > 0 } && _defaultModelProxies is not { Count: > 0 })
            {
                options = null;
                return false;
            }

            options = new ModelReaderWriterOptions(format);
            AddModelProxies(options, _modelProxies);
            AddModelProxies(options, _defaultModelProxies);
            return true;
        }

        private static void AddModelProxies(ModelReaderWriterOptions options, List<Action<ModelReaderWriterOptions>>? modelProxies)
        {
            if (modelProxies is null)
            {
                return;
            }

            foreach (Action<ModelReaderWriterOptions> addProxy in modelProxies)
            {
                addProxy(options);
            }
        }

        /// <summary>
        /// Adds an <see cref="HttpPipeline"/> policy into the client pipeline. The position of policy in the pipeline is controlled by the <paramref name="position"/> parameter.
        /// If you want the policy to execute once per client request use <see cref="HttpPipelinePosition.PerCall"/> otherwise use <see cref="HttpPipelinePosition.PerRetry"/>
        /// to run the policy for every retry. Note that the same instance of <paramref name="policy"/> would be added to all pipelines of client constructed using this <see cref="ClientOptions"/> object.
        /// </summary>
        /// <param name="policy">The <see cref="HttpPipelinePolicy"/> instance to be added to the pipeline.</param>
        /// <param name="position">The position of policy in the pipeline.</param>
        public void AddPolicy(HttpPipelinePolicy policy, HttpPipelinePosition position)
        {
            if (position != HttpPipelinePosition.PerCall &&
                position != HttpPipelinePosition.PerRetry &&
                position != HttpPipelinePosition.BeforeTransport)
            {
                throw new ArgumentOutOfRangeException(nameof(position), position, null);
            }

            Policies ??= new();
            Policies.Add((position, policy));
        }

        internal List<(HttpPipelinePosition Position, HttpPipelinePolicy Policy)>? Policies { get; private set; }

        /// <inheritdoc />
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override bool Equals(object? obj) => base.Equals(obj);

        /// <inheritdoc />
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override int GetHashCode() => base.GetHashCode();

        /// <inheritdoc />
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override string? ToString() => base.ToString();
    }
}
