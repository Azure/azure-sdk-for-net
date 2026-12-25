// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.GuestConfiguration.Inventory.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.GuestConfiguration.Inventory.Tests
{
    public class GuestConfigurationInventoryTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000000";
        private const string ResourceGroupName = "test-rg";
        private const string VmName = "test-vm";
        private const string MachineName = "test-arc-machine";

        private static readonly ResourceIdentifier VmScope = new ResourceIdentifier(
            $"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.Compute/virtualMachines/{VmName}");

        private static readonly ResourceIdentifier ArcScope = new ResourceIdentifier(
            $"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/Microsoft.HybridCompute/machines/{MachineName}");

        private static ArmClient CreateMockArmClient(Func<MockRequest, MockResponse> responseFactory)
        {
            var options = new ArmClientOptions
            {
                Transport = new MockTransport(responseFactory)
            };
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }

        private static MockResponse CreateJsonResponse(int status, string json)
        {
            var response = new MockResponse(status);
            response.AddHeader("Content-Type", "application/json");
            response.SetContent(json);
            return response;
        }

        private static IEnumerable<TestCaseData> InventoryFactories()
        {
            yield return new TestCaseData("applications",
                new Func<ArmClient, ResourceIdentifier, ArmResource>[] { (c, id) => c.GetVmApplicationResource(id), (c, id) => c.GetArcApplicationResource(id) },
                new Func<ArmClient, ResourceIdentifier, ArmCollection>[] { (c, id) => c.GetVmApplications(id), (c, id) => c.GetArcApplications(id) });
            yield return new TestCaseData("certificates",
                new Func<ArmClient, ResourceIdentifier, ArmResource>[] { (c, id) => c.GetVmCertificateResource(id), (c, id) => c.GetArcCertificateResource(id) },
                new Func<ArmClient, ResourceIdentifier, ArmCollection>[] { (c, id) => c.GetVmCertificates(id), (c, id) => c.GetArcCertificates(id) });
            yield return new TestCaseData("deviceInfos",
                new Func<ArmClient, ResourceIdentifier, ArmResource>[] { (c, id) => c.GetVmDeviceInformationResource(id), (c, id) => c.GetArcDeviceInformationResource(id) },
                new Func<ArmClient, ResourceIdentifier, ArmCollection>[] { (c, id) => c.GetAllVmDeviceInformation(id), (c, id) => c.GetAllArcDeviceInformation(id) });
            yield return new TestCaseData("firmwareResources",
                new Func<ArmClient, ResourceIdentifier, ArmResource>[] { (c, id) => c.GetVmFirmwareResource(id), (c, id) => c.GetArcFirmwareResource(id) },
                new Func<ArmClient, ResourceIdentifier, ArmCollection>[] { (c, id) => c.GetVmFirmwares(id), (c, id) => c.GetArcFirmwares(id) });
            yield return new TestCaseData("groups",
                new Func<ArmClient, ResourceIdentifier, ArmResource>[] { (c, id) => c.GetVmGroupResource(id), (c, id) => c.GetArcGroupResource(id) },
                new Func<ArmClient, ResourceIdentifier, ArmCollection>[] { (c, id) => c.GetVmGroups(id), (c, id) => c.GetArcGroups(id) });
            yield return new TestCaseData("services",
                new Func<ArmClient, ResourceIdentifier, ArmResource>[] { (c, id) => c.GetVmServiceResource(id), (c, id) => c.GetArcServiceResource(id) },
                new Func<ArmClient, ResourceIdentifier, ArmCollection>[] { (c, id) => c.GetVmServices(id), (c, id) => c.GetArcServices(id) });
            yield return new TestCaseData("users",
                new Func<ArmClient, ResourceIdentifier, ArmResource>[] { (c, id) => c.GetVmUserResource(id), (c, id) => c.GetArcUserResource(id) },
                new Func<ArmClient, ResourceIdentifier, ArmCollection>[] { (c, id) => c.GetVmUsers(id), (c, id) => c.GetArcUsers(id) });
            yield return new TestCaseData("windowsRoles",
                new Func<ArmClient, ResourceIdentifier, ArmResource>[] { (c, id) => c.GetVmWindowsRoleResource(id), (c, id) => c.GetArcWindowsRoleResource(id) },
                new Func<ArmClient, ResourceIdentifier, ArmCollection>[] { (c, id) => c.GetVmWindowsRoles(id), (c, id) => c.GetArcWindowsRoles(id) });
        }

        [TestCaseSource(nameof(InventoryFactories))]
        public void InventoryFactories_RejectMismatchedScopesBeforeSendingRequests(
            string segment,
            Func<ArmClient, ResourceIdentifier, ArmResource>[] resourceFactories,
            Func<ArmClient, ResourceIdentifier, ArmCollection>[] collectionFactories)
        {
            int requestCount = 0;
            ArmClient client = CreateMockArmClient(_ =>
            {
                requestCount++;
                return new MockResponse(500);
            });
            var scopes = new[] { VmScope, ArcScope };
            for (int i = 0; i < scopes.Length; i++)
            {
                ResourceIdentifier validId = new ResourceIdentifier($"{scopes[i]}/providers/Microsoft.GuestConfiguration/{segment}/item1");
                ResourceIdentifier wrongParentId = new ResourceIdentifier($"{scopes[1 - i]}/providers/Microsoft.GuestConfiguration/{segment}/item1");
                ResourceIdentifier wrongTypeId = new ResourceIdentifier($"{scopes[i]}/providers/Microsoft.GuestConfiguration/otherInventory/item1");

                Assert.That(resourceFactories[i](client, validId).Id, Is.EqualTo(validId));
                Assert.That(collectionFactories[i](client, scopes[i]).Id, Is.EqualTo(scopes[i]));
                Assert.That(Assert.Throws<ArgumentException>(() => resourceFactories[i](client, wrongParentId)).ParamName, Is.EqualTo("id"));
                Assert.That(Assert.Throws<ArgumentException>(() => resourceFactories[i](client, wrongTypeId)).ParamName, Is.EqualTo("id"));
                Assert.That(Assert.Throws<ArgumentException>(() => collectionFactories[i](client, scopes[1 - i])).ParamName, Is.EqualTo("id"));
            }
            Assert.That(requestCount, Is.Zero);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task GetDeviceInformation_PreservesDeviceInfosWireRoute(bool isArc)
        {
            ResourceIdentifier scope = isArc ? ArcScope : VmScope;
            string resourceId = $"{scope}/providers/Microsoft.GuestConfiguration/deviceInfos/dev1";
            var requestedUris = new List<Uri>();
            ArmClient client = CreateMockArmClient(request =>
            {
                requestedUris.Add(request.Uri.ToUri());
                return CreateJsonResponse(200, "{" +
                    $"\"id\":\"{resourceId}\"," +
                    "\"name\":\"dev1\"," +
                    "\"type\":\"Microsoft.GuestConfiguration/deviceInfos\"," +
                    "\"properties\":{\"biosVersion\":\"1.0.0\",\"systemProductName\":\"Virtual Machine\"}}");
            });

            GuestConfigurationInventoryDeviceInformationData syncData = isArc
                ? client.GetArcDeviceInformation(ArcScope, deviceInformationName: "dev1").Value.Data
                : client.GetVmDeviceInformation(VmScope, deviceInformationName: "dev1").Value.Data;
            GuestConfigurationInventoryDeviceInformationData asyncData = isArc
                ? (await client.GetArcDeviceInformationAsync(ArcScope, deviceInformationName: "dev1")).Value.Data
                : (await client.GetVmDeviceInformationAsync(VmScope, deviceInformationName: "dev1")).Value.Data;
            Assert.That(syncData.Properties.BiosVersion, Is.EqualTo("1.0.0"));
            Assert.That(asyncData.Properties.SystemProductName, Is.EqualTo("Virtual Machine"));
            Assert.That(requestedUris.Count, Is.EqualTo(2));
            Assert.That(requestedUris.All(uri => uri.AbsolutePath == resourceId), Is.True);
            ResourceIdentifier id = isArc
                ? ArcDeviceInformationResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, MachineName, deviceInformationName: "dev1")
                : VmDeviceInformationResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, VmName, deviceInformationName: "dev1");
            Assert.That(id.ToString(), Is.EqualTo(resourceId));
        }

        [Test]
        public async Task GetVmApplication_SyncAndAsync_DeserializesPropertiesAndHandlesNotFound()
        {
            var requestedUris = new List<string>();
            string resourceId = $"{VmScope}/providers/Microsoft.GuestConfiguration/applications/app1";
            string json = "{" +
                $"\"id\":\"{resourceId}\"," +
                "\"name\":\"app1\"," +
                "\"type\":\"Microsoft.GuestConfiguration/applications\"," +
                "\"properties\":{" +
                    "\"lastObservedAt\":\"2026-03-01T12:00:00Z\"," +
                    "\"version\":\"1.2.3\"," +
                    "\"publisher\":\"Contoso\"," +
                    "\"architecture\":\"x64\"," +
                    "\"applicationType\":\"MSI\"," +
                    "\"displayName\":\"Contoso App\"," +
                    "\"installDate\":\"2026-02-01T08:30:00Z\"," +
                    "\"url\":\"https://contoso.example/app\"" +
                "}}";

            ArmClient client = CreateMockArmClient(request =>
            {
                requestedUris.Add(request.Uri.ToString());
                if (request.Uri.Path.EndsWith("/applications/missing", StringComparison.Ordinal))
                {
                    return new MockResponse(404);
                }
                return CreateJsonResponse(200, json);
            });

            VmApplicationCollection collection = client.GetVmApplications(VmScope);

            VmApplicationResource syncResource = collection.Get("app1").Value;
            Assert.That(syncResource.Data.Name, Is.EqualTo("app1"));
            Assert.That(syncResource.Data.Properties.Version, Is.EqualTo("1.2.3"));
            Assert.That(syncResource.Data.Properties.Publisher, Is.EqualTo("Contoso"));
            Assert.That(syncResource.Data.Properties.DisplayName, Is.EqualTo("Contoso App"));
            Assert.That(syncResource.Data.Properties.LastObservedOn, Is.EqualTo(new DateTimeOffset(2026, 3, 1, 12, 0, 0, TimeSpan.Zero)));
            Assert.That(syncResource.Data.Properties.InstalledOn, Is.EqualTo(new DateTimeOffset(2026, 2, 1, 8, 30, 0, TimeSpan.Zero)));
            Assert.That(syncResource.Data.Properties.Uri, Is.EqualTo(new Uri("https://contoso.example/app")));

            VmApplicationResource asyncResource = (await collection.GetAsync("app1")).Value;
            Assert.That(asyncResource.Data.Name, Is.EqualTo("app1"));

            Assert.That((await collection.ExistsAsync("app1")).Value, Is.True);
            Assert.That(collection.Exists("missing").Value, Is.False);

            NullableResponse<VmApplicationResource> missing = await collection.GetIfExistsAsync("missing");
            Assert.That(missing.HasValue, Is.False);

            Assert.That(requestedUris.All(u => u.Contains("/providers/Microsoft.Compute/virtualMachines/test-vm/providers/Microsoft.GuestConfiguration/applications/")), Is.True);
            Assert.That(requestedUris.All(u => u.Contains("api-version=2026-03-19-preview")), Is.True);
        }

        [Test]
        public async Task GetAllVmApplications_MultiPage_FollowsNextLinkSyncAndAsync()
        {
            string page2Url = $"https://management.azure.com{VmScope}/providers/Microsoft.GuestConfiguration/applications?api-version=2026-03-19-preview&skipToken=page2";
            string page1Json = "{" +
                "\"value\":[{" +
                    $"\"id\":\"{VmScope}/providers/Microsoft.GuestConfiguration/applications/app1\"," +
                    "\"name\":\"app1\"," +
                    "\"type\":\"Microsoft.GuestConfiguration/applications\"," +
                    "\"properties\":{\"displayName\":\"App One\"}" +
                "}]," +
                $"\"nextLink\":\"{page2Url}\"" +
            "}";
            string page2Json = "{" +
                "\"value\":[{" +
                    $"\"id\":\"{VmScope}/providers/Microsoft.GuestConfiguration/applications/app2\"," +
                    "\"name\":\"app2\"," +
                    "\"type\":\"Microsoft.GuestConfiguration/applications\"," +
                    "\"properties\":{\"displayName\":\"App Two\"}" +
                "}]" +
            "}";

            var requestedUris = new List<string>();
            ArmClient client = CreateMockArmClient(request =>
            {
                string uri = request.Uri.ToString();
                requestedUris.Add(uri);
                return uri.Contains("skipToken=page2")
                    ? CreateJsonResponse(200, page2Json)
                    : CreateJsonResponse(200, page1Json);
            });

            VmApplicationCollection collection = client.GetVmApplications(VmScope);

            List<string> syncNames = collection.GetAll().Select(r => r.Data.Name).ToList();
            Assert.That(syncNames, Is.EqualTo(new[] { "app1", "app2" }));

            var asyncNames = new List<string>();
            await foreach (VmApplicationResource item in collection.GetAllAsync())
            {
                asyncNames.Add(item.Data.Name);
            }
            Assert.That(asyncNames, Is.EqualTo(new[] { "app1", "app2" }));
            Assert.That(requestedUris.Count, Is.EqualTo(4));
        }

        [Test]
        public async Task GetAllArcFirmwares_MultiPage_PreservesFirmwareResourcesRoute()
        {
            string page2Url = $"https://management.azure.com{ArcScope}/providers/Microsoft.GuestConfiguration/firmwareResources?api-version=2026-03-19-preview&skipToken=p2";
            string page1Json = "{" +
                "\"value\":[{" +
                    $"\"id\":\"{ArcScope}/providers/Microsoft.GuestConfiguration/firmwareResources/fw1\"," +
                    "\"name\":\"fw1\"," +
                    "\"type\":\"Microsoft.GuestConfiguration/firmwareResources\"," +
                    "\"properties\":{\"lastObservedAt\":\"2026-03-02T00:00:00Z\",\"firmwareClasses\":[\"UEFI\"]}" +
                "}]," +
                $"\"nextLink\":\"{page2Url}\"" +
            "}";
            string page2Json = "{" +
                "\"value\":[{" +
                    $"\"id\":\"{ArcScope}/providers/Microsoft.GuestConfiguration/firmwareResources/fw2\"," +
                    "\"name\":\"fw2\"," +
                    "\"type\":\"Microsoft.GuestConfiguration/firmwareResources\"," +
                    "\"properties\":{\"lastObservedAt\":\"2026-03-03T00:00:00Z\",\"firmwareClasses\":[\"TPM\"]}" +
                "}]" +
            "}";

            var requestedUris = new List<string>();
            ArmClient client = CreateMockArmClient(request =>
            {
                string uri = request.Uri.ToString();
                requestedUris.Add(uri);
                return uri.Contains("skipToken=p2")
                    ? CreateJsonResponse(200, page2Json)
                    : CreateJsonResponse(200, page1Json);
            });

            ArcFirmwareCollection collection = client.GetArcFirmwares(ArcScope);
            var items = new List<ArcFirmwareResource>();
            await foreach (ArcFirmwareResource item in collection.GetAllAsync())
            {
                items.Add(item);
            }

            Assert.That(items.Count, Is.EqualTo(2));
            Assert.That(items[0].Data.Name, Is.EqualTo("fw1"));
            Assert.That(items[0].Data.Properties.FirmwareClasses, Is.EqualTo(new[] { "UEFI" }));
            Assert.That(items[1].Data.Name, Is.EqualTo("fw2"));
            Assert.That(items[1].Data.Properties.FirmwareClasses, Is.EqualTo(new[] { "TPM" }));
            Assert.That(requestedUris.All(u => u.Contains("/providers/Microsoft.HybridCompute/machines/test-arc-machine/providers/Microsoft.GuestConfiguration/firmwareResources")), Is.True);

            ResourceIdentifier expectedVmId = VmFirmwareResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, VmName, firmwareName: "fw1");
            Assert.That(expectedVmId.ToString(), Is.EqualTo($"{VmScope}/providers/Microsoft.GuestConfiguration/firmwareResources/fw1"));

            ResourceIdentifier expectedArcId = ArcFirmwareResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, MachineName, firmwareName: "fw1");
            Assert.That(expectedArcId.ToString(), Is.EqualTo($"{ArcScope}/providers/Microsoft.GuestConfiguration/firmwareResources/fw1"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task GetFirmware_SyncAndAsync_PreservesFirmwareResourcesRoute(bool isArc)
        {
            ResourceIdentifier scope = isArc ? ArcScope : VmScope;
            string resourceId = $"{scope}/providers/Microsoft.GuestConfiguration/firmwareResources/fw1";
            string json = "{" +
                $"\"id\":\"{resourceId}\"," +
                "\"name\":\"fw1\"," +
                "\"type\":\"Microsoft.GuestConfiguration/firmwareResources\"," +
                "\"properties\":{\"firmwareClasses\":[\"UEFI\"]}" +
            "}";
            var requestedUris = new List<Uri>();
            ArmClient client = CreateMockArmClient(request =>
            {
                requestedUris.Add(request.Uri.ToUri());
                return CreateJsonResponse(200, json);
            });

            GuestConfigurationInventoryFirmwareData syncData = isArc
                ? client.GetArcFirmware(ArcScope, firmwareName: "fw1").Value.Data
                : client.GetVmFirmware(VmScope, firmwareName: "fw1").Value.Data;
            GuestConfigurationInventoryFirmwareData asyncData = isArc
                ? (await client.GetArcFirmwareAsync(ArcScope, firmwareName: "fw1")).Value.Data
                : (await client.GetVmFirmwareAsync(VmScope, firmwareName: "fw1")).Value.Data;

            Assert.That(syncData.Id.ToString(), Is.EqualTo(resourceId));
            Assert.That(syncData.Properties.FirmwareClasses, Is.EqualTo(new[] { "UEFI" }));
            Assert.That(asyncData.Id.ToString(), Is.EqualTo(resourceId));
            Assert.That(asyncData.Properties.FirmwareClasses, Is.EqualTo(new[] { "UEFI" }));
            Assert.That(requestedUris.Count, Is.EqualTo(2));
            Assert.That(requestedUris.All(uri => uri.AbsolutePath == resourceId), Is.True);
            Assert.That(requestedUris.All(uri => uri.Query.Contains("api-version=2026-03-19-preview")), Is.True);
        }

        [Test]
        public async Task GetInventoryResources_DeserializesRenamedBooleanAndTimestampWireProperties()
        {
            ArmClient client = CreateMockArmClient(request =>
            {
                string path = request.Uri.Path;
                if (path.EndsWith("/certificates/cert1", StringComparison.Ordinal))
                {
                    return CreateJsonResponse(200, "{" +
                        $"\"id\":\"{VmScope}/providers/Microsoft.GuestConfiguration/certificates/cert1\"," +
                        "\"name\":\"cert1\"," +
                        "\"type\":\"Microsoft.GuestConfiguration/certificates\"," +
                        "\"properties\":{" +
                            "\"subject\":\"CN=contoso\"," +
                            "\"issuer\":\"CN=root\"," +
                            "\"notBefore\":\"2026-01-01T00:00:00Z\"," +
                            "\"notAfter\":\"2027-01-01T00:00:00Z\"," +
                            "\"hasPrivateKey\":true," +
                            "\"keySize\":2048," +
                            "\"keyUsage\":[\"DigitalSignature\"]," +
                            "\"eku\":[\"1.3.6.1.5.5.7.3.1\"]," +
                            "\"san\":[\"contoso.example\"]" +
                        "}}");
                }
                if (path.EndsWith("/deviceInfos/dev1", StringComparison.Ordinal))
                {
                    return CreateJsonResponse(200, "{" +
                        $"\"id\":\"{ArcScope}/providers/Microsoft.GuestConfiguration/deviceInfos/dev1\"," +
                        "\"name\":\"dev1\"," +
                        "\"type\":\"Microsoft.GuestConfiguration/deviceInfos\"," +
                        "\"properties\":{" +
                            "\"biosVersion\":\"1.0.0\"," +
                            "\"biosReleaseDate\":\"2025-11-15T00:00:00Z\"," +
                            "\"systemManufacturer\":\"Microsoft Corporation\"," +
                            "\"systemProductName\":\"Virtual Machine\"" +
                        "}}");
                }
                if (path.EndsWith("/groups/grp1", StringComparison.Ordinal))
                {
                    return CreateJsonResponse(200, "{" +
                        $"\"id\":\"{VmScope}/providers/Microsoft.GuestConfiguration/groups/grp1\"," +
                        "\"name\":\"grp1\"," +
                        "\"type\":\"Microsoft.GuestConfiguration/groups\"," +
                        "\"properties\":{" +
                            "\"groupId\":\"S-1-5-32-544\"," +
                            "\"localAccount\":true," +
                            "\"comment\":\"Administrators\"," +
                            "\"members\":[\"admin1\"]" +
                        "}}");
                }
                if (path.EndsWith("/services/svc1", StringComparison.Ordinal))
                {
                    return CreateJsonResponse(200, "{" +
                        $"\"id\":\"{ArcScope}/providers/Microsoft.GuestConfiguration/services/svc1\"," +
                        "\"name\":\"svc1\"," +
                        "\"type\":\"Microsoft.GuestConfiguration/services\"," +
                        "\"properties\":{" +
                            "\"displayName\":\"Guest Service\"," +
                            "\"acceptPause\":true," +
                            "\"acceptStop\":true," +
                            "\"delayedAutoStart\":false," +
                            "\"started\":true," +
                            "\"checkPoint\":42," +
                            "\"desktopInteract\":false" +
                        "}}");
                }
                if (path.EndsWith("/users/user1", StringComparison.Ordinal))
                {
                    return CreateJsonResponse(200, "{" +
                        $"\"id\":\"{VmScope}/providers/Microsoft.GuestConfiguration/users/user1\"," +
                        "\"name\":\"user1\"," +
                        "\"type\":\"Microsoft.GuestConfiguration/users\"," +
                        "\"properties\":{" +
                            "\"fullName\":\"Admin User\"," +
                            "\"enabled\":true," +
                            "\"lockout\":false," +
                            "\"userPasswordChangePermission\":true," +
                            "\"passwordExpires\":true," +
                            "\"passwordRequired\":true," +
                            "\"passwordExpiresInUTC\":\"2026-06-01T00:00:00Z\"," +
                            "\"passwordLastSet\":\"2026-02-01T00:00:00Z\"," +
                            "\"accountExpires\":\"2027-06-01T00:00:00Z\"" +
                        "}}");
                }
                if (path.EndsWith("/windowsRoles/role1", StringComparison.Ordinal))
                {
                    return CreateJsonResponse(200, "{" +
                        $"\"id\":\"{ArcScope}/providers/Microsoft.GuestConfiguration/windowsRoles/role1\"," +
                        "\"name\":\"role1\"," +
                        "\"type\":\"Microsoft.GuestConfiguration/windowsRoles\"," +
                        "\"properties\":{" +
                            "\"displayName\":\"Web Server (IIS)\"," +
                            "\"installedState\":\"Installed\"," +
                            "\"dependsOn\":[\"WAS\"]," +
                            "\"subFeatures\":[\"Web-Http-Logging\"]" +
                        "}}");
                }
                return new MockResponse(404);
            });

            GuestConfigurationInventoryCertificateProperties certProps = (await client.GetVmCertificateAsync(VmScope, "cert1")).Value.Data.Properties;
            Assert.That(certProps.NotBeforeOn, Is.EqualTo(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)));
            Assert.That(certProps.NotAfterOn, Is.EqualTo(new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero)));
            Assert.That(certProps.HasPrivateKey, Is.True);
            Assert.That(certProps.ExtendedKeyUsage, Is.EqualTo(new[] { "1.3.6.1.5.5.7.3.1" }));
            Assert.That(certProps.SubjectAlternativeNames, Is.EqualTo(new[] { "contoso.example" }));

            GuestConfigurationInventoryDeviceInformationProperties devProps = (await client.GetArcDeviceInformationAsync(ArcScope, deviceInformationName: "dev1")).Value.Data.Properties;
            Assert.That(devProps.BiosVersion, Is.EqualTo("1.0.0"));
            Assert.That(devProps.BiosReleasedOn, Is.EqualTo(new DateTimeOffset(2025, 11, 15, 0, 0, 0, TimeSpan.Zero)));

            GuestConfigurationInventoryGroupProperties grpProps = (await client.GetVmGroupAsync(VmScope, "grp1")).Value.Data.Properties;
            Assert.That(grpProps.GroupId, Is.EqualTo("S-1-5-32-544"));
            Assert.That(grpProps.IsLocalAccount, Is.True);
            Assert.That(grpProps.Members, Is.EqualTo(new[] { "admin1" }));

            GuestConfigurationInventoryServiceProperties svcProps = (await client.GetArcServiceAsync(ArcScope, "svc1")).Value.Data.Properties;
            Assert.That(svcProps.CanPause, Is.True);
            Assert.That(svcProps.CanStop, Is.True);
            Assert.That(svcProps.IsAutoStartDelayed, Is.False);
            Assert.That(svcProps.IsStarted, Is.True);
            Assert.That(svcProps.Checkpoint, Is.EqualTo(42));
            Assert.That(svcProps.CanInteractWithDesktop, Is.False);

            GuestConfigurationInventoryUserProperties userProps = (await client.GetVmUserAsync(VmScope, "user1")).Value.Data.Properties;
            Assert.That(userProps.IsEnabled, Is.True);
            Assert.That(userProps.IsLockedOut, Is.False);
            Assert.That(userProps.CanChangePassword, Is.True);
            Assert.That(userProps.DoesPasswordExpire, Is.True);
            Assert.That(userProps.IsPasswordRequired, Is.True);
            Assert.That(userProps.PasswordExpiresOn, Is.EqualTo(new DateTimeOffset(2026, 6, 1, 0, 0, 0, TimeSpan.Zero)));
            Assert.That(userProps.PasswordLastSetOn, Is.EqualTo(new DateTimeOffset(2026, 2, 1, 0, 0, 0, TimeSpan.Zero)));
            Assert.That(userProps.AccountExpiresOn, Is.EqualTo(new DateTimeOffset(2027, 6, 1, 0, 0, 0, TimeSpan.Zero)));

            WindowsRoleProperties roleProps = (await client.GetArcWindowsRoleAsync(ArcScope, "role1")).Value.Data.Properties;
            Assert.That(roleProps.DisplayName, Is.EqualTo("Web Server (IIS)"));
            Assert.That(roleProps.InstalledState, Is.EqualTo("Installed"));
            Assert.That(roleProps.DependsOn, Is.EqualTo(new[] { "WAS" }));
            Assert.That(roleProps.SubFeatures, Is.EqualTo(new[] { "Web-Http-Logging" }));
        }
    }
}
