// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.HorizonDB.Mocking
{
    [CodeGenSuppress("GetHorizonDBCapability")]
    public partial class MockableHorizonDBSubscriptionResource
    {
        // The generated singleton accessor omits the required location segment.
        /// <summary> Gets the HorizonDB capability catalog for a subscription in a specific region. </summary>
        /// <param name="location"> The Azure location of the capability catalog. </param>
        /// <returns> The regional capability resource. </returns>
        public virtual HorizonDBCapabilityResource GetHorizonDBCapability(AzureLocation location)
        {
            Argument.AssertNotNullOrEmpty(location.ToString(), nameof(location));
            return new HorizonDBCapabilityResource(Client, HorizonDBCapabilityResource.CreateResourceIdentifier(Id.SubscriptionId, location));
        }
    }
}
