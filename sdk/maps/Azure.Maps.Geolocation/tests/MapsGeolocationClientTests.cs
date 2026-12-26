// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Net;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Maps.Geolocation.Tests
{
    public class MapsGeolocationClientTests : ClientTestBase
    {
        public MapsGeolocationClientTests(bool isAsync) : base(isAsync)
        {
        }

        [Test]
        public void RejectsNullAddressWithDefaultOptions()
        {
            var client = new MapsGeolocationClient(new AzureKeyCredential("test-key"), null);

            var error = IsAsync
                ? Assert.ThrowsAsync<ArgumentNullException>(async () => await client.GetCountryCodeAsync(null))
                : Assert.Throws<ArgumentNullException>(() => client.GetCountryCode(null));
            Assert.AreEqual("ipAddress", error.ParamName);
        }

        [Test]
        public void TokenCredentialRequiresAnAccountId()
        {
            var credential = new MockCredential();
            Assert.Throws<ArgumentNullException>(() => new MapsGeolocationClient(credential, null));
            Assert.Throws<ArgumentException>(() => new MapsGeolocationClient(credential, string.Empty));
        }

        [Test]
        public async Task SharedKeyLookupReturnsTypedResultAndOriginalResponse()
        {
            var response = new MockResponse(200).SetContent(
                "{\"countryRegion\":{\"isoCode\":\"US\"},\"ipAddress\":\"2001:4898:80e8:b::189\"}");
            var transport = new MockTransport(response);
            var options = new MapsGeolocationClientOptions { Transport = transport };
            var client = InstrumentClient(new MapsGeolocationClient(new AzureKeyCredential("test-key"), options));
            var address = IPAddress.Parse("2001:4898:80e8:b::189");

            Response<CountryRegionResult> result = await client.GetCountryCodeAsync(address);

            Assert.AreSame(response, result.GetRawResponse());
            Assert.AreEqual("US", result.Value.IsoCode);
            Assert.AreEqual(address, result.Value.IpAddress);
            var request = transport.SingleRequest;
            Assert.AreEqual(RequestMethod.Get, request.Method);
            var uri = request.Uri.ToUri();
            Assert.AreEqual("https://atlas.microsoft.com/geolocation/ip/json", uri.GetLeftPart(UriPartial.Path));
            StringAssert.Contains("api-version=1.0", uri.Query);
            StringAssert.Contains($"ip={address}", Uri.UnescapeDataString(uri.Query));
            Assert.IsTrue(request.Headers.TryGetValue("subscription-key", out string key));
            Assert.AreEqual("test-key", key);
            Assert.IsFalse(request.Headers.Contains("Authorization"));
            Assert.IsFalse(request.Headers.Contains("x-ms-client-id"));
        }

        [TestCase("{\"countryRegion\":null,\"ipAddress\":\"127.0.0.1\"}")]
        [TestCase("{\"ipAddress\":\"127.0.0.1\"}")]
        public async Task SasLookupAllowsReservedAddressWithoutCountry(string body)
        {
            var transport = new MockTransport(new MockResponse(200).SetContent(body));
            var options = new MapsGeolocationClientOptions { Transport = transport };
            var client = InstrumentClient(new MapsGeolocationClient(new AzureSasCredential("test-sas"), options));

            Response<CountryRegionResult> result = await client.GetCountryCodeAsync(IPAddress.Loopback);

            Assert.IsNull(result.Value.IsoCode);
            Assert.AreEqual(IPAddress.Loopback, result.Value.IpAddress);
            var headers = transport.SingleRequest.Headers;
            Assert.IsTrue(headers.TryGetValue("Authorization", out string authorization));
            Assert.AreEqual("jwt-sas test-sas", authorization);
            Assert.IsFalse(headers.Contains("subscription-key"));
        }

        [Test]
        public void TokenLookupSendsAccountIdAndPropagatesServiceFailure()
        {
            var transport = new MockTransport(new MockResponse(403).SetContent(
                "{\"error\":{\"code\":\"Forbidden\",\"message\":\"Access denied\"}}"));
            var options = new MapsGeolocationClientOptions { Transport = transport };
            var client = InstrumentClient(new MapsGeolocationClient(new MockCredential(), "maps-account", options));

            var error = Assert.ThrowsAsync<RequestFailedException>(
                async () => await client.GetCountryCodeAsync(IPAddress.Loopback));

            Assert.AreEqual(403, error.Status);
            var headers = transport.SingleRequest.Headers;
            Assert.IsTrue(headers.TryGetValue("x-ms-client-id", out string clientId));
            Assert.AreEqual("maps-account", clientId);
            Assert.IsTrue(headers.TryGetValue("Authorization", out string authorization));
            Assert.AreEqual("Bearer TEST TOKEN https://atlas.microsoft.com/.default", authorization);
            Assert.IsFalse(headers.Contains("subscription-key"));
        }
    }
}
