// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using Azure.Core;
using Azure.ResourceManager.FrontDoor.Models;
using Azure.ResourceManager.Models;
using Azure.ResourceManager.Resources.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.FrontDoor.Tests
{
    public class ArmFrontDoorModelFactoryTests
    {
        [Test]
        public void FrontDoorDataPreservesTrackedResourceFieldsAndPartialCalls()
        {
            var id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Network/frontDoors/fd1");
            var resourceType = new ResourceType("Microsoft.Network/frontDoors");
            var tags = new Dictionary<string, string> { { "env", "prod" } };
            var location = new AzureLocation("global");
            var extendedProperties = new Dictionary<string, string> { { "k", "v" } };

            FrontDoorData full = ArmFrontDoorModelFactory.FrontDoorData(
                id: id,
                name: "fd1",
                resourceType: resourceType,
                systemData: null,
                tags: tags,
                location: location,
                friendlyName: "friendly-fd1",
                enabledState: FrontDoorEnabledState.Enabled,
                resourceState: FrontDoorResourceState.Enabled,
                provisioningState: "Succeeded",
                cname: "fd1.azurefd.net",
                frontdoorId: "fd-guid",
                extendedProperties: extendedProperties);

            Assert.That(full.Id, Is.EqualTo(id));
            Assert.That(full.Name, Is.EqualTo("fd1"));
            Assert.That(full.ResourceType, Is.EqualTo(resourceType));
            Assert.That(full.Tags["env"], Is.EqualTo("prod"));
            Assert.That(full.Location, Is.EqualTo(location));
            Assert.That(full.FriendlyName, Is.EqualTo("friendly-fd1"));
            Assert.That(full.EnabledState, Is.EqualTo(FrontDoorEnabledState.Enabled));
            Assert.That(full.ResourceState, Is.EqualTo(FrontDoorResourceState.Enabled));
            Assert.That(full.ProvisioningState, Is.EqualTo("Succeeded"));
            Assert.That(full.Cname, Is.EqualTo("fd1.azurefd.net"));
            Assert.That(full.FrontdoorId, Is.EqualTo("fd-guid"));
            Assert.That(full.ExtendedProperties["k"], Is.EqualTo("v"));

            FrontDoorData partial = ArmFrontDoorModelFactory.FrontDoorData(
                id: id,
                location: AzureLocation.WestUS,
                friendlyName: "partial-fd");

            Assert.That(partial.Id, Is.EqualTo(id));
            Assert.That(partial.Location, Is.EqualTo(AzureLocation.WestUS));
            Assert.That(partial.FriendlyName, Is.EqualTo("partial-fd"));
        }

        [Test]
        public void FrontDoorRulesEngineDataPreservesResourceFieldsAndPartialCalls()
        {
            var id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Network/frontDoors/fd1/rulesEngines/re1");
            var resourceType = new ResourceType("Microsoft.Network/frontDoors/rulesEngines");
            var rule = ArmFrontDoorModelFactory.RulesEngineRule(name: "rule1", priority: 1);

            FrontDoorRulesEngineData full = ArmFrontDoorModelFactory.FrontDoorRulesEngineData(
                id: id,
                name: "re1",
                resourceType: resourceType,
                systemData: null,
                rules: new[] { rule },
                resourceState: FrontDoorResourceState.Enabled);

            Assert.That(full.Id, Is.EqualTo(id));
            Assert.That(full.Name, Is.EqualTo("re1"));
            Assert.That(full.ResourceType, Is.EqualTo(resourceType));
            Assert.That(full.Rules, Has.Count.EqualTo(1));
            Assert.That(full.Rules[0].Name, Is.EqualTo("rule1"));
            Assert.That(full.ResourceState, Is.EqualTo(FrontDoorResourceState.Enabled));

            FrontDoorRulesEngineData partial = ArmFrontDoorModelFactory.FrontDoorRulesEngineData(
                id: id,
                name: "re1",
                resourceState: FrontDoorResourceState.Disabled);

            Assert.That(partial.Id, Is.EqualTo(id));
            Assert.That(partial.Name, Is.EqualTo("re1"));
            Assert.That(partial.ResourceState, Is.EqualTo(FrontDoorResourceState.Disabled));
        }

        [Test]
        public void FrontDoorExperimentDataPreservesTrackedResourceFieldsAndPartialCalls()
        {
            var id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Network/NetworkExperimentProfiles/p1/Experiments/e1");
            var resourceType = new ResourceType("Microsoft.Network/NetworkExperimentProfiles/Experiments");
            var tags = new Dictionary<string, string> { { "exp", "ab" } };
            var location = new AzureLocation("global");
            var endpointA = ArmFrontDoorModelFactory.FrontDoorExperimentEndpointProperties(name: "a", endpoint: "a.example.com");
            var endpointB = ArmFrontDoorModelFactory.FrontDoorExperimentEndpointProperties(name: "b", endpoint: "b.example.com");
            var scriptUri = new Uri("https://example.com/script.js");

            FrontDoorExperimentData full = ArmFrontDoorModelFactory.FrontDoorExperimentData(
                id: id,
                name: "e1",
                resourceType: resourceType,
                systemData: null,
                tags: tags,
                location: location,
                description: "latency test",
                experimentEndpointA: endpointA,
                experimentEndpointB: endpointB,
                enabledState: FrontDoorExperimentState.Enabled,
                resourceState: NetworkExperimentResourceState.Enabled,
                status: "Active",
                scriptFileUri: scriptUri);

            Assert.That(full.Id, Is.EqualTo(id));
            Assert.That(full.Name, Is.EqualTo("e1"));
            Assert.That(full.ResourceType, Is.EqualTo(resourceType));
            Assert.That(full.Tags["exp"], Is.EqualTo("ab"));
            Assert.That(full.Location, Is.EqualTo(location));
            Assert.That(full.Description, Is.EqualTo("latency test"));
            Assert.That(full.ExperimentEndpointA.Endpoint, Is.EqualTo("a.example.com"));
            Assert.That(full.ExperimentEndpointB.Endpoint, Is.EqualTo("b.example.com"));
            Assert.That(full.EnabledState, Is.EqualTo(FrontDoorExperimentState.Enabled));
            Assert.That(full.ResourceState, Is.EqualTo(NetworkExperimentResourceState.Enabled));
            Assert.That(full.Status, Is.EqualTo("Active"));
            Assert.That(full.ScriptFileUri, Is.EqualTo(scriptUri));

            FrontDoorExperimentData partial = ArmFrontDoorModelFactory.FrontDoorExperimentData(
                id: id,
                location: location,
                description: "partial-exp");

            Assert.That(partial.Id, Is.EqualTo(id));
            Assert.That(partial.Location, Is.EqualTo(location));
            Assert.That(partial.Description, Is.EqualTo("partial-exp"));
        }

        [Test]
        public void FrontDoorWebApplicationFirewallPolicyDataPreservesFieldsBackCompatAndPartialCalls()
        {
            var id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Network/FrontDoorWebApplicationFirewallPolicies/waf1");
            var resourceType = new ResourceType("Microsoft.Network/FrontDoorWebApplicationFirewallPolicies");
            var tags = new Dictionary<string, string> { { "tier", "waf" } };
            var location = new AzureLocation("global");
            var etag = new ETag("\"abc\"");
            var exception = ArmFrontDoorModelFactory.FrontDoorManagedRuleSetException(
                matchVariable: ExceptionMatchVariable.RequestUri,
                valueMatchOperator: ExceptionValueMatchOperator.Contains,
                matchValues: new[] { "/health" });

            FrontDoorWebApplicationFirewallPolicyData full = ArmFrontDoorModelFactory.FrontDoorWebApplicationFirewallPolicyData(
                id: id,
                name: "waf1",
                resourceType: resourceType,
                systemData: null,
                tags: tags,
                location: location,
                provisioningState: "Succeeded",
                resourceState: FrontDoorWebApplicationFirewallPolicyResourceState.Enabled,
                exceptions: new[] { exception },
                eTag: etag,
                skuName: FrontDoorSkuName.PremiumAzureFrontDoor);

            Assert.That(full.Id, Is.EqualTo(id));
            Assert.That(full.Name, Is.EqualTo("waf1"));
            Assert.That(full.ResourceType, Is.EqualTo(resourceType));
            Assert.That(full.Tags["tier"], Is.EqualTo("waf"));
            Assert.That(full.Location, Is.EqualTo(location));
            Assert.That(full.ProvisioningState, Is.EqualTo("Succeeded"));
            Assert.That(full.ResourceState, Is.EqualTo(FrontDoorWebApplicationFirewallPolicyResourceState.Enabled));
            Assert.That(full.Exceptions, Has.Count.EqualTo(1));
            Assert.That(full.ETag, Is.EqualTo(etag));
            Assert.That(full.SkuName, Is.EqualTo(FrontDoorSkuName.PremiumAzureFrontDoor));

            // Partial named-argument call must bind unambiguously to the 17-parameter primary overload.
            FrontDoorWebApplicationFirewallPolicyData partial = ArmFrontDoorModelFactory.FrontDoorWebApplicationFirewallPolicyData(
                id: id,
                location: location,
                skuName: FrontDoorSkuName.StandardAzureFrontDoor);

            Assert.That(partial.Id, Is.EqualTo(id));
            Assert.That(partial.Location, Is.EqualTo(location));
            Assert.That(partial.SkuName, Is.EqualTo(FrontDoorSkuName.StandardAzureFrontDoor));

            // Positional 16-parameter legacy etag-first overload must preserve TrackedResourceData fields.
            FrontDoorWebApplicationFirewallPolicyData legacy = ArmFrontDoorModelFactory.FrontDoorWebApplicationFirewallPolicyData(
                id,
                "waf1",
                resourceType,
                null,
                tags,
                location,
                etag,
                FrontDoorSkuName.ClassicAzureFrontDoor,
                null,
                null,
                null,
                new[] { new SubResource() },
                null,
                null,
                "Succeeded",
                FrontDoorWebApplicationFirewallPolicyResourceState.Enabled);

            Assert.That(legacy.Id, Is.EqualTo(id));
            Assert.That(legacy.Name, Is.EqualTo("waf1"));
            Assert.That(legacy.ResourceType, Is.EqualTo(resourceType));
            Assert.That(legacy.Tags["tier"], Is.EqualTo("waf"));
            Assert.That(legacy.Location, Is.EqualTo(location));
            Assert.That(legacy.ETag, Is.EqualTo(etag));
            Assert.That(legacy.SkuName, Is.EqualTo(FrontDoorSkuName.ClassicAzureFrontDoor));
            Assert.That(legacy.FrontendEndpointLinks, Has.Count.EqualTo(1));
            Assert.That(legacy.ProvisioningState, Is.EqualTo("Succeeded"));
            Assert.That(legacy.ResourceState, Is.EqualTo(FrontDoorWebApplicationFirewallPolicyResourceState.Enabled));

            // Partial named-argument call using legacy etag: parameter name must compile and preserve fields.
            FrontDoorWebApplicationFirewallPolicyData legacyNamed = ArmFrontDoorModelFactory.FrontDoorWebApplicationFirewallPolicyData(
                id: id,
                etag: etag,
                skuName: FrontDoorSkuName.PremiumAzureFrontDoor);

            Assert.That(legacyNamed.Id, Is.EqualTo(id));
            Assert.That(legacyNamed.ETag, Is.EqualTo(etag));
            Assert.That(legacyNamed.SkuName, Is.EqualTo(FrontDoorSkuName.PremiumAzureFrontDoor));
        }

        [Test]
        public void FrontDoorNetworkExperimentProfileDataPreservesFieldsBackCompatAndPartialCalls()
        {
            var id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Network/NetworkExperimentProfiles/p1");
            var resourceType = new ResourceType("Microsoft.Network/NetworkExperimentProfiles");
            var tags = new Dictionary<string, string> { { "profile", "net" } };
            var location = new AzureLocation("global");
            var etag = new ETag("\"p1\"");

            FrontDoorNetworkExperimentProfileData full = ArmFrontDoorModelFactory.FrontDoorNetworkExperimentProfileData(
                id: id,
                name: "p1",
                resourceType: resourceType,
                systemData: null,
                tags: tags,
                location: location,
                resourceState: NetworkExperimentResourceState.Enabled,
                enabledState: FrontDoorExperimentState.Enabled,
                eTag: etag);

            Assert.That(full.Id, Is.EqualTo(id));
            Assert.That(full.Name, Is.EqualTo("p1"));
            Assert.That(full.ResourceType, Is.EqualTo(resourceType));
            Assert.That(full.Tags["profile"], Is.EqualTo("net"));
            Assert.That(full.Location, Is.EqualTo(location));
            Assert.That(full.ResourceState, Is.EqualTo(NetworkExperimentResourceState.Enabled));
            Assert.That(full.EnabledState, Is.EqualTo(FrontDoorExperimentState.Enabled));
            Assert.That(full.ETag, Is.EqualTo(etag));

            // Partial named-argument call must bind unambiguously to the primary overload.
            FrontDoorNetworkExperimentProfileData partial = ArmFrontDoorModelFactory.FrontDoorNetworkExperimentProfileData(
                id: id,
                location: location,
                enabledState: FrontDoorExperimentState.Disabled);

            Assert.That(partial.Id, Is.EqualTo(id));
            Assert.That(partial.Location, Is.EqualTo(location));
            Assert.That(partial.EnabledState, Is.EqualTo(FrontDoorExperimentState.Disabled));

            // Positional 9-parameter legacy etag-first overload must preserve TrackedResourceData fields.
            FrontDoorNetworkExperimentProfileData legacy = ArmFrontDoorModelFactory.FrontDoorNetworkExperimentProfileData(
                id,
                "p1",
                resourceType,
                null,
                tags,
                location,
                etag,
                NetworkExperimentResourceState.Enabled,
                FrontDoorExperimentState.Enabled);

            Assert.That(legacy.Id, Is.EqualTo(id));
            Assert.That(legacy.Name, Is.EqualTo("p1"));
            Assert.That(legacy.ResourceType, Is.EqualTo(resourceType));
            Assert.That(legacy.Tags["profile"], Is.EqualTo("net"));
            Assert.That(legacy.Location, Is.EqualTo(location));
            Assert.That(legacy.ETag, Is.EqualTo(etag));
            Assert.That(legacy.ResourceState, Is.EqualTo(NetworkExperimentResourceState.Enabled));
            Assert.That(legacy.EnabledState, Is.EqualTo(FrontDoorExperimentState.Enabled));

            // Partial named-argument call using legacy etag: parameter name must compile and preserve fields.
            FrontDoorNetworkExperimentProfileData legacyNamed = ArmFrontDoorModelFactory.FrontDoorNetworkExperimentProfileData(
                id: id,
                etag: etag);

            Assert.That(legacyNamed.Id, Is.EqualTo(id));
            Assert.That(legacyNamed.ETag, Is.EqualTo(etag));
        }

        [Test]
        public void PreconfiguredEndpointPreservesTrackedResourceFieldsAndPartialCalls()
        {
            var id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Network/NetworkExperimentProfiles/p1/PreconfiguredEndpoints/pe1");
            var resourceType = new ResourceType("Microsoft.Network/NetworkExperimentProfiles/PreconfiguredEndpoints");
            var tags = new Dictionary<string, string> { { "ep", "pre" } };
            var location = new AzureLocation("global");

            PreconfiguredEndpoint full = ArmFrontDoorModelFactory.PreconfiguredEndpoint(
                id: id,
                name: "pe1",
                resourceType: resourceType,
                systemData: null,
                tags: tags,
                location: location,
                description: "AFD endpoint",
                endpoint: "pe1.azurefd.net",
                endpointType: FrontDoorEndpointType.AzureFrontDoor,
                backend: "backend1");

            Assert.That(full.Id, Is.EqualTo(id));
            Assert.That(full.Name, Is.EqualTo("pe1"));
            Assert.That(full.ResourceType, Is.EqualTo(resourceType));
            Assert.That(full.Tags["ep"], Is.EqualTo("pre"));
            Assert.That(full.Location, Is.EqualTo(location));
            Assert.That(full.Description, Is.EqualTo("AFD endpoint"));
            Assert.That(full.Endpoint, Is.EqualTo("pe1.azurefd.net"));
            Assert.That(full.EndpointType, Is.EqualTo(FrontDoorEndpointType.AzureFrontDoor));
            Assert.That(full.Backend, Is.EqualTo("backend1"));

            PreconfiguredEndpoint partial = ArmFrontDoorModelFactory.PreconfiguredEndpoint(
                id: id,
                location: location,
                endpoint: "partial.azurefd.net");

            Assert.That(partial.Id, Is.EqualTo(id));
            Assert.That(partial.Location, Is.EqualTo(location));
            Assert.That(partial.Endpoint, Is.EqualTo("partial.azurefd.net"));
        }

        [Test]
        public void LatencyScorecardPreservesTrackedResourceFieldsAndDateRange()
        {
            var id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Network/NetworkExperimentProfiles/p1/Experiments/e1/LatencyScorecard/daily");
            var resourceType = new ResourceType("Microsoft.Network/NetworkExperimentProfiles/Experiments/LatencyScorecard");
            var tags = new Dictionary<string, string> { { "window", "daily" } };
            var location = new AzureLocation("global");
            var startOn = new DateTimeOffset(2026, 4, 1, 0, 0, 0, TimeSpan.Zero);
            var endOn = new DateTimeOffset(2026, 4, 2, 0, 0, 0, TimeSpan.Zero);
            var endpointA = new Uri("https://a.example.com");
            var endpointB = new Uri("https://b.example.com");
            var metric = ArmFrontDoorModelFactory.LatencyMetric(name: "p50", aValue: 10.5f, bValue: 12.0f);

            LatencyScorecard full = ArmFrontDoorModelFactory.LatencyScorecard(
                id: id,
                name: "daily",
                resourceType: resourceType,
                systemData: null,
                tags: tags,
                location: location,
                latencyScorecardId: "sc-1",
                latencyScorecardName: "Daily Scorecard",
                description: "Daily latency",
                scorecardEndpointA: endpointA,
                scorecardEndpointB: endpointB,
                startOn: startOn,
                endOn: endOn,
                country: "US",
                latencyMetrics: new[] { metric });

            Assert.That(full.Id, Is.EqualTo(id));
            Assert.That(full.Name, Is.EqualTo("daily"));
            Assert.That(full.ResourceType, Is.EqualTo(resourceType));
            Assert.That(full.Tags["window"], Is.EqualTo("daily"));
            Assert.That(full.Location, Is.EqualTo(location));
            Assert.That(full.LatencyScorecardId, Is.EqualTo("sc-1"));
            Assert.That(full.LatencyScorecardName, Is.EqualTo("Daily Scorecard"));
            Assert.That(full.Description, Is.EqualTo("Daily latency"));
            Assert.That(full.ScorecardEndpointA, Is.EqualTo(endpointA));
            Assert.That(full.ScorecardEndpointB, Is.EqualTo(endpointB));
            Assert.That(full.StartOn, Is.EqualTo(startOn));
            Assert.That(full.EndOn, Is.EqualTo(endOn));
            Assert.That(full.Country, Is.EqualTo("US"));
            Assert.That(full.LatencyMetrics, Has.Count.EqualTo(1));

            // Partial call supplying only base fields + startOn/endOn must instantiate properties and preserve dates.
            LatencyScorecard partial = ArmFrontDoorModelFactory.LatencyScorecard(
                id: id,
                location: location,
                startOn: startOn,
                endOn: endOn);

            Assert.That(partial.Id, Is.EqualTo(id));
            Assert.That(partial.Location, Is.EqualTo(location));
            Assert.That(partial.StartOn, Is.EqualTo(startOn));
            Assert.That(partial.EndOn, Is.EqualTo(endOn));
        }

        [Test]
        public void FrontDoorTimeSeriesInfoPreservesTrackedResourceFieldsAndDateRange()
        {
            var id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Network/NetworkExperimentProfiles/p1/Experiments/e1/Timeseries/ts1");
            var resourceType = new ResourceType("Microsoft.Network/NetworkExperimentProfiles/Experiments/Timeseries");
            var tags = new Dictionary<string, string> { { "metric", "p95" } };
            var location = new AzureLocation("global");
            var endpoint = new Uri("https://ts.example.com");
            var startOn = new DateTimeOffset(2026, 4, 1, 0, 0, 0, TimeSpan.Zero);
            var endOn = new DateTimeOffset(2026, 4, 2, 0, 0, 0, TimeSpan.Zero);
            var dataPoint = ArmFrontDoorModelFactory.FrontDoorTimeSeriesDataPoint(dateTimeUtc: startOn, value: 42.5f);

            FrontDoorTimeSeriesInfo full = ArmFrontDoorModelFactory.FrontDoorTimeSeriesInfo(
                id: id,
                name: "ts1",
                resourceType: resourceType,
                systemData: null,
                tags: tags,
                location: location,
                endpoint: endpoint,
                startOn: startOn,
                endOn: endOn,
                aggregationInterval: FrontDoorTimeSeriesInfoAggregationInterval.Hourly,
                timeSeriesType: FrontDoorTimeSeriesType.LatencyP95,
                country: "US",
                timeSeriesData: new[] { dataPoint });

            Assert.That(full.Id, Is.EqualTo(id));
            Assert.That(full.Name, Is.EqualTo("ts1"));
            Assert.That(full.ResourceType, Is.EqualTo(resourceType));
            Assert.That(full.Tags["metric"], Is.EqualTo("p95"));
            Assert.That(full.Location, Is.EqualTo(location));
            Assert.That(full.Endpoint, Is.EqualTo(endpoint));
            Assert.That(full.StartOn, Is.EqualTo(startOn));
            Assert.That(full.EndOn, Is.EqualTo(endOn));
            Assert.That(full.AggregationInterval, Is.EqualTo(FrontDoorTimeSeriesInfoAggregationInterval.Hourly));
            Assert.That(full.TimeSeriesType, Is.EqualTo(FrontDoorTimeSeriesType.LatencyP95));
            Assert.That(full.Country, Is.EqualTo("US"));
            Assert.That(full.TimeSeriesData, Has.Count.EqualTo(1));

            // Partial call supplying only base fields + startOn/endOn must instantiate properties and preserve dates.
            FrontDoorTimeSeriesInfo partial = ArmFrontDoorModelFactory.FrontDoorTimeSeriesInfo(
                id: id,
                location: location,
                startOn: startOn,
                endOn: endOn);

            Assert.That(partial.Id, Is.EqualTo(id));
            Assert.That(partial.Location, Is.EqualTo(location));
            Assert.That(partial.StartOn, Is.EqualTo(startOn));
            Assert.That(partial.EndOn, Is.EqualTo(endOn));
        }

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
