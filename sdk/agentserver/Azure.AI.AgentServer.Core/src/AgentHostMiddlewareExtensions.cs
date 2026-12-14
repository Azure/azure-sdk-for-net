// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.AI.AgentServer.Core.Internal;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Azure.AI.AgentServer.Core;

/// <summary>
/// Extension methods for standalone (Tier 3) server setups that do not use
/// <see cref="AgentHostBuilder"/>. Registers all Core middleware services
/// and adds them to the pipeline in one call each.
/// </summary>
/// <remarks>
/// <para>
/// Tier 1 and Tier 2 setups (using <see cref="AgentHost"/> or
/// <see cref="AgentHostBuilder"/>) get this automatically — these methods
/// are only needed when building on raw <c>WebApplicationBuilder</c>.
/// </para>
/// <para>
/// Usage:
/// <code>
/// builder.Services.AddAgentServerCore();
/// var app = builder.Build();
/// app.UseAgentServerCore();
/// </code>
/// </para>
/// </remarks>
public static class AgentHostMiddlewareExtensions
{
    private const string RegistrationMarker = "Azure.AI.AgentServer.Core.Registered";

    /// <summary>
    /// Registers all Core middleware services: request ID, server version,
    /// request ID baggage propagation, session ID baggage propagation, and
    /// inbound request logging.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddAgentServerCore(this IServiceCollection services)
    {
        services.TryAddSingleton<ServerVersionRegistry>();
        services.TryAddSingleton<RequestContextMiddleware>();
        services.TryAddSingleton<RequestIdMiddleware>();
        services.TryAddSingleton<ServerVersionMiddleware>();
        services.TryAddSingleton<RequestIdBaggagePropagator>();
        services.TryAddSingleton<SessionIdBaggagePropagator>();
        services.TryAddSingleton<W3CBaggagePropagator>();
        services.TryAddSingleton<InboundRequestLoggingMiddleware>();
#pragma warning disable AAAS002 // Register the SDK's default implementation of the experimental lifecycle contract.
        services.TryAddSingleton<IAgentSnapshotLifecycle, NoOpAgentSnapshotLifecycle>();
#pragma warning restore AAAS002
        services.TryAddSingleton<SnapshotLifecycleCoordinator>();
        services.TryAddSingleton<SnapshotLifecycleMiddleware>();
        // Transient so it can be added to any HttpClient via AddHttpMessageHandler.
        services.TryAddTransient<FoundryCallIdHandler>();
        services.Configure<AgentHostOptions>(_ => { });
        return services;
    }

    /// <summary>
    /// Adds all Core middleware to the pipeline in the correct order and maps
    /// the platform snapshot lifecycle endpoints:
    /// request ID → server version → request ID baggage → session ID baggage
    /// → inbound request logging → WebSocket upgrade handling.
    /// </summary>
    /// <param name="app">The application builder.</param>
    /// <returns>The application builder for chaining.</returns>
    public static IApplicationBuilder UseAgentServerCore(this IApplicationBuilder app)
    {
        if (app.Properties.ContainsKey(RegistrationMarker))
        {
            return app;
        }

        app.Properties.Add(RegistrationMarker, true);

        app.UseMiddleware<RequestIdMiddleware>();
        app.UseMiddleware<ServerVersionMiddleware>();
        // Capture platform identity headers before protocol handling so the call id is
        // available to handlers and outbound Foundry-bound clients. Keep this after the
        // response-header middleware so rejected requests still receive standard headers.
        app.UseMiddleware<RequestContextMiddleware>();
        app.UseMiddleware<W3CBaggagePropagator>();
        app.UseMiddleware<RequestIdBaggagePropagator>();
        app.UseMiddleware<SessionIdBaggagePropagator>();
        app.UseMiddleware<InboundRequestLoggingMiddleware>();
        app.UseMiddleware<SnapshotLifecycleMiddleware>();

        // Enable WebSocket upgrade handling so protocol endpoints (e.g., Invocations
        // `/invocations_ws`) can call `HttpContext.WebSockets.AcceptWebSocketAsync()`.
        // `KeepAliveInterval` comes from FOUNDRY env (`WS_KEEPALIVE_INTERVAL`); a
        // disabled (InfiniteTimeSpan) value suppresses Kestrel's RFC 6455 Ping/Pong
        // frames so the spec's "disabled by default" contract holds.
        app.UseWebSockets(new WebSocketOptions
        {
            KeepAliveInterval = FoundryEnvironment.WebSocketKeepAliveInterval,
        });

        return app;
    }
}
