// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Core;
using Azure.ResourceManager.HorizonDB.Mocking;
using Azure.ResourceManager.Resources;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.HorizonDB
{
    [CodeGenSuppress("GetHorizonDBCapability", typeof(SubscriptionResource))]
    public static partial class HorizonDBExtensions
    {
        // The generated extension cannot construct the regional singleton identifier without a location.
        /// <summary> Gets the HorizonDB capability catalog for a subscription in a specific region. </summary>
        /// <param name="subscriptionResource"> The subscription containing the capability catalog. </param>
        /// <param name="location"> The Azure location of the capability catalog. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="subscriptionResource"/> is null. </exception>
        /// <returns> The regional capability resource. </returns>
        /// <remarks> To mock this method, mock <see cref="MockableHorizonDBSubscriptionResource.GetHorizonDBCapability(AzureLocation)"/>. </remarks>
        [ForwardsClientCalls]
        public static HorizonDBCapabilityResource GetHorizonDBCapability(this SubscriptionResource subscriptionResource, AzureLocation location)
        {
            Argument.AssertNotNull(subscriptionResource, nameof(subscriptionResource));
            return GetMockableHorizonDBSubscriptionResource(subscriptionResource).GetHorizonDBCapability(location);
        }
    }
}
