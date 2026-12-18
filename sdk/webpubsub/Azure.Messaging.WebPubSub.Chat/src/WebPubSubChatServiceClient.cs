// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Messaging.WebPubSub.Chat
{
    // The generated settings-based constructor passes null as the authentication policy and ignores
    // settings.ConnectionString and settings.CredentialProvider. Suppress it and replace it with a
    // custom constructor that wires up either key authentication from ConnectionString or bearer token
    // authentication from CredentialProvider.
#pragma warning disable SCME0002 // Needed to reference experimental WebPubSubChatServiceClientSettings in CodeGenSuppress; remove when SCME0002 is no longer experimental.
    [CodeGenSuppress("WebPubSubChatServiceClient", typeof(WebPubSubChatServiceClientSettings))]
#pragma warning restore SCME0002
    [CodeGenSuppress("WebPubSubChatServiceClient", typeof(Uri), typeof(string), typeof(TokenCredential))]
    [CodeGenSuppress("WebPubSubChatServiceClient", typeof(Uri), typeof(string), typeof(TokenCredential), typeof(WebPubSubChatServiceClientOptions))]
    [CodeGenSuppress("WebPubSubChatServiceClient", typeof(HttpPipelinePolicy), typeof(Uri), typeof(string), typeof(WebPubSubChatServiceClientOptions))]
    [CodeGenSuppress("GetMessages", typeof(string), typeof(string), typeof(string), typeof(int?), typeof(CancellationToken))]
    [CodeGenSuppress("GetMessagesAsync", typeof(string), typeof(string), typeof(string), typeof(int?), typeof(CancellationToken))]
    public partial class WebPubSubChatServiceClient
    {
        internal virtual Pageable<WebPubSubChatMessage> GetMessages(string conversationId, string latestMessageId, string earliestMessageId, int? maxPageSize, CancellationToken cancellationToken)
        {
            Argument.AssertNotNullOrEmpty(conversationId, nameof(conversationId));

            return new GetMessagesCollectionResultOfT(
                this,
                conversationId,
                latestMessageId,
                earliestMessageId,
                maxPageSize,
                cancellationToken.ToRequestContext(),
                "WebPubSubChatServiceClient.GetMessages");
        }

        internal virtual AsyncPageable<WebPubSubChatMessage> GetMessagesAsync(string conversationId, string latestMessageId, string earliestMessageId, int? maxPageSize, CancellationToken cancellationToken)
        {
            Argument.AssertNotNullOrEmpty(conversationId, nameof(conversationId));

            return new GetMessagesAsyncCollectionResultOfT(
                this,
                conversationId,
                latestMessageId,
                earliestMessageId,
                maxPageSize,
                cancellationToken.ToRequestContext(),
                "WebPubSubChatServiceClient.GetMessages");
        }

        /// <summary>
        /// The hub name this client is connected to.
        /// </summary>
        public virtual string Hub => _hub;

        /// <summary> Query messages in a conversation from latest to earliest. </summary>
        /// <remarks>
        /// Message IDs are pagination cursors. The returned pageable follows the response nextLink.
        /// Resume from a saved continuation token with <c>AsPages(continuationToken)</c>.
        /// </remarks>
        /// <param name="conversationId"> Conversation identifier. </param>
        /// <param name="options"> Options for querying messages. </param>
        /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="conversationId"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="conversationId"/> is an empty string, and was expected to be non-empty. </exception>
        /// <exception cref="RequestFailedException"> Service returned a non-success status code. </exception>
        public virtual Pageable<WebPubSubChatMessage> GetMessages(string conversationId, MessageQueryOptions options = null, CancellationToken cancellationToken = default)
        {
            return GetMessages(
                conversationId,
                options?.LatestMessageId,
                options?.EarliestMessageId,
                options?.MaxPageSize,
                cancellationToken);
        }

        /// <summary> Query messages in a conversation from latest to earliest. </summary>
        /// <remarks>
        /// Message IDs are pagination cursors. The returned pageable follows the response nextLink.
        /// Resume from a saved continuation token with <c>AsPages(continuationToken)</c>.
        /// </remarks>
        /// <param name="conversationId"> Conversation identifier. </param>
        /// <param name="options"> Options for querying messages. </param>
        /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="conversationId"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="conversationId"/> is an empty string, and was expected to be non-empty. </exception>
        /// <exception cref="RequestFailedException"> Service returned a non-success status code. </exception>
        public virtual AsyncPageable<WebPubSubChatMessage> GetMessagesAsync(string conversationId, MessageQueryOptions options = null, CancellationToken cancellationToken = default)
        {
            return GetMessagesAsync(
                conversationId,
                options?.LatestMessageId,
                options?.EarliestMessageId,
                options?.MaxPageSize,
                cancellationToken);
        }

        /// <summary> Updates a message. </summary>
        /// <param name="conversationId">Conversation identifier.</param>
        /// <param name="messageId">Message identifier.</param>
        /// <param name="options">The message properties to update. Unset properties are unchanged.</param>
        /// <param name="matchConditions">Conditions for the request.</param>
        /// <param name="cancellationToken">The cancellation token that can be used to cancel the operation.</param>
        /// <exception cref="ArgumentNullException"><paramref name="conversationId"/>, <paramref name="messageId"/> or <paramref name="options"/> is null.</exception>
        /// <exception cref="ArgumentException"><paramref name="conversationId"/> or <paramref name="messageId"/> is an empty string.</exception>
        /// <exception cref="RequestFailedException">Service returned a non-success status code.</exception>
        /// <returns>The updated message.</returns>
        public virtual Response<WebPubSubChatMessage> UpdateMessage(
            string conversationId,
            string messageId,
            UpdateMessageOptions options,
            MatchConditions matchConditions = default,
            CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(options, nameof(options));

            using RequestContent content = options.ToRequestContent();
            Response response = UpdateMessage(conversationId, messageId, content, matchConditions, cancellationToken.ToRequestContext());
            return Response.FromValue((WebPubSubChatMessage)response, response);
        }

        /// <summary> Updates a message. </summary>
        /// <param name="conversationId">Conversation identifier.</param>
        /// <param name="messageId">Message identifier.</param>
        /// <param name="options">The message properties to update. Unset properties are unchanged.</param>
        /// <param name="matchConditions">Conditions for the request.</param>
        /// <param name="cancellationToken">The cancellation token that can be used to cancel the operation.</param>
        /// <exception cref="ArgumentNullException"><paramref name="conversationId"/>, <paramref name="messageId"/> or <paramref name="options"/> is null.</exception>
        /// <exception cref="ArgumentException"><paramref name="conversationId"/> or <paramref name="messageId"/> is an empty string.</exception>
        /// <exception cref="RequestFailedException">Service returned a non-success status code.</exception>
        /// <returns>The updated message.</returns>
        public virtual async Task<Response<WebPubSubChatMessage>> UpdateMessageAsync(
            string conversationId,
            string messageId,
            UpdateMessageOptions options,
            MatchConditions matchConditions = default,
            CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(options, nameof(options));

            using RequestContent content = options.ToRequestContent();
            Response response = await UpdateMessageAsync(conversationId, messageId, content, matchConditions, cancellationToken.ToRequestContext()).ConfigureAwait(false);
            return Response.FromValue((WebPubSubChatMessage)response, response);
        }

        /// <summary> Updates the supplied properties of a topic. </summary>
        /// <param name="roomId"> The room identifier. </param>
        /// <param name="topicId"> The topic identifier. </param>
        /// <param name="options"> The topic properties to update. Unset properties are unchanged. </param>
        /// <param name="matchConditions"> Conditions for the request. </param>
        /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="roomId"/>, <paramref name="topicId"/> or <paramref name="options"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="roomId"/> or <paramref name="topicId"/> is empty. </exception>
        /// <exception cref="RequestFailedException"> Service returned a non-success status code. </exception>
        /// <returns> The updated topic. </returns>
        public virtual Response<WebPubSubChatTopic> UpdateTopic(
            string roomId,
            string topicId,
            UpdateTopicOptions options,
            MatchConditions matchConditions = default,
            CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(options, nameof(options));

            using RequestContent content = options.ToRequestContent();
            Response response = UpdateTopic(roomId, topicId, content, matchConditions, cancellationToken.ToRequestContext());
            return Response.FromValue((WebPubSubChatTopic)response, response);
        }

        /// <summary> Updates the supplied properties of a topic. </summary>
        /// <param name="roomId"> The room identifier. </param>
        /// <param name="topicId"> The topic identifier. </param>
        /// <param name="options"> The topic properties to update. Unset properties are unchanged. </param>
        /// <param name="matchConditions"> Conditions for the request. </param>
        /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="roomId"/>, <paramref name="topicId"/> or <paramref name="options"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="roomId"/> or <paramref name="topicId"/> is empty. </exception>
        /// <exception cref="RequestFailedException"> Service returned a non-success status code. </exception>
        /// <returns> The updated topic. </returns>
        public virtual async Task<Response<WebPubSubChatTopic>> UpdateTopicAsync(
            string roomId,
            string topicId,
            UpdateTopicOptions options,
            MatchConditions matchConditions = default,
            CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(options, nameof(options));

            using RequestContent content = options.ToRequestContent();
            Response response = await UpdateTopicAsync(roomId, topicId, content, matchConditions, cancellationToken.ToRequestContext()).ConfigureAwait(false);
            return Response.FromValue((WebPubSubChatTopic)response, response);
        }

        internal WebPubSubChatServiceClient(HttpPipelinePolicy authenticationPolicy, Uri endpoint, string hub, WebPubSubChatServiceClientOptions options)
        {
            Argument.AssertNotNull(endpoint, nameof(endpoint));
            Argument.AssertNotNullOrEmpty(hub, nameof(hub));

            options ??= new WebPubSubChatServiceClientOptions();

            _endpoint = endpoint;
            _hub = hub;

            HttpPipelinePolicy[] perCallPolicies = options.ReverseProxyEndpoint == null
                ? Array.Empty<HttpPipelinePolicy>()
                : new HttpPipelinePolicy[] { new ReverseProxyPolicy(options.ReverseProxyEndpoint) };
            HttpPipelinePolicy[] perRetryPolicies = authenticationPolicy == null
                ? Array.Empty<HttpPipelinePolicy>()
                : new HttpPipelinePolicy[] { authenticationPolicy };
            Pipeline = HttpPipelineBuilder.Build(options, perCallPolicies, perRetryPolicies, new ResponseClassifier());
            _modelReaderWriterOptions = options.ToWireOptions();

            _apiVersion = options.Version;
            ClientDiagnostics = new ClientDiagnostics(options, true);
        }

        /// <summary> Initializes a new instance of WebPubSubChatServiceClient. </summary>
        /// <param name="endpoint"> Service endpoint. </param>
        /// <param name="hub"> Target hub name. </param>
        /// <param name="credential"> A credential used to authenticate to the service. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="endpoint"/>, <paramref name="hub"/> or <paramref name="credential"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="hub"/> is an empty string, and was expected to be non-empty. </exception>
        public WebPubSubChatServiceClient(Uri endpoint, string hub, TokenCredential credential)
            : this(endpoint, hub, credential, new WebPubSubChatServiceClientOptions())
        {
        }

        /// <summary> Initializes a new instance of WebPubSubChatServiceClient. </summary>
        /// <param name="endpoint"> Service endpoint. </param>
        /// <param name="hub"> Target hub name. </param>
        /// <param name="credential"> A credential used to authenticate to the service. </param>
        /// <param name="options"> The options for configuring the client. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="endpoint"/>, <paramref name="hub"/> or <paramref name="credential"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="hub"/> is an empty string, and was expected to be non-empty. </exception>
        public WebPubSubChatServiceClient(Uri endpoint, string hub, TokenCredential credential, WebPubSubChatServiceClientOptions options)
            : this(new BearerTokenAuthenticationPolicy(credential, AuthorizationScopes), endpoint, hub, options)
        {
            _tokenCredential = credential;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="WebPubSubChatServiceClient"/> using a connection string.
        /// </summary>
        /// <param name="connectionString">Connection string containing Endpoint and AccessKey.</param>
        /// <param name="hub">Target hub name, which should start with alphabetic characters and only contain alpha-numeric characters or underscore.</param>
        public WebPubSubChatServiceClient(string connectionString, string hub)
            : this(connectionString, hub, new WebPubSubChatServiceClientOptions())
        {
        }

        /// <summary>
        /// Initializes a new instance of <see cref="WebPubSubChatServiceClient"/> using a connection string.
        /// </summary>
        /// <param name="connectionString">Connection string containing Endpoint and AccessKey.</param>
        /// <param name="hub">Target hub name, which should start with alphabetic characters and only contain alpha-numeric characters or underscore.</param>
        /// <param name="options">The options for configuring the client.</param>
        public WebPubSubChatServiceClient(string connectionString, string hub, WebPubSubChatServiceClientOptions options)
            : this(ConnectionStringParser.Parse(connectionString), hub, options)
        {
        }

        /// <summary>
        /// Initializes a new instance of <see cref="WebPubSubChatServiceClient"/> using an endpoint and <see cref="AzureKeyCredential"/>.
        /// </summary>
        /// <param name="endpoint">Service endpoint.</param>
        /// <param name="hub">Target hub name.</param>
        /// <param name="credential">An <see cref="AzureKeyCredential"/> used to authenticate requests.</param>
        public WebPubSubChatServiceClient(Uri endpoint, string hub, AzureKeyCredential credential)
            : this(endpoint, hub, credential, new WebPubSubChatServiceClientOptions())
        {
        }

        /// <summary>
        /// Initializes a new instance of <see cref="WebPubSubChatServiceClient"/> using an endpoint and <see cref="AzureKeyCredential"/>.
        /// </summary>
        /// <param name="endpoint">Service endpoint.</param>
        /// <param name="hub">Target hub name.</param>
        /// <param name="credential">An <see cref="AzureKeyCredential"/> used to authenticate requests.</param>
        /// <param name="options">The options for configuring the client.</param>
        public WebPubSubChatServiceClient(Uri endpoint, string hub, AzureKeyCredential credential, WebPubSubChatServiceClientOptions options)
            : this(new WebPubSubAuthenticationPolicy(credential ?? throw new ArgumentNullException(nameof(credential))), endpoint, hub, options ?? new WebPubSubChatServiceClientOptions())
        {
            _keyCredential = credential;
        }

        private WebPubSubChatServiceClient((Uri Endpoint, AzureKeyCredential Credential) parsed, string hub, WebPubSubChatServiceClientOptions options)
            : this(parsed.Endpoint, hub, parsed.Credential, options)
        {
        }

        /// <summary> Initializes a new instance of WebPubSubChatServiceClient from a <see cref="WebPubSubChatServiceClientSettings"/>. </summary>
        /// <param name="settings"> The settings for WebPubSubChatServiceClient. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="settings"/> is null, or <see cref="WebPubSubChatServiceClientSettings.Hub"/> is null, or <see cref="WebPubSubChatServiceClientSettings.Endpoint"/> is null when <see cref="WebPubSubChatServiceClientSettings.ConnectionString"/> is not set. </exception>
        /// <exception cref="ArgumentException"> <see cref="WebPubSubChatServiceClientSettings.Hub"/> is an empty string, or none of the supported authentication configurations is provided: <see cref="WebPubSubChatServiceClientSettings.ConnectionString"/>, <see cref="WebPubSubChatServiceClientSettings.Endpoint"/> with a <see cref="TokenCredential"/> <see cref="System.ClientModel.Primitives.ClientSettings.CredentialProvider"/>, or <see cref="WebPubSubChatServiceClientSettings.Endpoint"/> with <c>Credential:Key</c>. </exception>
        [Experimental("SCME0002")]
        public WebPubSubChatServiceClient(WebPubSubChatServiceClientSettings settings)
            : this(ResolveSettings(settings))
        {
        }

        private WebPubSubChatServiceClient((HttpPipelinePolicy AuthenticationPolicy, Uri Endpoint, string Hub, WebPubSubChatServiceClientOptions Options, AzureKeyCredential KeyCredential, TokenCredential TokenCredential) resolved)
            : this(resolved.AuthenticationPolicy, resolved.Endpoint, resolved.Hub, resolved.Options)
        {
            _keyCredential = resolved.KeyCredential;
            _tokenCredential = resolved.TokenCredential;
        }

        [Experimental("SCME0002")]
        private static (HttpPipelinePolicy AuthenticationPolicy, Uri Endpoint, string Hub, WebPubSubChatServiceClientOptions Options, AzureKeyCredential KeyCredential, TokenCredential TokenCredential) ResolveSettings(WebPubSubChatServiceClientSettings settings)
        {
            Argument.AssertNotNull(settings, nameof(settings));
            Argument.AssertNotNullOrEmpty(settings.Hub, nameof(settings.Hub));

            if (!string.IsNullOrEmpty(settings.ConnectionString))
            {
                (Uri endpoint, AzureKeyCredential credential) = ConnectionStringParser.Parse(settings.ConnectionString);
                return (new WebPubSubAuthenticationPolicy(credential), endpoint, settings.Hub, settings.Options, credential, null);
            }

            if (settings.CredentialProvider is TokenCredential tokenCredential)
            {
                Argument.AssertNotNull(settings.Endpoint, nameof(settings.Endpoint));
                return (new BearerTokenAuthenticationPolicy(tokenCredential, AuthorizationScopes), settings.Endpoint, settings.Hub, settings.Options, null, tokenCredential);
            }

            string key = settings.Credential?.Key;
            if (!string.IsNullOrEmpty(key))
            {
                Argument.AssertNotNull(settings.Endpoint, nameof(settings.Endpoint));
                var credential = new AzureKeyCredential(key);
                return (new WebPubSubAuthenticationPolicy(credential), settings.Endpoint, settings.Hub, settings.Options, credential, null);
            }

            throw new ArgumentException("Configure ConnectionString, Endpoint with a TokenCredential CredentialProvider, or Endpoint with Credential:Key.", nameof(settings));
        }
    }
}
