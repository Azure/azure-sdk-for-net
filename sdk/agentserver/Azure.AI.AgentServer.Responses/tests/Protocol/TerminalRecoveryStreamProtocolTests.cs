// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Globalization;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Azure.AI.AgentServer.Core;
using Azure.AI.AgentServer.Core.Streaming;
using Azure.AI.AgentServer.Responses.Internal;
using Azure.AI.AgentServer.Responses.Internal.Resilience;
using Azure.AI.AgentServer.Responses.Models;
using Azure.AI.AgentServer.Responses.Tests.E2E.ResilienceContract;
using Azure.AI.AgentServer.Responses.Tests.Helpers;

namespace Azure.AI.AgentServer.Responses.Tests.Protocol;

/// <summary>
/// Cold-start recovery of a response whose durable record is already terminal, or that recovery marks
/// failed. The handler must not run, a stored terminal must not be rewritten, and a client that
/// reconnects with <c>GET /responses/{id}?stream=true</c> must see exactly one terminal event followed
/// by a clean end of stream.
/// </summary>
[NonParallelizable]
public sealed class TerminalRecoveryStreamProtocolTests : CrashRecoveryE2ETestBase
{
    private const string UserIdHeader = "x-agent-user-id";
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    private static readonly string[] Dispositions =
    [
        ResponseRecoveryPayload.DispositionReinvoke,
        ResponseRecoveryPayload.DispositionMarkFailed,
    ];

    private static IEnumerable<TestCaseData> TerminalCases()
    {
        foreach (string disposition in Dispositions)
        {
            yield return new TestCaseData(disposition, ResponseStatus.Completed, "response.completed", "completed");
            yield return new TestCaseData(disposition, ResponseStatus.Failed, "response.failed", "failed");
            yield return new TestCaseData(disposition, ResponseStatus.Incomplete, "response.incomplete", "incomplete");
            yield return new TestCaseData(disposition, ResponseStatus.Cancelled, "response.failed", "cancelled");
        }
    }

    [TestCaseSource(nameof(TerminalCases))]
    public async Task TerminalResponse_OpenStream_ReplaysStoredTerminalThenEnds(
        string disposition, ResponseStatus status, string eventType, string wireStatus)
    {
        string responseId = IdGenerator.NewResponseId();
        await SeedResponseAsync(responseId, status);
        await SeedInterruptedStreamAsync(responseId);
        await SeedTaskAsync(responseId, disposition);
        Dictionary<string, string> storedBefore = ReadStoredFiles();

        var handler = new TestHandler();
        using var factory = NewRecoveringHost(handler);
        using HttpClient client = factory.CreateClient();
        await WaitForRecoveryEntryCountAsync(0, "a terminal response must settle its recovery task");

        List<SseEvent> events = await ReplayAsync(client, responseId);
        AssertSingleTrailingTerminal(events, eventType, wireStatus);
        Assert.That(SequenceNumbers(events), Is.EqualTo(Enumerable.Range(0, 4)),
            "the terminal must continue the pre-crash sequence");

        List<SseEvent> resumed = await ReplayAsync(client, responseId, startingAfter: 2);
        Assert.That(resumed.Select(e => e.EventType), Is.EqualTo(new[] { eventType }),
            "a client that resumes after the pre-crash watermark must receive only the terminal");

        Assert.That(handler.CallCount, Is.Zero);
        Assert.That(ReadStoredFiles(), Is.EqualTo(storedBefore), "the stored terminal must not be rewritten");
    }

    [TestCaseSource(nameof(TerminalCases))]
    public async Task TerminalResponse_TerminalAlreadyOnOpenStream_IsNotDuplicated(
        string disposition, ResponseStatus status, string eventType, string wireStatus)
    {
        // The terminal event reaches the task stream before Core closes it, so a crash in between
        // leaves an open stream that already ends with the terminal event.
        string responseId = IdGenerator.NewResponseId();
        ResponseObject response = await SeedResponseAsync(responseId, status);
        await SeedInterruptedStreamAsync(responseId);
        await AppendToStreamAsync(responseId, NewTerminalEvent(response), close: false);
        await SeedTaskAsync(responseId, disposition);

        var handler = new TestHandler();
        using var factory = NewRecoveringHost(handler);
        using HttpClient client = factory.CreateClient();
        await WaitForRecoveryEntryCountAsync(0, "a terminal response must settle its recovery task");

        List<SseEvent> events = await ReplayAsync(client, responseId);
        AssertSingleTrailingTerminal(events, eventType, wireStatus);
        Assert.That(SequenceNumbers(events), Is.EqualTo(Enumerable.Range(0, 4)));
        Assert.That(handler.CallCount, Is.Zero);
    }

    [Test]
    public async Task TerminalResponse_ClosedStream_KeepsExistingTerminal()
    {
        string responseId = IdGenerator.NewResponseId();
        ResponseObject response = await SeedResponseAsync(responseId, ResponseStatus.Completed);
        await SeedInterruptedStreamAsync(responseId);
        await AppendToStreamAsync(responseId, NewTerminalEvent(response), close: true);
        await SeedTaskAsync(responseId, ResponseRecoveryPayload.DispositionReinvoke);

        using var factory = NewRecoveringHost(new TestHandler());
        using HttpClient client = factory.CreateClient();
        await WaitForRecoveryEntryCountAsync(0, "a terminal response must settle its recovery task");

        List<SseEvent> events = await ReplayAsync(client, responseId);
        AssertSingleTrailingTerminal(events, "response.completed", "completed");
        Assert.That(SequenceNumbers(events), Is.EqualTo(Enumerable.Range(0, 4)));
    }

    [TestCase(true)]
    [TestCase(false)]
    public async Task TerminalResponse_NoStream_DoesNotLeaveOneBehind(bool stream)
    {
        string responseId = IdGenerator.NewResponseId();
        await SeedResponseAsync(responseId, ResponseStatus.Completed);
        await SeedTaskAsync(responseId, ResponseRecoveryPayload.DispositionReinvoke, stream: stream);

        var handler = new TestHandler();
        using var factory = NewRecoveringHost(handler);
        using HttpClient client = factory.CreateClient();
        await WaitForRecoveryEntryCountAsync(0, "a terminal response must settle its recovery task");

        using HttpResponseMessage replay = await client.GetAsync($"/responses/{responseId}?stream=true");
        Assert.That(replay.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        string streams = Path.Combine(ResponsesDir, "streams");
        Assert.That(
            Directory.Exists(streams) ? Directory.GetFiles(streams, "*.jsonl") : [],
            Is.Empty);
        Assert.That(handler.CallCount, Is.Zero);
    }

    [TestCase(null)]
    [TestCase("user-a")]
    public async Task MarkFailed_OpenStream_ReplaysFailedTerminalThenEnds(string? userId)
    {
        string responseId = IdGenerator.NewResponseId();
        await SeedResponseAsync(responseId, ResponseStatus.InProgress, userId);
        await SeedInterruptedStreamAsync(new ResponseStorePartition(userId).GetLifecycleId(responseId));
        await SeedTaskAsync(responseId, ResponseRecoveryPayload.DispositionMarkFailed, userId);

        var handler = new TestHandler();
        using var factory = NewRecoveringHost(handler);
        using HttpClient client = factory.CreateClient();
        if (userId is not null)
        {
            client.DefaultRequestHeaders.Add(UserIdHeader, userId);
        }

        await WaitForRecoveryEntryCountAsync(0, "mark-failed must settle its recovery task");

        List<SseEvent> events = await ReplayAsync(client, responseId);
        AssertSingleTrailingTerminal(events, "response.failed", "failed");
        Assert.That(SequenceNumbers(events), Is.EqualTo(Enumerable.Range(0, 4)));
        using JsonDocument terminal = JsonDocument.Parse(events[^1].Data);
        JsonElement error = terminal.RootElement.GetProperty("response").GetProperty("error");
        Assert.That(error.GetProperty("code").GetString(), Is.EqualTo("server_error"));
        Assert.That(error.GetProperty("shutdown_reason").GetString(), Is.EqualTo("crash_recovery"));
        Assert.That(handler.CallCount, Is.Zero);
    }

    [TestCase(ResponseStatus.InProgress)]
    [TestCase(ResponseStatus.Queued)]
    public async Task NonTerminalResponse_StillReinvokesHandler(ResponseStatus status)
    {
        string responseId = IdGenerator.NewResponseId();
        await SeedResponseAsync(responseId, status);
        await SeedInterruptedStreamAsync(responseId);
        await SeedTaskAsync(responseId, ResponseRecoveryPayload.DispositionReinvoke);

        var handler = new TestHandler { EventFactory = (_, context, _) => ResumeAsync(context) };
        using var factory = NewRecoveringHost(handler);
        using HttpClient client = factory.CreateClient();
        await WaitForRecoveryEntryCountAsync(0, "the recovered response must complete");

        List<SseEvent> events = await ReplayAsync(client, responseId);
        AssertSingleTrailingTerminal(events, "response.completed", "completed");
        Assert.That(handler.CallCount, Is.EqualTo(1));
    }

    private static async IAsyncEnumerable<ResponseStreamEvent> ResumeAsync(
        ResponseContext context, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var stream = new ResponseEventStream(context, context.PersistedResponse!);
        yield return stream.EmitCreated();
        yield return stream.EmitInProgress();
        await Task.Yield();
        yield return stream.EmitCompleted();
    }

    private async Task<ResponseObject> SeedResponseAsync(
        string responseId, ResponseStatus status, string? userId = null)
    {
        var response = new ResponseObject
        {
            Id = responseId,
            Model = "test-model",
            Status = status,
            BackgroundModeEnabled = true,
        };
        await new FileResponsesProvider(ResponsesDir).CreateResponseAsync(
            new ResponseCreationContent(response, null, null),
            new PlatformContext(userId, callId: null));
        return response;
    }

    private Task SeedTaskAsync(
        string responseId, string disposition, string? userId = null, bool stream = true)
        => SeedInterruptedTaskAsync(new ResponseRecoveryPayload(
            responseId,
            disposition,
            new CreateResponse
            {
                Model = "test-model",
                BackgroundModeEnabled = true,
                StoredOutputEnabled = true,
                StreamingEnabled = stream,
            },
            userIdKey: userId));

    private async Task AppendToStreamAsync(string streamId, ResponseStreamEvent value, bool close)
    {
        AgentEventStreamRegistry registry = TestEventStreams.CreateFileBackedRegistry(ResponsesDir);
        AgentEventStream stream = await registry.GetOrCreateAsync(streamId);
        value.SequenceNumber = int.Parse(
            (await stream.GetLastEventIdAsync())!, CultureInfo.InvariantCulture) + 1;
        await stream.EmitAsync(ResponseWireStreamCodec.ToWireItem(value, SharedJsonOptions.Instance), close);
        ((IDisposable)stream).Dispose();
    }

    private static ResponseStreamEvent NewTerminalEvent(ResponseObject response) => response.Status switch
    {
        ResponseStatus.Completed => new ResponseCompletedEvent { Response = response },
        ResponseStatus.Incomplete => new ResponseIncompleteEvent { Response = response },
        _ => new ResponseFailedEvent { Response = response },
    };

    private Dictionary<string, string> ReadStoredFiles()
        => Directory.GetFiles(Path.Combine(ResponsesDir, "partitions-v1"), "*", SearchOption.AllDirectories)
            .ToDictionary(path => path, File.ReadAllText);

    private static async Task<List<SseEvent>> ReplayAsync(
        HttpClient client, string responseId, int? startingAfter = null)
    {
        string cursor = startingAfter is null ? string.Empty : $"&starting_after={startingAfter}";
        using HttpResponseMessage response = await client
            .GetAsync($"/responses/{responseId}?stream=true{cursor}")
            .WaitAsync(Timeout);
        string body = await response.Content.ReadAsStringAsync().WaitAsync(Timeout);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), body);
        return SseParser.Parse(body);
    }

    private static void AssertSingleTrailingTerminal(
        List<SseEvent> events, string eventType, string wireStatus)
    {
        string[] terminals = events
            .Select(e => e.EventType)
            .Where(type => type is "response.completed" or "response.failed" or "response.incomplete")
            .ToArray();
        Assert.That(terminals, Is.EqualTo(new[] { eventType }));
        Assert.That(events[^1].EventType, Is.EqualTo(eventType));
        using JsonDocument terminal = JsonDocument.Parse(events[^1].Data);
        Assert.That(terminal.RootElement.GetProperty("type").GetString(), Is.EqualTo(eventType));
        Assert.That(
            terminal.RootElement.GetProperty("response").GetProperty("status").GetString(),
            Is.EqualTo(wireStatus));
    }

    private static int[] SequenceNumbers(List<SseEvent> events)
        => events.Select(e =>
        {
            using JsonDocument document = JsonDocument.Parse(e.Data);
            return document.RootElement.GetProperty("sequence_number").GetInt32();
        }).ToArray();
}
