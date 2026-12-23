// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.WebJobs.Host.Bindings;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.Azure.WebJobs.Extensions.SignalRService
{
    internal class SignalRConnectionInputBinding : BindingBase<SignalRConnectionInfoAttribute>
    {
        private const string HttpRequestName = "$request";
        private readonly ISecurityTokenValidator _securityTokenValidator;
        private readonly ISignalRConnectionInfoConfigurer _signalRConnectionInfoConfigurer;
        private readonly IServiceManagerStore _managerStore;
        private readonly Type _userType;

        public SignalRConnectionInputBinding(
            BindingProviderContext context,
            IConfiguration configuration,
            INameResolver nameResolver,
            ISecurityTokenValidator securityTokenValidator,
            ISignalRConnectionInfoConfigurer signalRConnectionInfoConfigurer) : base(context, configuration, nameResolver)
        {
            _securityTokenValidator = securityTokenValidator;
            _signalRConnectionInfoConfigurer = signalRConnectionInfoConfigurer;
            _managerStore = StaticServiceHubContextStore.ServiceManagerStore;
            _userType = context.Parameter.ParameterType;
        }

        protected override async Task<IValueProvider> BuildAsync(SignalRConnectionInfoAttribute attrResolved,
            IReadOnlyDictionary<string, object> bindingData)
        {
            var hasRequest = bindingData.TryGetValue(HttpRequestName, out var requestObj);
            var request = requestObj as HttpRequest;
            var httpContext = request?.HttpContext;
            SecurityTokenResult tokenResult = null;
            if (hasRequest && _securityTokenValidator != null)
            {
                tokenResult = _securityTokenValidator.ValidateToken(request);
                if (tokenResult.Status != SecurityTokenStatus.Valid)
                {
                    return new SignalRConnectionInfoValueProvider(null, _userType, "");
                }
            }

            DateTimeOffset? authenticationExpiresOn;
            try
            {
                authenticationExpiresOn = attrResolved.ResolveAuthenticationExpiresOn();
            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException ||
                ex is InvalidOperationException || ex is SecurityTokenMalformedException)
            {
                return new SignalRConnectionInfoValueProvider(null, _userType, "");
            }

            var azureSignalRClient = await Utils.GetAzureSignalRClientAsync(attrResolved.ConnectionStringSetting, attrResolved.HubName, _managerStore).ConfigureAwait(false);

            if (tokenResult != null)
            {
                var signalRConnectionDetail = new SignalRConnectionDetail
                {
                    UserId = attrResolved.UserId,
                    Claims = azureSignalRClient.GetCustomClaims(attrResolved.IdToken, attrResolved.ClaimTypeList),
                };
                _signalRConnectionInfoConfigurer?.Configure(tokenResult, request, signalRConnectionDetail);

                var customizedInfo = await azureSignalRClient.GetClientConnectionInfoAsync(signalRConnectionDetail.UserId,
                    signalRConnectionDetail.Claims, httpContext, attrResolved.EnableAuthenticationRefresh,
                    attrResolved.TokenLifetimeSeconds, authenticationExpiresOn,
                    attrResolved.CloseOnAuthenticationExpiration).ConfigureAwait(false);
                return new SignalRConnectionInfoValueProvider(customizedInfo, _userType, "");
            }

            var info = await azureSignalRClient.GetClientConnectionInfoAsync(attrResolved.UserId, attrResolved.IdToken,
                attrResolved.ClaimTypeList, httpContext, attrResolved.EnableAuthenticationRefresh,
                attrResolved.TokenLifetimeSeconds, authenticationExpiresOn,
                attrResolved.CloseOnAuthenticationExpiration).ConfigureAwait(false);
            return new SignalRConnectionInfoValueProvider(info, _userType, "");
        }
    }
}