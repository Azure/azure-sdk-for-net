// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;
using Azure.Core;
using Azure.ResourceManager.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.CloudHealth.Models
{
    // Keep the GA signatures and defaults; competing new-shape overloads make existing default/null calls ambiguous.
    [CodeGenSuppress("HealthModelData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(HealthModelProperties), typeof(ManagedServiceIdentity))]
    [CodeGenSuppress("HealthModelData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(HealthModelProvisioningState?), typeof(ManagedServiceIdentity))]
    [CodeGenSuppress("HealthModelResourceSignals", typeof(string), typeof(ResourceIdentifier), typeof(string), typeof(IEnumerable<HealthModelResourceMetricSignal>), typeof(PlatformSignals))]
    [CodeGenSuppress("HealthModelResourceSignals", typeof(string), typeof(ResourceIdentifier), typeof(string), typeof(IEnumerable<HealthModelResourceMetricSignal>), typeof(ResourceHealthSignal))]
    [CodeGenSuppress("ResourceHealthSignal", typeof(ResourceHealthAvailabilityStateSignalBehavior?), typeof(string), typeof(ResourceHealthSignalStatus))]
    [CodeGenSuppress("HealthModelDiscoveryRuleProperties", typeof(HealthModelProvisioningState?), typeof(string), typeof(string), typeof(HealthModelDiscoveryRuleRelationshipDiscoveryBehavior), typeof(HealthModelDiscoveryRuleRecommendedSignalsBehavior), typeof(HealthModelDiscoveryRuleSpecification), typeof(PlatformSignals), typeof(HealthModelDiscoveryError), typeof(string))]
    [CodeGenSuppress("HealthModelDiscoveryRuleProperties", typeof(HealthModelProvisioningState?), typeof(string), typeof(string), typeof(HealthModelDiscoveryRuleRelationshipDiscoveryBehavior), typeof(HealthModelDiscoveryRuleRecommendedSignalsBehavior), typeof(HealthModelDiscoveryRuleSpecification), typeof(ResourceHealthAvailabilityStateSignalBehavior?), typeof(HealthModelDiscoveryError), typeof(string))]
    public static partial class ArmCloudHealthModelFactory
    {
        /// <summary> Creates a health model resource for mocking. </summary>
        /// <param name="id"> The resource identifier. </param>
        /// <param name="name"> The resource name. </param>
        /// <param name="resourceType"> The resource type. </param>
        /// <param name="systemData"> The resource metadata. </param>
        /// <param name="tags"> The resource tags. </param>
        /// <param name="location"> The resource location. </param>
        /// <param name="healthModelProvisioningState"> The status of the last operation. </param>
        /// <param name="identity"> The managed service identities. </param>
        /// <returns> A health model resource. </returns>
        public static HealthModelData HealthModelData(
            ResourceIdentifier id = default,
            string name = default,
            ResourceType resourceType = default,
            SystemData systemData = default,
            IDictionary<string, string> tags = default,
            AzureLocation location = default,
            HealthModelProvisioningState? healthModelProvisioningState = default,
            ManagedServiceIdentity identity = default)
        {
            return new HealthModelData(
                id, name, resourceType, systemData, tags ?? new ChangeTrackingDictionary<string, string>(), location,
                healthModelProvisioningState.HasValue ? HealthModelProperties(provisioningState: healthModelProvisioningState) : null,
                identity, default);
        }

        /// <summary> Creates an Azure resource signal group for mocking. </summary>
        /// <param name="authenticationSetting"> The authentication setting name. </param>
        /// <param name="azureResourceId"> The Azure resource identifier. </param>
        /// <param name="azureResourceKind"> The Azure resource kind. </param>
        /// <param name="signals"> The resource metric signals. </param>
        /// <param name="resourceHealth"> The Azure Resource Health signal. </param>
        /// <returns> An Azure resource signal group. </returns>
        public static HealthModelResourceSignals HealthModelResourceSignals(
            string authenticationSetting = default,
            ResourceIdentifier azureResourceId = default,
            string azureResourceKind = default,
            IEnumerable<HealthModelResourceMetricSignal> signals = default,
            ResourceHealthSignal resourceHealth = default)
        {
            return new HealthModelResourceSignals(
                authenticationSetting, azureResourceId, azureResourceKind,
                (signals ?? new ChangeTrackingList<HealthModelResourceMetricSignal>()).ToList(), default, default)
            {
                ResourceHealth = resourceHealth
            };
        }

        /// <summary> Creates an Azure Resource Health signal for mocking. </summary>
        /// <param name="enabled"> The automatic signal assignment policy. </param>
        /// <param name="signalName"> The system-assigned signal name. </param>
        /// <param name="status"> The signal status. </param>
        /// <returns> An Azure Resource Health signal. </returns>
        public static ResourceHealthSignal ResourceHealthSignal(
            ResourceHealthAvailabilityStateSignalBehavior? enabled = default,
            string signalName = default,
            ResourceHealthSignalStatus status = default)
        {
            return new ResourceHealthSignal(default, signalName, status, default) { Enabled = enabled };
        }

        /// <summary> Creates discovery rule properties for mocking. </summary>
        /// <param name="provisioningState"> The status of the last operation. </param>
        /// <param name="displayName"> The display name. </param>
        /// <param name="authenticationSetting"> The authentication setting name. </param>
        /// <param name="discoverRelationships"> The relationship discovery policy. </param>
        /// <param name="addRecommendedSignals"> The recommended signal policy. </param>
        /// <param name="specification"> The discovery rule specification. </param>
        /// <param name="addResourceHealthSignal"> The Azure Resource Health signal assignment policy. </param>
        /// <param name="error"> The discovery error. </param>
        /// <param name="entityName"> The discovered entity name. </param>
        /// <returns> Discovery rule properties. </returns>
        public static HealthModelDiscoveryRuleProperties HealthModelDiscoveryRuleProperties(
            HealthModelProvisioningState? provisioningState = default,
            string displayName = default,
            string authenticationSetting = default,
            HealthModelDiscoveryRuleRelationshipDiscoveryBehavior discoverRelationships = default,
            HealthModelDiscoveryRuleRecommendedSignalsBehavior addRecommendedSignals = default,
            HealthModelDiscoveryRuleSpecification specification = default,
            ResourceHealthAvailabilityStateSignalBehavior? addResourceHealthSignal = default,
            HealthModelDiscoveryError error = default,
            string entityName = default)
        {
            return new HealthModelDiscoveryRuleProperties(
                provisioningState, displayName, authenticationSetting, discoverRelationships,
                addRecommendedSignals, specification, default, error, entityName, default)
            {
                AddResourceHealthSignal = addResourceHealthSignal
            };
        }
    }
}
