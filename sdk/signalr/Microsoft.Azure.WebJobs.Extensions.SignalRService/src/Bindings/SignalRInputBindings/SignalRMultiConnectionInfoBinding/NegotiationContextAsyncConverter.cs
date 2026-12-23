// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Azure.SignalR;
using Microsoft.Azure.SignalR.Management;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.Azure.WebJobs.Extensions.SignalRService
{
    internal class NegotiationContextAsyncConverter : IAsyncConverter<SignalRNegotiationAttribute, NegotiationContext>
    {
        private readonly IServiceManagerStore _serviceManagerStore;

        public NegotiationContextAsyncConverter
            (IServiceManagerStore serviceManagerStore)
        {
            _serviceManagerStore = serviceManagerStore;
        }

        public async Task<NegotiationContext> ConvertAsync(
            SignalRNegotiationAttribute input, CancellationToken cancellationToken)
        {
            DateTimeOffset? authenticationExpiresOn;
            try
            {
                authenticationExpiresOn = input.ResolveAuthenticationExpiresOn();
            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException ||
                ex is InvalidOperationException || ex is SecurityTokenMalformedException)
            {
                return null;
            }

            var serviceHubContext = await _serviceManagerStore
                .GetOrAddByConnectionStringKey(input.ConnectionStringSetting)
                .GetAsync(input.HubName).ConfigureAwait(false) as ServiceHubContext;
            var endpoints = serviceHubContext.GetServiceEndpoints();
            var endpointConnectionInfo = await Task.WhenAll(endpoints.Select(async e =>
            {
                var subHubContext = serviceHubContext.WithEndpoints(new ServiceEndpoint[] { e });
                var azureSignalRClient = new AzureSignalRClient(subHubContext);
                var connectionInfo = await azureSignalRClient.GetClientConnectionInfoAsync(
                    input.UserId, input.IdToken, input.ClaimTypeList, httpContext: null,
                    input.EnableAuthenticationRefresh, input.TokenLifetimeSeconds,
                    authenticationExpiresOn, input.CloseOnAuthenticationExpiration,
                    cancellationToken).ConfigureAwait(false);
                return new EndpointConnectionInfo(e) { ConnectionInfo = connectionInfo };
            })).ConfigureAwait(false);
            return new NegotiationContext { Endpoints = endpointConnectionInfo };
        }
    }
}