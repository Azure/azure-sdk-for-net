// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using Azure.Core.Cryptography;
using Azure.Security.KeyVault.Keys.Cryptography;

namespace Azure.Extensions.AspNetCore.DataProtection.Keys
{
    /// <summary>
    /// Version 2 of the <c>encryptedKey</c> format: encrypt-then-MAC with AES-256-CBC and HMAC-SHA256.
    /// </summary>
    /// <remarks>
    /// A 64-byte random data key is wrapped with the Key Vault key. Its first 32 bytes are the AES-256 key and
    /// its last 32 bytes the HMAC-SHA256 key. The MAC covers the other fields of the <c>encryptedKey</c> element
    /// (wrap algorithm, key id, wrapped key, IV and ciphertext), length-prefixed, so none of them can be changed
    /// without detection. It does not cover the enclosing Data Protection key element, such as its id or dates.
    /// This algorithm is available on every target
    /// framework, so an entry written by one application can be read by any other sharing the repository.
    /// </remarks>
    internal static class AuthenticatedKeyFormat
    {
        public const string Version = "2";

        private const int EncryptionKeySize = 32;
        private const int MacKeySize = 32;
        private const int DataKeySize = EncryptionKeySize + MacKeySize;
        private const int IVSize = 16;
        private const int MacSize = 32;

        private static readonly byte[] s_macLabel = Encoding.UTF8.GetBytes("Azure.Extensions.AspNetCore.DataProtection.Keys/encryptedKey/v2");

        private static readonly string[] s_supportedWrapAlgorithms =
        {
            KeyWrapAlgorithm.RsaOaep.ToString(),
            KeyWrapAlgorithm.RsaOaep256.ToString(),
            KeyWrapAlgorithm.A128KW.ToString(),
            KeyWrapAlgorithm.A192KW.ToString(),
            KeyWrapAlgorithm.A256KW.ToString(),
        };

        public static string SupportedWrapAlgorithmList => string.Join(", ", s_supportedWrapAlgorithms);

        public static bool IsSupportedWrapAlgorithm(string algorithm) => algorithm != null && Array.IndexOf(s_supportedWrapAlgorithms, algorithm) >= 0;

        /// <summary>
        /// Matches a configured algorithm name against the supported list, ignoring case so that configuration
        /// values such as <c>"rsa-oaep-256"</c> are accepted, and returns the canonical spelling to write and send
        /// to Key Vault. <see cref="KeyWrapAlgorithm"/> itself compares names case-sensitively.
        /// </summary>
        public static bool TryGetCanonicalWrapAlgorithm(string algorithm, out string canonical)
        {
            foreach (var supported in s_supportedWrapAlgorithms)
            {
                if (string.Equals(supported, algorithm, StringComparison.OrdinalIgnoreCase))
                {
                    canonical = supported;
                    return true;
                }
            }

            canonical = null;
            return false;
        }

        public static XElement Encrypt(byte[] plaintext, IKeyEncryptionKey key, string wrapAlgorithm, RandomNumberGenerator randomNumberGenerator)
        {
            var dataKey = new byte[DataKeySize];
            var iv = new byte[IVSize];
            randomNumberGenerator.GetBytes(dataKey);
            randomNumberGenerator.GetBytes(iv);
            var encryptionKey = Slice(dataKey, 0, EncryptionKeySize);

            try
            {
                byte[] ciphertext;
                using (var aes = CreateAes())
                using (var encryptor = aes.CreateEncryptor(encryptionKey, iv))
                {
                    ciphertext = encryptor.TransformFinalBlock(plaintext, 0, plaintext.Length);
                }

                var wrappedKey = key.WrapKey(wrapAlgorithm, dataKey);
                if (wrappedKey == null || wrappedKey.Length == 0)
                {
                    throw new InvalidOperationException("The key encryption key returned no wrapped key material.");
                }

                // Read the key id after wrapping, as the original format does: a key may only know its exact
                // version once it has been used. The id is stored in the entry, used to resolve the key on read
                // and covered by the MAC.
                var kid = key.KeyId;
                if (string.IsNullOrEmpty(kid))
                {
                    throw new InvalidOperationException(
                        "The authenticated key format requires the key encryption key to have a KeyId. The configured IKeyEncryptionKeyResolver returned a key without one.");
                }
                var mac = ComputeMac(dataKey, wrapAlgorithm, kid, wrappedKey, iv, ciphertext);

                return new XElement("encryptedKey",
                    new XAttribute("version", Version),
                    new XComment(" This key is encrypted with Azure Key Vault. "),
                    new XElement("kid", kid),
                    new XElement("alg", wrapAlgorithm),
                    new XElement("key", Convert.ToBase64String(wrappedKey)),
                    new XElement("iv", Convert.ToBase64String(iv)),
                    new XElement("value", Convert.ToBase64String(ciphertext)),
                    new XElement("mac", Convert.ToBase64String(mac)));
            }
            finally
            {
                Array.Clear(dataKey, 0, dataKey.Length);
                Array.Clear(encryptionKey, 0, encryptionKey.Length);
            }
        }

        public static byte[] Decrypt(XElement encryptedElement, IKeyEncryptionKeyResolver resolver)
        {
            var kid = GetRequired(encryptedElement, "kid");
            var wrapAlgorithm = GetRequired(encryptedElement, "alg");

            // Reject unsupported algorithms before decoding any binary fields.
            if (!IsSupportedWrapAlgorithm(wrapAlgorithm))
            {
                throw new CryptographicException($"The encrypted key uses unsupported key wrap algorithm '{wrapAlgorithm}'.");
            }

            var wrappedKey = GetRequiredBytes(encryptedElement, "key");
            var iv = GetRequiredBytes(encryptedElement, "iv");
            var ciphertext = GetRequiredBytes(encryptedElement, "value");
            var mac = GetRequiredBytes(encryptedElement, "mac");

            if (iv.Length != IVSize || mac.Length != MacSize)
            {
                throw new CryptographicException("The encrypted key is malformed.");
            }

            var dataKey = resolver.Resolve(kid).UnwrapKey(wrapAlgorithm, wrappedKey);
            byte[] encryptionKey = null;
            try
            {
                if (dataKey == null)
                {
                    throw new CryptographicException("The key encryption key returned no data when unwrapping the encrypted key.");
                }

                if (dataKey.Length != DataKeySize)
                {
                    throw new CryptographicException("The encrypted key is malformed.");
                }

                var expectedMac = ComputeMac(dataKey, wrapAlgorithm, kid, wrappedKey, iv, ciphertext);
                if (!FixedTimeEquals(expectedMac, mac))
                {
                    throw new CryptographicException("The encrypted key failed its integrity check. It has been modified or corrupted.");
                }

                encryptionKey = Slice(dataKey, 0, EncryptionKeySize);
                using (var aes = CreateAes())
                using (var decryptor = aes.CreateDecryptor(encryptionKey, iv))
                {
                    return decryptor.TransformFinalBlock(ciphertext, 0, ciphertext.Length);
                }
            }
            finally
            {
                if (dataKey != null)
                {
                    Array.Clear(dataKey, 0, dataKey.Length);
                }
                if (encryptionKey != null)
                {
                    Array.Clear(encryptionKey, 0, encryptionKey.Length);
                }
            }
        }

        private static byte[] ComputeMac(byte[] dataKey, string wrapAlgorithm, string kid, byte[] wrappedKey, byte[] iv, byte[] ciphertext)
        {
            using var input = new MemoryStream();
            input.Write(s_macLabel, 0, s_macLabel.Length);
            WriteField(input, Encoding.UTF8.GetBytes(wrapAlgorithm));
            WriteField(input, Encoding.UTF8.GetBytes(kid));
            WriteField(input, wrappedKey);
            WriteField(input, iv);
            WriteField(input, ciphertext);

            var macKey = Slice(dataKey, EncryptionKeySize, MacKeySize);
            try
            {
                using var hmac = new HMACSHA256(macKey);
                return hmac.ComputeHash(input.ToArray());
            }
            finally
            {
                Array.Clear(macKey, 0, macKey.Length);
            }
        }

        private static void WriteField(Stream stream, byte[] value)
        {
            var length = value.Length;
            stream.WriteByte((byte)(length >> 24));
            stream.WriteByte((byte)(length >> 16));
            stream.WriteByte((byte)(length >> 8));
            stream.WriteByte((byte)length);
            stream.Write(value, 0, value.Length);
        }

        private static Aes CreateAes()
        {
            var aes = Aes.Create();
            aes.KeySize = EncryptionKeySize * 8;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            return aes;
        }

        private static byte[] Slice(byte[] source, int offset, int count)
        {
            var result = new byte[count];
            Buffer.BlockCopy(source, offset, result, 0, count);
            return result;
        }

        private static string GetRequired(XElement element, string name)
        {
            var value = (string)element.Element(name);
            if (string.IsNullOrEmpty(value))
            {
                throw new CryptographicException($"The encrypted key is missing its '{name}' element.");
            }
            return value;
        }

        private static byte[] GetRequiredBytes(XElement element, string name)
        {
            try
            {
                return Convert.FromBase64String(GetRequired(element, name));
            }
            catch (FormatException ex)
            {
                throw new CryptographicException($"The encrypted key's '{name}' element is not valid base64.", ex);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        private static bool FixedTimeEquals(byte[] left, byte[] right)
        {
#if NET
            return CryptographicOperations.FixedTimeEquals(left, right);
#else
            if (left.Length != right.Length)
            {
                return false;
            }

            int difference = 0;
            for (int i = 0; i < left.Length; i++)
            {
                difference |= left[i] ^ right[i];
            }
            return difference == 0;
#endif
        }
    }
}
