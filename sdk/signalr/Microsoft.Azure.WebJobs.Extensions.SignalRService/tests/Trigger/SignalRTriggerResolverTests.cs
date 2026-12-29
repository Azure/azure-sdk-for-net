// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Azure.WebJobs.Extensions.SignalRService;
using Microsoft.Extensions.Options;
using Moq;
using SignalRServiceExtension.Tests.Utils;
using Xunit;

namespace SignalRServiceExtension.Tests.Trigger
{
    public class SignalRTriggerResolverTests
    {
        public static IEnumerable<object[]> SignatureTestData()
        {
            var connectionId = "Z4g9Q2mK8vLp1xR7tYw3nB6cDfHj_02";
            var accessKeys = CreateOptions(new string[] { "7aab239577fd4f24bc919802fb629f5f", "a5f2815d0d0c4b00bd27e832432f91ab" });
            var wrongAccessKeys = CreateOptions(new string[] { Guid.NewGuid().ToString() });

            var signatures = new string[]
            {
                "sha256=a2c3fe17f7b6685aa7502c26a2f423fb7327c0bc2cdef3e57db44f130712db3a",
                "sha256=8098a2453ba2c095a032423897370b02b35ab5536c996f24fa6fce5b63ad2701"
            };

            var req = TestHelpers.CreateHttpRequestMessage(string.Empty, string.Empty, string.Empty, connectionId,
                signatures: signatures);
            yield return new object[] { req, accessKeys, true };
            yield return new object[] { req, accessKeys, true };
            yield return new object[] { req, wrongAccessKeys, false };

            req = TestHelpers.CreateHttpRequestMessage(string.Empty, string.Empty, string.Empty, connectionId);
            yield return new object[] { req, accessKeys, false };

            req = TestHelpers.CreateHttpRequestMessage(string.Empty, string.Empty, string.Empty, connectionId, signatures: new string[0]);
            yield return new object[] { req, accessKeys, false };
        }

        [Theory]
        [MemberData(nameof(SignatureTestData))]
        internal void SignatureTest(HttpRequestMessage request, IOptionsMonitor<SignatureValidationOptions> signatureValidationOptions, bool validate)
        {
            var resolver = new SignalRRequestResolver();
            Assert.Equal(validate, resolver.ValidateSignature(request, signatureValidationOptions));
        }

        [Theory]
        [InlineData("Z4g9Q2mK8vLp1xR7tYw3nB6cDfHj_02", true)]
        [InlineData("_-0123456789abcdefghijABCDEFG02", true)]
        [InlineData("0123456789abcdefghij_A", true)]
        [InlineData("_-0123456789azAZ_-0199", true)]
        [InlineData("0123456789abcdefghij02", true)]
        [InlineData("a.b", false)]
        [InlineData("abc_123-XYZ.def_456-UVW", false)]
        [InlineData("0123456789.bcdefghij_A", false)]
        [InlineData("Z4g9Q2mK8v.p1xR7tYw3nB6cDfHj_02", false)]
        [InlineData("Z4g9Q2mK8vLp1xR7tYw3nB6cDfHj_01", false)]
        [InlineData("Z4g9Q2mK8vLp1xR7tYw3nB6cDfHj_00", false)]
        [InlineData("02g9Q2mK8vLp1xR7tYw3nB6cDfHj_ab", false)]
        [InlineData("", false)]
        [InlineData("0123456789abcdefghij_", false)]
        [InlineData("0123456789abcdefghij_AB", false)]
        [InlineData("Z4g9Q2mK8vLp1xR7tYw3nB6cDfHj02", false)]
        [InlineData("Z4g9Q2mK8vLp1xR7tYw3nB6cDfHj__02", false)]
        [InlineData("0f9c97a2f0bf4706afe87a14e0797b11", false)]
        [InlineData("0123456789 bcdefghij_A", false)]
        [InlineData("Z4g9Q2mK8v p1xR7tYw3nB6cDfHj_02", false)]
        [InlineData("0123456789/bcdefghij_A", false)]
        [InlineData("Z4g9Q2mK8v/p1xR7tYw3nB6cDfHj_02", false)]
        [InlineData("0123456789+bcdefghij_A", false)]
        [InlineData("Z4g9Q2mK8v+p1xR7tYw3nB6cDfHj_02", false)]
        [InlineData("0123456789=bcdefghij_A", false)]
        [InlineData("Z4g9Q2mK8v=p1xR7tYw3nB6cDfHj_02", false)]
        [InlineData("0123456789\nbcdefghij_A", false)]
        [InlineData("Z4g9Q2mK8v\np1xR7tYw3nB6cDfHj_02", false)]
        [InlineData("0123456789\u00e9bcdefghij_A", false)]
        [InlineData("Z4g9Q2mK8v\u00e9p1xR7tYw3nB6cDfHj_02", false)]
        public void ValidateSignatureValidatesConnectionId(string connectionId, bool expected)
        {
            const string accessKey = "test-access-key";
            var options = CreateOptions(new[] { accessKey });
            var signature = ComputeSignature(accessKey, connectionId);

            using var request = new HttpRequestMessage(HttpMethod.Post, "http://localhost");
            request.Headers.TryAddWithoutValidation(Constants.AsrsConnectionIdHeader, connectionId);
            request.Headers.TryAddWithoutValidation(Constants.AsrsSignature, signature);

            var resolver = new SignalRRequestResolver();
            Assert.Equal(expected, resolver.ValidateSignature(request, options));
            Assert.Equal(expected, SignalRRequestResolver.IsValidConnectionId(connectionId));
        }

        [Fact]
        public void IsValidConnectionIdRejectsNull()
        {
            Assert.False(SignalRRequestResolver.IsValidConnectionId(null));
        }

        [Fact]
        public void ValidateSignatureRejectsMissingConnectionIdHeader()
        {
            const string accessKey = "test-access-key";
            var options = CreateOptions(new[] { accessKey });
            var resolver = new SignalRRequestResolver();

            using var request = new HttpRequestMessage(HttpMethod.Post, "http://localhost");
            request.Headers.TryAddWithoutValidation(Constants.AsrsSignature, ComputeSignature(accessKey, string.Empty));

            Assert.False(resolver.ValidateSignature(request, options));
        }

        [Theory]
        [InlineData("Z4g9Q2mK8vLp1xR7tYw3nB6cDfHj_02", "0123456789abcdefghij_A")]
        [InlineData("Z4g9Q2mK8vLp1xR7tYw3nB6cDfHj_02", "Z4g9Q2mK8vLp1xR7tYw3nB6cDfHj_02")]
        public void ValidateSignatureRejectsMultipleConnectionIdHeaders(string firstId, string secondId)
        {
            const string accessKey = "test-access-key";
            var options = CreateOptions(new[] { accessKey });
            var resolver = new SignalRRequestResolver();

            using var request = new HttpRequestMessage(HttpMethod.Post, "http://localhost");
            request.Headers.TryAddWithoutValidation(Constants.AsrsConnectionIdHeader, new[] { firstId, secondId });
            request.Headers.TryAddWithoutValidation(
                Constants.AsrsSignature,
                string.Join(",", ComputeSignature(accessKey, firstId), ComputeSignature(accessKey, secondId)));

            Assert.False(resolver.ValidateSignature(request, options));
        }

        private static string ComputeSignature(string accessKey, string connectionId)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(accessKey));
            var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(connectionId ?? string.Empty));
            return "sha256=" + BitConverter.ToString(hashBytes).Replace("-", "");
        }

        internal static IOptionsMonitor<SignatureValidationOptions> CreateOptions(string[] accessKeys, bool requireSignatureValidation = true)
        {
            var options = new SignatureValidationOptions() { RequireSignatureValidation = requireSignatureValidation };
            options.AccessKeys.AddRange(accessKeys ?? Array.Empty<string>());
            return Mock.Of<IOptionsMonitor<SignatureValidationOptions>>(o => o.CurrentValue == options);
        }
    }
}