// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.AI.Translation.Text.Tests
{
    public class TextTranslationEndpointTests
    {
        [TestCase("https://resource.services.ai.azure.com", "/translator/text/translate")]
        [TestCase("https://RESOURCE.SERVICES.AI.AZURE.COM/", "/translator/text/translate")]
        [TestCase("https://resource.services.ai.azure.com/translator/text", "/translator/text/translate")]
        [TestCase("https://resource.cognitiveservices.azure.com", "/translator/text/translate")]
        [TestCase("https://api.cognitive.microsofttranslator.com", "/translate")]
        [TestCase("https://localhost:5000", "/translate")]
        [TestCase("https://resource.services.ai.azure.com.example.test", "/translate")]
        [TestCase("https://resource-services.ai.azure.com", "/translate")]
        public async Task AuthenticatedClientsRouteTranslationRequests(string endpoint, string expectedPath)
        {
            foreach (bool useToken in new[] { false, true })
            {
                var transport = new MockTransport(new MockResponse(200), new MockResponse(200));
                var options = new TextTranslationClientOptions { Transport = transport };
                Uri uri = new Uri(endpoint);
                TextTranslationClient client = useToken
                    ? new TextTranslationClient(
                        new StaticAccessTokenCredential(new AccessToken("test-token", DateTimeOffset.MaxValue)), uri, options: options)
                    : new TextTranslationClient(new AzureKeyCredential("test-key"), uri, options: options);

                using RequestContent syncContent = RequestContent.Create("[{\"text\":\"hello\"}]");
                client.Translate(syncContent);
                using RequestContent asyncContent = RequestContent.Create("[{\"text\":\"hello\"}]");
                await client.TranslateAsync(asyncContent);

                Assert.That(transport.Requests.Count, Is.EqualTo(2));
                foreach (MockRequest request in transport.Requests)
                {
                    Uri actual = request.Uri.ToUri();
                    Assert.That(actual.Host, Is.EqualTo(uri.Host));
                    Assert.That(actual.AbsolutePath, Is.EqualTo(expectedPath));
                }
            }
        }

        [Test]
        public void UnauthenticatedClientKeepsContainerEndpoint()
        {
            var transport = new MockTransport(new MockResponse(200));
            var client = new TextTranslationClient(new Uri("http://localhost:5000"), new TextTranslationClientOptions { Transport = transport });
            using RequestContent content = RequestContent.Create("[]");
            client.Translate(content);
            Assert.That(transport.SingleRequest.Uri.ToUri().AbsolutePath, Is.EqualTo("/translate"));
        }
    }
}
