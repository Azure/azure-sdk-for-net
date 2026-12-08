// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.ClientModel.TestFramework.Mocks;
using NUnit.Framework;

#pragma warning disable AAIP001

namespace Azure.AI.Projects.Agents.Tests;

public class TelephonyCallHistoryPaginationTests
{
    [Test]
    public async Task HistoryPreservesBeforeBoundaryFiltersAndTerminalPages(
        [Values(false, true)] bool isAsync,
        [Values(false, true)] bool withBefore,
        [Values("public", "internalTyped", "internalProtocol")] string surface)
    {
        string[] responses =
        [
            """{"data":[{"id":"call-1","provider":"twilio","status":"success","phase":"completed","started_at":1700000000}],"first_id":"first/+?=","last_id":"last/+?=","has_more":true}""",
            """{"data":[{"id":"call-2","provider":"twilio","status":"success","phase":"completed","started_at":1700000001}],"first_id":"terminal-first","last_id":"terminal-last","has_more":false}"""
        ];
        int index = 0;
        MockPipelineTransport transport = new(_ =>
        {
            Assert.That(index, Is.LessThan(responses.Length), "A terminal page must not trigger another request.");
            return new MockPipelineResponse(200).WithContent(responses[index++]);
        })
        { ExpectSyncPipeline = !isAsync };
        AgentAdministrationClient administration = new(
            new Uri("https://example.services.ai.azure.com/api/projects/project"),
            new FakeTokenProvider(), new() { Transport = transport });
        InternalVoiceAgentsTelephonyClient client = (InternalVoiceAgentsTelephonyClient)administration.GetBetaVoiceAgentTelephony();
        using CancellationTokenSource cancellation = new();
        RequestOptions options = new() { CancellationToken = cancellation.Token };
        options.SetHeader("x-pagination-test", "retained");
        transport.OnSendingRequest = message => Assert.That(message.CancellationToken.CanBeCanceled, Is.True);
        DateTimeOffset startedAfter = DateTimeOffset.FromUnixTimeSeconds(1700000000);
        DateTimeOffset startedBefore = DateTimeOffset.FromUnixTimeSeconds(1700000100);
        string after = withBefore ? null : "initial";
        string before = withBefore ? "initial" : null;
        List<string> ids = [];
        if (surface == "internalProtocol")
        {
            if (isAsync)
            {
                await foreach (ClientResult page in client.GetTelephonyCallsAsync(
                    "agent", "VoiceAgents=V1Preview", "twilio", "success", startedAfter, startedBefore,
                    7, "asc", after, before, options).GetRawPagesAsync())
                {
                    AddRawPage(page);
                }
            }
            else
            {
                foreach (ClientResult page in client.GetTelephonyCalls(
                    "agent", "VoiceAgents=V1Preview", "twilio", "success", startedAfter, startedBefore,
                    7, "asc", after, before, options).GetRawPages())
                {
                    AddRawPage(page);
                }
            }
        }
        else if (isAsync)
        {
            AsyncCollectionResult<TelephonyCallSummary> calls = surface == "public"
                ? client.GetTelephonyCallsAsync("agent", TelephonyProvider.Twilio, TelephonyCallStatus.Success,
                    startedAfter, startedBefore, 7, AgentListOrder.Ascending, after, before, cancellation.Token)
                : client.GetTelephonyCallsAsync("agent", AgentDefinitionOptInKeys.VoiceAgentsV1Preview,
                    TelephonyProvider.Twilio, TelephonyCallStatus.Success, startedAfter, startedBefore,
                    7, AgentListOrder.Ascending, after, before, cancellation.Token);
            await foreach (TelephonyCallSummary call in calls)
            {
                ids.Add(call.Id);
            }
        }
        else
        {
            CollectionResult<TelephonyCallSummary> calls = surface == "public"
                ? client.GetTelephonyCalls("agent", TelephonyProvider.Twilio, TelephonyCallStatus.Success,
                    startedAfter, startedBefore, 7, AgentListOrder.Ascending, after, before, cancellation.Token)
                : client.GetTelephonyCalls("agent", AgentDefinitionOptInKeys.VoiceAgentsV1Preview,
                    TelephonyProvider.Twilio, TelephonyCallStatus.Success, startedAfter, startedBefore,
                    7, AgentListOrder.Ascending, after, before, cancellation.Token);
            ids.AddRange(calls.Select(call => call.Id));
        }
        Assert.That(ids, Is.EqualTo(new[] { "call-1", "call-2" }));
        Assert.That(transport.Requests, Has.Count.EqualTo(2));
        for (int page = 0; page < transport.Requests.Count; page++)
        {
            MockPipelineRequest request = transport.Requests[page];
            Dictionary<string, string> query = request.Uri.Query.TrimStart('?').Split('&')
                .Select(pair => pair.Split(new[] { '=' }, 2))
                .ToDictionary(pair => Uri.UnescapeDataString(pair[0]), pair => Uri.UnescapeDataString(pair[1]));
            Assert.Multiple(() =>
            {
                Assert.That(request.Uri.AbsolutePath, Does.EndWith("/agents/agent/telephony/calls"));
                Assert.That(query["provider"], Is.EqualTo("twilio"));
                Assert.That(query["status"], Is.EqualTo("success"));
                Assert.That(query["limit"], Is.EqualTo("7"));
                Assert.That(query["order"], Is.EqualTo("asc"));
                Assert.That(query["started_after"], Is.EqualTo("1700000000"));
                Assert.That(query["started_before"], Is.EqualTo("1700000100"));
                if (surface != "public")
                {
                    Assert.That(request.Headers.TryGetValue("Foundry-Features", out string features), Is.True);
                    Assert.That(features, Does.Contain("VoiceAgents=V1Preview"));
                }
                if (surface == "internalProtocol")
                {
                    Assert.That(request.Headers.TryGetValue("x-pagination-test", out string header), Is.True);
                    Assert.That(header, Is.EqualTo("retained"));
                }
                if (withBefore)
                {
                    Assert.That(query["before"], Is.EqualTo("initial"));
                }
                else
                {
                    Assert.That(query, Does.Not.ContainKey("before"));
                }
                if (withBefore && page == 0)
                {
                    Assert.That(query, Does.Not.ContainKey("after"));
                }
                else
                {
                    Assert.That(query["after"], Is.EqualTo(page == 0 ? "initial" : "last/+?="));
                }
            });
        }

        void AddRawPage(ClientResult page)
        {
            using JsonDocument document = JsonDocument.Parse(page.GetRawResponse().Content);
            ids.AddRange(document.RootElement.GetProperty("data").EnumerateArray()
                .Select(item => item.GetProperty("id").GetString()));
        }
    }

    private sealed class FakeTokenProvider : AuthenticationTokenProvider
    {
        public override GetTokenOptions CreateTokenOptions(IReadOnlyDictionary<string, object> properties) => new(properties);
        public override AuthenticationToken GetToken(GetTokenOptions options, CancellationToken cancellationToken)
            => new("fake-token", "Bearer", DateTimeOffset.UtcNow.AddHours(1), null);
        public override ValueTask<AuthenticationToken> GetTokenAsync(GetTokenOptions options, CancellationToken cancellationToken)
            => new(GetToken(options, cancellationToken));
    }
}
