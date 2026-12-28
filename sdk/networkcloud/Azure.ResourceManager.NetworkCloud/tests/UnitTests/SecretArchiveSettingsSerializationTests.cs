// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.ResourceManager.NetworkCloud.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.NetworkCloud.Tests
{
    public class SecretArchiveSettingsSerializationTests
    {
        private static readonly ModelReaderWriterOptions WireOptions = new ModelReaderWriterOptions("W");
        private static readonly ModelReaderWriterOptions JsonOptions = new ModelReaderWriterOptions("J");

        [Test]
        public void DefaultAzureKeyVaultSettingsOmitProviderConfigurationOnWire()
        {
            var settings = new SecretArchiveSettings
            {
                AssociatedIdentity = new ManagedServiceIdentitySelector
                {
                    IdentityType = ManagedServiceIdentitySelectorType.SystemAssignedIdentity
                },
                VaultUri = new Uri("https://example-vault.vault.azure.net/"),
                EncryptionPublicKey = "test-public-key"
            };

            BinaryData serialized = ModelReaderWriter.Write(settings, WireOptions, AzureResourceManagerNetworkCloudContext.Default);
            using JsonDocument document = JsonDocument.Parse(serialized);
            JsonElement root = document.RootElement;

            Assert.That(root.TryGetProperty("providerConfiguration", out _), Is.False);
            Assert.That(root.GetProperty("vaultUri").GetString(), Is.EqualTo("https://example-vault.vault.azure.net/"));
            Assert.That(root.GetProperty("encryptionPublicKey").GetString(), Is.EqualTo("test-public-key"));
            Assert.That(root.GetProperty("associatedIdentity").GetProperty("identityType").GetString(), Is.EqualTo("SystemAssignedIdentity"));

            SecretArchiveSettings roundTripped = ModelReaderWriter.Read<SecretArchiveSettings>(serialized, WireOptions, AzureResourceManagerNetworkCloudContext.Default);
            Assert.That(roundTripped.ProviderConfiguration, Is.Null);
            Assert.That(roundTripped.VaultUri, Is.EqualTo(settings.VaultUri));
            Assert.That(roundTripped.EncryptionPublicKey, Is.EqualTo("test-public-key"));
            Assert.That(roundTripped.AssociatedIdentity.IdentityType, Is.EqualTo(ManagedServiceIdentitySelectorType.SystemAssignedIdentity));
        }

        [Test]
        public void NullProviderConfigurationDeserializesAsAzureKeyVaultDefault()
        {
            BinaryData payload = BinaryData.FromString("{\"vaultUri\":\"https://example-vault.vault.azure.net/\",\"providerConfiguration\":null}");

            SecretArchiveSettings settings = ModelReaderWriter.Read<SecretArchiveSettings>(payload, WireOptions, AzureResourceManagerNetworkCloudContext.Default);

            Assert.That(settings.ProviderConfiguration, Is.Null);
            Assert.That(settings.VaultUri, Is.EqualTo(new Uri("https://example-vault.vault.azure.net/")));
        }

        [Test]
        public void CyberArkProviderSerializesWireDiscriminatorAndRoundTrips()
        {
            var provider = new CyberArkSecretArchiveProviderConfiguration("cyberark-app-id", "cluster-safe")
            {
                FolderName = "edge-folder",
                ObjectNameTemplate = "{namespace}-{name}"
            };
            var settings = new SecretArchiveSettings
            {
                VaultUri = new Uri("https://cyberark.example.com/"),
                EncryptionPublicKey = "test-cyberark-key",
                ProviderConfiguration = provider
            };

            BinaryData serialized = ModelReaderWriter.Write(settings, WireOptions, AzureResourceManagerNetworkCloudContext.Default);
            using JsonDocument document = JsonDocument.Parse(serialized);
            JsonElement providerJson = document.RootElement.GetProperty("providerConfiguration");

            Assert.That(providerJson.GetProperty("provider").GetString(), Is.EqualTo("CyberArk"));
            Assert.That(providerJson.GetProperty("applicationId").GetString(), Is.EqualTo("cyberark-app-id"));
            Assert.That(providerJson.GetProperty("safeName").GetString(), Is.EqualTo("cluster-safe"));
            Assert.That(providerJson.GetProperty("folderName").GetString(), Is.EqualTo("edge-folder"));
            Assert.That(providerJson.GetProperty("objectNameTemplate").GetString(), Is.EqualTo("{namespace}-{name}"));

            SecretArchiveSettings roundTripped = ModelReaderWriter.Read<SecretArchiveSettings>(serialized, WireOptions, AzureResourceManagerNetworkCloudContext.Default);
            Assert.That(roundTripped.ProviderConfiguration, Is.InstanceOf<CyberArkSecretArchiveProviderConfiguration>());
            var roundTrippedProvider = (CyberArkSecretArchiveProviderConfiguration)roundTripped.ProviderConfiguration;
            Assert.That(roundTrippedProvider.ApplicationId, Is.EqualTo("cyberark-app-id"));
            Assert.That(roundTrippedProvider.SafeName, Is.EqualTo("cluster-safe"));
            Assert.That(roundTrippedProvider.FolderName, Is.EqualTo("edge-folder"));
            Assert.That(roundTrippedProvider.ObjectNameTemplate, Is.EqualTo("{namespace}-{name}"));
        }

        [Test]
        public void CyberArkProviderOmitsUnsetOptionalFieldsOnWire()
        {
            var settings = new SecretArchiveSettings
            {
                ProviderConfiguration = new CyberArkSecretArchiveProviderConfiguration("cyberark-app-id", "cluster-safe")
            };

            BinaryData serialized = ModelReaderWriter.Write(settings, WireOptions, AzureResourceManagerNetworkCloudContext.Default);
            using JsonDocument document = JsonDocument.Parse(serialized);
            JsonElement providerJson = document.RootElement.GetProperty("providerConfiguration");

            Assert.That(providerJson.GetProperty("provider").GetString(), Is.EqualTo("CyberArk"));
            Assert.That(providerJson.GetProperty("applicationId").GetString(), Is.EqualTo("cyberark-app-id"));
            Assert.That(providerJson.GetProperty("safeName").GetString(), Is.EqualTo("cluster-safe"));
            Assert.That(providerJson.TryGetProperty("folderName", out _), Is.False);
            Assert.That(providerJson.TryGetProperty("objectNameTemplate", out _), Is.False);
        }

        [Test]
        public void HashiCorpVaultProviderSerializesWireDiscriminatorAndRoundTrips()
        {
            var provider = new HashiCorpVaultSecretArchiveProviderConfiguration(VaultAuthenticationMethod.AppRole)
            {
                MountPath = "kv-secret",
                KeyValueVersion = KeyValueVersion.V2,
                Namespace = "edge-ns",
                PathTemplate = "edge-credentials/{namespace}/{name}",
                ApplicationRoleId = "role-1234",
                AuthenticationMountPath = "approle"
            };
            var settings = new SecretArchiveSettings
            {
                VaultUri = new Uri("https://vault.example.com/"),
                ProviderConfiguration = provider
            };

            BinaryData serialized = ModelReaderWriter.Write(settings, WireOptions, AzureResourceManagerNetworkCloudContext.Default);
            using JsonDocument document = JsonDocument.Parse(serialized);
            JsonElement providerJson = document.RootElement.GetProperty("providerConfiguration");

            Assert.That(providerJson.GetProperty("provider").GetString(), Is.EqualTo("HashiCorpVault"));
            Assert.That(providerJson.GetProperty("authenticationMethod").GetString(), Is.EqualTo("AppRole"));
            Assert.That(providerJson.GetProperty("mountPath").GetString(), Is.EqualTo("kv-secret"));
            Assert.That(providerJson.GetProperty("keyValueVersion").GetString(), Is.EqualTo("V2"));
            Assert.That(providerJson.GetProperty("namespace").GetString(), Is.EqualTo("edge-ns"));
            Assert.That(providerJson.GetProperty("pathTemplate").GetString(), Is.EqualTo("edge-credentials/{namespace}/{name}"));
            Assert.That(providerJson.GetProperty("applicationRoleId").GetString(), Is.EqualTo("role-1234"));
            Assert.That(providerJson.GetProperty("authenticationMountPath").GetString(), Is.EqualTo("approle"));

            SecretArchiveSettings roundTripped = ModelReaderWriter.Read<SecretArchiveSettings>(serialized, WireOptions, AzureResourceManagerNetworkCloudContext.Default);
            Assert.That(roundTripped.ProviderConfiguration, Is.InstanceOf<HashiCorpVaultSecretArchiveProviderConfiguration>());
            var roundTrippedProvider = (HashiCorpVaultSecretArchiveProviderConfiguration)roundTripped.ProviderConfiguration;
            Assert.That(roundTrippedProvider.AuthenticationMethod, Is.EqualTo(VaultAuthenticationMethod.AppRole));
            Assert.That(roundTrippedProvider.MountPath, Is.EqualTo("kv-secret"));
            Assert.That(roundTrippedProvider.KeyValueVersion, Is.EqualTo(KeyValueVersion.V2));
            Assert.That(roundTrippedProvider.Namespace, Is.EqualTo("edge-ns"));
            Assert.That(roundTrippedProvider.PathTemplate, Is.EqualTo("edge-credentials/{namespace}/{name}"));
            Assert.That(roundTrippedProvider.ApplicationRoleId, Is.EqualTo("role-1234"));
            Assert.That(roundTrippedProvider.AuthenticationMountPath, Is.EqualTo("approle"));
        }

        [Test]
        public void HashiCorpVaultProviderOmitsUnsetOptionalFieldsOnWire()
        {
            var settings = new SecretArchiveSettings
            {
                ProviderConfiguration = new HashiCorpVaultSecretArchiveProviderConfiguration(VaultAuthenticationMethod.ClientCertificate)
            };

            BinaryData serialized = ModelReaderWriter.Write(settings, WireOptions, AzureResourceManagerNetworkCloudContext.Default);
            using JsonDocument document = JsonDocument.Parse(serialized);
            JsonElement providerJson = document.RootElement.GetProperty("providerConfiguration");

            Assert.That(providerJson.GetProperty("provider").GetString(), Is.EqualTo("HashiCorpVault"));
            Assert.That(providerJson.GetProperty("authenticationMethod").GetString(), Is.EqualTo("ClientCertificate"));
            Assert.That(providerJson.TryGetProperty("mountPath", out _), Is.False);
            Assert.That(providerJson.TryGetProperty("keyValueVersion", out _), Is.False);
            Assert.That(providerJson.TryGetProperty("namespace", out _), Is.False);
            Assert.That(providerJson.TryGetProperty("pathTemplate", out _), Is.False);
            Assert.That(providerJson.TryGetProperty("applicationRoleId", out _), Is.False);
            Assert.That(providerJson.TryGetProperty("authenticationMountPath", out _), Is.False);
        }

        [Test]
        public void OpenBaoProviderSerializesWireDiscriminatorAndRoundTrips()
        {
            var provider = new OpenBaoSecretArchiveProviderConfiguration(VaultAuthenticationMethod.AppRole)
            {
                MountPath = "openbao-kv",
                KeyValueVersion = KeyValueVersion.V1,
                Namespace = "bao-ns",
                PathTemplate = "bao/{namespace}/{name}",
                ApplicationRoleId = "bao-role-5678",
                AuthenticationMountPath = "bao-approle"
            };
            var settings = new SecretArchiveSettings
            {
                VaultUri = new Uri("https://openbao.example.com/"),
                ProviderConfiguration = provider
            };

            BinaryData serialized = ModelReaderWriter.Write(settings, WireOptions, AzureResourceManagerNetworkCloudContext.Default);
            using JsonDocument document = JsonDocument.Parse(serialized);
            JsonElement providerJson = document.RootElement.GetProperty("providerConfiguration");

            Assert.That(providerJson.GetProperty("provider").GetString(), Is.EqualTo("OpenBao"));
            Assert.That(providerJson.GetProperty("authenticationMethod").GetString(), Is.EqualTo("AppRole"));
            Assert.That(providerJson.GetProperty("mountPath").GetString(), Is.EqualTo("openbao-kv"));
            Assert.That(providerJson.GetProperty("keyValueVersion").GetString(), Is.EqualTo("V1"));
            Assert.That(providerJson.GetProperty("namespace").GetString(), Is.EqualTo("bao-ns"));
            Assert.That(providerJson.GetProperty("pathTemplate").GetString(), Is.EqualTo("bao/{namespace}/{name}"));
            Assert.That(providerJson.GetProperty("applicationRoleId").GetString(), Is.EqualTo("bao-role-5678"));
            Assert.That(providerJson.GetProperty("authenticationMountPath").GetString(), Is.EqualTo("bao-approle"));

            SecretArchiveSettings roundTripped = ModelReaderWriter.Read<SecretArchiveSettings>(serialized, WireOptions, AzureResourceManagerNetworkCloudContext.Default);
            Assert.That(roundTripped.ProviderConfiguration, Is.InstanceOf<OpenBaoSecretArchiveProviderConfiguration>());
            var roundTrippedProvider = (OpenBaoSecretArchiveProviderConfiguration)roundTripped.ProviderConfiguration;
            Assert.That(roundTrippedProvider.AuthenticationMethod, Is.EqualTo(VaultAuthenticationMethod.AppRole));
            Assert.That(roundTrippedProvider.MountPath, Is.EqualTo("openbao-kv"));
            Assert.That(roundTrippedProvider.KeyValueVersion, Is.EqualTo(KeyValueVersion.V1));
            Assert.That(roundTrippedProvider.Namespace, Is.EqualTo("bao-ns"));
            Assert.That(roundTrippedProvider.PathTemplate, Is.EqualTo("bao/{namespace}/{name}"));
            Assert.That(roundTrippedProvider.ApplicationRoleId, Is.EqualTo("bao-role-5678"));
            Assert.That(roundTrippedProvider.AuthenticationMountPath, Is.EqualTo("bao-approle"));
        }

        [Test]
        public void OpenBaoProviderOmitsUnsetOptionalFieldsOnWire()
        {
            var settings = new SecretArchiveSettings
            {
                ProviderConfiguration = new OpenBaoSecretArchiveProviderConfiguration(VaultAuthenticationMethod.ClientCertificate)
            };

            BinaryData serialized = ModelReaderWriter.Write(settings, WireOptions, AzureResourceManagerNetworkCloudContext.Default);
            using JsonDocument document = JsonDocument.Parse(serialized);
            JsonElement providerJson = document.RootElement.GetProperty("providerConfiguration");

            Assert.That(providerJson.GetProperty("provider").GetString(), Is.EqualTo("OpenBao"));
            Assert.That(providerJson.GetProperty("authenticationMethod").GetString(), Is.EqualTo("ClientCertificate"));
            Assert.That(providerJson.TryGetProperty("mountPath", out _), Is.False);
            Assert.That(providerJson.TryGetProperty("keyValueVersion", out _), Is.False);
            Assert.That(providerJson.TryGetProperty("namespace", out _), Is.False);
            Assert.That(providerJson.TryGetProperty("pathTemplate", out _), Is.False);
            Assert.That(providerJson.TryGetProperty("applicationRoleId", out _), Is.False);
            Assert.That(providerJson.TryGetProperty("authenticationMountPath", out _), Is.False);
        }

        [Test]
        public void UnknownProviderDiscriminatorRoundTripsViaUnknownSubtype()
        {
            BinaryData payload = BinaryData.FromString("{\"vaultUri\":\"https://future.example.com/\",\"providerConfiguration\":{\"provider\":\"FutureVault\",\"customOption\":\"enabled\"}}");

            SecretArchiveSettings settings = ModelReaderWriter.Read<SecretArchiveSettings>(payload, JsonOptions, AzureResourceManagerNetworkCloudContext.Default);

            Assert.That(settings.ProviderConfiguration, Is.Not.Null);
            Assert.That(settings.ProviderConfiguration, Is.Not.InstanceOf<CyberArkSecretArchiveProviderConfiguration>());
            Assert.That(settings.ProviderConfiguration, Is.Not.InstanceOf<HashiCorpVaultSecretArchiveProviderConfiguration>());
            Assert.That(settings.ProviderConfiguration, Is.Not.InstanceOf<OpenBaoSecretArchiveProviderConfiguration>());

            BinaryData roundTrippedJson = ModelReaderWriter.Write(settings, JsonOptions, AzureResourceManagerNetworkCloudContext.Default);
            using JsonDocument document = JsonDocument.Parse(roundTrippedJson);
            JsonElement providerJson = document.RootElement.GetProperty("providerConfiguration");

            Assert.That(providerJson.GetProperty("provider").GetString(), Is.EqualTo("FutureVault"));
            Assert.That(providerJson.GetProperty("customOption").GetString(), Is.EqualTo("enabled"));
        }
    }
}
