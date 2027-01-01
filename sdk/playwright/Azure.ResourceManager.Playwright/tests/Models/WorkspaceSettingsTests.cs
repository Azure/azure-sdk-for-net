// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Playwright.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Playwright.Tests
{
    public class WorkspaceSettingsTests
    {
        [TestCase(false)]
        [TestCase(true)]
        public void FactorySubnetNullIsOmittedUntilPropertyIsExplicitlySet(bool passNull)
        {
            var properties = passNull
                ? ArmPlaywrightModelFactory.PlaywrightWorkspaceUpdateProperties(subnetId: null)
                : ArmPlaywrightModelFactory.PlaywrightWorkspaceUpdateProperties();
            var patch = new PlaywrightWorkspacePatch { Properties = properties };

            using (var omitted = JsonDocument.Parse(ModelReaderWriter.Write(patch, new ModelReaderWriterOptions("W"))))
            {
                Assert.IsFalse(omitted.RootElement.GetProperty("properties").TryGetProperty("subnetId", out _));
            }

            properties.SubnetId = null;
            using var explicitNull = JsonDocument.Parse(ModelReaderWriter.Write(patch, new ModelReaderWriterOptions("W")));
            Assert.AreEqual(JsonValueKind.Null, explicitNull.RootElement.GetProperty("properties").GetProperty("subnetId").ValueKind);
        }

        [Test]
        public void WorkspaceAuthenticationPreservesWireNames()
        {
            var properties = ArmPlaywrightModelFactory.PlaywrightWorkspaceProperties(
                webBotAuthentication: new WebBotAuthenticationSettings
                {
                    Status = PlaywrightEnablementStatus.Enabled,
                    SigningKey = WebBotAuthenticationSigningKey.Workspace
                });

            var data = ModelReaderWriter.Write(properties, new ModelReaderWriterOptions("W"));
            using var document = JsonDocument.Parse(data);
            var authentication = document.RootElement.GetProperty("webBotAuth");
            Assert.AreEqual("Enabled", authentication.GetProperty("status").GetString());
            Assert.AreEqual("Workspace", authentication.GetProperty("signingKey").GetString());
            Assert.IsFalse(document.RootElement.TryGetProperty("webBotAuthentication", out _));

            var roundTrip = ModelReaderWriter.Read<PlaywrightWorkspaceProperties>(data);
            Assert.AreEqual(PlaywrightEnablementStatus.Enabled, roundTrip.WebBotAuthentication.Status);
            Assert.AreEqual(WebBotAuthenticationSigningKey.Workspace, roundTrip.WebBotAuthentication.SigningKey);
        }

        [Test]
        public void PatchAuthenticationPreservesOmittedSigningKey()
        {
            var properties = ArmPlaywrightModelFactory.PlaywrightWorkspaceUpdateProperties(
                webBotAuthentication: new WebBotAuthenticationSettingsPatch
                {
                    Status = PlaywrightEnablementStatus.Disabled
                });
            var patch = new PlaywrightWorkspacePatch { Properties = properties };

            var data = ModelReaderWriter.Write(patch, new ModelReaderWriterOptions("W"));
            using var document = JsonDocument.Parse(data);
            var authentication = document.RootElement.GetProperty("properties").GetProperty("webBotAuth");
            Assert.AreEqual("Disabled", authentication.GetProperty("status").GetString());
            Assert.IsFalse(authentication.TryGetProperty("signingKey", out _));

            var roundTrip = ModelReaderWriter.Read<PlaywrightWorkspacePatch>(data);
            Assert.AreEqual(PlaywrightEnablementStatus.Disabled, roundTrip.Properties.WebBotAuthentication.Status);
            Assert.IsNull(roundTrip.Properties.WebBotAuthentication.SigningKey);
        }

        [Test]
        public void WorkspaceStorageIdentityPreservesWireNames()
        {
            var identityId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/test/providers/Microsoft.ManagedIdentity/userAssignedIdentities/storage");
            var properties = ArmPlaywrightModelFactory.PlaywrightWorkspaceProperties(
                storageIdentity: ArmPlaywrightModelFactory.PlaywrightManagedIdentity(
                    identityType: PlaywrightManagedIdentityType.UserAssigned,
                    resourceId: identityId));

            var data = ModelReaderWriter.Write(properties, new ModelReaderWriterOptions("W"));
            using var document = JsonDocument.Parse(data);
            var identity = document.RootElement.GetProperty("storageIdentity");
            Assert.AreEqual("UserAssigned", identity.GetProperty("type").GetString());
            Assert.AreEqual(identityId.ToString(), identity.GetProperty("resourceId").GetString());

            var roundTrip = ModelReaderWriter.Read<PlaywrightWorkspaceProperties>(data);
            Assert.AreEqual(PlaywrightManagedIdentityType.UserAssigned, roundTrip.StorageIdentity.IdentityType);
            Assert.AreEqual(identityId, roundTrip.StorageIdentity.ResourceId);
        }
    }
}
