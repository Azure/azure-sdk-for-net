// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Azure.Data.Cosmos.Interop
{
    /// <summary>
    /// Minimal native transport over <c>azurecosmosdriver</c> for the create-item POC.
    /// It is deliberately invoked directly; no Azure.Core pipeline is constructed around it.
    /// </summary>
    internal sealed unsafe partial class NativeCosmosClient : INativeOperationTransport
    {
        private readonly IntPtr _runtime;
        private readonly bool _ownsRuntime;
        private readonly IDisposable _runtimeLease;
        private readonly IntPtr _account;
        private readonly IntPtr _driver;
        private readonly CompletionQueueLoop _queue;
        private readonly Dictionary<string, IntPtr> _databases = new Dictionary<string, IntPtr>(StringComparer.Ordinal);
        private readonly Dictionary<(string Database, string Container), IntPtr> _containers =
            new Dictionary<(string, string), IntPtr>();
        private readonly object _resourceLock = new object();
        private readonly object _submissionLock = new object();
        private int _disposed;

        public NativeCosmosClient(string endpoint, string key)
            : this(new Uri(endpoint ?? throw new ArgumentNullException(nameof(endpoint))), key, default)
        {
        }

        public NativeCosmosClient(Uri endpoint, string key, GatewaySettings clientOptions)
            : this(endpoint, key, null, clientOptions, null)
        {
        }

        public NativeCosmosClient(Uri endpoint, string key, Azure.Core.TokenCredential credential,
            GatewaySettings clientOptions, CosmosClientOptions publicOptions, IntPtr attachedRuntime = default)
        {
            ArgumentNullException.ThrowIfNull(endpoint);
            if (credential == null)
            {
                ArgumentException.ThrowIfNullOrEmpty(key);
            }
            else if (!string.IsNullOrEmpty(key))
            {
                throw new ArgumentException("Specify either an account key or a token credential, not both.", nameof(key));
            }
            if (endpoint.Scheme != Uri.UriSchemeHttp && endpoint.Scheme != Uri.UriSchemeHttps)
            {
                throw new ArgumentException("The endpoint must use HTTP or HTTPS.", nameof(endpoint));
            }

            ValidateNativeVersion();

            IntPtr runtime = IntPtr.Zero;
            IntPtr account = IntPtr.Zero;
            IntPtr driver = IntPtr.Zero;
            IDisposable runtimeLease = null;
            CompletionQueueLoop queue = null;
            try
            {
                int status;
                IntPtr error;
                if (publicOptions == null)
                {
                    status = NativeMethods.RuntimeBuild(IntPtr.Zero, out runtime, out error);
                    ThrowIfFailed(status, error, "cosmos_runtime_build");
                }
                else if (attachedRuntime != IntPtr.Zero)
                {
                    runtime = attachedRuntime; // Borrowed from the owning CosmosClient until its Dispose completes.
                }
                else
                {
                    runtimeLease = CosmosRuntime.Acquire(publicOptions.Runtime, out runtime);
                }

                byte[] endpointBytes = Encoding.UTF8.GetBytes(endpoint.AbsoluteUri);
                fixed (byte* endpointPtr = endpointBytes)
                {
                    var endpointView = View(endpointPtr, endpointBytes.Length);
                    if (credential != null)
                    {
                        status = NativeTokenProvider.CreateAccount(endpointView, credential, out account, out error);
                        ThrowIfFailed(status, error, "cosmos_account_ref_with_credential");
                    }
                    else
                    {
                        byte[] keyBytes = Encoding.UTF8.GetBytes(key);
                        try
                        {
                            fixed (byte* keyPtr = keyBytes)
                            {
                                status = NativeMethods.AccountRefWithMasterKey(endpointView, View(keyPtr, keyBytes.Length),
                                    out account, out error);
                            }
                        }
                        finally
                        {
                            System.Security.Cryptography.CryptographicOperations.ZeroMemory(keyBytes);
                        }
                        ThrowIfFailed(status, error, "cosmos_account_ref_with_master_key");
                    }
                }

                IntPtr driverOptions = publicOptions == null ? BuildDriverOptions(account, clientOptions) : BuildPublicDriverOptions(account, publicOptions);
                try
                {
                    status = NativeMethods.DriverGetOrCreateBlocking(
                        runtime,
                        account,
                        driverOptions,
                        out driver,
                        out error);
                    ThrowIfFailed(status, error, "cosmos_driver_get_or_create_blocking");
                }
                finally
                {
                    if (driverOptions != IntPtr.Zero)
                    {
                        NativeMethods.DriverOptionsFree(driverOptions);
                    }
                }

                queue = new CompletionQueueLoop(runtime, publicOptions?.DiagnosticsVerbosity ?? default);

                _runtime = runtime;
                _ownsRuntime = publicOptions == null;
                _runtimeLease = runtimeLease;
                runtimeLease = null;
                _account = account;
                _driver = driver;
                _queue = queue;
                runtime = account = driver = IntPtr.Zero;
                queue = null;
            }
            finally
            {
                queue?.Dispose();
                if (driver != IntPtr.Zero)
                {
                    NativeMethods.DriverFree(driver);
                }
                if (account != IntPtr.Zero)
                {
                    NativeMethods.AccountRefFree(account);
                }
                if (runtimeLease != null)
                {
                    runtimeLease.Dispose();
                }
                else if (publicOptions == null && runtime != IntPtr.Zero)
                {
                    NativeMethods.RuntimeFree(runtime);
                }
            }
        }

        public static string NativeVersion
        {
            get
            {
                IntPtr version = NativeMethods.Version();
                if (version == IntPtr.Zero)
                {
                    throw new InvalidOperationException("cosmos_version returned NULL.");
                }

                return Marshal.PtrToStringUTF8(version);
            }
        }

        public Task<NativeResponse> CreateDatabaseAsync(string databaseId) =>
            CreateDatabaseAsync(databaseId, default);

        public Task<NativeResponse> CreateDatabaseAsync(
            string databaseId,
            GatewaySettings operationOptions)
        {
            ArgumentException.ThrowIfNullOrEmpty(databaseId);
            byte[] body = Json(writer =>
            {
                writer.WriteStartObject();
                writer.WriteString("id", databaseId);
                writer.WriteEndObject();
            });

            var request = new NativeMethods.OperationRequest
            {
                Kind = NativeMethods.OperationKindCreateDatabase,
                Account = _account,
                MaxItemCount = -1,
            };
            return SubmitWithBody(ref request, body, operationOptions);
        }

        public Task<NativeResponse> CreateContainerAsync(
            string databaseId,
            string containerId,
            string partitionKeyPath) =>
            CreateContainerAsync(databaseId, containerId, partitionKeyPath, default);

        public Task<NativeResponse> CreateContainerAsync(
            string databaseId,
            string containerId,
            string partitionKeyPath,
            GatewaySettings operationOptions)
        {
            ArgumentException.ThrowIfNullOrEmpty(databaseId);
            ArgumentException.ThrowIfNullOrEmpty(containerId);
            ArgumentException.ThrowIfNullOrEmpty(partitionKeyPath);
            byte[] body = Json(writer =>
            {
                writer.WriteStartObject();
                writer.WriteString("id", containerId);
                writer.WriteStartObject("partitionKey");
                writer.WriteStartArray("paths");
                writer.WriteStringValue(partitionKeyPath);
                writer.WriteEndArray();
                writer.WriteString("kind", "Hash");
                writer.WriteEndObject();
                writer.WriteEndObject();
            });

            var request = new NativeMethods.OperationRequest
            {
                Kind = NativeMethods.OperationKindCreateContainer,
                Database = GetDatabase(databaseId),
                MaxItemCount = -1,
            };
            return SubmitWithBody(ref request, body, operationOptions);
        }

        public Task<NativeResponse> CreateItemAsync(
            string databaseId,
            string containerId,
            string partitionKeyValue,
            ReadOnlyMemory<byte> itemJson) =>
            CreateItemAsync(databaseId, containerId, partitionKeyValue, itemJson, default);

        public Task<NativeResponse> CreateItemAsync(
            string databaseId,
            string containerId,
            string partitionKeyValue,
            ReadOnlyMemory<byte> itemJson,
            GatewaySettings operationOptions)
        {
            ArgumentException.ThrowIfNullOrEmpty(databaseId);
            ArgumentException.ThrowIfNullOrEmpty(containerId);
            ArgumentNullException.ThrowIfNull(partitionKeyValue);
            var request = new NativeMethods.OperationRequest
            {
                Kind = NativeMethods.OperationKindCreateItem,
                Container = GetContainer(databaseId, containerId),
                MaxItemCount = -1,
            };

            byte[] partitionKeyBytes = Encoding.UTF8.GetBytes(partitionKeyValue);
            fixed (byte* partitionKeyPtr = partitionKeyBytes)
            fixed (byte* bodyPtr = itemJson.Span)
            {
                var component = new NativeMethods.PartitionKeyComponent
                {
                    Kind = NativeMethods.PartitionKeyComponentKindString,
                    Value = new NativeMethods.PartitionKeyComponentValue
                    {
                        StringValue = View(partitionKeyPtr, partitionKeyBytes.Length),
                    },
                };
                request.PartitionKeyComponents = (IntPtr)(&component);
                request.PartitionKeyLength = (UIntPtr)1;
                request.Body = (IntPtr)bodyPtr;
                request.BodyLength = (UIntPtr)itemJson.Length;

                return Submit(ref request, operationOptions);
            }
        }

        public void Dispose()
        {
            lock (_submissionLock)
            {
                if (Interlocked.Exchange(ref _disposed, 1) != 0)
                {
                    return;
                }
            }

            DisposeFeeds();
            _queue.Dispose();

            IntPtr[] containers;
            IntPtr[] databases;
            lock (_resourceLock)
            {
                containers = new IntPtr[_containers.Count];
                _containers.Values.CopyTo(containers, 0);
                databases = new IntPtr[_databases.Count];
                _databases.Values.CopyTo(databases, 0);
                _containers.Clear();
                _databases.Clear();
            }

            foreach (IntPtr container in containers)
            {
                NativeMethods.ContainerRefFree(container);
            }
            foreach (IntPtr database in databases)
            {
                NativeMethods.DatabaseRefFree(database);
            }
            NativeMethods.DriverFree(_driver);
            NativeMethods.AccountRefFree(_account);
            if (_ownsRuntime) NativeMethods.RuntimeFree(_runtime);
            _runtimeLease?.Dispose();
        }

        private Task<NativeResponse> SubmitWithBody(
            ref NativeMethods.OperationRequest request,
            byte[] body,
            GatewaySettings operationOptions)
        {
            fixed (byte* bodyPtr = body)
            {
                request.Body = (IntPtr)bodyPtr;
                request.BodyLength = (UIntPtr)body.Length;
                return Submit(ref request, operationOptions);
            }
        }

        private Task<NativeResponse> Submit(
            ref NativeMethods.OperationRequest request,
            GatewaySettings operationOptions)
        {
            ThrowIfDisposed();
            if (operationOptions.IsEmpty)
            {
                request.Options = IntPtr.Zero;
                return SubmitCore(ref request);
            }

            NativeMethods.OperationOptions nativeOptions = NativeMethods.OperationOptionsDefault();
            operationOptions.ApplyTo(ref nativeOptions);
            request.Options = (IntPtr)(&nativeOptions);
            return SubmitCore(ref request);
        }

        private Task<NativeResponse> SubmitCore(ref NativeMethods.OperationRequest request)
        {
            lock (_submissionLock)
            {
                ThrowIfDisposed();
                var operation = new NativeAsyncOperation();
                IntPtr userData = operation.AllocateUserData();

                IntPtr handle;
                int preError;
                try
                {
                    handle = NativeMethods.SubmitSingletonOperation(
                        _driver,
                        ref request,
                        _queue.Handle,
                        userData,
                        out preError);
                }
                catch
                {
                    GCHandle.FromIntPtr(userData).Free();
                    throw;
                }

                if (handle == IntPtr.Zero)
                {
                    GCHandle.FromIntPtr(userData).Free();
                    operation.Completion.TrySetException(
                        new NativeOperationException(
                            $"Submit #{operation.Id}",
                            preError,
                            NativeMethods.HttpStatusOf(preError),
                            null));
                    return operation.Completion.Task;
                }

                operation.Completion.Task.ContinueWith(
                    static (_, state) => NativeMethods.OperationHandleFree((IntPtr)state),
                    handle,
                    CancellationToken.None,
                    TaskContinuationOptions.ExecuteSynchronously,
                    TaskScheduler.Default);
                return operation.Completion.Task;
            }
        }

        private IntPtr GetDatabase(string databaseId)
        {
            ThrowIfDisposed();
            lock (_resourceLock)
            {
                ThrowIfDisposed();
                if (_databases.TryGetValue(databaseId, out IntPtr existing))
                {
                    return existing;
                }

                byte[] idBytes = Encoding.UTF8.GetBytes(databaseId);
                fixed (byte* idPtr = idBytes)
                {
                    int status = NativeMethods.DatabaseRefCreate(
                        _account,
                        View(idPtr, idBytes.Length),
                        out IntPtr database);
                    ThrowIfFailed(status, IntPtr.Zero, "cosmos_database_ref_create");
                    _databases.Add(databaseId, database);
                    return database;
                }
            }
        }

        private IntPtr GetContainer(string databaseId, string containerId)
        {
            ThrowIfDisposed();
            var key = (databaseId, containerId);
            lock (_resourceLock)
            {
                ThrowIfDisposed();
                if (_containers.TryGetValue(key, out IntPtr existing))
                {
                    return existing;
                }

                byte[] databaseBytes = Encoding.UTF8.GetBytes(databaseId);
                byte[] containerBytes = Encoding.UTF8.GetBytes(containerId);
                fixed (byte* databasePtr = databaseBytes)
                fixed (byte* containerPtr = containerBytes)
                {
                    int status = NativeMethods.DriverResolveContainerBlocking(
                        _runtime,
                        _driver,
                        View(databasePtr, databaseBytes.Length),
                        View(containerPtr, containerBytes.Length),
                        out IntPtr container,
                        out IntPtr error);
                    ThrowIfFailed(status, error, "cosmos_driver_resolve_container_blocking");
                    _containers.Add(key, container);
                    return container;
                }
            }
        }

        private static IntPtr BuildDriverOptions(IntPtr account, GatewaySettings clientOptions)
        {
            if (clientOptions.IsEmpty)
            {
                return IntPtr.Zero;
            }

            NativeMethods.OperationOptions operationOptions = NativeMethods.OperationOptionsDefault();
            clientOptions.ApplyTo(ref operationOptions);
            NativeMethods.DriverOptionsConfigV2 config = NativeMethods.DriverOptionsConfigV2Default();
            config.OperationOptions = (IntPtr)(&operationOptions);

            int status = NativeMethods.DriverOptionsBuildV2(account, ref config, out IntPtr options);
            if (status != NativeMethods.StatusSuccess)
            {
                if (options != IntPtr.Zero)
                {
                    NativeMethods.DriverOptionsFree(options);
                }
                ThrowIfFailed(status, IntPtr.Zero, "cosmos_driver_options_build_v2");
            }

            return options;
        }

        private static NativeMethods.StringView View(byte* data, int length) =>
            new NativeMethods.StringView { Data = (IntPtr)data, Length = (UIntPtr)length };

        internal static void ThrowIfFailed(int status, IntPtr error, string operation, Action<nint> free = null, Func<nint, string> decode = null)
        {
            try
            {
                if (status == NativeMethods.StatusSuccess) return;
                if (error == IntPtr.Zero) throw new NativeOperationException(operation, status, NativeMethods.HttpStatusOf(status), null);

                var response = NativeResponse.CopyError(status, *(NativeMethods.Error*)error, decode ?? Marshal.PtrToStringUTF8);
                throw NativeOperationException.Failure(operation, new CosmosResponse(response), cancelled: false);
            }
            finally
            {
                if (error != IntPtr.Zero) (free ?? NativeMethods.ErrorFree)(error);
            }
        }

        private static byte[] Json(Action<Utf8JsonWriter> write)
        {
            var buffer = new ArrayBufferWriter<byte>();
            using (var writer = new Utf8JsonWriter(buffer))
            {
                write(writer);
            }
            return buffer.WrittenSpan.ToArray();
        }

        private static void ValidateNativeVersion()
        {
            string version = NativeVersion;
            if (!string.Equals(version, NativeMethods.ExpectedVersion, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    $"azurecosmosdriver {NativeMethods.ExpectedVersion} is required, but {version} was loaded.");
            }
        }

        private void ThrowIfDisposed()
        {
            if (Volatile.Read(ref _disposed) != 0)
            {
                throw new ObjectDisposedException(nameof(NativeCosmosClient));
            }
        }
    }
}
