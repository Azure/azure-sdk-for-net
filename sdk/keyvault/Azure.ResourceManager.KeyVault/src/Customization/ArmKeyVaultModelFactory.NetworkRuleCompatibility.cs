// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using System.Linq;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.KeyVault.Models
{
    [CodeGenSuppress("ManagedHsmNetworkRuleSet", typeof(ManagedHsmNetworkRuleBypassOption?), typeof(ManagedHsmNetworkRuleAction?), typeof(ManagedHsmPublicNetworkIPAddressType?), typeof(IEnumerable<ManagedHsmIPRule>), typeof(IEnumerable<ManagedHsmServiceTagRule>), typeof(IEnumerable<ManagedHsmVirtualNetworkRule>))]
    public static partial class ArmKeyVaultModelFactory
    {
        /// <summary> A set of rules governing the network accessibility of a managed hsm pool. </summary>
        /// <param name="bypass"> Traffic that can bypass network rules. </param>
        /// <param name="defaultAction"> The default action when no network rule matches. </param>
        /// <param name="ipRules"> The list of IP address rules. </param>
        /// <param name="serviceTags"> The list of service tags. </param>
        /// <param name="virtualNetworkRules"> The list of virtual network rules. </param>
        /// <param name="publicNetworkIPAddressType"> The public network IP address type for the managed HSM pool. </param>
        /// <returns> A new <see cref="Models.ManagedHsmNetworkRuleSet"/> instance for mocking. </returns>
        public static ManagedHsmNetworkRuleSet ManagedHsmNetworkRuleSet(ManagedHsmNetworkRuleBypassOption? bypass = default, ManagedHsmNetworkRuleAction? defaultAction = default, IEnumerable<ManagedHsmIPRule> ipRules = default, IEnumerable<ManagedHsmServiceTagRule> serviceTags = default, IEnumerable<ManagedHsmVirtualNetworkRule> virtualNetworkRules = default, ManagedHsmPublicNetworkIPAddressType? publicNetworkIPAddressType = default)
        {
            return new ManagedHsmNetworkRuleSet(
                bypass,
                defaultAction,
                publicNetworkIPAddressType,
                (ipRules ?? new ChangeTrackingList<ManagedHsmIPRule>()).ToList(),
                (serviceTags ?? new ChangeTrackingList<ManagedHsmServiceTagRule>()).ToList(),
                (virtualNetworkRules ?? new ChangeTrackingList<ManagedHsmVirtualNetworkRule>()).ToList(),
                default);
        }
    }
}
