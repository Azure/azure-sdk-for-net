// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.ResilienceManagement.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.ResilienceManagement.Tests
{
    public class RequestModelTests
    {
        private static readonly ModelReaderWriterOptions WireOptions = new ModelReaderWriterOptions("W");

        [Test]
        public void ReprotectContentAcceptsSelectedResources()
        {
            var resourceId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/test/providers/Microsoft.Compute/virtualMachines/test");
            var data = BinaryData.FromString("{\"reprotectProperties\":{\"reprotectRequestProperties\":{\"selectedResourceIds\":[]}}}");
            var content = ModelReaderWriter.Read<DrillRunReprotectContent>(data, WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            content.ReprotectRequestSelectedResourceIds.Add(resourceId);

            Assert.That(content.ReprotectRequestSelectedResourceIds, Is.EquivalentTo(new[] { resourceId }));
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(content, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            JsonElement selectedResources = json.RootElement.GetProperty("reprotectProperties").GetProperty("reprotectRequestProperties").GetProperty("selectedResourceIds");
            Assert.That(selectedResources.GetArrayLength(), Is.EqualTo(1));
            Assert.That(selectedResources[0].GetString(), Is.EqualTo(resourceId.ToString()));

            var roundTrip = ModelReaderWriter.Read<DrillRunReprotectContent>(
                ModelReaderWriter.Write(content, WireOptions, AzureResourceManagerResilienceManagementContext.Default),
                WireOptions,
                AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(roundTrip.ReprotectRequestSelectedResourceIds, Is.EquivalentTo(new[] { resourceId }));
        }

        [Test]
        public void ReprotectContentCanTargetAllResources()
        {
            var data = BinaryData.FromString("{\"reprotectProperties\":{}}");
            var content = ModelReaderWriter.Read<DrillRunReprotectContent>(data, WireOptions, AzureResourceManagerResilienceManagementContext.Default);

            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(content, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(json.RootElement.GetProperty("reprotectProperties").ValueKind, Is.EqualTo(JsonValueKind.Object));
        }

        [Test]
        public void ReprotectContentPreservesUnknownProperties()
        {
            var data = BinaryData.FromString("{\"reprotectProperties\":{},\"futureProperty\":true}");
            var options = new ModelReaderWriterOptions("J");
            var content = ModelReaderWriter.Read<DrillRunReprotectContent>(data, options, AzureResourceManagerResilienceManagementContext.Default);

            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(content, options, AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(json.RootElement.GetProperty("futureProperty").GetBoolean(), Is.True);
        }

        [Test]
        public void GoalAssignmentBooleanKeepsWireName()
        {
            var properties = new GoalAssignmentProperties(true)
            {
                IsRegionalResiliencyRequired = false
            };

            Assert.That(properties.IsZonalResiliencyRequired, Is.True);
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(properties, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(json.RootElement.GetProperty("requireZonalResiliency").GetBoolean(), Is.True);
            Assert.That(json.RootElement.GetProperty("requireRegionalResiliency").GetBoolean(), Is.False);
            Assert.That(json.RootElement.TryGetProperty("IsZonalResiliencyRequired", out _), Is.False);
        }

        [Test]
        public void GoalRequirementKeepsZonalContext()
        {
            var data = BinaryData.FromString("{\"assignmentId\":\"/providers/Microsoft.Management/serviceGroups/test/providers/Microsoft.AzureResilienceManagement/goalAssignments/test\",\"zonalResiliency\":{\"required\":true}}");
            var goals = ModelReaderWriter.Read<ResilienceManagementGoalsInfo>(data, WireOptions, AzureResourceManagerResilienceManagementContext.Default);

            Assert.That(goals.IsZonalResiliencyRequired, Is.True);
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(goals, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(json.RootElement.GetProperty("zonalResiliency").GetProperty("required").GetBoolean(), Is.True);
        }

        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(null, true)]
        [TestCase(true, null)]
        [TestCase(true, true)]
        [TestCase(false, false)]
        [TestCase(null, false)]
        [TestCase(false, null)]
        [TestCase(null, null)]
        public void GoalRequirementsKeepIndependentContexts(bool? zonal, bool? regional)
        {
            var goals = ArmResilienceManagementModelFactory.ResilienceManagementGoalsInfoWithRequirements(
                assignmentId: new ResourceIdentifier("/providers/Microsoft.Management/serviceGroups/test/providers/Microsoft.AzureResilienceManagement/goalAssignments/test"),
                zonalResiliency: zonal.HasValue ? ArmResilienceManagementModelFactory.UnifiedResilienceItemGoalRequirement(isRequired: zonal.Value) : null,
                regionalResiliency: regional.HasValue ? ArmResilienceManagementModelFactory.UnifiedResilienceItemGoalRequirement(isRequired: regional.Value) : null);

            Assert.That(goals.ZonalResiliency?.IsRequired, Is.EqualTo(zonal));
            Assert.That(goals.RegionalResiliency?.IsRequired, Is.EqualTo(regional));
            Assert.That(goals.IsZonalResiliencyRequired, Is.EqualTo(zonal));
            BinaryData data = ModelReaderWriter.Write(goals, WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            using JsonDocument json = JsonDocument.Parse(data);
            if (zonal.HasValue)
            {
                Assert.That(json.RootElement.GetProperty("zonalResiliency").GetProperty("required").GetBoolean(), Is.EqualTo(zonal.Value));
            }
            else
            {
                Assert.That(json.RootElement.TryGetProperty("zonalResiliency", out _), Is.False);
            }
            if (regional.HasValue)
            {
                Assert.That(json.RootElement.GetProperty("regionalResiliency").GetProperty("required").GetBoolean(), Is.EqualTo(regional.Value));
            }
            else
            {
                Assert.That(json.RootElement.TryGetProperty("regionalResiliency", out _), Is.False);
            }

            var roundTrip = ModelReaderWriter.Read<ResilienceManagementGoalsInfo>(data, WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(roundTrip.ZonalResiliency?.IsRequired, Is.EqualTo(zonal));
            Assert.That(roundTrip.RegionalResiliency?.IsRequired, Is.EqualTo(regional));
            Assert.That(roundTrip.IsZonalResiliencyRequired, Is.EqualTo(zonal));
        }

        [TestCase(true)]
        [TestCase(false)]
        [TestCase(null)]
        public void LegacyGoalFactoryAcceptsOptionalArguments(bool? zonal)
        {
            var namedOnly = ArmResilienceManagementModelFactory.ResilienceManagementGoalsInfo(isZonalResiliencyRequired: zonal);
            Assert.That(namedOnly.AssignmentId, Is.Null);
            Assert.That(namedOnly.IsZonalResiliencyRequired, Is.EqualTo(zonal));
            Assert.That(namedOnly.ZonalResiliency?.IsRequired, Is.EqualTo(zonal));
            Assert.That(namedOnly.RegionalResiliency, Is.Null);

            var assignmentId = new ResourceIdentifier("/providers/Microsoft.Management/serviceGroups/test/providers/Microsoft.AzureResilienceManagement/goalAssignments/test");
            var assignmentOnly = ArmResilienceManagementModelFactory.ResilienceManagementGoalsInfo(assignmentId);
            Assert.That(assignmentOnly.AssignmentId, Is.EqualTo(assignmentId));
            Assert.That(assignmentOnly.ZonalResiliency, Is.Null);

            var defaults = ArmResilienceManagementModelFactory.ResilienceManagementGoalsInfo();
            Assert.That(defaults.AssignmentId, Is.Null);
            Assert.That(defaults.ZonalResiliency, Is.Null);
        }

        [TestCase(true)]
        [TestCase(false)]
        [TestCase(null)]
        public void LegacyGoalFactoryPreservesZonalRequirement(bool? zonal)
        {
            Func<ResourceIdentifier, bool?, ResilienceManagementGoalsInfo> factory =
                ArmResilienceManagementModelFactory.ResilienceManagementGoalsInfo;
            var assignmentId = new ResourceIdentifier("/providers/Microsoft.Management/serviceGroups/test/providers/Microsoft.AzureResilienceManagement/goalAssignments/test");
            var goals = factory(assignmentId, zonal);

            Assert.That(goals.AssignmentId, Is.EqualTo(assignmentId));
            Assert.That(goals.ZonalResiliency?.IsRequired, Is.EqualTo(zonal));
            Assert.That(goals.IsZonalResiliencyRequired, Is.EqualTo(zonal));
            Assert.That(goals.RegionalResiliency, Is.Null);
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(goals, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(json.RootElement.TryGetProperty("regionalResiliency", out _), Is.False);
            Assert.That(json.RootElement.TryGetProperty("zonalResiliency", out JsonElement requirement), Is.EqualTo(zonal.HasValue));
            if (zonal.HasValue)
            {
                Assert.That(requirement.GetProperty("required").GetBoolean(), Is.EqualTo(zonal.Value));
            }
        }

        [Test]
        public void UnifiedItemPreservesGaZonalPosture()
        {
            var data = BinaryData.FromString("{\"resiliencyPosture\":{\"zonalResiliency\":{\"enabledResourceCount\":3},\"regionalResiliency\":{\"enabledResourceCount\":7}}}");
            var properties = ModelReaderWriter.Read<UnifiedResilienceItemProperties>(data, WireOptions, AzureResourceManagerResilienceManagementContext.Default);

            Assert.That(properties.ZonalResiliency, Is.SameAs(properties.ResiliencyPosture.ZonalResiliency));
            Assert.That(properties.ZonalResiliency.EnabledResourceCount, Is.EqualTo(3));
            Assert.That(properties.ResiliencyPosture.RegionalResiliency.EnabledResourceCount, Is.EqualTo(7));

            var legacyFactory = ArmResilienceManagementModelFactory.UnifiedResilienceItemProperties(
                null, null, properties.ZonalResiliency, null, default);
            Assert.That(legacyFactory.ZonalResiliency, Is.SameAs(properties.ZonalResiliency));

            var namedOnly = ArmResilienceManagementModelFactory.UnifiedResilienceItemProperties(zonalResiliency: properties.ZonalResiliency);
            Assert.That(namedOnly.ZonalResiliency, Is.SameAs(properties.ZonalResiliency));
            Assert.That(namedOnly.ResiliencyPosture.RegionalResiliency, Is.Null);

            var fullPosture = ArmResilienceManagementModelFactory.UnifiedResilienceItemPropertiesWithResiliencyPosture(
                resiliencyPosture: properties.ResiliencyPosture);
            Assert.That(fullPosture.ResiliencyPosture, Is.SameAs(properties.ResiliencyPosture));
            Assert.That(fullPosture.ResiliencyPosture.RegionalResiliency.EnabledResourceCount, Is.EqualTo(7));

            var omittedPosture = ModelReaderWriter.Read<UnifiedResilienceItemProperties>(
                BinaryData.FromString("{}"), WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(omittedPosture.ResiliencyPosture, Is.Null);
            Assert.That(omittedPosture.ZonalResiliency, Is.Null);

            var nullPosture = ModelReaderWriter.Read<UnifiedResilienceItemProperties>(
                BinaryData.FromString("{\"resiliencyPosture\":null}"), WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(nullPosture.ResiliencyPosture, Is.Null);
            Assert.That(nullPosture.ZonalResiliency, Is.Null);

            var defaultFactory = ArmResilienceManagementModelFactory.UnifiedResilienceItemProperties();
            Assert.That(defaultFactory.ResiliencyPosture, Is.Null);
            Assert.That(defaultFactory.ZonalResiliency, Is.Null);

            var legacyNullFactory = ArmResilienceManagementModelFactory.UnifiedResilienceItemProperties(
                null, null, null, null, default);
            Assert.That(legacyNullFactory.ResiliencyPosture, Is.Null);
            Assert.That(legacyNullFactory.ZonalResiliency, Is.Null);

            var namedNullFactory = ArmResilienceManagementModelFactory.UnifiedResilienceItemProperties(zonalResiliency: null);
            Assert.That(namedNullFactory.ResiliencyPosture, Is.Null);
        }

        [Test]
        public void LegacyFactoriesPreservePartialPositionalArguments()
        {
            var serviceLevels = Array.Empty<ServiceLevelTarget>();
            var goalAssignment = ArmResilienceManagementModelFactory.GoalAssignmentProperties(true, serviceLevels);
            Assert.That(goalAssignment.IsZonalResiliencyRequired, Is.True);
            Assert.That(goalAssignment.ServiceLevelResources, Is.Empty);
            Assert.That(goalAssignment.IsRegionalResiliencyRequired, Is.Null);

            var goalResource = ArmResilienceManagementModelFactory.GoalResourceProperties(default, default, ResilienceManagementProvisioningState.Succeeded);
            Assert.That(goalResource.ProvisioningState, Is.EqualTo(ResilienceManagementProvisioningState.Succeeded));
            Assert.That(goalResource.RegionalResiliency, Is.Null);

            var failoverStatus = ArmResilienceManagementModelFactory.RecoveryPlanFailoverOperationStatus();
            var recoveryPlan = ArmResilienceManagementModelFactory.RecoveryPlanProperties(default, default, default, default, default, failoverStatus);
            Assert.That(recoveryPlan.LatestFailoverStatus, Is.SameAs(failoverStatus));
            Assert.That(recoveryPlan.ResiliencyPlanProperties, Is.Null);

            var recoveryResource = ArmResilienceManagementModelFactory.RecoveryResourceProperties(default, default, default, default, default, default, true);
            Assert.That(recoveryResource.IsAttentionRequired, Is.True);
            Assert.That(recoveryResource.InclusionDisabledReasons, Is.Empty);
            Assert.That(recoveryResource.ResourcePhysicalZones, Is.Empty);
            Assert.That(recoveryResource.AttentionReasons, Is.Empty);
            Assert.That(recoveryResource.ResourceProtectionSolutions, Is.Empty);

            var solution = ArmResilienceManagementModelFactory.ResourceProtectionSolutionSettings(default, ResourceProtectionStatus.Protected);
            Assert.That(solution.ProtectionStatus, Is.EqualTo(ResourceProtectionStatus.Protected));
            Assert.That(solution.ReplicationMode, Is.Null);
            Assert.That(solution.ActiveLocations, Is.Empty);
            Assert.That(solution.ActivePhysicalZones, Is.Empty);
            Assert.That(solution.RecoveryLocations, Is.Empty);
            Assert.That(solution.ReplicaResources, Is.Empty);

            var drillResource = ArmResilienceManagementModelFactory.ZonalDrillResourceProperties(
                default, default, default, default, default, default, default, default, default,
                default, default, default, default, default, default, default, default, new[] { "zone-1" });
            Assert.That(drillResource.ActivePhysicalZones, Is.EqualTo(new[] { "zone-1" }));
            Assert.That(drillResource.RecoveryPhysicalZones, Is.Empty);
            Assert.That(drillResource.ActiveLocations, Is.Empty);
            Assert.That(drillResource.RecoveryLocations, Is.Empty);
            Assert.That(drillResource.FaultEligibility, Is.Null);
            Assert.That(drillResource.FaultIneligibleReason, Is.Null);
        }

        [Test]
        public void AdditionalGaFactoriesPreservePartialPositionalAndNamedCalls()
        {
            var group = ArmResilienceManagementModelFactory.RecoveryGroupProperties("group", 2);
            Assert.That(group.GroupUniqueId, Is.EqualTo("group"));
            Assert.That(group.OrderId, Is.EqualTo(2));
            Assert.That(ArmResilienceManagementModelFactory.RecoveryGroupProperties(description: "named").Description, Is.EqualTo("named"));

            var error = ArmResilienceManagementModelFactory.ResilienceManagementJobErrorInfo("code");
            Assert.That(error.ErrorCode, Is.EqualTo("code"));
            Assert.That(ArmResilienceManagementModelFactory.ResilienceManagementJobErrorInfo(errorMessage: "named").ErrorMessage, Is.EqualTo("named"));

            var info = ArmResilienceManagementModelFactory.ResilienceManagementJobExtendedInfo(null, "details");
            Assert.That(info.DynamicErrorMessage, Is.EqualTo("details"));
            Assert.That(ArmResilienceManagementModelFactory.ResilienceManagementJobExtendedInfo(dynamicErrorMessage: "named").DynamicErrorMessage, Is.EqualTo("named"));
            var additional = ArmResilienceManagementModelFactory.ResilienceManagementJobAdditionalDetail(name: "detail", value: "value");
            var fullInfo = ArmResilienceManagementModelFactory.ResilienceManagementJobExtendedInfo(
                additionalDetails: new[] { additional });
            Assert.That(fullInfo.AdditionalDetails, Is.EqualTo(new[] { additional }));

            var job = ArmResilienceManagementModelFactory.RecoveryJobResourceProperties(
                default, default, default, default, default, default, default, default, default, default, "job");
            Assert.That(job.JobId, Is.EqualTo("job"));
            Assert.That(ArmResilienceManagementModelFactory.RecoveryJobResourceProperties(jobId: "named").JobId, Is.EqualTo("named"));
            Assert.That(ArmResilienceManagementModelFactory.RecoveryJobResourceProperties(recoveryGroupId: "group").RecoveryGroupId, Is.EqualTo("group"));

            Assert.That(ArmResilienceManagementModelFactory.DrillRunProperties(ResilienceManagementJobStatus.Completed).Status,
                Is.EqualTo(ResilienceManagementJobStatus.Completed));
            Assert.That(ArmResilienceManagementModelFactory.DrillRunProperties(operation: "named").Operation, Is.EqualTo("named"));
            Assert.That(ArmResilienceManagementModelFactory.DrillLastRunProperties(default, ResilienceManagementJobStatus.Completed).LastRunState,
                Is.EqualTo(ResilienceManagementJobStatus.Completed));
            Assert.That(ArmResilienceManagementModelFactory.DrillLastRunProperties(lastRunAttestation: DrillAttestation.AttestedSuccess).LastRunAttestation,
                Is.EqualTo(DrillAttestation.AttestedSuccess));
            Assert.That(ArmResilienceManagementModelFactory.DrillLastRunProperties(
                lastRunRecoveryTimeActual: TimeSpan.FromMinutes(5)).LastRunRecoveryTimeActual, Is.EqualTo(TimeSpan.FromMinutes(5)));
            Assert.That(ArmResilienceManagementModelFactory.DrillLastRunProperties().LastRunState, Is.Null);
            Assert.That(ArmResilienceManagementModelFactory.DrillLastRunProperties(
                default, ResilienceManagementJobStatus.Completed, default, default).LastRunState,
                Is.EqualTo(ResilienceManagementJobStatus.Completed));

            var resourceId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/test/providers/Microsoft.Compute/virtualMachines/test");
            Assert.That(ArmResilienceManagementModelFactory.RegionalDrillResourceProperties(resourceId).ResourceId, Is.EqualTo(resourceId));
            Assert.That(ArmResilienceManagementModelFactory.RegionalDrillResourceProperties(resourceId: resourceId).ResourceId, Is.EqualTo(resourceId));
            Assert.That(ArmResilienceManagementModelFactory.DrillResourceProperties(resourceId).ResourceId, Is.EqualTo(resourceId));
            Assert.That(ArmResilienceManagementModelFactory.DrillResourceProperties(resourceId: resourceId).ResourceId, Is.EqualTo(resourceId));
        }

        [Test]
        public void LegacyFactoriesKeepOptionalAndDefaultLiteralCallsUnambiguous()
        {
            Assert.That(ArmResilienceManagementModelFactory.GoalAssignmentProperties().ServiceLevelResources, Is.Empty);
            Assert.That(ArmResilienceManagementModelFactory.GoalAssignmentProperties(default, default).ServiceLevelResources, Is.Empty);
            Assert.That(ArmResilienceManagementModelFactory.GoalAssignmentProperties(isZonalResiliencyRequired: true).IsZonalResiliencyRequired, Is.True);

            Assert.That(ArmResilienceManagementModelFactory.GoalResourceProperties().RegionalResiliency, Is.Null);
            Assert.That(ArmResilienceManagementModelFactory.GoalResourceProperties(default, default, default).ProvisioningState, Is.Null);
            Assert.That(ArmResilienceManagementModelFactory.GoalResourceProperties(provisioningState: ResilienceManagementProvisioningState.Succeeded).ProvisioningState, Is.EqualTo(ResilienceManagementProvisioningState.Succeeded));

            Assert.That(ArmResilienceManagementModelFactory.RecoveryPlanProperties().LatestFailoverStatus, Is.Null);
            Assert.That(ArmResilienceManagementModelFactory.RecoveryPlanProperties(default, default, default, default, default, default).LatestFailoverStatus, Is.Null);
            var failoverStatus = ArmResilienceManagementModelFactory.RecoveryPlanFailoverOperationStatus();
            Assert.That(ArmResilienceManagementModelFactory.RecoveryPlanProperties(latestFailoverStatus: failoverStatus).LatestFailoverStatus, Is.SameAs(failoverStatus));

            Assert.That(ArmResilienceManagementModelFactory.RecoveryResourceProperties().IsAttentionRequired, Is.Null);
            Assert.That(ArmResilienceManagementModelFactory.RecoveryResourceProperties(default, default, default, default, default, default, default).IsAttentionRequired, Is.Null);
            Assert.That(ArmResilienceManagementModelFactory.RecoveryResourceProperties(isAttentionRequired: true).IsAttentionRequired, Is.True);

            Assert.That(ArmResilienceManagementModelFactory.ResourceProtectionSolutionSettings().ProtectionStatus, Is.Null);
            Assert.That(ArmResilienceManagementModelFactory.ResourceProtectionSolutionSettings(default, default).ProtectionStatus, Is.Null);
            Assert.That(ArmResilienceManagementModelFactory.ResourceProtectionSolutionSettings(protectionStatus: ResourceProtectionStatus.Protected).ProtectionStatus, Is.EqualTo(ResourceProtectionStatus.Protected));

            Assert.That(ArmResilienceManagementModelFactory.ZonalDrillResourceProperties().ActivePhysicalZones, Is.Empty);
            Assert.That(ArmResilienceManagementModelFactory.ZonalDrillResourceProperties(
                default, default, default, default, default, default, default, default, default,
                default, default, default, default, default, default, default, default, default).ActivePhysicalZones, Is.Empty);
            Assert.That(ArmResilienceManagementModelFactory.ZonalDrillResourceProperties(activePhysicalZones: new[] { "zone-1" }).ActivePhysicalZones, Is.EqualTo(new[] { "zone-1" }));
        }

        [Test]
        public void ExtendedFactoriesPreserveNewFieldsAndCollections()
        {
            var objectives = ArmResilienceManagementModelFactory.RegionalObjectives();
            var goalAssignment = ArmResilienceManagementModelFactory.GoalAssignmentPropertiesWithRegionalResiliency(
                isRegionalResiliencyRequired: true, regionalObjectives: objectives);
            Assert.That(goalAssignment.IsRegionalResiliencyRequired, Is.True);
            Assert.That(goalAssignment.RegionalObjectives, Is.SameAs(objectives));
            Assert.That(goalAssignment.ServiceLevelResources, Is.Empty);

            var regionalResiliency = ArmResilienceManagementModelFactory.GoalResourceResiliencyProperties();
            var goalResource = ArmResilienceManagementModelFactory.GoalResourcePropertiesWithRegionalResiliency(regionalResiliency: regionalResiliency);
            Assert.That(goalResource.RegionalResiliency, Is.SameAs(regionalResiliency));

            var planResiliency = ArmResilienceManagementModelFactory.InfrastructureResiliencyPlanProperties();
            var recoveryPlan = ArmResilienceManagementModelFactory.RecoveryPlanPropertiesWithResiliency(resiliencyPlanProperties: planResiliency);
            Assert.That(recoveryPlan.ResiliencyPlanProperties, Is.SameAs(planResiliency));

            var resourceResiliency = ArmResilienceManagementModelFactory.InfrastructureResiliencyResourceProperties();
            var solution = ArmResilienceManagementModelFactory.ResourceProtectionSolutionSettingsWithReplicationMode(
                replicationMode: ReplicationMode.ActiveActive, activeLocations: new[] { AzureLocation.WestUS },
                activePhysicalZones: new[] { "zone-1" }, recoveryLocations: new[] { "eastus" });
            Assert.That(solution.ReplicationMode, Is.EqualTo(ReplicationMode.ActiveActive));
            Assert.That(solution.ActiveLocations, Is.EqualTo(new[] { AzureLocation.WestUS }));
            Assert.That(solution.ActivePhysicalZones, Is.EqualTo(new[] { "zone-1" }));
            Assert.That(solution.RecoveryLocations, Is.EqualTo(new[] { "eastus" }));
            Assert.That(solution.ReplicaResources, Is.Empty);

            var recoveryResource = ArmResilienceManagementModelFactory.RecoveryResourcePropertiesWithResiliency(
                resourcePhysicalZones: new[] { "zone-1" }, inclusionDisabledReasons: new[] { ResourceInclusionDisabledReason.ResourceHighlyAvailable },
                attentionReasons: new[] { "attention" }, resourceProtectionSolutions: new[] { solution }, resiliencyResourceProperties: resourceResiliency);
            Assert.That(recoveryResource.ResiliencyResourceProperties, Is.SameAs(resourceResiliency));
            Assert.That(recoveryResource.ResourcePhysicalZones, Is.EqualTo(new[] { "zone-1" }));
            Assert.That(recoveryResource.InclusionDisabledReasons, Is.EqualTo(new[] { ResourceInclusionDisabledReason.ResourceHighlyAvailable }));
            Assert.That(recoveryResource.AttentionReasons, Is.EqualTo(new[] { "attention" }));
            Assert.That(recoveryResource.ResourceProtectionSolutions, Is.EqualTo(new[] { solution }));

            var drillResource = ArmResilienceManagementModelFactory.ZonalDrillResourcePropertiesWithFaultEligibility(
                activeLocations: new[] { "westus" }, recoveryLocations: new[] { "eastus" },
                faultEligibility: FaultEligibility.Ineligible, faultIneligibleReason: FaultIneligibleReason.RecoveryPlanNotConfigured,
                activePhysicalZones: new[] { "zone-1" }, recoveryPhysicalZones: new[] { "zone-2" });
            Assert.That(drillResource.FaultEligibility, Is.EqualTo(FaultEligibility.Ineligible));
            Assert.That(drillResource.FaultIneligibleReason, Is.EqualTo(FaultIneligibleReason.RecoveryPlanNotConfigured));
            Assert.That(drillResource.ActiveLocations, Is.EqualTo(new[] { "westus" }));
            Assert.That(drillResource.RecoveryLocations, Is.EqualTo(new[] { "eastus" }));
            Assert.That(drillResource.ActivePhysicalZones, Is.EqualTo(new[] { "zone-1" }));
            Assert.That(drillResource.RecoveryPhysicalZones, Is.EqualTo(new[] { "zone-2" }));
        }

        [TestCase(null)]
        [TestCase("future-drill")]
        public void LegacyDrillFactoryPreservesUnknownSubtype(string drillType)
        {
            var resourceId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/test/providers/Microsoft.Compute/virtualMachines/test");
            var resourceType = new ResourceType("Microsoft.Compute/virtualMachines");
            var properties = ArmResilienceManagementModelFactory.DrillResourceProperties(
                resourceId, resourceType, new[] { "westus" }, new[] { "eastus" },
                null, null, null, null, null, null, null, null, null, "recommendation",
                null, null, null, drillType);

            Assert.That(properties.ResourceId, Is.EqualTo(resourceId));
            Assert.That(properties.ResourceType, Is.EqualTo(resourceType));
            Assert.That(properties.ActiveLocations, Is.EqualTo(new[] { "westus" }));
            Assert.That(properties.RecoveryLocations, Is.EqualTo(new[] { "eastus" }));
            Assert.That(properties.AdvisorRecommendationTypeId, Is.EqualTo("recommendation"));
            Assert.That(properties.FaultEligibility, Is.Null);
            Assert.That(properties.FaultIneligibleReason, Is.Null);
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(properties, new ModelReaderWriterOptions("J"), AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(json.RootElement.GetProperty("drillType").GetString(), Is.EqualTo(drillType ?? "unknown"));
        }

        [Test]
        public void RecoveryTargetsUseAzureLocations()
        {
            var environment = new TargetEnvironment(new[] { Guid.Empty }, new[] { AzureLocation.WestUS });
            using JsonDocument environmentJson = JsonDocument.Parse(ModelReaderWriter.Write(environment, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(environmentJson.RootElement.GetProperty("targetLocations")[0].GetString(), Is.EqualTo("westus"));
            var environmentRoundTrip = ModelReaderWriter.Read<TargetEnvironment>(
                ModelReaderWriter.Write(environment, WireOptions, AzureResourceManagerResilienceManagementContext.Default),
                WireOptions,
                AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(environmentRoundTrip.TargetLocations, Is.EqualTo(new[] { AzureLocation.WestUS }));

            var scope = new TargetScope(Guid.Empty, AzureLocation.EastUS);
            using JsonDocument scopeJson = JsonDocument.Parse(ModelReaderWriter.Write(scope, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(scopeJson.RootElement.GetProperty("location").GetString(), Is.EqualTo("eastus"));

            var details = ModelReaderWriter.Read<ProtectedItemDetails>(
                BinaryData.FromString("{\"location\":\"westus\",\"recoveryLocations\":[\"eastus\",\"future-region\"]}"),
                WireOptions,
                AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(details.Location, Is.EqualTo(AzureLocation.WestUS));
            Assert.That(details.RecoveryLocations, Is.EqualTo(new[] { AzureLocation.EastUS, new AzureLocation("future-region") }));
        }

        [TestCase("Include", false)]
        [TestCase("Include", true)]
        [TestCase("Exclude", false)]
        [TestCase("Exclude", true)]
        public void RestoreFilterSelectorsDistinguishOmittedAndEmptyCollections(string filterType, bool explicitlyEmpty)
        {
            var filter = new RestoreResourceFilter(new RestoreFilterType(filterType));
            if (explicitlyEmpty)
            {
                filter.RecoveryResources.Clear();
                filter.WorkloadTypes.Clear();
                filter.RecoveryGroups.Clear();
            }
            var content = new RecoveryPlanRestoreContent { ResourceFilter = filter };

            BinaryData data = ModelReaderWriter.Write(content, WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            using JsonDocument json = JsonDocument.Parse(data);
            JsonElement filterJson = json.RootElement.GetProperty("resourceFilter");
            Assert.That(filterJson.GetProperty("filterType").GetString(), Is.EqualTo(filterType));
            foreach (string selector in new[] { "recoveryResources", "workloadTypes", "recoveryGroups" })
            {
                Assert.That(filterJson.TryGetProperty(selector, out JsonElement values), Is.EqualTo(explicitlyEmpty));
                if (explicitlyEmpty)
                {
                    Assert.That(values.GetArrayLength(), Is.Zero);
                }
            }

            var roundTrip = ModelReaderWriter.Read<RecoveryPlanRestoreContent>(
                data, WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(ModelReaderWriter.Write(roundTrip, WireOptions, AzureResourceManagerResilienceManagementContext.Default).ToString(),
                Is.EqualTo(data.ToString()));
        }

        [Test]
        public void RestoreSelectionsKeepGuidAndTimestampWireValues()
        {
            var resourceId = Guid.NewGuid();
            var groupId = Guid.NewGuid();
            var pointInTimeOn = new DateTimeOffset(2026, 12, 24, 1, 2, 3, TimeSpan.Zero);
            var filter = new RestoreResourceFilter(RestoreFilterType.Include);
            filter.RecoveryResources.Add(new RecoveryResourceSelection(resourceId) { RecoveryPointId = "point-1" });
            filter.RecoveryResources.Add(ArmResilienceManagementModelFactory.RecoveryResourceSelection(
                recoveryResourceId: Guid.Empty, pointInTimeOn: pointInTimeOn));
            filter.RecoveryGroups.Add(new RecoveryGroupSelection(groupId)
            {
                RecoveryPointPolicy = new RecoveryPointPolicy(RecoveryPointPolicyType.Latest, new[] { RecoveryPointBackupType.Snapshot })
            });
            filter.WorkloadTypes.Add(WorkloadType.AzureVm);
            var content = new RecoveryPlanRestoreContent { ResourceFilter = filter };

            BinaryData data = ModelReaderWriter.Write(content, WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            using JsonDocument json = JsonDocument.Parse(data);
            JsonElement filterJson = json.RootElement.GetProperty("resourceFilter");
            JsonElement resources = filterJson.GetProperty("recoveryResources");
            Assert.That(resources[0].GetProperty("recoveryResourceId").GetString(), Is.EqualTo(resourceId.ToString()));
            Assert.That(resources[0].GetProperty("recoveryPointId").GetString(), Is.EqualTo("point-1"));
            Assert.That(resources[0].TryGetProperty("pointInTime", out _), Is.False);
            Assert.That(resources[1].GetProperty("pointInTime").GetDateTimeOffset(), Is.EqualTo(pointInTimeOn));
            Assert.That(resources[1].TryGetProperty("recoveryPointId", out _), Is.False);
            Assert.That(resources[1].TryGetProperty("recoveryPointOn", out _), Is.False);
            Assert.That(resources[1].TryGetProperty("pointInTimeOn", out _), Is.False);
            Assert.That(filterJson.GetProperty("workloadTypes")[0].GetString(), Is.EqualTo("AzureVm"));
            JsonElement group = filterJson.GetProperty("recoveryGroups")[0];
            Assert.That(group.GetProperty("recoveryGroupId").GetString(), Is.EqualTo(groupId.ToString()));
            Assert.That(group.GetProperty("recoveryPointPolicy").GetProperty("backupType")[0].GetString(), Is.EqualTo("Snapshot"));

            var roundTrip = ModelReaderWriter.Read<RecoveryPlanRestoreContent>(
                data, WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(roundTrip.ResourceFilter.RecoveryResources[0].RecoveryResourceId, Is.EqualTo(resourceId));
            Assert.That(roundTrip.ResourceFilter.RecoveryResources[1].PointInTimeOn, Is.EqualTo(pointInTimeOn));
            Assert.That(roundTrip.ResourceFilter.RecoveryGroups[0].RecoveryGroupId, Is.EqualTo(groupId));

            var fetch = new FetchRecoveryPointsContent();
            fetch.RecoveryGroups.Add(ArmResilienceManagementModelFactory.RecoveryGroupSelection(recoveryGroupId: groupId));
            fetch.RecoveryResources.Add(new RecoveryResourcePolicySet(new[] { resourceId }));
            fetch.RecoveryResources.Add(ArmResilienceManagementModelFactory.RecoveryResourcePolicySet(recoveryResourceIds: new[] { Guid.Empty }));
            using JsonDocument fetchJson = JsonDocument.Parse(ModelReaderWriter.Write(fetch, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(fetchJson.RootElement.GetProperty("recoveryResources")[0].GetProperty("recoveryResourceIds")[0].GetString(), Is.EqualTo(resourceId.ToString()));
            Assert.That(fetchJson.RootElement.GetProperty("recoveryResources")[1].GetProperty("recoveryResourceIds")[0].GetString(), Is.EqualTo(Guid.Empty.ToString()));
            Assert.That(fetchJson.RootElement.GetProperty("recoveryGroups")[0].GetProperty("recoveryGroupId").GetString(), Is.EqualTo(groupId.ToString()));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task FetchRecoveryPointsPreservesTypedFinalResult(bool async)
        {
            var initial = new MockResponse(202);
            initial.AddHeader("Azure-AsyncOperation", "https://management.azure.com/operations/test");
            initial.AddHeader("Location", "https://management.azure.com/results/test");
            initial.AddHeader("Retry-After", "0");
            var transport = new MockTransport(initial,
                new MockResponse(200).SetContent("{\"status\":\"Succeeded\"}"),
                new MockResponse(200).SetContent("{\"recoveryPoints\":[{\"recoveryResourceId\":\"00000000-0000-0000-0000-000000000000\",\"recoveryPointId\":\"123\",\"recoveryPointTime\":\"2026-12-24T01:02:03Z\",\"threatStatus\":\"Healthy\"}]}"));
            var client = new ArmClient(new MockCredential(), Guid.Empty.ToString(), new ArmClientOptions { Transport = transport });
            RecoveryPlanResource resource = client.GetRecoveryPlanResource(RecoveryPlanResource.CreateResourceIdentifier("group", "plan"));

            ArmOperation<FetchRecoveryPointsResult> operation = async
                ? await resource.FetchRecoveryPointsAsync(WaitUntil.Completed, Guid.Empty.ToString())
                : resource.FetchRecoveryPoints(WaitUntil.Completed, Guid.Empty.ToString());

            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(operation.Value.RecoveryPoints.Count, Is.EqualTo(1));
            Assert.That(operation.Value.RecoveryPoints[0].RecoveryResourceId, Is.EqualTo(Guid.Empty));
            Assert.That(operation.Value.RecoveryPoints[0].RecoveryPointId, Is.EqualTo("123"));
            Assert.That(operation.Value.RecoveryPoints[0].RecoveryPointOn, Is.EqualTo(new DateTimeOffset(2026, 12, 24, 1, 2, 3, TimeSpan.Zero)));
            Assert.That(operation.Value.RecoveryPoints[0].ThreatStatus, Is.EqualTo(RecoveryPointThreatStatus.Healthy));
        }

        [TestCase("UnHealthy")]
        [TestCase("FutureThreatStatus")]
        public void RecoveryPointThreatStatusesPreserveKnownAndUnknownWireValues(string threatStatus)
        {
            var data = BinaryData.FromString(
                "{\"recoveryResourceId\":\"00000000-0000-0000-0000-000000000000\",\"threatStatus\":\"" + threatStatus + "\"}");
            var point = ModelReaderWriter.Read<RecoveryPointDetails>(
                data, WireOptions, AzureResourceManagerResilienceManagementContext.Default);

            Assert.That(point.ThreatStatus, Is.EqualTo(threatStatus == "UnHealthy"
                ? RecoveryPointThreatStatus.Unhealthy
                : new RecoveryPointThreatStatus(threatStatus)));
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(
                point, new ModelReaderWriterOptions("J"), AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(json.RootElement.GetProperty("threatStatus").GetString(), Is.EqualTo(threatStatus));
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public async Task RestoreActionsPreserveJobAcknowledgements(bool async, bool validate)
        {
            var initial = new MockResponse(202);
            initial.AddHeader("Azure-AsyncOperation", "https://management.azure.com/operations/test");
            initial.AddHeader("Location", "https://management.azure.com/results/test");
            initial.AddHeader("Retry-After", "0");
            var transport = new MockTransport(initial,
                new MockResponse(200).SetContent("{\"status\":\"Succeeded\"}"),
                new MockResponse(200).SetContent("{\"jobId\":\"restore-job\"}"));
            var client = new ArmClient(new MockCredential(), Guid.Empty.ToString(), new ArmClientOptions { Transport = transport });
            RecoveryPlanResource resource = client.GetRecoveryPlanResource(RecoveryPlanResource.CreateResourceIdentifier("group", "plan"));
            ArmOperation<RecoveryPlanActionBaseResult> operation;
            if (validate)
            {
                operation = async
                    ? await resource.ValidateForRestoreAsync(WaitUntil.Completed, Guid.Empty.ToString())
                    : resource.ValidateForRestore(WaitUntil.Completed, Guid.Empty.ToString());
            }
            else
            {
                operation = async
                    ? await resource.RestoreAsync(WaitUntil.Completed, Guid.Empty.ToString())
                    : resource.Restore(WaitUntil.Completed, Guid.Empty.ToString());
            }

            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(operation.Value.JobId, Is.EqualTo("restore-job"));
        }

        [Test]
        public void RecoveryProfileCreateRetainsRequiredFields()
        {
            var targetScope = new TargetScope(Guid.Empty, AzureLocation.WestUS);
            var workload = new FileShareRecoveryConfiguration(new TargetResourceSpecification(new ResourceType("Microsoft.Storage/storageAccounts")))
            {
                CopyOption = FileShareRecoveryCopyOption.Overwrite
            };
            Assert.Throws<ArgumentNullException>(() => new RecoveryConfigurationProfileProperties(null, workload));
            Assert.Throws<ArgumentNullException>(() => new RecoveryConfigurationProfileProperties(targetScope, null));
            var data = new RecoveryConfigurationProfileData
            {
                Properties = new RecoveryConfigurationProfileProperties(targetScope: targetScope, workloadConfiguration: workload)
                {
                    RecoveryPointPolicy = new RecoveryPointPolicy(RecoveryPointPolicyType.Latest, new[] { RecoveryPointBackupType.Snapshot })
                }
            };

            Assert.That(data.Properties.RecoveryPointPolicy.BackupTypes, Is.EquivalentTo(new[] { RecoveryPointBackupType.Snapshot }));
            Assert.That(RecoveryType.CreateNewVm.ToString(), Is.EqualTo("CreateNewVM"));

            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(data, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            JsonElement properties = json.RootElement.GetProperty("properties");
            Assert.That(properties.GetProperty("targetScope").GetProperty("location").GetString(), Is.EqualTo("westus"));
            Assert.That(properties.GetProperty("workloadConfig").GetProperty("workloadType").GetString(), Is.EqualTo("AzureFileShare"));
            Assert.That(properties.GetProperty("workloadConfig").GetProperty("copyOptions").GetString(), Is.EqualTo("Overwrite"));
            Assert.That(properties.GetProperty("recoveryPointPolicy").GetProperty("backupType")[0].GetString(), Is.EqualTo("Snapshot"));

            var readBack = ModelReaderWriter.Read<RecoveryConfigurationProfileProperties>(
                BinaryData.FromString("{\"needsAttention\":true}"), WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(readBack.IsAttentionRequired, Is.True);
        }

        [Test]
        public void RecoveryProfilePreservesSpecifiedWorkloadTypeThroughPersistence()
        {
            var options = new ModelReaderWriterOptions("J");
            var serviceProfile = ModelReaderWriter.Read<RecoveryConfigurationProfileProperties>(
                BinaryData.FromString("{\"workloadType\":\"FutureWorkload\"}"), options, AzureResourceManagerResilienceManagementContext.Default);
            var serviceRoundTrip = ModelReaderWriter.Read<RecoveryConfigurationProfileProperties>(
                ModelReaderWriter.Write(serviceProfile, options, AzureResourceManagerResilienceManagementContext.Default),
                options, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(serviceRoundTrip.WorkloadType.ToString(), Is.EqualTo("FutureWorkload"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void RecoveryFactoriesDistinguishOmittedAndEmptyCollections(bool explicitlyEmpty)
        {
            var target = ArmResilienceManagementModelFactory.TargetResourceSpecification(
                armResourceType: new ResourceType("Microsoft.Storage/storageAccounts"),
                dependsOn: explicitlyEmpty ? Array.Empty<string>() : null);
            var vm = ArmResilienceManagementModelFactory.VmRecoveryConfiguration(zones: explicitlyEmpty ? Array.Empty<string>() : null);
            var group = ArmResilienceManagementModelFactory.CyberResiliencyGroupProperties(
                recoveryConfigurationProfileAssociations: explicitlyEmpty ? Array.Empty<RecoveryConfigurationProfileAssociation>() : null);
            using JsonDocument targetJson = JsonDocument.Parse(ModelReaderWriter.Write(target, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            using JsonDocument vmJson = JsonDocument.Parse(ModelReaderWriter.Write(vm, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            using JsonDocument groupJson = JsonDocument.Parse(ModelReaderWriter.Write(group, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(targetJson.RootElement.TryGetProperty("dependsOn", out JsonElement dependencies), Is.EqualTo(explicitlyEmpty));
            Assert.That(vmJson.RootElement.TryGetProperty("zones", out JsonElement zones), Is.EqualTo(explicitlyEmpty));
            Assert.That(groupJson.RootElement.TryGetProperty("recoveryConfigProfileAssociations", out JsonElement associations), Is.EqualTo(explicitlyEmpty));
            if (explicitlyEmpty)
            {
                Assert.That(dependencies.GetArrayLength(), Is.Zero);
                Assert.That(zones.GetArrayLength(), Is.Zero);
                Assert.That(associations.GetArrayLength(), Is.Zero);
            }

            target.DependsOn.Add("network");
            vm.Zones.Add("1");
            group.RecoveryConfigurationProfileAssociations.Add(new RecoveryConfigurationProfileAssociation(
                WorkloadType.AzureVm,
                RecoveryConfigurationProfileResource.CreateResourceIdentifier("group", "plan", "profile")));
            using JsonDocument updatedTarget = JsonDocument.Parse(ModelReaderWriter.Write(target, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            using JsonDocument updatedVm = JsonDocument.Parse(ModelReaderWriter.Write(vm, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            using JsonDocument updatedGroup = JsonDocument.Parse(ModelReaderWriter.Write(group, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(updatedTarget.RootElement.GetProperty("dependsOn")[0].GetString(), Is.EqualTo("network"));
            Assert.That(updatedVm.RootElement.GetProperty("zones")[0].GetString(), Is.EqualTo("1"));
            Assert.That(updatedGroup.RootElement.GetProperty("recoveryConfigProfileAssociations").GetArrayLength(), Is.EqualTo(1));
        }

        [TestCase("J")]
        [TestCase("W")]
        public void TargetValuesPreserveSpecifiedStrings(string format)
        {
            var options = new ModelReaderWriterOptions(format);
            var target = new TargetResourceSpecification(new ResourceType("Microsoft.Contoso/widgets"));
            var scope = new TargetScope(Guid.NewGuid(), new AzureLocation("futurelocation"));
            BinaryData targetData = ModelReaderWriter.Write(target, options, AzureResourceManagerResilienceManagementContext.Default);
            BinaryData scopeData = ModelReaderWriter.Write(scope, options, AzureResourceManagerResilienceManagementContext.Default);
            using JsonDocument targetJson = JsonDocument.Parse(targetData);
            using JsonDocument scopeJson = JsonDocument.Parse(scopeData);
            Assert.That(targetJson.RootElement.GetProperty("armResourceType").GetString(), Is.EqualTo("Microsoft.Contoso/widgets"));
            Assert.That(scopeJson.RootElement.GetProperty("location").GetString(), Is.EqualTo("futurelocation"));

            var targetRoundTrip = ModelReaderWriter.Read<TargetResourceSpecification>(
                targetData, options, AzureResourceManagerResilienceManagementContext.Default);
            var scopeRoundTrip = ModelReaderWriter.Read<TargetScope>(
                scopeData, options, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(targetRoundTrip.ArmResourceType, Is.EqualTo(target.ArmResourceType));
            Assert.That(scopeRoundTrip.Location, Is.EqualTo(scope.Location));
            Assert.That(scopeRoundTrip.SubscriptionId, Is.EqualTo(scope.SubscriptionId));
        }

        [TestCase("J")]
        [TestCase("W")]
        public void TemplateProtectionPreservesSpecifiedIds(string format)
        {
            var templateId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/test/providers/Microsoft.Resources/templateSpecs/template/versions/1");
            var deploymentScope = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000");
            var options = new ModelReaderWriterOptions(format);
            foreach (var setting in new[] {
                ArmResilienceManagementModelFactory.ResourceAzureTemplateProtectionSetting(templateId, deploymentScope, AzureLocation.WestUS),
                new ResourceAzureTemplateProtectionSetting(templateId, deploymentScope) { DeploymentLocation = AzureLocation.WestUS } })
            {
                BinaryData serialized = ModelReaderWriter.Write(setting, options, AzureResourceManagerResilienceManagementContext.Default);
                using JsonDocument json = JsonDocument.Parse(serialized);
                Assert.That(json.RootElement.GetProperty("protectionSolutionType").GetString(), Is.EqualTo("AzureTemplate"));
                Assert.That(json.RootElement.GetProperty("templateSpecVersionId").GetString(), Is.EqualTo(templateId.ToString()));
                Assert.That(json.RootElement.GetProperty("deploymentScope").GetString(), Is.EqualTo(deploymentScope.ToString()));
                Assert.That(json.RootElement.GetProperty("deploymentLocation").GetString(), Is.EqualTo("westus"));
                var roundTrip = ModelReaderWriter.Read<ResourceAzureTemplateProtectionSetting>(
                    serialized, options, AzureResourceManagerResilienceManagementContext.Default);
                Assert.That(roundTrip.TemplateSpecVersionId, Is.EqualTo(templateId));
                Assert.That(roundTrip.DeploymentScope, Is.EqualTo(deploymentScope));
                Assert.That(roundTrip.DeploymentLocation, Is.EqualTo(AzureLocation.WestUS));
            }
        }

        [TestCase("J", "Latest", "AzureVm")]
        [TestCase("W", "Latest", "AzureVm")]
        [TestCase("J", "FuturePolicy", "FutureWorkload")]
        [TestCase("W", "FuturePolicy", "FutureWorkload")]
        public void PolicyAndAssociationPreserveSpecifiedTypes(string format, string policyType, string workloadType)
        {
            var options = new ModelReaderWriterOptions(format);
            var profileId = RecoveryConfigurationProfileResource.CreateResourceIdentifier("group", "plan", "profile");
            foreach (bool useFactory in new[] { false, true })
            {
                var policy = useFactory
                    ? ArmResilienceManagementModelFactory.RecoveryPointPolicy(
                        type: new RecoveryPointPolicyType(policyType), backupTypes: new[] { RecoveryPointBackupType.Snapshot })
                    : new RecoveryPointPolicy(new RecoveryPointPolicyType(policyType), new[] { RecoveryPointBackupType.Snapshot });
                var association = useFactory
                    ? ArmResilienceManagementModelFactory.RecoveryConfigurationProfileAssociation(new WorkloadType(workloadType), profileId)
                    : new RecoveryConfigurationProfileAssociation(new WorkloadType(workloadType), profileId);
                BinaryData policyData = ModelReaderWriter.Write(policy, options, AzureResourceManagerResilienceManagementContext.Default);
                BinaryData associationData = ModelReaderWriter.Write(association, options, AzureResourceManagerResilienceManagementContext.Default);
                using JsonDocument policyJson = JsonDocument.Parse(policyData);
                using JsonDocument associationJson = JsonDocument.Parse(associationData);
                Assert.That(policyJson.RootElement.GetProperty("type").GetString(), Is.EqualTo(policyType));
                Assert.That(associationJson.RootElement.GetProperty("workloadType").GetString(), Is.EqualTo(workloadType));
                Assert.That(associationJson.RootElement.GetProperty("recoveryConfigProfileId").GetString(), Is.EqualTo(profileId.ToString()));

                var policyRoundTrip = ModelReaderWriter.Read<RecoveryPointPolicy>(
                    policyData, options, AzureResourceManagerResilienceManagementContext.Default);
                var associationRoundTrip = ModelReaderWriter.Read<RecoveryConfigurationProfileAssociation>(
                    associationData, options, AzureResourceManagerResilienceManagementContext.Default);
                Assert.That(policyRoundTrip.Type.ToString(), Is.EqualTo(policyType));
                Assert.That(policyRoundTrip.BackupTypes, Is.EqualTo(policy.BackupTypes));
                Assert.That(associationRoundTrip.WorkloadType.ToString(), Is.EqualTo(workloadType));
                Assert.That(associationRoundTrip.RecoveryConfigurationProfileId, Is.EqualTo(profileId));
            }
        }

        [TestCase("J")]
        [TestCase("W")]
        public void RegionalObjectivesPreserveSpecifiedDurations(string format)
        {
            var options = new ModelReaderWriterOptions(format);
            var objectives = new RegionalObjectives(new IsoDuration("PT15M"), new IsoDuration("PT1H"));
            var roundTrip = ModelReaderWriter.Read<RegionalObjectives>(
                ModelReaderWriter.Write(objectives, options, AzureResourceManagerResilienceManagementContext.Default),
                options, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(roundTrip.TargetRecoveryPointObjective.ToString(), Is.EqualTo("PT15M"));
            Assert.That(roundTrip.TargetRecoveryTimeObjective.ToString(), Is.EqualTo("PT1H"));
        }

        [TestCase("{}")]
        [TestCase("{\"properties\":{}}")]
        [TestCase("{\"properties\":{\"recoveryPointPolicy\":{\"type\":\"Latest\",\"backupType\":[\"Snapshot\"]}}}")]
        public void RecoveryProfilePatchPreservesOmission(string payload)
        {
            var patch = ModelReaderWriter.Read<RecoveryConfigurationProfilePatch>(
                BinaryData.FromString(payload), WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            BinaryData serialized = ModelReaderWriter.Write(patch, WireOptions, AzureResourceManagerResilienceManagementContext.Default);

            Assert.That(serialized.ToString(), Is.EqualTo(payload));
        }

        [Test]
        public void RecoveryConfigurationMembersKeepServiceWireNames()
        {
            var workload = new FileShareRecoveryConfiguration(new TargetResourceSpecification(new ResourceType("Microsoft.Storage/storageAccounts")));
            var patch = ArmResilienceManagementModelFactory.RecoveryConfigurationProfileUpdateProperties(workloadConfiguration: workload);
            using JsonDocument patchJson = JsonDocument.Parse(ModelReaderWriter.Write(patch, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(patch.WorkloadConfiguration, Is.SameAs(workload));
            Assert.That(patchJson.RootElement.GetProperty("workloadConfig").GetProperty("workloadType").GetString(), Is.EqualTo("AzureFileShare"));
            Assert.That(patchJson.RootElement.TryGetProperty("workloadConfiguration", out _), Is.False);

            var profile = ModelReaderWriter.Read<RecoveryConfigurationProfileProperties>(
                BinaryData.FromString("{\"workloadConfig\":{\"workloadType\":\"AzureFileShare\"},\"effectiveConfiguration\":{\"workloadConfig\":{\"workloadType\":\"AzureVm\"}}}"),
                WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(profile.WorkloadConfiguration, Is.TypeOf<FileShareRecoveryConfiguration>());
            Assert.That(profile.EffectiveWorkloadConfiguration, Is.TypeOf<VmRecoveryConfiguration>());

            var id = RecoveryConfigurationProfileResource.CreateResourceIdentifier(
                serviceGroupName: "group", recoveryPlanName: "plan", recoveryConfigurationProfileName: "profile");
            var association = ArmResilienceManagementModelFactory.RecoveryConfigurationProfileAssociation(
                workloadType: WorkloadType.AzureFileShare, recoveryConfigurationProfileId: id);
            var resource = ArmResilienceManagementModelFactory.CyberResiliencyResourceProperties(recoveryConfigurationProfileId: id);
            Assert.That(association.RecoveryConfigurationProfileId, Is.EqualTo(id));
            Assert.That(resource.RecoveryConfigurationProfileId, Is.EqualTo(id));
            using JsonDocument associationJson = JsonDocument.Parse(ModelReaderWriter.Write(association, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            using JsonDocument resourceJson = JsonDocument.Parse(ModelReaderWriter.Write(resource, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(associationJson.RootElement.GetProperty("recoveryConfigProfileId").GetString(), Is.EqualTo(id.ToString()));
            Assert.That(resourceJson.RootElement.GetProperty("recoveryConfigProfileId").GetString(), Is.EqualTo(id.ToString()));
            Assert.That(associationJson.RootElement.TryGetProperty("recoveryConfigurationProfileId", out _), Is.False);
            Assert.That(resourceJson.RootElement.TryGetProperty("recoveryConfigurationProfileId", out _), Is.False);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task RecoveryProfileUpdateSendsOnlySpecifiedFields(bool async)
        {
            var id = RecoveryConfigurationProfileResource.CreateResourceIdentifier("group", "plan", recoveryConfigurationProfileName: "profile");
            string requestBody = null;
            var transport = new MockTransport(request =>
            {
                using var stream = new MemoryStream();
                request.Content.WriteTo(stream, CancellationToken.None);
                requestBody = BinaryData.FromBytes(stream.ToArray()).ToString();
                return new MockResponse(200).SetContent($"{{\"id\":\"{id}\",\"name\":\"profile\",\"type\":\"Microsoft.AzureResilienceManagement/recoveryPlans/recoveryConfigProfiles\",\"properties\":{{}}}}");
            });
            var client = new ArmClient(new MockCredential(), Guid.Empty.ToString(), new ArmClientOptions { Transport = transport });
            RecoveryConfigurationProfileResource resource = client.GetRecoveryConfigurationProfileResource(id);
            var patch = new RecoveryConfigurationProfilePatch
            {
                Properties = new RecoveryConfigurationProfileUpdateProperties
                {
                    RecoveryPointPolicy = new RecoveryPointPolicy(RecoveryPointPolicyType.Latest, new[] { RecoveryPointBackupType.Snapshot })
                }
            };

            if (async)
            {
                await resource.UpdateAsync(WaitUntil.Started, patch);
            }
            else
            {
                resource.Update(WaitUntil.Started, patch);
            }

            Assert.That(transport.SingleRequest.Method, Is.EqualTo(RequestMethod.Patch));
            Assert.That(transport.SingleRequest.Uri.ToUri().AbsolutePath, Is.EqualTo(id.ToString()));
            Assert.That(requestBody, Is.EqualTo("{\"properties\":{\"recoveryPointPolicy\":{\"type\":\"Latest\",\"backupType\":[\"Snapshot\"]}}}"));
        }

        [Test]
        public void AttentionReasonBooleanKeepsWireName()
        {
            var data = BinaryData.FromString("{\"monitoringSourceNotConfigured\":true}");
            var reason = ModelReaderWriter.Read<DrillAttentionReason>(data, WireOptions, AzureResourceManagerResilienceManagementContext.Default);

            Assert.That(reason.IsMonitoringSourceNotConfigured, Is.True);
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(reason, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(json.RootElement.GetProperty("monitoringSourceNotConfigured").GetBoolean(), Is.True);
        }

        [Test]
        public void ArmResourceTypesRoundTrip()
        {
            var expectedType = new ResourceType("Microsoft.Compute/virtualMachines");
            var drillData = BinaryData.FromString("{\"drillType\":\"Zonal\",\"resourceId\":\"/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/test/providers/Microsoft.Compute/virtualMachines/test\",\"resourceType\":\"Microsoft.Compute/virtualMachines\"}");
            var drill = ModelReaderWriter.Read<DrillResourceProperties>(drillData, WireOptions, AzureResourceManagerResilienceManagementContext.Default);

            Assert.That(drill.ResourceType, Is.TypeOf<ResourceType>());
            Assert.That(drill.ResourceType, Is.EqualTo(expectedType));
            using JsonDocument drillJson = JsonDocument.Parse(ModelReaderWriter.Write(drill, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(drillJson.RootElement.GetProperty("resourceType").GetString(), Is.EqualTo(expectedType.ToString()));

            var feasibilityData = BinaryData.FromString("{\"feasibilityType\":\"SkuAvailability\",\"resourceType\":\"Microsoft.Compute/virtualMachines\",\"status\":\"Passed\"}");
            var feasibility = ModelReaderWriter.Read<ResourceFeasibilityReview>(feasibilityData, WireOptions, AzureResourceManagerResilienceManagementContext.Default);

            Assert.That(feasibility.ResourceType, Is.TypeOf<ResourceType>());
            Assert.That(feasibility.ResourceType, Is.EqualTo(expectedType));
            using JsonDocument feasibilityJson = JsonDocument.Parse(ModelReaderWriter.Write(feasibility, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(feasibilityJson.RootElement.GetProperty("resourceType").GetString(), Is.EqualTo(expectedType.ToString()));
        }

        [Test]
        public void SqlDatabaseRecoveryConfigurationRoundTripsWithOverwriteOptionAndIsNonRecoverable()
        {
            var vmId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Compute/virtualMachines/sql-vm1");
            var vaultId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.RecoveryServices/vaults/vault1");
            var config = new SqlDatabaseInAzureVmRecoveryConfiguration
            {
                RecoveryType = RecoveryType.AlternateLocation,
                TargetNamePrefix = "dr-",
                TargetDirectoryForFileRestore = @"C:\restore",
                TargetVirtualMachineId = vmId,
                TargetVaultId = vaultId,
                OverwriteOption = DatabaseOverwriteOption.Overwrite,
                InstanceName = "MSSQLSERVER",
                IsNonRecoverable = true
            };

            Assert.That(config.WorkloadType, Is.EqualTo(WorkloadType.SqlDatabaseInAzureVm));

            BinaryData serialized = ModelReaderWriter.Write<WorkloadConfiguration>(config, WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            using JsonDocument json = JsonDocument.Parse(serialized);
            Assert.That(json.RootElement.GetProperty("workloadType").GetString(), Is.EqualTo("SqlDatabaseInAzureVm"));
            Assert.That(json.RootElement.GetProperty("recoveryType").GetString(), Is.EqualTo("AlternateLocation"));
            Assert.That(json.RootElement.GetProperty("targetNamePrefix").GetString(), Is.EqualTo("dr-"));
            Assert.That(json.RootElement.GetProperty("targetDirectoryForFileRestore").GetString(), Is.EqualTo(@"C:\restore"));
            Assert.That(json.RootElement.GetProperty("targetVirtualMachineId").GetString(), Is.EqualTo(vmId.ToString()));
            Assert.That(json.RootElement.GetProperty("targetVaultId").GetString(), Is.EqualTo(vaultId.ToString()));
            Assert.That(json.RootElement.GetProperty("overwriteOption").GetInt32(), Is.EqualTo(2));
            Assert.That(json.RootElement.GetProperty("instanceName").GetString(), Is.EqualTo("MSSQLSERVER"));
            Assert.That(json.RootElement.GetProperty("isNonRecoverable").GetBoolean(), Is.True);

            WorkloadConfiguration fromBase = ModelReaderWriter.Read<WorkloadConfiguration>(serialized, WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(fromBase, Is.InstanceOf<SqlDatabaseInAzureVmRecoveryConfiguration>());
            var typed = (SqlDatabaseInAzureVmRecoveryConfiguration)fromBase;
            Assert.That(typed.WorkloadType, Is.EqualTo(WorkloadType.SqlDatabaseInAzureVm));
            Assert.That(typed.RecoveryType, Is.EqualTo(RecoveryType.AlternateLocation));
            Assert.That(typed.TargetNamePrefix, Is.EqualTo("dr-"));
            Assert.That(typed.TargetDirectoryForFileRestore, Is.EqualTo(@"C:\restore"));
            Assert.That(typed.TargetVirtualMachineId, Is.EqualTo(vmId));
            Assert.That(typed.TargetVaultId, Is.EqualTo(vaultId));
            Assert.That(typed.OverwriteOption, Is.EqualTo(DatabaseOverwriteOption.Overwrite));
            Assert.That(typed.InstanceName, Is.EqualTo("MSSQLSERVER"));
            Assert.That(typed.IsNonRecoverable, Is.True);

            DatabaseRecoveryConfiguration fromDbBase = ModelReaderWriter.Read<DatabaseRecoveryConfiguration>(serialized, WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(fromDbBase, Is.InstanceOf<SqlDatabaseInAzureVmRecoveryConfiguration>());
        }

        [TestCase("SqlDatabaseInAzureVm", typeof(SqlDatabaseInAzureVmRecoveryConfiguration))]
        [TestCase("SapHanaInAzureVm", typeof(SapHanaInAzureVmRecoveryConfiguration))]
        [TestCase("SapAseInAzureVm", typeof(SapAseInAzureVmRecoveryConfiguration))]
        [TestCase("OracleInAzureVm", typeof(OracleInAzureVmRecoveryConfiguration))]
        public void DatabaseRecoveryConfigurationSubtypesDispatchAndRoundTrip(string discriminator, Type expectedType)
        {
            string payload = $"{{\"workloadType\":\"{discriminator}\",\"targetNamePrefix\":\"dr-\",\"overwriteOption\":1,\"instanceName\":\"inst1\"}}";
            BinaryData data = BinaryData.FromString(payload);

            WorkloadConfiguration fromWorkload = ModelReaderWriter.Read<WorkloadConfiguration>(data, WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(fromWorkload, Is.TypeOf(expectedType));
            var dbConfig = (DatabaseRecoveryConfiguration)fromWorkload;
            Assert.That(dbConfig.WorkloadType.ToString(), Is.EqualTo(discriminator));
            Assert.That(dbConfig.TargetNamePrefix, Is.EqualTo("dr-"));
            Assert.That(dbConfig.OverwriteOption, Is.EqualTo(DatabaseOverwriteOption.FailOnConflict));
            Assert.That(dbConfig.InstanceName, Is.EqualTo("inst1"));

            DatabaseRecoveryConfiguration fromDb = ModelReaderWriter.Read<DatabaseRecoveryConfiguration>(data, WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(fromDb, Is.TypeOf(expectedType));

            var profile = new RecoveryConfigurationProfileProperties(new TargetScope(Guid.Empty, AzureLocation.EastUS), dbConfig);
            BinaryData profileBytes = ModelReaderWriter.Write(profile, WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            var profileRoundTrip = ModelReaderWriter.Read<RecoveryConfigurationProfileProperties>(profileBytes, WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(profileRoundTrip.WorkloadConfiguration, Is.TypeOf(expectedType));
        }

        [Test]
        public void DatabaseRecoveryConfigurationFactoryAndConstructorsSetFixedDiscriminators()
        {
            Assert.That(new SqlDatabaseInAzureVmRecoveryConfiguration().WorkloadType, Is.EqualTo(WorkloadType.SqlDatabaseInAzureVm));
            Assert.That(new SapHanaInAzureVmRecoveryConfiguration().WorkloadType, Is.EqualTo(WorkloadType.SapHanaInAzureVm));
            Assert.That(new SapAseInAzureVmRecoveryConfiguration().WorkloadType, Is.EqualTo(WorkloadType.SapAseInAzureVm));
            Assert.That(new OracleInAzureVmRecoveryConfiguration().WorkloadType, Is.EqualTo(WorkloadType.OracleInAzureVm));

            SqlDatabaseInAzureVmRecoveryConfiguration sql = ArmResilienceManagementModelFactory.SqlDatabaseInAzureVmRecoveryConfiguration(
                overwriteOption: DatabaseOverwriteOption.FailOnConflict,
                instanceName: "SQL1",
                isNonRecoverable: false);
            Assert.That(sql.WorkloadType, Is.EqualTo(WorkloadType.SqlDatabaseInAzureVm));
            Assert.That(sql.OverwriteOption, Is.EqualTo(DatabaseOverwriteOption.FailOnConflict));
            Assert.That(sql.InstanceName, Is.EqualTo("SQL1"));
            Assert.That(sql.IsNonRecoverable, Is.False);

            SapHanaInAzureVmRecoveryConfiguration hana = ArmResilienceManagementModelFactory.SapHanaInAzureVmRecoveryConfiguration(instanceName: "HDB");
            Assert.That(hana.WorkloadType, Is.EqualTo(WorkloadType.SapHanaInAzureVm));
            Assert.That(hana.InstanceName, Is.EqualTo("HDB"));

            SapAseInAzureVmRecoveryConfiguration ase = ArmResilienceManagementModelFactory.SapAseInAzureVmRecoveryConfiguration(instanceName: "ASE");
            Assert.That(ase.WorkloadType, Is.EqualTo(WorkloadType.SapAseInAzureVm));
            Assert.That(ase.InstanceName, Is.EqualTo("ASE"));

            OracleInAzureVmRecoveryConfiguration oracle = ArmResilienceManagementModelFactory.OracleInAzureVmRecoveryConfiguration(instanceName: "ORCL");
            Assert.That(oracle.WorkloadType, Is.EqualTo(WorkloadType.OracleInAzureVm));
            Assert.That(oracle.InstanceName, Is.EqualTo("ORCL"));
        }

        [Test]
        public void SqlDatabaseFactoryPreservesTargetPhysicalPathWithoutExposingDiscriminator()
        {
            const string targetPhysicalPath = @"D:\SQL";
            var config = ArmResilienceManagementModelFactory.SqlDatabaseInAzureVmRecoveryConfiguration(
                targetPhysicalPath: targetPhysicalPath);
            Assert.That(config.WorkloadType, Is.EqualTo(WorkloadType.SqlDatabaseInAzureVm));
            Assert.That(config.TargetPhysicalPath, Is.EqualTo(targetPhysicalPath));

            BinaryData serialized = ModelReaderWriter.Write<WorkloadConfiguration>(config, WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            using JsonDocument json = JsonDocument.Parse(serialized);
            Assert.That(json.RootElement.GetProperty("workloadType").GetString(), Is.EqualTo("SqlDatabaseInAzureVm"));
            Assert.That(json.RootElement.GetProperty("targetPhysicalPath").GetString(), Is.EqualTo(targetPhysicalPath));
            var roundTrip = (SqlDatabaseInAzureVmRecoveryConfiguration)ModelReaderWriter.Read<WorkloadConfiguration>(
                serialized, WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(roundTrip.TargetPhysicalPath, Is.EqualTo(targetPhysicalPath));

            var factories = Array.FindAll(typeof(ArmResilienceManagementModelFactory).GetMethods(),
                method => method.Name == nameof(ArmResilienceManagementModelFactory.SqlDatabaseInAzureVmRecoveryConfiguration));
            Assert.That(factories, Has.Length.EqualTo(1));
            Assert.That(Array.Exists(factories[0].GetParameters(), parameter => parameter.Name == "workloadType"), Is.False);
        }

        [Test]
        public void WorkloadAndDatabaseUnknownDiscriminatorsPreservePayload()
        {
            var options = new ModelReaderWriterOptions("J");
            BinaryData dbPayload = BinaryData.FromString("{\"workloadType\":\"FutureDbInAzureVM\",\"overwriteOption\":2,\"instanceName\":\"inst\",\"futureField\":\"kept\"}");
            DatabaseRecoveryConfiguration unknownDb = ModelReaderWriter.Read<DatabaseRecoveryConfiguration>(dbPayload, options, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(unknownDb, Is.Not.Null);
            Assert.That(unknownDb.WorkloadType, Is.EqualTo(new WorkloadType("FutureDbInAzureVM")));
            Assert.That(unknownDb.OverwriteOption, Is.EqualTo(DatabaseOverwriteOption.Overwrite));
            Assert.That(unknownDb.InstanceName, Is.EqualTo("inst"));

            using JsonDocument dbJson = JsonDocument.Parse(ModelReaderWriter.Write(unknownDb, options, AzureResourceManagerResilienceManagementContext.Default));
            Assert.That(dbJson.RootElement.GetProperty("workloadType").GetString(), Is.EqualTo("FutureDbInAzureVM"));
            Assert.That(dbJson.RootElement.GetProperty("overwriteOption").GetInt32(), Is.EqualTo(2));
            Assert.That(dbJson.RootElement.GetProperty("futureField").GetString(), Is.EqualTo("kept"));

            WorkloadConfiguration vm = ModelReaderWriter.Read<WorkloadConfiguration>(BinaryData.FromString("{\"workloadType\":\"AzureVm\"}"), WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(vm, Is.TypeOf<VmRecoveryConfiguration>());
            WorkloadConfiguration fileShare = ModelReaderWriter.Read<WorkloadConfiguration>(BinaryData.FromString("{\"workloadType\":\"AzureFileShare\"}"), WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(fileShare, Is.TypeOf<FileShareRecoveryConfiguration>());
            WorkloadConfiguration unknownWorkload = ModelReaderWriter.Read<WorkloadConfiguration>(BinaryData.FromString("{\"workloadType\":\"FutureWorkload\"}"), WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            Assert.That(unknownWorkload, Is.Not.Null);
            Assert.That(unknownWorkload.WorkloadType, Is.EqualTo(new WorkloadType("FutureWorkload")));
        }
    }
}
