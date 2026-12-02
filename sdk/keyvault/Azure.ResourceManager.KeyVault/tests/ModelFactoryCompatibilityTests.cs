// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using Azure.Core;
using Azure.ResourceManager.KeyVault.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.KeyVault.Tests
{
    public class ModelFactoryCompatibilityTests
    {
        [TestCase(false)]
        [TestCase(true)]
        public void ManagedHsmNetworkRuleSetPreservesPartialPositionalArguments(bool includeServiceTags)
        {
            var ipRules = new[] { new ManagedHsmIPRule("192.0.2.10") };
            var serviceTags = new[] { new ManagedHsmServiceTagRule("AzureCloud") };

            ManagedHsmNetworkRuleSet rules = includeServiceTags
                ? ArmKeyVaultModelFactory.ManagedHsmNetworkRuleSet(null, null, ipRules, serviceTags)
                : ArmKeyVaultModelFactory.ManagedHsmNetworkRuleSet(null, null, ipRules);

            CollectionAssert.AreEqual(ipRules, rules.IPRules);
            CollectionAssert.AreEqual(includeServiceTags ? serviceTags : Array.Empty<ManagedHsmServiceTagRule>(), rules.ServiceTags);
            Assert.IsEmpty(rules.VirtualNetworkRules);
            Assert.IsNull(rules.PublicNetworkIPAddressType);
        }

        [Test]
        public void ManagedHsmNetworkRuleSetSupportsAppendedIPAddressType()
        {
            ManagedHsmNetworkRuleSet rules = ArmKeyVaultModelFactory.ManagedHsmNetworkRuleSet(
                publicNetworkIPAddressType: ManagedHsmPublicNetworkIPAddressType.DualStack);

            Assert.AreEqual(ManagedHsmPublicNetworkIPAddressType.DualStack, rules.PublicNetworkIPAddressType);
            Assert.IsEmpty(rules.IPRules);
            Assert.IsEmpty(rules.ServiceTags);
            Assert.IsEmpty(rules.VirtualNetworkRules);
        }

        [Test]
        public void ManagedHsmNetworkRuleSetRetainsFiveArgumentOverload()
        {
            Func<ManagedHsmNetworkRuleBypassOption?, ManagedHsmNetworkRuleAction?, IEnumerable<ManagedHsmIPRule>, IEnumerable<ManagedHsmServiceTagRule>, IEnumerable<ManagedHsmVirtualNetworkRule>, ManagedHsmNetworkRuleSet> factory =
                ArmKeyVaultModelFactory.ManagedHsmNetworkRuleSet;
            var ipRules = new[] { new ManagedHsmIPRule("192.0.2.10") };

            ManagedHsmNetworkRuleSet rules = factory(null, null, ipRules, null, null);

            CollectionAssert.AreEqual(ipRules, rules.IPRules);
            Assert.IsNull(rules.PublicNetworkIPAddressType);
        }

        [Test]
        public void KeyVaultModelFactoryPreservesLegacyParameterOrder()
        {
            Dictionary<string, string> tags = new Dictionary<string, string> { ["environment"] = "test" };

            KeyVaultCreateOrUpdateContent content = ArmKeyVaultModelFactory.KeyVaultCreateOrUpdateContent(AzureLocation.WestUS2, tags);
            Assert.AreEqual(AzureLocation.WestUS2, content.Location);
            Assert.AreSame(tags, content.Tags);

            KeyVaultPatch patch = ArmKeyVaultModelFactory.KeyVaultPatch(tags);
            Assert.AreSame(tags, patch.Tags);
        }
    }
}
