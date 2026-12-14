// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Azure.Core;

namespace Azure.Data.Cosmos.Interop
{
    [Experimental("SCME0002")]
    internal sealed class GatewayPrototypeClient : IDisposable
    {
        private readonly Uri _endpoint;
        private readonly string _accountKey;
        private readonly TokenCredential _tokenCredential;
        private readonly GatewaySettings _clientOptions;
        private readonly NativeOperationTransportFactory _transportFactory;
        private readonly Func<Uri, TokenCredential, GatewaySettings, INativeOperationTransport> _tokenTransportFactory;
        private readonly object _lock = new object();
        private INativeOperationTransport _transport;
        private bool _disposed;

        public GatewayPrototypeClient(GatewayPrototypeClientSettings settings)
            : this(settings, static (endpoint, key, options) => new NativeCosmosClient(endpoint, key, options))
        {
        }

        internal GatewayPrototypeClient(
            GatewayPrototypeClientSettings settings,
            NativeOperationTransportFactory transportFactory)
            : this(settings, transportFactory, static (endpoint, credential, options) =>
                new NativeCosmosClient(endpoint, null, credential, options, null))
        {
        }

        internal GatewayPrototypeClient(
            GatewayPrototypeClientSettings settings,
            NativeOperationTransportFactory transportFactory,
            Func<Uri, TokenCredential, GatewaySettings, INativeOperationTransport> tokenTransportFactory)
        {
            ArgumentNullException.ThrowIfNull(settings);
            ArgumentNullException.ThrowIfNull(transportFactory);
            ArgumentNullException.ThrowIfNull(tokenTransportFactory);

            if (settings.Endpoint == null ||
                (settings.Endpoint.Scheme != Uri.UriSchemeHttp &&
                 settings.Endpoint.Scheme != Uri.UriSchemeHttps))
            {
                throw new ArgumentException("A valid HTTP or HTTPS Cosmos endpoint is required.", nameof(settings));
            }

            CaptureCredential(settings, out _accountKey, out _tokenCredential);
            _endpoint = settings.Endpoint;
            _clientOptions = GatewaySettings.Capture(settings.Options);
            _transportFactory = transportFactory;
            _tokenTransportFactory = tokenTransportFactory;
        }

        internal Uri Endpoint => _endpoint;

        internal GatewaySettings ClientOptions => _clientOptions;

        internal bool IsNativeTransportCreated
        {
            get
            {
                lock (_lock)
                {
                    return _transport != null;
                }
            }
        }

        public Task<NativeResponse> CreateDatabaseAsync(
            string databaseId,
            GatewayPrototypeOptions operationOptions = null)
        {
            GatewaySettings options = GatewaySettings.Capture(operationOptions);
            return GetTransport(requiresAccountKey: true).CreateDatabaseAsync(databaseId, options);
        }

        public Task<NativeResponse> CreateContainerAsync(
            string databaseId,
            string containerId,
            string partitionKeyPath,
            GatewayPrototypeOptions operationOptions = null)
        {
            GatewaySettings options = GatewaySettings.Capture(operationOptions);
            return GetTransport(requiresAccountKey: true).CreateContainerAsync(databaseId, containerId, partitionKeyPath, options);
        }

        public Task<NativeResponse> CreateItemAsync(
            string databaseId,
            string containerId,
            string partitionKeyValue,
            ReadOnlyMemory<byte> itemJson,
            GatewayPrototypeOptions operationOptions = null)
        {
            GatewaySettings options = GatewaySettings.Capture(operationOptions);
            return GetTransport().CreateItemAsync(databaseId, containerId, partitionKeyValue, itemJson, options);
        }

        public void Dispose()
        {
            INativeOperationTransport transport;
            lock (_lock)
            {
                if (_disposed)
                {
                    return;
                }

                _disposed = true;
                transport = _transport;
                _transport = null;
            }

            transport?.Dispose();
        }

        private INativeOperationTransport GetTransport(bool requiresAccountKey = false)
        {
            lock (_lock)
            {
                if (_disposed)
                {
                    throw new ObjectDisposedException(nameof(GatewayPrototypeClient));
                }

                if (requiresAccountKey && _tokenCredential != null)
                {
                    throw new NotSupportedException(
                        "Creating a database or container requires an account key. Use a pre-provisioned container for token-authenticated item operations.");
                }

                return _transport ??= _tokenCredential == null
                    ? _transportFactory(_endpoint, _accountKey, _clientOptions)
                    : _tokenTransportFactory(_endpoint, _tokenCredential, _clientOptions);
            }
        }

        private static void CaptureCredential(
            GatewayPrototypeClientSettings settings,
            out string accountKey,
            out TokenCredential tokenCredential)
        {
            accountKey = settings.Credential?.Key;
            tokenCredential = settings.CredentialProvider switch
            {
                null => null,
                TokenCredential credential => credential,
                _ => throw new InvalidOperationException("The configured token provider must be an Azure.Core.TokenCredential."),
            };

            if (tokenCredential != null)
            {
                if (!string.IsNullOrEmpty(accountKey))
                {
                    throw new InvalidOperationException("Specify either an API key or a token credential, not both.");
                }

                return;
            }

            string credentialSource = settings.Credential?.CredentialSource;
            if (!string.IsNullOrEmpty(credentialSource) &&
                !string.Equals(credentialSource, "apikeycredential", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Credential source '{credentialSource}' is not supported by this prototype.");
            }

            if (string.IsNullOrEmpty(accountKey))
            {
                throw new InvalidOperationException(
                    "Configure an ApiKeyCredential key or an Azure token credential for the Cosmos client.");
            }
        }
    }
}
