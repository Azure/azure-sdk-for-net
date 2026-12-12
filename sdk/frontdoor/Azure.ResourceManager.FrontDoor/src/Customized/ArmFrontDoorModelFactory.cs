// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Azure.Core;
using Azure.ResourceManager.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.FrontDoor.Models
{
    // ManagedRuleSetDefinition restores TrackedResourceData inheritance in custom code, so the generated
    // 7-parameter factory overload omits resource identity fields and the generated 11-parameter back-compat
    // shim drops them. Suppress the generated 7-parameter overload and provide a primary 13-parameter
    // overload with TrackedResourceData fields plus a default-free 11-parameter back-compat shim.
    [CodeGenSuppress("ManagedRuleSetDefinition", typeof(string), typeof(string), typeof(string), typeof(string), typeof(IEnumerable<ManagedRuleGroupDefinition>), typeof(string), typeof(ManagedRuleSetStatus?))]
    public static partial class ArmFrontDoorModelFactory
    {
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
