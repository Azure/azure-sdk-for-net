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
            var connectionId = "0f9c97a2f0bf4706afe87a14e0797b11";
            var accessKeys = CreateOptions(new string[] { "7aab239577fd4f24bc919802fb629f5f", "a5f2815d0d0c4b00bd27e832432f91ab" });
            var wrongAccessKeys = CreateOptions(new string[] { Guid.NewGuid().ToString() });

            var signatures = new string[]
            {
                "sha256=7767effcb3946f3e1de039df4b986ef02c110b1469d02c0a06f41b3b727ab561",
                "sha256=d4aefb65547a00a9881fa8ac8bd03d0faf77af9da5205d45c6e57cbda4377760"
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
        [InlineData("connectionId", true)]
        [InlineData("Z4g9Q2mK8vLp1xR7tYw3nB6cDfHj_02", true)]
        [InlineData("0123456789abcdefghij_A", true)]
        [InlineData("_-0123456789azAZ", true)]
        [InlineData("", false)]
        [InlineData("a.b", false)]
        [InlineData("abc_123-XYZ.def_456-UVW", false)]
        [InlineData("a b", false)]
        [InlineData("a/b", false)]
        [InlineData("a+b", false)]
        [InlineData("a=b", false)]
        [InlineData("a\nb", false)]
        [InlineData("a\u00e9b", false)]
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