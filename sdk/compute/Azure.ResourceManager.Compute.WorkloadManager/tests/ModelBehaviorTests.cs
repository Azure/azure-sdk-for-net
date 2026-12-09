// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Compute.WorkloadManager.Models;
using Azure.ResourceManager.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Compute.WorkloadManager.Tests
{
    public class ModelBehaviorTests
    {
        [Test]
        public void RuntimeBindingPropertiesExecutionIdentityAllowsNullAndSerializesNonNull()
        {
            ManagedRuntimeBindingProperties properties = new ManagedRuntimeBindingProperties(new ManagedRuntimeProfile
            {
                Offering = "aks"
            });

            Assert.That(properties.ExecutionIdentity, Is.Null);

            ServiceManagedExecutionIdentity identity = new ServiceManagedExecutionIdentity(ExecutionIdentityScope.SandboxGroup);
            properties.ExecutionIdentity = identity;

            Assert.That(properties.ExecutionIdentity, Is.SameAs(identity));

            using (JsonDocument populatedDoc = JsonDocument.Parse(ModelReaderWriter.Write(properties, ModelReaderWriterOptions.Json, AzureResourceManagerComputeWorkloadManagerContext.Default)))
            {
                JsonElement executionIdentityElement = populatedDoc.RootElement
                    .GetProperty("identityProfile")
                    .GetProperty("executionIdentity");
                Assert.That(executionIdentityElement.GetProperty("provisioningMode").GetString(), Is.EqualTo("ServiceManaged"));
                Assert.That(executionIdentityElement.GetProperty("scope").GetString(), Is.EqualTo("SandboxGroup"));
            }

            Assert.DoesNotThrow(() => properties.ExecutionIdentity = null);
            Assert.That(properties.ExecutionIdentity, Is.Null);

            using (JsonDocument clearedDoc = JsonDocument.Parse(ModelReaderWriter.Write(properties, ModelReaderWriterOptions.Json, AzureResourceManagerComputeWorkloadManagerContext.Default)))
            {
                Assert.That(clearedDoc.RootElement.TryGetProperty("identityProfile", out _), Is.False);
            }
        }

        [TestCase("SystemAssigned")]
        [TestCase("None")]
        public void WorkloadSpaceDataAndPatchSerializeManagedServiceIdentityWireFormat(string wireType)
        {
            ManagedServiceIdentityType identityType = wireType == "SystemAssigned"
                ? ManagedServiceIdentityType.SystemAssigned
                : ManagedServiceIdentityType.None;

            WorkloadSpaceData data = new WorkloadSpaceData(AzureLocation.EastUS)
            {
                Identity = new ManagedServiceIdentity(identityType)
            };

            using (JsonDocument dataDoc = JsonDocument.Parse(ModelReaderWriter.Write(data, ModelReaderWriterOptions.Json, AzureResourceManagerComputeWorkloadManagerContext.Default)))
            {
                JsonElement identityElement = dataDoc.RootElement.GetProperty("identity");
                Assert.That(identityElement.GetProperty("type").GetString(), Is.EqualTo(wireType));
                Assert.That(identityElement.TryGetProperty("userAssignedIdentities", out _), Is.False);
            }

            WorkloadSpacePatch patch = new WorkloadSpacePatch
            {
                Identity = new ManagedServiceIdentity(identityType)
            };

            using (JsonDocument patchDoc = JsonDocument.Parse(ModelReaderWriter.Write(patch, ModelReaderWriterOptions.Json, AzureResourceManagerComputeWorkloadManagerContext.Default)))
            {
                JsonElement identityElement = patchDoc.RootElement.GetProperty("identity");
                Assert.That(identityElement.GetProperty("type").GetString(), Is.EqualTo(wireType));
                Assert.That(identityElement.TryGetProperty("userAssignedIdentities", out _), Is.False);
            }
        }

        [Test]
        public void WorkloadSpaceDataAndPatchDeserializeSystemAssignedAndNoneIdentities()
        {
            Guid principalId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            Guid tenantId = Guid.Parse("22222222-2222-2222-2222-222222222222");

            BinaryData dataJson = BinaryData.FromString(
                $"{{\"location\":\"eastus\",\"identity\":{{\"type\":\"SystemAssigned\",\"principalId\":\"{principalId}\",\"tenantId\":\"{tenantId}\"}}}}");
            WorkloadSpaceData data = ModelReaderWriter.Read<WorkloadSpaceData>(
                dataJson,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerComputeWorkloadManagerContext.Default);

            Assert.That(data.Identity, Is.Not.Null);
            Assert.That(data.Identity.ManagedServiceIdentityType, Is.EqualTo(ManagedServiceIdentityType.SystemAssigned));
            Assert.That(data.Identity.PrincipalId, Is.EqualTo(principalId));
            Assert.That(data.Identity.TenantId, Is.EqualTo(tenantId));

            BinaryData patchJson = BinaryData.FromString("{\"identity\":{\"type\":\"None\"}}");
            WorkloadSpacePatch patch = ModelReaderWriter.Read<WorkloadSpacePatch>(
                patchJson,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerComputeWorkloadManagerContext.Default);

            Assert.That(patch.Identity, Is.Not.Null);
            Assert.That(patch.Identity.ManagedServiceIdentityType, Is.EqualTo(ManagedServiceIdentityType.None));
            Assert.That(patch.Identity.PrincipalId, Is.Null);
            Assert.That(patch.Identity.TenantId, Is.Null);
        }
    }
}
