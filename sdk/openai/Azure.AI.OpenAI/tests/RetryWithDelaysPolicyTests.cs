// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using OpenAI.TestFramework.Mocks;

namespace Azure.AI.OpenAI.Tests;

public class RetryWithDelaysPolicyTests
{
    [Test]
    public void UsesRetryAfterMilliseconds()
    {
        Assert.That(GetDelay("retry-after-ms", "1500"), Is.EqualTo(TimeSpan.FromMilliseconds(1500)));
    }

    [Test]
    public void UsesRetryAfterSeconds()
    {
        Assert.That(GetDelay("Retry-After", "2"), Is.EqualTo(TimeSpan.FromSeconds(2)));
    }

    [Test]
    public void UsesRetryAfterHttpDate()
    {
        string inThirtySeconds = DateTimeOffset.UtcNow.AddSeconds(30).ToString("r", CultureInfo.InvariantCulture);

        TimeSpan delay = GetDelay("Retry-After", inThirtySeconds);

        Assert.That(delay, Is.InRange(TimeSpan.FromSeconds(20), TimeSpan.FromSeconds(31)));
    }

    [Test]
    public void RetryAfterHttpDateInThePastMeansNoDelay()
    {
        string fiveMinutesAgo = DateTimeOffset.UtcNow.AddMinutes(-5).ToString("r", CultureInfo.InvariantCulture);

        Assert.That(GetDelay("Retry-After", fiveMinutesAgo), Is.EqualTo(TimeSpan.Zero));
    }

    [Test]
    public void ParsesDelaysIndependentlyOfTheCurrentCulture()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            // In French, "1.5" is not a number: the decimal separator is a comma.
            CultureInfo.CurrentCulture = new CultureInfo("fr-FR");

            Assert.That(GetDelay("retry-after-ms", "1.5"), Is.EqualTo(TimeSpan.FromMilliseconds(1.5)));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    private static TimeSpan GetDelay(string headerName, string headerValue)
    {
        MockHttpMessageHandler handler = new(_ => new CapturedResponse
        {
            Status = HttpStatusCode.OK,
            ReasonPhrase = "OK",
            Headers = new Dictionary<string, IReadOnlyList<string>> { [headerName] = [headerValue] },
        });
        ClientPipeline pipeline = ClientPipeline.Create(new ClientPipelineOptions
        {
            Transport = handler.Transport,
            RetryPolicy = new ClientRetryPolicy(maxRetries: 0),
        });

        PipelineMessage message = pipeline.CreateMessage();
        message.Request.Method = "GET";
        message.Request.Uri = new Uri("https://example.openai.azure.com/");
        pipeline.Send(message);

        return new TestPolicy().GetDelay(message);
    }

    private sealed class TestPolicy : AzureOpenAIClientOptions.RetryWithDelaysPolicy
    {
        public TimeSpan GetDelay(PipelineMessage message) => GetNextDelay(message, tryCount: 1);
    }
}
