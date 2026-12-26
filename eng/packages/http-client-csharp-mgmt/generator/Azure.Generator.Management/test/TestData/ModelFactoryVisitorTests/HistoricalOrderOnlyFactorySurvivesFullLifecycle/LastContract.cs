// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using Azure;
using Azure.Core;
using Azure.ResourceManager.Models;

[assembly: System.Reflection.AssemblyInformationalVersion("1.3.1")]

// Handwritten, reduced GA contract. There is deliberately no current-order factory here.
namespace Samples.Models
{
    public partial class ApiGatewayConfigConnectionData : ResourceData
    {
        public ETag? ETag { get; }
        public string ProvisioningState { get; }
        public ResourceIdentifier SourceId { get; set; }
        public string DefaultHostname { get; }
        public IList<string> Hostnames { get; }
    }

    public partial class PortalConfigContractData : ResourceData
    {
        public bool? EnableBasicAuth { get; set; }
        public PortalConfigDelegationProperties Delegation { get; set; }
        public PortalConfigCspProperties Csp { get; set; }
        public bool? Require { get; set; }
        public PortalConfigTermsOfServiceProperties SignupTermsOfService { get; set; }
        public IList<string> CorsAllowedOrigins { get; }
    }

    public partial class PortalConfigTermsOfServiceProperties
    {
        public string Text { get; set; }
        public bool? RequireConsent { get; set; }
    }

    public partial class PortalConfigDelegationProperties
    {
        public bool? DelegateRegistration { get; set; }
        public bool? DelegateSubscription { get; set; }
        public Uri DelegationUri { get; set; }
        public string ValidationKey { get; set; }
    }

    public partial class PortalConfigCspProperties
    {
        public IList<Uri> ReportUri { get; }
        public IList<string> AllowedSources { get; }
    }
}

namespace Samples
{
    public static partial class SamplesModelFactory
    {
        public static Models.ApiGatewayConfigConnectionData ApiGatewayConfigConnectionData(
            ResourceIdentifier id = default,
            string name = default,
            ResourceType resourceType = default,
            SystemData systemData = default,
            ETag? etag = default,
            string provisioningState = default,
            ResourceIdentifier sourceId = default,
            string defaultHostname = default,
            IEnumerable<string> hostnames = default) => default;

        public static Models.PortalConfigContractData PortalConfigContractData(
            ResourceIdentifier id = default,
            string name = default,
            ResourceType resourceType = default,
            SystemData systemData = default,
            bool? enableBasicAuth = default,
            bool? require = default,
            Models.PortalConfigTermsOfServiceProperties signupTermsOfService = default,
            Models.PortalConfigDelegationProperties delegation = default,
            IEnumerable<string> corsAllowedOrigins = default,
            Models.PortalConfigCspProperties csp = default) => default;
    }
}