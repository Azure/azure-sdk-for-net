// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Azure;
using Azure.Core;
using Azure.ResourceManager.Models;
using Azure.ResourceManager.Resources.Models;
using Azure.ResourceManager.WorkloadOrchestration;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.WorkloadOrchestration.Models
{
    /// <summary> A factory class for creating instances of the models for mocking. </summary>
    [CodeGenSuppress("BulkPublishTargetDetails", typeof(ResourceIdentifier), typeof(IEnumerable<EdgeSolutionDependencyContent>), typeof(string), typeof(ResourceIdentifier), typeof(string))]
    [CodeGenSuppress("BulkPublishTargetDetails", typeof(ResourceIdentifier), typeof(string))]
    [CodeGenSuppress("EdgeConfigTemplateVersionProperties", typeof(BinaryData), typeof(Nullable<WorkloadOrchestrationProvisioningState>))]
    [CodeGenSuppress("EdgeDynamicSchemaProperties", typeof(string), typeof(Nullable<EdgeSchemaConfigurationType>), typeof(Nullable<EdgeSchemaConfigurationModelType>), typeof(Nullable<WorkloadOrchestrationProvisioningState>))]
    [CodeGenSuppress("EdgeSchemaVersionProperties", typeof(BinaryData), typeof(Nullable<WorkloadOrchestrationProvisioningState>))]
    [CodeGenSuppress("EdgeSolutionPatchProperties")]
    [CodeGenSuppress("EdgeSolutionProperties", typeof(string), typeof(string), typeof(IEnumerable<AvailableSolutionTemplateVersion>), typeof(Nullable<WorkloadOrchestrationProvisioningState>))]
    [CodeGenSuppress("EdgeSolutionTemplateVersionProperties", typeof(BinaryData), typeof(IDictionary<string, BinaryData>), typeof(Nullable<SolutionVersionOrchestratorType>), typeof(Nullable<SolutionTemplateVersionValidationState>), typeof(Nullable<WorkloadOrchestrationProvisioningState>))]
    [CodeGenSuppress("EdgeSolutionTemplateVersionProperties", typeof(string), typeof(IDictionary<string, BinaryData>), typeof(Nullable<SolutionVersionOrchestratorType>), typeof(Nullable<WorkloadOrchestrationProvisioningState>))]
    [CodeGenSuppress("EdgeContextProperties", typeof(string), typeof(IEnumerable<ContextCapability>), typeof(IEnumerable<ContextHierarchy>), typeof(Nullable<WorkloadOrchestrationProvisioningState>))]
    [CodeGenSuppress("EdgeSolutionVersionProperties", typeof(string), typeof(Nullable<int>), typeof(string), typeof(BinaryData), typeof(BinaryData), typeof(IDictionary<string, BinaryData>), typeof(string), typeof(string), typeof(Nullable<SolutionInstanceState>), typeof(SolutionVersionStage), typeof(IEnumerable<SolutionVersionStage>), typeof(string), typeof(IEnumerable<EdgeSolutionDependency>), typeof(ResponseError), typeof(string), typeof(string), typeof(Nullable<EdgeJobType>), typeof(Nullable<WorkloadOrchestrationProvisioningState>))]
    [CodeGenSuppress("EdgeSolutionVersionProperties", typeof(string), typeof(Nullable<int>), typeof(string), typeof(string), typeof(string), typeof(IDictionary<string, BinaryData>), typeof(string), typeof(string), typeof(Nullable<SolutionInstanceState>), typeof(string), typeof(IEnumerable<EdgeSolutionDependency>), typeof(ResponseError), typeof(string), typeof(Nullable<EdgeJobType>), typeof(Nullable<WorkloadOrchestrationProvisioningState>))]
    public static partial class ArmWorkloadOrchestrationModelFactory
    {
        // Keep the shipped parameter order so that calls passing a positional null remain unambiguous.
        /// <summary> Creates a new instance of <see cref="Models.BulkPublishTargetDetails"/> for mocking. </summary>
        /// <param name="targetId"> ArmId of Target. </param>
        /// <param name="solutionInstanceName"> Name of the solution instance. </param>
        /// <param name="solutionDependencies"> Solution dependencies. </param>
        /// <param name="solutionVersionId"> ArmId of Target Solution Version. </param>
        /// <param name="solutionConfiguration"> Configuration of solution. </param>
        /// <returns> A new <see cref="Models.BulkPublishTargetDetails"/> instance for mocking. </returns>
        public static BulkPublishTargetDetails BulkPublishTargetDetails(
            ResourceIdentifier targetId = default,
            string solutionInstanceName = default,
            IEnumerable<EdgeSolutionDependencyContent> solutionDependencies = default,
            ResourceIdentifier solutionVersionId = default,
            string solutionConfiguration = default)
            => new BulkPublishTargetDetails(
                targetId,
                (solutionDependencies ?? new ChangeTrackingList<EdgeSolutionDependencyContent>()).ToList(),
                solutionInstanceName,
                solutionVersionId,
                solutionConfiguration,
                default);

        // Preserve 1.0.1 binary compatibility while ensuring SolutionDependencies is initialized to a non-null collection.
        /// <summary> Bulk publish target details. </summary>
        /// <param name="targetId"> ArmId of Target. </param>
        /// <param name="solutionInstanceName"> Name of the solution instance. </param>
        /// <returns> A new <see cref="Models.BulkPublishTargetDetails"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static BulkPublishTargetDetails BulkPublishTargetDetails(ResourceIdentifier targetId, string solutionInstanceName)
            => BulkPublishTargetDetails(targetId, solutionInstanceName, solutionDependencies: default);

        // Preserve 1.0.1 binary compatibility while ensuring AvailableSolutionTemplateVersions is initialized to a non-null collection.
        /// <summary> The updatable properties of the Solution. </summary>
        /// <returns> A new <see cref="Models.EdgeSolutionPatchProperties"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static EdgeSolutionPatchProperties EdgeSolutionPatchProperties()
            => EdgeSolutionPatchProperties(solutionTemplateId: default);

        // Keep '= default' optional parameters on the primary BinaryData overload; when the custom obsolete string overload is present, the generator omits default values from the generated signature.
        /// <summary> Creates a new instance of <see cref="Models.EdgeConfigTemplateVersionProperties"/> for mocking. </summary>
        /// <param name="configurationsData"> Configuration values. </param>
        /// <param name="provisioningState"> Provisioning state of resource. </param>
        /// <returns> A new <see cref="Models.EdgeConfigTemplateVersionProperties"/> instance for mocking. </returns>
        public static EdgeConfigTemplateVersionProperties EdgeConfigTemplateVersionProperties(
            BinaryData configurationsData = default,
            WorkloadOrchestrationProvisioningState? provisioningState = default)
            => new EdgeConfigTemplateVersionProperties(configurationsData, provisioningState, default);

        // Preserve GA 1.0.1 ModelFactory overload after configurations changed to BinaryData (configurationsData).
        /// <summary> Config Template Version Properties. </summary>
        /// <param name="configurations"> Configuration values. </param>
        /// <param name="provisioningState"> Provisioning state of resource. </param>
        /// <returns> A new <see cref="Models.EdgeConfigTemplateVersionProperties"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This method is obsolete and will be removed in a future version. Please use EdgeConfigTemplateVersionProperties(BinaryData, WorkloadOrchestrationProvisioningState?) instead.", false)]
        public static EdgeConfigTemplateVersionProperties EdgeConfigTemplateVersionProperties(
            string configurations,
            WorkloadOrchestrationProvisioningState? provisioningState = default)
            => EdgeConfigTemplateVersionProperties(BinaryDataStringShim.FromString(configurations), provisioningState);

        // Keep '= default' optional parameters on the primary BinaryData overload; when the custom obsolete string overload is present, the generator omits default values from the generated signature.
        /// <summary> Creates a new instance of <see cref="Models.EdgeSchemaVersionProperties"/> for mocking. </summary>
        /// <param name="valueData"> Value of schema version. </param>
        /// <param name="provisioningState"> Provisioning state of resource. </param>
        /// <returns> A new <see cref="Models.EdgeSchemaVersionProperties"/> instance for mocking. </returns>
        public static EdgeSchemaVersionProperties EdgeSchemaVersionProperties(
            BinaryData valueData = default,
            WorkloadOrchestrationProvisioningState? provisioningState = default)
            => new EdgeSchemaVersionProperties(valueData, provisioningState, default);

        // Preserve GA 1.0.1 ModelFactory overload after value changed to BinaryData (valueData).
        /// <summary> Schema Version Properties. </summary>
        /// <param name="value"> Value of schema version. </param>
        /// <param name="provisioningState"> Provisioning state of resource. </param>
        /// <returns> A new <see cref="Models.EdgeSchemaVersionProperties"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This method is obsolete and will be removed in a future version. Please use EdgeSchemaVersionProperties(BinaryData, WorkloadOrchestrationProvisioningState?) instead.", false)]
        public static EdgeSchemaVersionProperties EdgeSchemaVersionProperties(
            string value,
            WorkloadOrchestrationProvisioningState? provisioningState = default)
            => EdgeSchemaVersionProperties(BinaryDataStringShim.FromString(value), provisioningState);

        // Keep the shipped parameter order with BinaryData configurationsData and append validationState.
        /// <summary> Creates a new instance of <see cref="Models.EdgeSolutionTemplateVersionProperties"/> for mocking. </summary>
        /// <param name="configurationsData"> Config expressions for this solution version. </param>
        /// <param name="specification"> App components spec. </param>
        /// <param name="orchestratorType"> Orchestrator type. </param>
        /// <param name="provisioningState"> Provisioning state of resource. </param>
        /// <param name="validationState"> Internal State of resource. </param>
        /// <returns> A new <see cref="Models.EdgeSolutionTemplateVersionProperties"/> instance for mocking. </returns>
        public static EdgeSolutionTemplateVersionProperties EdgeSolutionTemplateVersionProperties(
            BinaryData configurationsData = default,
            IDictionary<string, BinaryData> specification = default,
            SolutionVersionOrchestratorType? orchestratorType = default,
            WorkloadOrchestrationProvisioningState? provisioningState = default,
            SolutionTemplateVersionValidationState? validationState = default)
            => new EdgeSolutionTemplateVersionProperties(
                configurationsData,
                specification ?? new ChangeTrackingDictionary<string, BinaryData>(),
                orchestratorType,
                validationState,
                provisioningState,
                default);

        // Preserve GA 1.0.1 ModelFactory overload after configurations changed to BinaryData (configurationsData).
        /// <summary> Solution Template Version Properties. </summary>
        /// <param name="configurations"> Config expressions for this solution version. </param>
        /// <param name="specification"> App components spec. </param>
        /// <param name="orchestratorType"> Orchestrator type. </param>
        /// <param name="provisioningState"> Provisioning state of resource. </param>
        /// <returns> A new <see cref="Models.EdgeSolutionTemplateVersionProperties"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This method is obsolete and will be removed in a future version. Please use EdgeSolutionTemplateVersionProperties(BinaryData, IDictionary<string, BinaryData>, SolutionVersionOrchestratorType?, WorkloadOrchestrationProvisioningState?, SolutionTemplateVersionValidationState?) instead.", false)]
        public static EdgeSolutionTemplateVersionProperties EdgeSolutionTemplateVersionProperties(
            string configurations,
            IDictionary<string, BinaryData> specification = default,
            SolutionVersionOrchestratorType? orchestratorType = default,
            WorkloadOrchestrationProvisioningState? provisioningState = default)
            => EdgeSolutionTemplateVersionProperties(
                BinaryDataStringShim.FromString(configurations),
                specification,
                orchestratorType,
                provisioningState,
                validationState: default);

        // Keep the shipped parameters first so positional, named, and null calls retain their source behavior.
        /// <summary> Creates a new instance of <see cref="Models.EdgeDynamicSchemaProperties"/> for mocking. </summary>
        /// <param name="configurationType"> Type of configuration. </param>
        /// <param name="configurationModel"> Type of configuration model. </param>
        /// <param name="provisioningState"> Provisioning state of resource. </param>
        /// <param name="displayName"> Display name of the dynamic schema. </param>
        /// <returns> A new <see cref="Models.EdgeDynamicSchemaProperties"/> instance for mocking. </returns>
        public static EdgeDynamicSchemaProperties EdgeDynamicSchemaProperties(
            EdgeSchemaConfigurationType? configurationType = default,
            EdgeSchemaConfigurationModelType? configurationModel = default,
            WorkloadOrchestrationProvisioningState? provisioningState = default,
            string displayName = default)
            => new EdgeDynamicSchemaProperties(displayName, configurationType, configurationModel, provisioningState, default);

        // Keep the shipped parameters first so positional, named, and null calls retain their source behavior.
        /// <summary> Creates a new instance of <see cref="Models.EdgeSolutionProperties"/> for mocking. </summary>
        /// <param name="solutionTemplateId"> Solution template Id. </param>
        /// <param name="availableSolutionTemplateVersions"> List of latest revisions for available solution template versions. </param>
        /// <param name="provisioningState"> Provisioning state of resource. </param>
        /// <param name="displayName"> Display name of the solution. </param>
        /// <returns> A new <see cref="Models.EdgeSolutionProperties"/> instance for mocking. </returns>
        public static EdgeSolutionProperties EdgeSolutionProperties(
            string solutionTemplateId = default,
            IEnumerable<AvailableSolutionTemplateVersion> availableSolutionTemplateVersions = default,
            WorkloadOrchestrationProvisioningState? provisioningState = default,
            string displayName = default)
            => new EdgeSolutionProperties(
                solutionTemplateId,
                displayName,
                (availableSolutionTemplateVersions ?? new ChangeTrackingList<AvailableSolutionTemplateVersion>()).ToList(),
                provisioningState,
                default);

        // Keep the shipped parameters first so positional, named, and null calls retain their source behavior.
        /// <summary> Creates a new instance of <see cref="Models.EdgeContextProperties"/> for mocking. </summary>
        /// <param name="capabilities"> List of Capabilities. </param>
        /// <param name="hierarchies"> List of Hierarchies. </param>
        /// <param name="provisioningState"> Provisioning state of resource. </param>
        /// <param name="uniqueIdentifier"> A unique identifier for the context, generated by the system. </param>
        /// <returns> A new <see cref="Models.EdgeContextProperties"/> instance for mocking. </returns>
        public static EdgeContextProperties EdgeContextProperties(
            IEnumerable<ContextCapability> capabilities = default,
            IEnumerable<ContextHierarchy> hierarchies = default,
            WorkloadOrchestrationProvisioningState? provisioningState = default,
            string uniqueIdentifier = default)
            => new EdgeContextProperties(
                uniqueIdentifier,
                (capabilities ?? new ChangeTrackingList<ContextCapability>()).ToList(),
                (hierarchies ?? new ChangeTrackingList<ContextHierarchy>()).ToList(),
                provisioningState,
                default);

        // Keep the shipped parameter order with BinaryData configuration properties and append new service fields.
        /// <summary> Creates a new instance of <see cref="Models.EdgeSolutionVersionProperties"/> for mocking. </summary>
        /// <param name="solutionTemplateVersionId"> Solution Template Version Id. </param>
        /// <param name="revision"> Revision number of resolved config for this solution version. </param>
        /// <param name="targetDisplayName"> Name of applicable target's display name. </param>
        /// <param name="configurationData"> Resolved configuration values. </param>
        /// <param name="targetLevelConfigurationData"> Configuration on the line level across all solution template versions. </param>
        /// <param name="specification"> App components spec. </param>
        /// <param name="reviewId"> Review id of resolved config for this solution version. </param>
        /// <param name="externalValidationId"> External validation id. </param>
        /// <param name="state"> State of solution instance. </param>
        /// <param name="solutionInstanceName"> Solution instance name. </param>
        /// <param name="solutionDependencies"> Solution Dependency Context. </param>
        /// <param name="errorDetails"> Error Details if any failure is there. </param>
        /// <param name="latestActionTrackingUri"> The URI for tracking the latest action performed on this solution version. </param>
        /// <param name="actionType"> The type of the latest action performed on this solution version. </param>
        /// <param name="provisioningState"> Provisioning state of resource. </param>
        /// <param name="currentStage"> Current Stage of revision. </param>
        /// <param name="stages"> Stages of revision. </param>
        /// <param name="latestActionTriggeredBy"> Object Id of user who triggered the latest action on this solution version. </param>
        /// <returns> A new <see cref="Models.EdgeSolutionVersionProperties"/> instance for mocking. </returns>
        public static EdgeSolutionVersionProperties EdgeSolutionVersionProperties(
            string solutionTemplateVersionId = default,
            int? revision = default,
            string targetDisplayName = default,
            BinaryData configurationData = default,
            BinaryData targetLevelConfigurationData = default,
            IDictionary<string, BinaryData> specification = default,
            string reviewId = default,
            string externalValidationId = default,
            SolutionInstanceState? state = default,
            string solutionInstanceName = default,
            IEnumerable<EdgeSolutionDependency> solutionDependencies = default,
            ResponseError errorDetails = default,
            string latestActionTrackingUri = default,
            EdgeJobType? actionType = default,
            WorkloadOrchestrationProvisioningState? provisioningState = default,
            SolutionVersionStage currentStage = default,
            IEnumerable<SolutionVersionStage> stages = default,
            string latestActionTriggeredBy = default)
            => new EdgeSolutionVersionProperties(
                solutionTemplateVersionId,
                revision,
                targetDisplayName,
                configurationData,
                targetLevelConfigurationData,
                specification ?? new ChangeTrackingDictionary<string, BinaryData>(),
                reviewId,
                externalValidationId,
                state,
                currentStage,
                (stages ?? new ChangeTrackingList<SolutionVersionStage>()).ToList(),
                solutionInstanceName,
                (solutionDependencies ?? new ChangeTrackingList<EdgeSolutionDependency>()).ToList(),
                errorDetails,
                latestActionTrackingUri,
                latestActionTriggeredBy,
                actionType,
                provisioningState,
                default);

        // Preserve 1.0.1 binary compatibility after configuration and targetLevelConfiguration changed to BinaryData while ensuring Stages is initialized.
        /// <summary> Solution Version Properties. </summary>
        /// <param name="solutionTemplateVersionId"> Solution Template Version Id. </param>
        /// <param name="revision"> Revision number of resolved config for this solution version. </param>
        /// <param name="targetDisplayName"> Name of applicable target's display name. </param>
        /// <param name="configuration"> Resolved configuration values. </param>
        /// <param name="targetLevelConfiguration"> Configuration on the line level across all solution template versions. </param>
        /// <param name="specification"> App components spec. </param>
        /// <param name="reviewId"> Review id of resolved config for this solution version. </param>
        /// <param name="externalValidationId"> External validation id. </param>
        /// <param name="state"> State of solution instance. </param>
        /// <param name="solutionInstanceName"> Solution instance name. </param>
        /// <param name="solutionDependencies"> Solution Dependency Context. </param>
        /// <param name="errorDetails"> Error Details if any failure is there. </param>
        /// <param name="latestActionTrackingUri"> The URI for tracking the latest action performed on this solution version. </param>
        /// <param name="actionType"> The type of the latest action performed on this solution version. </param>
        /// <param name="provisioningState"> Provisioning state of resource. </param>
        /// <returns> A new <see cref="Models.EdgeSolutionVersionProperties"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This method is obsolete and will be removed in a future version. Please use EdgeSolutionVersionProperties with BinaryData configurationData and targetLevelConfigurationData instead.", false)]
        public static EdgeSolutionVersionProperties EdgeSolutionVersionProperties(
            string solutionTemplateVersionId,
            int? revision,
            string targetDisplayName,
            string configuration,
            string targetLevelConfiguration,
            IDictionary<string, BinaryData> specification,
            string reviewId,
            string externalValidationId,
            SolutionInstanceState? state,
            string solutionInstanceName,
            IEnumerable<EdgeSolutionDependency> solutionDependencies,
            ResponseError errorDetails,
            string latestActionTrackingUri,
            EdgeJobType? actionType,
            WorkloadOrchestrationProvisioningState? provisioningState)
            => EdgeSolutionVersionProperties(
                solutionTemplateVersionId,
                revision,
                targetDisplayName,
                BinaryDataStringShim.FromString(configuration),
                BinaryDataStringShim.FromString(targetLevelConfiguration),
                specification,
                reviewId,
                externalValidationId,
                state,
                solutionInstanceName,
                solutionDependencies,
                errorDetails,
                latestActionTrackingUri,
                actionType,
                provisioningState,
                currentStage: default);

        /// <summary> Initializes a new instance of <see cref="Models.EdgeSolutionTemplateProperties"/>. </summary>
        /// <param name="description"> Description of Solution template. </param>
        /// <param name="capabilities"> List of capabilities. </param>
        /// <param name="latestVersion"> Latest solution template version. </param>
        /// <param name="state"> State of resource. </param>
        /// <param name="isExternalValidationEnabled"> Flag to enable external validation. </param>
        /// <param name="provisioningState"> Provisioning state of resource. </param>
        /// <returns> A new <see cref="Models.EdgeSolutionTemplateProperties"/> instance for mocking. </returns>
        public static EdgeSolutionTemplateProperties EdgeSolutionTemplateProperties(string description, IEnumerable<string> capabilities, string latestVersion, EdgeResourceState? state, bool? isExternalValidationEnabled, WorkloadOrchestrationProvisioningState? provisioningState)
            => EdgeSolutionTemplateProperties(null, description, capabilities, latestVersion, state, isExternalValidationEnabled, provisioningState);

        /// <summary> Initializes a new instance of <see cref="Models.EdgeConfigTemplateProperties"/>. </summary>
        /// <param name="description"> Description of config template. </param>
        /// <param name="latestVersion"> Latest config template version. </param>
        /// <param name="provisioningState"> Provisioning state of resource. </param>
        /// <returns> A new <see cref="Models.EdgeConfigTemplateProperties"/> instance for mocking. </returns>
        public static EdgeConfigTemplateProperties EdgeConfigTemplateProperties(string description, string latestVersion, WorkloadOrchestrationProvisioningState? provisioningState)
            => EdgeConfigTemplateProperties(null, description, latestVersion, provisioningState);
    }
}
