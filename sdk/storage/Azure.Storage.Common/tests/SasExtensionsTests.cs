// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using Azure.Storage.Sas;
using Azure.Storage.Test;
using NUnit.Framework;

namespace Azure.Storage.Tests
{
    [TestFixture]
    public class SasExtensionsTests
    {
        [Test]
        public void AccountSasPermission_Round_Trip()
        {
            AccountSasServices services = SasExtensions.ParseAccountServices("bfqt");
            Assert.IsTrue(services.HasFlag(AccountSasServices.Blobs));
            Assert.IsTrue(services.HasFlag(AccountSasServices.Files));
            Assert.IsTrue(services.HasFlag(AccountSasServices.Queues));
            Assert.IsTrue(services.HasFlag(AccountSasServices.Tables));
            Assert.AreEqual(services.ToPermissionsString(), "bfqt");
        }

        [Test]
        public void AccountSasBuilder_ToSasQueryParameters_NormalizesDateTimesToUtc()
        {
            DateTimeOffset startsOn = new DateTimeOffset(2026, 01, 01, 10, 00, 00, TimeSpan.FromHours(3));
            DateTimeOffset expiresOn = new DateTimeOffset(2026, 01, 01, 13, 30, 00, TimeSpan.FromHours(3));

            AccountSasBuilder builder = new AccountSasBuilder
            {
                StartsOn = startsOn,
                ExpiresOn = expiresOn,
                Services = AccountSasServices.Blobs,
                ResourceTypes = AccountSasResourceTypes.Object
            };
            builder.SetPermissions(AccountSasPermissions.Read);

            StorageSharedKeyCredential credential = new StorageSharedKeyCredential("account", Convert.ToBase64String(new byte[32]));

            string query = builder.ToSasQueryParameters(credential).ToString();
            string expectedStart = WebUtility.UrlEncode(startsOn.ToUniversalTime().ToString(Constants.SasTimeFormatSeconds, CultureInfo.InvariantCulture));
            string expectedExpiry = WebUtility.UrlEncode(expiresOn.ToUniversalTime().ToString(Constants.SasTimeFormatSeconds, CultureInfo.InvariantCulture));

            StringAssert.Contains($"st={expectedStart}", query);
            StringAssert.Contains($"se={expectedExpiry}", query);
        }

        [Test]
        public void JoinStringToSign_MatchesStringJoin()
        {
            string expected = string.Join("\n", "a", null, string.Empty, "d\r", string.Empty);

            string actual = SasExtensions.JoinStringToSign(
                ("A", "a"),
                ("B", null),
                ("C", string.Empty),
                ("D", "d\r"),
                ("E", string.Empty));

            Assert.AreEqual(expected, actual);
        }

        [TestCase("value\n")]
        [TestCase("\nvalue")]
        [TestCase("val\r\nue")]
        public void JoinStringToSign_NewLineThrows(string value)
        {
            TestHelper.AssertSasNewLineException(
                () => SasExtensions.JoinStringToSign(("A", "a"), ("B", value), ("C", "c")),
                "B");
        }

        [Test]
        public void FormatRequestHeadersAndQueryParametersForSasSigning_Unchanged()
        {
            Dictionary<string, string> headers = new Dictionary<string, string> { { "x-ms-a", "1" }, { "x-ms-b", "2" } };
            Dictionary<string, string> queryParameters = new Dictionary<string, string> { { "a", "1" }, { "b", "2" } };

            Assert.AreEqual("x-ms-a:1\nx-ms-b:2\n", SasExtensions.FormatRequestHeadersForSasSigning(headers));
            Assert.AreEqual("\na:1\nb:2", SasExtensions.FormatRequestQueryParametersForSasSigning(queryParameters));
        }

        [TestCase("x-ms-a\n", "1")]
        [TestCase("x-ms-a", "1\n")]
        public void FormatRequestHeadersForSasSigning_NewLineThrows(string name, string value)
        {
            TestHelper.AssertSasNewLineException(
                () => SasExtensions.FormatRequestHeadersForSasSigning(new Dictionary<string, string> { { name, value } }),
                "RequestHeaders");
        }

        [TestCase("a\n", "1")]
        [TestCase("a", "1\n")]
        public void FormatRequestQueryParametersForSasSigning_NewLineThrows(string name, string value)
        {
            TestHelper.AssertSasNewLineException(
                () => SasExtensions.FormatRequestQueryParametersForSasSigning(new Dictionary<string, string> { { name, value } }),
                "RequestQueryParameters");
        }

        private static AccountSasBuilder GetNewLineTestAccountSasBuilder()
        {
            AccountSasBuilder builder = new AccountSasBuilder(
                AccountSasPermissions.Read,
                new DateTimeOffset(2026, 01, 01, 11, 00, 00, TimeSpan.Zero),
                AccountSasServices.Blobs,
                AccountSasResourceTypes.Object);
            return builder;
        }

        [Test]
        public void AccountSasBuilder_ToSasQueryParameters_NewLineInAccountNameThrows()
        {
            StorageSharedKeyCredential credential = new StorageSharedKeyCredential("account\nname", Convert.ToBase64String(new byte[32]));

            TestHelper.AssertSasNewLineException(
                () => GetNewLineTestAccountSasBuilder().ToSasQueryParameters(credential),
                "StorageSharedKeyCredential.AccountName");
        }

        [TestCase("scope\n")]
        [TestCase("scope\r\nfoo")]
        public void AccountSasBuilder_ToSasQueryParameters_NewLineInEncryptionScopeThrows(string encryptionScope)
        {
            StorageSharedKeyCredential credential = new StorageSharedKeyCredential("account", Convert.ToBase64String(new byte[32]));
            AccountSasBuilder builder = GetNewLineTestAccountSasBuilder();
            builder.EncryptionScope = encryptionScope;

            TestHelper.AssertSasNewLineException(
                () => builder.ToSasQueryParameters(credential),
                nameof(AccountSasBuilder.EncryptionScope));
        }
    }
}
