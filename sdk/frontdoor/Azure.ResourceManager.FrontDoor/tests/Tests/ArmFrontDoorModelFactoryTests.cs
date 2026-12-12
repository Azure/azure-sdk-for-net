// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using Azure.Core;
using Azure.ResourceManager.FrontDoor.Models;
using Azure.ResourceManager.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.FrontDoor.Tests
{
    public class ArmFrontDoorModelFactoryTests
    {
        [Test]
        public void ManagedRuleSetDefinitionPreservesTrackedResourceFieldsAndNewProperties()
        {
            var id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/providers/Microsoft.Network/FrontDoorWebApplicationFirewallManagedRuleSets/drs22");
            var resourceType = new ResourceType("Microsoft.Network/FrontDoorWebApplicationFirewallManagedRuleSets");
            var tags = new Dictionary<string, string> { { "env", "test" } };
            var location = new AzureLocation("global");
            var rule = ArmFrontDoorModelFactory.ManagedRuleDefinition(
                ruleId: "942100",
                defaultState: ManagedRuleEnabledState.Enabled,
                defaultAction: RuleMatchActionType.Block,
                defaultSensitivity: FrontDoorSensitivityType.High,
                description: "SQL injection",
                paranoiaLevel: FrontDoorParanoiaLevel.PL2);
            var group = ArmFrontDoorModelFactory.ManagedRuleGroupDefinition(
                ruleGroupName: "SQLI",
                description: "SQL injection rules",
                rules: new[] { rule });

            ManagedRuleSetDefinition definition = ArmFrontDoorModelFactory.ManagedRuleSetDefinition(
                id: id,
                name: "drs22",
                resourceType: resourceType,
                systemData: null,
                tags: tags,
                location: location,
                provisioningState: "Succeeded",
                ruleSetId: "drs-2.2",
                ruleSetType: "Microsoft_DefaultRuleSet",
                ruleSetVersion: "2.2",
                ruleGroups: new[] { group },
                displayName: "Default Ruleset 2.2",
                status: ManagedRuleSetStatus.GA);

            Assert.That(definition.Id, Is.EqualTo(id));
            Assert.That(definition.Name, Is.EqualTo("drs22"));
            Assert.That(definition.ResourceType, Is.EqualTo(resourceType));
            Assert.That(definition.Tags["env"], Is.EqualTo("test"));
            Assert.That(definition.Location, Is.EqualTo(location));
            Assert.That(definition.ProvisioningState, Is.EqualTo("Succeeded"));
            Assert.That(definition.RuleSetId, Is.EqualTo("drs-2.2"));
            Assert.That(definition.RuleSetType, Is.EqualTo("Microsoft_DefaultRuleSet"));
            Assert.That(definition.RuleSetVersion, Is.EqualTo("2.2"));
            Assert.That(definition.RuleGroups, Has.Count.EqualTo(1));
            Assert.That(definition.RuleGroups[0].Rules[0].ParanoiaLevel, Is.EqualTo(FrontDoorParanoiaLevel.PL2));
            Assert.That(definition.DisplayName, Is.EqualTo("Default Ruleset 2.2"));
            Assert.That(definition.Status, Is.EqualTo(ManagedRuleSetStatus.GA));
        }

        [Test]
        public void ManagedRuleSetDefinitionBackCompatAndPartialCallsPreserveResourceIdentity()
        {
            var id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/providers/Microsoft.Network/FrontDoorWebApplicationFirewallManagedRuleSets/drs21");
            var resourceType = new ResourceType("Microsoft.Network/FrontDoorWebApplicationFirewallManagedRuleSets");
            var tags = new Dictionary<string, string> { { "tier", "waf" } };
            var location = new AzureLocation("global");

            // 11-parameter positional call matching shipped 1.4.2 back-compat shim.
            ManagedRuleSetDefinition backCompat = ArmFrontDoorModelFactory.ManagedRuleSetDefinition(
                id,
                "drs21",
                resourceType,
                null,
                tags,
                location,
                "Succeeded",
                "drs-2.1",
                "Microsoft_DefaultRuleSet",
                "2.1",
                null);

            Assert.That(backCompat.Id, Is.EqualTo(id));
            Assert.That(backCompat.Name, Is.EqualTo("drs21"));
            Assert.That(backCompat.ResourceType, Is.EqualTo(resourceType));
            Assert.That(backCompat.Tags["tier"], Is.EqualTo("waf"));
            Assert.That(backCompat.Location, Is.EqualTo(location));
            Assert.That(backCompat.RuleSetVersion, Is.EqualTo("2.1"));
            Assert.That(backCompat.DisplayName, Is.Null);
            Assert.That(backCompat.Status, Is.Null);

            // Partial-argument named call from 1.4.2 must bind unambiguously to the 13-parameter primary overload.
            ManagedRuleSetDefinition partial = ArmFrontDoorModelFactory.ManagedRuleSetDefinition(
                id: id,
                location: location,
                ruleSetType: "Microsoft_DefaultRuleSet");

            Assert.That(partial.Id, Is.EqualTo(id));
            Assert.That(partial.Location, Is.EqualTo(location));
            Assert.That(partial.RuleSetType, Is.EqualTo("Microsoft_DefaultRuleSet"));
        }

        [Test]
        public void ManagedRuleDefinitionOverloadsResolveUnambiguously()
        {
            // Partial named-argument call matching 1.4.2 usage must compile without CS0121.
            ManagedRuleDefinition partial = ArmFrontDoorModelFactory.ManagedRuleDefinition(
                ruleId: "r",
                defaultSensitivity: FrontDoorSensitivityType.High);

            Assert.That(partial.RuleId, Is.EqualTo("r"));
            Assert.That(partial.DefaultSensitivity, Is.EqualTo(FrontDoorSensitivityType.High));
            Assert.That(partial.ParanoiaLevel, Is.Null);

            // Positional 5-parameter back-compat call matching 1.4.2.
            ManagedRuleDefinition fiveArg = ArmFrontDoorModelFactory.ManagedRuleDefinition(
                "r5",
                ManagedRuleEnabledState.Enabled,
                RuleMatchActionType.Log,
                FrontDoorSensitivityType.Medium,
                "desc5");

            Assert.That(fiveArg.RuleId, Is.EqualTo("r5"));
            Assert.That(fiveArg.DefaultSensitivity, Is.EqualTo(FrontDoorSensitivityType.Medium));
            Assert.That(fiveArg.ParanoiaLevel, Is.Null);

            // Positional 4-parameter back-compat call matching 1.3.x.
            ManagedRuleDefinition fourArg = ArmFrontDoorModelFactory.ManagedRuleDefinition(
                "r4",
                ManagedRuleEnabledState.Disabled,
                RuleMatchActionType.Allow,
                "desc4");

            Assert.That(fourArg.RuleId, Is.EqualTo("r4"));
            Assert.That(fourArg.Description, Is.EqualTo("desc4"));
            Assert.That(fourArg.DefaultSensitivity, Is.Null);
        }

        [Test]
        public void GroupByVariableNameJA4PreservesWireValue()
        {
            Assert.That(FrontDoorWebApplicationFirewallPolicyGroupByVariableName.JA4.ToString(), Is.EqualTo("Ja4"));
            Assert.That(new FrontDoorWebApplicationFirewallPolicyGroupByVariableName("Ja4"), Is.EqualTo(FrontDoorWebApplicationFirewallPolicyGroupByVariableName.JA4));
        }
    }
}
