// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    // Workaround for https://github.com/Azure/typespec-azure/issues/6491
    // and https://github.com/microsoft/typespec/issues/12905:
    // suppress the generated factory overloads that expose a redundant string workloadType parameter and
    // provide clean overloads that bind each subtype's fixed WorkloadType discriminator, matching VmRecoveryConfig
    // and FileShareRecoveryConfig.
    // Remove the database suppressions and factories after a generator upgrade binds each leaf's fixed discriminator.
    [CodeGenSuppress(nameof(SqlDatabaseInAzureVmRecoveryConfig), typeof(string), typeof(RecoveryType?), typeof(string), typeof(string), typeof(ResourceIdentifier), typeof(ResourceIdentifier), typeof(DatabaseOverwriteOption?), typeof(string), typeof(bool?))]
    [CodeGenSuppress(nameof(SapHanaInAzureVmRecoveryConfig), typeof(string), typeof(RecoveryType?), typeof(string), typeof(string), typeof(ResourceIdentifier), typeof(ResourceIdentifier), typeof(DatabaseOverwriteOption?), typeof(string))]
    [CodeGenSuppress(nameof(SapAseInAzureVmRecoveryConfig), typeof(string), typeof(RecoveryType?), typeof(string), typeof(string), typeof(ResourceIdentifier), typeof(ResourceIdentifier), typeof(DatabaseOverwriteOption?), typeof(string))]
    [CodeGenSuppress(nameof(OracleInAzureVmRecoveryConfig), typeof(string), typeof(RecoveryType?), typeof(string), typeof(string), typeof(ResourceIdentifier), typeof(ResourceIdentifier), typeof(DatabaseOverwriteOption?), typeof(string))]
    // Keep the GA optional factories unambiguous until https://github.com/Azure/azure-sdk-for-net/issues/65616 is fixed.
    [CodeGenSuppress(nameof(ResilienceManagementGoalsInfo), typeof(ResourceIdentifier), typeof(UnifiedResilienceItemGoalRequirement), typeof(UnifiedResilienceItemGoalRequirement))]
    [CodeGenSuppress(nameof(UnifiedResilienceItemProperties), typeof(ResilienceManagementProvisioningState?), typeof(ResilienceManagementGoalsInfo), typeof(UnifiedResilienceItemResiliencyPosture), typeof(UnifiedResilienceItemBillingInfo), typeof(DateTimeOffset))]
    public static partial class ArmResilienceManagementModelFactory
    {
        // Retain the exact GA signature, including its absent regional requirement.
        /// <summary> Definition of goals data in unified resilience item. </summary>
        /// <param name="assignmentId"> Arm id of the goal assignment. </param>
        /// <param name="isZonalResiliencyRequired"> Whether zonal resiliency is required. </param>
        /// <returns> A new <see cref="Models.ResilienceManagementGoalsInfo"/> instance for mocking. </returns>
        public static ResilienceManagementGoalsInfo ResilienceManagementGoalsInfo(ResourceIdentifier assignmentId = default, bool? isZonalResiliencyRequired = default)
        {
            return new ResilienceManagementGoalsInfo(
                assignmentId,
                isZonalResiliencyRequired.HasValue ? new UnifiedResilienceItemGoalRequirement(isZonalResiliencyRequired.Value) : null,
                null,
                default);
        }

        // A distinct factory name preserves GA optional calls while allowing independent zonal and regional requirements.
        /// <summary> Definition of goals data in unified resilience item. </summary>
        /// <param name="assignmentId"> Arm id of the goal assignment. </param>
        /// <param name="zonalResiliency"> Zonal resiliency goal copied from the goal assignment. </param>
        /// <param name="regionalResiliency"> Regional resiliency goal copied from the goal assignment. </param>
        /// <returns> A new <see cref="Models.ResilienceManagementGoalsInfo"/> instance for mocking. </returns>
        public static ResilienceManagementGoalsInfo ResilienceManagementGoalsInfoWithRequirements(
            ResourceIdentifier assignmentId = default,
            UnifiedResilienceItemGoalRequirement zonalResiliency = default,
            UnifiedResilienceItemGoalRequirement regionalResiliency = default)
        {
            return new ResilienceManagementGoalsInfo(assignmentId, zonalResiliency, regionalResiliency, default);
        }

        // Preserve the GA parameter type and optional defaults rather than competing with the new full-posture factory.
        /// <summary> Definition of unified resilience item property. </summary>
        /// <param name="provisioningState"> Provisioning state. </param>
        /// <param name="goals"> Computed and copied data of resilience goals. </param>
        /// <param name="zonalResiliency"> The zonal resiliency section of the resiliency posture. </param>
        /// <param name="billingInfo"> Usage plan and enrollment billing information for the service group. </param>
        /// <param name="lastModifiedOn"> Last modified time of the unified resilience item. </param>
        /// <returns> A new <see cref="Models.UnifiedResilienceItemProperties"/> instance for mocking. </returns>
        public static UnifiedResilienceItemProperties UnifiedResilienceItemProperties(
            ResilienceManagementProvisioningState? provisioningState = default,
            ResilienceManagementGoalsInfo goals = default,
            UnifiedResilienceItemZonalResiliencyPosture zonalResiliency = default,
            UnifiedResilienceItemBillingInfo billingInfo = default,
            DateTimeOffset lastModifiedOn = default)
        {
            return UnifiedResilienceItemPropertiesWithResiliencyPosture(
                provisioningState,
                goals,
                zonalResiliency is null ? null : new UnifiedResilienceItemResiliencyPosture(zonalResiliency, default, default),
                billingInfo,
                lastModifiedOn);
        }

        // A distinct factory name prevents null and default literals from binding ambiguously to the GA zonal factory.
        /// <summary> Definition of unified resilience item property. </summary>
        /// <param name="provisioningState"> Provisioning state. </param>
        /// <param name="goals"> Computed and copied data of resilience goals. </param>
        /// <param name="resiliencyPosture"> Resiliency posture computed for the service group. </param>
        /// <param name="billingInfo"> Usage plan and enrollment billing information for the service group. </param>
        /// <param name="lastModifiedOn"> Last modified time of the unified resilience item. </param>
        /// <returns> A new <see cref="Models.UnifiedResilienceItemProperties"/> instance for mocking. </returns>
        public static UnifiedResilienceItemProperties UnifiedResilienceItemPropertiesWithResiliencyPosture(
            ResilienceManagementProvisioningState? provisioningState = default,
            ResilienceManagementGoalsInfo goals = default,
            UnifiedResilienceItemResiliencyPosture resiliencyPosture = default,
            UnifiedResilienceItemBillingInfo billingInfo = default,
            DateTimeOffset lastModifiedOn = default)
        {
            return new UnifiedResilienceItemProperties(provisioningState, goals, resiliencyPosture, billingInfo, lastModifiedOn, default);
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

        /// <summary> Recovery configuration for a SQL database in an Azure virtual machine. </summary>
        /// <param name="recoveryType"> The database recovery behavior. Defaults to recovery at an alternate location. </param>
        /// <param name="targetNamePrefix"> The prefix used when naming recovered databases. </param>
        /// <param name="targetDirectoryForFileRestore"> The target directory location for restoring a database as files. </param>
        /// <param name="targetVirtualMachineId"> The Azure resource identifier of the target virtual machine. </param>
        /// <param name="targetVaultId"> The Azure resource identifier of the target vault. </param>
        /// <param name="overwriteOption"> The behavior when the restore target already exists. </param>
        /// <param name="instanceName"> The target database instance name. </param>
        /// <param name="isNonRecoverable"> Indicates whether the database is left in the NORECOVERY state after restore. </param>
        /// <returns> A new <see cref="Models.SqlDatabaseInAzureVmRecoveryConfig"/> instance for mocking. </returns>
        public static SqlDatabaseInAzureVmRecoveryConfig SqlDatabaseInAzureVmRecoveryConfig(
            RecoveryType? recoveryType = default,
            string targetNamePrefix = default,
            string targetDirectoryForFileRestore = default,
            ResourceIdentifier targetVirtualMachineId = default,
            ResourceIdentifier targetVaultId = default,
            DatabaseOverwriteOption? overwriteOption = default,
            string instanceName = default,
            bool? isNonRecoverable = default)
        {
            return new SqlDatabaseInAzureVmRecoveryConfig(
                WorkloadType.SqlDatabaseInAzureVm,
                default,
                recoveryType,
                targetNamePrefix,
                targetDirectoryForFileRestore,
                targetVirtualMachineId,
                targetVaultId,
                overwriteOption,
                instanceName,
                isNonRecoverable);
        }

        /// <summary> Recovery configuration for an SAP HANA workload. </summary>
        /// <param name="recoveryType"> The database recovery behavior. Defaults to recovery at an alternate location. </param>
        /// <param name="targetNamePrefix"> The prefix used when naming recovered databases. </param>
        /// <param name="targetDirectoryForFileRestore"> The target directory location for restoring a database as files. </param>
        /// <param name="targetVirtualMachineId"> The Azure resource identifier of the target virtual machine. </param>
        /// <param name="targetVaultId"> The Azure resource identifier of the target vault. </param>
        /// <param name="overwriteOption"> The behavior when the restore target already exists. </param>
        /// <param name="instanceName"> The target database instance name. </param>
        /// <returns> A new <see cref="Models.SapHanaInAzureVmRecoveryConfig"/> instance for mocking. </returns>
        public static SapHanaInAzureVmRecoveryConfig SapHanaInAzureVmRecoveryConfig(
            RecoveryType? recoveryType = default,
            string targetNamePrefix = default,
            string targetDirectoryForFileRestore = default,
            ResourceIdentifier targetVirtualMachineId = default,
            ResourceIdentifier targetVaultId = default,
            DatabaseOverwriteOption? overwriteOption = default,
            string instanceName = default)
        {
            return new SapHanaInAzureVmRecoveryConfig(
                WorkloadType.SapHanaInAzureVm,
                default,
                recoveryType,
                targetNamePrefix,
                targetDirectoryForFileRestore,
                targetVirtualMachineId,
                targetVaultId,
                overwriteOption,
                instanceName);
        }

        /// <summary> Recovery configuration for an SAP ASE workload. </summary>
        /// <param name="recoveryType"> The database recovery behavior. Defaults to recovery at an alternate location. </param>
        /// <param name="targetNamePrefix"> The prefix used when naming recovered databases. </param>
        /// <param name="targetDirectoryForFileRestore"> The target directory location for restoring a database as files. </param>
        /// <param name="targetVirtualMachineId"> The Azure resource identifier of the target virtual machine. </param>
        /// <param name="targetVaultId"> The Azure resource identifier of the target vault. </param>
        /// <param name="overwriteOption"> The behavior when the restore target already exists. </param>
        /// <param name="instanceName"> The target database instance name. </param>
        /// <returns> A new <see cref="Models.SapAseInAzureVmRecoveryConfig"/> instance for mocking. </returns>
        public static SapAseInAzureVmRecoveryConfig SapAseInAzureVmRecoveryConfig(
            RecoveryType? recoveryType = default,
            string targetNamePrefix = default,
            string targetDirectoryForFileRestore = default,
            ResourceIdentifier targetVirtualMachineId = default,
            ResourceIdentifier targetVaultId = default,
            DatabaseOverwriteOption? overwriteOption = default,
            string instanceName = default)
        {
            return new SapAseInAzureVmRecoveryConfig(
                WorkloadType.SapAseInAzureVm,
                default,
                recoveryType,
                targetNamePrefix,
                targetDirectoryForFileRestore,
                targetVirtualMachineId,
                targetVaultId,
                overwriteOption,
                instanceName);
        }

        /// <summary> Recovery configuration for an Oracle workload. </summary>
        /// <param name="recoveryType"> The database recovery behavior. Defaults to recovery at an alternate location. </param>
        /// <param name="targetNamePrefix"> The prefix used when naming recovered databases. </param>
        /// <param name="targetDirectoryForFileRestore"> The target directory location for restoring a database as files. </param>
        /// <param name="targetVirtualMachineId"> The Azure resource identifier of the target virtual machine. </param>
        /// <param name="targetVaultId"> The Azure resource identifier of the target vault. </param>
        /// <param name="overwriteOption"> The behavior when the restore target already exists. </param>
        /// <param name="instanceName"> The target database instance name. </param>
        /// <returns> A new <see cref="Models.OracleInAzureVmRecoveryConfig"/> instance for mocking. </returns>
        public static OracleInAzureVmRecoveryConfig OracleInAzureVmRecoveryConfig(
            RecoveryType? recoveryType = default,
            string targetNamePrefix = default,
            string targetDirectoryForFileRestore = default,
            ResourceIdentifier targetVirtualMachineId = default,
            ResourceIdentifier targetVaultId = default,
            DatabaseOverwriteOption? overwriteOption = default,
            string instanceName = default)
        {
            return new OracleInAzureVmRecoveryConfig(
                WorkloadType.OracleInAzureVm,
                default,
                recoveryType,
                targetNamePrefix,
                targetDirectoryForFileRestore,
                targetVirtualMachineId,
                targetVaultId,
                overwriteOption,
                instanceName);
        }
    }
}
