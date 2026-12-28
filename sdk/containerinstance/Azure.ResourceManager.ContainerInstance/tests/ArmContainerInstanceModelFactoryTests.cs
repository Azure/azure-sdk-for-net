// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using Azure.Core;
using Azure.ResourceManager.ContainerInstance.Models;
using Azure.ResourceManager.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.ContainerInstance.Tests
{
    public class ArmContainerInstanceModelFactoryTests
    {
        [Test]
        public void ContainerGroupDataCompatibilityOverloadSupportsNamedOptionalArguments()
        {
            ContainerGroupData data = ArmContainerInstanceModelFactory.ContainerGroupData(
                name: "cg",
                location: AzureLocation.EastUS,
                containerGroupProvisioningState: ContainerGroupProvisioningState.Succeeded);

            Assert.AreEqual("cg", data.Name);
            Assert.AreEqual(AzureLocation.EastUS, data.Location);
            Assert.AreEqual("Succeeded", data.ProvisioningState);
            Assert.AreEqual(ContainerGroupProvisioningState.Succeeded, data.ContainerGroupProvisioningState);
        }

        [Test]
        public void ContainerGroupProfileDataCompatibilityOverloadSupportsPositionalDiagnosticsLogAnalytics()
        {
            ResourceIdentifier id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.ContainerInstance/containerGroupProfiles/cgp");
            ContainerGroupLogAnalytics logAnalytics = new ContainerGroupLogAnalytics("workspace-id", "workspace-key");

            ContainerGroupProfileData data = ArmContainerInstanceModelFactory.ContainerGroupProfileData(
                id,
                "cgp",
                ContainerGroupProfileResource.ResourceType,
                null,
                null,
                AzureLocation.EastUS,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                logAnalytics);

            Assert.AreEqual(id, data.Id);
            Assert.AreEqual("cgp", data.Name);
            Assert.AreSame(logAnalytics, data.DiagnosticsLogAnalytics);
        }

        [Test]
        public void NGroupDataCompatibilityOverloadSupportsPositionalIdentity()
        {
            ResourceIdentifier id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.ContainerInstance/ngroups/ng");
            ManagedServiceIdentity identity = new ManagedServiceIdentity(ManagedServiceIdentityType.SystemAssigned);

            NGroupData data = ArmContainerInstanceModelFactory.NGroupData(
                id,
                "ng",
                NGroupResource.ResourceType,
                null,
                new Dictionary<string, string>(),
                AzureLocation.EastUS,
                identity);

            Assert.AreEqual(id, data.Id);
            Assert.AreEqual("ng", data.Name);
            Assert.AreSame(identity, data.Identity);
        }

        [Test]
        public void NGroupPatchCompatibilityOverloadSupportsPositionalIdentity()
        {
            ManagedServiceIdentity identity = new ManagedServiceIdentity(ManagedServiceIdentityType.SystemAssigned);

            NGroupPatch patch = ArmContainerInstanceModelFactory.NGroupPatch(null, identity);

            Assert.AreSame(identity, patch.Identity);
        }
    }
}
