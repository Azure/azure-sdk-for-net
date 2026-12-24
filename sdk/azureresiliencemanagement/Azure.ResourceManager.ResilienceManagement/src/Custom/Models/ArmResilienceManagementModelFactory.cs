// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;
using Azure.Core;
using Azure.ResourceManager.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    // Workaround for https://github.com/Azure/typespec-azure/issues/6491
    // and https://github.com/microsoft/typespec/issues/12905:
    // suppress the generated factory overloads that expose a redundant string workloadType parameter and
    // provide clean overloads that bind each subtype's fixed WorkloadType discriminator, matching VmRecoveryConfiguration
    // and FileShareRecoveryConfiguration.
    // Remove the database suppressions and factories after a generator upgrade binds each leaf's fixed discriminator.
    // The preview service added targetPhysicalPath. Match its complete factory signature;
    // the old suppression no longer matches and exposes an arbitrary workloadType argument.
    [CodeGenSuppress(nameof(SqlDatabaseInAzureVmRecoveryConfiguration), typeof(string), typeof(RecoveryType?), typeof(string), typeof(string), typeof(ResourceIdentifier), typeof(ResourceIdentifier), typeof(DatabaseOverwriteOption?), typeof(string), typeof(bool?), typeof(string))]
    [CodeGenSuppress(nameof(SapHanaInAzureVmRecoveryConfiguration), typeof(string), typeof(RecoveryType?), typeof(string), typeof(string), typeof(ResourceIdentifier), typeof(ResourceIdentifier), typeof(DatabaseOverwriteOption?), typeof(string))]
    [CodeGenSuppress(nameof(SapAseInAzureVmRecoveryConfiguration), typeof(string), typeof(RecoveryType?), typeof(string), typeof(string), typeof(ResourceIdentifier), typeof(ResourceIdentifier), typeof(DatabaseOverwriteOption?), typeof(string))]
    [CodeGenSuppress(nameof(OracleInAzureVmRecoveryConfiguration), typeof(string), typeof(RecoveryType?), typeof(string), typeof(string), typeof(ResourceIdentifier), typeof(ResourceIdentifier), typeof(DatabaseOverwriteOption?), typeof(string))]
    // Keep the GA optional factories unambiguous until https://github.com/Azure/azure-sdk-for-net/issues/65616 is fixed.
    [CodeGenSuppress(nameof(ResilienceManagementGoalsInfo), typeof(ResourceIdentifier), typeof(UnifiedResilienceItemGoalRequirement), typeof(UnifiedResilienceItemGoalRequirement))]
    [CodeGenSuppress(nameof(UnifiedResilienceItemProperties), typeof(ResilienceManagementProvisioningState?), typeof(ResilienceManagementGoalsInfo), typeof(UnifiedResilienceItemResiliencyPosture), typeof(UnifiedResilienceItemBillingInfo), typeof(DateTimeOffset))]
    [CodeGenSuppress(nameof(GoalAssignmentProperties), typeof(bool), typeof(bool?), typeof(RegionalObjectives), typeof(IEnumerable<ServiceLevelTarget>), typeof(ResilienceManagementProvisioningState?), typeof(ResponseError))]
    [CodeGenSuppress(nameof(GoalResourceProperties), typeof(ResourceIdentifier), typeof(GoalResourceResiliencyProperties), typeof(GoalResourceResiliencyProperties), typeof(ResilienceManagementProvisioningState?))]
    [CodeGenSuppress(nameof(RecoveryPlanProperties), typeof(ResilienceManagementProvisioningState?), typeof(RecoveryPlanType), typeof(RecoveryPlanState?), typeof(string), typeof(RecoveryGroupsSetting), typeof(RecoveryPlanResiliencyProperties), typeof(RecoveryPlanFailoverOperationStatus), typeof(RecoveryPlanOperationStatus), typeof(ResponseError))]
    [CodeGenSuppress(nameof(RecoveryResourceProperties), typeof(string), typeof(ResilienceManagementProvisioningState?), typeof(ResourceIdentifier), typeof(AzureLocation?), typeof(IEnumerable<string>), typeof(ResourceInclusionState?), typeof(IEnumerable<ResourceInclusionDisabledReason>), typeof(bool?), typeof(IEnumerable<string>), typeof(ResourceProtectionStatus?), typeof(IEnumerable<ResourceProtectionSolutionSettings>), typeof(ResourceProtectionSolutionType?), typeof(ResourceBaseProtectionSolutionSetting), typeof(string), typeof(ResilienceManagementAssociatedIdentity), typeof(ResponseError), typeof(RecoveryResourceResiliencyProperties))]
    [CodeGenSuppress(nameof(ResourceProtectionSolutionSettings), typeof(ResourceProtectionSolutionType?), typeof(ReplicationMode?), typeof(ResourceProtectionStatus?), typeof(ResourceIdentifier), typeof(AzureLocation?), typeof(IEnumerable<AzureLocation>), typeof(IEnumerable<string>), typeof(IEnumerable<string>), typeof(ResourceReplicationRole?), typeof(ResourceIdentifier), typeof(IEnumerable<ResourceIdentifier>), typeof(bool), typeof(RecoveryResourceFailoverState?), typeof(TestFailoverState?))]
    [CodeGenSuppress(nameof(ZonalDrillResourceProperties), typeof(ResourceIdentifier), typeof(ResourceType), typeof(IEnumerable<string>), typeof(IEnumerable<string>), typeof(DrillResourceInclusionState?), typeof(ResourceInclusionState?), typeof(RecoveryPlanExclusionReason?), typeof(ResourceProtectionSolutionType?), typeof(DrillResourceReadinessState?), typeof(DrillResourceFaultState?), typeof(FaultProperties), typeof(DrillResourceForceInclusionState?), typeof(DrillResourceAttentionReason), typeof(string), typeof(ResilienceManagementErrorDetail), typeof(ResilienceManagementErrorDetail), typeof(ResilienceManagementProvisioningState?), typeof(FaultEligibility?), typeof(FaultIneligibleReason?), typeof(IEnumerable<string>), typeof(IEnumerable<string>), typeof(DrillResourceHighAvailabilityStatus?), typeof(ResourceIdentifier))]
    [CodeGenSuppress(nameof(RecoveryGroupProperties), typeof(string), typeof(int), typeof(string), typeof(IEnumerable<RecoveryGroupBaseAction>), typeof(IEnumerable<RecoveryGroupBaseAction>), typeof(RecoveryGroupResiliencyProperties))]
    [CodeGenSuppress(nameof(ResilienceManagementJobErrorInfo), typeof(string), typeof(string), typeof(IEnumerable<string>), typeof(IEnumerable<ResilienceManagementJobErrorInfo>))]
    [CodeGenSuppress(nameof(ResilienceManagementJobExtendedInfo), typeof(IEnumerable<ResilienceManagementJobTaskDetail>), typeof(string), typeof(IEnumerable<ResilienceManagementJobAdditionalDetail>))]
    [CodeGenSuppress(nameof(DrillRunProperties), typeof(ResilienceManagementJobStatus?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(TimeSpan?), typeof(ResilienceManagementJobErrorInfo), typeof(ResourceIdentifier), typeof(string), typeof(IEnumerable<ResilienceManagementJobRetryDetails>), typeof(ResilienceManagementJobExtendedInfo), typeof(IEnumerable<ResilienceManagementJobUserComment>), typeof(RecoveryActionUserConsent?), typeof(ResilienceManagementJobTriggeredBy?), typeof(ResourceIdentifier), typeof(DrillMode?), typeof(DrillAttestation?), typeof(IEnumerable<string>), typeof(IEnumerable<DrillRunStageSupportedVerbs>), typeof(string), typeof(DrillReportSummary), typeof(IsoDuration?))]
    [CodeGenSuppress(nameof(RecoveryJobResourceProperties), typeof(ResilienceManagementJobStatus?), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(TimeSpan?), typeof(ResilienceManagementJobErrorInfo), typeof(ResourceIdentifier), typeof(string), typeof(IEnumerable<ResilienceManagementJobRetryDetails>), typeof(ResilienceManagementJobExtendedInfo), typeof(IEnumerable<ResilienceManagementJobUserComment>), typeof(string), typeof(string), typeof(string), typeof(ResilienceManagementProvisioningState?), typeof(ResourceProtectionSolutionType?), typeof(RecoveryGroupActionSettings), typeof(string))]
    [CodeGenSuppress(nameof(DrillLastRunProperties), typeof(DateTimeOffset?), typeof(ResilienceManagementJobStatus?), typeof(TimeSpan?), typeof(DrillAttestation?), typeof(TimeSpan?))]
    [CodeGenSuppress(nameof(RegionalDrillResourceProperties), typeof(ResourceIdentifier), typeof(ResourceType), typeof(IEnumerable<string>), typeof(IEnumerable<string>), typeof(DrillResourceInclusionState?), typeof(ResourceInclusionState?), typeof(RecoveryPlanExclusionReason?), typeof(ResourceProtectionSolutionType?), typeof(DrillResourceReadinessState?), typeof(DrillResourceFaultState?), typeof(FaultProperties), typeof(DrillResourceForceInclusionState?), typeof(DrillResourceAttentionReason), typeof(string), typeof(ResilienceManagementErrorDetail), typeof(ResilienceManagementErrorDetail), typeof(ResilienceManagementProvisioningState?), typeof(FaultEligibility?), typeof(FaultIneligibleReason?), typeof(RegionalResiliencyStatus?), typeof(ReplicationMode?), typeof(ResourceIdentifier))]
    [CodeGenSuppress(nameof(DrillResourceProperties), typeof(ResourceIdentifier), typeof(ResourceType), typeof(IEnumerable<string>), typeof(IEnumerable<string>), typeof(DrillResourceInclusionState?), typeof(ResourceInclusionState?), typeof(RecoveryPlanExclusionReason?), typeof(ResourceProtectionSolutionType?), typeof(DrillResourceReadinessState?), typeof(DrillResourceFaultState?), typeof(FaultProperties), typeof(DrillResourceForceInclusionState?), typeof(DrillResourceAttentionReason), typeof(string), typeof(ResilienceManagementErrorDetail), typeof(ResilienceManagementErrorDetail), typeof(ResilienceManagementProvisioningState?), typeof(string), typeof(FaultEligibility?), typeof(FaultIneligibleReason?))]
    public static partial class ArmResilienceManagementModelFactory
    {
        // Preserve undefined optional collections until https://github.com/Azure/azure-sdk-for-net/issues/65838 is fixed.
        /// <summary> A target resource required by a recovery workload. </summary>
        /// <param name="armResourceType"> The full Azure resource type of the target. </param>
        /// <param name="provisioningMode"> How the target resource is provisioned. </param>
        /// <param name="resourceId"> The Azure resource identifier of the existing target. </param>
        /// <param name="dependsOn"> The target resources that this target depends on. </param>
        /// <returns> A new <see cref="Models.TargetResourceSpecification"/> instance for mocking. </returns>
        public static TargetResourceSpecification TargetResourceSpecification(ResourceType armResourceType = default, TargetProvisioningMode? provisioningMode = default, ResourceIdentifier resourceId = default, IEnumerable<string> dependsOn = default)
        {
            return new TargetResourceSpecification(armResourceType, provisioningMode, resourceId, dependsOn is null ? new ChangeTrackingList<string>() : dependsOn.ToList(), default);
        }

        // Preserve omitted zones until https://github.com/Azure/azure-sdk-for-net/issues/65838 is fixed.
        /// <summary> Recovery configuration for an Azure virtual machine. </summary>
        /// <param name="recoveryType"> The virtual machine recovery behavior. </param>
        /// <param name="targetNamePrefix"> The prefix used when naming recovered virtual machines. </param>
        /// <param name="resourceGroup"> The target resource group. </param>
        /// <param name="virtualNetwork"> The target virtual network. </param>
        /// <param name="subnet"> The target subnet. </param>
        /// <param name="storageAccount"> The target storage account. </param>
        /// <param name="diskEncryptionSet"> The target disk encryption set. </param>
        /// <param name="identity"> The managed identities used for restore. </param>
        /// <param name="zones"> The target availability zones. </param>
        /// <returns> A new <see cref="Models.VmRecoveryConfiguration"/> instance for mocking. </returns>
        public static VmRecoveryConfiguration VmRecoveryConfiguration(RecoveryType? recoveryType = default, string targetNamePrefix = default, TargetResourceSpecification resourceGroup = default, TargetResourceSpecification virtualNetwork = default, TargetResourceSpecification subnet = default, TargetResourceSpecification storageAccount = default, TargetResourceSpecification diskEncryptionSet = default, ManagedServiceIdentity identity = default, IEnumerable<string> zones = default)
        {
            return new VmRecoveryConfiguration(WorkloadType.AzureVm, default, recoveryType, targetNamePrefix, resourceGroup, virtualNetwork, subnet, storageAccount, diskEncryptionSet, identity, zones is null ? new ChangeTrackingList<string>() : zones.ToList());
        }

        // Preserve omitted associations until https://github.com/Azure/azure-sdk-for-net/issues/65838 is fixed.
        /// <summary> Cyber resiliency properties for a recovery orchestration group. </summary>
        /// <param name="recoveryConfigurationProfileAssociations"> Recovery configuration profiles associated by workload type. </param>
        /// <returns> A new <see cref="Models.CyberResiliencyGroupProperties"/> instance for mocking. </returns>
        public static CyberResiliencyGroupProperties CyberResiliencyGroupProperties(IEnumerable<RecoveryConfigurationProfileAssociation> recoveryConfigurationProfileAssociations = default)
        {
            return new CyberResiliencyGroupProperties(ResiliencyType.CyberResiliency, default, recoveryConfigurationProfileAssociations is null ? new ChangeTrackingList<RecoveryConfigurationProfileAssociation>() : recoveryConfigurationProfileAssociations.ToList());
        }

        // Preserve GA positional calls and defaults; the generated regional parameters otherwise shift serviceLevelResources.
        /// <summary> Properties of a goal assignment. </summary>
        /// <param name="isZonalResiliencyRequired"> Whether zonal resiliency is required. </param>
        /// <param name="serviceLevelResources"> List of service level resources. </param>
        /// <param name="provisioningState"> Provisioning state. </param>
        /// <param name="errorDetails"> Error details associated with the resource. </param>
        /// <returns> A new <see cref="Models.GoalAssignmentProperties"/> instance for mocking. </returns>
        public static GoalAssignmentProperties GoalAssignmentProperties(bool isZonalResiliencyRequired = default, IEnumerable<ServiceLevelTarget> serviceLevelResources = default, ResilienceManagementProvisioningState? provisioningState = default, ResponseError errorDetails = default)
        {
            return GoalAssignmentPropertiesWithRegionalResiliency(isZonalResiliencyRequired, serviceLevelResources: serviceLevelResources, provisioningState: provisioningState, errorDetails: errorDetails);
        }

        // A distinct factory name exposes regional settings without competing with the GA optional signature.
        /// <summary> Properties of a goal assignment including regional resiliency. </summary>
        /// <param name="isZonalResiliencyRequired"> Whether zonal resiliency is required. </param>
        /// <param name="isRegionalResiliencyRequired"> Whether regional resiliency is required. </param>
        /// <param name="regionalObjectives"> Recovery objectives targeted for regional resiliency. </param>
        /// <param name="serviceLevelResources"> List of service level resources. </param>
        /// <param name="provisioningState"> Provisioning state. </param>
        /// <param name="errorDetails"> Error details associated with the resource. </param>
        /// <returns> A new <see cref="Models.GoalAssignmentProperties"/> instance for mocking. </returns>
        public static GoalAssignmentProperties GoalAssignmentPropertiesWithRegionalResiliency(bool isZonalResiliencyRequired = default, bool? isRegionalResiliencyRequired = default, RegionalObjectives regionalObjectives = default, IEnumerable<ServiceLevelTarget> serviceLevelResources = default, ResilienceManagementProvisioningState? provisioningState = default, ResponseError errorDetails = default)
        {
            return new GoalAssignmentProperties(isZonalResiliencyRequired, isRegionalResiliencyRequired, regionalObjectives, (serviceLevelResources ?? new ChangeTrackingList<ServiceLevelTarget>()).ToList(), provisioningState, errorDetails, default);
        }

        // Preserve the GA third positional parameter, which precedes the new regional resiliency model.
        /// <summary> Properties of a goal resource. </summary>
        /// <param name="resourceArmId"> The fully qualified ARM resource ID. </param>
        /// <param name="zonalResiliency"> The zonal resiliency posture. </param>
        /// <param name="provisioningState"> Provisioning state. </param>
        /// <returns> A new <see cref="Models.GoalResourceProperties"/> instance for mocking. </returns>
        public static GoalResourceProperties GoalResourceProperties(ResourceIdentifier resourceArmId = default, GoalResourceResiliencyProperties zonalResiliency = default, ResilienceManagementProvisioningState? provisioningState = default)
        {
            return GoalResourcePropertiesWithRegionalResiliency(resourceArmId, zonalResiliency, provisioningState: provisioningState);
        }

        // Keep the new regional posture available without changing GA argument binding.
        /// <summary> Properties of a goal resource including regional resiliency. </summary>
        /// <param name="resourceArmId"> The fully qualified ARM resource ID. </param>
        /// <param name="zonalResiliency"> The zonal resiliency posture. </param>
        /// <param name="regionalResiliency"> The regional resiliency posture. </param>
        /// <param name="provisioningState"> Provisioning state. </param>
        /// <returns> A new <see cref="Models.GoalResourceProperties"/> instance for mocking. </returns>
        public static GoalResourceProperties GoalResourcePropertiesWithRegionalResiliency(ResourceIdentifier resourceArmId = default, GoalResourceResiliencyProperties zonalResiliency = default, GoalResourceResiliencyProperties regionalResiliency = default, ResilienceManagementProvisioningState? provisioningState = default)
        {
            return new GoalResourceProperties(resourceArmId, zonalResiliency, regionalResiliency, provisioningState, default);
        }

        // Preserve GA failover-status positional calls when trailing optional arguments are omitted.
        /// <summary> Properties of the recovery orchestration plan. </summary>
        /// <param name="provisioningState"> Provisioning state. </param>
        /// <param name="planType"> The type of the recovery orchestration plan. </param>
        /// <param name="planState"> The current state of the recovery orchestration plan. </param>
        /// <param name="planDescription"> A description of the recovery orchestration plan. </param>
        /// <param name="recoveryGroupsSetting"> Settings for the recovery orchestration groups. </param>
        /// <param name="latestFailoverStatus"> The status of the most recent failover operation. </param>
        /// <param name="latestValidationStatus"> The status of the most recent validation. </param>
        /// <param name="errorDetails"> Error details associated with the resource. </param>
        /// <returns> A new <see cref="Models.RecoveryPlanProperties"/> instance for mocking. </returns>
        public static RecoveryPlanProperties RecoveryPlanProperties(ResilienceManagementProvisioningState? provisioningState = default, RecoveryPlanType planType = default, RecoveryPlanState? planState = default, string planDescription = default, RecoveryGroupsSetting recoveryGroupsSetting = default, RecoveryPlanFailoverOperationStatus latestFailoverStatus = default, RecoveryPlanOperationStatus latestValidationStatus = default, ResponseError errorDetails = default)
        {
            return RecoveryPlanPropertiesWithResiliency(provisioningState, planType, planState, planDescription, recoveryGroupsSetting, latestFailoverStatus: latestFailoverStatus, latestValidationStatus: latestValidationStatus, errorDetails: errorDetails);
        }

        // A distinct factory exposes resiliency-specific settings without shifting the GA failover-status argument.
        /// <summary> Properties of the recovery orchestration plan including resiliency settings. </summary>
        /// <param name="provisioningState"> Provisioning state. </param>
        /// <param name="planType"> The type of the recovery orchestration plan. </param>
        /// <param name="planState"> The current state of the recovery orchestration plan. </param>
        /// <param name="planDescription"> A description of the recovery orchestration plan. </param>
        /// <param name="recoveryGroupsSetting"> Settings for the recovery orchestration groups. </param>
        /// <param name="resiliencyPlanProperties"> Resiliency-specific properties for the recovery plan. </param>
        /// <param name="latestFailoverStatus"> The status of the most recent failover operation. </param>
        /// <param name="latestValidationStatus"> The status of the most recent validation. </param>
        /// <param name="errorDetails"> Error details associated with the resource. </param>
        /// <returns> A new <see cref="Models.RecoveryPlanProperties"/> instance for mocking. </returns>
        public static RecoveryPlanProperties RecoveryPlanPropertiesWithResiliency(ResilienceManagementProvisioningState? provisioningState = default, RecoveryPlanType planType = default, RecoveryPlanState? planState = default, string planDescription = default, RecoveryGroupsSetting recoveryGroupsSetting = default, RecoveryPlanResiliencyProperties resiliencyPlanProperties = default, RecoveryPlanFailoverOperationStatus latestFailoverStatus = default, RecoveryPlanOperationStatus latestValidationStatus = default, ResponseError errorDetails = default)
        {
            return new RecoveryPlanProperties(provisioningState, planType, planState, planDescription, recoveryGroupsSetting, resiliencyPlanProperties, latestFailoverStatus, latestValidationStatus, errorDetails, default);
        }

        // Preserve GA optional arguments instead of inserting inclusion-disabled reasons before the attention flag.
        /// <summary> Properties of a recovery orchestration resource. </summary>
        /// <param name="recoveryResourceUniqueId"> A unique id for the recovery resource. </param>
        /// <param name="provisioningState"> Provisioning state. </param>
        /// <param name="resourceId"> Resource ID of the associated Azure resource. </param>
        /// <param name="resourceLocation"> Original location of the associated Azure resource. </param>
        /// <param name="resourcePhysicalZones"> Physical zones of the associated Azure resource. </param>
        /// <param name="inclusionState"> The resource inclusion state. </param>
        /// <param name="isAttentionRequired"> Whether the resource needs user attention. </param>
        /// <param name="attentionReasons"> Reasons why the resource needs attention. </param>
        /// <param name="protectionStatus"> Protection status of the resource. </param>
        /// <param name="resourceProtectionSolutions"> Solutions protecting the resource. </param>
        /// <param name="selectedProtectionSolutionType"> The selected protection solution. </param>
        /// <param name="selectedProtectionSolutionSetting"> Settings of the selected protection solution. </param>
        /// <param name="recoveryGroupId"> The recovery orchestration group id. </param>
        /// <param name="associatedIdentity"> Identity used for operations on the resource. </param>
        /// <param name="errorDetails"> Error details associated with the resource. </param>
        /// <returns> A new <see cref="Models.RecoveryResourceProperties"/> instance for mocking. </returns>
        public static RecoveryResourceProperties RecoveryResourceProperties(string recoveryResourceUniqueId = default, ResilienceManagementProvisioningState? provisioningState = default, ResourceIdentifier resourceId = default, AzureLocation? resourceLocation = default, IEnumerable<string> resourcePhysicalZones = default, ResourceInclusionState? inclusionState = default, bool? isAttentionRequired = default, IEnumerable<string> attentionReasons = default, ResourceProtectionStatus? protectionStatus = default, IEnumerable<ResourceProtectionSolutionSettings> resourceProtectionSolutions = default, ResourceProtectionSolutionType? selectedProtectionSolutionType = default, ResourceBaseProtectionSolutionSetting selectedProtectionSolutionSetting = default, string recoveryGroupId = default, ResilienceManagementAssociatedIdentity associatedIdentity = default, ResponseError errorDetails = default)
        {
            return RecoveryResourcePropertiesWithResiliency(recoveryResourceUniqueId, provisioningState, resourceId, resourceLocation, resourcePhysicalZones, inclusionState, isAttentionRequired: isAttentionRequired, attentionReasons: attentionReasons, protectionStatus: protectionStatus, resourceProtectionSolutions: resourceProtectionSolutions, selectedProtectionSolutionType: selectedProtectionSolutionType, selectedProtectionSolutionSetting: selectedProtectionSolutionSetting, recoveryGroupId: recoveryGroupId, associatedIdentity: associatedIdentity, errorDetails: errorDetails);
        }

        // Keep new read-only inclusion reasons and resiliency settings available under a noncompeting factory name.
        /// <summary> Properties of a recovery orchestration resource including resiliency settings. </summary>
        /// <param name="recoveryResourceUniqueId"> A unique id for the recovery resource. </param>
        /// <param name="provisioningState"> Provisioning state. </param>
        /// <param name="resourceId"> Resource ID of the associated Azure resource. </param>
        /// <param name="resourceLocation"> Original location of the associated Azure resource. </param>
        /// <param name="resourcePhysicalZones"> Physical zones of the associated Azure resource. </param>
        /// <param name="inclusionState"> The resource inclusion state. </param>
        /// <param name="inclusionDisabledReasons"> Reasons why recovery-plan inclusion is disabled. </param>
        /// <param name="isAttentionRequired"> Whether the resource needs user attention. </param>
        /// <param name="attentionReasons"> Reasons why the resource needs attention. </param>
        /// <param name="protectionStatus"> Protection status of the resource. </param>
        /// <param name="resourceProtectionSolutions"> Solutions protecting the resource. </param>
        /// <param name="selectedProtectionSolutionType"> The selected protection solution. </param>
        /// <param name="selectedProtectionSolutionSetting"> Settings of the selected protection solution. </param>
        /// <param name="recoveryGroupId"> The recovery orchestration group id. </param>
        /// <param name="associatedIdentity"> Identity used for operations on the resource. </param>
        /// <param name="errorDetails"> Error details associated with the resource. </param>
        /// <param name="resiliencyResourceProperties"> Resiliency-specific properties for the resource. </param>
        /// <returns> A new <see cref="Models.RecoveryResourceProperties"/> instance for mocking. </returns>
        public static RecoveryResourceProperties RecoveryResourcePropertiesWithResiliency(string recoveryResourceUniqueId = default, ResilienceManagementProvisioningState? provisioningState = default, ResourceIdentifier resourceId = default, AzureLocation? resourceLocation = default, IEnumerable<string> resourcePhysicalZones = default, ResourceInclusionState? inclusionState = default, IEnumerable<ResourceInclusionDisabledReason> inclusionDisabledReasons = default, bool? isAttentionRequired = default, IEnumerable<string> attentionReasons = default, ResourceProtectionStatus? protectionStatus = default, IEnumerable<ResourceProtectionSolutionSettings> resourceProtectionSolutions = default, ResourceProtectionSolutionType? selectedProtectionSolutionType = default, ResourceBaseProtectionSolutionSetting selectedProtectionSolutionSetting = default, string recoveryGroupId = default, ResilienceManagementAssociatedIdentity associatedIdentity = default, ResponseError errorDetails = default, RecoveryResourceResiliencyProperties resiliencyResourceProperties = default)
        {
            return new RecoveryResourceProperties(
                recoveryResourceUniqueId,
                provisioningState,
                resourceId,
                resourceLocation,
                (resourcePhysicalZones ?? new ChangeTrackingList<string>()).ToList(),
                inclusionState,
                (inclusionDisabledReasons ?? new ChangeTrackingList<ResourceInclusionDisabledReason>()).ToList(),
                isAttentionRequired,
                (attentionReasons ?? new ChangeTrackingList<string>()).ToList(),
                protectionStatus,
                (resourceProtectionSolutions ?? new ChangeTrackingList<ResourceProtectionSolutionSettings>()).ToList(),
                selectedProtectionSolutionType,
                selectedProtectionSolutionSetting,
                recoveryGroupId,
                associatedIdentity,
                errorDetails,
                resiliencyResourceProperties,
                default);
        }

        // Preserve the GA protection-status argument and optional defaults instead of inserting replication mode.
        /// <summary> Protection solution settings for a recovery resource. </summary>
        /// <param name="protectionSolutionType"> The protection solution type. </param>
        /// <param name="protectionStatus"> Protection status of the resource. </param>
        /// <param name="resourceId"> Resource ID of the associated Azure resource. </param>
        /// <param name="activeLocation"> Active location of the resource. </param>
        /// <param name="activeLocations"> Active locations of the resource. </param>
        /// <param name="activePhysicalZones"> Active physical zones of the resource. </param>
        /// <param name="recoveryLocations"> Recovery locations of the resource. </param>
        /// <param name="replicationRole"> The resource replication role. </param>
        /// <param name="primaryResource"> The primary replicated resource. </param>
        /// <param name="replicaResources"> Replica resources. </param>
        /// <param name="isAutoFailover"> Whether automatic failover is configured. </param>
        /// <param name="failoverState"> Failover state of the resource. </param>
        /// <param name="testFailoverState"> Test failover state of the resource. </param>
        /// <returns> A new <see cref="Models.ResourceProtectionSolutionSettings"/> instance for mocking. </returns>
        public static ResourceProtectionSolutionSettings ResourceProtectionSolutionSettings(ResourceProtectionSolutionType? protectionSolutionType = default, ResourceProtectionStatus? protectionStatus = default, ResourceIdentifier resourceId = default, AzureLocation? activeLocation = default, IEnumerable<AzureLocation> activeLocations = default, IEnumerable<string> activePhysicalZones = default, IEnumerable<string> recoveryLocations = default, ResourceReplicationRole? replicationRole = default, ResourceIdentifier primaryResource = default, IEnumerable<ResourceIdentifier> replicaResources = default, bool isAutoFailover = default, RecoveryResourceFailoverState? failoverState = default, TestFailoverState? testFailoverState = default)
        {
            return ResourceProtectionSolutionSettingsWithReplicationMode(protectionSolutionType, protectionStatus: protectionStatus, resourceId: resourceId, activeLocation: activeLocation, activeLocations: activeLocations, activePhysicalZones: activePhysicalZones, recoveryLocations: recoveryLocations, replicationRole: replicationRole, primaryResource: primaryResource, replicaResources: replicaResources, isAutoFailover: isAutoFailover, failoverState: failoverState, testFailoverState: testFailoverState);
        }

        // A distinct factory exposes replication mode without changing the GA positional meaning.
        /// <summary> Protection solution settings including replication mode. </summary>
        /// <param name="protectionSolutionType"> The protection solution type. </param>
        /// <param name="replicationMode"> Replication mode configured for the resource. </param>
        /// <param name="protectionStatus"> Protection status of the resource. </param>
        /// <param name="resourceId"> Resource ID of the associated Azure resource. </param>
        /// <param name="activeLocation"> Active location of the resource. </param>
        /// <param name="activeLocations"> Active locations of the resource. </param>
        /// <param name="activePhysicalZones"> Active physical zones of the resource. </param>
        /// <param name="recoveryLocations"> Recovery locations of the resource. </param>
        /// <param name="replicationRole"> The resource replication role. </param>
        /// <param name="primaryResource"> The primary replicated resource. </param>
        /// <param name="replicaResources"> Replica resources. </param>
        /// <param name="isAutoFailover"> Whether automatic failover is configured. </param>
        /// <param name="failoverState"> Failover state of the resource. </param>
        /// <param name="testFailoverState"> Test failover state of the resource. </param>
        /// <returns> A new <see cref="Models.ResourceProtectionSolutionSettings"/> instance for mocking. </returns>
        public static ResourceProtectionSolutionSettings ResourceProtectionSolutionSettingsWithReplicationMode(ResourceProtectionSolutionType? protectionSolutionType = default, ReplicationMode? replicationMode = default, ResourceProtectionStatus? protectionStatus = default, ResourceIdentifier resourceId = default, AzureLocation? activeLocation = default, IEnumerable<AzureLocation> activeLocations = default, IEnumerable<string> activePhysicalZones = default, IEnumerable<string> recoveryLocations = default, ResourceReplicationRole? replicationRole = default, ResourceIdentifier primaryResource = default, IEnumerable<ResourceIdentifier> replicaResources = default, bool isAutoFailover = default, RecoveryResourceFailoverState? failoverState = default, TestFailoverState? testFailoverState = default)
        {
            return new ResourceProtectionSolutionSettings(
                protectionSolutionType,
                replicationMode,
                protectionStatus,
                resourceId,
                activeLocation,
                (activeLocations ?? new ChangeTrackingList<AzureLocation>()).ToList(),
                (activePhysicalZones ?? new ChangeTrackingList<string>()).ToList(),
                (recoveryLocations ?? new ChangeTrackingList<string>()).ToList(),
                replicationRole,
                primaryResource,
                (replicaResources ?? new ChangeTrackingList<ResourceIdentifier>()).ToList(),
                isAutoFailover,
                failoverState,
                testFailoverState,
                default);
        }

        // Preserve GA zone arguments when callers omit the trailing optional parameters.
        /// <summary> Properties of a resource in a zonal resiliency drill. </summary>
        /// <param name="resourceId"> ARM id of the underlying resource. </param>
        /// <param name="resourceType"> Type of the drill resource. </param>
        /// <param name="activeLocations"> Active locations of the resource. </param>
        /// <param name="recoveryLocations"> Recovery locations of the resource. </param>
        /// <param name="inclusionState"> Inclusion state in the drill. </param>
        /// <param name="recoveryPlanInclusionState"> Inclusion state in the recovery plan. </param>
        /// <param name="recoveryPlanExclusionReason"> Recovery-plan exclusion reason. </param>
        /// <param name="resourceProtectionSolutionType"> Protection solution type. </param>
        /// <param name="readinessState"> Readiness state. </param>
        /// <param name="faultState"> Fault state. </param>
        /// <param name="faultProperties"> Fault properties. </param>
        /// <param name="forceInclusionState"> Force-inclusion state. </param>
        /// <param name="attentionReason"> Reason the resource needs attention. </param>
        /// <param name="advisorRecommendationTypeId"> Advisor recommendation type id. </param>
        /// <param name="rbacAssignmentError"> Last role-assignment error. </param>
        /// <param name="monitoringRbacAssignmentError"> Last monitoring role-assignment error. </param>
        /// <param name="provisioningState"> Provisioning state. </param>
        /// <param name="activePhysicalZones"> Active physical zones. </param>
        /// <param name="recoveryPhysicalZones"> Recovery physical zones. </param>
        /// <param name="haStatus"> High availability status. </param>
        /// <param name="advisorHaRecommendationId"> Advisor high availability recommendation id. </param>
        /// <returns> A new <see cref="Models.ZonalDrillResourceProperties"/> instance for mocking. </returns>
        public static ZonalDrillResourceProperties ZonalDrillResourceProperties(ResourceIdentifier resourceId = default, ResourceType resourceType = default, IEnumerable<string> activeLocations = default, IEnumerable<string> recoveryLocations = default, DrillResourceInclusionState? inclusionState = default, ResourceInclusionState? recoveryPlanInclusionState = default, RecoveryPlanExclusionReason? recoveryPlanExclusionReason = default, ResourceProtectionSolutionType? resourceProtectionSolutionType = default, DrillResourceReadinessState? readinessState = default, DrillResourceFaultState? faultState = default, FaultProperties faultProperties = default, DrillResourceForceInclusionState? forceInclusionState = default, DrillResourceAttentionReason attentionReason = default, string advisorRecommendationTypeId = default, ResilienceManagementErrorDetail rbacAssignmentError = default, ResilienceManagementErrorDetail monitoringRbacAssignmentError = default, ResilienceManagementProvisioningState? provisioningState = default, IEnumerable<string> activePhysicalZones = default, IEnumerable<string> recoveryPhysicalZones = default, DrillResourceHighAvailabilityStatus? haStatus = default, ResourceIdentifier advisorHaRecommendationId = default)
        {
            return ZonalDrillResourcePropertiesWithFaultEligibility(resourceId, resourceType, activeLocations, recoveryLocations, inclusionState, recoveryPlanInclusionState, recoveryPlanExclusionReason, resourceProtectionSolutionType, readinessState, faultState, faultProperties, forceInclusionState, attentionReason, advisorRecommendationTypeId, rbacAssignmentError, monitoringRbacAssignmentError, provisioningState, activePhysicalZones: activePhysicalZones, recoveryPhysicalZones: recoveryPhysicalZones, haStatus: haStatus, advisorHaRecommendationId: advisorHaRecommendationId);
        }

        // A distinct factory keeps fault-eligibility parameters from displacing GA zone arguments.
        /// <summary> Properties of a zonal drill resource including fault eligibility. </summary>
        /// <param name="resourceId"> ARM id of the underlying resource. </param>
        /// <param name="resourceType"> Type of the drill resource. </param>
        /// <param name="activeLocations"> Active locations of the resource. </param>
        /// <param name="recoveryLocations"> Recovery locations of the resource. </param>
        /// <param name="inclusionState"> Inclusion state in the drill. </param>
        /// <param name="recoveryPlanInclusionState"> Inclusion state in the recovery plan. </param>
        /// <param name="recoveryPlanExclusionReason"> Recovery-plan exclusion reason. </param>
        /// <param name="resourceProtectionSolutionType"> Protection solution type. </param>
        /// <param name="readinessState"> Readiness state. </param>
        /// <param name="faultState"> Fault state. </param>
        /// <param name="faultProperties"> Fault properties. </param>
        /// <param name="forceInclusionState"> Force-inclusion state. </param>
        /// <param name="attentionReason"> Reason the resource needs attention. </param>
        /// <param name="advisorRecommendationTypeId"> Advisor recommendation type id. </param>
        /// <param name="rbacAssignmentError"> Last role-assignment error. </param>
        /// <param name="monitoringRbacAssignmentError"> Last monitoring role-assignment error. </param>
        /// <param name="provisioningState"> Provisioning state. </param>
        /// <param name="faultEligibility"> Normal fault eligibility, independent of inclusion and readiness. </param>
        /// <param name="faultIneligibleReason"> Reason the resource is ineligible under normal fault inclusion policy. </param>
        /// <param name="activePhysicalZones"> Active physical zones. </param>
        /// <param name="recoveryPhysicalZones"> Recovery physical zones. </param>
        /// <param name="haStatus"> High availability status. </param>
        /// <param name="advisorHaRecommendationId"> Advisor high availability recommendation id. </param>
        /// <returns> A new <see cref="Models.ZonalDrillResourceProperties"/> instance for mocking. </returns>
        public static ZonalDrillResourceProperties ZonalDrillResourcePropertiesWithFaultEligibility(ResourceIdentifier resourceId = default, ResourceType resourceType = default, IEnumerable<string> activeLocations = default, IEnumerable<string> recoveryLocations = default, DrillResourceInclusionState? inclusionState = default, ResourceInclusionState? recoveryPlanInclusionState = default, RecoveryPlanExclusionReason? recoveryPlanExclusionReason = default, ResourceProtectionSolutionType? resourceProtectionSolutionType = default, DrillResourceReadinessState? readinessState = default, DrillResourceFaultState? faultState = default, FaultProperties faultProperties = default, DrillResourceForceInclusionState? forceInclusionState = default, DrillResourceAttentionReason attentionReason = default, string advisorRecommendationTypeId = default, ResilienceManagementErrorDetail rbacAssignmentError = default, ResilienceManagementErrorDetail monitoringRbacAssignmentError = default, ResilienceManagementProvisioningState? provisioningState = default, FaultEligibility? faultEligibility = default, FaultIneligibleReason? faultIneligibleReason = default, IEnumerable<string> activePhysicalZones = default, IEnumerable<string> recoveryPhysicalZones = default, DrillResourceHighAvailabilityStatus? haStatus = default, ResourceIdentifier advisorHaRecommendationId = default)
        {
            return new ZonalDrillResourceProperties(
                resourceId,
                resourceType,
                (activeLocations ?? new ChangeTrackingList<string>()).ToList(),
                (recoveryLocations ?? new ChangeTrackingList<string>()).ToList(),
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
                DrillType.Zonal,
                faultEligibility,
                faultIneligibleReason,
                default,
                (activePhysicalZones ?? new ChangeTrackingList<string>()).ToList(),
                (recoveryPhysicalZones ?? new ChangeTrackingList<string>()).ToList(),
                haStatus,
                advisorHaRecommendationId);
        }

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

        // Adding fault eligibility makes the generator hide the GA overload
        // and drop its optional defaults. Preserve named/partial positional calls
        // with the visible GA signature and a distinct factory for the new fields.
        // https://github.com/Azure/azure-sdk-for-net/issues/65616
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
        public static DrillResourceProperties DrillResourceProperties(ResourceIdentifier resourceId = default, ResourceType resourceType = default, IEnumerable<string> activeLocations = default, IEnumerable<string> recoveryLocations = default, DrillResourceInclusionState? inclusionState = default, ResourceInclusionState? recoveryPlanInclusionState = default, RecoveryPlanExclusionReason? recoveryPlanExclusionReason = default, ResourceProtectionSolutionType? resourceProtectionSolutionType = default, DrillResourceReadinessState? readinessState = default, DrillResourceFaultState? faultState = default, FaultProperties faultProperties = default, DrillResourceForceInclusionState? forceInclusionState = default, DrillResourceAttentionReason attentionReason = default, string advisorRecommendationTypeId = default, ResilienceManagementErrorDetail rbacAssignmentError = default, ResilienceManagementErrorDetail monitoringRbacAssignmentError = default, ResilienceManagementProvisioningState? provisioningState = default, string drillType = default)
        {
            return DrillResourcePropertiesWithFaultEligibility(resourceId, resourceType, activeLocations, recoveryLocations, inclusionState, recoveryPlanInclusionState, recoveryPlanExclusionReason, resourceProtectionSolutionType, readinessState, faultState, faultProperties, forceInclusionState, attentionReason, advisorRecommendationTypeId, rbacAssignmentError, monitoringRbacAssignmentError, provisioningState, drillType);
        }

        // Forward the new optional service field through the existing typed factory;
        // otherwise callers cannot initialize it here after suppressing the full signature.
        /// <summary> Recovery configuration for a SQL database in an Azure virtual machine. </summary>
        /// <param name="recoveryType"> The database recovery behavior. Defaults to recovery at an alternate location. </param>
        /// <param name="targetNamePrefix"> The prefix used when naming recovered databases. </param>
        /// <param name="targetDirectoryForFileRestore"> The target directory location for restoring a database as files. </param>
        /// <param name="targetVirtualMachineId"> The Azure resource identifier of the target virtual machine. </param>
        /// <param name="targetVaultId"> The Azure resource identifier of the target vault. </param>
        /// <param name="overwriteOption"> The behavior when the restore target already exists. </param>
        /// <param name="instanceName"> The target database instance name. </param>
        /// <param name="isNonRecoverable"> Indicates whether the database is left in the NORECOVERY state after restore. </param>
        /// <param name="targetPhysicalPath"> The target physical directory path for the restored database files. </param>
        /// <returns> A new <see cref="Models.SqlDatabaseInAzureVmRecoveryConfiguration"/> instance for mocking. </returns>
        public static SqlDatabaseInAzureVmRecoveryConfiguration SqlDatabaseInAzureVmRecoveryConfiguration(
            RecoveryType? recoveryType = default,
            string targetNamePrefix = default,
            string targetDirectoryForFileRestore = default,
            ResourceIdentifier targetVirtualMachineId = default,
            ResourceIdentifier targetVaultId = default,
            DatabaseOverwriteOption? overwriteOption = default,
            string instanceName = default,
            bool? isNonRecoverable = default,
            string targetPhysicalPath = default)
        {
            return new SqlDatabaseInAzureVmRecoveryConfiguration(
                WorkloadType.SqlDatabaseInAzureVm,
                default,
                recoveryType,
                targetNamePrefix,
                targetDirectoryForFileRestore,
                targetVirtualMachineId,
                targetVaultId,
                overwriteOption,
                instanceName,
                isNonRecoverable,
                targetPhysicalPath);
        }

        /// <summary> Recovery configuration for an SAP HANA workload. </summary>
        /// <param name="recoveryType"> The database recovery behavior. Defaults to recovery at an alternate location. </param>
        /// <param name="targetNamePrefix"> The prefix used when naming recovered databases. </param>
        /// <param name="targetDirectoryForFileRestore"> The target directory location for restoring a database as files. </param>
        /// <param name="targetVirtualMachineId"> The Azure resource identifier of the target virtual machine. </param>
        /// <param name="targetVaultId"> The Azure resource identifier of the target vault. </param>
        /// <param name="overwriteOption"> The behavior when the restore target already exists. </param>
        /// <param name="instanceName"> The target database instance name. </param>
        /// <returns> A new <see cref="Models.SapHanaInAzureVmRecoveryConfiguration"/> instance for mocking. </returns>
        public static SapHanaInAzureVmRecoveryConfiguration SapHanaInAzureVmRecoveryConfiguration(
            RecoveryType? recoveryType = default,
            string targetNamePrefix = default,
            string targetDirectoryForFileRestore = default,
            ResourceIdentifier targetVirtualMachineId = default,
            ResourceIdentifier targetVaultId = default,
            DatabaseOverwriteOption? overwriteOption = default,
            string instanceName = default)
        {
            return new SapHanaInAzureVmRecoveryConfiguration(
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
        /// <returns> A new <see cref="Models.SapAseInAzureVmRecoveryConfiguration"/> instance for mocking. </returns>
        public static SapAseInAzureVmRecoveryConfiguration SapAseInAzureVmRecoveryConfiguration(
            RecoveryType? recoveryType = default,
            string targetNamePrefix = default,
            string targetDirectoryForFileRestore = default,
            ResourceIdentifier targetVirtualMachineId = default,
            ResourceIdentifier targetVaultId = default,
            DatabaseOverwriteOption? overwriteOption = default,
            string instanceName = default)
        {
            return new SapAseInAzureVmRecoveryConfiguration(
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
        /// <returns> A new <see cref="Models.OracleInAzureVmRecoveryConfiguration"/> instance for mocking. </returns>
        public static OracleInAzureVmRecoveryConfiguration OracleInAzureVmRecoveryConfiguration(
            RecoveryType? recoveryType = default,
            string targetNamePrefix = default,
            string targetDirectoryForFileRestore = default,
            ResourceIdentifier targetVirtualMachineId = default,
            ResourceIdentifier targetVaultId = default,
            DatabaseOverwriteOption? overwriteOption = default,
            string instanceName = default)
        {
            return new OracleInAzureVmRecoveryConfiguration(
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

        // Adding resiliency group properties makes the generator hide the GA overload
        // and drop its optional defaults. Preserve named/partial positional calls
        // with the visible GA signature and a distinct factory for the new fields.
        // https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Properties of the recovery orchestration group. </summary>
        /// <param name="groupUniqueId"> A unique id for the recovery orchestration group, which is a GUID. </param>
        /// <param name="orderId"> The order ID of the recovery orchestration group. </param>
        /// <param name="description"> A description of the recovery orchestration group. </param>
        /// <param name="preActions"> Pre-actions for the recovery orchestration group. </param>
        /// <param name="postActions"> Post-actions for the recovery orchestration group. </param>
        /// <param name="resiliencyGroupProperties"> Resiliency-specific properties for the recovery orchestration group. </param>
        /// <returns> A new <see cref="Models.RecoveryGroupProperties"/> instance for mocking. </returns>
        public static RecoveryGroupProperties RecoveryGroupPropertiesWithResiliency(string groupUniqueId = default, int orderId = default, string description = default, IEnumerable<RecoveryGroupBaseAction> preActions = default, IEnumerable<RecoveryGroupBaseAction> postActions = default, RecoveryGroupResiliencyProperties resiliencyGroupProperties = default)
        {
            preActions ??= new ChangeTrackingList<RecoveryGroupBaseAction>();
            postActions ??= new ChangeTrackingList<RecoveryGroupBaseAction>();

            return new RecoveryGroupProperties(
                groupUniqueId,
                orderId,
                description,
                (preActions ?? new ChangeTrackingList<RecoveryGroupBaseAction>()).ToList(),
                (postActions ?? new ChangeTrackingList<RecoveryGroupBaseAction>()).ToList(),
                resiliencyGroupProperties,
                default);
        }

        // Adding resiliency group properties makes the generator hide the GA overload
        // and drop its optional defaults. Preserve named/partial positional calls
        // with the visible GA signature and a distinct factory for the new fields.
        // https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Properties of the recovery orchestration group. </summary>
        /// <param name="groupUniqueId"> A unique id for the recovery orchestration group, which is a GUID. </param>
        /// <param name="orderId"> The order ID of the recovery orchestration group. </param>
        /// <param name="description"> A description of the recovery orchestration group. </param>
        /// <param name="preActions"> Pre-actions for the recovery orchestration group. </param>
        /// <param name="postActions"> Post-actions for the recovery orchestration group. </param>
        /// <returns> A new <see cref="Models.RecoveryGroupProperties"/> instance for mocking. </returns>
        public static RecoveryGroupProperties RecoveryGroupProperties(string groupUniqueId = default, int orderId = default, string description = default, IEnumerable<RecoveryGroupBaseAction> preActions = default, IEnumerable<RecoveryGroupBaseAction> postActions = default)
        {
            return RecoveryGroupPropertiesWithResiliency(groupUniqueId, orderId, description, preActions, postActions);
        }

        // Adding additional error details makes the generator hide the GA overload
        // and drop its optional defaults. Preserve named/partial positional calls
        // with the visible GA signature and a distinct factory for the new fields.
        // https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Job Error information. </summary>
        /// <param name="errorCode"> A code representing the error. </param>
        /// <param name="errorMessage"> A detailed message explaining the error. </param>
        /// <param name="recommendations"> A list of recommendations to resolve the error. </param>
        /// <param name="additionalErrorDetails"> Structured child errors that provide additional details about this error. Each child can contain further errors. </param>
        /// <returns> A new <see cref="Models.ResilienceManagementJobErrorInfo"/> instance for mocking. </returns>
        public static ResilienceManagementJobErrorInfo ResilienceManagementJobErrorInfoWithAdditionalErrors(string errorCode = default, string errorMessage = default, IEnumerable<string> recommendations = default, IEnumerable<ResilienceManagementJobErrorInfo> additionalErrorDetails = default)
        {
            recommendations ??= new ChangeTrackingList<string>();
            additionalErrorDetails ??= new ChangeTrackingList<ResilienceManagementJobErrorInfo>();

            return new ResilienceManagementJobErrorInfo(errorCode, errorMessage, (recommendations ?? new ChangeTrackingList<string>()).ToList(), (additionalErrorDetails ?? new ChangeTrackingList<ResilienceManagementJobErrorInfo>()).ToList(), default);
        }

        // Adding additional error details makes the generator hide the GA overload
        // and drop its optional defaults. Preserve named/partial positional calls
        // with the visible GA signature and a distinct factory for the new fields.
        // https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Job Error information. </summary>
        /// <param name="errorCode"> A code representing the error. </param>
        /// <param name="errorMessage"> A detailed message explaining the error. </param>
        /// <param name="recommendations"> A list of recommendations to resolve the error. </param>
        /// <returns> A new <see cref="Models.ResilienceManagementJobErrorInfo"/> instance for mocking. </returns>
        public static ResilienceManagementJobErrorInfo ResilienceManagementJobErrorInfo(string errorCode = default, string errorMessage = default, IEnumerable<string> recommendations = default)
        {
            return ResilienceManagementJobErrorInfoWithAdditionalErrors(errorCode, errorMessage, recommendations);
        }

        // Adding additional job details makes the generator hide the GA overload
        // and drop its optional defaults. Preserve named/partial positional calls
        // with the visible GA signature and a distinct factory for the new fields.
        // https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Additional information for job. </summary>
        /// <param name="tasksList"> List of tasks associated with this job. </param>
        /// <param name="dynamicErrorMessage"> Non localized error message on job execution. </param>
        /// <param name="additionalDetails"> Additional job details as name-value pairs. The service can add new names without an API version change; clients should ignore unrecognized names. </param>
        /// <returns> A new <see cref="Models.ResilienceManagementJobExtendedInfo"/> instance for mocking. </returns>
        public static ResilienceManagementJobExtendedInfo ResilienceManagementJobExtendedInfoWithAdditionalDetails(IEnumerable<ResilienceManagementJobTaskDetail> tasksList = default, string dynamicErrorMessage = default, IEnumerable<ResilienceManagementJobAdditionalDetail> additionalDetails = default)
        {
            tasksList ??= new ChangeTrackingList<ResilienceManagementJobTaskDetail>();
            additionalDetails ??= new ChangeTrackingList<ResilienceManagementJobAdditionalDetail>();

            return new ResilienceManagementJobExtendedInfo((tasksList ?? new ChangeTrackingList<ResilienceManagementJobTaskDetail>()).ToList(), dynamicErrorMessage, (additionalDetails ?? new ChangeTrackingList<ResilienceManagementJobAdditionalDetail>()).ToList(), default);
        }

        // Adding additional job details makes the generator hide the GA overload
        // and drop its optional defaults. Preserve named/partial positional calls
        // with the visible GA signature and a distinct factory for the new fields.
        // https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Additional information for job. </summary>
        /// <param name="tasksList"> List of tasks associated with this job. </param>
        /// <param name="dynamicErrorMessage"> Non localized error message on job execution. </param>
        /// <returns> A new <see cref="Models.ResilienceManagementJobExtendedInfo"/> instance for mocking. </returns>
        public static ResilienceManagementJobExtendedInfo ResilienceManagementJobExtendedInfo(IEnumerable<ResilienceManagementJobTaskDetail> tasksList = default, string dynamicErrorMessage = default)
        {
            return ResilienceManagementJobExtendedInfoWithAdditionalDetails(tasksList, dynamicErrorMessage);
        }

        // Adding the recovery time objective makes the generator hide the GA overload
        // and drop its optional defaults. Preserve named/partial positional calls
        // with the visible GA signature and a distinct factory for the new fields.
        // https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <param name="status"> The current status of the job execution. </param>
        /// <param name="startsOn"> The start time of the job execution. </param>
        /// <param name="endsOn"> The end time of the job execution. </param>
        /// <param name="duration"> The time elapsed during the execution of this job. </param>
        /// <param name="errorDetails"> Details of any errors that occurred during the execution of this job. </param>
        /// <param name="resourceId"> The resource for which this job was created. This is typically the resource that the job is intended to manage or operate on. </param>
        /// <param name="operation"> The operation that this job is intended to perform. </param>
        /// <param name="retryDetails"> Details of any retries that have been attempted for this job. </param>
        /// <param name="jobExtendedInfo"> Additional information about the job. </param>
        /// <param name="userComments"> User Comments. </param>
        /// <param name="executionConfigurationsUserConsent"> User consent for performing recovery action. </param>
        /// <param name="triggeredBy"> Indicates whether the job was triggered by the system or a user. </param>
        /// <param name="drillId"> Parent Drill resource. </param>
        /// <param name="drillMode"> Drill mode. </param>
        /// <param name="attestation"> Attestation of this Drill Run. </param>
        /// <param name="notes"> Notes for this Drill. </param>
        /// <param name="supportedVerbsForStage"> Matrix of Actions supported on Operations. </param>
        /// <param name="currentActiveOperationId"> The currently active operationID on this Drill Run. There can be only one active. </param>
        /// <param name="report"> Summary of report generation for this Drill Run. </param>
        /// <param name="recoveryTimeObjective"> Recovery time objective for the drill run. </param>
        /// <returns> A new <see cref="Models.DrillRunProperties"/> instance for mocking. </returns>
        public static DrillRunProperties DrillRunPropertiesWithRecoveryTimeObjective(ResilienceManagementJobStatus? status = default, DateTimeOffset? startsOn = default, DateTimeOffset? endsOn = default, TimeSpan? duration = default, ResilienceManagementJobErrorInfo errorDetails = default, ResourceIdentifier resourceId = default, string operation = default, IEnumerable<ResilienceManagementJobRetryDetails> retryDetails = default, ResilienceManagementJobExtendedInfo jobExtendedInfo = default, IEnumerable<ResilienceManagementJobUserComment> userComments = default, RecoveryActionUserConsent? executionConfigurationsUserConsent = default, ResilienceManagementJobTriggeredBy? triggeredBy = default, ResourceIdentifier drillId = default, DrillMode? drillMode = default, DrillAttestation? attestation = default, IEnumerable<string> notes = default, IEnumerable<DrillRunStageSupportedVerbs> supportedVerbsForStage = default, string currentActiveOperationId = default, DrillReportSummary report = default, IsoDuration? recoveryTimeObjective = default)
        {
            retryDetails ??= new ChangeTrackingList<ResilienceManagementJobRetryDetails>();
            userComments ??= new ChangeTrackingList<ResilienceManagementJobUserComment>();
            notes ??= new ChangeTrackingList<string>();
            supportedVerbsForStage ??= new ChangeTrackingList<DrillRunStageSupportedVerbs>();

            return new DrillRunProperties(
                status,
                startsOn,
                endsOn,
                duration,
                errorDetails,
                resourceId,
                operation,
                (retryDetails ?? new ChangeTrackingList<ResilienceManagementJobRetryDetails>()).ToList(),
                jobExtendedInfo,
                (userComments ?? new ChangeTrackingList<ResilienceManagementJobUserComment>()).ToList(),
                JobType.DrillRun,
                executionConfigurationsUserConsent is null ? default : new ExecutionConfigurations(executionConfigurationsUserConsent.GetValueOrDefault(), default),
                triggeredBy,
                default,
                drillId,
                drillMode,
                attestation,
                (notes ?? new ChangeTrackingList<string>()).ToList(),
                (supportedVerbsForStage ?? new ChangeTrackingList<DrillRunStageSupportedVerbs>()).ToList(),
                currentActiveOperationId,
                report,
                recoveryTimeObjective);
        }

        // Adding the recovery time objective makes the generator hide the GA overload
        // and drop its optional defaults. Preserve named/partial positional calls
        // with the visible GA signature and a distinct factory for the new fields.
        // https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Properties of the Resiliency DrillRun. </summary>
        /// <param name="status"> The current status of the job execution. </param>
        /// <param name="startsOn"> The start time of the job execution. </param>
        /// <param name="endsOn"> The end time of the job execution. </param>
        /// <param name="duration"> The time elapsed during the execution of this job. </param>
        /// <param name="errorDetails"> Details of any errors that occurred during the execution of this job. </param>
        /// <param name="resourceId"> The resource for which this job was created. This is typically the resource that the job is intended to manage or operate on. </param>
        /// <param name="operation"> The operation that this job is intended to perform. </param>
        /// <param name="retryDetails"> Details of any retries that have been attempted for this job. </param>
        /// <param name="jobExtendedInfo"> Additional information about the job. </param>
        /// <param name="userComments"> User Comments. </param>
        /// <param name="executionConfigurationsUserConsent"> User consent for performing recovery action. </param>
        /// <param name="triggeredBy"> Indicates whether the job was triggered by the system or a user. </param>
        /// <param name="drillId"> Parent Drill resource. </param>
        /// <param name="drillMode"> Drill mode. </param>
        /// <param name="attestation"> Attestation of this Drill Run. </param>
        /// <param name="notes"> Notes for this Drill. </param>
        /// <param name="supportedVerbsForStage"> Matrix of Actions supported on Operations. </param>
        /// <param name="currentActiveOperationId"> The currently active operationID on this Drill Run. There can be only one active. </param>
        /// <param name="report"> Summary of report generation for this Drill Run. </param>
        /// <returns> A new <see cref="Models.DrillRunProperties"/> instance for mocking. </returns>
        public static DrillRunProperties DrillRunProperties(ResilienceManagementJobStatus? status = default, DateTimeOffset? startsOn = default, DateTimeOffset? endsOn = default, TimeSpan? duration = default, ResilienceManagementJobErrorInfo errorDetails = default, ResourceIdentifier resourceId = default, string operation = default, IEnumerable<ResilienceManagementJobRetryDetails> retryDetails = default, ResilienceManagementJobExtendedInfo jobExtendedInfo = default, IEnumerable<ResilienceManagementJobUserComment> userComments = default, RecoveryActionUserConsent? executionConfigurationsUserConsent = default, ResilienceManagementJobTriggeredBy? triggeredBy = default, ResourceIdentifier drillId = default, DrillMode? drillMode = default, DrillAttestation? attestation = default, IEnumerable<string> notes = default, IEnumerable<DrillRunStageSupportedVerbs> supportedVerbsForStage = default, string currentActiveOperationId = default, DrillReportSummary report = default)
        {
            return DrillRunPropertiesWithRecoveryTimeObjective(status, startsOn, endsOn, duration, errorDetails, resourceId, operation, retryDetails, jobExtendedInfo, userComments, executionConfigurationsUserConsent, triggeredBy, drillId, drillMode, attestation, notes, supportedVerbsForStage, currentActiveOperationId, report);
        }

        // Adding the recovery group identifier makes the generator hide the GA overload
        // and drop its optional defaults. Preserve named/partial positional calls
        // with the visible GA signature and a distinct factory for the new fields.
        // https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Properties of a recovery orchestration job resource associated with a recovery orchestration plan. </summary>
        /// <param name="status"> The current status of the job execution. </param>
        /// <param name="startsOn"> The start time of the job execution. </param>
        /// <param name="endsOn"> The end time of the job execution. </param>
        /// <param name="duration"> The time elapsed during the execution of this job. </param>
        /// <param name="errorDetails"> Details of any errors that occurred during the execution of this job. </param>
        /// <param name="resourceId"> The resource for which this job was created. This is typically the resource that the job is intended to manage or operate on. </param>
        /// <param name="operation"> The operation that this job is intended to perform. </param>
        /// <param name="retryDetails"> Details of any retries that have been attempted for this job. </param>
        /// <param name="jobExtendedInfo"> Additional information about the job. </param>
        /// <param name="userComments"> User Comments. </param>
        /// <param name="jobId"> Id of the Job under which this job-resource exists. </param>
        /// <param name="taskId"> Id of the job-task to which this job resource is associated. </param>
        /// <param name="taskName"> Friendly name of the job-task to which this job resource is associated. </param>
        /// <param name="provisioningState"> The provisioning state of the recovery job resource. </param>
        /// <param name="protectionSolutionType"> A setting that indicates the protection solution selected. </param>
        /// <param name="recoveryGroupActionSettings"> The recovery action settings. </param>
        /// <param name="recoveryGroupId"> The unique identifier of the recovery orchestration group that contains the resource. </param>
        /// <returns> A new <see cref="Models.RecoveryJobResourceProperties"/> instance for mocking. </returns>
        public static RecoveryJobResourceProperties RecoveryJobResourcePropertiesWithRecoveryGroup(ResilienceManagementJobStatus? status = default, DateTimeOffset? startsOn = default, DateTimeOffset? endsOn = default, TimeSpan? duration = default, ResilienceManagementJobErrorInfo errorDetails = default, ResourceIdentifier resourceId = default, string operation = default, IEnumerable<ResilienceManagementJobRetryDetails> retryDetails = default, ResilienceManagementJobExtendedInfo jobExtendedInfo = default, IEnumerable<ResilienceManagementJobUserComment> userComments = default, string jobId = default, string taskId = default, string taskName = default, ResilienceManagementProvisioningState? provisioningState = default, ResourceProtectionSolutionType? protectionSolutionType = default, RecoveryGroupActionSettings recoveryGroupActionSettings = default, string recoveryGroupId = default)
        {
            retryDetails ??= new ChangeTrackingList<ResilienceManagementJobRetryDetails>();
            userComments ??= new ChangeTrackingList<ResilienceManagementJobUserComment>();

            return new RecoveryJobResourceProperties(
                status,
                startsOn,
                endsOn,
                duration,
                errorDetails,
                resourceId,
                operation,
                (retryDetails ?? new ChangeTrackingList<ResilienceManagementJobRetryDetails>()).ToList(),
                jobExtendedInfo,
                (userComments ?? new ChangeTrackingList<ResilienceManagementJobUserComment>()).ToList(),
                jobId,
                taskId,
                taskName,
                JobResourceType.RecoveryPlan,
                default,
                provisioningState,
                protectionSolutionType,
                recoveryGroupActionSettings,
                recoveryGroupId);
        }

        // Adding the recovery group identifier makes the generator hide the GA overload
        // and drop its optional defaults. Preserve named/partial positional calls
        // with the visible GA signature and a distinct factory for the new fields.
        // https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Properties of a recovery orchestration job resource associated with a recovery orchestration plan. </summary>
        /// <param name="status"> The current status of the job execution. </param>
        /// <param name="startsOn"> The start time of the job execution. </param>
        /// <param name="endsOn"> The end time of the job execution. </param>
        /// <param name="duration"> The time elapsed during the execution of this job. </param>
        /// <param name="errorDetails"> Details of any errors that occurred during the execution of this job. </param>
        /// <param name="resourceId"> The resource for which this job was created. This is typically the resource that the job is intended to manage or operate on. </param>
        /// <param name="operation"> The operation that this job is intended to perform. </param>
        /// <param name="retryDetails"> Details of any retries that have been attempted for this job. </param>
        /// <param name="jobExtendedInfo"> Additional information about the job. </param>
        /// <param name="userComments"> User Comments. </param>
        /// <param name="jobId"> Id of the Job under which this job-resource exists. </param>
        /// <param name="taskId"> Id of the job-task to which this job resource is associated. </param>
        /// <param name="taskName"> Friendly name of the job-task to which this job resource is associated. </param>
        /// <param name="provisioningState"> The provisioning state of the recovery job resource. </param>
        /// <param name="protectionSolutionType"> A setting that indicates the protection solution selected. </param>
        /// <param name="recoveryGroupActionSettings"> The recovery action settings. </param>
        /// <returns> A new <see cref="Models.RecoveryJobResourceProperties"/> instance for mocking. </returns>
        public static RecoveryJobResourceProperties RecoveryJobResourceProperties(ResilienceManagementJobStatus? status = default, DateTimeOffset? startsOn = default, DateTimeOffset? endsOn = default, TimeSpan? duration = default, ResilienceManagementJobErrorInfo errorDetails = default, ResourceIdentifier resourceId = default, string operation = default, IEnumerable<ResilienceManagementJobRetryDetails> retryDetails = default, ResilienceManagementJobExtendedInfo jobExtendedInfo = default, IEnumerable<ResilienceManagementJobUserComment> userComments = default, string jobId = default, string taskId = default, string taskName = default, ResilienceManagementProvisioningState? provisioningState = default, ResourceProtectionSolutionType? protectionSolutionType = default, RecoveryGroupActionSettings recoveryGroupActionSettings = default)
        {
            return RecoveryJobResourcePropertiesWithRecoveryGroup(status, startsOn, endsOn, duration, errorDetails, resourceId, operation, retryDetails, jobExtendedInfo, userComments, jobId, taskId, taskName, provisioningState, protectionSolutionType, recoveryGroupActionSettings);
        }

        // Adding the actual recovery time makes the generator hide the GA overload
        // and drop its optional defaults. Preserve named/partial positional calls
        // with the visible GA signature and a distinct factory for the new fields.
        // https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Definition of Last Run properties. </summary>
        /// <param name="lastRunOn"> Timestamp of the last run of this Drill. </param>
        /// <param name="lastRunState"> Status of the last run of this Drill. </param>
        /// <param name="lastRunDuration"> Timespan of the last run of this Drill. </param>
        /// <param name="lastRunAttestation"> Attestation state of the last run of this Drill. </param>
        /// <param name="lastRunRecoveryTimeActual"> Actual recovery time of the last run of this Drill. </param>
        /// <returns> A new <see cref="Models.DrillLastRunProperties"/> instance for mocking. </returns>
        public static DrillLastRunProperties DrillLastRunPropertiesWithRecoveryTimeActual(DateTimeOffset? lastRunOn = default, ResilienceManagementJobStatus? lastRunState = default, TimeSpan? lastRunDuration = default, DrillAttestation? lastRunAttestation = default, TimeSpan? lastRunRecoveryTimeActual = default)
        {
            return new DrillLastRunProperties(
                lastRunOn,
                lastRunState,
                lastRunDuration,
                lastRunAttestation,
                lastRunRecoveryTimeActual,
                default);
        }

        // Adding the actual recovery time makes the generator hide the GA overload
        // and drop its optional defaults. Preserve named/partial positional calls
        // with the visible GA signature and a distinct factory for the new fields.
        // https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Definition of Last Run properties. </summary>
        /// <param name="lastRunOn"> Timestamp of the last run of this Drill. </param>
        /// <param name="lastRunState"> Status of the last run of this Drill. </param>
        /// <param name="lastRunDuration"> Timespan of the last run of this Drill. </param>
        /// <param name="lastRunAttestation"> Attestation state of the last run of this Drill. </param>
        /// <returns> A new <see cref="Models.DrillLastRunProperties"/> instance for mocking. </returns>
        public static DrillLastRunProperties DrillLastRunProperties(DateTimeOffset? lastRunOn = default, ResilienceManagementJobStatus? lastRunState = default, TimeSpan? lastRunDuration = default, DrillAttestation? lastRunAttestation = default)
        {
            return DrillLastRunPropertiesWithRecoveryTimeActual(lastRunOn, lastRunState, lastRunDuration, lastRunAttestation);
        }

        // Adding regional resiliency and fault eligibility makes the generator hide the GA overload
        // and drop its optional defaults. Preserve named/partial positional calls
        // with the visible GA signature and a distinct factory for the new fields.
        // https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Properties of a resource in a regional Resiliency Drill. </summary>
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
        /// <param name="faultEligibility">
        /// Normal fault eligibility for a drill resource. Currently populated for regional resources only.
        /// Omitted until evaluated. Eligibility does not indicate inclusion or readiness,
        /// and force inclusion does not change this value.
        /// </param>
        /// <param name="faultIneligibleReason">
        /// Reason the resource is ineligible under normal fault inclusion policy. Currently populated for regional resources only.
        /// Contains the single applicable recovery-plan reason when Ineligible.
        /// Omitted when Eligible, Unknown, or not yet evaluated. Failed or incomplete recovery-plan reads do not establish non-inclusion.
        /// Binding and permission errors are reported separately in attentionReason and error fields.
        /// </param>
        /// <param name="regionalResiliencyStatus">
        /// Regional resiliency status reported by the selected regional protection solution.
        /// Resilient corresponds to an available true posture value; NotResilient corresponds to an available false value.
        /// Omitted when the posture is unknown or unavailable; unavailable data is not reported as NotResilient.
        /// </param>
        /// <param name="replicationMode">
        /// Replication mode of the selected regional protection solution.
        /// Omitted when no applicable mode is available.
        /// </param>
        /// <param name="advisorRegionalRecommendationId">
        /// Azure resource ID of the matching regional Advisor recommendation instance.
        /// The recommendation type is identified separately by advisorRecommendationTypeId.
        /// Omitted when no matching recommendation exists.
        /// </param>
        /// <returns> A new <see cref="Models.RegionalDrillResourceProperties"/> instance for mocking. </returns>
        public static RegionalDrillResourceProperties RegionalDrillResourcePropertiesWithRegionalResiliency(ResourceIdentifier resourceId = default, ResourceType resourceType = default, IEnumerable<string> activeLocations = default, IEnumerable<string> recoveryLocations = default, DrillResourceInclusionState? inclusionState = default, ResourceInclusionState? recoveryPlanInclusionState = default, RecoveryPlanExclusionReason? recoveryPlanExclusionReason = default, ResourceProtectionSolutionType? resourceProtectionSolutionType = default, DrillResourceReadinessState? readinessState = default, DrillResourceFaultState? faultState = default, FaultProperties faultProperties = default, DrillResourceForceInclusionState? forceInclusionState = default, DrillResourceAttentionReason attentionReason = default, string advisorRecommendationTypeId = default, ResilienceManagementErrorDetail rbacAssignmentError = default, ResilienceManagementErrorDetail monitoringRbacAssignmentError = default, ResilienceManagementProvisioningState? provisioningState = default, FaultEligibility? faultEligibility = default, FaultIneligibleReason? faultIneligibleReason = default, RegionalResiliencyStatus? regionalResiliencyStatus = default, ReplicationMode? replicationMode = default, ResourceIdentifier advisorRegionalRecommendationId = default)
        {
            activeLocations ??= new ChangeTrackingList<string>();
            recoveryLocations ??= new ChangeTrackingList<string>();

            return new RegionalDrillResourceProperties(
                resourceId,
                resourceType,
                (activeLocations ?? new ChangeTrackingList<string>()).ToList(),
                (recoveryLocations ?? new ChangeTrackingList<string>()).ToList(),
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
                DrillType.Regional,
                faultEligibility,
                faultIneligibleReason,
                default,
                regionalResiliencyStatus,
                replicationMode,
                advisorRegionalRecommendationId);
        }

        // Adding regional resiliency and fault eligibility makes the generator hide the GA overload
        // and drop its optional defaults. Preserve named/partial positional calls
        // with the visible GA signature and a distinct factory for the new fields.
        // https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary> Properties of a resource in a regional Resiliency Drill. </summary>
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
        /// <returns> A new <see cref="Models.RegionalDrillResourceProperties"/> instance for mocking. </returns>
        public static RegionalDrillResourceProperties RegionalDrillResourceProperties(ResourceIdentifier resourceId = default, ResourceType resourceType = default, IEnumerable<string> activeLocations = default, IEnumerable<string> recoveryLocations = default, DrillResourceInclusionState? inclusionState = default, ResourceInclusionState? recoveryPlanInclusionState = default, RecoveryPlanExclusionReason? recoveryPlanExclusionReason = default, ResourceProtectionSolutionType? resourceProtectionSolutionType = default, DrillResourceReadinessState? readinessState = default, DrillResourceFaultState? faultState = default, FaultProperties faultProperties = default, DrillResourceForceInclusionState? forceInclusionState = default, DrillResourceAttentionReason attentionReason = default, string advisorRecommendationTypeId = default, ResilienceManagementErrorDetail rbacAssignmentError = default, ResilienceManagementErrorDetail monitoringRbacAssignmentError = default, ResilienceManagementProvisioningState? provisioningState = default)
        {
            return RegionalDrillResourcePropertiesWithRegionalResiliency(resourceId, resourceType, activeLocations, recoveryLocations, inclusionState, recoveryPlanInclusionState, recoveryPlanExclusionReason, resourceProtectionSolutionType, readinessState, faultState, faultProperties, forceInclusionState, attentionReason, advisorRecommendationTypeId, rbacAssignmentError, monitoringRbacAssignmentError, provisioningState);
        }

        // Adding fault eligibility makes the generator hide the GA overload
        // and drop its optional defaults. Preserve named/partial positional calls
        // with the visible GA signature and a distinct factory for the new fields.
        // https://github.com/Azure/azure-sdk-for-net/issues/65616
        /// <summary>
        /// Properties of the Resiliency Drill Resource
        /// Please note this is the abstract base class. The derived classes available for instantiation are: <see cref="Models.RegionalDrillResourceProperties"/> and <see cref="Models.ZonalDrillResourceProperties"/>.
        /// </summary>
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
        /// <param name="drillType"> The discriminator for the Drill Resource object hierarchy. Matches the parent Drill type. </param>
        /// <param name="faultEligibility">
        /// Normal fault eligibility for a drill resource. Currently populated for regional resources only.
        /// Omitted until evaluated. Eligibility does not indicate inclusion or readiness,
        /// and force inclusion does not change this value.
        /// </param>
        /// <param name="faultIneligibleReason">
        /// Reason the resource is ineligible under normal fault inclusion policy. Currently populated for regional resources only.
        /// Contains the single applicable recovery-plan reason when Ineligible.
        /// Omitted when Eligible, Unknown, or not yet evaluated. Failed or incomplete recovery-plan reads do not establish non-inclusion.
        /// Binding and permission errors are reported separately in attentionReason and error fields.
        /// </param>
        /// <returns> A new <see cref="Models.DrillResourceProperties"/> instance for mocking. </returns>
        public static DrillResourceProperties DrillResourcePropertiesWithFaultEligibility(ResourceIdentifier resourceId = default, ResourceType resourceType = default, IEnumerable<string> activeLocations = default, IEnumerable<string> recoveryLocations = default, DrillResourceInclusionState? inclusionState = default, ResourceInclusionState? recoveryPlanInclusionState = default, RecoveryPlanExclusionReason? recoveryPlanExclusionReason = default, ResourceProtectionSolutionType? resourceProtectionSolutionType = default, DrillResourceReadinessState? readinessState = default, DrillResourceFaultState? faultState = default, FaultProperties faultProperties = default, DrillResourceForceInclusionState? forceInclusionState = default, DrillResourceAttentionReason attentionReason = default, string advisorRecommendationTypeId = default, ResilienceManagementErrorDetail rbacAssignmentError = default, ResilienceManagementErrorDetail monitoringRbacAssignmentError = default, ResilienceManagementProvisioningState? provisioningState = default, string drillType = default, FaultEligibility? faultEligibility = default, FaultIneligibleReason? faultIneligibleReason = default)
        {
            activeLocations ??= new ChangeTrackingList<string>();
            recoveryLocations ??= new ChangeTrackingList<string>();

            return new UnknownDrillResourceProperties(
                resourceId,
                resourceType,
                (activeLocations ?? new ChangeTrackingList<string>()).ToList(),
                (recoveryLocations ?? new ChangeTrackingList<string>()).ToList(),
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
                drillType is null ? default : new DrillType(drillType),
                faultEligibility,
                faultIneligibleReason,
                default);
        }
    }
}
