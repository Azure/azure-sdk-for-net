// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using Microsoft.Azure.WebJobs.Description;

namespace Microsoft.Azure.WebJobs.Extensions.SignalRService
{
    /// <summary>
    /// The base class of input binding attributes used for SignalR client negotiation.
    /// </summary>
    [AttributeUsage(AttributeTargets.ReturnValue | AttributeTargets.Parameter)]
    [Binding]
    public abstract class NegotiationBaseAttribute : Attribute
    {
        /// <summary>
        /// Gets or sets the app setting name that contains the SignalR connection.
        /// </summary>
        public string ConnectionStringSetting { get; set; } = Constants.AzureSignalRConnectionStringName;

        /// <summary>
        /// Gets or sets the name of the hub to which the SignalR client is going to connect.
        /// </summary>
        [AutoResolve]
        public string HubName { get; set; }

        /// <summary>
        /// Gets or sets the user id assigned to the SignalR client.
        /// </summary>
        [AutoResolve]
        public string UserId { get; set; }

        /// <summary>
        /// Gets or sets the JWT token whose claims will be added to the user claims.
        /// </summary>
        [AutoResolve]
        public string IdToken { get; set; }

        /// <summary>
        /// Gets or sets the claim type list used to filter the claims in the <see cref="IdToken"/>.
        /// </summary>
        public string[] ClaimTypeList { get; set; }

        /// <summary>
        /// Gets or sets whether negotiated connections support authentication refresh.
        /// </summary>
        public bool EnableAuthenticationRefresh { get; set; }

        /// <summary>
        /// Gets or sets the maximum service access-token lifetime in seconds. Values less than one use the one-hour default.
        /// </summary>
        public int TokenLifetimeSeconds { get; set; }

        /// <summary>
        /// Gets or sets whether negotiated connections close when application authentication expires.
        /// </summary>
        public bool CloseOnAuthenticationExpiration { get; set; }

        /// <summary>
        /// Gets or sets the claim type in <see cref="IdToken"/> that contains the application authentication
        /// deadline in Unix seconds. The deadline cannot extend beyond the token's <c>exp</c> claim.
        /// </summary>
        public string AuthenticationExpiresOnClaimType { get; set; }

        internal DateTimeOffset? ResolveAuthenticationExpiresOn()
        {
            var claimType = AuthenticationExpiresOnClaimType;
            if (claimType is null && EnableAuthenticationRefresh)
            {
                claimType = "exp";
            }
            if (claimType is null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(IdToken))
            {
                throw new InvalidOperationException($"{nameof(IdToken)} is required when {nameof(AuthenticationExpiresOnClaimType)} is set.");
            }

            var token = new JwtSecurityTokenHandler().ReadJwtToken(IdToken);
            if (!TryGetExpiration(token, "exp", out var tokenExpiration) ||
                !TryGetExpiration(token, claimType, out var requestedExpiration))
            {
                throw new FormatException($"{nameof(AuthenticationExpiresOnClaimType)} must identify one future Unix timestamp claim in {nameof(IdToken)}.");
            }

            return DateTimeOffset.FromUnixTimeSeconds(Math.Min(tokenExpiration, requestedExpiration));
        }

        private static bool TryGetExpiration(JwtSecurityToken token, string claimType, out long seconds)
        {
            seconds = default;
            var claims = token.Claims.Where(claim => claim.Type == claimType).Take(2).ToArray();
            return claims.Length == 1 &&
                long.TryParse(claims[0].Value, NumberStyles.None, CultureInfo.InvariantCulture, out seconds) &&
                seconds > DateTimeOffset.UtcNow.ToUnixTimeSeconds() &&
                seconds <= DateTimeOffset.MaxValue.ToUnixTimeSeconds();
        }
    }
}