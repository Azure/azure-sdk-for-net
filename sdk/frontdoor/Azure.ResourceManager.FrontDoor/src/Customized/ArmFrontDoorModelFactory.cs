// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Azure;
using Azure.Core;
using Azure.ResourceManager.FrontDoor;
using Azure.ResourceManager.Models;
using Azure.ResourceManager.Resources.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.FrontDoor.Models
{
    // The 9 models below restore TrackedResourceData or ResourceData inheritance in src/Customized/, so the
    // generated primary factory overloads omit resource identity fields (and tags/location for TrackedResourceData),
    // while the generated back-compat shims drop optional defaults and silently discard base fields (plus startOn/endOn
    // on LatencyScorecard and FrontDoorTimeSeriesInfo). Suppress the generated resource-field-less overloads and
    // restore the shipped 1.4.2 primary overloads (plus back-compat shims where applicable) calling the
    // base-aware internal constructors.
    [CodeGenSuppress("FrontDoorData", typeof(string), typeof(IEnumerable<RoutingRuleData>), typeof(IEnumerable<FrontDoorLoadBalancingSettingsData>), typeof(IEnumerable<FrontDoorHealthProbeSettingsData>), typeof(IEnumerable<FrontDoorBackendPool>), typeof(IEnumerable<FrontendEndpointData>), typeof(BackendPoolsSettings), typeof(FrontDoorEnabledState?), typeof(FrontDoorResourceState?), typeof(string), typeof(string), typeof(string), typeof(IEnumerable<FrontDoorRulesEngineData>), typeof(IReadOnlyDictionary<string, string>))]
    [CodeGenSuppress("FrontDoorRulesEngineData", typeof(IEnumerable<RulesEngineRule>), typeof(FrontDoorResourceState?))]
    [CodeGenSuppress("FrontDoorExperimentData", typeof(string), typeof(FrontDoorExperimentEndpointProperties), typeof(FrontDoorExperimentEndpointProperties), typeof(FrontDoorExperimentState?), typeof(NetworkExperimentResourceState?), typeof(string), typeof(Uri))]
    [CodeGenSuppress("FrontDoorWebApplicationFirewallPolicyData", typeof(FrontDoorWebApplicationFirewallPolicySettings), typeof(IEnumerable<SubResource>), typeof(IEnumerable<SubResource>), typeof(IEnumerable<SubResource>), typeof(string), typeof(FrontDoorWebApplicationFirewallPolicyResourceState?), typeof(IEnumerable<WebApplicationCustomRule>), typeof(IEnumerable<ManagedRuleSet>), typeof(IEnumerable<FrontDoorManagedRuleSetException>), typeof(ETag?), typeof(FrontDoorSkuName?))]
    [CodeGenSuppress("FrontDoorNetworkExperimentProfileData", typeof(NetworkExperimentResourceState?), typeof(FrontDoorExperimentState?), typeof(ETag?))]
    [CodeGenSuppress("PreconfiguredEndpoint", typeof(string), typeof(string), typeof(FrontDoorEndpointType?), typeof(string))]
    [CodeGenSuppress("LatencyScorecard", typeof(string), typeof(string), typeof(string), typeof(Uri), typeof(Uri), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(string), typeof(IEnumerable<LatencyMetric>))]
    [CodeGenSuppress("FrontDoorTimeSeriesInfo", typeof(Uri), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(FrontDoorTimeSeriesInfoAggregationInterval?), typeof(FrontDoorTimeSeriesType?), typeof(string), typeof(IEnumerable<FrontDoorTimeSeriesDataPoint>))]
    [CodeGenSuppress("ManagedRuleSetDefinition", typeof(string), typeof(string), typeof(string), typeof(string), typeof(IEnumerable<ManagedRuleGroupDefinition>), typeof(string), typeof(ManagedRuleSetStatus?))]
    public static partial class ArmFrontDoorModelFactory
    {
        // Primary factory overload that preserves TrackedResourceData fields (id, name, resourceType,
        // systemData, tags, location) and optional parameter defaults from 1.4.2.
        /// <summary> Initializes a new instance of <see cref="FrontDoor.FrontDoorData"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="tags"> The tags. </param>
        /// <param name="location"> The location. </param>
        /// <param name="friendlyName"> A friendly name for the frontDoor. </param>
        /// <param name="routingRules"> Routing rules associated with this Front Door. </param>
        /// <param name="loadBalancingSettings"> Load balancing settings associated with this Front Door instance. </param>
        /// <param name="healthProbeSettings"> Health probe settings associated with this Front Door instance. </param>
        /// <param name="backendPools"> Backend pools available to routing rules. </param>
        /// <param name="frontendEndpoints"> Frontend endpoints available to routing rules. </param>
        /// <param name="backendPoolsSettings"> Settings for all backendPools. </param>
        /// <param name="enabledState"> Operational status of the Front Door load balancer. Permitted values are 'Enabled' or 'Disabled'. </param>
        /// <param name="resourceState"> Resource status of the Front Door. </param>
        /// <param name="provisioningState"> Provisioning state of the Front Door. </param>
        /// <param name="cname"> The host that each frontendEndpoint must CNAME to. </param>
        /// <param name="frontdoorId"> The Id of the frontdoor. </param>
        /// <param name="rulesEngines"> Rules Engine Configurations available to routing rules. </param>
        /// <param name="extendedProperties"> Key-Value pair representing additional properties for frontdoor. </param>
        /// <returns> A new <see cref="FrontDoor.FrontDoorData"/> instance for mocking. </returns>
        public static FrontDoorData FrontDoorData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, string friendlyName = default, IEnumerable<RoutingRuleData> routingRules = default, IEnumerable<FrontDoorLoadBalancingSettingsData> loadBalancingSettings = default, IEnumerable<FrontDoorHealthProbeSettingsData> healthProbeSettings = default, IEnumerable<FrontDoorBackendPool> backendPools = default, IEnumerable<FrontendEndpointData> frontendEndpoints = default, BackendPoolsSettings backendPoolsSettings = default, FrontDoorEnabledState? enabledState = default, FrontDoorResourceState? resourceState = default, string provisioningState = default, string cname = default, string frontdoorId = default, IEnumerable<FrontDoorRulesEngineData> rulesEngines = default, IReadOnlyDictionary<string, string> extendedProperties = default)
        {
            return new FrontDoorData(
                id,
                name,
                resourceType,
                systemData,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                friendlyName is null && routingRules is null && loadBalancingSettings is null && healthProbeSettings is null && backendPools is null && frontendEndpoints is null && backendPoolsSettings is null && enabledState is null && resourceState is null && provisioningState is null && cname is null && frontdoorId is null && rulesEngines is null && extendedProperties is null ? default : new FrontDoorProperties(
                    friendlyName,
                    (routingRules ?? new ChangeTrackingList<RoutingRuleData>()).ToList(),
                    (loadBalancingSettings ?? new ChangeTrackingList<FrontDoorLoadBalancingSettingsData>()).ToList(),
                    (healthProbeSettings ?? new ChangeTrackingList<FrontDoorHealthProbeSettingsData>()).ToList(),
                    (backendPools ?? new ChangeTrackingList<FrontDoorBackendPool>()).ToList(),
                    (frontendEndpoints ?? new ChangeTrackingList<FrontendEndpointData>()).ToList(),
                    backendPoolsSettings,
                    enabledState,
                    default,
                    resourceState,
                    provisioningState,
                    cname,
                    frontdoorId,
                    (rulesEngines ?? new ChangeTrackingList<FrontDoorRulesEngineData>()).ToList(),
                    extendedProperties ?? new ChangeTrackingDictionary<string, string>()),
                default);
        }

        // Primary factory overload that preserves ResourceData fields (id, name, resourceType,
        // systemData) and optional parameter defaults from 1.4.2.
        /// <summary> Initializes a new instance of <see cref="FrontDoor.FrontDoorRulesEngineData"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="rules"> A list of rules that define a particular Rules Engine Configuration. </param>
        /// <param name="resourceState"> Resource status. </param>
        /// <returns> A new <see cref="FrontDoor.FrontDoorRulesEngineData"/> instance for mocking. </returns>
        public static FrontDoorRulesEngineData FrontDoorRulesEngineData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IEnumerable<RulesEngineRule> rules = default, FrontDoorResourceState? resourceState = default)
        {
            return new FrontDoorRulesEngineData(
                id,
                name,
                resourceType,
                systemData,
                rules is null && resourceState is null ? default : new RulesEngineProperties(
                    (rules ?? new ChangeTrackingList<RulesEngineRule>()).ToList(),
                    default,
                    resourceState),
                default);
        }

        // Primary factory overload that preserves TrackedResourceData fields (id, name, resourceType,
        // systemData, tags, location) and optional parameter defaults from 1.4.2.
        /// <summary> Initializes a new instance of <see cref="FrontDoor.FrontDoorExperimentData"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="tags"> The tags. </param>
        /// <param name="location"> The location. </param>
        /// <param name="description"> The description of the details or intents of the Experiment. </param>
        /// <param name="experimentEndpointA"> The endpoint A of an experiment. </param>
        /// <param name="experimentEndpointB"> The endpoint B of an experiment. </param>
        /// <param name="enabledState"> The state of the Experiment. </param>
        /// <param name="resourceState"> Resource status. </param>
        /// <param name="status"> The description of Experiment status from the server side. </param>
        /// <param name="scriptFileUri"> The uri to the Script used in the Experiment. </param>
        /// <returns> A new <see cref="FrontDoor.FrontDoorExperimentData"/> instance for mocking. </returns>
        public static FrontDoorExperimentData FrontDoorExperimentData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, string description = default, FrontDoorExperimentEndpointProperties experimentEndpointA = default, FrontDoorExperimentEndpointProperties experimentEndpointB = default, FrontDoorExperimentState? enabledState = default, NetworkExperimentResourceState? resourceState = default, string status = default, Uri scriptFileUri = default)
        {
            return new FrontDoorExperimentData(
                id,
                name,
                resourceType,
                systemData,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                description is null && experimentEndpointA is null && experimentEndpointB is null && enabledState is null && resourceState is null && status is null && scriptFileUri is null ? default : new ExperimentProperties(
                    description,
                    experimentEndpointA,
                    experimentEndpointB,
                    enabledState,
                    resourceState,
                    status,
                    scriptFileUri,
                    default),
                default);
        }

        // Primary factory overload that preserves TrackedResourceData fields (id, name, resourceType,
        // systemData, tags, location) and optional parameter defaults from 1.4.2.
        /// <summary> Initializes a new instance of <see cref="FrontDoor.FrontDoorWebApplicationFirewallPolicyData"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="tags"> The tags. </param>
        /// <param name="location"> The location. </param>
        /// <param name="policySettings"> Describes settings for the policy. </param>
        /// <param name="frontendEndpointLinks"> Describes Frontend Endpoints associated with this Web Application Firewall policy. </param>
        /// <param name="routingRuleLinks"> Describes Routing Rules associated with this Web Application Firewall policy. </param>
        /// <param name="securityPolicyLinks"> Describes Security Policy associated with this Web Application Firewall policy. </param>
        /// <param name="provisioningState"> Provisioning state of the policy. </param>
        /// <param name="resourceState"> Resource status of the policy. </param>
        /// <param name="rules"> List of rules. </param>
        /// <param name="managedRuleSets"> List of rule sets. </param>
        /// <param name="exceptions"> List of exceptions. </param>
        /// <param name="eTag"> Gets a unique read-only string that changes whenever the resource is updated. </param>
        /// <param name="skuName"> Name of the pricing tier. </param>
        /// <returns> A new <see cref="FrontDoor.FrontDoorWebApplicationFirewallPolicyData"/> instance for mocking. </returns>
        public static FrontDoorWebApplicationFirewallPolicyData FrontDoorWebApplicationFirewallPolicyData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, FrontDoorWebApplicationFirewallPolicySettings policySettings = default, IEnumerable<SubResource> frontendEndpointLinks = default, IEnumerable<SubResource> routingRuleLinks = default, IEnumerable<SubResource> securityPolicyLinks = default, string provisioningState = default, FrontDoorWebApplicationFirewallPolicyResourceState? resourceState = default, IEnumerable<WebApplicationCustomRule> rules = default, IEnumerable<ManagedRuleSet> managedRuleSets = default, IEnumerable<FrontDoorManagedRuleSetException> exceptions = default, ETag? eTag = default, FrontDoorSkuName? skuName = default)
        {
            return new FrontDoorWebApplicationFirewallPolicyData(
                id,
                name,
                resourceType,
                systemData,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                policySettings is null && rules is null && managedRuleSets is null && exceptions is null && frontendEndpointLinks is null && routingRuleLinks is null && securityPolicyLinks is null && provisioningState is null && resourceState is null ? default : new WebApplicationFirewallPolicyProperties(
                    policySettings,
                    rules is null ? default : new CustomRuleList((rules ?? new ChangeTrackingList<WebApplicationCustomRule>()).ToList(), default),
                    managedRuleSets is null && exceptions is null ? default : new ManagedRuleSetList((managedRuleSets ?? new ChangeTrackingList<ManagedRuleSet>()).ToList(), exceptions is null ? default : new ManagedRuleSetExceptionList((exceptions ?? new ChangeTrackingList<FrontDoorManagedRuleSetException>()).ToList(), default), default),
                    (frontendEndpointLinks ?? new ChangeTrackingList<SubResource>()).ToList(),
                    (routingRuleLinks ?? new ChangeTrackingList<SubResource>()).ToList(),
                    (securityPolicyLinks ?? new ChangeTrackingList<SubResource>()).ToList(),
                    provisioningState,
                    resourceState,
                    default),
                eTag,
                skuName is null ? default : new FrontDoorSku(skuName, default),
                default);
        }

        // Compatibility shim for the legacy 16-parameter etag-first overload shipped in 1.4.2. Preserves
        // optional defaults for callers naming etag:, with [OverloadResolutionPriority(-1)] so partial calls
        // naming only shared parameters bind unambiguously to the 17-parameter primary overload.
        /// <summary> Initializes a new instance of <see cref="FrontDoor.FrontDoorWebApplicationFirewallPolicyData"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="tags"> The tags. </param>
        /// <param name="location"> The location. </param>
        /// <param name="etag"> Gets a unique read-only string that changes whenever the resource is updated. </param>
        /// <param name="skuName"> Name of the pricing tier. </param>
        /// <param name="policySettings"> Describes settings for the policy. </param>
        /// <param name="rules"> List of rules. </param>
        /// <param name="managedRuleSets"> List of rule sets. </param>
        /// <param name="frontendEndpointLinks"> Describes Frontend Endpoints associated with this Web Application Firewall policy. </param>
        /// <param name="routingRuleLinks"> Describes Routing Rules associated with this Web Application Firewall policy. </param>
        /// <param name="securityPolicyLinks"> Describes Security Policy associated with this Web Application Firewall policy. </param>
        /// <param name="provisioningState"> Provisioning state of the policy. </param>
        /// <param name="resourceState"> Resource status of the policy. </param>
        /// <returns> A new <see cref="FrontDoor.FrontDoorWebApplicationFirewallPolicyData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [OverloadResolutionPriority(-1)]
        public static FrontDoorWebApplicationFirewallPolicyData FrontDoorWebApplicationFirewallPolicyData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, ETag? etag = default, FrontDoorSkuName? skuName = default, FrontDoorWebApplicationFirewallPolicySettings policySettings = default, IEnumerable<WebApplicationCustomRule> rules = default, IEnumerable<ManagedRuleSet> managedRuleSets = default, IEnumerable<SubResource> frontendEndpointLinks = default, IEnumerable<SubResource> routingRuleLinks = default, IEnumerable<SubResource> securityPolicyLinks = default, string provisioningState = default, FrontDoorWebApplicationFirewallPolicyResourceState? resourceState = default)
            => FrontDoorWebApplicationFirewallPolicyData(id, name, resourceType, systemData, tags, location, policySettings, frontendEndpointLinks, routingRuleLinks, securityPolicyLinks, provisioningState, resourceState, rules, managedRuleSets, exceptions: default, eTag: etag, skuName: skuName);

        // Primary factory overload that preserves TrackedResourceData fields (id, name, resourceType,
        // systemData, tags, location) and optional parameter defaults from 1.4.2.
        /// <summary> Initializes a new instance of <see cref="FrontDoor.FrontDoorNetworkExperimentProfileData"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="tags"> The tags. </param>
        /// <param name="location"> The location. </param>
        /// <param name="resourceState"> Resource status. </param>
        /// <param name="enabledState"> The state of the Experiment. </param>
        /// <param name="eTag"> Gets a unique read-only string that changes whenever the resource is updated. </param>
        /// <returns> A new <see cref="FrontDoor.FrontDoorNetworkExperimentProfileData"/> instance for mocking. </returns>
        public static FrontDoorNetworkExperimentProfileData FrontDoorNetworkExperimentProfileData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, NetworkExperimentResourceState? resourceState = default, FrontDoorExperimentState? enabledState = default, ETag? eTag = default)
        {
            return new FrontDoorNetworkExperimentProfileData(
                id,
                name,
                resourceType,
                systemData,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                resourceState is null && enabledState is null ? default : new ProfileProperties(resourceState, enabledState, default),
                eTag,
                default);
        }

        // Compatibility shim for the legacy 9-parameter etag-first overload shipped in 1.4.2. Preserves
        // optional defaults for callers naming etag:, with [OverloadResolutionPriority(-1)] so partial calls
        // naming only shared parameters bind unambiguously to the primary overload above.
        /// <summary> Initializes a new instance of <see cref="FrontDoor.FrontDoorNetworkExperimentProfileData"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="tags"> The tags. </param>
        /// <param name="location"> The location. </param>
        /// <param name="etag"> Gets a unique read-only string that changes whenever the resource is updated. </param>
        /// <param name="resourceState"> Resource status. </param>
        /// <param name="enabledState"> The state of the Experiment. </param>
        /// <returns> A new <see cref="FrontDoor.FrontDoorNetworkExperimentProfileData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [OverloadResolutionPriority(-1)]
        public static FrontDoorNetworkExperimentProfileData FrontDoorNetworkExperimentProfileData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, ETag? etag = default, NetworkExperimentResourceState? resourceState = default, FrontDoorExperimentState? enabledState = default)
            => FrontDoorNetworkExperimentProfileData(id, name, resourceType, systemData, tags, location, resourceState, enabledState, eTag: etag);

        // Primary factory overload that preserves TrackedResourceData fields (id, name, resourceType,
        // systemData, tags, location) and optional parameter defaults from 1.4.2.
        /// <summary> Initializes a new instance of <see cref="Models.PreconfiguredEndpoint"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="tags"> The tags. </param>
        /// <param name="location"> The location. </param>
        /// <param name="description"> The description of the endpoint. </param>
        /// <param name="endpoint"> The endpoint that is preconfigured. </param>
        /// <param name="endpointType"> The type of endpoint. </param>
        /// <param name="backend"> The preconfigured endpoint backend. </param>
        /// <returns> A new <see cref="Models.PreconfiguredEndpoint"/> instance for mocking. </returns>
        public static PreconfiguredEndpoint PreconfiguredEndpoint(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, string description = default, string endpoint = default, FrontDoorEndpointType? endpointType = default, string backend = default)
        {
            return new PreconfiguredEndpoint(
                id,
                name,
                resourceType,
                systemData,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                description is null && endpoint is null && endpointType is null && backend is null ? default : new PreconfiguredEndpointProperties(description, endpoint, endpointType, backend, default),
                default);
        }

        // Primary factory overload that preserves TrackedResourceData fields (id, name, resourceType,
        // systemData, tags, location), optional parameter defaults, and startOn/endOn forwarding from 1.4.2.
        /// <summary> Initializes a new instance of <see cref="Models.LatencyScorecard"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="tags"> The tags. </param>
        /// <param name="location"> The location. </param>
        /// <param name="latencyScorecardId"> The unique identifier of the Latency Scorecard. </param>
        /// <param name="latencyScorecardName"> The name of the Latency Scorecard. </param>
        /// <param name="description"> The description of the Latency Scorecard. </param>
        /// <param name="scorecardEndpointA"> The A endpoint in the scorecard. </param>
        /// <param name="scorecardEndpointB"> The B endpoint in the scorecard. </param>
        /// <param name="startOn"> The start time of the Latency Scorecard in UTC. </param>
        /// <param name="endOn"> The end time of the Latency Scorecard in UTC. </param>
        /// <param name="country"> The country associated with the Latency Scorecard. Values are country ISO codes as specified here- https://www.iso.org/iso-3166-country-codes.html. </param>
        /// <param name="latencyMetrics"> The latency metrics of the Latency Scorecard. </param>
        /// <returns> A new <see cref="Models.LatencyScorecard"/> instance for mocking. </returns>
        public static LatencyScorecard LatencyScorecard(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, string latencyScorecardId = default, string latencyScorecardName = default, string description = default, Uri scorecardEndpointA = default, Uri scorecardEndpointB = default, DateTimeOffset? startOn = default, DateTimeOffset? endOn = default, string country = default, IEnumerable<LatencyMetric> latencyMetrics = default)
        {
            return new LatencyScorecard(
                id,
                name,
                resourceType,
                systemData,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                latencyScorecardId is null && latencyScorecardName is null && description is null && scorecardEndpointA is null && scorecardEndpointB is null && startOn is null && endOn is null && country is null && latencyMetrics is null ? default : new LatencyScorecardProperties(
                    latencyScorecardId,
                    latencyScorecardName,
                    description,
                    scorecardEndpointA,
                    scorecardEndpointB,
                    startOn,
                    endOn,
                    country,
                    (latencyMetrics ?? new ChangeTrackingList<LatencyMetric>()).ToList(),
                    default),
                default);
        }

        // Primary factory overload that preserves TrackedResourceData fields (id, name, resourceType,
        // systemData, tags, location), optional parameter defaults, and startOn/endOn forwarding from 1.4.2.
        /// <summary> Initializes a new instance of <see cref="Models.FrontDoorTimeSeriesInfo"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="tags"> The tags. </param>
        /// <param name="location"> The location. </param>
        /// <param name="endpoint"> The endpoint associated with the Timeseries data point. </param>
        /// <param name="startOn"> The start DateTime of the Timeseries in UTC. </param>
        /// <param name="endOn"> The end DateTime of the Timeseries in UTC. </param>
        /// <param name="aggregationInterval"> The aggregation interval of the Timeseries. </param>
        /// <param name="timeSeriesType"> The type of Timeseries. </param>
        /// <param name="country"> The country associated with the Timeseries. Values are country ISO codes as specified here- https://www.iso.org/iso-3166-country-codes.html. </param>
        /// <param name="timeSeriesData"> The set of data points for the timeseries. </param>
        /// <returns> A new <see cref="Models.FrontDoorTimeSeriesInfo"/> instance for mocking. </returns>
        public static FrontDoorTimeSeriesInfo FrontDoorTimeSeriesInfo(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, Uri endpoint = default, DateTimeOffset? startOn = default, DateTimeOffset? endOn = default, FrontDoorTimeSeriesInfoAggregationInterval? aggregationInterval = default, FrontDoorTimeSeriesType? timeSeriesType = default, string country = default, IEnumerable<FrontDoorTimeSeriesDataPoint> timeSeriesData = default)
        {
            return new FrontDoorTimeSeriesInfo(
                id,
                name,
                resourceType,
                systemData,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                endpoint is null && startOn is null && endOn is null && aggregationInterval is null && timeSeriesType is null && country is null && timeSeriesData is null ? default : new TimeseriesProperties(
                    endpoint,
                    startOn,
                    endOn,
                    aggregationInterval,
                    timeSeriesType,
                    country,
                    (timeSeriesData ?? new ChangeTrackingList<FrontDoorTimeSeriesDataPoint>()).ToList(),
                    default),
                default);
        }

        // Primary factory overload that preserves TrackedResourceData fields (id, name, resourceType,
        // systemData, tags, location) alongside the new displayName and status properties.
        /// <summary> Initializes a new instance of <see cref="Models.ManagedRuleSetDefinition"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="tags"> The tags. </param>
        /// <param name="location"> The location. </param>
        /// <param name="provisioningState"> Provisioning state of the managed rule set. </param>
        /// <param name="ruleSetId"> Id of the managed rule set. </param>
        /// <param name="ruleSetType"> Type of the managed rule set. </param>
        /// <param name="ruleSetVersion"> Version of the managed rule set type. </param>
        /// <param name="ruleGroups"> Rule groups of the managed rule set. </param>
        /// <param name="displayName"> Human-readable display name for the managed rule set version (e.g., 'Default Ruleset 2.2 (Latest, Recommended)'). </param>
        /// <param name="status"> Describes the lifecycle status of the managed rule set version. </param>
        /// <returns> A new <see cref="Models.ManagedRuleSetDefinition"/> instance for mocking. </returns>
        public static ManagedRuleSetDefinition ManagedRuleSetDefinition(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, string provisioningState = default, string ruleSetId = default, string ruleSetType = default, string ruleSetVersion = default, IEnumerable<ManagedRuleGroupDefinition> ruleGroups = default, string displayName = default, ManagedRuleSetStatus? status = default)
        {
            return new ManagedRuleSetDefinition(
                id,
                name,
                resourceType,
                systemData,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                provisioningState is null && ruleSetId is null && ruleSetType is null && ruleSetVersion is null && ruleGroups is null && displayName is null && status is null ? default : new ManagedRuleSetDefinitionProperties(
                    provisioningState,
                    ruleSetId,
                    ruleSetType,
                    ruleSetVersion,
                    (ruleGroups ?? new ChangeTrackingList<ManagedRuleGroupDefinition>()).ToList(),
                    displayName,
                    status,
                    default),
                default);
        }

        // Binary-compatibility shim for the shipped 1.4.2 11-parameter overload. Kept without default values
        // so partial-argument calls bind unambiguously to the 13-parameter primary overload above.
        /// <summary> Initializes a new instance of <see cref="Models.ManagedRuleSetDefinition"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="tags"> The tags. </param>
        /// <param name="location"> The location. </param>
        /// <param name="provisioningState"> Provisioning state of the managed rule set. </param>
        /// <param name="ruleSetId"> Id of the managed rule set. </param>
        /// <param name="ruleSetType"> Type of the managed rule set. </param>
        /// <param name="ruleSetVersion"> Version of the managed rule set type. </param>
        /// <param name="ruleGroups"> Rule groups of the managed rule set. </param>
        /// <returns> A new <see cref="Models.ManagedRuleSetDefinition"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static ManagedRuleSetDefinition ManagedRuleSetDefinition(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, IDictionary<string, string> tags, AzureLocation location, string provisioningState, string ruleSetId, string ruleSetType, string ruleSetVersion, IEnumerable<ManagedRuleGroupDefinition> ruleGroups)
            => ManagedRuleSetDefinition(id, name, resourceType, systemData, tags, location, provisioningState, ruleSetId, ruleSetType, ruleSetVersion, ruleGroups, displayName: default, status: default);
    }
}
