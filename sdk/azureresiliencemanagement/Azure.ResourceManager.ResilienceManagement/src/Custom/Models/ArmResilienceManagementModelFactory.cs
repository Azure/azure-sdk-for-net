// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.ComponentModel;
using Azure.Core;

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    public static partial class ArmResilienceManagementModelFactory
    {
        // Preserve the flattened factory API without coupling the two shared wire-model instances.
        /// <summary> Definition of goals data in unified resilience item. </summary>
        /// <param name="assignmentId"> Arm id of the goal assignment. </param>
        /// <param name="isZonalResiliencyRequired"> Whether zonal resiliency is required. </param>
        /// <param name="isRegionalResiliencyRequired"> Whether regional resiliency is required. </param>
        /// <returns> A new <see cref="Models.ResilienceManagementGoalsInfo"/> instance for mocking. </returns>
        public static ResilienceManagementGoalsInfo ResilienceManagementGoalsInfo(ResourceIdentifier assignmentId = default, bool? isZonalResiliencyRequired = default, bool? isRegionalResiliencyRequired = default)
        {
            return new ResilienceManagementGoalsInfo(
                assignmentId,
                isZonalResiliencyRequired.HasValue ? new UnifiedResilienceItemGoalRequirement(isZonalResiliencyRequired.Value) : null,
                isRegionalResiliencyRequired.HasValue ? new UnifiedResilienceItemGoalRequirement(isRegionalResiliencyRequired.Value) : null,
                default);
        }

        // Retain the exact GA signature, including its absent regional requirement.
        /// <summary> Definition of goals data in unified resilience item. </summary>
        /// <param name="assignmentId"> Arm id of the goal assignment. </param>
        /// <param name="isZonalResiliencyRequired"> Whether zonal resiliency is required. </param>
        /// <returns> A new <see cref="Models.ResilienceManagementGoalsInfo"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static ResilienceManagementGoalsInfo ResilienceManagementGoalsInfo(ResourceIdentifier assignmentId, bool? isZonalResiliencyRequired)
        {
            return ResilienceManagementGoalsInfo(assignmentId, isZonalResiliencyRequired, default);
        }

        // The generated compatibility overload constructs the abstract base instead of the unknown subtype.
        /// <summary> Properties of the Resiliency Drill Resource. </summary>
        /// <param name="resourceId"> ARM Id of the underlying resource. </param>
        /// <param name="resourceType"> Type of the Drill resource. </param>
        /// <param name="activeLocations"> Active location and zones of the Azure resource. </param>
        /// <param name="recoveryLocations"> List of recovery locations and zones of the Azure resource. </param>
        /// <param name="inclusionState"> Inclusion State of the Drill resource in Drill. </param>
        /// <param name="recoveryPlanInclusionState"> Inclusion State of the Drill resource in Recovery Plan. </param>
        /// <param name="recoveryPlanExclusionReason"> Exclusion reason of the Drill resource in Recovery Plan. </param>
        /// <param name="resourceProtectionSolutionType"> Protection Solution Type of the Drill resource. </param>
        /// <param name="readinessState"> Readiness State of the Drill resource. </param>
        /// <param name="faultState"> Fault State of the Drill resource. </param>
        /// <param name="faultProperties"> Fault Properties. </param>
        /// <param name="forceInclusionState"> ForceInclusion status for this resource. Has the customer forceIncluded it?. </param>
        /// <param name="attentionReason"> Attention reason if the Status is 'NeedsAttention'. </param>
        /// <param name="advisorRecommendationTypeId"> Recommendation Type Id for the recommendation. </param>
        /// <param name="rbacAssignmentError"> Last RBAC assignment error, if any. </param>
        /// <param name="monitoringRbacAssignmentError"> Monitoring RBAC assignment error, if any. </param>
        /// <param name="provisioningState"> Provisioning state. </param>
        /// <param name="drillType"> The discriminator for the Drill Resource object hierarchy. </param>
        /// <returns> A new <see cref="Models.DrillResourceProperties"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static DrillResourceProperties DrillResourceProperties(ResourceIdentifier resourceId, ResourceType resourceType, IEnumerable<string> activeLocations, IEnumerable<string> recoveryLocations, DrillResourceInclusionState? inclusionState, ResourceInclusionState? recoveryPlanInclusionState, RecoveryPlanExclusionReason? recoveryPlanExclusionReason, ResourceProtectionSolutionType? resourceProtectionSolutionType, DrillResourceReadinessState? readinessState, DrillResourceFaultState? faultState, FaultProperties faultProperties, DrillResourceForceInclusionState? forceInclusionState, DrillResourceAttentionReason attentionReason, string advisorRecommendationTypeId, ResilienceManagementErrorDetail rbacAssignmentError, ResilienceManagementErrorDetail monitoringRbacAssignmentError, ResilienceManagementProvisioningState? provisioningState, string drillType)
        {
            return DrillResourceProperties(
                resourceId,
                resourceType,
                activeLocations,
                recoveryLocations,
                inclusionState,
                recoveryPlanInclusionState,
                recoveryPlanExclusionReason,
                resourceProtectionSolutionType,
                readinessState,
                faultState,
                faultProperties,
                forceInclusionState,
                attentionReason,
                advisorRecommendationTypeId,
                rbacAssignmentError,
                monitoringRbacAssignmentError,
                provisioningState,
                drillType,
                faultEligibility: default,
                faultIneligibleReason: default);
        }
    }
}
