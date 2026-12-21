// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Internal;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using Microsoft.Extensions.Configuration;

namespace System.ClientModel.Primitives;

/// <summary>
/// Options that control the creation of a <see cref="ClientPipeline"/> used
/// by a service client to send and receive HTTP messages.
/// Service clients must create a client-specific subtype of this class
/// to pass to their constructors to allow for service-specific options
/// with a client-wide scope.
/// </summary>
public class ClientPipelineOptions
{
    private static readonly ClientPipelineOptions _defaultOptions = new();
    internal static ClientPipelineOptions Default => _defaultOptions;

    private bool _frozen;

    private PipelinePolicy? _retryPolicy;
    private PipelinePolicy? _loggingPolicy;
    private PipelineTransport? _transport;
    private TimeSpan? _timeout;
    private ClientLoggingOptions? _loggingOptions;
    private bool? _enabledDistributedTracing;
    private List<IPersistableModelProxy>? _modelProxies;

    /// <summary>
    /// Initializes a new instance of <see cref="ClientPipelineOptions"/>.
    /// </summary>
    public ClientPipelineOptions()
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="ClientPipelineOptions"/> from configuration.
    /// </summary>
    /// <param name="section">The configuration section to bind from.</param>
    protected ClientPipelineOptions(IConfigurationSection section)
    {
        if (section is null)
        {
            return;
        }

        if (TimeSpan.TryParse(section["NetworkTimeout"], out TimeSpan networkTimeout))
        {
            NetworkTimeout = networkTimeout;
        }

        if (bool.TryParse(section["EnableDistributedTracing"], out bool enableTracing))
        {
            EnableDistributedTracing = enableTracing;
        }

        IConfigurationSection loggingSection = section.GetSection("ClientLoggingOptions");
        if (loggingSection.Exists())
        {
            ClientLoggingOptions = new ClientLoggingOptions(loggingSection);
        }
    }

    #region Pipeline creation: Overrides of default pipeline policies

    /// <summary>
    /// Gets or sets the <see cref="PipelinePolicy"/> to be used by the
    /// <see cref="ClientPipeline"/> for handling retry logic.
    /// </summary>
    /// <remarks>
    /// In most cases, this property will be set to an instance of
    /// <see cref="ClientRetryPolicy"/>.
    /// </remarks>
    public PipelinePolicy? RetryPolicy
    {
        get => _retryPolicy;
        set
        {
            AssertNotFrozen();

            _retryPolicy = value;
        }
    }

    /// <summary>
    /// Gets or sets the <see cref="PipelinePolicy"/> to be used by the
    /// <see cref="ClientPipeline"/> for logging.
    /// </summary>
    /// <remarks>
    /// In most cases, this property will be set to an instance of
    /// <see cref="MessageLoggingPolicy"/>.
    /// </remarks>
    public PipelinePolicy? MessageLoggingPolicy
    {
        get => _loggingPolicy;
        set
        {
            AssertNotFrozen();

            _loggingPolicy = value;
        }
    }

    /// <summary>
    /// Gets or sets the <see cref="PipelineTransport"/> to be used by the
    /// <see cref="ClientPipeline"/> for sending and receiving HTTP messages.
    /// </summary>
    /// <remarks>
    /// In most cases, this property will be set to an instance of
    /// <see cref="HttpClientPipelineTransport"/>.
    /// </remarks>
    public PipelineTransport? Transport
    {
        get => _transport;
        set
        {
            AssertNotFrozen();

            _transport = value;
        }
    }

    /// <summary>
    /// Adds a proxy that reads and writes models of type <typeparamref name="T"/>, and the types derived from it,
    /// for clients constructed with these options.
    /// </summary>
    /// <remarks>
    /// A client applies these proxies to the <see cref="ModelReaderWriterOptions"/> it uses to read and write models
    /// by calling <see cref="TryCreateModelReaderWriterOptions(string, out ModelReaderWriterOptions?)"/> when it's
    /// constructed. See <see cref="ModelReaderWriterOptions.AddProxy{T}(PersistableModelProxy{T})"/> for how proxies are
    /// matched to models. Proxies can't be added once these options are frozen.
    /// </remarks>
    /// <typeparam name="T">The model type the proxy handles.</typeparam>
    /// <param name="proxy">The proxy to add.</param>
    /// <exception cref="ArgumentNullException"><paramref name="proxy"/> is null.</exception>
    /// <exception cref="InvalidOperationException">These options are frozen.</exception>
    [Experimental("SCME0007")]
    public void AddProxy<T>(PersistableModelProxy<T> proxy)
    {
        Argument.AssertNotNull(proxy, nameof(proxy));
        AssertNotFrozen();

        (_modelProxies ??= []).Add(proxy);
    }

    /// <summary>
    /// Creates the <see cref="ModelReaderWriterOptions"/> a client uses to read and write models, with the proxies
    /// added to these options.
    /// </summary>
    /// <remarks>
    /// A client calls this method once, when it's constructed, and uses the returned options for all of its operations.
    /// The options can be shared by concurrent operations, so the client doesn't need to call this method again. When
    /// proxies were added, it returns <c>true</c> and a new instance with the proxies in the order they were added;
    /// proxies added to these options afterward don't affect that instance. When no proxies were added, it returns
    /// <c>false</c>, and the client can keep using the static options it shares with other clients instead of creating
    /// its own.
    /// </remarks>
    /// <param name="format">The format of the new options. Generated clients pass <c>"W"</c>, the wire format.</param>
    /// <param name="options">When this method returns <c>true</c>, the new options; otherwise, <c>null</c>.</param>
    /// <returns><c>true</c> if proxies were added to these options; otherwise, <c>false</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="format"/> is null.</exception>
    [Experimental("SCME0007")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool TryCreateModelReaderWriterOptions(string format, [NotNullWhen(true)] out ModelReaderWriterOptions? options)
    {
        Argument.AssertNotNull(format, nameof(format));

        if (_modelProxies is not { Count: > 0 })
        {
            options = null;
            return false;
        }

        options = new ModelReaderWriterOptions(format);
        options.AddProxies(_modelProxies);
        return true;
    }

    #endregion

    #region Pipeline creation: Policy settings

    /// <summary>
    /// The timeout applied to an individual network operation.
    /// </summary>
    public TimeSpan? NetworkTimeout
    {
        get => _timeout;
        set
        {
            AssertNotFrozen();

            _timeout = value;
        }
    }

    /// <summary>
    /// The options to be used to configure logging within the
    /// <see cref="ClientPipeline"/>.
    /// </summary>
    public ClientLoggingOptions? ClientLoggingOptions
    {
        get => _loggingOptions;
        set
        {
            AssertNotFrozen();

            _loggingOptions = value;
        }
    }

    /// <summary>
    /// Gets or sets whether distributed tracing should be enabled. If <c>null</c>, this
    /// value will be treated as <c>true</c>. The default is <c>null</c>.
    /// </summary>
    public bool? EnableDistributedTracing
    {
        get => _enabledDistributedTracing;
        set
        {
            AssertNotFrozen();

            _enabledDistributedTracing = value;
        }
    }

    #endregion

    #region Pipeline creation: User-specified policies

    internal PipelinePolicy[]? PerCallPolicies { get; set; }

    internal PipelinePolicy[]? PerTryPolicies { get; set; }

    internal PipelinePolicy[]? BeforeTransportPolicies { get; set; }

    /// <summary>
    /// Adds the provided <see cref="PipelinePolicy"/> to the default
    /// <see cref="ClientPipeline"/>.
    /// </summary>
    /// <param name="policy">The <see cref="PipelinePolicy"/> to add to the
    /// pipeline.</param>
    /// <param name="position">The position of the policy in the pipeline.</param>
    /// <exception cref="ArgumentException">Thrown when the provided policy
    /// is <c>null</c>.</exception>
    /// <remarks>
    /// For a policy to run once per invocation of
    /// <see cref="ClientPipeline.Send(PipelineMessage)"/>, use
    /// <see cref="PipelinePosition.PerCall"/>, which will insert the policy
    /// before the pipeline's <see cref="RetryPolicy"/>. For a policy to run
    /// once per retry attempt, use <see cref="PipelinePosition.PerTry"/>, which
    /// will insert the policy after the pipeline's <see cref="RetryPolicy"/>.
    /// To ensure that a policy runs after all other policies in the pipeline
    /// have viewed the <see cref="PipelineMessage.Request"/> and before all
    /// other policies view the <see cref="PipelineMessage.Response"/>, use
    /// <see cref="PipelinePosition.BeforeTransport"/>. Changes made to
    /// <see cref="PipelineMessage.Request"/> by a before-transport policy will
    /// not be visible to any logging policies that come before it in the
    /// pipeline.
    /// </remarks>
    public void AddPolicy(PipelinePolicy policy, PipelinePosition position)
    {
        Argument.AssertNotNull(policy, nameof(policy));
        AssertNotFrozen();

        switch (position)
        {
            case PipelinePosition.PerCall:
                PerCallPolicies = AddPolicy(policy, PerCallPolicies);
                break;
            case PipelinePosition.PerTry:
                PerTryPolicies = AddPolicy(policy, PerTryPolicies);
                break;
            case PipelinePosition.BeforeTransport:
                BeforeTransportPolicies = AddPolicy(policy, BeforeTransportPolicies);
                break;
            default:
                throw new ArgumentException($"Unexpected value for position: '{position}'.");
        }
    }

    internal static PipelinePolicy[] AddPolicy(PipelinePolicy policy, PipelinePolicy[]? policies)
    {
        if (policies is null)
        {
            policies = new PipelinePolicy[1];
        }
        else
        {
            PipelinePolicy[] policiesProperty = new PipelinePolicy[policies.Length + 1];
            policies.CopyTo(policiesProperty.AsSpan());
            policies = policiesProperty;
        }

        policies[policies.Length - 1] = policy;
        return policies;
    }

    #endregion

    /// <summary>
    /// Gets a value that indicates whether this <see cref="ClientPipelineOptions"/>
    /// instance is read-only.  If <c>true</c>, any attempt to set properties on
    /// the instance or call methods that would change its state will throw
    /// <see cref="InvalidOperationException"/>.
    /// </summary>
    /// <remarks>
    /// Options become read-only when they are used to create a
    /// <see cref="ClientPipeline"/> or when <see cref="Freeze"/> is called
    /// explicitly.  To create a mutable copy of a read-only instance, use
    /// <see cref="Clone"/>.
    /// </remarks>
    public bool IsReadOnly => Volatile.Read(ref _frozen);

    /// <summary>
    /// Creates a new mutable instance of <see cref="ClientPipelineOptions"/> from this
    /// instance.  This method can be used to create a mutable copy of an instance that
    /// may have been frozen.
    /// </summary>
    /// <returns>A new mutable <see cref="ClientPipelineOptions"/> with the same settings
    /// as this instance.</returns>
    /// <remarks>
    /// This method only copies base-class fields. Subclasses should override this method
    /// to copy their own fields, calling <c>base.Clone()</c> and casting the result.
    /// </remarks>
    public virtual ClientPipelineOptions Clone()
    {
        var clone = new ClientPipelineOptions();
        clone._retryPolicy = _retryPolicy;
        clone._loggingPolicy = _loggingPolicy;
        clone._transport = _transport;
        clone._timeout = _timeout;
        clone._enabledDistributedTracing = _enabledDistributedTracing;
        clone._loggingOptions = _loggingOptions?.Clone();
        clone._modelProxies = _modelProxies is null ? null : new List<IPersistableModelProxy>(_modelProxies);
        clone.PerCallPolicies = PerCallPolicies is not null
            ? (PipelinePolicy[])PerCallPolicies.Clone()
            : null;
        clone.PerTryPolicies = PerTryPolicies is not null
            ? (PipelinePolicy[])PerTryPolicies.Clone()
            : null;
        clone.BeforeTransportPolicies = BeforeTransportPolicies is not null
            ? (PipelinePolicy[])BeforeTransportPolicies.Clone()
            : null;
        return clone;
    }

    /// <summary>
    /// Freeze this instance of <see cref="ClientPipelineOptions"/>.  After
    /// this method has been called, any attempt to set properties on the
    /// instance or call methods that would change its state will throw
    /// <see cref="InvalidOperationException"/>.
    /// </summary>
    public virtual void Freeze()
    {
        _frozen = true;
        _loggingOptions?.Freeze();
    }

    /// <summary>
    /// Assert that <see cref="Freeze"/> has not been called on this
    /// <see cref="ClientPipelineOptions"/> instance.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when an attempt is
    /// made to change the state of this <see cref="ClientPipelineOptions"/>
    /// instance after <see cref="Freeze"/> has been called.</exception>
    protected void AssertNotFrozen()
    {
        if (_frozen)
        {
            throw new InvalidOperationException("Cannot change a ClientPipelineOptions instance after it has been used to create a ClientPipeline.");
        }
    }

    #region Helpers

    internal HttpClientPipelineTransport GetHttpClientPipelineTransport()
    {
        if (_loggingOptions == null || _loggingOptions.UseDefaultClientWideLogging)
        {
            return HttpClientPipelineTransport.Shared;
        }
        return new HttpClientPipelineTransport(null, _loggingOptions.EnableLogging ?? ClientLoggingOptions.DefaultEnableLogging, _loggingOptions.LoggerFactory);
    }

    internal ClientRetryPolicy GetClientRetryPolicy()
    {
        if (_loggingOptions == null || _loggingOptions.UseDefaultClientWideLogging)
        {
            return ClientRetryPolicy.Default;
        }
        return new ClientRetryPolicy(ClientRetryPolicy.DefaultMaxRetries,
                                         _loggingOptions.EnableLogging ?? ClientLoggingOptions.DefaultEnableLogging,
                                         _loggingOptions.LoggerFactory);
    }

    internal bool AddMessageLoggingPolicy => _loggingOptions?.AddMessageLoggingPolicy ?? true;

    internal MessageLoggingPolicy GetMessageLoggingPolicy()
    {
        if (_loggingOptions == null || _loggingOptions.AddDefaultMessageLoggingPolicy)
        {
            return System.ClientModel.Primitives.MessageLoggingPolicy.Default;
        }
        return new MessageLoggingPolicy(_loggingOptions);
    }

    #endregion
}
