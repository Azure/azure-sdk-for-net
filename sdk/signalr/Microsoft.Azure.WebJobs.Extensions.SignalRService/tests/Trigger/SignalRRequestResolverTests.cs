// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;

using Microsoft.Extensions.Options;
using Moq;
using SignalRServiceExtension.Tests.Utils;
using Xunit;

namespace Microsoft.Azure.WebJobs.Extensions.SignalRService.Tests
{
    public class SignalRRequestResolverTests
    {
        [Fact]
        public void ValidateSignatureWithAadAccessKeyFact()
        {
            var resolver = new SignalRRequestResolver();
            Assert.True(resolver.ValidateSignature(new(), Mock.Of<IOptionsMonitor<SignatureValidationOptions>>(o => o.CurrentValue.RequireSignatureValidation == false)));
        }

        [Fact]
        public void InvocationContextWithoutEncodingUsesLegacyClaims()
        {
            using var request = TestHelpers.CreateHttpRequestMessage("hub", "messages", "event", "connection");
            request.Headers.Add(Constants.AsrsUserClaims, "literal%2C: %2C %3A%20 +, name: Alice Smith, role: reader, role: writer");

            Assert.True(new SignalRRequestResolver().TryGetInvocationContext(request, out var context));
            Assert.Equal("%2C %3A%20 +", context.Claims["literal%2C"]);
            Assert.Equal("Alice Smith", context.Claims["name"]);
            Assert.Equal("reader", context.Claims["role"]);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("claims=v01")]
        public void InvocationContextWithoutClaimsIsUnchanged(string encoding)
        {
            using var request = TestHelpers.CreateHttpRequestMessage("hub", "messages", "event", "connection");
            if (encoding != null)
            {
                request.Headers.Add("X-ASRS-Header-Encoding", encoding);
            }

            Assert.True(new SignalRRequestResolver().TryGetInvocationContext(request, out var context));
            Assert.Null(context.Claims);
        }

        [Theory]
        [InlineData("claims=v01")]
        [InlineData("claims=v01; a=b;c=d")]
        [InlineData("a=b; claims=v01; c=d")]
        [InlineData("a=b;c=d;claims=v01")]
        [InlineData("claims = v01 \t; a=b;c=d")]
        [InlineData("claims=v01;len=11")]
        [InlineData("claims=v01; claims=v01")]
        [InlineData("claims=v01; a=b; claims=v02")]
        [InlineData("claims=v02; claims=v01; claims=v01")]
        [InlineData("claims=v01; claims")]
        [InlineData("a=\"b;c\"; claims=v01")]
        public void InvocationContextWithV01DecodesClaimsOnce(string encoding)
        {
            using var request = TestHelpers.CreateHttpRequestMessage("hub", "messages", "event", "connection");
            request.Headers.Add("X-ASRS-Header-Encoding", encoding);
            request.Headers.Add(Constants.AsrsUserClaims, "label: a%2Cb%252C, name: %20Alice%20Smith%20, plus: a%2Bb, empty:, : value, role: reader, role: writer, custom%3A%20type: %E4%B8%AD%F0%9F%99%82%2C%252C");

            Assert.True(new SignalRRequestResolver().TryGetInvocationContext(request, out var context));
            Assert.Equal("a,b%2C", context.Claims["label"]);
            Assert.Equal(" Alice Smith ", context.Claims["name"]);
            Assert.Equal("a+b", context.Claims["plus"]);
            Assert.Equal("", context.Claims["empty"]);
            Assert.Equal("value", context.Claims[""]);
            Assert.Equal("reader", context.Claims["role"]);
            Assert.Equal("中🙂,%2C", context.Claims["custom: type"]);
        }

        public static IEnumerable<object[]> InvalidEncodedClaimHeaders()
        {
            yield return new object[] { new[] { "claims=v02" }, new[] { "name: value" } };
            yield return new object[] { new[] { "Claims=v01" }, new[] { "name: value" } };
            yield return new object[] { new[] { "claims=V01" }, new[] { "name: value" } };
            yield return new object[] { new[] { "v=01" }, new[] { "name: value" } };
            yield return new object[] { new[] { "claims=v02; a=b;c=d" }, new[] { "name: value" } };
            yield return new object[] { new[] { "claims=; a=b" }, new[] { "name: value" } };
            yield return new object[] { new[] { "a=b;c=d" }, new[] { "name: value" } };
            yield return new object[] { new[] { "a=\"b; claims=v01; c\"" }, new[] { "name: value" } };
            yield return new object[] { new[] { "" }, new[] { "name: value" } };
            yield return new object[] { new[] { "claims=v01", "claims=v01" }, new[] { "name: value" } };
            yield return new object[] { new[] { "claims=v01, claims=v01" }, new[] { "name: value" } };
            yield return new object[] { new[] { "claims=v01" }, new[] { "" } };
            yield return new object[] { new[] { "claims=v01" }, new[] { "name: value", "role: reader" } };
            yield return new object[] { new[] { "claims=v01" }, new[] { "name: value, missing-separator" } };
            yield return new object[] { new[] { "claims=v01; a=b;c=d" }, new[] { "name: value, missing-separator" } };
            yield return new object[] { new[] { "claims=v02; claims=v01; claims=v01" }, new[] { "name: value, missing-separator" } };
        }

        [Theory]
        [MemberData(nameof(InvalidEncodedClaimHeaders))]
        public void InvocationContextRejectsInvalidEncodedClaims(string[] encodings, string[] claims)
        {
            using var request = TestHelpers.CreateHttpRequestMessage("hub", "messages", "event", "connection");
            request.Headers.TryAddWithoutValidation("X-ASRS-Header-Encoding", encodings);
            if (claims != null)
            {
                request.Headers.TryAddWithoutValidation(Constants.AsrsUserClaims, claims);
            }

            Assert.False(new SignalRRequestResolver().TryGetInvocationContext(request, out var context));
            Assert.Null(context.Claims);
        }
    }
}
