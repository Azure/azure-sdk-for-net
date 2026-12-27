// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.ResourceManager.Resources;
using Azure.ResourceManager.TestFramework;

namespace Azure.ResourceManager.WorkloadOrchestration.Tests
{
    public class WorkloadOrchestrationTestBase : ManagementRecordedTestBase<WorkloadOrchestrationTestEnvironment>
    {
        private const string DefaultSubscriptionId = "973d15c6-6c57-447e-b9c6-6d79b5b784ab";

        public WorkloadOrchestrationTestBase(bool isAsync) : base(isAsync)
        {
        }

        // Pass the recorded subscription ID explicitly because existing session recordings do not record a SUBSCRIPTION_ID variable.
        protected ArmClient GetArmClient()
        {
            return base.GetArmClient(subscriptionId: DefaultSubscriptionId);
        }

        protected ResourceGroupResource GetResourceGroup()
        {
            var rgName = "audapurerg";
            var resourceGroupId = ResourceGroupResource.CreateResourceIdentifier(DefaultSubscriptionId, rgName);
            return GetArmClient().GetResourceGroupResource(resourceGroupId);
        }
    }
}
