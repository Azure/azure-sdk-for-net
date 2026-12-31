// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.ClientModel.TestFramework;
using Microsoft.ClientModel.TestFramework.Mocks;
using NUnit.Framework;
using OpenAI.Responses;

namespace Azure.AI.Extensions.OpenAI.Tests;

[Category("Smoke")]
public class ProjectResponsesClientOptionsTests
{
    [Test]
    public void Defaults_ApiVersionIsV1()
    {
        ProjectResponsesClientOptions options = new();
        Assert.That(options.ApiVersion, Is.EqualTo("v1"));
        Assert.That(options.AgentName, Is.Null);
    }

    [Test]
    public void Setters_ThrowAfterFreeze()
    {
        ProjectResponsesClientOptions options = new();
        options.Freeze();

        Assert.That(() => options.ApiVersion = "2025-11-15-preview", Throws.InvalidOperationException);
        Assert.That(() => options.AgentName = "agent", Throws.InvalidOperationException);
    }

    [Test]
    public void Conversion_NullSource_ReturnsNull()
    {
        ProjectOpenAIClientOptions source = null;
        ProjectResponsesClientOptions destination = ProjectResponsesClientOptions.ToProjectResponsesClientOptions(source);
        Assert.That(destination, Is.Null);
    }

    [Test]
    public void Conversion_CopiesAllExpectedProperties()
    {
        Uri endpoint = new("https://example.foundry.azure.com/api/projects/p/openai/v1");
        ClientLoggingOptions loggingOptions = new();
        ProjectOpenAIClientOptions source = new()
        {
            Endpoint = endpoint,
            OrganizationId = "org-123",
            ProjectId = "proj-456",
            UserAgentApplicationId = "MyApp",
            RetryPolicy = new ClientRetryPolicy(maxRetries: 3),
            MessageLoggingPolicy = MessageLoggingPolicy.Default,
            Transport = HttpClientPipelineTransport.Shared,
            NetworkTimeout = TimeSpan.FromSeconds(42),
            ClientLoggingOptions = loggingOptions,
            EnableDistributedTracing = true,
            ApiVersion = "2025-11-15-preview",
            AgentName = "MyAgent",
        };

        ProjectResponsesClientOptions destination = ProjectResponsesClientOptions.ToProjectResponsesClientOptions(source);

        Assert.That(destination, Is.Not.Null);
        Assert.That(destination, Is.Not.SameAs(source));
        Assert.That(destination.Endpoint, Is.EqualTo(endpoint));
        Assert.That(destination.OrganizationId, Is.EqualTo("org-123"));
        Assert.That(destination.ProjectId, Is.EqualTo("proj-456"));
        Assert.That(destination.UserAgentApplicationId, Is.EqualTo("MyApp"));
        Assert.That(destination.RetryPolicy, Is.SameAs(source.RetryPolicy));
        Assert.That(destination.MessageLoggingPolicy, Is.SameAs(MessageLoggingPolicy.Default));
        Assert.That(destination.Transport, Is.SameAs(HttpClientPipelineTransport.Shared));
        Assert.That(destination.NetworkTimeout, Is.EqualTo(TimeSpan.FromSeconds(42)));
        Assert.That(destination.ClientLoggingOptions, Is.SameAs(loggingOptions));
        Assert.That(destination.EnableDistributedTracing, Is.True);
        Assert.That(destination.ApiVersion, Is.EqualTo("2025-11-15-preview"));
        Assert.That(destination.AgentName, Is.EqualTo("MyAgent"));
    }

    [Test]
    public void Conversion_ProducesUnfrozenDestinationEvenIfSourceIsFrozen()
    {
        ProjectOpenAIClientOptions source = new();
        source.Freeze();
        Assert.That(source.IsReadOnly, Is.True);

        ProjectResponsesClientOptions destination = ProjectResponsesClientOptions.ToProjectResponsesClientOptions(source);

        Assert.That(destination.IsReadOnly, Is.False);
        Assert.DoesNotThrow(() => destination.ApiVersion = "v2");
        Assert.DoesNotThrow(() => destination.AddPolicy(new TestPolicy(), PipelinePosition.PerCall));
    }

    [Test]
    public void NewOptionsInstance_CanBeUsedToConstructResponsesClient()
    {
        ProjectResponsesClientOptions options = new()
        {
            Endpoint = new Uri("https://example.foundry.azure.com/api/projects/p/openai/v1"),
        };

        // Direct construction against the new options type compiles and binds.
        ResponsesClient client = new(
            credential: new ApiKeyCredential("fake-key-for-smoke-test"),
            options: options);
        Assert.That(client, Is.Not.Null);
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task ProjectPipelineDoesNotOptOpenAIRequestsIntoVoicePreview(bool isAsync)
    {
        MockPipelineTransport transport = new(_ => new MockPipelineResponse(200))
        {
            ExpectSyncPipeline = !isAsync
        };
        ProjectOpenAIClient client = new(new Uri("https://example.test/api/projects/project"),
            new MockCredential(), new ProjectOpenAIClientOptions { Transport = transport });
        using PipelineMessage message = client.Pipeline.CreateMessage();
        message.Request.Method = "GET";
        message.Request.Uri = new Uri("https://example.test/api/projects/project/openai/v1/files");
        if (isAsync)
        {
            await client.Pipeline.SendAsync(message);
        }
        else
        {
            client.Pipeline.Send(message);
        }
        Assert.That(transport.Requests, Has.Count.EqualTo(1));
        Assert.That(transport.Requests[0].Headers.TryGetValue("Foundry-Features", out string features), Is.True);
        Assert.That(features, Does.Contain("MemoryStores=V1Preview").And.Contain("Skills=V1Preview")
            .And.Not.Contain("VoiceAgents="));
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task ProjectPipelinePreservesHostedToolReplayMetadata(bool isAsync)
    {
        MockPipelineTransport transport = new(_ => new MockPipelineResponse(200))
        {
            ExpectSyncPipeline = !isAsync
        };
        ProjectOpenAIClient client = new(new Uri("https://example.test/api/projects/project"),
            new MockCredential(), new ProjectOpenAIClientOptions { Transport = transport });
        using PipelineMessage message = client.Pipeline.CreateMessage();
        message.Request.Method = "POST";
        message.Request.Uri = new Uri("https://example.test/api/projects/project/openai/v1/responses");
        message.Request.Content = BinaryContent.Create(BinaryData.FromString("""
            {
              "store": false,
              "input": [
                {"type":"code_interpreter_call","id":"ci_123","status":"completed","response_id":"resp_123","container_id":"cntr_123","code":"print(1)","outputs":[]},
                {"type":"web_search_call","id":"ws_123","status":"completed","response_id":"resp_123","action":{"type":"search","query":"example"}},
                {"type":"message","role":"assistant","content":[],"id":"msg_123","status":"completed","response_id":"resp_123"},
                {"type":"reasoning","id":"rs_123","encrypted_content":"encrypted"}
              ]
            }
            """));

        if (isAsync)
        {
            await client.Pipeline.SendAsync(message);
        }
        else
        {
            client.Pipeline.Send(message);
        }

        Assert.That(transport.Requests, Has.Count.EqualTo(1));
        using MemoryStream body = new();
        transport.Requests[0].Content.WriteTo(body);
        body.Position = 0;
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement input = document.RootElement.GetProperty("input");
        Assert.That(input[0].GetProperty("id").GetString(), Is.EqualTo("ci_123"));
        Assert.That(input[0].GetProperty("status").GetString(), Is.EqualTo("completed"));
        Assert.That(input[0].TryGetProperty("response_id", out _), Is.False);
        Assert.That(input[1].GetProperty("id").GetString(), Is.EqualTo("ws_123"));
        Assert.That(input[1].GetProperty("status").GetString(), Is.EqualTo("completed"));
        Assert.That(input[1].TryGetProperty("response_id", out _), Is.False);
        Assert.That(input[2].TryGetProperty("id", out _), Is.False);
        Assert.That(input[2].TryGetProperty("status", out _), Is.False);
        Assert.That(input[2].TryGetProperty("response_id", out _), Is.False);
        Assert.That(input[3].GetProperty("id").GetString(), Is.EqualTo("rs_123"));
    }

    private sealed class TestPolicy : PipelinePolicy
    {
        public override void Process(PipelineMessage message, IReadOnlyList<PipelinePolicy> pipeline, int currentIndex)
            => ProcessNext(message, pipeline, currentIndex);

        public override System.Threading.Tasks.ValueTask ProcessAsync(PipelineMessage message, IReadOnlyList<PipelinePolicy> pipeline, int currentIndex)
            => ProcessNextAsync(message, pipeline, currentIndex);
    }
}
