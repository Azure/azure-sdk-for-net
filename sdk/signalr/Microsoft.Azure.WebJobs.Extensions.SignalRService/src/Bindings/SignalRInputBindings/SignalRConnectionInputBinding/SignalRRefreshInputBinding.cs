// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.SignalR.Management;
using Microsoft.Azure.WebJobs.Host.Bindings;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;

namespace Microsoft.Azure.WebJobs.Extensions.SignalRService
{
    internal class SignalRRefreshInputBinding : BindingBase<SignalRRefreshAttribute>
    {
        private const string HttpRequestName = "$request";
        private const string ConnectionTokenHeaderName = "X-SignalR-Connection-Token";
        private readonly IServiceManagerStore _managerStore;
        private readonly Type _userType;
        private bool ReturnsRefreshResult => _userType == typeof(SignalRRefreshResult) ||
            _userType == typeof(JObject) || _userType == typeof(string) || _userType == typeof(object);

        public SignalRRefreshInputBinding(
            BindingProviderContext context,
            IConfiguration configuration,
            INameResolver nameResolver) : base(context, configuration, nameResolver)
        {
            _managerStore = StaticServiceHubContextStore.ServiceManagerStore;
            _userType = context.Parameter.ParameterType;
        }

        protected override async Task<IValueProvider> BuildAsync(SignalRRefreshAttribute attrResolved,
            IReadOnlyDictionary<string, object> bindingData)
        {
            if (!bindingData.TryGetValue(HttpRequestName, out var requestObj) || requestObj is not HttpRequest request)
            {
                throw new InvalidOperationException("[SignalRRefresh] requires an HTTP-triggered function.");
            }

            var connectionToken = attrResolved.ConnectionToken;
            if (connectionToken is null && request.Headers.TryGetValue(ConnectionTokenHeaderName, out var headerToken))
            {
                connectionToken = headerToken.ToString();
            }

            if (string.IsNullOrWhiteSpace(connectionToken))
            {
                return CreateValueProvider(SignalRRefreshStatus.MissingConnectionToken);
            }

            DateTimeOffset? authenticationExpiresOn;
            IList<Claim> claims;
            try
            {
                authenticationExpiresOn = attrResolved.ResolveAuthenticationExpiresOn();
                claims = AzureSignalRClient.GetCustomClaims(attrResolved.IdToken, attrResolved.ClaimTypeList);
            }
            catch (Exception ex) when (ReturnsRefreshResult &&
                (ex is ArgumentException || ex is FormatException || ex is InvalidOperationException || ex is SecurityTokenMalformedException))
            {
                return CreateValueProvider(SignalRRefreshStatus.Unauthorized);
            }

            var azureSignalRClient = await Utils.GetAzureSignalRClientAsync(attrResolved.ConnectionStringSetting, attrResolved.HubName, _managerStore).ConfigureAwait(false);

            try
            {
                var info = await azureSignalRClient.RefreshConnectionInfoAsync(
                    connectionToken, attrResolved.UserId, authenticationExpiresOn, claims, attrResolved.TokenLifetimeSeconds).ConfigureAwait(false);
                return CreateValueProvider(SignalRRefreshStatus.Succeeded, info);
            }
            catch (AzureSignalRConnectionUserMismatchException) when (ReturnsRefreshResult)
            {
                return CreateValueProvider(SignalRRefreshStatus.Forbidden);
            }
            catch (AzureSignalRConnectionNotFoundException) when (ReturnsRefreshResult)
            {
                return CreateValueProvider(SignalRRefreshStatus.ConnectionNotFound);
            }
        }

        private IValueProvider CreateValueProvider(SignalRRefreshStatus status, SignalRConnectionInfo info = null) =>
            ReturnsRefreshResult
                ? new SignalRConnectionInfoValueProvider(new SignalRRefreshResult(status, info), _userType, "")
                : new SignalRConnectionInfoValueProvider(info, _userType, "");
    }
}
