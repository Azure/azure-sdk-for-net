// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.Messaging.WebPubSub
{
    /// <summary>
    /// Azure Web PubSub Service Client.
    /// </summary>
    public partial class WebPubSubServiceClient
    {
        private const string ClientTokenResponseTokenPropertyName = "token";

        private static void ValidatePathParameter(string value, string paramName)
        {
            Argument.AssertNotNullOrEmpty(value, paramName);
            if (value == "." || value == "..")
            {
                throw new ArgumentException("Path parameters cannot be '.' or '..'.", paramName);
            }
        }

        /// <summary>
        /// Creates a URI with authentication token for the clients.
        /// </summary>
        /// <param name="expiresAt">UTC time when the token expires.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <param name="roles">Roles that the connection with the generated token will have.</param>
        /// <returns></returns>
#pragma warning disable AZC0015 // Unexpected client method return type.
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Uri GetClientAccessUri(DateTimeOffset expiresAt, string userId, IEnumerable<string> roles, CancellationToken cancellationToken)
#pragma warning restore AZC0015 // Unexpected client method return type.
            => GetClientAccessUriInternal(expiresAt, userId, roles, null, WebPubSubClientProtocol.Default, async: false, cancellationToken).EnsureCompleted();

        /// <summary>
        /// Creates a URI with authentication token for the clients.
        /// </summary>
        /// <param name="expiresAt">UTC time when the token expires.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <param name="roles">Roles that the connection with the generated token will have.</param>
        /// <param name="groups">Groups that the connection with the generated token will join when it connects.</param>
        /// <returns></returns>
#pragma warning disable AZC0015 // Unexpected client method return type.
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Uri GetClientAccessUri(DateTimeOffset expiresAt, string userId, IEnumerable<string> roles, IEnumerable<string> groups, CancellationToken cancellationToken)
#pragma warning restore AZC0015 // Unexpected client method return type.
            => GetClientAccessUriInternal(expiresAt, userId, roles, groups, WebPubSubClientProtocol.Default, async: false, cancellationToken).EnsureCompleted();

        /// <summary>
        /// Creates a URI with authentication token for the clients.
        /// </summary>
        /// <param name="expiresAt">UTC time when the token expires.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <param name="roles">Roles that the connection with the generated token will have.</param>
        /// <param name="groups">Groups that the connection with the generated token will join when it connects.</param>
        /// <param name="clientProtocol">The client protocol.</param>
        /// <returns></returns>
#pragma warning disable AZC0015 // Unexpected client method return type.
        public virtual Uri GetClientAccessUri(DateTimeOffset expiresAt, string userId = default, IEnumerable<string> roles = default, IEnumerable<string> groups = default, WebPubSubClientProtocol clientProtocol = default, CancellationToken cancellationToken = default)
#pragma warning restore AZC0015 // Unexpected client method return type.
            => GetClientAccessUriInternal(expiresAt, userId, roles, groups, clientProtocol, async: false, cancellationToken).EnsureCompleted();

        /// <summary>
        /// Creates a URI with authentication token for the clients.
        /// </summary>
        /// <param name="expiresAt">UTC time when the token expires.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <param name="roles">Roles that the connection with the generated token will have.</param>
        /// <returns></returns>
#pragma warning disable AZC0015 // Unexpected client method return type.
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual async Task<Uri> GetClientAccessUriAsync(DateTimeOffset expiresAt, string userId, IEnumerable<string> roles, CancellationToken cancellationToken)
            => await GetClientAccessUriInternal(expiresAt, userId, roles, null, WebPubSubClientProtocol.Default, async: true, cancellationToken).ConfigureAwait(false);
#pragma warning restore AZC0015 // Unexpected client method return type.

        /// <summary>
        /// Creates a URI with authentication token for the clients.
        /// </summary>
        /// <param name="expiresAt">UTC time when the token expires.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <param name="roles">Roles that the connection with the generated token will have.</param>
        /// <param name="groups">Groups that the connection with the generated token will join when it connects.</param>
        /// <returns></returns>
#pragma warning disable AZC0015 // Unexpected client method return type.
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual async Task<Uri> GetClientAccessUriAsync(DateTimeOffset expiresAt, string userId, IEnumerable<string> roles, IEnumerable<string> groups, CancellationToken cancellationToken)
            => await GetClientAccessUriInternal(expiresAt, userId, roles, groups, WebPubSubClientProtocol.Default, async: true, cancellationToken).ConfigureAwait(false);
#pragma warning restore AZC0015 // Unexpected client method return type.

        /// <summary>
        /// Creates a URI with authentication token for the clients..
        /// </summary>
        /// <param name="expiresAt">UTC time when the token expires.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <param name="roles">Roles that the connection with the generated token will have.</param>
        /// <param name="groups">Groups that the connection with the generated token will join when it connects.</param>
        /// <param name="clientProtocol">The client protocol.</param>
        /// <returns></returns>
#pragma warning disable AZC0015 // Unexpected client method return type.
        public virtual async Task<Uri> GetClientAccessUriAsync(DateTimeOffset expiresAt, string userId = default, IEnumerable<string> roles = default, IEnumerable<string> groups = default, WebPubSubClientProtocol clientProtocol = default, CancellationToken cancellationToken = default)
            => await GetClientAccessUriInternal(expiresAt, userId, roles, groups, clientProtocol, async: true, cancellationToken).ConfigureAwait(false);
#pragma warning restore AZC0015 // Unexpected client method return type.

        /// <summary>
        /// Creates a URI with authentication token for the clients.
        /// </summary>
        /// <param name="expiresAfter">Defaults to one hour, if not specified. Must be greater or equal zero.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="roles">Roles that the connection with the generated token will have.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns></returns>
#pragma warning disable AZC0015 // Unexpected client method return type.
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Uri GetClientAccessUri(
            TimeSpan expiresAfter,
            string userId,
            IEnumerable<string> roles,
            CancellationToken cancellationToken)
#pragma warning restore AZC0015 // Unexpected client method return type.
        {
            return GetClientAccessUriInternal(expiresAfter, userId, roles, null, WebPubSubClientProtocol.Default, false, cancellationToken).EnsureCompleted();
        }

        /// <summary>
        /// Creates a URI with authentication token for the clients.
        /// </summary>
        /// <param name="expiresAfter">Defaults to one hour, if not specified. Must be greater or equal zero.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="roles">Roles that the connection with the generated token will have.</param>
        /// <param name="groups">Groups that the connection with the generated token will join when it connects.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns></returns>
#pragma warning disable AZC0015 // Unexpected client method return type.
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Uri GetClientAccessUri(
            TimeSpan expiresAfter,
            string userId,
            IEnumerable<string> roles,
            IEnumerable<string> groups,
            CancellationToken cancellationToken)
#pragma warning restore AZC0015 // Unexpected client method return type.
        {
            return GetClientAccessUriInternal(expiresAfter, userId, roles, groups, WebPubSubClientProtocol.Default, false, cancellationToken).EnsureCompleted();
        }

        /// <summary>
        /// Creates a URI with authentication token for the clients.
        /// </summary>
        /// <param name="expiresAfter">Defaults to one hour, if not specified. Must be greater or equal zero.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="roles">Roles that the connection with the generated token will have.</param>
        /// <param name="groups">Groups that the connection with the generated token will join when it connects.</param>
        /// <param name="clientProtocol">The client protocol.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns></returns>
#pragma warning disable AZC0015 // Unexpected client method return type.
        public virtual Uri GetClientAccessUri(
            TimeSpan expiresAfter = default,
            string userId = default,
            IEnumerable<string> roles = default,
            IEnumerable<string> groups = default,
            WebPubSubClientProtocol clientProtocol = default,
            CancellationToken cancellationToken = default)
#pragma warning restore AZC0015 // Unexpected client method return type.
        {
            return GetClientAccessUriInternal(expiresAfter, userId, roles, groups, clientProtocol, false, cancellationToken).EnsureCompleted();
        }

        /// <summary>
        /// Creates a URI with authentication token for the clients.
        /// </summary>
        /// <param name="expiresAfter">Defaults to one hour, if not specified. Must be greater or equal zero.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="roles">Roles that the connection with the generated token will have.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns></returns>
#pragma warning disable AZC0015 // Unexpected client method return type.
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual async Task<Uri> GetClientAccessUriAsync(
            TimeSpan expiresAfter,
            string userId,
            IEnumerable<string> roles,
            CancellationToken cancellationToken)
#pragma warning restore AZC0015 // Unexpected client method return type.
        {
            return await GetClientAccessUriInternal(expiresAfter, userId, roles, null, WebPubSubClientProtocol.Default, true, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Creates a URI with authentication token for the clients.
        /// </summary>
        /// <param name="expiresAfter">Defaults to one hour, if not specified. Must be greater or equal zero.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="roles">Roles that the connection with the generated token will have.</param>
        /// <param name="groups">Groups that the connection with the generated token will join when it connects.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns></returns>
#pragma warning disable AZC0015 // Unexpected client method return type.
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual async Task<Uri> GetClientAccessUriAsync(
            TimeSpan expiresAfter,
            string userId,
            IEnumerable<string> roles,
            IEnumerable<string> groups,
            CancellationToken cancellationToken)
#pragma warning restore AZC0015 // Unexpected client method return type.
        {
            return await GetClientAccessUriInternal(expiresAfter, userId, roles, groups, WebPubSubClientProtocol.Default, true, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Creates a URI with authentication token for the clients.
        /// </summary>
        /// <param name="expiresAfter">Defaults to one hour, if not specified. Must be greater or equal zero.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="roles">Roles that the connection with the generated token will have.</param>
        /// <param name="groups">Groups that the connection with the generated token will join when it connects.</param>
        /// <param name="clientProtocol">The client protocol.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns></returns>
#pragma warning disable AZC0015 // Unexpected client method return type.
        public virtual async Task<Uri> GetClientAccessUriAsync(
            TimeSpan expiresAfter = default,
            string userId = default,
            IEnumerable<string> roles = default,
            IEnumerable<string> groups = default,
            WebPubSubClientProtocol clientProtocol = default,
            CancellationToken cancellationToken = default)
#pragma warning restore AZC0015 // Unexpected client method return type.
        {
            return await GetClientAccessUriInternal(expiresAfter, userId, roles, groups, clientProtocol, true, cancellationToken).ConfigureAwait(false);
        }

        internal static int GetMinutesToExpire(TimeSpan expiresAfter) => Math.Max((int)expiresAfter.TotalMinutes, 1);

        internal static int GetMinutesToExpire(DateTimeOffset expiresAt) => Math.Max((int)expiresAt.Subtract(DateTimeOffset.UtcNow).TotalMinutes, 1);

        private async Task<Uri> GetClientAccessUriInternal(
           DateTimeOffset expiresAt,
           string userId = default,
           IEnumerable<string> roles = default,
           IEnumerable<string> groups = default,
           WebPubSubClientProtocol clientProtocol = default,
           bool async = true,
           CancellationToken cancellationToken = default)
        {
            var uri = new RequestUriBuilder();
            uri.Reset(Endpoint);
            if (!uri.Path.EndsWith("/", StringComparison.Ordinal))
            {
                uri.AppendPath("/", escape: false);
            }
            uri.AppendPath(GetClientPathPrefix(clientProtocol), escape: false);
            uri.AppendPath(_hub, escape: true);

            string token = await GetClientAccessTokenCore(
                expiresAt, userId, roles, groups, clientProtocol, uri.ToString(), async, cancellationToken).ConfigureAwait(false);
            uri.Scheme = uri.Scheme == "http" ? "ws" : "wss";
            uri.AppendQuery("access_token", token);
            return uri.ToUri();
        }

        private Task<Uri> GetClientAccessUriInternal(
            TimeSpan expireAfter,
            string userId = default,
            IEnumerable<string> roles = default,
            IEnumerable<string> groups = default,
            WebPubSubClientProtocol clientProtocol = default,
            bool async = true,
            CancellationToken cancellationToken = default)
        {
            return GetClientAccessUriInternal(expireAfter == default ? DateTimeOffset.UtcNow.Add(TimeSpan.FromHours(1)) : DateTimeOffset.UtcNow.Add(expireAfter), userId, roles, groups, clientProtocol, async, cancellationToken);
        }

        /// <summary>
        /// Parse connection string to endpoint and credential.
        /// </summary>
        /// <returns></returns>
        internal static (Uri Endpoint, AzureKeyCredential Credential) ParseConnectionString(string connectionString)
        {
            return ConnectionStringParser.Parse(connectionString);
        }

        internal static string PermissionToString(WebPubSubPermission permission)
        {
            switch (permission)
            {
                case WebPubSubPermission.SendToGroup:
                    return "sendToGroup";
                case WebPubSubPermission.JoinLeaveGroup:
                    return "joinLeaveGroup";
                default:
                    throw new ArgumentOutOfRangeException(nameof(permission));
            }
        }

        private static string GetClientPathPrefix(WebPubSubClientProtocol clientProtocol) => clientProtocol switch
        {
            WebPubSubClientProtocol.Default => "client/hubs/",
            WebPubSubClientProtocol.Mqtt => "clients/mqtt/hubs/",
            WebPubSubClientProtocol.SocketIO => "clients/socketio/hubs/",
            _ => throw new ArgumentOutOfRangeException(nameof(clientProtocol))
        };

        private async Task<string> GetClientAccessTokenCore(
             DateTimeOffset expiresAt,
             string userId,
             IEnumerable<string> roles,
             IEnumerable<string> groups,
             WebPubSubClientProtocol clientAccess,
             string audience,
             bool async,
             CancellationToken cancellationToken = default)
        {
            if (clientAccess == WebPubSubClientProtocol.Mqtt && _apiVersionEnum < WebPubSubServiceClientOptions.ServiceVersion.V2024_01_01)
            {
                throw new NotSupportedException($"Generating a client access URI for MQTT is only supported in API version {WebPubSubServiceClientOptions.ServiceVersion.V2024_01_01.ToVersionString()} or later.  You are currently using API version {_apiVersion}.");
            }
            var clientEndpointString = clientAccess switch
            {
                WebPubSubClientProtocol.Default => "default",
                WebPubSubClientProtocol.Mqtt => "mqtt",
                WebPubSubClientProtocol.SocketIO => "socketio",
                _ => throw new ArgumentOutOfRangeException(nameof(clientAccess))
            };
            if (_tokenCredential != null)
            {
                RequestContext context = new() { CancellationToken = cancellationToken };

                var minutesToExpire = GetMinutesToExpire(expiresAt);

                Response clientTokenResponse = async ?
                    await GenerateClientTokenImplAsync(userId, roles, minutesToExpire, groups, clientEndpointString, context).ConfigureAwait(false) :
                    GenerateClientTokenImpl(userId, roles, minutesToExpire, groups, clientEndpointString, context);
                using var jsonDocument = JsonDocument.Parse(clientTokenResponse.Content);
                return jsonDocument.RootElement.GetProperty(ClientTokenResponseTokenPropertyName).GetString();
            }
            else if (_credential != null)
            {
                return WebPubSubClientAccessTokenGenerator.Generate(_credential, audience, expiresAt, userId, roles, groups);
            }
            else
            {
                throw new InvalidOperationException($"{nameof(WebPubSubServiceClient)} must be constructed with either a {typeof(TokenCredential)} or {typeof(AzureKeyCredential)} to generate client access URIs.");
            }
        }
    }
}
