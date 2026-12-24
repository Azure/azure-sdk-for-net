// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Data.Cosmos.Interop;

namespace Azure.Data.Cosmos;

/// <summary>A long-lived, thread-safe Azure Cosmos DB for NoSQL account client backed by the native Gateway driver.</summary>
public partial class CosmosClient : IDisposable
{
    private readonly object _gate = new();
    private readonly IDisposable _runtimeAttachment;
    private Func<NativeCosmosClient> _connect;
    private Task<NativeCosmosClient> _initialization;
    private readonly bool _keyAuth;
    private int _active;
    private bool _initializing, _closing, _closed;

    /// <summary>Initializes an unconnected client for use by a mock implementation.</summary>
    protected CosmosClient() { }

#pragma warning disable AZC0007 // CosmosClientOptions configures the native Gateway driver, not an Azure.Core HTTP pipeline.
    /// <summary>Creates a client authenticated with Microsoft Entra ID. Account discovery is deferred until the first service operation.</summary>
    /// <param name="endpoint">Absolute Cosmos DB account endpoint.</param>
    /// <param name="credential">The credential used to obtain and renew access tokens.</param>
    /// <param name="options">Optional client settings, captured at construction.</param>
    public CosmosClient(Uri endpoint, TokenCredential credential, CosmosClientOptions options = null)
        : this(endpoint, null, credential ?? throw new ArgumentNullException(nameof(credential)), options) { }

    /// <summary>Creates a client using the current account key. Construction does not contact the service.</summary>
    /// <param name="endpoint">Absolute Cosmos DB account endpoint.</param>
    /// <param name="credential">The account key credential. Its current key is captured at construction.</param>
    /// <param name="options">Optional client settings, captured at construction.</param>
    public CosmosClient(Uri endpoint, AzureKeyCredential credential, CosmosClientOptions options = null)
        : this(endpoint, (credential ?? throw new ArgumentNullException(nameof(credential))).Key, null, options) { }
#pragma warning restore AZC0007

    private CosmosClient(Uri endpoint, string key, TokenCredential credential, CosmosClientOptions options)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        if (!endpoint.IsAbsoluteUri || string.IsNullOrEmpty(endpoint.Host) || (endpoint.Scheme != Uri.UriSchemeHttps && endpoint.Scheme != Uri.UriSchemeHttp))
            throw new ArgumentException("An absolute HTTP or HTTPS Cosmos endpoint is required.", nameof(endpoint));
        Endpoint = endpoint;
        Options = (options ?? new CosmosClientOptions()).Snapshot();
        _keyAuth = key != null;
        // An explicitly supplied runtime already exists. Attach immediately (no native call) so this
        // client can still initialize after the runtime owner is disposed. Defer the default runtime.
        nint runtime = 0;
        if (Options.Runtime != null) _runtimeAttachment = CosmosRuntime.Acquire(Options.Runtime, out runtime);
        _connect = () => new NativeCosmosClient(endpoint, key, credential, default, Options, runtime);
    }

    /// <summary>The account endpoint.</summary>
    public Uri Endpoint { get; }
    internal CosmosClientOptions Options { get; }

#pragma warning disable AZC0003, AZC0004, AZC0015 // Static asynchronous factories initialize and return a client, not an HTTP response.
    /// <summary>Initializes account metadata and routing using a Microsoft Entra credential. Cancellation bounds the wait, not native cleanup.</summary>
    public static Task<CosmosClient> CreateAsync(Uri endpoint, TokenCredential credential, CosmosClientOptions options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(credential);
        return OpenAsync(() => new CosmosClient(endpoint, credential, options), cancellationToken);
    }

    /// <summary>Initializes account metadata and routing using the current account key. Prefer a token credential for item access.</summary>
    public static Task<CosmosClient> CreateAsync(Uri endpoint, AzureKeyCredential credential, CosmosClientOptions options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(credential);
        return OpenAsync(() => new CosmosClient(endpoint, credential, options), cancellationToken);
    }
#pragma warning restore AZC0003, AZC0004, AZC0015

    private static async Task<CosmosClient> OpenAsync(Func<CosmosClient> construct, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        CosmosClient client = construct();
        // The owning task, rather than a cancelled waiter, drains and disposes an abandoned client.
        Task<CosmosClient> work = InitializeAsync();
        try { return await work.WaitAsync(token).ConfigureAwait(false); }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            _ = work.ContinueWith(static t => { if (t.IsCompletedSuccessfully) t.Result.Dispose(); else _ = t.Exception; },
                CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);
            throw;
        }

        async Task<CosmosClient> InitializeAsync()
        {
            try
            {
                using var lease = await client.AcquireLeaseAsync(CancellationToken.None).ConfigureAwait(false);
                return client;
            }
            catch { client.Dispose(); throw; }
        }
    }

    /// <summary>Returns a database reference without contacting the service.</summary>
    public virtual CosmosDatabase GetDatabase(string id) => new(this, id);

    /// <summary>Returns a local container reference without contacting the service or checking existence.</summary>
    /// <remarks>Use <see cref="GetContainerAsync"/> to resolve an existing container immediately.</remarks>
    public virtual CosmosContainer GetContainer(string databaseId, string containerId) =>
        GetDatabase(databaseId).GetContainer(containerId);

#pragma warning disable AZC0004, AZC0015 // The native async lookup returns a resolved resource client, not a response.
    /// <summary>Resolves an existing container using the driver's metadata cache.</summary>
    public virtual Task<CosmosContainer> GetContainerAsync(string databaseId, string containerId, CancellationToken cancellationToken = default) =>
        GetDatabase(databaseId).GetContainerAsync(containerId, cancellationToken);
#pragma warning restore AZC0004, AZC0015

    internal void RequireKey()
    {
        if (!_keyAuth) throw new InvalidOperationException("This data-plane management operation requires account-key authentication.");
    }

    internal async ValueTask<NativeClientLease> AcquireLeaseAsync(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        Task<NativeCosmosClient> initialization;
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_closing, this);
            if (_initialization == null || _initialization.IsFaulted || _initialization.IsCanceled)
            {
                var connect = _connect ?? throw new InvalidOperationException("The mock client has no native connection.");
                // The native API performs blocking account discovery. Never execute it on the caller's
                // thread or hold the gate during I/O. Concurrent first calls share one attempt.
                _initialization = Task.Run(connect);
                initialization = _initialization;
                _initializing = true;
                _ = _initialization.ContinueWith(static (task, state) => ((CosmosClient)state).FinishInitialization(task),
                    this, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
            }
            else initialization = _initialization;
        }
        NativeCosmosClient native = await initialization.WaitAsync(token).ConfigureAwait(false);
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_closing, this);
            token.ThrowIfCancellationRequested();
            var lease = new NativeClientLease(native, new Lease(this));
            _active++;
            return lease;
        }
    }

    private void FinishInitialization(Task<NativeCosmosClient> task)
    {
        _ = task.Exception; // Observe failure even when all callers cancelled their own waits.
        lock (_gate)
        {
            if (_initialization != task) return; // A later operation is already retrying a failed attempt.
            if (task.IsCompletedSuccessfully) _connect = null; // No longer retain credentials just to retry discovery.
            _initializing = false;
            Monitor.PulseAll(_gate);
        }
    }

    internal Task<T> ExecuteAsync<T>(Func<NativeCosmosClient, Task<T>> action, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return FeedWait.Run(ExecuteCoreAsync(action, cancellationToken), cancellationToken);
    }

    private async Task<T> ExecuteCoreAsync<T>(Func<NativeCosmosClient, Task<T>> action, CancellationToken token)
    {
        using var lease = await AcquireLeaseAsync(token).ConfigureAwait(false);
        token.ThrowIfCancellationRequested();
        return await action(lease.Native).ConfigureAwait(false);
    }

    private sealed class Lease(CosmosClient owner) : IDisposable
    {
        private CosmosClient _owner = owner;
        public void Dispose()
        {
            CosmosClient client = Interlocked.Exchange(ref _owner, null);
            if (client == null) return;
            lock (client._gate) { if (--client._active == 0) Monitor.PulseAll(client._gate); }
        }
    }

    /// <summary>Waits for admitted native work, closes idle cursors, and releases this client's reference to its runtime.</summary>
    public void Dispose()
    {
        Task<NativeCosmosClient> initialization;
        lock (_gate)
        {
            if (_closing) { while (!_closed) Monitor.Wait(_gate); return; }
            _closing = true;
            // A cancelled caller may have left discovery running. Monitor.Wait releases the gate.
            while (_initializing || _active != 0) Monitor.Wait(_gate);
            initialization = _initialization;
            _connect = null;
        }
        try
        {
            if (initialization is { IsCompletedSuccessfully: true }) initialization.Result.Dispose();
        }
        finally
        {
            try { _runtimeAttachment?.Dispose(); }
            finally { lock (_gate) { _closed = true; Monitor.PulseAll(_gate); } }
        }
    }
}

/// <summary>A database reference scoped to a Cosmos account.</summary>
public sealed partial class CosmosDatabase
{
    internal CosmosDatabase(CosmosClient client, string id)
    {
        CosmosItemJson.ValidateText(id, nameof(id), true);
        Client = client;
        Id = id;
    }
    internal CosmosClient Client { get; }
    /// <summary>The database identifier.</summary>
    public string Id { get; }

    /// <summary>Returns a local container reference. The first service operation resolves the container.</summary>
    public CosmosContainer GetContainer(string id)
    {
        CosmosItemJson.ValidateText(id, nameof(id), true);
        return new CosmosContainer(this, id);
    }

    /// <summary>Resolves the existing container; it is not created by this call.</summary>
    public Task<CosmosContainer> GetContainerAsync(string id, CancellationToken cancellationToken = default)
    {
        CosmosContainer container = GetContainer(id);
        return Client.ExecuteAsync(async native =>
        {
            nint handle = await native.ResolveFeedContainerAsync(Id, id).ConfigureAwait(false);
            NativeMethods.ContainerRefFree(handle);
            return container;
        }, cancellationToken);
    }
}

/// <summary>A container for point operations, batches, queries, and change feeds.</summary>
public sealed partial class CosmosContainer
{
    internal CosmosContainer(CosmosDatabase database, string id) => (Database, Id) = (database, id);
    internal CosmosDatabase Database { get; }
    /// <summary>The container identifier.</summary>
    public string Id { get; }
}

internal readonly struct NativeClientLease(NativeCosmosClient native, IDisposable lifetime) : IDisposable
{
    internal NativeCosmosClient Native { get; } = native;
    public void Dispose() => lifetime.Dispose();
}