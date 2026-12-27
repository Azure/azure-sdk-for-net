// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.ContainerRegistry.Models;
using Azure.ResourceManager.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.ContainerRegistry.Tests
{
    public class ModelFactoryCompatibilityTests
    {
        [TestCase("mcr.microsoft.com")]
        [TestCase("https://MCR.microsoft.com/path")]
        [TestCase("")]
        [TestCase(null)]
        public void LegacyImportSourceFactoryPreservesArguments(string registryAddress)
        {
            var resourceId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.ContainerRegistry/registries/source");
            var credentials = ArmContainerRegistryModelFactory.ContainerRegistryImportSourceCredentials("username", "password");

            var source = ArmContainerRegistryModelFactory.ContainerRegistryImportSource(
                resourceId, registryAddress, credentials, "repository:tag");

            Assert.That(source.ResourceId, Is.EqualTo(resourceId));
            Assert.That(source.RegistryAddress, Is.EqualTo(registryAddress));
            Assert.That(source.Credentials, Is.SameAs(credentials));
            Assert.That(source.SourceImage, Is.EqualTo("repository:tag"));
        }

        [TestCase("https://mcr.microsoft.com/")]
        [TestCase("https://myregistry.azurecr.io:443")]
        [TestCase("https://MCR.microsoft.com/path")]
        public void LegacyImportSourceFactoryMapsAbsoluteAddressToCurrentWireModel(string address)
        {
            var options = new ModelReaderWriterOptions("W");
            var source = ArmContainerRegistryModelFactory.ContainerRegistryImportSource(
                null, address, null, "repository:tag");

            using var json = JsonDocument.Parse(ModelReaderWriter.Write(source, options));
            Assert.That(json.RootElement.GetProperty("registryUri").GetString(), Is.EqualTo(address));
            Assert.That(json.RootElement.TryGetProperty("registryAddress", out _), Is.False);

            var direct = new ContainerRegistryImportSource("repository:tag")
            {
                RegistryAddress = address
            };
            using var directJson = JsonDocument.Parse(ModelReaderWriter.Write(direct, options));
            Assert.That(directJson.RootElement.GetProperty("registryUri").GetString(), Is.EqualTo(address));
            Assert.That(directJson.RootElement.TryGetProperty("registryAddress", out _), Is.False);
        }

        [TestCase("mcr.microsoft.com")]
        [TestCase("registry.hub.docker.com")]
        public void ImportSourceSerializesBareHostnameRegistryAddress(string address)
        {
            var options = new ModelReaderWriterOptions("W");
            var source = new ContainerRegistryImportSource("library/hello-world:latest")
            {
                RegistryAddress = address
            };

            BinaryData serialized = ModelReaderWriter.Write(source, options);
            using var json = JsonDocument.Parse(serialized);
            Assert.That(json.RootElement.GetProperty("registryUri").GetString(), Is.EqualTo(address));
            Assert.That(json.RootElement.TryGetProperty("registryAddress", out _), Is.False);

            var roundTrip = ModelReaderWriter.Read<ContainerRegistryImportSource>(serialized, options);
            Assert.That(roundTrip.RegistryAddress, Is.EqualTo(address));
            Assert.That(roundTrip.SourceImage, Is.EqualTo("library/hello-world:latest"));

            var fromFactory = ArmContainerRegistryModelFactory.ContainerRegistryImportSource(
                registryAddress: address,
                sourceImage: "library/hello-world:latest");
            using var factoryJson = JsonDocument.Parse(ModelReaderWriter.Write(fromFactory, options));
            Assert.That(factoryJson.RootElement.GetProperty("registryUri").GetString(), Is.EqualTo(address));
        }

        [Test]
        public void PrivateLinkResourceRequiredZoneNamesHandlesNullProperties()
        {
            var empty = ArmContainerRegistryModelFactory.ContainerRegistryPrivateLinkResourceData();
            Assert.That(empty.RequiredMembers, Is.Not.Null.And.Empty);
            Assert.That(empty.RequiredZoneNames, Is.Not.Null.And.Empty);

            var omittedProperties = ModelReaderWriter.Read<ContainerRegistryPrivateLinkResourceData>(
                BinaryData.FromString("{}"),
                new ModelReaderWriterOptions("W"));
            Assert.That(omittedProperties.RequiredMembers, Is.Not.Null.And.Empty);
            Assert.That(omittedProperties.RequiredZoneNames, Is.Not.Null.And.Empty);

            var populated = ArmContainerRegistryModelFactory.ContainerRegistryPrivateLinkResourceData(
                requiredMembers: new[] { "registry" },
                requiredZoneNames: new[] { "privatelink.azurecr.io" });
            Assert.That(populated.RequiredMembers, Is.EqualTo(new[] { "registry" }));
            Assert.That(populated.RequiredZoneNames, Is.EqualTo(new[] { "privatelink.azurecr.io" }));
        }

        [Test]
        public void LegacyImportSourceFactoryRetainsOptionalArguments()
        {
            var named = ArmContainerRegistryModelFactory.ContainerRegistryImportSource(
                registryAddress: "mcr.microsoft.com",
                sourceImage: "library/hello-world:latest");
            var empty = ArmContainerRegistryModelFactory.ContainerRegistryImportSource();
            var uriAddress = ArmContainerRegistryModelFactory.ContainerRegistryImportSource(registryAddress: "https://mcr.microsoft.com/");

            Assert.That(named.ResourceId, Is.Null);
            Assert.That(named.RegistryAddress, Is.EqualTo("mcr.microsoft.com"));
            Assert.That(named.Credentials, Is.Null);
            Assert.That(named.SourceImage, Is.EqualTo("library/hello-world:latest"));
            Assert.That(empty.RegistryAddress, Is.Null);
            Assert.That(empty.SourceImage, Is.Null);
#pragma warning disable CS0618 // The URI property remains the underlying wire representation.
            Assert.That(uriAddress.RegistryUri, Is.EqualTo(new Uri("https://mcr.microsoft.com/")));
#pragma warning restore CS0618
            Assert.That(uriAddress.RegistryAddress, Is.EqualTo("https://mcr.microsoft.com/"));
        }

        [TestCase("ResourceGroupReuse")]
        [TestCase("FutureScope")]
        [TestCase(null)]
        public void LegacyNameAvailabilityFactoryPreservesWireFields(string scopeValue)
        {
            AutoGeneratedDomainNameLabelScope? scope = scopeValue == null ? default(AutoGeneratedDomainNameLabelScope?) : new AutoGeneratedDomainNameLabelScope(scopeValue);
            var content = ArmContainerRegistryModelFactory.ContainerRegistryNameAvailabilityContent(
                "registry", ContainerRegistryResourceType.MicrosoftContainerRegistryRegistries, "resource-group", scope);
            var options = new ModelReaderWriterOptions("W");

            Assert.That(content.ResourceGroupName, Is.EqualTo("resource-group"));
            Assert.That(content.AutoGeneratedDomainNameLabelScope, Is.EqualTo(scope));
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(content, options));
            Assert.That(json.RootElement.GetProperty("resourceGroupName").GetString(), Is.EqualTo("resource-group"));
            if (scopeValue == null)
            {
                Assert.That(json.RootElement.TryGetProperty("autoGeneratedDomainNameLabelScope", out _), Is.False);
            }
            else
            {
                Assert.That(json.RootElement.GetProperty("autoGeneratedDomainNameLabelScope").GetString(), Is.EqualTo(scopeValue));
            }

            var roundTrip = ModelReaderWriter.Read<ContainerRegistryNameAvailabilityContent>(ModelReaderWriter.Write(content, options), options);
            Assert.That(roundTrip.ResourceGroupName, Is.EqualTo(content.ResourceGroupName));
            Assert.That(roundTrip.AutoGeneratedDomainNameLabelScope, Is.EqualTo(scope));
        }

        [Test]
        public void NameAvailabilityResponseRetainsLegacyLoginServer()
        {
            const string server = "registry-hash.azurecr.io";
            var result = ArmContainerRegistryModelFactory.ContainerRegistryNameAvailableResult(server, true, "reason", "message");

            Assert.That(result.AvailableLoginServerName, Is.EqualTo(server));
            Assert.That(result.IsNameAvailable, Is.True);
            Assert.That(result.Reason, Is.EqualTo("reason"));
            Assert.That(result.Message, Is.EqualTo("message"));

            var response = ModelReaderWriter.Read<ContainerRegistryNameAvailableResult>(
                BinaryData.FromString("{\"availableLoginServerName\":\"registry-hash.azurecr.io\",\"nameAvailable\":true}"),
                new ModelReaderWriterOptions("W"));
            Assert.That(response.AvailableLoginServerName, Is.EqualTo(server));
            Assert.That(response.IsNameAvailable, Is.True);
        }

        [TestCase("TenantReuse")]
        [TestCase("FutureScope")]
        [TestCase(null)]
        public void LegacyRegistryFactoryPreservesNestedDomainNameLabelScope(string scopeValue)
        {
            AutoGeneratedDomainNameLabelScope? scope = scopeValue == null ? default(AutoGeneratedDomainNameLabelScope?) : new AutoGeneratedDomainNameLabelScope(scopeValue);
            var sku = new ContainerRegistrySku(ContainerRegistrySkuName.Basic);
            var data = ArmContainerRegistryModelFactory.ContainerRegistryData(
                null, "registry", ContainerRegistryResource.ResourceType, null, null, AzureLocation.WestUS, sku,
                null, null, null, null, null, null, null, null, null, null, null, null, null, null,
                null, null, null, scope, null);
            var options = new ModelReaderWriterOptions("W");

            Assert.That(data.Sku, Is.SameAs(sku));
            Assert.That(data.AutoGeneratedDomainNameLabelScope, Is.EqualTo(scope));
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(data, options));
            if (scopeValue == null)
            {
                Assert.That(!json.RootElement.TryGetProperty("properties", out var properties)
                    || !properties.TryGetProperty("autoGeneratedDomainNameLabelScope", out _), Is.True);
            }
            else
            {
                Assert.That(json.RootElement.GetProperty("properties").GetProperty("autoGeneratedDomainNameLabelScope").GetString(),
                    Is.EqualTo(scopeValue));
            }

            var roundTrip = ModelReaderWriter.Read<ContainerRegistryData>(ModelReaderWriter.Write(data, options), options);
            Assert.That(roundTrip.AutoGeneratedDomainNameLabelScope, Is.EqualTo(scope));
            roundTrip.AutoGeneratedDomainNameLabelScope = AutoGeneratedDomainNameLabelScope.NoReuse;
            using var updatedJson = JsonDocument.Parse(ModelReaderWriter.Write(roundTrip, options));
            Assert.That(updatedJson.RootElement.GetProperty("properties").GetProperty("autoGeneratedDomainNameLabelScope").GetString(),
                Is.EqualTo("NoReuse"));
        }

        [Test]
        public void LegacyWireFieldsAcceptExplicitNull()
        {
            var options = new ModelReaderWriterOptions("W");
            var content = ModelReaderWriter.Read<ContainerRegistryNameAvailabilityContent>(
                BinaryData.FromString("{\"name\":\"registry\",\"type\":\"Microsoft.ContainerRegistry/registries\",\"resourceGroupName\":null,\"autoGeneratedDomainNameLabelScope\":null}"),
                options);
            var data = ModelReaderWriter.Read<ContainerRegistryData>(
                BinaryData.FromString("{\"location\":\"westus\",\"properties\":{\"autoGeneratedDomainNameLabelScope\":null}}"), options);

            Assert.That(content.ResourceGroupName, Is.Null);
            Assert.That(content.AutoGeneratedDomainNameLabelScope, Is.Null);
            Assert.That(data.AutoGeneratedDomainNameLabelScope, Is.Null);
        }

        [Test]
        public void LegacyFactoriesRetainOptionalArguments()
        {
            var content = ArmContainerRegistryModelFactory.ContainerRegistryNameAvailabilityContent(resourceGroupName: "resource-group");
            var result = ArmContainerRegistryModelFactory.ContainerRegistryNameAvailableResult("registry.azurecr.io");
            var data = ArmContainerRegistryModelFactory.ContainerRegistryData(autoGeneratedDomainNameLabelScope: AutoGeneratedDomainNameLabelScope.NoReuse);

            Assert.That(content.ResourceGroupName, Is.EqualTo("resource-group"));
            Assert.That(result.AvailableLoginServerName, Is.EqualTo("registry.azurecr.io"));
            Assert.That(data.AutoGeneratedDomainNameLabelScope, Is.EqualTo(AutoGeneratedDomainNameLabelScope.NoReuse));
        }

        [Test]
        public void RegistryFactoryRetainsCurrentRegionalEndpointFields()
        {
            var data = ArmContainerRegistryModelFactory.ContainerRegistryData(
                autoGeneratedDomainNameLabelScope: AutoGeneratedDomainNameLabelScope.NoReuse,
                regionalEndpoints: ContainerRegistryRegionalEndpointStatus.Enabled,
                regionalEndpointHostNames: new[] { "registry.westus.geo.azurecr.io" },
                endpointProtocol: ContainerRegistryEndpointProtocol.IPv4AndIPv6);

            Assert.That(data.AutoGeneratedDomainNameLabelScope, Is.EqualTo(AutoGeneratedDomainNameLabelScope.NoReuse));
            Assert.That(data.RegionalEndpoints.ToString(), Is.EqualTo("Enabled"));
            Assert.That(data.RegionalEndpointHostNames, Is.EqualTo(new[] { "registry.westus.geo.azurecr.io" }));
            Assert.That(data.EndpointProtocol.ToString(), Is.EqualTo("IPv4AndIPv6"));
        }

        [Test]
        public void LegacyWebhookFactoryRetainsOptionalArguments()
        {
            var empty = ArmContainerRegistryModelFactory.ContainerRegistryWebhookCreateOrUpdateContent();
            var content = ArmContainerRegistryModelFactory.ContainerRegistryWebhookCreateOrUpdateContent(scope: "repository:*");

            Assert.That(empty.Tags, Is.Empty);
            Assert.That(empty.CustomHeaders, Is.Empty);
            Assert.That(empty.Actions, Is.Empty);
            Assert.That(content.Scope, Is.EqualTo("repository:*"));
        }

        [Test]
        public void LegacyWebhookFactoryPreservesArguments()
        {
            var tags = new Dictionary<string, string> { ["environment"] = "test" };
            var uri = new Uri("https://example.com/webhook");
            var headers = new Dictionary<string, string> { ["X-Example"] = "value" };
            var actions = new[] { ContainerRegistryWebhookAction.Push };
            var content = ArmContainerRegistryModelFactory.ContainerRegistryWebhookCreateOrUpdateContent(
                tags, AzureLocation.WestUS, uri, headers, ContainerRegistryWebhookStatus.Enabled, "repository:*", actions);

            Assert.That(content.Tags, Is.EqualTo(tags));
            Assert.That(content.Location, Is.EqualTo(AzureLocation.WestUS));
            Assert.That(content.ServiceUri, Is.EqualTo(uri));
            Assert.That(content.CustomHeaders, Is.EqualTo(headers));
            Assert.That(content.Status, Is.EqualTo(ContainerRegistryWebhookStatus.Enabled));
            Assert.That(content.Scope, Is.EqualTo("repository:*"));
            Assert.That(content.Actions, Is.EqualTo(actions));
        }

        [Test]
        public void LegacyPrivateEndpointConnectionFactoryRetainsPositionalAndNamedOptionalArguments()
        {
            var id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.ContainerRegistry/registries/reg/privateEndpointConnections/pe");
            var privateEndpointId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Network/privateEndpoints/pe");
            var connectionState = ArmContainerRegistryModelFactory.ContainerRegistryPrivateLinkServiceConnectionState(
                ContainerRegistryPrivateLinkServiceConnectionStatus.Approved, "approved");

            var positional = ArmContainerRegistryModelFactory.ContainerRegistryPrivateEndpointConnectionData(
                id, "pe", default, null, privateEndpointId);
            var named = ArmContainerRegistryModelFactory.ContainerRegistryPrivateEndpointConnectionData(
                privateEndpointId: privateEndpointId,
                connectionState: connectionState,
                provisioningState: ContainerRegistryProvisioningState.Succeeded);
            var empty = ArmContainerRegistryModelFactory.ContainerRegistryPrivateEndpointConnectionData();

            Assert.That(positional.Id, Is.EqualTo(id));
            Assert.That(positional.Name, Is.EqualTo("pe"));
            Assert.That(positional.PrivateEndpointId, Is.EqualTo(privateEndpointId));
            Assert.That(positional.ConnectionState, Is.Null);
            Assert.That(positional.ProvisioningState, Is.Null);
            Assert.That(named.PrivateEndpointId, Is.EqualTo(privateEndpointId));
            Assert.That(named.ConnectionState, Is.SameAs(connectionState));
            Assert.That(named.ProvisioningState, Is.EqualTo(ContainerRegistryProvisioningState.Succeeded));
            Assert.That(empty.PrivateEndpointId, Is.Null);
        }

        [Test]
        public void LegacyCredentialSetFactoryRetainsPositionalAndNamedOptionalArguments()
        {
            var id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.ContainerRegistry/registries/reg/credentialSets/cs");
            var identity = new ManagedServiceIdentity(ManagedServiceIdentityType.SystemAssigned);
            var credential = ArmContainerRegistryModelFactory.ContainerRegistryAuthCredential(ContainerRegistryCredentialName.Credential1);
            var createdOn = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

            var positional = ArmContainerRegistryModelFactory.ContainerRegistryCredentialSetData(
                id, "cs", default, null, identity);
            var named = ArmContainerRegistryModelFactory.ContainerRegistryCredentialSetData(
                identity: identity,
                loginServer: "docker.io",
                authCredentials: new[] { credential },
                createdOn: createdOn,
                provisioningState: ContainerRegistryProvisioningState.Succeeded);
            var empty = ArmContainerRegistryModelFactory.ContainerRegistryCredentialSetData();

            Assert.That(positional.Id, Is.EqualTo(id));
            Assert.That(positional.Name, Is.EqualTo("cs"));
            Assert.That(positional.Identity, Is.SameAs(identity));
            Assert.That(positional.LoginServer, Is.Null);
            Assert.That(positional.AuthCredentials, Is.Empty);
            Assert.That(named.Identity, Is.SameAs(identity));
            Assert.That(named.LoginServer, Is.EqualTo("docker.io"));
            Assert.That(named.AuthCredentials, Is.EqualTo(new[] { credential }));
            Assert.That(named.CreatedOn, Is.EqualTo(createdOn));
            Assert.That(named.ProvisioningState, Is.EqualTo(ContainerRegistryProvisioningState.Succeeded));
            Assert.That(empty.Identity, Is.Null);
            Assert.That(empty.AuthCredentials, Is.Empty);
        }

        [Test]
        public void LegacyConnectedRegistryFactoryRetainsPositionalAndNamedOptionalArguments()
        {
            var id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.ContainerRegistry/registries/reg/connectedRegistries/cr");
            var lastActivityOn = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
            var parent = ArmContainerRegistryModelFactory.ConnectedRegistryParent(id: id);

            var positional = ArmContainerRegistryModelFactory.ConnectedRegistryData(
                id,
                "cr",
                default,
                null,
                ContainerRegistryProvisioningState.Succeeded,
                ConnectedRegistryMode.ReadWrite,
                "1.0",
                ConnectedRegistryConnectionState.Online,
                lastActivityOn,
                ConnectedRegistryActivationStatus.Active);
            var named = ArmContainerRegistryModelFactory.ConnectedRegistryData(
                activationStatus: ConnectedRegistryActivationStatus.Inactive,
                parent: parent,
                notificationsList: new[] { "repo:tag" });
            var empty = ArmContainerRegistryModelFactory.ConnectedRegistryData();

            Assert.That(positional.Id, Is.EqualTo(id));
            Assert.That(positional.Name, Is.EqualTo("cr"));
            Assert.That(positional.ProvisioningState, Is.EqualTo(ContainerRegistryProvisioningState.Succeeded));
            Assert.That(positional.Mode, Is.EqualTo(ConnectedRegistryMode.ReadWrite));
            Assert.That(positional.Version, Is.EqualTo("1.0"));
            Assert.That(positional.ConnectionState, Is.EqualTo(ConnectedRegistryConnectionState.Online));
            Assert.That(positional.LastActivityOn, Is.EqualTo(lastActivityOn));
            Assert.That(positional.ActivationStatus, Is.EqualTo(ConnectedRegistryActivationStatus.Active));
            Assert.That(positional.Parent, Is.Null);
            Assert.That(named.Mode, Is.Null);
            Assert.That(named.ActivationStatus, Is.EqualTo(ConnectedRegistryActivationStatus.Inactive));
            Assert.That(named.Parent, Is.SameAs(parent));
            Assert.That(named.NotificationsList, Is.EqualTo(new[] { "repo:tag" }));
            Assert.That(empty.Mode, Is.Null);
            Assert.That(empty.ActivationStatus, Is.Null);
            Assert.That(empty.ClientTokenIds, Is.Empty);
            Assert.That(empty.StatusDetails, Is.Empty);
            Assert.That(empty.NotificationsList, Is.Empty);
        }

        [Test]
        public void ConnectedRegistryModeSerializesAndDeserializesWireField()
        {
            var options = new ModelReaderWriterOptions("W");
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(new ConnectedRegistryData { Mode = ConnectedRegistryMode.ReadOnly }, options));
            Assert.That(json.RootElement.GetProperty("properties").GetProperty("mode").GetString(), Is.EqualTo("ReadOnly"));

            var response = ModelReaderWriter.Read<ConnectedRegistryData>(BinaryData.FromString("{\"properties\":{\"mode\":\"ReadWrite\"}}"), options);
            Assert.That(response.Mode, Is.EqualTo(ConnectedRegistryMode.ReadWrite));

            var unset = new ConnectedRegistryData();
            Assert.That(unset.Mode, Is.Null);
        }

        [Test]
        public void ConnectedRegistryModeHandlesNullAndUnsetRoundTrip()
        {
            var options = new ModelReaderWriterOptions("W");
            var id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.ContainerRegistry/registries/reg/connectedRegistries/cr");
            var parent = ArmContainerRegistryModelFactory.ConnectedRegistryParent(id: id);

            var nullAssigned = new ConnectedRegistryData { Mode = null };
            Assert.That(nullAssigned.Mode, Is.Null);
            using (var nullJson = JsonDocument.Parse(ModelReaderWriter.Write(nullAssigned, options)))
            {
                Assert.That(nullJson.RootElement.TryGetProperty("properties", out _), Is.False);
            }

            var fromFactory = ArmContainerRegistryModelFactory.ConnectedRegistryData(parent: parent);
            BinaryData factoryPayload = ModelReaderWriter.Write(fromFactory, options);
            var factoryRoundTrip = ModelReaderWriter.Read<ConnectedRegistryData>(factoryPayload, options);
            Assert.That(factoryRoundTrip.Mode, Is.Null);
            Assert.That(factoryRoundTrip.Parent, Is.Not.Null);
            Assert.That(factoryRoundTrip.Parent.Id, Is.EqualTo(id));

            var direct = new ConnectedRegistryData { Parent = parent, Mode = null };
            BinaryData directPayload = ModelReaderWriter.Write(direct, options);
            var directRoundTrip = ModelReaderWriter.Read<ConnectedRegistryData>(directPayload, options);
            Assert.That(directRoundTrip.Mode, Is.Null);
            Assert.That(directRoundTrip.Parent.Id, Is.EqualTo(id));

            var explicitNull = ModelReaderWriter.Read<ConnectedRegistryData>(
                BinaryData.FromString("{\"properties\":{\"mode\":null}}"),
                options);
            Assert.That(explicitNull.Mode, Is.Null);
        }

        [Test]
        public void WebhookCreateOrUpdateContentSerializesNullServiceUri()
        {
            var options = new ModelReaderWriterOptions("W");

            var fromFactory = ArmContainerRegistryModelFactory.ContainerRegistryWebhookCreateOrUpdateContent(scope: "repository:*");
            BinaryData factoryPayload = ModelReaderWriter.Write(fromFactory, options);
            using (var factoryJson = JsonDocument.Parse(factoryPayload))
            {
                Assert.That(factoryJson.RootElement.GetProperty("properties").GetProperty("serviceUri").ValueKind, Is.EqualTo(JsonValueKind.Null));
                Assert.That(factoryJson.RootElement.GetProperty("properties").GetProperty("scope").GetString(), Is.EqualTo("repository:*"));
            }

            var fromFactoryWithLocation = ArmContainerRegistryModelFactory.ContainerRegistryWebhookCreateOrUpdateContent(
                location: AzureLocation.WestUS,
                scope: "repository:*");
            var factoryRoundTrip = ModelReaderWriter.Read<ContainerRegistryWebhookCreateOrUpdateContent>(
                ModelReaderWriter.Write(fromFactoryWithLocation, options),
                options);
            Assert.That(factoryRoundTrip.Location, Is.EqualTo(AzureLocation.WestUS));
            Assert.That(factoryRoundTrip.ServiceUri, Is.Null);
            Assert.That(factoryRoundTrip.Scope, Is.EqualTo("repository:*"));

            var direct = new ContainerRegistryWebhookCreateOrUpdateContent(AzureLocation.WestUS)
            {
                Scope = "repository:*"
            };
            BinaryData directPayload = ModelReaderWriter.Write(direct, options);
            var directRoundTrip = ModelReaderWriter.Read<ContainerRegistryWebhookCreateOrUpdateContent>(directPayload, options);
            Assert.That(directRoundTrip.Location, Is.EqualTo(AzureLocation.WestUS));
            Assert.That(directRoundTrip.ServiceUri, Is.Null);
            Assert.That(directRoundTrip.Scope, Is.EqualTo("repository:*"));

            var withUri = new ContainerRegistryWebhookCreateOrUpdateContent(AzureLocation.WestUS)
            {
                ServiceUri = new Uri("https://example.com/webhook"),
                Scope = "repository:*"
            };
            BinaryData withUriPayload = ModelReaderWriter.Write(withUri, options);
            using (var withUriJson = JsonDocument.Parse(withUriPayload))
            {
                Assert.That(withUriJson.RootElement.GetProperty("properties").GetProperty("serviceUri").GetString(), Is.EqualTo("https://example.com/webhook"));
            }
            var withUriRoundTrip = ModelReaderWriter.Read<ContainerRegistryWebhookCreateOrUpdateContent>(withUriPayload, options);
            Assert.That(withUriRoundTrip.ServiceUri, Is.EqualTo(new Uri("https://example.com/webhook")));
        }
    }
}
