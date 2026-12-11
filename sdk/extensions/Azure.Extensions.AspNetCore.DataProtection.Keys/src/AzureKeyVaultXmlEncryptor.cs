// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Security.Cryptography;
using System.Xml.Linq;
using Azure.Core.Cryptography;
using Azure.Security.KeyVault.Keys.Cryptography;
using Microsoft.AspNetCore.DataProtection.XmlEncryption;

namespace Azure.Extensions.AspNetCore.DataProtection.Keys
{
    internal class AzureKeyVaultXmlEncryptor : IXmlEncryptor
    {
        internal static readonly string DefaultKeyEncryption = KeyWrapAlgorithm.RsaOaep.ToString();
        internal static readonly Func<SymmetricAlgorithm> DefaultSymmetricAlgorithmFactory = Aes.Create;

        private readonly RandomNumberGenerator _randomNumberGenerator;
        private readonly IKeyEncryptionKeyResolver _client;
        private readonly string _keyId;
        private readonly bool _useAuthenticatedEncryption;
        private readonly string _keyWrapAlgorithm;

        public AzureKeyVaultXmlEncryptor(IKeyEncryptionKeyResolver client, string keyId)
            : this(client, keyId, options: null)
        {
        }

        public AzureKeyVaultXmlEncryptor(IKeyEncryptionKeyResolver client, string keyId, AzureKeyVaultKeyProtectionOptions options)
            : this(client, keyId, options, RandomNumberGenerator.Create())
        {
        }

        internal AzureKeyVaultXmlEncryptor(IKeyEncryptionKeyResolver client, string keyId,
            RandomNumberGenerator randomNumberGenerator)
            : this(client, keyId, null, randomNumberGenerator)
        {
        }

        internal AzureKeyVaultXmlEncryptor(IKeyEncryptionKeyResolver client, string keyId,
            AzureKeyVaultKeyProtectionOptions options, RandomNumberGenerator randomNumberGenerator)
        {
            _client = client;
            _keyId = keyId;
            _randomNumberGenerator = randomNumberGenerator;
            _useAuthenticatedEncryption = options?.UseAuthenticatedEncryption ?? false;
            var configuredAlgorithm = options?.KeyWrapAlgorithm;
            if (configuredAlgorithm == null)
            {
                _keyWrapAlgorithm = DefaultKeyEncryption;
            }
            else if (string.IsNullOrWhiteSpace(configuredAlgorithm))
            {
                // A blank value usually comes from an empty configuration override. Treating it as the default
                // could silently replace an algorithm set elsewhere, so it is rejected.
                throw new InvalidOperationException(
                    $"{nameof(AzureKeyVaultKeyProtectionOptions)}.{nameof(AzureKeyVaultKeyProtectionOptions.KeyWrapAlgorithm)} is set to an empty value. Remove the setting to use the default ({DefaultKeyEncryption}), or set one of {AuthenticatedKeyFormat.SupportedWrapAlgorithmList}.");
            }
            else if (!AuthenticatedKeyFormat.TryGetCanonicalWrapAlgorithm(configuredAlgorithm, out _keyWrapAlgorithm))
            {
                throw new InvalidOperationException(
                    $"Key wrap algorithm '{configuredAlgorithm}' is not supported. Supported values are {AuthenticatedKeyFormat.SupportedWrapAlgorithmList}.");
            }

            if (!_useAuthenticatedEncryption && _keyWrapAlgorithm != DefaultKeyEncryption)
            {
                throw new InvalidOperationException(
                    $"Key wrap algorithm '{_keyWrapAlgorithm}' requires {nameof(AzureKeyVaultKeyProtectionOptions)}.{nameof(AzureKeyVaultKeyProtectionOptions.UseAuthenticatedEncryption)} to be enabled.");
            }
        }

        public EncryptedXmlInfo Encrypt(XElement plaintextElement)
        {
            byte[] value;
            using (var memoryStream = new MemoryStream())
            {
                plaintextElement.Save(memoryStream, SaveOptions.DisableFormatting);
                value = memoryStream.ToArray();
            }

            if (_useAuthenticatedEncryption)
            {
                var element = AuthenticatedKeyFormat.Encrypt(value, _client.Resolve(_keyId), _keyWrapAlgorithm, _randomNumberGenerator);
                return new EncryptedXmlInfo(element, typeof(AzureKeyVaultXmlDecryptor));
            }

            using (var symmetricAlgorithm = DefaultSymmetricAlgorithmFactory())
            {
                var symmetricBlockSize = symmetricAlgorithm.BlockSize / 8;
                var symmetricKey = new byte[symmetricBlockSize];
                var symmetricIV = new byte[symmetricBlockSize];
                _randomNumberGenerator.GetBytes(symmetricKey);
                _randomNumberGenerator.GetBytes(symmetricIV);

                byte[] encryptedValue;
                using (var encryptor = symmetricAlgorithm.CreateEncryptor(symmetricKey, symmetricIV))
                {
                    encryptedValue = encryptor.TransformFinalBlock(value, 0, value.Length);
                }

                var key = _client.Resolve(_keyId);
                var wrappedKey = key.WrapKey(DefaultKeyEncryption, symmetricKey);

                var element = new XElement("encryptedKey",
                    new XComment(" This key is encrypted with Azure Key Vault. "),
                    new XElement("kid", key.KeyId),
                    new XElement("key", Convert.ToBase64String(wrappedKey)),
                    new XElement("iv", Convert.ToBase64String(symmetricIV)),
                    new XElement("value", Convert.ToBase64String(encryptedValue)));

                return new EncryptedXmlInfo(element, typeof(AzureKeyVaultXmlDecryptor));
            }
        }
    }
}
