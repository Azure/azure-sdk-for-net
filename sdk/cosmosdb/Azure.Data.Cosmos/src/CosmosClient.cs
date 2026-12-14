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
    private readonly NativeCosmosClient _native;
    private readonly bool _keyAuth;
    private int _active;
    private bool _closing, _closed;

    /// <summary>Initializes an unconnected client for use by a mock implementation.</summary>
    protected CosmosClient() { }

    private CosmosClient(Uri endpoint, string key, TokenCredential credential, CosmosClientOptions options)
    {
        Endpoint = endpoint;
        Options = options;
        _keyAuth = key != null;
        _native = new NativeCosmosClient(endpoint, key, credential, default, options);
    }

    /// <summary>The account endpoint.</summary>
    public Uri Endpoint { get; }
    internal CosmosClientOptions Options { get; }

#pragma warning disable AZC0003, AZC0004, AZC0015 // Static asynchronous factories initialize and return a client, not an HTTP response.
    /// <summary>Initializes account metadata and routing using a Microsoft Entra credential. Cancellation bounds the wait, not native cleanup.</summary>
    public static Task<CosmosClient> CreateAsync(Uri endpoint, TokenCredential credential, CosmosClientOptions options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(credential);
        return OpenAsync(endpoint, null, credential, options, cancellationToken);
    }

    /// <summary>Initializes account metadata and routing using the current account key. Prefer a token credential for item access.</summary>
    public static Task<CosmosClient> CreateAsync(Uri endpoint, AzureKeyCredential credential, CosmosClientOptions options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(credential);
        return OpenAsync(endpoint, credential.Key, null, options, cancellationToken);
    }
#pragma warning restore AZC0003, AZC0004, AZC0015

    private static async Task<CosmosClient> OpenAsync(Uri endpoint, string key, TokenCredential credential, CosmosClientOptions options, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        if (!endpoint.IsAbsoluteUri || string.IsNullOrEmpty(endpoint.Host) || (endpoint.Scheme != Uri.UriSchemeHttps && endpoint.Scheme != Uri.UriSchemeHttp))
            throw new ArgumentException("An absolute HTTP or HTTPS Cosmos endpoint is required.", nameof(endpoint));
        token.ThrowIfCancellationRequested();
        CosmosClientOptions snapshot = (options ?? new CosmosClientOptions()).Snapshot();
        Task<CosmosClient> work = Task.Run(() => new CosmosClient(endpoint, key, credential, snapshot), token);
        try { return await work.WaitAsync(token).ConfigureAwait(false); }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            _ = work.ContinueWith(static t => { if (t.IsCompletedSuccessfully) t.Result.Dispose(); else _ = t.Exception; },
                CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);
            throw;
        }
    }

    /// <summary>Returns a database reference without contacting the service.</summary>
    public virtual CosmosDatabase GetDatabase(string id) => new(this, id);

#pragma warning disable AZC0004, AZC0015 // The native async lookup returns a resolved resource client, not a response.
    /// <summary>Resolves an existing container using the driver's metadata cache.</summary>
    public virtual Task<CosmosContainer> GetContainerAsync(string databaseId, string containerId, CancellationToken cancellationToken = default) =>
        GetDatabase(databaseId).GetContainerAsync(containerId, cancellationToken);
#pragma warning restore AZC0004, AZC0015

    internal void RequireKey()
    {
        if (!_keyAuth) throw new InvalidOperationException("This data-plane management operation requires account-key authentication.");
    }

    internal IDisposable AcquireLease(out NativeCosmosClient native)
    {
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_closing, this);
            native = _native ?? throw new InvalidOperationException("The mock client has no native connection.");
            var lease = new Lease(this);
            _active++;
            return lease;
        }
    }

    internal Task<T> ExecuteAsync<T>(Func<NativeCosmosClient, Task<T>> action, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return FeedWait.Run(ExecuteCoreAsync(action), cancellationToken);
    }

    private async Task<T> ExecuteCoreAsync<T>(Func<NativeCosmosClient, Task<T>> action)
    {
        using IDisposable lease = AcquireLease(out NativeCosmosClient native);
        return await action(native).ConfigureAwait(false);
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
        lock (_gate)
        {
            if (_closing) { while (!_closed) Monitor.Wait(_gate); return; }
            _closing = true;
            while (_active != 0) Monitor.Wait(_gate);
        }
        try { _native?.Dispose(); }
        finally { lock (_gate) { _closed = true; Monitor.PulseAll(_gate); } }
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

    /// <summary>Resolves the existing container; it is not created by this call.</summary>
    public Task<CosmosContainer> GetContainerAsync(string id, CancellationToken cancellationToken = default)
    {
        CosmosItemJson.ValidateText(id, nameof(id), true);
        return Client.ExecuteAsync(async native =>
        {
            nint handle = await native.ResolveFeedContainerAsync(Id, id).ConfigureAwait(false);
            NativeMethods.ContainerRefFree(handle);
            return new CosmosContainer(this, id);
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