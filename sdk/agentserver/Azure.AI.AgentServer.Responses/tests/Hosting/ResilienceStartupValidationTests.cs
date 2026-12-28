// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.AI.AgentServer.Core;
using Azure.AI.AgentServer.Responses.Internal.Resilience;
using Azure.AI.AgentServer.Responses.Models;
using Azure.AI.AgentServer.Responses.Tests.Helpers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenAI.Responses;

namespace Azure.AI.AgentServer.Responses.Tests.Hosting;

/// <summary>
/// T006 — Fail-loud startup validation for resilient background composition.
/// When <see cref="ResponsesServerOptions.IsResilientBackgroundEnabled"/> is enabled, the server must
/// refuse to start unless a durable (restart-surviving) <see cref="ResponsesProvider"/> is
/// composed, rather than silently downgrading to weaker durability.
/// </summary>
public sealed class ResilienceStartupValidationTests
{
    private static IHost BuildHost(Action<IServiceCollection> configureServices)
    {
        return new HostBuilder()
            .ConfigureWebHost(webHost =>
            {
                webHost.UseTestServer();
                webHost.ConfigureServices(services =>
                {
                    services.AddRouting();
                    configureServices(services);
                });
                webHost.Configure(app =>
                {
                    app.UseRouting();
                    app.UseEndpoints(endpoints => endpoints.MapResponsesServer());
                });
            })
            .Build();
    }

    [Test]
    public void ResilientBackground_With_InMemory_Provider_FailsLoudly()
    {
        var ex = Assert.Throws<InvalidOperationException>(() =>
        {
            using var host = BuildHost(services =>
            {
                services.AddSingleton<ResponseHandler>(new TestHandler());
                // Force the in-memory provider to win precedence, then enable resilience.
                services.AddResponsesServer(o => o.IsResilientBackgroundEnabled = true);
                services.AddSingleton<ResponsesProvider>(sp =>
                    sp.GetRequiredService<Azure.AI.AgentServer.Responses.Internal.InMemoryResponsesProvider>());
            });
            host.Start();
        });

        XAssert.Contains("IsResilientBackgroundEnabled", ex.Message);
        XAssert.Contains("in-memory", ex.Message);
    }

    [Test]
    public void ResilientBackground_With_FileBacked_Provider_Starts()
    {
        using var host = BuildHost(services =>
        {
            services.AddSingleton<ResponseHandler>(new TestHandler());
            services.AddResponsesServer(o => o.IsResilientBackgroundEnabled = true);
        });

        // Default local + IsResilientBackgroundEnabled selects the durable file-backed provider → OK.
        host.Start();
    }

    [Test]
    public void Non_Resilient_With_InMemory_Provider_Starts()
    {
        using var host = BuildHost(services =>
        {
            services.AddSingleton<ResponseHandler>(new TestHandler());
            services.AddResponsesServer(o => o.IsResilientBackgroundEnabled = false);
        });

        // Non-resilient explicitly allows in-memory → no fail-loud.
        host.Start();
    }

    [Test]
    public void ResilientBackground_With_Custom_Durable_Provider_Starts()
    {
        using var host = BuildHost(services =>
        {
            services.AddSingleton<ResponseHandler>(new TestHandler());
            services.AddSingleton<ResponsesProvider>(new DurableStubProvider());
            services.AddResponsesServer(o => o.IsResilientBackgroundEnabled = true);
        });

        // A consumer-supplied durable provider satisfies the resilient composition requirement.
        host.Start();
    }

    [Test]
    public void ResilientOptions_Enabled_Via_Separate_Configure_Path_ComposesTaskSubsystem()
    {
        // IsResilientBackgroundEnabled enables Core tasks during options post-configuration, so a separate
        // Configure call must compose the same runtime as AddResponsesServer(configure).
        using var host = BuildHost(services =>
        {
            services.AddSingleton<ResponseHandler>(new TestHandler());
            services.AddResponsesServer();
            services.Configure<ResponsesServerOptions>(o => o.IsResilientBackgroundEnabled = true);
        });

        host.Start();

        Assert.That(
            host.Services.GetRequiredKeyedService<Core.Tasks.TaskDefinition<ResponseTaskInput, ResponseTaskOutput>>(
                ResponsesResilientTaskHandler.OneShotTaskName),
            Is.Not.Null);
        Assert.That(
            host.Services.GetRequiredKeyedService<Core.Tasks.TaskDefinition<ResponseTaskInput, ResponseTaskOutput>>(
                ResponsesResilientTaskHandler.MultiTurnTaskName),
            Is.Not.Null);
    }

    private sealed class DurableStubProvider : ResponsesProvider
    {
        public override Task CreateResponseAsync(ResponseCreationContent request, PlatformContext context, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public override Task<ResponseObject> GetResponseAsync(string responseId, PlatformContext context, CancellationToken cancellationToken = default) => throw new ResourceNotFoundException(responseId);
        public override Task UpdateResponseAsync(ResponseObject response, PlatformContext context, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public override Task DeleteResponseAsync(string responseId, PlatformContext context, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public override Task<ResponseItemCollectionPage> GetInputItemsAsync(string responseId, PlatformContext context, int limit = 20, bool ascending = false, string? after = null, string? before = null, CancellationToken cancellationToken = default) => throw new ResourceNotFoundException(responseId);
        public override Task<IEnumerable<OutputItem?>> GetItemsAsync(IEnumerable<string> itemIds, PlatformContext context, CancellationToken cancellationToken = default) => Task.FromResult(Enumerable.Empty<OutputItem?>());
        public override Task<IEnumerable<string>> GetHistoryItemIdsAsync(string? previousResponseId, string? conversationId, int limit, PlatformContext context, CancellationToken cancellationToken = default) => Task.FromResult(Enumerable.Empty<string>());
    }
}
