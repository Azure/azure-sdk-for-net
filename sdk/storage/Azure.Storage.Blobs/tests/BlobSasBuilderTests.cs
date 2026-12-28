// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Azure.Core.TestFramework;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs.Specialized;
using Azure.Storage.Blobs.Tests;
using Azure.Storage.Sas;
using Azure.Storage.Test;
using Azure.Storage.Test.Shared;
using NUnit.Framework;

namespace Azure.Storage.Blobs.Test
{
    public class BlobSasBuilderTests : BlobTestBase
    {
        private const string Permissions = "rwd";
        private static readonly string Snapshot = "snapshot";

        public BlobSasBuilderTests(bool async, BlobClientOptions.ServiceVersion serviceVersion)
            : base(async, serviceVersion, null /* RecordedTestMode.Record /* to re-record */)
        {
        }

        private static UserDelegationKey GetUserDelegationKey(TestConstants constants)
            => new UserDelegationKey
            {
                SignedObjectId = constants.Sas.KeyObjectId,
                SignedTenantId = constants.Sas.KeyTenantId,
                SignedStartsOn = constants.Sas.KeyStart,
                SignedExpiresOn = constants.Sas.KeyExpiry,
                SignedService = constants.Sas.KeyService,
                SignedVersion = constants.Sas.KeyVersion,
                SignedDelegatedUserTenantId = constants.Sas.KeyDelegatedTenantId,
                Value = constants.Sas.KeyValue
            };

        [RecordedTest]
        [ServiceVersion(Min = BlobClientOptions.ServiceVersion.V2020_12_06)]
        public void ToSasQueryParameters_ContainerTest()
        {
            // Arrange
            var constants = TestConstants.Create(this);
            var containerName = GetNewContainerName();
            var blobName = GetNewBlobName();
            BlobSasBuilder blobSasBuilder = BuildBlobSasBuilder(
                includeBlob: false,
                includeSnapshot: false,
                includeDelegatedObjectId: false,
                includeRequestHeaders: false,
                includeRequestQueryParameters: false,
                containerName,
                blobName,
                constants);
            var signature = BuildSignature(includeBlob: false, includeSnapshot: false, containerName, blobName, constants);

            // Act
            BlobSasQueryParameters sasQueryParameters = blobSasBuilder.ToSasQueryParameters(constants.Sas.SharedKeyCredential);

            // Assert
            Assert.AreEqual(SasQueryParametersInternals.DefaultSasVersionInternal, sasQueryParameters.Version);
            Assert.IsNull(sasQueryParameters.Services);
            Assert.IsNull(sasQueryParameters.ResourceTypes);
            Assert.AreEqual(constants.Sas.Protocol, sasQueryParameters.Protocol);
            Assert.AreEqual(constants.Sas.StartTime, sasQueryParameters.StartsOn);
            Assert.AreEqual(constants.Sas.ExpiryTime, sasQueryParameters.ExpiresOn);
            Assert.AreEqual(constants.Sas.IPRange, sasQueryParameters.IPRange);
            Assert.AreEqual(constants.Sas.Identifier, sasQueryParameters.Identifier);
            Assert.AreEqual(Constants.Sas.Resource.Container, sasQueryParameters.Resource);
            Assert.AreEqual(Permissions, sasQueryParameters.Permissions);
            Assert.AreEqual(signature, sasQueryParameters.Signature);
            AssertResponseHeaders(constants, sasQueryParameters);
        }

        [Test]
        public void ToSasQueryParameters_NormalizesNonUtcTimesToUtc()
        {
            DateTimeOffset startsOn = new DateTimeOffset(2026, 01, 01, 10, 00, 00, TimeSpan.FromHours(-7));
            DateTimeOffset expiresOn = new DateTimeOffset(2026, 01, 01, 11, 00, 00, TimeSpan.FromHours(-7));
            StorageSharedKeyCredential credential = new StorageSharedKeyCredential("account", Convert.ToBase64String(new byte[32]));

            BlobSasBuilder sasBuilder = new BlobSasBuilder(BlobContainerSasPermissions.Read, expiresOn)
            {
                StartsOn = startsOn,
                BlobContainerName = "container"
            };

            string query = sasBuilder.ToSasQueryParameters(credential).ToString();
            string expectedStart = WebUtility.UrlEncode(startsOn.ToUniversalTime().ToString(Constants.SasTimeFormatSeconds, CultureInfo.InvariantCulture));
            string expectedExpiry = WebUtility.UrlEncode(expiresOn.ToUniversalTime().ToString(Constants.SasTimeFormatSeconds, CultureInfo.InvariantCulture));

            StringAssert.Contains($"st={expectedStart}", query);
            StringAssert.Contains($"se={expectedExpiry}", query);
        }

        [Test]
        public void ToSasQueryParameters_SharedKey_EquivalentUtcAndNonUtcInstantsProduceSameSas()
        {
            DateTimeOffset startsOnNonUtc = new DateTimeOffset(2026, 01, 01, 10, 00, 00, TimeSpan.FromHours(-7));
            DateTimeOffset expiresOnNonUtc = new DateTimeOffset(2026, 01, 01, 11, 00, 00, TimeSpan.FromHours(-7));
            DateTimeOffset startsOnUtc = startsOnNonUtc.ToUniversalTime();
            DateTimeOffset expiresOnUtc = expiresOnNonUtc.ToUniversalTime();

            StorageSharedKeyCredential credential = new StorageSharedKeyCredential("account", Convert.ToBase64String(new byte[32]));

            BlobSasBuilder nonUtcBuilder = new BlobSasBuilder(BlobContainerSasPermissions.Read, expiresOnNonUtc)
            {
                StartsOn = startsOnNonUtc,
                BlobContainerName = "container",
                BlobName = "blob"
            };

            BlobSasBuilder utcBuilder = new BlobSasBuilder(BlobContainerSasPermissions.Read, expiresOnUtc)
            {
                StartsOn = startsOnUtc,
                BlobContainerName = "container",
                BlobName = "blob"
            };

            string nonUtcSas = nonUtcBuilder.ToSasQueryParameters(credential).ToString();
            string utcSas = utcBuilder.ToSasQueryParameters(credential).ToString();

            Assert.AreEqual(utcSas, nonUtcSas);
        }

        [Test]
        public void ToSasQueryParameters_UserDelegation_EquivalentUtcAndNonUtcKeyInstantsProduceSameSas()
        {
            DateTimeOffset keyStartsOnNonUtc = new DateTimeOffset(2026, 01, 01, 09, 00, 00, TimeSpan.FromHours(9));
            DateTimeOffset keyExpiresOnNonUtc = new DateTimeOffset(2026, 01, 01, 10, 00, 00, TimeSpan.FromHours(9));
            DateTimeOffset keyStartsOnUtc = keyStartsOnNonUtc.ToUniversalTime();
            DateTimeOffset keyExpiresOnUtc = keyExpiresOnNonUtc.ToUniversalTime();

            BlobSasBuilder builder = new BlobSasBuilder(BlobContainerSasPermissions.Read, new DateTimeOffset(2026, 01, 02, 00, 00, 00, TimeSpan.Zero))
            {
                StartsOn = new DateTimeOffset(2026, 01, 01, 00, 00, 00, TimeSpan.Zero),
                BlobContainerName = "container",
                BlobName = "blob"
            };

            UserDelegationKey nonUtcKey = new UserDelegationKey
            {
                SignedObjectId = "oid",
                SignedTenantId = "tid",
                SignedStartsOn = keyStartsOnNonUtc,
                SignedExpiresOn = keyExpiresOnNonUtc,
                SignedService = "b",
                SignedVersion = "2022-11-02",
                SignedDelegatedUserTenantId = "dtid",
                Value = Convert.ToBase64String(new byte[32])
            };

            UserDelegationKey utcKey = new UserDelegationKey
            {
                SignedObjectId = nonUtcKey.SignedObjectId,
                SignedTenantId = nonUtcKey.SignedTenantId,
                SignedStartsOn = keyStartsOnUtc,
                SignedExpiresOn = keyExpiresOnUtc,
                SignedService = nonUtcKey.SignedService,
                SignedVersion = nonUtcKey.SignedVersion,
                SignedDelegatedUserTenantId = nonUtcKey.SignedDelegatedUserTenantId,
                Value = nonUtcKey.Value
            };

            string nonUtcSas = builder.ToSasQueryParameters(nonUtcKey, "account").ToString();
            string utcSas = builder.ToSasQueryParameters(utcKey, "account").ToString();

            Assert.AreEqual(utcSas, nonUtcSas);
        }

        [Test]
        public void ToSasQueryParameters_SharedKey_RequestHeadersThrows()
        {
            StorageSharedKeyCredential credential = new StorageSharedKeyCredential("account", Convert.ToBase64String(new byte[32]));
            BlobSasBuilder sasBuilder = new BlobSasBuilder(BlobSasPermissions.Read, new DateTimeOffset(2026, 01, 01, 11, 00, 00, TimeSpan.Zero))
            {
                BlobContainerName = "container",
                BlobName = "blob",
                RequestHeaders = new Dictionary<string, string> { { "foo", "bar" } }
            };

            TestHelper.AssertExpectedException(
                () => sasBuilder.ToSasQueryParameters(credential),
                new InvalidOperationException("BlobSasBuilder.RequestHeaders is only supported for User Delegation SAS and cannot be set when signing with a StorageSharedKeyCredential."));
        }

        [Test]
        public void ToSasQueryParameters_SharedKey_RequestQueryParametersThrows()
        {
            StorageSharedKeyCredential credential = new StorageSharedKeyCredential("account", Convert.ToBase64String(new byte[32]));
            BlobSasBuilder sasBuilder = new BlobSasBuilder(BlobSasPermissions.Read, new DateTimeOffset(2026, 01, 01, 11, 00, 00, TimeSpan.Zero))
            {
                BlobContainerName = "container",
                BlobName = "blob",
                RequestQueryParameters = new Dictionary<string, string> { { "hello", "world" } }
            };

            TestHelper.AssertExpectedException(
                () => sasBuilder.ToSasQueryParameters(credential, out _),
                new InvalidOperationException("BlobSasBuilder.RequestQueryParameters is only supported for User Delegation SAS and cannot be set when signing with a StorageSharedKeyCredential."));
        }

        [Test]
        public void ToSasQueryParameters_SharedKey_EmptyRequestHeadersAndQueryParametersAreIgnored()
        {
            StorageSharedKeyCredential credential = new StorageSharedKeyCredential("account", Convert.ToBase64String(new byte[32]));
            DateTimeOffset expiresOn = new DateTimeOffset(2026, 01, 01, 11, 00, 00, TimeSpan.Zero);
            BlobSasBuilder baselineBuilder = new BlobSasBuilder(BlobSasPermissions.Read, expiresOn)
            {
                BlobContainerName = "container",
                BlobName = "blob"
            };
            BlobSasBuilder emptyBuilder = new BlobSasBuilder(BlobSasPermissions.Read, expiresOn)
            {
                BlobContainerName = "container",
                BlobName = "blob",
                RequestHeaders = new Dictionary<string, string>(),
                RequestQueryParameters = new Dictionary<string, string>()
            };

            string baselineSas = baselineBuilder.ToSasQueryParameters(credential, out string baselineStringToSign).ToString();
            string emptySas = emptyBuilder.ToSasQueryParameters(credential, out string emptyStringToSign).ToString();

            Assert.AreEqual(baselineStringToSign, emptyStringToSign);
            Assert.AreEqual(baselineSas, emptySas);
            StringAssert.DoesNotContain($"{Constants.Sas.Parameters.RequestHeaders}=", emptySas);
            StringAssert.DoesNotContain($"{Constants.Sas.Parameters.RequestQueryParameters}=", emptySas);
        }

        [Test]
        public void GenerateSasUri_Blob_SharedKey_RequestHeadersThrows()
        {
            StorageSharedKeyCredential credential = new StorageSharedKeyCredential("account", Convert.ToBase64String(new byte[32]));
            BlobClient blobClient = new BlobClient(new Uri("https://account.blob.core.windows.net/container/blob"), credential);
            BlobSasBuilder sasBuilder = new BlobSasBuilder(BlobSasPermissions.Read, new DateTimeOffset(2026, 01, 01, 11, 00, 00, TimeSpan.Zero))
            {
                BlobContainerName = "container",
                BlobName = "blob",
                RequestHeaders = new Dictionary<string, string> { { "foo", "bar" } }
            };

            TestHelper.AssertExpectedException(
                () => blobClient.GenerateSasUri(sasBuilder),
                new InvalidOperationException("BlobSasBuilder.RequestHeaders is only supported for User Delegation SAS and cannot be set when signing with a StorageSharedKeyCredential."));
        }

        [Test]
        public void GenerateSasUri_Container_SharedKey_RequestQueryParametersThrows()
        {
            StorageSharedKeyCredential credential = new StorageSharedKeyCredential("account", Convert.ToBase64String(new byte[32]));
            BlobContainerClient containerClient = new BlobContainerClient(new Uri("https://account.blob.core.windows.net/container"), credential);
            BlobSasBuilder sasBuilder = new BlobSasBuilder(BlobContainerSasPermissions.Read, new DateTimeOffset(2026, 01, 01, 11, 00, 00, TimeSpan.Zero))
            {
                BlobContainerName = "container",
                RequestQueryParameters = new Dictionary<string, string> { { "hello", "world" } }
            };

            TestHelper.AssertExpectedException(
                () => containerClient.GenerateSasUri(sasBuilder),
                new InvalidOperationException("BlobSasBuilder.RequestQueryParameters is only supported for User Delegation SAS and cannot be set when signing with a StorageSharedKeyCredential."));
        }

        #region Newline validation
        private static readonly DateTimeOffset s_newLineTestExpiresOn = new DateTimeOffset(2026, 01, 01, 11, 00, 00, TimeSpan.Zero);

        private static StorageSharedKeyCredential GetNewLineTestSharedKeyCredential(string accountName = "account")
            => new StorageSharedKeyCredential(accountName, Convert.ToBase64String(new byte[32]));

        private static UserDelegationKey GetNewLineTestUserDelegationKey()
            => new UserDelegationKey
            {
                SignedObjectId = "oid",
                SignedTenantId = "tid",
                SignedStartsOn = new DateTimeOffset(2026, 01, 01, 00, 00, 00, TimeSpan.Zero),
                SignedExpiresOn = new DateTimeOffset(2026, 01, 02, 00, 00, 00, TimeSpan.Zero),
                SignedService = "b",
                SignedVersion = "2026-04-06",
                SignedDelegatedUserTenantId = "dtid",
                Value = Convert.ToBase64String(new byte[32])
            };

        private static BlobSasBuilder GetNewLineTestSasBuilder()
            => new BlobSasBuilder(BlobSasPermissions.Read, s_newLineTestExpiresOn)
            {
                BlobContainerName = "container",
                BlobName = "blob"
            };

        private static TestCaseData NewLineCase(string fieldName, Action<BlobSasBuilder> setField, string displayName = default)
            => new TestCaseData(setField, fieldName).SetArgDisplayNames(displayName ?? fieldName);

        private static IEnumerable<TestCaseData> CommonSignedFieldNewLineCases()
        {
            yield return NewLineCase(nameof(BlobSasBuilder.Permissions), b => b.SetPermissions("r\nw"));
            yield return NewLineCase(nameof(BlobSasBuilder.BlobContainerName), b => b.BlobContainerName = "container\nname");
            yield return NewLineCase(nameof(BlobSasBuilder.BlobName), b => b.BlobName = "blob\nname");
            yield return NewLineCase(nameof(BlobSasBuilder.Snapshot), b => b.Snapshot = "snapshot\n");
            yield return NewLineCase(nameof(BlobSasBuilder.BlobVersionId), b => b.BlobVersionId = "version\n");
            yield return NewLineCase(nameof(BlobSasBuilder.EncryptionScope), b => b.EncryptionScope = "scope\n");
            yield return NewLineCase(nameof(BlobSasBuilder.CacheControl), b => b.CacheControl = "no-cache\nfoo");
            yield return NewLineCase(nameof(BlobSasBuilder.CacheControl), b => b.CacheControl = "no-cache\r\nfoo", "CacheControl_CRLF");
            yield return NewLineCase(nameof(BlobSasBuilder.ContentDisposition), b => b.ContentDisposition = "inline\nfoo");
            yield return NewLineCase(nameof(BlobSasBuilder.ContentEncoding), b => b.ContentEncoding = "gzip\nfoo");
            yield return NewLineCase(nameof(BlobSasBuilder.ContentLanguage), b => b.ContentLanguage = "en-US\nfoo");
            yield return NewLineCase(nameof(BlobSasBuilder.ContentType), b => b.ContentType = "text/plain\nfoo");
        }

        private static IEnumerable<TestCaseData> SharedKeySignedFieldNewLineCases()
        {
            foreach (TestCaseData testCase in CommonSignedFieldNewLineCases())
            {
                yield return testCase;
            }
            yield return NewLineCase(nameof(BlobSasBuilder.Identifier), b => b.Identifier = "policy\nid");
        }

        private static IEnumerable<TestCaseData> UserDelegationSignedFieldNewLineCases()
        {
            foreach (TestCaseData testCase in CommonSignedFieldNewLineCases())
            {
                yield return testCase;
            }
            yield return NewLineCase(nameof(BlobSasBuilder.PreauthorizedAgentObjectId), b => b.PreauthorizedAgentObjectId = "agent\nid");
            yield return NewLineCase(nameof(BlobSasBuilder.CorrelationId), b => b.CorrelationId = "correlation\nid");
            yield return NewLineCase(nameof(BlobSasBuilder.DelegatedUserObjectId), b => b.DelegatedUserObjectId = "user\nid");
            yield return NewLineCase(nameof(BlobSasBuilder.RequestHeaders), b => b.RequestHeaders = new Dictionary<string, string> { { "x-ms-foo\n", "bar" } }, "RequestHeaders_Name");
            yield return NewLineCase(nameof(BlobSasBuilder.RequestHeaders), b => b.RequestHeaders = new Dictionary<string, string> { { "x-ms-foo", "bar\n" } }, "RequestHeaders_Value");
            yield return NewLineCase(nameof(BlobSasBuilder.RequestQueryParameters), b => b.RequestQueryParameters = new Dictionary<string, string> { { "foo\n", "bar" } }, "RequestQueryParameters_Name");
            yield return NewLineCase(nameof(BlobSasBuilder.RequestQueryParameters), b => b.RequestQueryParameters = new Dictionary<string, string> { { "foo", "bar\n" } }, "RequestQueryParameters_Value");
        }

        private static IEnumerable<TestCaseData> UserDelegationKeyNewLineCases()
        {
            yield return new TestCaseData((Action<UserDelegationKey>)(k => k.SignedObjectId = "oid\n"), "UserDelegationKey.SignedObjectId");
            yield return new TestCaseData((Action<UserDelegationKey>)(k => k.SignedTenantId = "tid\n"), "UserDelegationKey.SignedTenantId");
            yield return new TestCaseData((Action<UserDelegationKey>)(k => k.SignedService = "b\n"), "UserDelegationKey.SignedService");
            yield return new TestCaseData((Action<UserDelegationKey>)(k => k.SignedVersion = "2026-04-06\n"), "UserDelegationKey.SignedVersion");
            yield return new TestCaseData((Action<UserDelegationKey>)(k => k.SignedDelegatedUserTenantId = "dtid\n"), "UserDelegationKey.SignedDelegatedUserTenantId");
        }

        [TestCaseSource(nameof(SharedKeySignedFieldNewLineCases))]
        public void ToSasQueryParameters_SharedKey_NewLineInSignedFieldThrows(Action<BlobSasBuilder> setField, string expectedFieldName)
        {
            BlobSasBuilder sasBuilder = GetNewLineTestSasBuilder();
            setField(sasBuilder);

            TestHelper.AssertSasNewLineException(
                () => sasBuilder.ToSasQueryParameters(GetNewLineTestSharedKeyCredential()),
                expectedFieldName);
        }

        [Test]
        public void ToSasQueryParameters_SharedKey_NewLineInAccountNameThrows()
        {
            TestHelper.AssertSasNewLineException(
                () => GetNewLineTestSasBuilder().ToSasQueryParameters(GetNewLineTestSharedKeyCredential("account\nname")),
                "StorageSharedKeyCredential.AccountName");
        }

        [TestCaseSource(nameof(UserDelegationSignedFieldNewLineCases))]
        public void ToSasQueryParameters_UserDelegation_NewLineInSignedFieldThrows(Action<BlobSasBuilder> setField, string expectedFieldName)
        {
            BlobSasBuilder sasBuilder = GetNewLineTestSasBuilder();
            setField(sasBuilder);

            TestHelper.AssertSasNewLineException(
                () => sasBuilder.ToSasQueryParameters(GetNewLineTestUserDelegationKey(), "account"),
                expectedFieldName);
        }

        [Test]
        public void ToSasQueryParameters_UserDelegation_NewLineInAccountNameThrows()
        {
            TestHelper.AssertSasNewLineException(
                () => GetNewLineTestSasBuilder().ToSasQueryParameters(GetNewLineTestUserDelegationKey(), "account\nname"),
                "accountName");
        }

        [TestCaseSource(nameof(UserDelegationKeyNewLineCases))]
        public void ToSasQueryParameters_UserDelegation_NewLineInUserDelegationKeyThrows(Action<UserDelegationKey> setField, string expectedFieldName)
        {
            UserDelegationKey userDelegationKey = GetNewLineTestUserDelegationKey();
            setField(userDelegationKey);

            TestHelper.AssertSasNewLineException(
                () => GetNewLineTestSasBuilder().ToSasQueryParameters(userDelegationKey, "account"),
                expectedFieldName);
        }

        [Test]
        public void ToSasQueryParameters_UserDelegation_NewLineInUnsignedIdentifierIsIgnored()
        {
            // Identifier is not part of the user delegation string-to-sign.
            BlobSasBuilder sasBuilder = GetNewLineTestSasBuilder();
            sasBuilder.Identifier = "policy\nid";

            Assert.DoesNotThrow(() => sasBuilder.ToSasQueryParameters(GetNewLineTestUserDelegationKey(), "account"));
        }

        [Test]
        public void ToSasQueryParameters_NewLineInUnsignedBlobVersionIdIsIgnored()
        {
            // BlobVersionId is only signed when Snapshot is not set.
            BlobSasBuilder sasBuilder = GetNewLineTestSasBuilder();
            sasBuilder.Snapshot = "snapshot";
            sasBuilder.BlobVersionId = "version\n";

            Assert.DoesNotThrow(() => sasBuilder.ToSasQueryParameters(GetNewLineTestSharedKeyCredential()));
            Assert.DoesNotThrow(() => sasBuilder.ToSasQueryParameters(GetNewLineTestUserDelegationKey(), "account"));
        }

        [Test]
        public void GenerateSasUri_Blob_SharedKey_NewLineThrows()
        {
            BlobClient blobClient = new BlobClient(new Uri("https://account.blob.core.windows.net/container/blob"), GetNewLineTestSharedKeyCredential());
            BlobSasBuilder sasBuilder = GetNewLineTestSasBuilder();
            sasBuilder.CacheControl = "no-cache\nfoo";

            TestHelper.AssertSasNewLineException(
                () => blobClient.GenerateSasUri(sasBuilder),
                nameof(BlobSasBuilder.CacheControl));
        }

        [Test]
        public void GenerateUserDelegationSasUri_Blob_NewLineThrows()
        {
            BlobClient blobClient = new BlobClient(new Uri("https://account.blob.core.windows.net/container/blob"));
            BlobSasBuilder sasBuilder = GetNewLineTestSasBuilder();
            sasBuilder.RequestHeaders = new Dictionary<string, string> { { "x-ms-foo", "bar\nbaz" } };

            TestHelper.AssertSasNewLineException(
                () => blobClient.GenerateUserDelegationSasUri(sasBuilder, GetNewLineTestUserDelegationKey()),
                nameof(BlobSasBuilder.RequestHeaders));
        }
        #endregion

        [RecordedTest]
        [ServiceVersion(Min = BlobClientOptions.ServiceVersion.V2026_04_06)]
        public void ToSasQueryParameters_ContainerIdentityTest()
        {
            // Arrange
            var constants = TestConstants.Create(this);
            var containerName = GetNewContainerName();
            var blobName = GetNewBlobName();
            BlobSasBuilder blobSasBuilder = BuildBlobSasBuilder(
                includeBlob: false,
                includeSnapshot: false,
                includeDelegatedObjectId: true,
                includeRequestHeaders: true,
                includeRequestQueryParameters: true,
                containerName,
                blobName,
                constants);
            var signature = BuildIdentitySignature(includeBlob: false, includeSnapshot: false, containerName, blobName, constants);
            string stringToSign = null;

            // Act
            BlobSasQueryParameters sasQueryParameters = blobSasBuilder.ToSasQueryParameters(GetUserDelegationKey(constants), constants.Sas.Account, out stringToSign);

            // Assert
            Assert.AreEqual(SasQueryParametersInternals.DefaultSasVersionInternal, sasQueryParameters.Version);
            Assert.IsNull(sasQueryParameters.Services);
            Assert.IsNull(sasQueryParameters.ResourceTypes);
            Assert.AreEqual(constants.Sas.Protocol, sasQueryParameters.Protocol);
            Assert.AreEqual(constants.Sas.StartTime, sasQueryParameters.StartsOn);
            Assert.AreEqual(constants.Sas.ExpiryTime, sasQueryParameters.ExpiresOn);
            Assert.AreEqual(constants.Sas.IPRange, sasQueryParameters.IPRange);
            Assert.AreEqual(String.Empty, sasQueryParameters.Identifier);
            Assert.AreEqual(constants.Sas.KeyObjectId, sasQueryParameters.KeyObjectId);
            Assert.AreEqual(constants.Sas.KeyTenantId, sasQueryParameters.KeyTenantId);
            Assert.AreEqual(constants.Sas.KeyStart, sasQueryParameters.KeyStartsOn);
            Assert.AreEqual(constants.Sas.KeyExpiry, sasQueryParameters.KeyExpiresOn);
            Assert.AreEqual(constants.Sas.KeyService, sasQueryParameters.KeyService);
            Assert.AreEqual(constants.Sas.KeyVersion, sasQueryParameters.KeyVersion);
            Assert.AreEqual(constants.Sas.KeyDelegatedTenantId, sasQueryParameters.KeyDelegatedUserTenantId);
            Assert.AreEqual(Constants.Sas.Resource.Container, sasQueryParameters.Resource);
            Assert.AreEqual(Permissions, sasQueryParameters.Permissions);
            Assert.AreEqual(constants.Sas.DelegatedObjectId, sasQueryParameters.DelegatedUserObjectId);
            Assert.AreEqual(SasExtensions.ConvertRequestDictToKeyList(constants.Sas.RequestHeaders), sasQueryParameters.RequestHeaders);
            Assert.AreEqual(SasExtensions.ConvertRequestDictToKeyList(constants.Sas.RequestQueryParameters), sasQueryParameters.RequestQueryParameters);
            Assert.AreEqual(signature, sasQueryParameters.Signature);
            AssertResponseHeaders(constants, sasQueryParameters);
            Assert.IsNotNull(stringToSign);
        }

        [RecordedTest]
        [ServiceVersion(Min = BlobClientOptions.ServiceVersion.V2020_02_10)]
        public void ToSasQueryParameters_DirectoryTest()
        {
            // Arrange
            var constants = TestConstants.Create(this);
            var containerName = GetNewContainerName();
            var blobName = "foo/bar/hello";
            BlobSasBuilder blobSasBuilder = BuildBlobSasBuilder(
                includeBlob: true,
                includeSnapshot: false,
                includeDelegatedObjectId: false,
                includeRequestHeaders: false,
                includeRequestQueryParameters: false,
                containerName,
                blobName,
                constants,
                isDirectory: true);
            var signature = BuildSignature(includeBlob: true, includeSnapshot: false, containerName, blobName, constants, includeDirectory: true);
            string stringToSign = null;

            // Act
            BlobSasQueryParameters sasQueryParameters = blobSasBuilder.ToSasQueryParameters(constants.Sas.SharedKeyCredential, out stringToSign);

            // Assert
            Assert.AreEqual(SasQueryParametersInternals.DefaultSasVersionInternal, sasQueryParameters.Version);
            Assert.IsNull(sasQueryParameters.Services);
            Assert.IsNull(sasQueryParameters.ResourceTypes);
            Assert.AreEqual(constants.Sas.Protocol, sasQueryParameters.Protocol);
            Assert.AreEqual(constants.Sas.StartTime, sasQueryParameters.StartsOn);
            Assert.AreEqual(constants.Sas.ExpiryTime, sasQueryParameters.ExpiresOn);
            Assert.AreEqual(constants.Sas.IPRange, sasQueryParameters.IPRange);
            Assert.AreEqual(constants.Sas.Identifier, sasQueryParameters.Identifier);
            Assert.AreEqual(Constants.Sas.Resource.Directory, sasQueryParameters.Resource);
            Assert.AreEqual(3, sasQueryParameters.DirectoryDepth);
            Assert.AreEqual(Permissions, sasQueryParameters.Permissions);
            Assert.AreEqual(signature, sasQueryParameters.Signature);
            AssertResponseHeaders(constants, sasQueryParameters);
            Assert.IsNotNull(stringToSign);
        }

        [RecordedTest]
        [ServiceVersion(Min = BlobClientOptions.ServiceVersion.V2020_02_10)]
        public void ToSasQueryParameters_DirectoryIdentityTest()
        {
            // Arrange
            var constants = TestConstants.Create(this);
            var containerName = GetNewContainerName();
            var blobName = "foo/bar/hello";
            BlobSasBuilder blobSasBuilder = BuildBlobSasBuilder(
                includeBlob: true,
                includeSnapshot: false,
                includeDelegatedObjectId: true,
                includeRequestHeaders: true,
                includeRequestQueryParameters: true,
                containerName,
                blobName,
                constants,
                isDirectory: true);
            var signature = BuildIdentitySignature(includeBlob: true, includeSnapshot: false, containerName, blobName, constants, includeDirectory: true);

            // Act
            BlobSasQueryParameters sasQueryParameters = blobSasBuilder.ToSasQueryParameters(GetUserDelegationKey(constants), constants.Sas.Account);

            // Assert
            Assert.AreEqual(SasQueryParametersInternals.DefaultSasVersionInternal, sasQueryParameters.Version);
            Assert.IsNull(sasQueryParameters.Services);
            Assert.IsNull(sasQueryParameters.ResourceTypes);
            Assert.AreEqual(constants.Sas.Protocol, sasQueryParameters.Protocol);
            Assert.AreEqual(constants.Sas.StartTime, sasQueryParameters.StartsOn);
            Assert.AreEqual(constants.Sas.ExpiryTime, sasQueryParameters.ExpiresOn);
            Assert.AreEqual(constants.Sas.IPRange, sasQueryParameters.IPRange);
            Assert.AreEqual(String.Empty, sasQueryParameters.Identifier);
            Assert.AreEqual(constants.Sas.KeyObjectId, sasQueryParameters.KeyObjectId);
            Assert.AreEqual(constants.Sas.KeyTenantId, sasQueryParameters.KeyTenantId);
            Assert.AreEqual(constants.Sas.KeyStart, sasQueryParameters.KeyStartsOn);
            Assert.AreEqual(constants.Sas.KeyExpiry, sasQueryParameters.KeyExpiresOn);
            Assert.AreEqual(constants.Sas.KeyService, sasQueryParameters.KeyService);
            Assert.AreEqual(constants.Sas.KeyVersion, sasQueryParameters.KeyVersion);
            Assert.AreEqual(constants.Sas.KeyDelegatedTenantId, sasQueryParameters.KeyDelegatedUserTenantId);
            Assert.AreEqual(Constants.Sas.Resource.Directory, sasQueryParameters.Resource);
            Assert.AreEqual(3, sasQueryParameters.DirectoryDepth);
            Assert.AreEqual(Permissions, sasQueryParameters.Permissions);
            Assert.AreEqual(constants.Sas.DelegatedObjectId, sasQueryParameters.DelegatedUserObjectId);
            Assert.AreEqual(SasExtensions.ConvertRequestDictToKeyList(constants.Sas.RequestHeaders), sasQueryParameters.RequestHeaders);
            Assert.AreEqual(SasExtensions.ConvertRequestDictToKeyList(constants.Sas.RequestQueryParameters), sasQueryParameters.RequestQueryParameters);
            Assert.AreEqual(signature, sasQueryParameters.Signature);
            AssertResponseHeaders(constants, sasQueryParameters);
        }

        [RecordedTest]
        [ServiceVersion(Min = BlobClientOptions.ServiceVersion.V2020_12_06)]
        public void ToSasQueryParameters_BlobTest()
        {
            // Arrange
            var constants = TestConstants.Create(this);
            var containerName = GetNewContainerName();
            var blobName = GetNewBlobName();
            BlobSasBuilder blobSasBuilder = BuildBlobSasBuilder(
                includeBlob: true,
                includeSnapshot: false,
                includeDelegatedObjectId: false,
                includeRequestHeaders: false,
                includeRequestQueryParameters: false,
                containerName,
                blobName,
                constants);
            var signature = BuildSignature(includeBlob: true, includeSnapshot: false, containerName, blobName, constants);
            string stringToSign = null;

            // Act
            BlobSasQueryParameters sasQueryParameters = blobSasBuilder.ToSasQueryParameters(constants.Sas.SharedKeyCredential, out stringToSign);

            // Assert
            Assert.AreEqual(SasQueryParametersInternals.DefaultSasVersionInternal, sasQueryParameters.Version);
            Assert.IsNull(sasQueryParameters.Services);
            Assert.IsNull(sasQueryParameters.ResourceTypes);
            Assert.AreEqual(constants.Sas.Protocol, sasQueryParameters.Protocol);
            Assert.AreEqual(constants.Sas.StartTime, sasQueryParameters.StartsOn);
            Assert.AreEqual(constants.Sas.ExpiryTime, sasQueryParameters.ExpiresOn);
            Assert.AreEqual(constants.Sas.IPRange, sasQueryParameters.IPRange);
            Assert.AreEqual(constants.Sas.Identifier, sasQueryParameters.Identifier);
            Assert.AreEqual(Constants.Sas.Resource.Blob, sasQueryParameters.Resource);
            Assert.AreEqual(Permissions, sasQueryParameters.Permissions);
            Assert.AreEqual(signature, sasQueryParameters.Signature);
            AssertResponseHeaders(constants, sasQueryParameters);
            Assert.IsNotNull(stringToSign);
        }

        [RecordedTest]
        [ServiceVersion(Min = BlobClientOptions.ServiceVersion.V2026_04_06)]
        public void ToSasQueryParameters_BlobIdentityTest()
        {
            // Arrange
            var constants = TestConstants.Create(this);
            var containerName = GetNewContainerName();
            var blobName = GetNewBlobName();
            BlobSasBuilder blobSasBuilder = BuildBlobSasBuilder(
                includeBlob: true,
                includeSnapshot: false,
                includeDelegatedObjectId: true,
                includeRequestHeaders: true,
                includeRequestQueryParameters: true,
                containerName,
                blobName,
                constants);
            var signature = BuildIdentitySignature(includeBlob: true, includeSnapshot: false, containerName, blobName, constants);

            // Act
            BlobSasQueryParameters sasQueryParameters = blobSasBuilder.ToSasQueryParameters(GetUserDelegationKey(constants), constants.Sas.Account);

            // Assert
            Assert.AreEqual(SasQueryParametersInternals.DefaultSasVersionInternal, sasQueryParameters.Version);
            Assert.IsNull(sasQueryParameters.Services);
            Assert.IsNull(sasQueryParameters.ResourceTypes);
            Assert.AreEqual(constants.Sas.Protocol, sasQueryParameters.Protocol);
            Assert.AreEqual(constants.Sas.StartTime, sasQueryParameters.StartsOn);
            Assert.AreEqual(constants.Sas.ExpiryTime, sasQueryParameters.ExpiresOn);
            Assert.AreEqual(constants.Sas.IPRange, sasQueryParameters.IPRange);
            Assert.AreEqual(String.Empty, sasQueryParameters.Identifier);
            Assert.AreEqual(constants.Sas.KeyObjectId, sasQueryParameters.KeyObjectId);
            Assert.AreEqual(constants.Sas.KeyTenantId, sasQueryParameters.KeyTenantId);
            Assert.AreEqual(constants.Sas.KeyStart, sasQueryParameters.KeyStartsOn);
            Assert.AreEqual(constants.Sas.KeyExpiry, sasQueryParameters.KeyExpiresOn);
            Assert.AreEqual(constants.Sas.KeyService, sasQueryParameters.KeyService);
            Assert.AreEqual(constants.Sas.KeyVersion, sasQueryParameters.KeyVersion);
            Assert.AreEqual(constants.Sas.KeyDelegatedTenantId, sasQueryParameters.KeyDelegatedUserTenantId);
            Assert.AreEqual(Constants.Sas.Resource.Blob, sasQueryParameters.Resource);
            Assert.AreEqual(Permissions, sasQueryParameters.Permissions);
            Assert.AreEqual(constants.Sas.DelegatedObjectId, sasQueryParameters.DelegatedUserObjectId);
            Assert.AreEqual(SasExtensions.ConvertRequestDictToKeyList(constants.Sas.RequestHeaders), sasQueryParameters.RequestHeaders);
            Assert.AreEqual(SasExtensions.ConvertRequestDictToKeyList(constants.Sas.RequestQueryParameters), sasQueryParameters.RequestQueryParameters);
            Assert.AreEqual(signature, sasQueryParameters.Signature);
            AssertResponseHeaders(constants, sasQueryParameters);
        }

        [RecordedTest]
        [ServiceVersion(Min = BlobClientOptions.ServiceVersion.V2026_04_06)]
        public void GenerateUserDelegationSasUri_Blob_PreservesIdentityBindingAndRequestPins()
        {
            // Arrange
            TestConstants constants = TestConstants.Create(this);
            string containerName = GetNewContainerName();
            string blobName = GetNewBlobName();
            Uri blobUri = new BlobUriBuilder(new Uri($"https://{constants.Sas.Account}.blob.core.windows.net"))
            {
                BlobContainerName = containerName,
                BlobName = blobName,
            }.ToUri();
            BlobClient blobClient = InstrumentClient(new BlobClient(blobUri, GetOptions()));
            UserDelegationKey userDelegationKey = GetUserDelegationKey(constants);

            BlobSasBuilder builder = new BlobSasBuilder(BlobSasPermissions.Read, constants.Sas.ExpiryTime)
            {
                BlobContainerName = containerName,
                BlobName = blobName,
                DelegatedUserObjectId = constants.Sas.DelegatedObjectId,        // sduoid
                RequestHeaders = constants.Sas.RequestHeaders,                  // srh
                RequestQueryParameters = constants.Sas.RequestQueryParameters,  // srq
            };

            // Act
            string viaClient = blobClient.GenerateUserDelegationSasUri(builder, userDelegationKey).Query.TrimStart('?');
            string viaDirect = builder.ToSasQueryParameters(userDelegationKey, blobClient.AccountName).ToString();

            // Assert
            StringAssert.Contains(Constants.Sas.Parameters.DelegatedUserObjectId, viaDirect);
            StringAssert.Contains(Constants.Sas.Parameters.RequestHeaders, viaDirect);
            StringAssert.Contains(Constants.Sas.Parameters.RequestQueryParameters, viaDirect);

            StringAssert.Contains(Constants.Sas.Parameters.DelegatedUserObjectId, viaClient);
            StringAssert.Contains(Constants.Sas.Parameters.RequestHeaders, viaClient);
            StringAssert.Contains(Constants.Sas.Parameters.RequestQueryParameters, viaClient);

            Assert.AreEqual(viaDirect, viaClient);
        }

        [RecordedTest]
        [ServiceVersion(Min = BlobClientOptions.ServiceVersion.V2026_04_06)]
        public void GenerateUserDelegationSasUri_Container_PreservesIdentityBindingAndRequestPins()
        {
            // Arrange
            TestConstants constants = TestConstants.Create(this);
            string containerName = GetNewContainerName();
            Uri containerUri = new BlobUriBuilder(new Uri($"https://{constants.Sas.Account}.blob.core.windows.net"))
            {
                BlobContainerName = containerName,
            }.ToUri();
            BlobContainerClient containerClient = InstrumentClient(new BlobContainerClient(containerUri, GetOptions()));
            UserDelegationKey userDelegationKey = GetUserDelegationKey(constants);

            BlobSasBuilder builder = new BlobSasBuilder(BlobContainerSasPermissions.Read, constants.Sas.ExpiryTime)
            {
                BlobContainerName = containerName,
                DelegatedUserObjectId = constants.Sas.DelegatedObjectId,        // sduoid
                RequestHeaders = constants.Sas.RequestHeaders,                  // srh
                RequestQueryParameters = constants.Sas.RequestQueryParameters,  // srq
            };

            // Act
            string viaClient = containerClient.GenerateUserDelegationSasUri(builder, userDelegationKey).Query.TrimStart('?');
            string viaDirect = builder.ToSasQueryParameters(userDelegationKey, containerClient.AccountName).ToString();

            // Assert
            StringAssert.Contains(Constants.Sas.Parameters.DelegatedUserObjectId, viaDirect);
            StringAssert.Contains(Constants.Sas.Parameters.RequestHeaders, viaDirect);
            StringAssert.Contains(Constants.Sas.Parameters.RequestQueryParameters, viaDirect);

            StringAssert.Contains(Constants.Sas.Parameters.DelegatedUserObjectId, viaClient);
            StringAssert.Contains(Constants.Sas.Parameters.RequestHeaders, viaClient);
            StringAssert.Contains(Constants.Sas.Parameters.RequestQueryParameters, viaClient);

            Assert.AreEqual(viaDirect, viaClient);
        }

        [RecordedTest]
        [ServiceVersion(Min = BlobClientOptions.ServiceVersion.V2020_12_06)]
        public void ToSasQueryParameters_SnapshotTest()
        {
            // Arrange
            var constants = TestConstants.Create(this);
            var containerName = GetNewContainerName();
            var blobName = GetNewBlobName();
            BlobSasBuilder blobSasBuilder = BuildBlobSasBuilder(
                includeBlob: true,
                includeSnapshot: true,
                includeDelegatedObjectId: false,
                includeRequestHeaders: false,
                includeRequestQueryParameters: false,
                containerName,
                blobName,
                constants);
            var signature = BuildSignature(includeBlob: true, includeSnapshot: true, containerName, blobName, constants);

            // Act
            BlobSasQueryParameters sasQueryParameters = blobSasBuilder.ToSasQueryParameters(constants.Sas.SharedKeyCredential);

            // Assert
            Assert.AreEqual(SasQueryParametersInternals.DefaultSasVersionInternal, sasQueryParameters.Version);
            Assert.IsNull(sasQueryParameters.Services);
            Assert.IsNull(sasQueryParameters.ResourceTypes);
            Assert.AreEqual(constants.Sas.Protocol, sasQueryParameters.Protocol);
            Assert.AreEqual(constants.Sas.StartTime, sasQueryParameters.StartsOn);
            Assert.AreEqual(constants.Sas.ExpiryTime, sasQueryParameters.ExpiresOn);
            Assert.AreEqual(constants.Sas.IPRange, sasQueryParameters.IPRange);
            Assert.AreEqual(constants.Sas.Identifier, sasQueryParameters.Identifier);
            Assert.AreEqual(Constants.Sas.Resource.BlobSnapshot, sasQueryParameters.Resource);
            Assert.AreEqual(Permissions, sasQueryParameters.Permissions);
            Assert.AreEqual(signature, sasQueryParameters.Signature);
            AssertResponseHeaders(constants, sasQueryParameters);
        }

        [RecordedTest]
        [ServiceVersion(Min = BlobClientOptions.ServiceVersion.V2026_04_06)]
        public void ToSasQueryParameters_SnapshotIdentityTest()
        {
            // Arrange
            var constants = TestConstants.Create(this);
            var containerName = GetNewContainerName();
            var blobName = GetNewBlobName();
            BlobSasBuilder blobSasBuilder = BuildBlobSasBuilder(
                includeBlob: true,
                includeSnapshot: true,
                includeDelegatedObjectId: true,
                includeRequestHeaders: true,
                includeRequestQueryParameters: true,
                containerName,
                blobName,
                constants);
            string signature = BuildIdentitySignature(
                includeBlob: true,
                includeSnapshot: true,
                containerName,
                blobName,
                constants);

            // Act
            BlobSasQueryParameters sasQueryParameters = blobSasBuilder.ToSasQueryParameters(GetUserDelegationKey(constants), constants.Sas.Account);

            // Assert
            Assert.AreEqual(SasQueryParametersInternals.DefaultSasVersionInternal, sasQueryParameters.Version);
            Assert.IsNull(sasQueryParameters.Services);
            Assert.IsNull(sasQueryParameters.ResourceTypes);
            Assert.AreEqual(constants.Sas.Protocol, sasQueryParameters.Protocol);
            Assert.AreEqual(constants.Sas.StartTime, sasQueryParameters.StartsOn);
            Assert.AreEqual(constants.Sas.ExpiryTime, sasQueryParameters.ExpiresOn);
            Assert.AreEqual(constants.Sas.IPRange, sasQueryParameters.IPRange);
            Assert.AreEqual(String.Empty, sasQueryParameters.Identifier);
            Assert.AreEqual(constants.Sas.KeyObjectId, sasQueryParameters.KeyObjectId);
            Assert.AreEqual(constants.Sas.KeyTenantId, sasQueryParameters.KeyTenantId);
            Assert.AreEqual(constants.Sas.KeyStart, sasQueryParameters.KeyStartsOn);
            Assert.AreEqual(constants.Sas.KeyExpiry, sasQueryParameters.KeyExpiresOn);
            Assert.AreEqual(constants.Sas.KeyService, sasQueryParameters.KeyService);
            Assert.AreEqual(constants.Sas.KeyVersion, sasQueryParameters.KeyVersion);
            Assert.AreEqual(constants.Sas.KeyDelegatedTenantId, sasQueryParameters.KeyDelegatedUserTenantId);
            Assert.AreEqual(Constants.Sas.Resource.BlobSnapshot, sasQueryParameters.Resource);
            Assert.AreEqual(Permissions, sasQueryParameters.Permissions);
            Assert.AreEqual(constants.Sas.DelegatedObjectId, sasQueryParameters.DelegatedUserObjectId);
            Assert.AreEqual(SasExtensions.ConvertRequestDictToKeyList(constants.Sas.RequestHeaders), sasQueryParameters.RequestHeaders);
            Assert.AreEqual(SasExtensions.ConvertRequestDictToKeyList(constants.Sas.RequestQueryParameters), sasQueryParameters.RequestQueryParameters);
            Assert.AreEqual(signature, sasQueryParameters.Signature);
            AssertResponseHeaders(constants, sasQueryParameters);
        }

        [RecordedTest]
        public void ToSasQueryParameters_NullSharedKeyCredentialTest()
        {
            // Arrange
            var constants = TestConstants.Create(this);
            var containerName = GetNewContainerName();
            var blobName = GetNewBlobName();
            BlobSasBuilder blobSasBuilder = BuildBlobSasBuilder(
                includeBlob: true,
                includeSnapshot: true,
                includeDelegatedObjectId: false,
                includeRequestHeaders: false,
                includeRequestQueryParameters: false,
                containerName,
                blobName,
                constants);

            // Act
            Assert.Throws<ArgumentNullException>(() => blobSasBuilder.ToSasQueryParameters(null), "sharedKeyCredential");
        }

        [RecordedTest]
        public void ToSasQueryParameters_IdentifierTest()
        {
            // Arrange
            TestConstants constants = TestConstants.Create(this);
            string containerName = GetNewContainerName();
            string resource = "c";
            BlobSasBuilder sasBuilder = new BlobSasBuilder()
            {
                Identifier = constants.Sas.Identifier,
                BlobContainerName = containerName,
                Protocol = SasProtocol.Https,
                Resource = resource,
            };

            // Act
            BlobSasQueryParameters sasQueryParameters = sasBuilder.ToSasQueryParameters(constants.Sas.SharedKeyCredential);

            // Assert
            Assert.AreEqual(constants.Sas.Identifier, sasQueryParameters.Identifier);
            Assert.AreEqual(SasProtocol.Https, sasQueryParameters.Protocol);
            Assert.AreEqual(resource, sasQueryParameters.Resource);
        }

        [RecordedTest]
        [ServiceVersion(Min = BlobClientOptions.ServiceVersion.V2020_10_02)]
        [TestCase("IFTPUCALYXDWR")]
        [TestCase("rwdxylacuptfi")]
        public async Task AccountPermissionsRawPermissions(string permissionsString)
        {
            // Arrange
            await using DisposingContainer test = await GetTestContainerAsync();

            AccountSasBuilder accountSasBuilder = new AccountSasBuilder
            {
                StartsOn = Recording.UtcNow.AddHours(-1),
                ExpiresOn = Recording.UtcNow.AddHours(1),
                Services = AccountSasServices.Blobs,
                ResourceTypes = AccountSasResourceTypes.All
            };

            accountSasBuilder.SetPermissions(permissionsString);

            Assert.AreEqual("rwdxylacuptfi", accountSasBuilder.Permissions);

            StorageSharedKeyCredential sharedKeyCredential = new StorageSharedKeyCredential(TestConfigDefault.AccountName, TestConfigDefault.AccountKey);

            Uri uri = new Uri($"{test.Container.Uri}?{accountSasBuilder.ToSasQueryParameters(sharedKeyCredential)}");

            BlobContainerClient sasContainerClient = new BlobContainerClient(uri, GetOptions());

            // Act
            await sasContainerClient.GetPropertiesAsync();
        }

        [RecordedTest]
        public async Task AccountPermissionsRawPermissions_InvalidPermission()
        {
            // Arrange
            await using DisposingContainer test = await GetTestContainerAsync();

            AccountSasBuilder accountSasBuilder = new AccountSasBuilder
            {
                StartsOn = Recording.UtcNow.AddHours(-1),
                ExpiresOn = Recording.UtcNow.AddHours(1),
                Services = AccountSasServices.Blobs,
                ResourceTypes = AccountSasResourceTypes.All
            };

            // Act
            TestHelper.AssertExpectedException(
                () => accountSasBuilder.SetPermissions("werteyfg"),
                new ArgumentException("e is not a valid SAS permission"));
        }

        [RecordedTest]
        [ServiceVersion(Min = BlobClientOptions.ServiceVersion.V2020_10_02)]
        [TestCase("IEMFTLYXDWCAR")]
        [TestCase("racwdxyltfmei")]
        public async Task ContainerPermissionsRawPermissions(string permissionsString)
        {
            // Arrange
            await using DisposingContainer test = await GetTestContainerAsync();

            BlobSasBuilder blobSasBuilder = new BlobSasBuilder
            {
                StartsOn = Recording.UtcNow.AddHours(-1),
                ExpiresOn = Recording.UtcNow.AddHours(1),
                BlobContainerName = test.Container.Name
            };

            blobSasBuilder.SetPermissions(
                rawPermissions: permissionsString,
                normalize: true);

            Assert.AreEqual("racwdxyltfmei", blobSasBuilder.Permissions);

            StorageSharedKeyCredential sharedKeyCredential = new StorageSharedKeyCredential(TestConfigDefault.AccountName, TestConfigDefault.AccountKey);

            BlobUriBuilder blobUriBuilder = new BlobUriBuilder(test.Container.Uri)
            {
                Sas = blobSasBuilder.ToSasQueryParameters(sharedKeyCredential)
            };

            BlobContainerClient sasContainerClient = new BlobContainerClient(blobUriBuilder.ToUri(), GetOptions());

            // Act
            await foreach (BlobItem blobItem in sasContainerClient.GetBlobsAsync())
            {
                // Just make sure the call succeeds.
            }
        }

        [RecordedTest]
        public async Task ContainerPermissionsRawPermissions_Invalid()
        {
            // Arrange
            await using DisposingContainer test = await GetTestContainerAsync();

            BlobSasBuilder blobSasBuilder = new BlobSasBuilder
            {
                StartsOn = Recording.UtcNow.AddHours(-1),
                ExpiresOn = Recording.UtcNow.AddHours(1),
                BlobContainerName = test.Container.Name
            };

            // Act
            TestHelper.AssertExpectedException(
                () => blobSasBuilder.SetPermissions(
                    rawPermissions: "ptsdfsd",
                    normalize: true),
                new ArgumentException("s is not a valid SAS permission"));
        }

        [RecordedTest]
        [ServiceVersion(Min = BlobClientOptions.ServiceVersion.V2020_02_10)]
        [TestCase(BlobSasPermissions.Read)]
        [TestCase(BlobSasPermissions.Read | BlobSasPermissions.Write | BlobSasPermissions.List)]
        [TestCase(BlobSasPermissions.All)]
        public async Task SetPermissions_BlobSasPermissions(BlobSasPermissions permissions)
        {
            // Arrange
            await using DisposingContainer test = await GetTestContainerAsync();
            BlobBaseClient blob = await GetNewBlobClient(test.Container);

            BlobSasBuilder blobSasBuilder = new BlobSasBuilder
            {
                StartsOn = Recording.UtcNow.AddHours(-1),
                ExpiresOn = Recording.UtcNow.AddHours(1),
                BlobContainerName = test.Container.Name,
                BlobName = blob.Name
            };
            blobSasBuilder.SetPermissions(permissions);

            StorageSharedKeyCredential sharedKeyCredential = new StorageSharedKeyCredential(TestConfigDefault.AccountName, TestConfigDefault.AccountKey);

            BlobUriBuilder blobUriBuilder = new BlobUriBuilder(blob.Uri)
            {
                Sas = blobSasBuilder.ToSasQueryParameters(sharedKeyCredential)
            };

            BlobBaseClient sasBlobClient = InstrumentClient(new BlobBaseClient(blobUriBuilder.ToUri(), GetOptions()));

            // Act
            await sasBlobClient.ExistsAsync();
        }

        [RecordedTest]
        [ServiceVersion(Min = BlobClientOptions.ServiceVersion.V2020_02_10)]
        [TestCase(BlobContainerSasPermissions.List)]
        [TestCase(BlobContainerSasPermissions.Read | BlobContainerSasPermissions.List)]
        [TestCase(BlobContainerSasPermissions.Move | BlobContainerSasPermissions.Execute | BlobContainerSasPermissions.List)]
        [TestCase(BlobContainerSasPermissions.All)]
        public async Task SetPermissions_BlobContainerSasPermissions(BlobContainerSasPermissions permissions)
        {
            // Arrange
            await using DisposingContainer test = await GetTestContainerAsync();

            BlobSasBuilder blobSasBuilder = new BlobSasBuilder
            {
                StartsOn = Recording.UtcNow.AddHours(-1),
                ExpiresOn = Recording.UtcNow.AddHours(1),
                BlobContainerName = test.Container.Name
            };

            blobSasBuilder.SetPermissions(permissions);

            StorageSharedKeyCredential sharedKeyCredential = new StorageSharedKeyCredential(TestConfigDefault.AccountName, TestConfigDefault.AccountKey);

            BlobUriBuilder blobUriBuilder = new BlobUriBuilder(test.Container.Uri)
            {
                Sas = blobSasBuilder.ToSasQueryParameters(sharedKeyCredential)
            };

            BlobContainerClient sasContainerClient = new BlobContainerClient(blobUriBuilder.ToUri(), GetOptions());

            // Act
            await foreach (BlobItem blobItem in sasContainerClient.GetBlobsAsync())
            {
                // Just make sure the call succeeds.
            }
        }

        private BlobSasBuilder BuildBlobSasBuilder(
            bool includeBlob,
            bool includeSnapshot,
            bool includeDelegatedObjectId,
            bool includeRequestHeaders,
            bool includeRequestQueryParameters,
            string containerName,
            string blobName,
            TestConstants constants,
            bool? isDirectory = default)
        {
            var builder = new BlobSasBuilder
            {
                Version = null,
                Protocol = constants.Sas.Protocol,
                StartsOn = constants.Sas.StartTime,
                ExpiresOn = constants.Sas.ExpiryTime,
                IPRange = constants.Sas.IPRange,
                Identifier = constants.Sas.Identifier,
                BlobContainerName = containerName,
                BlobName = includeBlob ? blobName : null,
                Snapshot = includeSnapshot ? Snapshot : null,
                CacheControl = constants.Sas.CacheControl,
                ContentDisposition = constants.Sas.ContentDisposition,
                ContentEncoding = constants.Sas.ContentEncoding,
                ContentLanguage = constants.Sas.ContentLanguage,
                ContentType = constants.Sas.ContentType,
                EncryptionScope = constants.Sas.EncryptionScope,
                IsDirectory = isDirectory
            };

            if (includeDelegatedObjectId)
            {
                builder.DelegatedUserObjectId = constants.Sas.DelegatedObjectId;
            }
            if (includeRequestHeaders)
            {
                builder.RequestHeaders = constants.Sas.RequestHeaders;
            }
            if (includeRequestQueryParameters)
            {
                builder.RequestQueryParameters = constants.Sas.RequestQueryParameters;
            }

            builder.SetPermissions(BlobAccountSasPermissions.Read | BlobAccountSasPermissions.Write | BlobAccountSasPermissions.Delete);
            return builder;
        }

        [RecordedTest]
        [ServiceVersion(Min = BlobClientOptions.ServiceVersion.V2020_02_10)]
        public async Task BlobSasBuilder_PreauthorizedAgentObjectId()
        {
            // Arrange
            BlobServiceClient oauthService = GetServiceClient_OAuth();
            string containerName = GetNewContainerName();
            string preauthorizedAgentGuid = Recording.Random.NewGuid().ToString();

            await using DisposingContainer test = await GetTestContainerAsync(service: oauthService, containerName: containerName);

            // Arrange
            BlobGetUserDelegationKeyOptions getUserDelegationKeyOptions = new BlobGetUserDelegationKeyOptions(expiresOn: Recording.UtcNow.AddHours(1));
            Response<UserDelegationKey> userDelegationKey = await oauthService.GetUserDelegationKeyAsync(
                options: getUserDelegationKeyOptions);

            BlobSasBuilder BlobSasBuilder = new BlobSasBuilder
            {
                StartsOn = Recording.UtcNow.AddHours(-1),
                ExpiresOn = Recording.UtcNow.AddHours(1),
                BlobContainerName = containerName,
                PreauthorizedAgentObjectId = preauthorizedAgentGuid
            };
            BlobSasBuilder.SetPermissions(BlobSasPermissions.All);

            BlobUriBuilder BlobUriBuilder = new BlobUriBuilder(test.Container.Uri)
            {
                Sas = BlobSasBuilder.ToSasQueryParameters(userDelegationKey, test.Container.AccountName)
            };

            BlobContainerClient containerClient = InstrumentClient(new BlobContainerClient(BlobUriBuilder.ToUri(), GetOptions()));

            // Act
            BlobClient blobClient = containerClient.GetBlobClient(GetNewBlobName());
            await blobClient.UploadAsync(new MemoryStream());
            await blobClient.ExistsAsync();
        }

        [RecordedTest]
        [ServiceVersion(Min = BlobClientOptions.ServiceVersion.V2020_02_10)]
        public async Task BlobSasBuilder_CorrelationId()
        {
            // Arrange
            BlobServiceClient oauthService = GetServiceClient_OAuth();
            string containerName = GetNewContainerName();

            await using DisposingContainer test = await GetTestContainerAsync(service: oauthService, containerName: containerName);

            // Arrange
            BlobGetUserDelegationKeyOptions getUserDelegationKeyOptions = new BlobGetUserDelegationKeyOptions(expiresOn: Recording.UtcNow.AddHours(1));
            Response<UserDelegationKey> userDelegationKey = await oauthService.GetUserDelegationKeyAsync(
                options: getUserDelegationKeyOptions);

            BlobSasBuilder blobSasBuilder = new BlobSasBuilder
            {
                StartsOn = Recording.UtcNow.AddHours(-1),
                ExpiresOn = Recording.UtcNow.AddHours(1),
                BlobContainerName = containerName,
                CorrelationId = Recording.Random.NewGuid().ToString()
            };

            blobSasBuilder.SetPermissions(BlobSasPermissions.All);

            BlobUriBuilder blobUriBuilder = new BlobUriBuilder(test.Container.Uri)
            {
                Sas = blobSasBuilder.ToSasQueryParameters(userDelegationKey, test.Container.AccountName)
            };

            BlobContainerClient containerClient = InstrumentClient(new BlobContainerClient(blobUriBuilder.ToUri(), GetOptions()));

            // Act
            await foreach (BlobItem pathItem in containerClient.GetBlobsAsync())
            {
                // Just make sure the call succeeds.
            }
        }

        [RecordedTest]
        public async Task SasCredentialRequiresUriWithoutSasError_RedactedSasUri()
        {
            // Arrange
            BlobServiceClient oauthService = GetServiceClient_OAuth();
            string containerName = GetNewContainerName();

            await using DisposingContainer test = await GetTestContainerAsync(service: oauthService, containerName: containerName);

            BlobGetUserDelegationKeyOptions getUserDelegationKeyOptions = new BlobGetUserDelegationKeyOptions(expiresOn: Recording.UtcNow.AddHours(1))
            {
                StartsOn = Recording.UtcNow.AddHours(-1)
            };
            Response<UserDelegationKey> userDelegationKey = await oauthService.GetUserDelegationKeyAsync(
                options: getUserDelegationKeyOptions);

            BlobSasBuilder blobSasBuilder = new BlobSasBuilder
            {
                StartsOn = Recording.UtcNow.AddHours(-1),
                ExpiresOn = Recording.UtcNow.AddHours(1),
                BlobContainerName = containerName,
            };

            blobSasBuilder.SetPermissions(BlobSasPermissions.All);

            BlobUriBuilder blobUriBuilder = new BlobUriBuilder(test.Container.Uri)
            {
                Sas = blobSasBuilder.ToSasQueryParameters(userDelegationKey, test.Container.AccountName)
            };

            Uri sasUri = blobUriBuilder.ToUri();

            UriBuilder uriBuilder = new UriBuilder(sasUri);
            uriBuilder.Query = "[REDACTED]";
            string redactedUri = uriBuilder.Uri.ToString();

            ArgumentException ex = Errors.SasCredentialRequiresUriWithoutSas<BlobUriBuilder>(sasUri);

            // Assert
            Assert.IsTrue(ex.Message.Contains(redactedUri));
            Assert.IsFalse(ex.Message.Contains("st="));
            Assert.IsFalse(ex.Message.Contains("se="));
            Assert.IsFalse(ex.Message.Contains("sig="));
        }

        private string BuildSignature(bool includeBlob, bool includeSnapshot, string containerName, string blobName, TestConstants constants, bool includeDirectory = false)
        {
            var canonicalName = includeBlob ? $"/blob/{constants.Sas.Account}/{containerName}/{blobName}"
                : $"/blob/{constants.Sas.Account}/{containerName}";

            var resource = Constants.Sas.Resource.Container;

            if (includeDirectory)
            {
                resource = Constants.Sas.Resource.Directory;
            }
            else if (includeBlob && includeSnapshot)
            {
                resource = Constants.Sas.Resource.BlobSnapshot;
            }
            else if (includeBlob)
            {
                resource = Constants.Sas.Resource.Blob;
            }

            var stringToSign = String.Join("\n",
                Permissions,
                SasExtensions.FormatTimesForSasSigning(constants.Sas.StartTime),
                SasExtensions.FormatTimesForSasSigning(constants.Sas.ExpiryTime),
                canonicalName,
                constants.Sas.Identifier,
                constants.Sas.IPRange.ToString(),
                SasExtensions.ToProtocolString(constants.Sas.Protocol),
                SasQueryParametersInternals.DefaultSasVersionInternal,
                resource,
                includeSnapshot ? Snapshot : null,
                constants.Sas.EncryptionScope,
                constants.Sas.CacheControl,
                constants.Sas.ContentDisposition,
                constants.Sas.ContentEncoding,
                constants.Sas.ContentLanguage,
                constants.Sas.ContentType);

            return StorageSharedKeyCredentialInternals.ComputeSasSignature(constants.Sas.SharedKeyCredential, stringToSign);
        }

        private string BuildIdentitySignature(
            bool includeBlob,
            bool includeSnapshot,
            string containerName,
            string blobName,
            TestConstants constants,
            bool includeDirectory = false)
        {
            var canonicalName = includeBlob ? $"/blob/{constants.Sas.Account}/{containerName}/{blobName}"
                : $"/blob/{constants.Sas.Account}/{containerName}";

            var resource = Constants.Sas.Resource.Container;

            if (includeDirectory)
            {
                resource = Constants.Sas.Resource.Directory;
            }
            else if (includeBlob && includeSnapshot)
            {
                resource = Constants.Sas.Resource.BlobSnapshot;
            }
            else if (includeBlob)
            {
                resource = Constants.Sas.Resource.Blob;
            }

            var stringToSign = String.Join("\n",
                Permissions,
                SasExtensions.FormatTimesForSasSigning(constants.Sas.StartTime),
                SasExtensions.FormatTimesForSasSigning(constants.Sas.ExpiryTime),
                canonicalName,
                constants.Sas.KeyObjectId,
                constants.Sas.KeyTenantId,
                SasExtensions.FormatTimesForSasSigning(constants.Sas.KeyStart),
                SasExtensions.FormatTimesForSasSigning(constants.Sas.KeyExpiry),
                constants.Sas.KeyService,
                constants.Sas.KeyVersion,
                null,
                null,
                null,
                constants.Sas.KeyDelegatedTenantId,
                constants.Sas.DelegatedObjectId,
                constants.Sas.IPRange.ToString(),
                SasExtensions.ToProtocolString(constants.Sas.Protocol),
                SasQueryParametersInternals.DefaultSasVersionInternal,
                resource,
                includeSnapshot ? Snapshot : null,
                constants.Sas.EncryptionScope,
                SasExtensions.FormatRequestHeadersForSasSigning(constants.Sas.RequestHeaders),
                SasExtensions.FormatRequestQueryParametersForSasSigning(constants.Sas.RequestQueryParameters),
                constants.Sas.CacheControl,
                constants.Sas.ContentDisposition,
                constants.Sas.ContentEncoding,
                constants.Sas.ContentLanguage,
                constants.Sas.ContentType);

            return ComputeHMACSHA256(constants.Sas.KeyValue, stringToSign);
        }

        private string ComputeHMACSHA256(string userDelegationKeyValue, string message) =>
            Convert.ToBase64String(
                new HMACSHA256(
                    Convert.FromBase64String(userDelegationKeyValue))
                .ComputeHash(Encoding.UTF8.GetBytes(message)));
    }
}
