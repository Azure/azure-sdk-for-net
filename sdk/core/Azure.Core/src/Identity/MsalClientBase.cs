// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Microsoft.Identity.Client;
using Microsoft.Identity.Client.Extensibility;

namespace Azure.Identity
{
    [UnsupportedOSPlatform("browser")]
    internal abstract class MsalClientBase<TClient>
        where TClient : IClientApplicationBase
    {
        private readonly AsyncLockWithValue<(TClient Client, TokenCache Cache)> _clientAsyncLock;
        private readonly AsyncLockWithValue<(TClient Client, TokenCache Cache)> _clientWithCaeAsyncLock;
        private readonly bool _logAccountDetails;
        private readonly TokenCachePersistenceOptions _tokenCachePersistenceOptions;
#pragma warning disable AZID0003 // TokenRequestCallback is experimental
        private readonly Action<TokenRequestCallbackContext> _onBeforeTokenRequestCallback;
#pragma warning restore AZID0003
        protected internal bool IsSupportLoggingEnabled { get; }
        protected internal bool DisableInstanceDiscovery { get; }
        protected internal IReadOnlyDictionary<string, (string Value, bool IncludeInCacheKey)> AdditionalQueryParameters { get; }
        protected string[] cp1Capabilities = new[] { "CP1" };
        protected internal CredentialPipeline Pipeline { get; }
        internal string TenantId { get; }
        internal string ClientId { get; }
        internal Uri AuthorityHost { get; }

        /// <summary>
        /// For mocking purposes only.
        /// </summary>
        protected MsalClientBase()
        {
        }

        protected MsalClientBase(CredentialPipeline pipeline, string tenantId, string clientId, TokenCredentialOptions options)
        {
            // This validation is performed as a backstop. Validation in TokenCredentialOptions.AuthorityHost prevents users from explicitly
            // setting AuthorityHost to a non TLS endpoint. However, the AuthorityHost can also be set by the AZURE_AUTHORITY_HOST environment
            // variable rather than in code. In this case we need to validate the endpoint before we use it. However, we can't validate in
            // CredentialPipeline as this is also used by the ManagedIdentityCredential which allows non TLS endpoints. For this reason
            // we validate here as all other credentials will create an MSAL client.
            Validations.ValidateAuthorityHost(options?.AuthorityHost);
            AuthorityHost = options?.AuthorityHost ?? AzureAuthorityHosts.GetDefault();
            _logAccountDetails = options?.Diagnostics?.IsAccountIdentifierLoggingEnabled ?? false;
            DisableInstanceDiscovery = options is ISupportsDisableInstanceDiscovery supportsDisableInstanceDiscovery && supportsDisableInstanceDiscovery.DisableInstanceDiscovery;
            ISupportsTokenCachePersistenceOptions cacheOptions = options as ISupportsTokenCachePersistenceOptions;
            _tokenCachePersistenceOptions = cacheOptions?.TokenCachePersistenceOptions;
            IsSupportLoggingEnabled = options?.IsUnsafeSupportLoggingEnabled ?? false;
#pragma warning disable AZID0001 // AdditionalQueryParameters is experimental
            AdditionalQueryParameters = options?.AdditionalQueryParameters is { Count: > 0 }
                ? new ReadOnlyDictionary<string, (string Value, bool IncludeInCacheKey)>(new Dictionary<string, (string Value, bool IncludeInCacheKey)>(options.AdditionalQueryParameters))
                : null;
#pragma warning restore AZID0001
#pragma warning disable AZID0003 // TokenRequestCallback is experimental
            _onBeforeTokenRequestCallback = (options as ISupportsTokenRequestCallback)?.TokenRequestCallback;
#pragma warning restore AZID0003
            Pipeline = pipeline;
            TenantId = tenantId;
            ClientId = clientId;
            _clientAsyncLock = new AsyncLockWithValue<(TClient Client, TokenCache Cache)>();
            _clientWithCaeAsyncLock = new AsyncLockWithValue<(TClient Client, TokenCache Cache)>();
        }

        /// <summary>
        /// "dstsv2" is the dSTS path prefix, not a tenant. It can reach Azure.Identity as a
        /// per-request tenant (for example from challenge-based tenant discovery that takes
        /// the first path segment of the challenge authorization URI). Passing it to MSAL as
        /// a tenant makes MSAL build a "/dstsv2/dstsv2/oauth2/v2.0/token" URL which returns
        /// 404. Normalize it to the dSTS tenant embedded in <see cref="AuthorityHost"/>,
        /// if any, or to the credential's configured tenant. Returns null when neither is
        /// available, in which case the caller should skip WithTenantId so the app-level
        /// authority is used.
        /// See https://github.com/Azure/azure-sdk-for-net/issues/65304.
        /// </summary>
        internal string NormalizeTenantId(string tenantId)
        {
            if (!string.Equals(tenantId, "dstsv2", StringComparison.OrdinalIgnoreCase))
            {
                return tenantId;
            }

            if (AuthorityHost == null)
            {
                return tenantId;
            }

            string[] segments = AuthorityHost.AbsolutePath.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length >= 1 && string.Equals(segments[0], "dstsv2", StringComparison.OrdinalIgnoreCase))
            {
                if (segments.Length >= 2)
                {
                    return segments[1];
                }
                return string.Equals(TenantId, "dstsv2", StringComparison.OrdinalIgnoreCase) ? null : TenantId;
            }

            return tenantId;
        }

        protected abstract ValueTask<TClient> CreateClientAsync(bool enableCae, bool async, CancellationToken cancellationToken);

        protected async ValueTask<TClient> GetClientAsync(bool enableCae, bool async, CancellationToken cancellationToken)
        {
            using var asyncLock = enableCae ?
                await _clientWithCaeAsyncLock.GetLockOrValueAsync(async, cancellationToken).ConfigureAwait(false) :
                await _clientAsyncLock.GetLockOrValueAsync(async, cancellationToken).ConfigureAwait(false);

            if (asyncLock.HasValue)
            {
                return asyncLock.Value.Client;
            }

            var client = await CreateClientAsync(enableCae, async, cancellationToken).ConfigureAwait(false);

            TokenCache tokenCache = null;
            if (_tokenCachePersistenceOptions != null)
            {
                tokenCache = new TokenCache(_tokenCachePersistenceOptions, enableCae);
                await tokenCache.RegisterCache(async, client.UserTokenCache, cancellationToken).ConfigureAwait(false);

                if (client is IConfidentialClientApplication cca)
                {
                    await tokenCache.RegisterCache(async, cca.AppTokenCache, cancellationToken).ConfigureAwait(false);
                }
            }

            asyncLock.SetValue((Client: client, Cache: tokenCache));
            return client;
        }

        protected void LogMsal(LogLevel level, string message, bool isPii)
        {
            if (!isPii || IsSupportLoggingEnabled)
            {
                AzureIdentityEventSource.Singleton.LogMsal(level, message);
            }
        }

        protected void LogAccountDetails(AuthenticationResult result)
        {
            if (_logAccountDetails)
            {
                var accountDetails = TokenHelper.ParseAccountInfoFromToken(result.AccessToken);
                AzureIdentityEventSource.Singleton.AuthenticatedAccountDetails(accountDetails.ClientId, accountDetails.TenantId ?? result.TenantId, accountDetails.Upn ?? result.Account?.Username, accountDetails.ObjectId ?? result.UniqueId);
            }
        }

        protected void ApplyTokenRequestCallback<T>(AbstractAcquireTokenParameterBuilder<T> builder)
            where T : AbstractAcquireTokenParameterBuilder<T>
        {
            if (_onBeforeTokenRequestCallback != null)
            {
                var callback = _onBeforeTokenRequestCallback;
#pragma warning disable AZID0003 // TokenRequestCallback is experimental
                builder.OnBeforeTokenRequest(data =>
                {
                    callback(new TokenRequestCallbackContext(data));
                    return Task.CompletedTask;
                });
#pragma warning restore AZID0003
            }
        }

        internal async ValueTask<TokenCache> GetTokenCache(bool enableCae)
        {
            using var asyncLock = enableCae ?
                await _clientWithCaeAsyncLock.GetLockOrValueAsync(true, default).ConfigureAwait(false) :
                await _clientAsyncLock.GetLockOrValueAsync(true, default).ConfigureAwait(false);

            return asyncLock.HasValue ? asyncLock.Value.Cache : null;
        }
    }
}
