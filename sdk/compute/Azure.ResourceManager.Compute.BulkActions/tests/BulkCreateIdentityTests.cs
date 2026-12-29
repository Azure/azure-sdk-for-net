// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.IO;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Compute.BulkActions.Models;
using Azure.ResourceManager.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Compute.BulkActions.Tests
{
    public class BulkCreateIdentityTests
    {
        private static readonly ResourceIdentifier UserIdentityId = new("/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/test/providers/Microsoft.ManagedIdentity/userAssignedIdentities/test");

        [TestCase("SystemAssigned,UserAssigned", "SystemAssigned, UserAssigned")]
        [TestCase("SystemAssigned, UserAssigned", "SystemAssigned, UserAssigned")]
        [TestCase("UserAssigned", "UserAssigned")]
        public void CreateRequestsSerializeIdentity(string input, string expected)
        {
            var identity = new ManagedServiceIdentity(input);
            identity.UserAssignedIdentities.Add(UserIdentityId, new UserAssignedIdentity());
            var profile = new ComputeProfile(new BulkActionVMProperties());
            var basic = new LocationBasedBulkCreateData
            {
                Identity = identity,
                Properties = new BulkCreateProperties(1, profile)
            };
            var custom = new LocationBasedBulkCreateCustomData
            {
                Identity = identity,
                Properties = new BulkCreateCustomProperties(1, profile)
                {
                    OverridesProfile = new BulkCreateCustomOverridesProfile()
                }
            };
            custom.Properties.OverridesProfile.Overrides.Add(new BulkCreateCustomOverride
            {
                VirtualMachineName = "test-vm",
                Identity = identity
            });

            using RequestContent basicContent = LocationBasedBulkCreateData.ToRequestContent(basic);
            using RequestContent customContent = LocationBasedBulkCreateCustomData.ToRequestContent(custom);
            using JsonDocument basicJson = ReadRequest(basicContent);
            using JsonDocument customJson = ReadRequest(customContent);

            AssertIdentity(basicJson.RootElement.GetProperty("identity"), expected);
            AssertIdentity(customJson.RootElement.GetProperty("identity"), expected);
            AssertIdentity(customJson.RootElement.GetProperty("properties").GetProperty("overridesProfile")
                .GetProperty("overrides")[0].GetProperty("identity"), expected);
            Assert.That(identity.ManagedServiceIdentityType.ToString(), Is.EqualTo(input));
        }

        private static JsonDocument ReadRequest(RequestContent content)
        {
            using var stream = new MemoryStream();
            content.WriteTo(stream, default);
            stream.Position = 0;
            return JsonDocument.Parse(stream);
        }

        private static void AssertIdentity(JsonElement identity, string expected)
        {
            Assert.That(identity.GetProperty("type").GetString(), Is.EqualTo(expected));
            Assert.That(identity.GetProperty("userAssignedIdentities").GetProperty(UserIdentityId.ToString()).ValueKind, Is.EqualTo(JsonValueKind.Object));
        }
    }
}
