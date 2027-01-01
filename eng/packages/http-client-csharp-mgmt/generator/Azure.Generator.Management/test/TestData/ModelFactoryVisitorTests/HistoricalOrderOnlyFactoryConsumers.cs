// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using Azure;
using Azure.Core;
using Samples.Models;

namespace Samples
{
    public static class HistoricalOrderOnlyFactoryConsumers
    {
        public static object[] Gateway()
        {
            return
            [
                // Natural current order: flattened leaves, then top-level ETag.
                SamplesModelFactory.ApiGatewayConfigConnectionData(
                    GatewayId("current"), "current-gateway", new ResourceType("Microsoft.ApiManagement/gateways/configConnections"), null,
                    "current-state", SourceId("current"), "current-default.example", new[] { "current-one.example", "current-two.example" },
                    new ETag("current-etag")),
                // GA order: ETag, then flattened leaves. These are real source calls,
                // not reflection arguments or a manually added compatibility MethodProvider.
                SamplesModelFactory.ApiGatewayConfigConnectionData(
                    GatewayId("historical"), "historical-gateway", new ResourceType("Microsoft.ApiManagement/gateways/configConnections"), null,
                    new ETag("historical-etag"), "historical-state", SourceId("historical"), "historical-default.example",
                    new[] { "historical-one.example", "historical-two.example" }),
                SamplesModelFactory.ApiGatewayConfigConnectionData(),
                SamplesModelFactory.ApiGatewayConfigConnectionData(eTag: new ETag("named-etag")),
                SamplesModelFactory.ApiGatewayConfigConnectionData(
                    null, null, default, null, new ETag("historical-etag-only"), null, null, null, null),
                SamplesModelFactory.ApiGatewayConfigConnectionData(
                    null, null, default, null, (string)null, null, null, (IEnumerable<string>)null, (ETag?)null),
                SamplesModelFactory.ApiGatewayConfigConnectionData(
                    null, null, default, null, (ETag?)null, null, null, null, (IEnumerable<string>)null)
            ];
        }

        public static object[] Portal(bool enableBasicAuth, bool require)
        {
            var currentTerms = new PortalConfigTermsOfServiceProperties { Text = "current-terms", RequireConsent = true };
            var historicalTerms = new PortalConfigTermsOfServiceProperties { Text = "historical-terms", RequireConsent = false };
            var currentDelegation = new PortalConfigDelegationProperties
            {
                DelegateRegistration = true,
                DelegateSubscription = false,
                DelegationUri = new Uri("https://current-delegation.example/"),
                ValidationKey = "current-key"
            };
            var historicalDelegation = new PortalConfigDelegationProperties
            {
                DelegateRegistration = false,
                DelegateSubscription = true,
                DelegationUri = new Uri("https://historical-delegation.example/"),
                ValidationKey = "historical-key"
            };
            var currentCsp = new PortalConfigCspProperties();
            currentCsp.ReportUri.Add(new Uri("https://current-report.example/"));
            currentCsp.AllowedSources.Add("current-csp.example");
            var historicalCsp = new PortalConfigCspProperties();
            historicalCsp.ReportUri.Add(new Uri("https://historical-report.example/"));
            historicalCsp.AllowedSources.Add("historical-csp.example");
            return
            [
                // Direct leaves precede the three nested safe projections in the primary.
                SamplesModelFactory.PortalConfigContractData(
                    PortalId("current"), "current-portal", new ResourceType("Microsoft.ApiManagement/service/portalconfigs"), null,
                    enableBasicAuth, currentDelegation, currentCsp, require, currentTerms, new[] { "https://current-origin.example/" }),
                // Historical order interleaves nested leaves in their original wire positions.
                SamplesModelFactory.PortalConfigContractData(
                    PortalId("historical"), "historical-portal", new ResourceType("Microsoft.ApiManagement/service/portalconfigs"), null,
                    enableBasicAuth, require, historicalTerms, historicalDelegation, new[] { "https://historical-origin.example/" }, historicalCsp),
                SamplesModelFactory.PortalConfigContractData(),
                SamplesModelFactory.PortalConfigContractData(require: require, enableBasicAuth: enableBasicAuth),
                SamplesModelFactory.PortalConfigContractData(
                    null, null, default, null, (bool?)null, (PortalConfigDelegationProperties)null, (PortalConfigCspProperties)null,
                    (bool?)null, (PortalConfigTermsOfServiceProperties)null, (IEnumerable<string>)null),
                SamplesModelFactory.PortalConfigContractData(
                    null, null, default, null, (bool?)null, (bool?)null, (PortalConfigTermsOfServiceProperties)null,
                    (PortalConfigDelegationProperties)null, (IEnumerable<string>)null, (PortalConfigCspProperties)null)
            ];
        }

        private static ResourceIdentifier GatewayId(string prefix)
            => new ResourceIdentifier("/subscriptions/sub/resourceGroups/rg/providers/Microsoft.ApiManagement/gateways/gateway/configConnections/" + prefix);

        private static ResourceIdentifier PortalId(string prefix)
            => new ResourceIdentifier("/subscriptions/sub/resourceGroups/rg/providers/Microsoft.ApiManagement/service/service/portalconfigs/" + prefix);

        private static ResourceIdentifier SourceId(string prefix)
            => new ResourceIdentifier("/subscriptions/sub/resourceGroups/rg/providers/Microsoft.ApiManagement/service/service/workspaces/" + prefix + "-source");
    }
}