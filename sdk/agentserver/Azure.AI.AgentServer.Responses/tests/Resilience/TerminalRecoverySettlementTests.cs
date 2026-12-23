// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Net.ServerSentEvents;
using Azure.AI.AgentServer.Core;
using Azure.AI.AgentServer.Core.Streaming;
using Azure.AI.AgentServer.Core.Tasks;
using Azure.AI.AgentServer.Responses.Internal;
using Azure.AI.AgentServer.Responses.Internal.Resilience;
using Azure.AI.AgentServer.Responses.Models;
using Azure.AI.AgentServer.Responses.Tests.Helpers;
using Microsoft.Extensions.DependencyInjection;
using OpenAI.Responses;

namespace Azure.AI.AgentServer.Responses.Tests.Resilience;

/// <summary>
/// Drives <see cref="ResponsesResilientTaskHandler"/> directly to cover recovery outcomes that a full
/// host cannot isolate: streams that are already live in the registry, stream failures, and a provider
/// that returns no record.
/// </summary>
[NonParallelizable]
public sealed class TerminalRecoverySettlementTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    [TestCase(ResponseStatus.Completed, "response.completed")]
    [TestCase(ResponseStatus.Failed, "response.failed")]
    [TestCase(ResponseStatus.Incomplete, "response.incomplete")]
    [TestCase(ResponseStatus.Cancelled, "response.failed")]
    public async Task TerminalResponse_LiveStream_DeliversTerminalToSubscriberAndCloses(
        ResponseStatus status, string eventType)
    {
        await using var fixture = new Fixture(NewResponse(status));
        AgentEventStream stream = await fixture.Registry.GetOrCreateAsync(fixture.ResponseId);
        await stream.EmitAsync(new SseItem<string>("{}", "response.created") { EventId = "6" });
        Task<List<SseItem<string>>> subscriber = CollectAsync(stream);

        ResponseTaskOutput output = await fixture.RunAsync(ResponseRecoveryPayload.DispositionReinvoke);

        List<SseItem<string>> items = await subscriber.WaitAsync(Timeout);
        Assert.That(items.Select(item => item.EventType), Is.EqualTo(new[] { "response.created", eventType }));
        Assert.That(items[^1].EventId, Is.EqualTo("7"));
        Assert.That(output.Status, Is.EqualTo(status));
        Assert.That(output.WasDropped, Is.False);
        Assert.That(fixture.Handler.CallCount, Is.Zero);
        Assert.That(fixture.Provider.Updates, Is.Zero);
        Assert.DoesNotThrowAsync(async () => await stream.CloseAsync(),
            "Core closes the stream again after the task settles");
    }

    [Test]
    public async Task TerminalResponse_LastEventNotRetained_StillSettlesStream()
    {
        await using var fixture = new Fixture(
            NewResponse(ResponseStatus.Completed), options => options.UseInMemoryLive());
        AgentEventStream stream = await fixture.Registry.GetOrCreateAsync(fixture.ResponseId);
        await stream.EmitAsync(new SseItem<string>("{}", "response.created") { EventId = "0" });
        Task<List<SseItem<string>>> subscriber = CollectAsync(stream);

        await fixture.RunAsync(ResponseRecoveryPayload.DispositionReinvoke).WaitAsync(Timeout);

        List<SseItem<string>> items = await subscriber.WaitAsync(Timeout);
        Assert.That(items.Select(item => item.EventType), Is.EqualTo(new[] { "response.completed" }));
    }

    [Test]
    public async Task TerminalResponse_StreamLookupFails_StillSettlesTask()
    {
        await using var fixture = new Fixture(
            NewResponse(ResponseStatus.Completed), registry: new FailingRegistry());

        ResponseTaskOutput output = await fixture.RunAsync(ResponseRecoveryPayload.DispositionReinvoke);

        Assert.That(output.Status, Is.EqualTo(ResponseStatus.Completed));
    }

    [Test]
    public async Task MarkFailed_StreamLookupFails_StillPersistsFailure()
    {
        await using var fixture = new Fixture(
            NewResponse(ResponseStatus.InProgress), registry: new FailingRegistry());

        ResponseTaskOutput output = await fixture.RunAsync(ResponseRecoveryPayload.DispositionMarkFailed);

        Assert.That(output.WasDropped, Is.True);
        Assert.That(fixture.Provider.Updates, Is.EqualTo(1));
    }

    [TestCase(ResponseStatus.Completed, ResponseRecoveryPayload.DispositionReinvoke, "response.completed")]
    [TestCase(ResponseStatus.InProgress, ResponseRecoveryPayload.DispositionMarkFailed, "response.failed")]
    public async Task CancellationDuringSettlement_StillSettlesTaskAndStream(
        ResponseStatus status, string disposition, string eventType)
    {
        await using var fixture = new Fixture(NewResponse(status));
        AgentEventStream stream = await fixture.Registry.GetOrCreateAsync(fixture.ResponseId);
        await stream.EmitAsync(new SseItem<string>("{}", "response.created") { EventId = "0" });
        Task<List<SseItem<string>>> subscriber = CollectAsync(stream);

        // The provider ignores the token, so settlement is the first step that could observe it.
        ResponseTaskOutput output = await fixture.RunAsync(disposition, new CancellationToken(canceled: true));

        List<SseItem<string>> items = await subscriber.WaitAsync(Timeout);
        Assert.That(items.Select(item => item.EventType), Is.EqualTo(new[] { "response.created", eventType }));
        Assert.That(output.WasDropped, Is.EqualTo(disposition == ResponseRecoveryPayload.DispositionMarkFailed));
    }

    [TestCase(ResponseRecoveryPayload.DispositionReinvoke)]
    [TestCase(ResponseRecoveryPayload.DispositionMarkFailed)]
    public async Task ProviderReturnsNull_DropsWithoutHandlerOrWrite(string disposition)
    {
        await using var fixture = new Fixture(response: null);

        ResponseTaskOutput output = await fixture.RunAsync(disposition).WaitAsync(Timeout);

        Assert.That(output.WasDropped, Is.True);
        Assert.That(fixture.Handler.CallCount, Is.Zero);
        Assert.That(fixture.Provider.Updates, Is.Zero);
    }

    private static ResponseObject NewResponse(ResponseStatus status) => new()
    {
        Id = IdGenerator.NewResponseId(),
        Model = "test-model",
        Status = status,
        BackgroundModeEnabled = true,
    };

    private static Task<List<SseItem<string>>> CollectAsync(AgentEventStream stream)
    {
        // Subscribe registers synchronously for replay streams but on first MoveNextAsync for live
        // streams, so start enumerating before returning.
        return ReadAsync(stream.Subscribe());

        static async Task<List<SseItem<string>>> ReadAsync(IAsyncEnumerable<SseItem<string>> source)
        {
            var items = new List<SseItem<string>>();
            await foreach (SseItem<string> item in source)
            {
                items.Add(item);
            }

            return items;
        }
    }

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly TestWebApplicationFactory _factory;
        private readonly AsyncServiceScope _scope;

        public Fixture(
            ResponseObject? response,
            Action<AgentEventStreamOptions>? configureStreams = null,
            AgentEventStreamRegistry? registry = null)
        {
            ResponseId = response?.Id ?? IdGenerator.NewResponseId();
            Provider = new SingleResponseProvider(response);
            _factory = new TestWebApplicationFactory(Handler, configureTestServices: services =>
            {
                services.AddSingleton<ResponsesProvider>(Provider);
                if (registry is not null)
                {
                    services.AddSingleton(registry);
                }
                else
                {
                    services.AddAgentEventStreams(configureStreams ?? (options => options.UseInMemoryReplay()));
                }
            });
            _scope = _factory.Services.CreateAsyncScope();
            Registry = _factory.Services.GetRequiredService<AgentEventStreamRegistry>();
        }

        public string ResponseId { get; }

        public TestHandler Handler { get; } = new();

        public SingleResponseProvider Provider { get; }

        public AgentEventStreamRegistry Registry { get; }

        public Task<ResponseTaskOutput> RunAsync(string disposition, CancellationToken cancellationToken = default)
        {
            var payload = new ResponseRecoveryPayload(
                ResponseId,
                disposition,
                new CreateResponse
                {
                    Model = "test-model",
                    BackgroundModeEnabled = true,
                    StoredOutputEnabled = true,
                    StreamingEnabled = true,
                });
            var handler = ActivatorUtilities.CreateInstance<ResponsesResilientTaskHandler>(_scope.ServiceProvider);
            return handler.RunAsync(new RecoveredContext(payload, Registry), cancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            await _scope.DisposeAsync();
            _factory.Dispose();
        }
    }

    private sealed class RecoveredContext(ResponseRecoveryPayload payload, AgentEventStreamRegistry registry)
        : TaskContext<ResponseTaskInput>
    {
        public override ResponseTaskInput Input { get; } = new(payload);

        public override string TaskId => payload.ResponseId;

        public override string InputId => payload.ResponseId;

        public override EntryMode EntryMode => EntryMode.Recovered;

        public override TaskStreamWriter Stream { get; } = new RegistryStreamWriter(registry, payload.ResponseId);

        public override bool IsSteeredTurn => false;

        public override int PendingInputCount => 0;

        public override CancellationToken Shutdown => CancellationToken.None;
    }

    private sealed class RegistryStreamWriter(AgentEventStreamRegistry registry, string id) : TaskStreamWriter
    {
        public override async ValueTask EmitAsync(
            SseItem<string> item, CancellationToken cancellationToken = default)
            => await (await registry.GetOrCreateAsync(id, cancellationToken))
                .EmitAsync(item, cancellationToken: cancellationToken);

        public override async ValueTask<string?> GetLastEventIdAsync(CancellationToken cancellationToken = default)
            => await (await registry.GetOrCreateAsync(id, cancellationToken)).GetLastEventIdAsync(cancellationToken);
    }

    private sealed class FailingRegistry : AgentEventStreamRegistry
    {
        public override ValueTask<AgentEventStream> GetAsync(
            string id, CancellationToken cancellationToken = default)
            => throw new IOException("Simulated stream storage failure.");

        public override ValueTask<AgentEventStream> GetOrCreateAsync(
            string id, CancellationToken cancellationToken = default)
            => throw new IOException("Simulated stream storage failure.");

        public override ValueTask DeleteAsync(string id, CancellationToken cancellationToken = default)
            => throw new IOException("Simulated stream storage failure.");
    }

    private sealed class SingleResponseProvider(ResponseObject? response) : ResponsesProvider
    {
        public int Updates { get; private set; }

        public override Task<ResponseObject> GetResponseAsync(
            string responseId, PlatformContext context, CancellationToken cancellationToken = default)
            => Task.FromResult(response!);

        public override Task UpdateResponseAsync(
            ResponseObject response, PlatformContext context, CancellationToken cancellationToken = default)
        {
            Updates++;
            return Task.CompletedTask;
        }

        public override Task CreateResponseAsync(
            ResponseCreationContent content, PlatformContext context, CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public override Task DeleteResponseAsync(
            string responseId, PlatformContext context, CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public override Task<ResponseItemCollectionPage> GetInputItemsAsync(
            string responseId, PlatformContext context, int limit = 20, bool ascending = false,
            string? after = null, string? before = null, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public override Task<IEnumerable<OutputItem?>> GetItemsAsync(
            IEnumerable<string> itemIds, PlatformContext context, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public override Task<IEnumerable<string>> GetHistoryItemIdsAsync(
            string? previousResponseId, string? conversationId, int limit, PlatformContext context,
            CancellationToken cancellationToken = default)
            => Task.FromResult(Enumerable.Empty<string>());
    }
}
