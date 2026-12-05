// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

//using System;
//using System.ClientModel;
//using System.ClientModel.Primitives;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Net;
//using System.Net.Sockets;
//using System.Net.WebSockets;
//using System.Reflection;
//using System.Runtime.ExceptionServices;
//using System.Text;
//using System.Text.Json;
//using System.Threading;
//using System.Threading.Tasks;
//using Azure.AI.Projects.Agents;
//using Azure.AI.Projects.Tests.Samples;
//using Microsoft.Extensions.Configuration;
//using NUnit.Framework;

//#pragma warning disable AAIP001
//#pragma warning disable SCME0002

//namespace Azure.AI.Projects.Tests;

//public class ProjectsLiveClientTests
//{
//    [TestCase("[thinking]The lookup completed.\n[commentary]The marker is silver meadow.")]
//    [TestCase("[thinking]The lookup completed.\r\n[commentary]The marker is silver meadow.")]
//    [TestCase("[thinking]\nThe lookup completed.\n[commentary]\nThe marker is silver meadow.")]
//    public void ManagedAgentSampleReadsLineDelimitedCommentary(string response)
//    {
//        string commentary = Sample_VoiceAgent_LiveManagedDelegation.ReadManagedCommentary(
//            response, "silver meadow");

//        Assert.That(commentary, Is.EqualTo("The marker is silver meadow."));
//    }

//    [TestCase("[thinking]The lookup completed. [commentary]The marker is silver meadow.")]
//    [TestCase("[commentary]The marker is silver meadow.\n[thinking]The lookup completed.")]
//    [TestCase("Here is the result:\n[thinking]The lookup completed.\n[commentary]The marker is silver meadow.")]
//    [TestCase("```text\n[thinking]The lookup completed.\n[commentary]The marker is silver meadow.\n```")]
//    [TestCase("[thinking]\n[commentary]The marker is silver meadow.")]
//    [TestCase("[thinking]The lookup completed.\n[commentary]")]
//    [TestCase("[thinking]The marker is silver meadow.\n[commentary]The lookup completed.")]
//    [TestCase("[thinking]The lookup completed.\n[commentary]silver meadow\n[commentary]silver meadow")]
//    public void ManagedAgentSampleRejectsMalformedSections(string response)
//    {
//        Assert.Throws<InvalidOperationException>(() =>
//            Sample_VoiceAgent_LiveManagedDelegation.ReadManagedCommentary(response, "silver meadow"));
//    }

//    [TestCase("http://127.0.0.1:1/api/projects/project")]
//    [TestCase("http://localhost:1/api/projects/project")]
//    [TestCase("http://[::1]:1/api/projects/project")]
//    [TestCase("http://example.test/api/projects/project")]
//    [TestCase("ws://127.0.0.1:1/api/projects/project")]
//    [TestCase("ws://localhost:1/api/projects/project")]
//    [TestCase("ws://[::1]:1/api/projects/project")]
//    [TestCase("ws://example.test/api/projects/project")]
//    [TestCase("ftp://127.0.0.1/api/projects/project")]
//    public void UnencryptedEndpointsAreRejectedBeforeAuthentication(string endpoint)
//    {
//        LiveTestTokenProvider provider = new();
//        AIProjectClient project = new(new Uri(endpoint), provider);
//        int factoryCallsBeforeStartup = provider.FactoryCalls;
//        using CancellationTokenSource timeout = LiveTestHelpers.CreateTimeout();

//        InvalidOperationException error = Assert.ThrowsAsync<InvalidOperationException>(() =>
//            project.ProjectsLiveClient.StartSessionAsync("agent", cancellationToken: timeout.Token));

//        Assert.Multiple(() =>
//        {
//            Assert.That(error.Message, Does.Contain("wss"));
//            Assert.That(provider.FactoryCalls, Is.EqualTo(factoryCallsBeforeStartup));
//            Assert.That(provider.AsyncCalls, Is.Zero);
//            Assert.That(provider.SyncCalls, Is.Zero);
//        });
//    }

//    [Test]
//    public void AuthenticationUsesTheProvidersSpecializedOptions()
//    {
//        FactoryGetTokenOptions created = null;
//        InvalidOperationException failure = new("Factory-options verification completed.");
//        LiveTestTokenProvider provider = new(_ => Task.FromException<AuthenticationToken>(failure), properties =>
//        {
//            Dictionary<string, object> normalized = properties.ToDictionary(pair => pair.Key, pair => pair.Value);
//            normalized["factory-normalized"] = "verified";
//            created = new FactoryGetTokenOptions(normalized);
//            return created;
//        });
//        AIProjectClient project = new(new Uri("https://example.test/api/projects/project"), provider);
//        int factoryCallsBeforeStartup = provider.FactoryCalls;

//        InvalidOperationException actual = Assert.ThrowsAsync<InvalidOperationException>(() =>
//            project.ProjectsLiveClient.StartSessionAsync("agent"));

//        Assert.Multiple(() =>
//        {
//            Assert.That(actual, Is.SameAs(failure));
//            Assert.That(provider.FactoryCalls, Is.EqualTo(factoryCallsBeforeStartup + 1));
//            Assert.That(provider.LastOptions, Is.SameAs(created).And.TypeOf<FactoryGetTokenOptions>());
//            Assert.That(provider.LastOptions.Properties["factory-normalized"], Is.EqualTo("verified"));
//            Assert.That(provider.AsyncCalls, Is.EqualTo(1));
//        });
//    }

//    [Test]
//    public void UnsupportedAuthenticationFlowIsRejectedBeforeTokenAcquisition()
//    {
//        LiveTestTokenProvider provider = new(createOptions: _ => null);
//        AIProjectClient project = new(new Uri("https://example.test/api/projects/project"), provider);
//        int factoryCallsBeforeStartup = provider.FactoryCalls;

//        InvalidOperationException error = Assert.ThrowsAsync<InvalidOperationException>(() =>
//            project.ProjectsLiveClient.StartSessionAsync("agent"));

//        Assert.Multiple(() =>
//        {
//            Assert.That(error.Message, Does.Contain("does not support"));
//            Assert.That(provider.FactoryCalls, Is.EqualTo(factoryCallsBeforeStartup + 1));
//            Assert.That(provider.AsyncCalls, Is.Zero);
//            Assert.That(provider.SyncCalls, Is.Zero);
//        });
//    }

//    private sealed class FactoryGetTokenOptions : GetTokenOptions
//    {
//        public FactoryGetTokenOptions(IReadOnlyDictionary<string, object> properties) : base(properties) { }
//    }

//    [Test]
//    public async Task FactoryIsCachedAcrossConcurrentCallersAndSharesProjectConfiguration()
//    {
//        LiveTestTokenProvider provider = new();
//        AIProjectClient project = new(new Uri("https://example.test/api/projects/project"), provider);
//        ProjectsLiveClient[] clients = await Task.WhenAll(Enumerable.Range(0, 16)
//            .Select(_ => Task.Run(() => project.ProjectsLiveClient)));

//        Assert.Multiple(() =>
//        {
//            foreach (ProjectsLiveClient client in clients)
//            {
//                Assert.That(client, Is.SameAs(project.ProjectsLiveClient));
//                Assert.That(client.Endpoint, Is.EqualTo(new Uri("https://example.test/api/projects/project")));
//                Assert.That(client.Pipeline, Is.SameAs(project.Pipeline));
//            }
//            Assert.That(provider.AsyncCalls, Is.Zero);
//            Assert.That(provider.SyncCalls, Is.Zero);
//        });
//    }

//    [TestCase(false)]
//    [TestCase(true)]
//    public async Task CredentialSettingsRetainProviderForLiveHandshake(bool useCredentialSettings)
//    {
//        using LiveLoopbackServer server = new();
//        LiveTestTokenProvider provider = new();
//        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string>
//        {
//            ["Credential:Scope"] = "https://ai.azure.com/.default"
//        }).Build();
//        AIProjectClientSettings settings = new()
//        {
//            Endpoint = server.Endpoint,
//            Credential = new CredentialSettings(configuration.GetSection("Credential")) { CredentialSource = "TokenCredential" }
//        };
//        if (useCredentialSettings)
//        {
//            settings.Credential.TokenProvider = provider;
//        }
//        else
//        {
//            settings.CredentialProvider = provider;
//        }
//        AIProjectClient project = new(settings);
//        Task<LiveLoopbackConnection> accepting = server.AcceptSessionAsync();
//        using CancellationTokenSource timeout = LiveTestHelpers.CreateTimeout();
//        using ProjectsLiveSessionClient session = await LiveTestHelpers.AwaitAsync(
//            LiveTestHelpers.ConnectAsync(project.ProjectsLiveClient, "settings-agent", cancellationToken: timeout.Token));
//        LiveLoopbackConnection connection = await LiveTestHelpers.AwaitAsync(accepting);

//        Assert.Multiple(() =>
//        {
//            Assert.That(connection.Request.Headers["Authorization"], Is.EqualTo("TestScheme live-test-token"));
//            Assert.That(provider.AsyncCalls, Is.EqualTo(1));
//            Assert.That(provider.SyncCalls, Is.Zero);
//            Assert.That(project.ProjectsLiveClient.Pipeline, Is.SameAs(project.Pipeline));
//            Assert.That(session.State, Is.EqualTo(WebSocketState.Open));
//        });
//    }

//    [Test]
//    public void ApiKeySettingsDoNotExposeAnUnauthenticatedLiveClient()
//    {
//        AIProjectClient project = new(new AIProjectClientSettings
//        {
//            Endpoint = new Uri("https://example.test/api/projects/project"),
//            Credential = new CredentialSettings(null) { CredentialSource = "ApiKey", Key = "not-a-real-key" }
//        });

//        Assert.Throws<InvalidOperationException>(() => _ = project.ProjectsLiveClient);
//    }

//    [TestCase(null)]
//    [TestCase(true)]
//    [TestCase(false)]
//    public async Task HandshakeUsesEscapedLiveEndpointFoundryAuthAndMergedOptions(bool? store)
//    {
//        using LiveLoopbackServer server = new();
//        LiveTestTokenProvider provider = new();
//        AIProjectClient project = new(server.Endpoint, provider,
//            new AIProjectClientOptions(AIProjectClientOptions.ServiceVersion.V2025_05_01));
//        const string agentName = "voice agent+%/name";
//        ProjectsLiveSessionClientOptions options = new()
//        {
//            Store = store,
//            AgentVersion = "version /+%7",
//            QueryString = "?keep=one&keep=two&path=folder%2Ffile&flag"
//        };
//        options.StructuredInputs.Add("display_name", BinaryData.FromString("\"Ada & Grace /+\""));
//        options.Headers.Add("x-live-test", "custom-header");
//        Task<LiveLoopbackConnection> accepting = server.AcceptSessionAsync();
//        using CancellationTokenSource timeout = LiveTestHelpers.CreateTimeout();
//        using ProjectsLiveSessionClient session = await LiveTestHelpers.AwaitAsync(
//            LiveTestHelpers.ConnectAsync(project.ProjectsLiveClient, agentName, options, timeout.Token));
//        LiveLoopbackConnection connection = await LiveTestHelpers.AwaitAsync(accepting);
//        string[] query = connection.Request.Url.Query.TrimStart('?').Split('&');
//        string structured = query.Single(parameter => parameter.StartsWith("structured_inputs=", StringComparison.Ordinal));
//        using JsonDocument structuredInputs = JsonDocument.Parse(Uri.UnescapeDataString(structured.Substring("structured_inputs=".Length)));

//        Assert.Multiple(() =>
//        {
//            Assert.That(connection.Request.RawUrl.Split('?')[0],
//                Is.EqualTo("/api/projects/project/agents/" + Uri.EscapeDataString(agentName) + "/endpoint/protocols/voice/live/sessions"));
//            Assert.That(query, Does.Contain("api-version=2025-05-01"));
//            Assert.That(query, Does.Contain("x-agent-version-override=" + Uri.EscapeDataString("version /+%7")));
//            Assert.That(structuredInputs.RootElement.GetProperty("display_name").GetString(), Is.EqualTo("Ada & Grace /+"));
//            Assert.That(query, Does.Contain("keep=one").And.Contain("keep=two"));
//            Assert.That(query, Does.Contain("path=folder%2Ffile").And.Contain("flag"));
//            Assert.That(query.Where(parameter => parameter.StartsWith("store=", StringComparison.Ordinal)),
//                store.HasValue ? Is.EqualTo(new[] { store.Value ? "store=true" : "store=false" }) : Is.Empty);
//            Assert.That(connection.Request.Headers["x-live-test"], Is.EqualTo("custom-header"));
//            Assert.That(connection.Request.Headers["Foundry-Features"], Is.EqualTo("VoiceAgents=V1Preview"));
//            Assert.That(query.Any(parameter => parameter.StartsWith("foundry_features=", StringComparison.Ordinal)), Is.False);
//            Assert.That(connection.Request.Headers["Authorization"], Is.EqualTo("TestScheme live-test-token"));
//            Assert.That(connection.Request.Headers["Sec-WebSocket-Protocol"], Is.Null.Or.Empty);
//            Assert.That(connection.Socket.SubProtocol, Is.Null.Or.Empty);
//            Assert.That(Guid.TryParse(connection.Request.Headers["x-ms-client-request-id"], out _), Is.True);
//            Assert.That(provider.LastOptions.Properties[GetTokenOptions.ScopesPropertyName],
//                Is.EqualTo(new[] { "https://ai.azure.com/.default" }));
//            Assert.That(provider.LastOptions.Properties[GetTokenOptions.AuthorizationUrlPropertyName],
//                Is.EqualTo("https://login.microsoftonline.com/common/oauth2/v2.0/authorize"));
//            Assert.That(provider.SyncCalls, Is.Zero);
//            Assert.That(session.SessionStarted, Is.Not.Null);
//            Assert.That(LiveTestHelpers.EventType(session.SessionStarted), Is.EqualTo("session.started"));
//        });
//    }

//    [TestCase("Foundry-Features", "Other=V2Preview")]
//    [TestCase("foundry-features", "Other=V2Preview,VoiceAgents=V1Preview")]
//    [TestCase("FOUNDRY-FEATURES", "Other=V2Preview,VoiceAgents=V1Preview,voiceagents=v1preview,Other=V2Preview")]
//    public async Task ExplicitFeatureHeaderPreservesOtherFlagsAndRequiresPreviewExactlyOnce(string header, string features)
//    {
//        using LiveLoopbackServer server = new();
//        AIProjectClient project = new(server.Endpoint, new LiveTestTokenProvider());
//        ProjectsLiveSessionClientOptions options = new() { QueryString = "keep=%2B" };
//        options.Headers.Add(header, features);
//        Task<LiveLoopbackConnection> accepting = server.AcceptSessionAsync();
//        using CancellationTokenSource timeout = LiveTestHelpers.CreateTimeout();
//        using ProjectsLiveSessionClient session = await LiveTestHelpers.AwaitAsync(
//            LiveTestHelpers.ConnectAsync(project.ProjectsLiveClient, "agent", options, timeout.Token));
//        LiveLoopbackConnection connection = await LiveTestHelpers.AwaitAsync(accepting);

//        Assert.Multiple(() =>
//        {
//            Assert.That(connection.Request.Headers["Foundry-Features"], Is.EqualTo("Other=V2Preview,VoiceAgents=V1Preview"));
//            Assert.That(connection.Request.Headers.GetValues("Foundry-Features"), Has.Length.EqualTo(1));
//            Assert.That(connection.Request.Url.Query, Is.EqualTo("?api-version=v1&keep=%2B"));
//            Assert.That(connection.Request.Headers["Authorization"], Is.EqualTo("TestScheme live-test-token"));
//            Assert.That(options.Headers[header], Is.EqualTo(features));
//            Assert.That(options.QueryString, Is.EqualTo("keep=%2B"));
//            Assert.That(session.State, Is.EqualTo(WebSocketState.Open));
//            Assert.That(session.SessionStarted, Is.Not.Null);
//        });
//    }

//    [TestCase("foundry_features", "Other=V2Preview")]
//    [TestCase("%66oundry_features", "Other=V2Preview,VoiceAgents=V1Preview")]
//    [TestCase("FOUNDRY_FEATURES", "Other=V2Preview,voiceagents=v1preview,VoiceAgents=V1Preview,Other=V2Preview")]
//    public async Task ExplicitFeatureQueryRequiresPreviewWithoutACompetingHeader(string name, string features)
//    {
//        using LiveLoopbackServer server = new();
//        AIProjectClient project = new(server.Endpoint, new LiveTestTokenProvider());
//        string query = $"?keep=one&{name}={Uri.EscapeDataString(features)}&keep=two&path=folder%2F&flag";
//        ProjectsLiveSessionClientOptions options = new() { QueryString = query };
//        Task<LiveLoopbackConnection> accepting = server.AcceptSessionAsync();
//        using CancellationTokenSource timeout = LiveTestHelpers.CreateTimeout();
//        using ProjectsLiveSessionClient session = await LiveTestHelpers.AwaitAsync(
//            LiveTestHelpers.ConnectAsync(project.ProjectsLiveClient, "agent", options, timeout.Token));
//        LiveLoopbackConnection connection = await LiveTestHelpers.AwaitAsync(accepting);

//        Assert.Multiple(() =>
//        {
//            Assert.That(connection.Request.Headers["Foundry-Features"], Is.Null);
//            Assert.That(connection.Request.Url.Query, Is.EqualTo("?api-version=v1&keep=one&foundry_features=" +
//                Uri.EscapeDataString("Other=V2Preview,VoiceAgents=V1Preview") + "&keep=two&path=folder%2F&flag"));
//            Assert.That(connection.Request.Headers["Authorization"], Is.EqualTo("TestScheme live-test-token"));
//            Assert.That(options.QueryString, Is.EqualTo(query));
//            Assert.That(session.SessionStarted, Is.Not.Null);
//        });

//        await session.SendEventAsync(new LiveClientEventLiveSessionCloseParam(), timeout.Token);
//        Assert.That(LiveTestHelpers.EventType(await LiveTestHelpers.ReceiveTextAsync(connection.Socket, timeout.Token)), Is.EqualTo("session.close"));
//        await LiveTestHelpers.SendTextAsync(connection.Socket, LiveTestHelpers.SessionClosedJson, timeout.Token);
//        await using IAsyncEnumerator<LiveServerEvent> events = session.ReceiveEventsAsync(timeout.Token).GetAsyncEnumerator();
//        Assert.That(await LiveTestHelpers.AwaitAsync(events.MoveNextAsync().AsTask()), Is.True);
//        Assert.That(events.Current, Is.SameAs(session.SessionStarted));
//        Assert.That(await LiveTestHelpers.AwaitAsync(events.MoveNextAsync().AsTask()), Is.True);
//        Assert.That(events.Current, Is.SameAs(session.SessionClosed));
//    }

//    [TestCase(false)]
//    [TestCase(true)]
//    public async Task StartWaitsForFoundryAcknowledgmentWithoutSendingClientCommand(bool useOptions)
//    {
//        using LiveLoopbackServer server = new();
//        AIProjectClient project = new(server.Endpoint, new LiveTestTokenProvider());
//        ProjectsLiveSessionClientOptions options = useOptions ? new() { Store = false } : null;
//        Task<LiveLoopbackConnection> accepting = server.AcceptSessionAsync(acknowledge: false);
//        using CancellationTokenSource timeout = LiveTestHelpers.CreateTimeout();
//        Task<ProjectsLiveSessionClient> starting = LiveTestHelpers.ConnectAsync(project.ProjectsLiveClient, "agent", options, timeout.Token);
//        LiveLoopbackConnection connection = await LiveTestHelpers.AwaitAsync(accepting);
//        Task<BinaryData> firstClientCommand = LiveTestHelpers.ReceiveTextAsync(connection.Socket, timeout.Token);

//        Assert.That(starting.IsCompleted, Is.False, "A successful WebSocket handshake is not a started Live session.");
//        await LiveTestHelpers.SendTextAsync(connection.Socket, LiveTestHelpers.SessionStartedJson, timeout.Token);
//        using ProjectsLiveSessionClient session = await LiveTestHelpers.AwaitAsync(starting);
//        await session.SendEventAsync(new LiveClientEventLiveSessionCloseParam { EventId = "first-client-command" }, timeout.Token);
//        using JsonDocument command = JsonDocument.Parse(await LiveTestHelpers.AwaitAsync(firstClientCommand));

//        Assert.Multiple(() =>
//        {
//            Assert.That(session.State, Is.EqualTo(WebSocketState.Open));
//            Assert.That(LiveTestHelpers.EventType(session.SessionStarted), Is.EqualTo("session.started"));
//            Assert.That(session.SessionClosed, Is.Null);
//            Assert.That(command.RootElement.GetProperty("type").GetString(), Is.EqualTo("session.close"),
//                "The first client frame must be the caller's command, not an automatic duplicate session.start.");
//            Assert.That(command.RootElement.GetProperty("event_id").GetString(), Is.EqualTo("first-client-command"));
//        });
//    }

//    [Test]
//    public async Task ConcurrentSessionsHaveIndependentSocketsAndDisposal()
//    {
//        using LiveLoopbackServer server = new();
//        LiveTestTokenProvider provider = new();
//        AIProjectClient project = new(server.Endpoint, provider);
//        Task<LiveLoopbackConnection> acceptingFirst = server.AcceptSessionAsync();
//        Task<LiveLoopbackConnection> acceptingSecond = server.AcceptSessionAsync();
//        using CancellationTokenSource timeout = LiveTestHelpers.CreateTimeout();
//        Task<ProjectsLiveSessionClient> startingLeft = LiveTestHelpers.ConnectAsync(project.ProjectsLiveClient, "left", cancellationToken: timeout.Token);
//        Task<ProjectsLiveSessionClient> startingRight = LiveTestHelpers.ConnectAsync(project.ProjectsLiveClient, "right", cancellationToken: timeout.Token);
//        using ProjectsLiveSessionClient left = await LiveTestHelpers.AwaitAsync(startingLeft);
//        using ProjectsLiveSessionClient right = await LiveTestHelpers.AwaitAsync(startingRight);
//        LiveLoopbackConnection[] connections = await LiveTestHelpers.AwaitAsync(Task.WhenAll(acceptingFirst, acceptingSecond));
//        LiveLoopbackConnection rightConnection = connections.Single(connection =>
//            connection.Request.Url.AbsolutePath.Contains("/agents/right/"));

//        left.Dispose();
//        await right.SendEventAsync(new LiveClientEventLiveSessionCloseParam(), timeout.Token);
//        BinaryData received = await LiveTestHelpers.ReceiveTextAsync(rightConnection.Socket, timeout.Token);
//        await using IAsyncEnumerator<LiveServerEvent> rightEvents = right.ReceiveEventsAsync(timeout.Token).GetAsyncEnumerator();

//        Assert.That(await LiveTestHelpers.AwaitAsync(rightEvents.MoveNextAsync().AsTask()), Is.True);
//        Assert.Multiple(() =>
//        {
//            Assert.That(left, Is.Not.SameAs(right));
//            Assert.That(left.SessionStarted, Is.Not.SameAs(right.SessionStarted));
//            Assert.That(right.State, Is.EqualTo(WebSocketState.Open));
//            Assert.That(LiveTestHelpers.EventType(received), Is.EqualTo("session.close"));
//            Assert.That(rightEvents.Current, Is.SameAs(right.SessionStarted));
//            Assert.That(provider.AsyncCalls, Is.EqualTo(2));
//        });
//    }

//    [Test]
//    public async Task FactoryRetainsTypedFoundryStartupAndConversationWithoutSessionOverrides()
//    {
//        using LiveLoopbackServer server = new();
//        AIProjectClient project = new(server.Endpoint, new LiveTestTokenProvider());
//        Task<LiveLoopbackConnection> accepting = server.AcceptSessionAsync();
//        using CancellationTokenSource timeout = LiveTestHelpers.CreateTimeout();
//        using ProjectsLiveSessionClient session = await LiveTestHelpers.AwaitAsync(
//            LiveTestHelpers.ConnectAsync(project.ProjectsLiveClient, "agent", cancellationToken: timeout.Token));
//        await LiveTestHelpers.AwaitAsync(accepting);
//        LiveServerEventLiveSessionStarted started = session.SessionStarted;

//        Assert.Multiple(() =>
//        {
//            Assert.That(started.EventId, Is.EqualTo("started-event"));
//            Assert.That(started.Session.Id, Is.EqualTo("live-session"));
//            Assert.That(started.Session.Model, Is.EqualTo(ModelIdsLive.GptLive1));
//            Assert.That(started.Session.Status, Is.EqualTo("active"));
//            Assert.That(started.ConversationId, Is.EqualTo("foundry-conversation"));
//            Assert.That(session.SessionClosed, Is.Null);
//        });
//    }

//    [Test]
//    public void StructuredInputsPreserveJsonTypesAndAreEncodedAsOneHandshakeParameter()
//    {
//        ProjectsLiveSessionClientOptions options = new() { AgentVersion = "7", QueryString = "keep=one" };
//        options.StructuredInputs.Add("name", BinaryData.FromString("\"Ada & Grace /+\""));
//        options.StructuredInputs.Add("count", BinaryData.FromString("7"));
//        options.StructuredInputs.Add("enabled", BinaryData.FromString("true"));
//        options.StructuredInputs.Add("settings", BinaryData.FromString("""{"nested":[1,"two",null]}"""));
//        options.StructuredInputs.Add("empty", null);

//        Uri uri = LiveTestHelpers.BuildEndpoint(new Uri("https://example.test/api/projects/project"), "agent", "v1", options);
//        string[] query = uri.Query.TrimStart('?').Split('&');
//        string structured = query.Single(parameter => parameter.StartsWith("structured_inputs=", StringComparison.Ordinal));
//        using JsonDocument document = JsonDocument.Parse(Uri.UnescapeDataString(structured.Substring("structured_inputs=".Length)));

//        Assert.Multiple(() =>
//        {
//            Assert.That(query, Has.Length.EqualTo(4));
//            Assert.That(query, Does.Contain("api-version=v1").And.Contain("x-agent-version-override=7").And.Contain("keep=one"));
//            Assert.That(document.RootElement.GetProperty("name").GetString(), Is.EqualTo("Ada & Grace /+"));
//            Assert.That(document.RootElement.GetProperty("count").GetInt32(), Is.EqualTo(7));
//            Assert.That(document.RootElement.GetProperty("enabled").GetBoolean(), Is.True);
//            Assert.That(document.RootElement.GetProperty("settings").GetProperty("nested").GetArrayLength(), Is.EqualTo(3));
//            Assert.That(document.RootElement.GetProperty("empty").ValueKind, Is.EqualTo(JsonValueKind.Null));
//            Assert.That(options.StructuredInputs.Count, Is.EqualTo(5));
//            Assert.That(options.QueryString, Is.EqualTo("keep=one"));
//        });
//    }

//    [TestCase("x-agent-version-override=other", true, false)]
//    [TestCase("%78-agent-version-override=other", true, false)]
//    [TestCase("X-AGENT-VERSION-OVERRIDE=other", true, false)]
//    [TestCase("structured_inputs=other", false, true)]
//    [TestCase("%73tructured_inputs=other", false, true)]
//    [TestCase("structured_input=other", false, true)]
//    public void ConflictingAgentVersionOrStructuredInputsAreRejectedBeforeAuthentication(
//        string query, bool setVersion, bool setInputs)
//    {
//        LiveTestTokenProvider provider = new();
//        AIProjectClient project = new(new Uri("https://example.test/api/projects/project"), provider);
//        ProjectsLiveSessionClientOptions options = new() { QueryString = query, AgentVersion = setVersion ? "7" : null };
//        if (setInputs)
//        {
//            options.StructuredInputs.Add("name", BinaryData.FromString("\"Ada\""));
//        }

//        Assert.ThrowsAsync<ArgumentException>(() => project.ProjectsLiveClient.StartSessionAsync("agent", options));
//        Assert.That(provider.AsyncCalls, Is.Zero);
//    }

//    [Test]
//    public void InvalidStructuredInputJsonIsRejectedBeforeAuthentication()
//    {
//        LiveTestTokenProvider provider = new();
//        AIProjectClient project = new(new Uri("https://example.test/api/projects/project"), provider);
//        ProjectsLiveSessionClientOptions options = new();
//        options.StructuredInputs.Add("invalid", BinaryData.FromString("{"));

//        Assert.CatchAsync<JsonException>(() => project.ProjectsLiveClient.StartSessionAsync("agent", options));
//        Assert.That(provider.AsyncCalls, Is.Zero);
//    }

//    [TestCase("api-version=other", null)]
//    [TestCase("%61pi-version=other", null)]
//    [TestCase("API-VERSION=other", null)]
//    [TestCase("store=true", false)]
//    [TestCase("%73tore=true", false)]
//    [TestCase("STORE=false", true)]
//    public void ConflictingManagedQueryIsRejectedBeforeAuthentication(string query, bool? store)
//    {
//        LiveTestTokenProvider provider = new();
//        AIProjectClient project = new(new Uri("https://example.test/api/projects/project"), provider);
//        ProjectsLiveSessionClientOptions options = new() { Store = store, QueryString = query };

//        ArgumentException exception = Assert.ThrowsAsync<ArgumentException>(() =>
//            project.ProjectsLiveClient.StartSessionAsync("agent", options));

//        Assert.Multiple(() =>
//        {
//            Assert.That(exception.ParamName, Is.EqualTo(nameof(options)));
//            Assert.That(provider.AsyncCalls, Is.Zero);
//        });
//    }

//    [Test]
//    public void RawStoreQueryIsPreservedWhenTypedStoreIsOmitted()
//    {
//        ProjectsLiveSessionClientOptions options = new() { QueryString = "store=true&keep=%2B" };
//        Uri uri = LiveTestHelpers.BuildEndpoint(new Uri("https://example.test/api/projects/project/?ignored=true"),
//            "agent", "v1", options);

//        Assert.Multiple(() =>
//        {
//            Assert.That(uri.Scheme, Is.EqualTo("wss"));
//            Assert.That(uri.AbsolutePath, Is.EqualTo("/api/projects/project/agents/agent/endpoint/protocols/voice/live/sessions"));
//            Assert.That(uri.Query, Is.EqualTo("?api-version=v1&store=true&keep=%2B"));
//            Assert.That(options.QueryString, Is.EqualTo("store=true&keep=%2B"));
//        });
//    }

//    [TestCase("Authorization")]
//    [TestCase("authorization")]
//    [TestCase("Sec-WebSocket-Protocol")]
//    public void ManagedHandshakeHeadersCannotBeOverridden(string header)
//    {
//        LiveTestTokenProvider provider = new();
//        AIProjectClient project = new(new Uri("https://example.test/api/projects/project"), provider);
//        ProjectsLiveSessionClientOptions options = new();
//        options.Headers.Add(header, "not-allowed");

//        Assert.ThrowsAsync<ArgumentException>(() => project.ProjectsLiveClient.StartSessionAsync("agent", options));
//        Assert.That(provider.AsyncCalls, Is.Zero);
//    }

//    [TestCase(null)]
//    [TestCase("")]
//    [TestCase(" ")]
//    [TestCase("VoiceAgents")]
//    [TestCase("VoiceAgents=")]
//    [TestCase("VoiceAgents=V2Preview")]
//    [TestCase("VoiceAgents=V1Preview,VoiceAgents=V2Preview")]
//    [TestCase("Other=one,Other=two")]
//    [TestCase("Other=one,,VoiceAgents=V1Preview")]
//    [TestCase("Other=one\r\n")]
//    public void InvalidExplicitFeaturesAreRejectedBeforeAuthentication(string features)
//    {
//        foreach (bool useQuery in new[] { false, true })
//        {
//            LiveTestTokenProvider provider = new();
//            AIProjectClient project = new(new Uri("https://example.test/api/projects/project"), provider);
//            ProjectsLiveSessionClientOptions options = new();
//            if (useQuery)
//            {
//                options.QueryString = features == null ? "foundry_features" : "foundry_features=" + Uri.EscapeDataString(features);
//            }
//            else
//            {
//                options.Headers.Add("Foundry-Features", features);
//            }

//            Assert.ThrowsAsync<ArgumentException>(() => project.ProjectsLiveClient.StartSessionAsync("agent", options));
//            Assert.That(provider.AsyncCalls, Is.Zero);
//            Assert.That(provider.SyncCalls, Is.Zero);
//        }
//    }

//    [TestCase("foundry_features=Other%3Done&foundry_features=Other%3Done", false)]
//    [TestCase("foundry_features=Other%3Done&%66oundry_features=Other%3Dtwo", false)]
//    [TestCase("foundry_features=VoiceAgents%3DV1Preview", true)]
//    [TestCase("foundry_features=Other%3Done", true)]
//    [TestCase("foundry_features=Other%3Done%ZZ", false)]
//    public void AmbiguousOrMalformedFeatureQueriesAreRejectedBeforeAuthentication(string query, bool addHeader)
//    {
//        LiveTestTokenProvider provider = new();
//        AIProjectClient project = new(new Uri("https://example.test/api/projects/project"), provider);
//        ProjectsLiveSessionClientOptions options = new() { QueryString = query };
//        if (addHeader)
//        {
//            options.Headers.Add("Foundry-Features", "VoiceAgents=V1Preview");
//        }

//        Assert.ThrowsAsync<ArgumentException>(() => project.ProjectsLiveClient.StartSessionAsync("agent", options));
//        Assert.That(provider.AsyncCalls, Is.Zero);
//    }

//    [Test]
//    public void DuplicateFeatureHeadersAreRejectedBeforeAuthentication()
//    {
//        LiveTestTokenProvider provider = new();
//        AIProjectClient project = new(new Uri("https://example.test/api/projects/project"), provider);
//        ProjectsLiveSessionClientOptions options = new();
//        options.Headers.Add("Foundry-Features", "VoiceAgents=V1Preview");
//        options.Headers.Add("foundry-features", "Other=V2Preview");

//        Assert.ThrowsAsync<ArgumentException>(() => project.ProjectsLiveClient.StartSessionAsync("agent", options));
//        Assert.That(provider.AsyncCalls, Is.Zero);
//    }

//    [TestCase(null)]
//    [TestCase("")]
//    public void InvalidAgentNameIsRejectedBeforeAuthentication(string agentName)
//    {
//        LiveTestTokenProvider provider = new();
//        AIProjectClient project = new(new Uri("https://example.test/api/projects/project"), provider);

//        Assert.CatchAsync<ArgumentException>(() => project.ProjectsLiveClient.StartSessionAsync(agentName));
//        Assert.That(provider.AsyncCalls, Is.Zero);
//    }

//    [Test]
//    public void PreCanceledStartDoesNotAuthenticate()
//    {
//        LiveTestTokenProvider provider = new();
//        AIProjectClient project = new(new Uri("https://example.test/api/projects/project"), provider);
//        using CancellationTokenSource cancellation = new();
//        cancellation.Cancel();

//        Assert.CatchAsync<OperationCanceledException>(() =>
//            project.ProjectsLiveClient.StartSessionAsync("agent", cancellationToken: cancellation.Token));
//        Assert.That(provider.AsyncCalls, Is.Zero);
//    }

//    [Test]
//    public async Task CancellationDuringAuthenticationReachesProvider()
//    {
//        TaskCompletionSource<bool> entered = LiveTestHelpers.CreateSignal();
//        LiveTestTokenProvider provider = new(async cancellationToken =>
//        {
//            entered.TrySetResult(true);
//            await Task.Delay(Timeout.Infinite, cancellationToken);
//            throw new AssertionException("Authentication should have been canceled.");
//        });
//        AIProjectClient project = new(new Uri("https://example.test/api/projects/project"), provider);
//        using CancellationTokenSource cancellation = LiveTestHelpers.CreateTimeout();
//        Task<ProjectsLiveSessionClient> starting = project.ProjectsLiveClient.StartSessionAsync("agent", cancellationToken: cancellation.Token);
//        await LiveTestHelpers.AwaitAsync(entered.Task);

//        cancellation.Cancel();

//        Assert.CatchAsync<OperationCanceledException>(async () => await LiveTestHelpers.AwaitAsync(starting));
//        Assert.That(provider.LastCancellationToken.IsCancellationRequested, Is.True);
//    }

//    [TestCase("https://example.test/api/projects/project")]
//    [TestCase("https://localhost:1/api/projects/project")]
//    [TestCase("wss://example.test/api/projects/project")]
//    [TestCase("wss://localhost:1/api/projects/project")]
//    public void AuthenticationFailureIsPropagatedUnchanged(string endpoint)
//    {
//        InvalidOperationException failure = new("Test authentication failure.");
//        LiveTestTokenProvider provider = new(_ => Task.FromException<AuthenticationToken>(failure));
//        AIProjectClient project = new(new Uri(endpoint), provider);

//        InvalidOperationException actual = Assert.ThrowsAsync<InvalidOperationException>(() =>
//            project.ProjectsLiveClient.StartSessionAsync("agent"));

//        Assert.That(actual, Is.SameAs(failure));
//    }

//    [Test]
//    public async Task CancellationDuringWebSocketHandshakeStopsConnection()
//    {
//        using LiveLoopbackServer server = new();
//        AIProjectClient project = new(server.Endpoint, new LiveTestTokenProvider());
//        Task<HttpListenerContext> request = server.GetRequestAsync();
//        using CancellationTokenSource cancellation = LiveTestHelpers.CreateTimeout();
//        Task<ProjectsLiveSessionClient> starting = LiveTestHelpers.ConnectAsync(project.ProjectsLiveClient, "agent", cancellationToken: cancellation.Token);
//        HttpListenerContext context = await LiveTestHelpers.AwaitAsync(request);
//        Assert.That(context.Request.IsWebSocketRequest, Is.True);

//        cancellation.Cancel();

//        Assert.CatchAsync<OperationCanceledException>(async () => await LiveTestHelpers.AwaitAsync(starting));
//    }

//    [Test]
//    public async Task CancellationWhileWaitingForSessionStartedStopsStartup()
//    {
//        using LiveLoopbackServer server = new();
//        AIProjectClient project = new(server.Endpoint, new LiveTestTokenProvider());
//        Task<LiveLoopbackConnection> accepting = server.AcceptSessionAsync(acknowledge: false);
//        using CancellationTokenSource cancellation = LiveTestHelpers.CreateTimeout();
//        Task<ProjectsLiveSessionClient> starting = LiveTestHelpers.ConnectAsync(project.ProjectsLiveClient, "agent", cancellationToken: cancellation.Token);
//        await LiveTestHelpers.AwaitAsync(accepting);

//        cancellation.Cancel();

//        Assert.CatchAsync<OperationCanceledException>(async () => await LiveTestHelpers.AwaitAsync(starting));
//    }

//    [Test]
//    public async Task ProjectNetworkTimeoutAlsoBoundsSessionStartup()
//    {
//        using LiveLoopbackServer server = new();
//        AIProjectClient project = new(server.Endpoint, new LiveTestTokenProvider(),
//            new AIProjectClientOptions { NetworkTimeout = TimeSpan.FromSeconds(2) });
//        Task<LiveLoopbackConnection> accepting = server.AcceptSessionAsync(acknowledge: false);
//        using CancellationTokenSource cancellation = LiveTestHelpers.CreateTimeout();
//        Task<ProjectsLiveSessionClient> starting = LiveTestHelpers.ConnectAsync(project.ProjectsLiveClient, "agent", cancellationToken: cancellation.Token);
//        await LiveTestHelpers.AwaitAsync(accepting);

//        Assert.CatchAsync<OperationCanceledException>(async () => await LiveTestHelpers.AwaitAsync(starting));
//        Assert.That(cancellation.IsCancellationRequested, Is.False, "The project's timeout, not the test's deadline, must stop startup.");
//    }

//    [Test]
//    public async Task FailedHttpUpgradeIsNotReportedAsAStartedSession()
//    {
//        using LiveLoopbackServer server = new();
//        AIProjectClient project = new(server.Endpoint, new LiveTestTokenProvider());
//        Task<HttpListenerContext> request = server.GetRequestAsync();
//        using CancellationTokenSource timeout = LiveTestHelpers.CreateTimeout();
//        Task<ProjectsLiveSessionClient> starting = LiveTestHelpers.ConnectAsync(project.ProjectsLiveClient, "agent", cancellationToken: timeout.Token);
//        HttpListenerContext context = await LiveTestHelpers.AwaitAsync(request);
//        context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
//        context.Response.Close();

//        Assert.ThrowsAsync<WebSocketException>(async () => await LiveTestHelpers.AwaitAsync(starting));
//    }

//    [TestCase("""{"type":"error","event_id":"startup-error","error":{"type":"invalid_request_error","code":"invalid_session","message":"Session rejected."}}""", typeof(InvalidOperationException))]
//    [TestCase("""{"type":"session.closed"}""", typeof(InvalidDataException))]
//    [TestCase("{", typeof(JsonException))]
//    public async Task InvalidStartupEventFailsInsteadOfReturningSession(string firstEvent, Type exceptionType)
//    {
//        using LiveLoopbackServer server = new();
//        AIProjectClient project = new(server.Endpoint, new LiveTestTokenProvider());
//        Task<LiveLoopbackConnection> accepting = server.AcceptSessionAsync(acknowledge: false);
//        using CancellationTokenSource timeout = LiveTestHelpers.CreateTimeout();
//        Task<ProjectsLiveSessionClient> starting = LiveTestHelpers.ConnectAsync(project.ProjectsLiveClient, "agent", cancellationToken: timeout.Token);
//        LiveLoopbackConnection connection = await LiveTestHelpers.AwaitAsync(accepting);
//        await LiveTestHelpers.SendTextAsync(connection.Socket, firstEvent, timeout.Token);

//        Exception exception = Assert.CatchAsync(async () => await LiveTestHelpers.AwaitAsync(starting));
//        Assert.That(exception, Is.InstanceOf(exceptionType));
//    }

//    [Test]
//    public async Task PeerClosingBeforeAcknowledgmentFailsStartup()
//    {
//        using LiveLoopbackServer server = new();
//        AIProjectClient project = new(server.Endpoint, new LiveTestTokenProvider());
//        Task<LiveLoopbackConnection> accepting = server.AcceptSessionAsync(acknowledge: false);
//        using CancellationTokenSource timeout = LiveTestHelpers.CreateTimeout();
//        Task<ProjectsLiveSessionClient> starting = LiveTestHelpers.ConnectAsync(project.ProjectsLiveClient, "agent", cancellationToken: timeout.Token);
//        LiveLoopbackConnection connection = await LiveTestHelpers.AwaitAsync(accepting);
//        await connection.Socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "No session.", timeout.Token);

//        Assert.ThrowsAsync<InvalidOperationException>(async () => await LiveTestHelpers.AwaitAsync(starting));
//    }
//}

//internal sealed class LiveTestTokenProvider : AuthenticationTokenProvider
//{
//    private readonly Func<CancellationToken, Task<AuthenticationToken>> _getToken;
//    private readonly Func<IReadOnlyDictionary<string, object>, GetTokenOptions> _createOptions;
//    private int _asyncCalls;
//    private int _syncCalls;
//    private int _factoryCalls;

//    public LiveTestTokenProvider(Func<CancellationToken, Task<AuthenticationToken>> getToken = null,
//        Func<IReadOnlyDictionary<string, object>, GetTokenOptions> createOptions = null)
//    {
//        _getToken = getToken;
//        _createOptions = createOptions;
//    }

//    public int AsyncCalls => Volatile.Read(ref _asyncCalls);
//    public int SyncCalls => Volatile.Read(ref _syncCalls);
//    public int FactoryCalls => Volatile.Read(ref _factoryCalls);
//    public GetTokenOptions LastOptions { get; private set; }
//    public CancellationToken LastCancellationToken { get; private set; }

//    public override GetTokenOptions CreateTokenOptions(IReadOnlyDictionary<string, object> properties)
//    {
//        Interlocked.Increment(ref _factoryCalls);
//        return _createOptions != null ? _createOptions(properties) : new GetTokenOptions(properties);
//    }

//    public override AuthenticationToken GetToken(GetTokenOptions options, CancellationToken cancellationToken)
//    {
//        Interlocked.Increment(ref _syncCalls);
//        throw new AssertionException("Live startup must use asynchronous authentication.");
//    }

//    public override ValueTask<AuthenticationToken> GetTokenAsync(GetTokenOptions options, CancellationToken cancellationToken)
//    {
//        Interlocked.Increment(ref _asyncCalls);
//        LastOptions = options;
//        LastCancellationToken = cancellationToken;
//        cancellationToken.ThrowIfCancellationRequested();
//        return _getToken != null
//            ? new ValueTask<AuthenticationToken>(_getToken(cancellationToken))
//            : new ValueTask<AuthenticationToken>(new AuthenticationToken(
//                "live-test-token", "TestScheme", DateTimeOffset.UtcNow.AddHours(1), null));
//    }
//}

//internal sealed class LiveLoopbackServer : IDisposable
//{
//    private readonly HttpListener _listener = new();
//    private readonly List<WebSocket> _sockets = new();

//    public LiveLoopbackServer()
//    {
//        TcpListener portReservation = new(IPAddress.Loopback, 0);
//        portReservation.Start();
//        int port = ((IPEndPoint)portReservation.LocalEndpoint).Port;
//        portReservation.Stop();
//        _listener.Prefixes.Add($"http://127.0.0.1:{port}/");
//        _listener.Start();
//        Endpoint = new Uri($"http://127.0.0.1:{port}/api/projects/project");
//    }

//    public Uri Endpoint { get; }

//    public Task<HttpListenerContext> GetRequestAsync() => _listener.GetContextAsync();

//    public async Task<LiveLoopbackConnection> AcceptSessionAsync(bool acknowledge = true)
//    {
//        HttpListenerContext context = await LiveTestHelpers.AwaitAsync(GetRequestAsync());
//        Assert.That(context.Request.IsWebSocketRequest, Is.True);
//        HttpListenerWebSocketContext accepted = await LiveTestHelpers.AwaitAsync(context.AcceptWebSocketAsync(null));
//        WebSocket socket = accepted.WebSocket;
//        lock (_sockets)
//        {
//            _sockets.Add(socket);
//        }
//        using CancellationTokenSource timeout = LiveTestHelpers.CreateTimeout();
//        if (acknowledge)
//        {
//            await LiveTestHelpers.SendTextAsync(socket, LiveTestHelpers.SessionStartedJson, timeout.Token);
//        }
//        return new LiveLoopbackConnection(context.Request, socket);
//    }

//    public void Dispose()
//    {
//        lock (_sockets)
//        {
//            foreach (WebSocket socket in _sockets)
//            {
//                socket.Dispose();
//            }
//        }
//        _listener.Close();
//    }
//}

//internal sealed class LiveLoopbackConnection
//{
//    public LiveLoopbackConnection(HttpListenerRequest request, WebSocket socket)
//    {
//        Request = request;
//        Socket = socket;
//    }

//    public HttpListenerRequest Request { get; }
//    public WebSocket Socket { get; }
//}

//internal static class LiveTestHelpers
//{
//    internal const string SessionStartedJson = """{"type":"session.started","event_id":"started-event","session":{"id":"live-session","model":"gpt-live-1","expires_at":2000000000,"status":"active"},"conversation_id":"foundry-conversation"}""";
//    internal const string SessionClosedJson = """{"type":"session.closed","event_id":"closed-event","reason":"close_requested","session":{"id":"live-session","model":"gpt-live-1","expires_at":2000000000,"status":"active"},"usage":{"seconds":0}}""";

//    internal static Task<ProjectsLiveSessionClient> ConnectAsync(ProjectsLiveClient client, string agentName,
//        ProjectsLiveSessionClientOptions options = null, CancellationToken cancellationToken = default)
//    {
//        // Test the connection layer with fake loopback credentials; public startup always requires TLS.
//        FieldInfo apiVersion = typeof(ProjectsLiveClient).GetField("_apiVersion", BindingFlags.Instance | BindingFlags.NonPublic);
//        Uri uri = BuildEndpoint(client.Endpoint, agentName, (string)apiVersion.GetValue(client), options);
//        MethodInfo method = typeof(ProjectsLiveClient).GetMethod("ConnectAsync", BindingFlags.Instance | BindingFlags.NonPublic);
//        try
//        {
//            return (Task<ProjectsLiveSessionClient>)method.Invoke(client, new object[] { uri, options, cancellationToken });
//        }
//        catch (TargetInvocationException exception) when (exception.InnerException != null)
//        {
//            ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
//            throw;
//        }
//    }

//    internal static ProjectsLiveSessionClient CreateSession(WebSocket socket) =>
//        (ProjectsLiveSessionClient)Activator.CreateInstance(typeof(ProjectsLiveSessionClient),
//            BindingFlags.Instance | BindingFlags.NonPublic, null, new object[] { socket }, null);

//    internal static Task InitializeAsync(ProjectsLiveSessionClient session, CancellationToken cancellationToken)
//    {
//        MethodInfo method = typeof(ProjectsLiveSessionClient).GetMethod("InitializeAsync", BindingFlags.Instance | BindingFlags.NonPublic);
//        try
//        {
//            return (Task)method.Invoke(session, new object[] { cancellationToken });
//        }
//        catch (TargetInvocationException exception) when (exception.InnerException != null)
//        {
//            ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
//            throw;
//        }
//    }

//    internal static Uri BuildEndpoint(Uri endpoint, string agentName, string apiVersion, ProjectsLiveSessionClientOptions options)
//    {
//        MethodInfo method = typeof(ProjectsLiveClient).GetMethod("BuildEndpoint", BindingFlags.Static | BindingFlags.NonPublic);
//        try
//        {
//            return (Uri)method.Invoke(null, new object[] { endpoint, agentName, apiVersion, options });
//        }
//        catch (TargetInvocationException exception) when (exception.InnerException != null)
//        {
//            ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
//            throw;
//        }
//    }

//    internal static CancellationTokenSource CreateTimeout() => new(TimeSpan.FromSeconds(10));

//    internal static TaskCompletionSource<bool> CreateSignal() => new(TaskCreationOptions.RunContinuationsAsynchronously);

//    internal static async Task AwaitAsync(Task operation)
//    {
//        Task completed = await Task.WhenAny(operation, Task.Delay(TimeSpan.FromSeconds(15)));
//        Assert.That(completed, Is.SameAs(operation), "The deterministic Live operation did not complete before its deadline.");
//        await operation;
//    }

//    internal static async Task<T> AwaitAsync<T>(Task<T> operation)
//    {
//        await AwaitAsync((Task)operation);
//        return await operation;
//    }

//    internal static string EventType(LiveServerEvent serverEvent) =>
//        EventType(ModelReaderWriter.Write(serverEvent, ModelReaderWriterOptions.Json, AzureAIProjectsAgentsContext.Default));

//    internal static string EventType(BinaryData data)
//    {
//        using JsonDocument document = JsonDocument.Parse(data);
//        return document.RootElement.GetProperty("type").GetString();
//    }

//    internal static Task SendTextAsync(WebSocket socket, string text, CancellationToken cancellationToken) =>
//        socket.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(text)), WebSocketMessageType.Text, true, cancellationToken);

//    internal static async Task<BinaryData> ReceiveTextAsync(WebSocket socket, CancellationToken cancellationToken)
//    {
//        byte[] buffer = new byte[8192];
//        using MemoryStream stream = new();
//        WebSocketReceiveResult result;
//        do
//        {
//            result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken);
//            Assert.That(result.MessageType, Is.EqualTo(WebSocketMessageType.Text));
//            stream.Write(buffer, 0, result.Count);
//        }
//        while (!result.EndOfMessage);
//        return BinaryData.FromBytes(stream.ToArray());
//    }
//}
