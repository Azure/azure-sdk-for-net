// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Azure.Core.Cryptography;
using Azure.Security.KeyVault.Keys;
using Azure.Security.KeyVault.Keys.Cryptography;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace Azure.Extensions.AspNetCore.DataProtection.Keys.Tests
{
    /// <summary>
    /// Runs the authenticated key format through the Key Vault SDK's own <see cref="CryptographyClient"/>, using its
    /// local RSA and AES providers, so the 64-byte data key is wrapped and unwrapped by the same code that
    /// <see cref="KeyResolver"/> uses when it performs wrapping locally.
    /// </summary>
    public class CryptographyClientKeyFormatTests
    {
        private const string RsaKeyId = "https://vault.example/keys/rsa/1";
        private const string AesKeyId = "https://vault.example/keys/aes/1";
        private static readonly KeyOperation[] s_wrapOperations = { KeyOperation.WrapKey, KeyOperation.UnwrapKey };
        private static readonly XElement s_plaintext = XElement.Parse("<masterKey><value>c2VjcmV0</value></masterKey>");

        [TestCase("RSA-OAEP")]
        [TestCase("RSA-OAEP-256")]
        public void RoundTripsWithRsaKey(string algorithm)
        {
            // JsonWebKey keeps only the key's parameters, and the Key Vault SDK recreates the RSA provider with
            // RSA.Create(RSAParameters) where it exists. On .NET Framework before 4.7.2 it doesn't, and the fallback
            // provider cannot use OAEP with SHA-256.
            if (algorithm == "RSA-OAEP-256")
            {
                Assume.That(SupportsRsaCreateWithParameters(), "This runtime's RSA provider used by JsonWebKey does not support OAEP with SHA-256.");
            }

            using var rsa = CreateRsa();
            var key = new JsonWebKey(rsa, includePrivateParameters: true, s_wrapOperations) { Id = RsaKeyId };

            AssertRoundTrips(new CryptographyClient(key), algorithm);
        }

        [TestCase("A128KW", 128)]
        [TestCase("A192KW", 192)]
        [TestCase("A256KW", 256)]
        public void RoundTripsWithAesKey(string algorithm, int keySize)
        {
            using var aes = Aes.Create();
            aes.KeySize = keySize;
            var key = new JsonWebKey(aes, s_wrapOperations) { Id = AesKeyId };

            AssertRoundTrips(new CryptographyClient(key), algorithm);
        }

        [Test]
        public void AesKeySmallerThanAlgorithmIsRejectedWhenWrapping()
        {
            using var aes = Aes.Create();
            aes.KeySize = 128;
            var client = new CryptographyClient(new JsonWebKey(aes, s_wrapOperations) { Id = AesKeyId });
            var options = new AzureKeyVaultKeyProtectionOptions { UseAuthenticatedEncryption = true, KeyWrapAlgorithm = "A256KW" };

            // Creating the encryptor succeeds; the mismatch surfaces only when a key is wrapped.
            var encryptor = new AzureKeyVaultXmlEncryptor(new SingleKeyResolver(client), AesKeyId, options);

            Assert.That(() => encryptor.Encrypt(s_plaintext),
                Throws.ArgumentException.With.Message.Contains("is greater than the underlying key size"));
        }

        private static void AssertRoundTrips(CryptographyClient client, string algorithm)
        {
            var resolver = new SingleKeyResolver(client);
            var options = new AzureKeyVaultKeyProtectionOptions { UseAuthenticatedEncryption = true, KeyWrapAlgorithm = algorithm };

            var element = new AzureKeyVaultXmlEncryptor(resolver, client.KeyId, options).Encrypt(s_plaintext).EncryptedElement;

            Assert.That((string)element.Attribute("version"), Is.EqualTo("2"));
            Assert.That((string)element.Element("alg"), Is.EqualTo(algorithm));
            Assert.That((string)element.Element("kid"), Is.EqualTo(client.KeyId));

            var dataKey = client.UnwrapKey(new KeyWrapAlgorithm(algorithm), Convert.FromBase64String((string)element.Element("key"))).Key;
            Assert.That(dataKey, Has.Length.EqualTo(64));

            var services = new ServiceCollection();
            services.AddSingleton<IKeyEncryptionKeyResolver>(resolver);
            var decrypted = new AzureKeyVaultXmlDecryptor(services.BuildServiceProvider()).Decrypt(element);

            Assert.That(decrypted.ToString(), Is.EqualTo(s_plaintext.ToString()));
        }

        private static bool SupportsRsaCreateWithParameters()
            => typeof(RSA).GetMethod(nameof(RSA.Create), new[] { typeof(RSAParameters) }) != null;

        // On .NET Framework, RSA.Create() returns RSACryptoServiceProvider, which supports OAEP only with SHA-1.
        private static RSA CreateRsa()
        {
#if NETFRAMEWORK
            var rsa = new RSACng();
#else
            var rsa = RSA.Create();
#endif
            rsa.KeySize = 2048;
            return rsa;
        }

        private sealed class SingleKeyResolver : IKeyEncryptionKeyResolver
        {
            private readonly CryptographyClient _client;

            public SingleKeyResolver(CryptographyClient client) => _client = client;

            public IKeyEncryptionKey Resolve(string keyId, CancellationToken cancellationToken = default)
                => keyId == _client.KeyId ? _client : throw new InvalidOperationException($"Unknown key '{keyId}'.");

            public Task<IKeyEncryptionKey> ResolveAsync(string keyId, CancellationToken cancellationToken = default)
                => Task.FromResult(Resolve(keyId, cancellationToken));
        }
    }
}
