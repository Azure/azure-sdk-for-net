// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using Azure.Core.Cryptography;
using Azure.Security.KeyVault.Keys.Cryptography;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption.ConfigurationModel;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.AspNetCore.DataProtection.XmlEncryption;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace Azure.Extensions.AspNetCore.DataProtection.Keys.Tests
{
    /// <summary>
    /// Documents the Data Protection threat model as it applies to this package: protecting keys at rest
    /// with Key Vault keeps key material confidential from someone who can read the key repository, but
    /// it does not stop someone who can write to it from adding a key the application will trust.
    /// See https://learn.microsoft.com/aspnet/core/security/data-protection/configuration/overview.
    /// </summary>
    public class KeyRepositoryWriteAccessTests
    {
        private const string ApplicationName = "app";
        private const string Purpose = "purpose";
        private const string KeyId = "https://vault.example/keys/wrap/1";

        public enum PlantedKeyFormat
        {
            /// <summary>The master key is stored in the clear; no decryptor runs.</summary>
            Plaintext,
            /// <summary>The entry names <see cref="NullXmlDecryptor"/>, which returns its input.</summary>
            NullDecryptor,
            /// <summary>The entry is produced by this package's encryptor holding only the wrap key's public half.</summary>
            PublicKeyOnly,
            /// <summary>As <see cref="PublicKeyOnly"/>, in the authenticated format with RSA-OAEP-256.</summary>
            PublicKeyOnlyAuthenticated,
        }

        [TestCase(PlantedKeyFormat.Plaintext)]
        [TestCase(PlantedKeyFormat.NullDecryptor)]
        [TestCase(PlantedKeyFormat.PublicKeyOnly)]
        [TestCase(PlantedKeyFormat.PublicKeyOnlyAuthenticated)]
        public void RepositoryWriterCanPlantTrustedKey(PlantedKeyFormat format)
        {
            using var vaultKey = LocalRsaKey.Generate(KeyId);
            using var publicKey = vaultKey.PublicOnly();
            var repository = new InMemoryXmlRepository();

            // The repository writer chooses a master key and writes an entry for it. They never use the
            // wrap key's private half.
            var masterKey = new byte[64];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(masterKey);
            }
            var plantedKeyId = Guid.NewGuid();
            repository.StoreElement(BuildKeyElement(plantedKeyId, masterKey, format, publicKey), "planted");

            using var app = CreateProvider(repository, vaultKey);

            var key = app.GetRequiredService<IKeyManager>().GetAllKeys().Single();
            Assert.That(key.KeyId, Is.EqualTo(plantedKeyId));
            Assert.That(key.IsRevoked, Is.False);
            Assert.That(key.CreateEncryptor(), Is.Not.Null);

            // The application protects new data with the planted key...
            var protector = app.GetRequiredService<IDataProtectionProvider>().CreateProtector(Purpose);
            Assert.That(GetKeyId(protector.Protect(new byte[] { 1 })), Is.EqualTo(plantedKeyId));

            // ...and accepts payloads forged by anyone who knows the master key.
            var attackerRepository = new InMemoryXmlRepository();
            attackerRepository.StoreElement(BuildKeyElement(plantedKeyId, masterKey, PlantedKeyFormat.Plaintext, null), "planted");
            using var attacker = CreateProvider(attackerRepository, vaultKey: null);
            var forged = attacker.GetRequiredService<IDataProtectionProvider>().CreateProtector(Purpose).Protect(Encoding.UTF8.GetBytes("forged"));

            Assert.That(Encoding.UTF8.GetString(protector.Unprotect(forged)), Is.EqualTo("forged"));

            // Key Vault is consulted only when the entry says it should be.
            bool usesKeyVault = format == PlantedKeyFormat.PublicKeyOnly || format == PlantedKeyFormat.PublicKeyOnlyAuthenticated;
            Assert.That(vaultKey.UnwrapAlgorithms, usesKeyVault ? Is.Not.Empty : Is.Empty);
        }

        private static ServiceProvider CreateProvider(IXmlRepository repository, LocalRsaKey vaultKey)
        {
            var services = new ServiceCollection();
            var builder = services.AddDataProtection().SetApplicationName(ApplicationName);
            if (vaultKey != null)
            {
                builder.ProtectKeysWithAzureKeyVault(vaultKey.KeyId, (IKeyEncryptionKeyResolver)vaultKey);
            }

            services.Configure<KeyManagementOptions>(options =>
            {
                options.XmlRepository = repository;
                options.AutoGenerateKeys = false;
            });

            return services.BuildServiceProvider();
        }

        private static XElement BuildKeyElement(Guid id, byte[] masterKey, PlantedKeyFormat format, LocalRsaKey publicKey)
        {
            var descriptor = new AuthenticatedEncryptorDescriptor(new AuthenticatedEncryptorConfiguration(), new Secret(masterKey));
            var serialized = descriptor.ExportToXml();
            var descriptorElement = new XElement(serialized.SerializedDescriptorElement);
            var masterKeyElement = descriptorElement.Element("masterKey");

            switch (format)
            {
                case PlantedKeyFormat.Plaintext:
                    break;
                case PlantedKeyFormat.NullDecryptor:
                    masterKeyElement.ReplaceWith(EncryptedSecret(typeof(NullXmlDecryptor), new XElement("unencryptedKey", new XElement(masterKeyElement))));
                    break;
                case PlantedKeyFormat.PublicKeyOnly:
                case PlantedKeyFormat.PublicKeyOnlyAuthenticated:
                    var options = format == PlantedKeyFormat.PublicKeyOnly
                        ? new AzureKeyVaultKeyProtectionOptions()
                        : new AzureKeyVaultKeyProtectionOptions { UseAuthenticatedEncryption = true, KeyWrapAlgorithm = KeyWrapAlgorithm.RsaOaep256.ToString() };
                    var encrypted = new AzureKeyVaultXmlEncryptor(publicKey, publicKey.KeyId, options).Encrypt(new XElement(masterKeyElement));
                    masterKeyElement.ReplaceWith(EncryptedSecret(encrypted.DecryptorType, encrypted.EncryptedElement));
                    break;
            }

            var now = DateTimeOffset.UtcNow;
            return new XElement("key",
                new XAttribute("id", id),
                new XAttribute("version", 1),
                new XElement("creationDate", now.AddDays(-1)),
                new XElement("activationDate", now.AddDays(-1)),
                new XElement("expirationDate", now.AddDays(90)),
                new XElement("descriptor",
                    new XAttribute("deserializerType", serialized.DeserializerType.AssemblyQualifiedName),
                    descriptorElement));
        }

        private static XElement EncryptedSecret(Type decryptorType, XElement content)
            => new XElement(XNamespace.Get("http://schemas.asp.net/2015/03/dataProtection") + "encryptedSecret", new XAttribute("decryptorType", decryptorType.AssemblyQualifiedName), content);

        // A protected payload starts with a 4-byte magic header followed by the key id.
        private static Guid GetKeyId(byte[] payload) => new Guid(payload.Skip(4).Take(16).ToArray());

        private sealed class InMemoryXmlRepository : IXmlRepository
        {
            private readonly List<XElement> _elements = new List<XElement>();

            public IReadOnlyCollection<XElement> GetAllElements() => _elements.Select(e => new XElement(e)).ToList();

            public void StoreElement(XElement element, string friendlyName) => _elements.Add(new XElement(element));
        }
    }
}
