// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core.TestFramework;

namespace Azure.ResourceManager.NetworkSecurity.Tests
{
    public class NetworkSecurityManagementTestEnvironment : TestEnvironment
    {
        /// <summary>An existing AKS cluster that no Agent Fabric is associated with yet.</summary>
        public string AksClusterResourceId => GetRecordedVariable("AKS_CLUSTER_RESOURCE_ID");

        /// <summary>The custom-subdomain endpoint of an Azure Content Safety account.</summary>
        public string ContentSafetyEndpoint => GetRecordedVariable("CONTENT_SAFETY_ENDPOINT");

        /// <summary>
        /// The Content Safety account key. It is never recorded: recordings replace it with "Sanitized",
        /// so playback sends the same placeholder.
        /// </summary>
        public string ContentSafetyApiKey => Mode == RecordedTestMode.Playback
            ? "Sanitized"
            : GetVariable("CONTENT_SAFETY_API_KEY");
    }
}
