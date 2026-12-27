// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;

using Microsoft.Azure.WebJobs.Extensions.SignalRService;
using Newtonsoft.Json;
using Xunit;

namespace SignalRServiceExtension.Tests
{
    public class SignalRTriggerUtilsTests
    {
        public static IEnumerable<object[]> QueryStringTestData()
        {
            yield return new object[] { "?k=v", new Dictionary<string, string> { ["k"] = "v" } };
            yield return new object[] { "?k1=v1&k2=v2", new Dictionary<string, string> { ["k1"] = "v1", ["k2"] = "v2" } };
            yield return new object[] { "?k1=v1&k1=v2", new Dictionary<string, string> { ["k1"] = "v1,v2" } };
            yield return new object[] { "?k1=v1&k1=v2&k2=v3", new Dictionary<string, string> { ["k1"] = "v1,v2", ["k2"] = "v3" } };
        }

        public static IEnumerable<object[]> HeaderTestData()
        {
            var request1 = new HttpRequestMessage();
            request1.Headers.Add("k", "v");
            yield return new object[] { request1.Headers, new Dictionary<string, string> { ["k"] = "v" } };

            var request2 = new HttpRequestMessage();
            request2.Headers.Add("k1", "v1");
            request2.Headers.Add("K2", "v2");
            yield return new object[] { request2.Headers, new Dictionary<string, string> { ["k1"] = "v1", ["K2"] = "v2" } };

            var request3 = new HttpRequestMessage();
            request3.Headers.Add("k1", "v1");
            request3.Headers.Add("k1", "v2");
            yield return new object[] { request3.Headers, new Dictionary<string, string> { ["k1"] = "v1,v2" } };

            var request4 = new HttpRequestMessage();
            request4.Headers.Add("k1", "v1");
            request4.Headers.Add("k1", "v2");
            request4.Headers.Add("k2", "v3");
            yield return new object[] { request4.Headers, new Dictionary<string, string> { ["k1"] = "v1,v2", ["k2"] = "v3" } };
        }

        public static IEnumerable<object[]> ClaimsTestData()
        {
            yield return new object[] { "k: v", new Dictionary<string, string> { ["k"] = "v" } };
            yield return new object[] { "k1: v1, k2: v2", new Dictionary<string, string> { ["k1"] = "v1", ["k2"] = "v2" } };
            yield return new object[] { "k1: v1, k1: v2", new Dictionary<string, string> { ["k1"] = "v1" } };
            yield return new object[] { "k1: v1, k1: v2, k2: v3", new Dictionary<string, string> { ["k1"] = "v1", ["k2"] = "v3" } };
            yield return new object[] { "literal%2C: %2C %3A%20 +, name: Alice Smith", new Dictionary<string, string> { ["literal%2C"] = "%2C %3A%20 +", ["name"] = "Alice Smith" } };
            yield return new object[] { " name :  Alice Smith  ", new Dictionary<string, string> { ["name"] = "Alice Smith" } };
            yield return new object[] { "label: red,blue", new Dictionary<string, string> { ["label"] = "red" } };
            yield return new object[] { "label: a: b", new Dictionary<string, string>() };
        }

        public static IEnumerable<object[]> EncodedClaimsTestData()
        {
            yield return new object[]
            {
                "literal%252C: 100%25, na%2Cme: %E4%B8%AD%F0%9F%99%82%2C%252C%3A%20%2C%2Ctail, role%3A%20: reader",
                new Dictionary<string, string> { ["literal%2C"] = "100%", ["na,me"] = "中🙂,%2C: ,,tail", ["role: "] = "reader" }
            };
            yield return new object[] { "label: %e4%b8%ad+%25文", new Dictionary<string, string> { ["label"] = "中+%文" } };
            yield return new object[] { "%20%09name%20%09: %20%09value%20%09", new Dictionary<string, string> { [" \tname \t"] = " \tvalue \t" } };
            yield return new object[] { ":, empty:, http%3A%2F%2Fexample.test%2Fclaim%3A:", new Dictionary<string, string> { [""] = "", ["empty"] = "", ["http://example.test/claim:"] = "" } };
            yield return new object[] { "empty: ", new Dictionary<string, string> { ["empty"] = "" } };
            yield return new object[] { "empty: , next: v", new Dictionary<string, string> { ["empty"] = "", ["next"] = "v" } };
            yield return new object[] { "first: v, empty: ", new Dictionary<string, string> { ["first"] = "v", ["empty"] = "" } };
            yield return new object[] { ": a%2Cb", new Dictionary<string, string> { [""] = "a,b" } };
            yield return new object[] { "role: reader, %72ole: writer", new Dictionary<string, string> { ["role"] = "reader" } };
            yield return new object[] { "control%0D%0A: a%00b%09c%7F", new Dictionary<string, string> { ["control\r\n"] = "a\0b\tc\u007f" } };
            yield return new object[] { "label: %EF%BF%BD%2C", new Dictionary<string, string> { ["label"] = "\ufffd," } };
            yield return new object[] { " type: value", new Dictionary<string, string> { [" type"] = "value" } };
            yield return new object[] { "good: value, bad: %GG", new Dictionary<string, string> { ["good"] = "value", ["bad"] = "%GG" } };
            yield return new object[] { "role: reader, role: %GG", new Dictionary<string, string> { ["role"] = "reader" } };
        }

        [Theory]
        [MemberData(nameof(EncodedClaimsTestData))]
        public void TryGetEncodedClaimDictionaryRestoresOriginalFields(string claims, object expectedResult)
        {
            Assert.True(SignalRTriggerUtils.TryGetEncodedClaimDictionary(claims, out var result));
            Assert.Equal(JsonConvert.SerializeObject(expectedResult), JsonConvert.SerializeObject(result));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("missing-separator")]
        [InlineData("type: a: b")]
        [InlineData("type: value, ")]
        [InlineData("good: value, missing-separator")]
        public void TryGetEncodedClaimDictionaryRejectsMalformedStructureWithoutPartialClaims(string claims)
        {
            Assert.False(SignalRTriggerUtils.TryGetEncodedClaimDictionary(claims, out var result));
            Assert.Null(result);
        }

        [Theory]
        [InlineData("a,b")]
        [InlineData("a b")]
        [InlineData("a\tb")]
        [InlineData("a\0b")]
        [InlineData("a\u007fb")]
        [InlineData("%")]
        [InlineData("%2")]
        [InlineData("%GG")]
        [InlineData("%C0%AF")]
        [InlineData("%ED%A0%80")]
        [InlineData("%F4%90%80%80")]
        [InlineData("%E4%B8")]
        [InlineData("\ud800")]
        public void TryGetEncodedClaimDictionaryPreservesValuesWithoutDecodableEscapes(string value)
        {
            Assert.True(SignalRTriggerUtils.TryGetEncodedClaimDictionary("type: " + value, out var result));
            Assert.Equal(value, result["type"]);
        }

        [Theory]
        [MemberData(nameof(QueryStringTestData))]
        public void GetQueryDictionaryTest(string queryString, object expectedResult)
        {
            var result = SignalRTriggerUtils.GetQueryDictionary(queryString);
            Assert.Equal(JsonConvert.SerializeObject(expectedResult), JsonConvert.SerializeObject(result));
        }

        [Theory]
        [MemberData(nameof(HeaderTestData))]
        public void GetHeaderDictionaryTest(HttpRequestHeaders headers, object expectedResult)
        {
            var result = SignalRTriggerUtils.GetHeaderDictionary(headers);
            Assert.Equal(JsonConvert.SerializeObject(expectedResult), JsonConvert.SerializeObject(result));
        }

        [Theory]
        [MemberData(nameof(ClaimsTestData))]
        public void GetClaimsDictionaryTest(string claims, object expectedResult)
        {
            var result = SignalRTriggerUtils.GetClaimDictionary(claims);
            Assert.Equal(JsonConvert.SerializeObject(expectedResult), JsonConvert.SerializeObject(result));
        }
    }
}
