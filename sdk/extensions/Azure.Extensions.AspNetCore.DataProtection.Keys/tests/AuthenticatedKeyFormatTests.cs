// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Azure.Core.Cryptography;
using Azure.Security.KeyVault.Keys.Cryptography;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NUnit.Framework;

namespace Azure.Extensions.AspNetCore.DataProtection.Keys.Tests
{
    public class AuthenticatedKeyFormatTests
    {
        private const string KeyId = "https://vault.example/keys/wrap/1";
        private static readonly XElement s_plaintext = XElement.Parse("<masterKey><value>c2VjcmV0</value></masterKey>");

        private static readonly AzureKeyVaultKeyProtectionOptions s_authenticated = new AzureKeyVaultKeyProtectionOptions
        {
            UseAuthenticatedEncryption = true,
            KeyWrapAlgorithm = KeyWrapAlgorithm.RsaOaep256.ToString(),
        };

        [Test]
        public void DefaultOptionsWriteOriginalFormat()
        {
            using var key = LocalRsaKey.Generate(KeyId);

            var element = new AzureKeyVaultXmlEncryptor(key, KeyId, new AzureKeyVaultKeyProtectionOptions()).Encrypt(s_plaintext).EncryptedElement;

            Assert.That(element.Attribute("version"), Is.Null);
            Assert.That(element.Element("alg"), Is.Null);
            Assert.That(element.Element("mac"), Is.Null);
            Assert.That(Decrypt(element, key).ToString(), Is.EqualTo(s_plaintext.ToString()));
            Assert.That(key.UnwrapAlgorithms, Is.EqualTo(new[] { "RSA-OAEP" }));
        }

        [TestCase("RSA-OAEP")]
        [TestCase("RSA-OAEP-256")]
        public void AuthenticatedFormatRoundTrips(string algorithm)
        {
            using var key = LocalRsaKey.Generate(KeyId);
            var options = new AzureKeyVaultKeyProtectionOptions { UseAuthenticatedEncryption = true, KeyWrapAlgorithm = algorithm };

            var element = new AzureKeyVaultXmlEncryptor(key, KeyId, options).Encrypt(s_plaintext).EncryptedElement;

            Assert.That((string)element.Attribute("version"), Is.EqualTo("2"));
            Assert.That((string)element.Element("kid"), Is.EqualTo(KeyId));
            Assert.That((string)element.Element("alg"), Is.EqualTo(algorithm));
            Assert.That(Convert.FromBase64String((string)element.Element("iv")), Has.Length.EqualTo(16));
            Assert.That(Convert.FromBase64String((string)element.Element("mac")), Has.Length.EqualTo(32));
            Assert.That(Decrypt(element, key).ToString(), Is.EqualTo(s_plaintext.ToString()));
            Assert.That(key.UnwrapAlgorithms, Is.EqualTo(new[] { algorithm }));
        }

        [Test]
        public void AuthenticatedFormatWrapsA64ByteDataKey()
        {
            using var key = LocalRsaKey.Generate(KeyId);
            var element = new AzureKeyVaultXmlEncryptor(key, KeyId, s_authenticated).Encrypt(s_plaintext).EncryptedElement;

            var dataKey = key.UnwrapKey("RSA-OAEP-256", Convert.FromBase64String((string)element.Element("key")));

            Assert.That(dataKey, Has.Length.EqualTo(64));
        }

        [TestCase("kid")]
        [TestCase("alg")]
        [TestCase("key")]
        [TestCase("iv")]
        [TestCase("value")]
        [TestCase("mac")]
        public void AuthenticatedFormatRejectsMissingElement(string name)
        {
            using var key = LocalRsaKey.Generate(KeyId);
            var element = new AzureKeyVaultXmlEncryptor(key, KeyId, s_authenticated).Encrypt(s_plaintext).EncryptedElement;
            element.Element(name).Remove();

            Assert.That(() => Decrypt(element, key), Throws.InstanceOf<CryptographicException>());
        }

        [Test]
        public void PermissiveKeyRoundTrips()
        {
            var key = new PermissiveKey();
            var element = new AzureKeyVaultXmlEncryptor(key, KeyId, s_authenticated).Encrypt(s_plaintext).EncryptedElement;

            Assert.That(Decrypt(element, key).ToString(), Is.EqualTo(s_plaintext.ToString()));
        }

        // PermissiveKey still unwraps the original data key after each of these changes, so a rejection can only
        // come from the MAC. Each case fails if its field is left out of the MAC input.
        [TestCase("kid", "https://vault.example/keys/other/1")]
        [TestCase("alg", "RSA-OAEP")]
        [TestCase("key", null)]
        [TestCase("iv", null)]
        [TestCase("value", null)]
        [TestCase("mac", null)]
        public void IntegrityCheckRejectsModifiedField(string name, string replacement)
        {
            var key = new PermissiveKey();
            var element = new AzureKeyVaultXmlEncryptor(key, KeyId, s_authenticated).Encrypt(s_plaintext).EncryptedElement;

            if (replacement != null)
            {
                Assert.That((string)element.Element(name), Is.Not.EqualTo(replacement));
                element.Element(name).Value = replacement;
            }
            else
            {
                var bytes = Convert.FromBase64String((string)element.Element(name));
                bytes[bytes.Length - 1] ^= 1;
                element.Element(name).Value = Convert.ToBase64String(bytes);
            }

            Assert.That(() => Decrypt(element, key), Throws.InstanceOf<CryptographicException>().With.Message.Contains("integrity check"));
            Assert.That(key.UnwrapCount, Is.EqualTo(1));
        }

        [Test]
        public void AuthenticatedFormatRejectsUnsupportedWrapAlgorithmWithoutCallingKeyVault()
        {
            using var key = LocalRsaKey.Generate(KeyId);
            var element = new AzureKeyVaultXmlEncryptor(key, KeyId, s_authenticated).Encrypt(s_plaintext).EncryptedElement;
            element.Element("alg").Value = "RSA1_5";

            Assert.That(() => Decrypt(element, key), Throws.InstanceOf<CryptographicException>());
            Assert.That(key.UnwrapAlgorithms, Is.Empty);
        }

        [Test]
        public void AuthenticatedEntryWithoutVersionFailsToDecrypt()
        {
            // Also how a package version before 1.7.0 sees an authenticated entry: it fails rather than
            // returning wrong data.
            using var key = LocalRsaKey.Generate(KeyId);
            var element = new AzureKeyVaultXmlEncryptor(key, KeyId, new AzureKeyVaultKeyProtectionOptions { UseAuthenticatedEncryption = true })
                .Encrypt(s_plaintext).EncryptedElement;
            element.Attribute("version").Remove();

            // The original format reader rejects the 64-byte data key as an invalid AES key size.
            Assert.That(() => Decrypt(element, key), Throws.Exception);
        }

        [Test]
        public void UnknownFormatVersionIsRejected()
        {
            using var key = LocalRsaKey.Generate(KeyId);
            var element = new AzureKeyVaultXmlEncryptor(key, KeyId, s_authenticated).Encrypt(s_plaintext).EncryptedElement;
            element.Attribute("version").Value = "3";

            Assert.That(() => Decrypt(element, key), Throws.InstanceOf<CryptographicException>().With.Message.Contains("'3'"));
            Assert.That(key.UnwrapAlgorithms, Is.Empty);
        }

        [Test]
        public void NonDefaultWrapAlgorithmRequiresAuthenticatedFormat()
        {
            using var key = LocalRsaKey.Generate(KeyId);
            var options = new AzureKeyVaultKeyProtectionOptions { KeyWrapAlgorithm = KeyWrapAlgorithm.RsaOaep256.ToString() };

            Assert.That(() => new AzureKeyVaultXmlEncryptor(key, KeyId, options), Throws.InvalidOperationException);
        }

        [Test]
        public void NullWrapAlgorithmUsesDefault()
        {
            using var key = LocalRsaKey.Generate(KeyId);

            var authenticated = new AzureKeyVaultXmlEncryptor(key, KeyId, new AzureKeyVaultKeyProtectionOptions { UseAuthenticatedEncryption = true, KeyWrapAlgorithm = null })
                .Encrypt(s_plaintext).EncryptedElement;
            var original = new AzureKeyVaultXmlEncryptor(key, KeyId, new AzureKeyVaultKeyProtectionOptions { KeyWrapAlgorithm = null })
                .Encrypt(s_plaintext).EncryptedElement;

            Assert.That((string)authenticated.Element("alg"), Is.EqualTo("RSA-OAEP"));
            Assert.That(original.Attribute("version"), Is.Null);
        }

        [TestCase("", true)]
        [TestCase("  ", true)]
        [TestCase("", false)]
        public void BlankWrapAlgorithmIsRejected(string algorithm, bool authenticated)
        {
            using var key = LocalRsaKey.Generate(KeyId);
            var options = new AzureKeyVaultKeyProtectionOptions { UseAuthenticatedEncryption = authenticated, KeyWrapAlgorithm = algorithm };

            Assert.That(() => new AzureKeyVaultXmlEncryptor(key, KeyId, options),
                Throws.InvalidOperationException.With.Message.Contains("empty value"));
        }

        [Test]
        public void BlankConfigurationOverrideIsRejectedRatherThanIgnored()
        {
            using var key = LocalRsaKey.Generate(KeyId);
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    ["DataProtection:KeyVault:UseAuthenticatedEncryption"] = "true",
                    ["DataProtection:KeyVault:KeyWrapAlgorithm"] = "RSA-OAEP-256",
                })
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    ["DataProtection:KeyVault:KeyWrapAlgorithm"] = "",
                })
                .Build();

            var services = new ServiceCollection();
            services.AddDataProtection().ProtectKeysWithAzureKeyVault(KeyId, (IKeyEncryptionKeyResolver)key);
            services.Configure<AzureKeyVaultKeyProtectionOptions>(options => configuration.GetSection("DataProtection:KeyVault").Bind(options));

            using var provider = services.BuildServiceProvider();
            Assert.That(() => provider.GetRequiredService<IOptions<KeyManagementOptions>>().Value,
                Throws.InvalidOperationException.With.Message.Contains("empty value"));
        }

        [TestCase("rsa-oaep-256", "RSA-OAEP-256")]
        [TestCase("Rsa-Oaep", "RSA-OAEP")]
        [TestCase("a256kw", "A256KW")]
        public void WrapAlgorithmIsMatchedIgnoringCaseAndWrittenCanonically(string configured, string expected)
        {
            var key = new PermissiveKey();
            var options = new AzureKeyVaultKeyProtectionOptions { UseAuthenticatedEncryption = true, KeyWrapAlgorithm = configured };

            var element = new AzureKeyVaultXmlEncryptor(key, KeyId, options).Encrypt(s_plaintext).EncryptedElement;

            Assert.That((string)element.Element("alg"), Is.EqualTo(expected));
            Assert.That(key.WrapAlgorithms, Is.EqualTo(new[] { expected }));
        }

        [Test]
        public void DefaultWrapAlgorithmInOtherCaseIsAllowedInOriginalFormat()
        {
            using var key = LocalRsaKey.Generate(KeyId);
            var options = new AzureKeyVaultKeyProtectionOptions { KeyWrapAlgorithm = "rsa-oaep" };

            var element = new AzureKeyVaultXmlEncryptor(key, KeyId, options).Encrypt(s_plaintext).EncryptedElement;

            Assert.That(element.Attribute("version"), Is.Null);
            Assert.That(Decrypt(element, key).ToString(), Is.EqualTo(s_plaintext.ToString()));
        }

        [Test]
        public void AuthenticatedFormatRequiresKeyId()
        {
            var key = new PermissiveKey(keyId: null);

            Assert.That(() => new AzureKeyVaultXmlEncryptor(key, KeyId, s_authenticated).Encrypt(s_plaintext),
                Throws.InvalidOperationException.With.Message.Contains("KeyId"));
        }

        [Test]
        public void KeyIdIsReadAfterWrapping()
        {
            const string versionedKeyId = "https://vault.example/keys/wrap/2";
            var key = new PermissiveKey(keyId: null, keyIdAfterWrap: versionedKeyId);

            var element = new AzureKeyVaultXmlEncryptor(key, KeyId, s_authenticated).Encrypt(s_plaintext).EncryptedElement;

            Assert.That((string)element.Element("kid"), Is.EqualTo(versionedKeyId));
            Assert.That(Decrypt(element, key).ToString(), Is.EqualTo(s_plaintext.ToString()));
        }

        [Test]
        public void NullWrapResultIsReported()
        {
            var key = new PermissiveKey(returnNullOnWrap: true);

            Assert.That(() => new AzureKeyVaultXmlEncryptor(key, KeyId, s_authenticated).Encrypt(s_plaintext),
                Throws.InvalidOperationException.With.Message.Contains("no wrapped key material"));
        }

        [Test]
        public void UnsupportedWrapAlgorithmIsRejectedBeforeDecodingFields()
        {
            var key = new PermissiveKey();
            var element = new AzureKeyVaultXmlEncryptor(key, KeyId, s_authenticated).Encrypt(s_plaintext).EncryptedElement;
            element.Element("alg").Value = "RSA1_5";
            element.Element("value").Value = "not base64";

            Assert.That(() => Decrypt(element, key), Throws.InstanceOf<CryptographicException>().With.Message.Contains("unsupported key wrap algorithm"));
            Assert.That(key.UnwrapCount, Is.EqualTo(0));
        }

        [Test]
        public void NullUnwrapResultIsReportedAsCryptographicError()
        {
            var element = new AzureKeyVaultXmlEncryptor(new PermissiveKey(), KeyId, s_authenticated).Encrypt(s_plaintext).EncryptedElement;

            Assert.That(() => Decrypt(element, new PermissiveKey(returnNullOnUnwrap: true)),
                Throws.InstanceOf<CryptographicException>().With.Message.Contains("returned no data"));
        }

        [TestCase("RSA1_5")]
        [TestCase("RSA-OAEP-512")]
        [TestCase("RSA-OAEP 256")]
        public void UnsupportedWrapAlgorithmIsRejected(string algorithm)
        {
            using var key = LocalRsaKey.Generate(KeyId);
            var options = new AzureKeyVaultKeyProtectionOptions { UseAuthenticatedEncryption = true, KeyWrapAlgorithm = algorithm };

            Assert.That(() => new AzureKeyVaultXmlEncryptor(key, KeyId, options), Throws.InvalidOperationException);
        }

        [Test]
        public void ConfiguredOptionsApplyWithKeyResolver()
        {
            using var key = LocalRsaKey.Generate(KeyId);
            var services = new ServiceCollection();
            services.AddDataProtection().ProtectKeysWithAzureKeyVault(KeyId, (IKeyEncryptionKeyResolver)key);
            services.Configure<AzureKeyVaultKeyProtectionOptions>(ConfigureAuthenticated);

            AssertWritesAuthenticatedFormat(services, key);
        }

        [Test]
        public void ConfiguredOptionsApplyWithKeyResolverFactory()
        {
            using var key = LocalRsaKey.Generate(KeyId);
            var services = new ServiceCollection();
            services.AddDataProtection().ProtectKeysWithAzureKeyVault(KeyId, _ => (IKeyEncryptionKeyResolver)key);
            services.Configure<AzureKeyVaultKeyProtectionOptions>(ConfigureAuthenticated);

            AssertWritesAuthenticatedFormat(services, key);
        }

        [Test]
        public void ConfiguredOptionsApplyFromConfiguration()
        {
            using var key = LocalRsaKey.Generate(KeyId);
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    ["DataProtection:KeyVault:UseAuthenticatedEncryption"] = "true",
                    ["DataProtection:KeyVault:KeyWrapAlgorithm"] = "RSA-OAEP-256",
                })
                .Build();

            var services = new ServiceCollection();
            services.AddDataProtection().ProtectKeysWithAzureKeyVault(KeyId, (IKeyEncryptionKeyResolver)key);
            services.Configure<AzureKeyVaultKeyProtectionOptions>(options => configuration.GetSection("DataProtection:KeyVault").Bind(options));

            AssertWritesAuthenticatedFormat(services, key);
        }

        private static void ConfigureAuthenticated(AzureKeyVaultKeyProtectionOptions options)
        {
            options.UseAuthenticatedEncryption = true;
            options.KeyWrapAlgorithm = KeyWrapAlgorithm.RsaOaep256.ToString();
        }

        private static void AssertWritesAuthenticatedFormat(IServiceCollection services, LocalRsaKey key)
        {
            using var provider = services.BuildServiceProvider();
            var encryptor = provider.GetRequiredService<IOptions<KeyManagementOptions>>().Value.XmlEncryptor;
            var element = encryptor.Encrypt(s_plaintext).EncryptedElement;

            Assert.That((string)element.Attribute("version"), Is.EqualTo("2"));
            Assert.That((string)element.Element("alg"), Is.EqualTo("RSA-OAEP-256"));
            Assert.That(Decrypt(element, key).ToString(), Is.EqualTo(s_plaintext.ToString()));
        }

        private static XElement Decrypt(XElement element, IKeyEncryptionKeyResolver key)
        {
            var services = new ServiceCollection();
            services.AddSingleton<IKeyEncryptionKeyResolver>(key);
            return new AzureKeyVaultXmlDecryptor(services.BuildServiceProvider()).Decrypt(element);
        }

        /// <summary>
        /// Wraps by appending a byte and unwraps by dropping the last byte, whatever the algorithm or key id.
        /// Changing the key id, the algorithm or the wrapped key's last byte therefore still yields the original
        /// data key.
        /// </summary>
        private sealed class PermissiveKey : IKeyEncryptionKey, IKeyEncryptionKeyResolver
        {
            private readonly bool _returnNullOnUnwrap;
            private readonly string _keyIdAfterWrap;

            private readonly bool _returnNullOnWrap;

            public PermissiveKey(string keyId = AuthenticatedKeyFormatTests.KeyId, bool returnNullOnUnwrap = false, string keyIdAfterWrap = null, bool returnNullOnWrap = false)
            {
                KeyId = keyId;
                _returnNullOnUnwrap = returnNullOnUnwrap;
                _keyIdAfterWrap = keyIdAfterWrap;
                _returnNullOnWrap = returnNullOnWrap;
            }

            // Like a custom key that learns its exact version from the wrap result.
            public string KeyId { get; private set; }

            public int UnwrapCount { get; private set; }

            public List<string> WrapAlgorithms { get; } = new List<string>();

            public byte[] WrapKey(string algorithm, ReadOnlyMemory<byte> key, CancellationToken cancellationToken = default)
            {
                WrapAlgorithms.Add(algorithm);
                if (_keyIdAfterWrap != null)
                {
                    KeyId = _keyIdAfterWrap;
                }
                if (_returnNullOnWrap)
                {
                    return null;
                }
                var wrapped = new byte[key.Length + 1];
                key.CopyTo(wrapped);
                return wrapped;
            }

            public byte[] UnwrapKey(string algorithm, ReadOnlyMemory<byte> encryptedKey, CancellationToken cancellationToken = default)
            {
                UnwrapCount++;
                if (_returnNullOnUnwrap)
                {
                    return null;
                }
                return encryptedKey.Slice(0, encryptedKey.Length - 1).ToArray();
            }

            public Task<byte[]> WrapKeyAsync(string algorithm, ReadOnlyMemory<byte> key, CancellationToken cancellationToken = default)
                => Task.FromResult(WrapKey(algorithm, key, cancellationToken));

            public Task<byte[]> UnwrapKeyAsync(string algorithm, ReadOnlyMemory<byte> encryptedKey, CancellationToken cancellationToken = default)
                => Task.FromResult(UnwrapKey(algorithm, encryptedKey, cancellationToken));

            public IKeyEncryptionKey Resolve(string keyId, CancellationToken cancellationToken = default) => this;

            public Task<IKeyEncryptionKey> ResolveAsync(string keyId, CancellationToken cancellationToken = default)
                => Task.FromResult<IKeyEncryptionKey>(this);
        }
    }
}
