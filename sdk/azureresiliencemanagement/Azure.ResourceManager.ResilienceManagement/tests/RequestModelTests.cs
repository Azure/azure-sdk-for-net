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
            var goals = ArmResilienceManagementModelFactory.ResilienceManagementGoalsInfo(
                assignmentId: new ResourceIdentifier("/providers/Microsoft.Management/serviceGroups/test/providers/Microsoft.AzureResilienceManagement/goalAssignments/test"),
                isZonalResiliencyRequired: zonal,
                isRegionalResiliencyRequired: regional);

            Assert.That(goals.IsZonalResiliencyRequired, Is.EqualTo(zonal));
            Assert.That(goals.IsRegionalResiliencyRequired, Is.EqualTo(regional));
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
            Assert.That(roundTrip.IsZonalResiliencyRequired, Is.EqualTo(zonal));
            Assert.That(roundTrip.IsRegionalResiliencyRequired, Is.EqualTo(regional));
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
            Assert.That(goals.IsZonalResiliencyRequired, Is.EqualTo(zonal));
            Assert.That(goals.IsRegionalResiliencyRequired, Is.Null);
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

        [Test]
        public void RecoveryProfileCreateRetainsRequiredFields()
        {
            var targetScope = new TargetScope(Guid.Empty, AzureLocation.WestUS);
            var workload = new FileShareRecoveryConfig(new TargetResourceSpec(new ResourceType("Microsoft.Storage/storageAccounts")));
            Assert.Throws<ArgumentNullException>(() => new RecoveryConfigProfileProperties(null, workload));
            Assert.Throws<ArgumentNullException>(() => new RecoveryConfigProfileProperties(targetScope, null));
            var data = new RecoveryConfigProfileData
            {
                Properties = new RecoveryConfigProfileProperties(targetScope, workload)
            };

            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(data, WireOptions, AzureResourceManagerResilienceManagementContext.Default));
            JsonElement properties = json.RootElement.GetProperty("properties");
            Assert.That(properties.GetProperty("targetScope").GetProperty("location").GetString(), Is.EqualTo("westus"));
            Assert.That(properties.GetProperty("workloadConfig").GetProperty("workloadType").GetString(), Is.EqualTo("AzureFileShare"));
        }

        [TestCase("{}")]
        [TestCase("{\"properties\":{}}")]
        [TestCase("{\"properties\":{\"recoveryPointPolicy\":{\"type\":\"Latest\",\"backupType\":[\"Snapshot\"]}}}")]
        public void RecoveryProfilePatchPreservesOmission(string payload)
        {
            var patch = ModelReaderWriter.Read<RecoveryConfigProfilePatch>(
                BinaryData.FromString(payload), WireOptions, AzureResourceManagerResilienceManagementContext.Default);
            BinaryData serialized = ModelReaderWriter.Write(patch, WireOptions, AzureResourceManagerResilienceManagementContext.Default);

            Assert.That(serialized.ToString(), Is.EqualTo(payload));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task RecoveryProfileUpdateSendsOnlySpecifiedFields(bool async)
        {
            var id = RecoveryConfigProfileResource.CreateResourceIdentifier("group", "plan", "profile");
            string requestBody = null;
            var transport = new MockTransport(request =>
            {
                using var stream = new MemoryStream();
                request.Content.WriteTo(stream, CancellationToken.None);
                requestBody = BinaryData.FromBytes(stream.ToArray()).ToString();
                return new MockResponse(200).SetContent($"{{\"id\":\"{id}\",\"name\":\"profile\",\"type\":\"Microsoft.AzureResilienceManagement/recoveryPlans/recoveryConfigProfiles\",\"properties\":{{}}}}");
            });
            var client = new ArmClient(new MockCredential(), Guid.Empty.ToString(), new ArmClientOptions { Transport = transport });
            RecoveryConfigProfileResource resource = client.GetRecoveryConfigProfileResource(id);
            var patch = new RecoveryConfigProfilePatch
            {
                Properties = new RecoveryConfigProfileUpdateProperties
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
            Assert.That(requestBody, Is.EqualTo("{\"properties\":{\"recoveryPointPolicy\":{\"type\":\"Latest\",\"backupType\":[\"Snapshot\"]}}}"));
            TestContext.WriteLine($"PATCH_WIRE={requestBody}");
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
    }
}
