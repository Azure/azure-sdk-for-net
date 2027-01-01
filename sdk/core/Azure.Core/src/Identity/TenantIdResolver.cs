// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Collections.Generic;
using System.Linq;
using Azure.Core;

namespace Azure.Identity
{
    internal class TenantIdResolver : TenantIdResolverBase
    {
        /// <summary>
        /// Resolves the tenantId based on the supplied configuration values.
        /// </summary>
        /// <param name="explicitTenantId">The tenantId passed to the ctor of the Credential.</param>
        /// <param name="context">The <see cref="TokenRequestContext"/>.</param>
        /// <param name="additionallyAllowedTenantIds">Additional tenants the credential is configured to acquire tokens for.</param>
        /// <returns>The tenantId to be used for authorization.</returns>
        public override string Resolve(string explicitTenantId, TokenRequestContext context, string[] additionallyAllowedTenantIds)
        {
            bool disableMultiTenantAuth = IdentityCompatSwitches.DisableTenantDiscovery;

            // "dstsv2" is the dSTS path prefix, not a tenant. Challenge-based tenant discovery can surface it as the
            // per-request tenant; passing it through would fail the allowed-tenants check below, and for MSAL credentials
            // it would build a "/dstsv2/dstsv2/oauth2/v2.0/token" URL. Treat it as absent so the configured tenant is used.
            // See https://github.com/Azure/azure-sdk-for-net/issues/65304.
            string contextTenantId = string.Equals(context.TenantId, "dstsv2", StringComparison.OrdinalIgnoreCase) ? null : context.TenantId;

            if (!string.Equals(contextTenantId, explicitTenantId, StringComparison.OrdinalIgnoreCase) && contextTenantId != null && explicitTenantId != null)
            {
                if (disableMultiTenantAuth || string.Equals(explicitTenantId, Constants.AdfsTenantId, StringComparison.OrdinalIgnoreCase))
                {
                    AzureIdentityEventSource.Singleton.TenantIdDiscoveredAndNotUsed(explicitTenantId, contextTenantId);
                }
                else
                {
                    AzureIdentityEventSource.Singleton.TenantIdDiscoveredAndUsed(explicitTenantId, contextTenantId);
                }
            }

            string resolvedTenantId = disableMultiTenantAuth switch
            {
                true => explicitTenantId,
                false when string.Equals(explicitTenantId, Constants.AdfsTenantId, StringComparison.OrdinalIgnoreCase) => explicitTenantId,
                _ => contextTenantId ?? explicitTenantId
            };

            if (explicitTenantId != null && !string.Equals(resolvedTenantId, explicitTenantId, StringComparison.OrdinalIgnoreCase) && additionallyAllowedTenantIds != AllTenants && Array.BinarySearch(additionallyAllowedTenantIds, resolvedTenantId, StringComparer.OrdinalIgnoreCase) < 0)
            {
                throw new AuthenticationFailedException($"The current credential is not configured to acquire tokens for tenant {resolvedTenantId}. To enable token acquisition for this tenant, see the guidance at https://aka.ms/azsdk/net/identity/multitenant/troubleshoot.");
            }

            return resolvedTenantId;
        }

        public override string[] ResolveAddionallyAllowedTenantIds(IList<string> additionallyAllowedTenants)
        {
            if (additionallyAllowedTenants == null || additionallyAllowedTenants.Count == 0)
            {
                return Array.Empty<string>();
            }

            if (additionallyAllowedTenants.Contains("*"))
            {
                return AllTenants;
            }

            return additionallyAllowedTenants.OrderBy(s => s).ToArray();
        }
    }
}
