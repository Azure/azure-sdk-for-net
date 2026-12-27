// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Resources;
using Azure.ResourceManager.TestFramework;
using NUnit.Framework;

namespace Azure.ResourceManager.NetworkSecurity.Tests
{
    public class NetworkSecurityManagementTestBase : ManagementRecordedTestBase<NetworkSecurityManagementTestEnvironment>
    {
        protected ArmClient Client { get; private set; }
        protected SubscriptionResource DefaultSubscription { get; private set; }

        protected NetworkSecurityManagementTestBase(bool isAsync, RecordedTestMode mode)
        : base(isAsync, mode)
        {
            SanitizeSignedOperationUrls();
        }

        protected NetworkSecurityManagementTestBase(bool isAsync)
            : base(isAsync)
        {
            SanitizeSignedOperationUrls();
        }

        // ARM signs async-operation URLs with c (certificate), s (signature) and h (hash) query parameters.
        private void SanitizeSignedOperationUrls()
        {
            foreach (string parameter in new[] { "c", "s", "h" })
            {
                SanitizedQueryParameters.Add(parameter);
                SanitizedQueryParametersInHeaders.Add(("Azure-AsyncOperation", parameter));
                SanitizedQueryParametersInHeaders.Add(("Location", parameter));
            }
        }

        [SetUp]
        public async Task CreateCommonClient()
        {
            Client = GetArmClient();
            DefaultSubscription = await Client.GetDefaultSubscriptionAsync().ConfigureAwait(false);
        }

        protected async Task<ResourceGroupResource> CreateResourceGroup(SubscriptionResource subscription, string rgNamePrefix, AzureLocation location)
        {
            string rgName = Recording.GenerateAssetName(rgNamePrefix);
            ResourceGroupData input = new ResourceGroupData(location);
            var lro = await subscription.GetResourceGroups().CreateOrUpdateAsync(WaitUntil.Completed, rgName, input);
            return lro.Value;
        }
    }
}
