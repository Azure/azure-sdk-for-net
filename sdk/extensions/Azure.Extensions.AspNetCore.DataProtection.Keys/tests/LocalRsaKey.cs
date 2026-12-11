// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core.Cryptography;

namespace Azure.Extensions.AspNetCore.DataProtection.Keys.Tests
{
    /// <summary>
    /// An in-process RSA key encryption key that stands in for a Key Vault key in tests.
    /// Created from public parameters only, it can wrap but not unwrap, like a client that
    /// holds only a Key Vault key's public half.
    /// </summary>
    internal sealed class LocalRsaKey : IKeyEncryptionKey, IKeyEncryptionKeyResolver, IDisposable
    {
        private readonly RSA _rsa;
        private readonly bool _hasPrivateKey;

        public LocalRsaKey(string keyId, RSAParameters parameters)
        {
            KeyId = keyId;
            _rsa = CreateRsa();
            _rsa.ImportParameters(parameters);
            _hasPrivateKey = parameters.D != null;
        }

        public static LocalRsaKey Generate(string keyId)
        {
            using var rsa = CreateRsa();
            rsa.KeySize = 2048;
            return new LocalRsaKey(keyId, rsa.ExportParameters(includePrivateParameters: true));
        }

        // On .NET Framework, RSA.Create() returns RSACryptoServiceProvider, which supports OAEP only with SHA-1.
        private static RSA CreateRsa()
        {
#if NETFRAMEWORK
            return new RSACng();
#else
            return RSA.Create();
#endif
        }

        public LocalRsaKey PublicOnly() => new LocalRsaKey(KeyId, _rsa.ExportParameters(includePrivateParameters: false));

        public string KeyId { get; }

        public List<string> UnwrapAlgorithms { get; } = new List<string>();

        public byte[] WrapKey(string algorithm, ReadOnlyMemory<byte> key, CancellationToken cancellationToken = default)
            => _rsa.Encrypt(key.ToArray(), GetPadding(algorithm));

        public byte[] UnwrapKey(string algorithm, ReadOnlyMemory<byte> encryptedKey, CancellationToken cancellationToken = default)
        {
            if (!_hasPrivateKey)
            {
                throw new InvalidOperationException("This key holds only public parameters.");
            }

            UnwrapAlgorithms.Add(algorithm);
            return _rsa.Decrypt(encryptedKey.ToArray(), GetPadding(algorithm));
        }

        public Task<byte[]> WrapKeyAsync(string algorithm, ReadOnlyMemory<byte> key, CancellationToken cancellationToken = default)
            => Task.FromResult(WrapKey(algorithm, key, cancellationToken));

        public Task<byte[]> UnwrapKeyAsync(string algorithm, ReadOnlyMemory<byte> encryptedKey, CancellationToken cancellationToken = default)
            => Task.FromResult(UnwrapKey(algorithm, encryptedKey, cancellationToken));

        public void Dispose() => _rsa.Dispose();

        public IKeyEncryptionKey Resolve(string keyId, CancellationToken cancellationToken = default)
            => keyId == KeyId ? this : throw new InvalidOperationException($"Unknown key '{keyId}'.");

        public Task<IKeyEncryptionKey> ResolveAsync(string keyId, CancellationToken cancellationToken = default)
            => Task.FromResult(Resolve(keyId, cancellationToken));

        private static RSAEncryptionPadding GetPadding(string algorithm) => algorithm switch
        {
            "RSA-OAEP" => RSAEncryptionPadding.OaepSHA1,
            "RSA-OAEP-256" => RSAEncryptionPadding.OaepSHA256,
            _ => throw new NotSupportedException($"Unsupported algorithm '{algorithm}'."),
        };
    }
}
