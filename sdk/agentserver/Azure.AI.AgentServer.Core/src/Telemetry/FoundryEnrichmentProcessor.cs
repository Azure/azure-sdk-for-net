// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Diagnostics;
using OpenTelemetry;

namespace Azure.AI.AgentServer.Core.Internal;

/// <summary>
/// An OpenTelemetry span processor that enriches every span with Foundry
/// agent identity and project attributes. This processor is automatically
/// registered by <see cref="OpenTelemetryExtensions.AddAgentHostTelemetry"/>
/// so that all protocol packages receive the enrichment without additional
/// configuration.
/// </summary>
/// <remarks>
/// The processor reads <c>FOUNDRY_AGENT_NAME</c>, <c>FOUNDRY_AGENT_VERSION</c>,
/// and <c>FOUNDRY_PROJECT_ARM_ID</c> once at construction time and stamps
/// them onto every started <see cref="Activity"/>.
/// </remarks>
internal sealed class FoundryEnrichmentProcessor : BaseProcessor<Activity>
{
    private readonly string? _agentName;
    private readonly string? _agentVersion;
    private readonly string? _agentId;
    private readonly string? _projectId;
    private readonly string? _blueprintId;
    private readonly string? _tenantId;
    private readonly string? _agentType;

    public FoundryEnrichmentProcessor()
    {
        _agentName = FoundryEnvironment.AgentName;
        _agentVersion = FoundryEnvironment.AgentVersion;
        _projectId = FoundryEnvironment.ProjectArmId;
        _blueprintId = FoundryEnvironment.AgentBlueprintClientId;
        _tenantId = FoundryEnvironment.AgentTenantId;
        _agentType = FoundryEnvironment.IsHosted ? "hosted" : null;

        // Agent ID resolution: prefer instance client ID (managed identity),
        // fall back to name:version or just name.
        var instanceClientId = FoundryEnvironment.AgentInstanceClientId;
        if (!string.IsNullOrEmpty(instanceClientId))
        {
            _agentId = instanceClientId;
        }
        else
        {
            _agentId = _agentName is not null && _agentVersion is not null
                ? $"{_agentName}:{_agentVersion}"
                : _agentName;
        }
    }

    /// <inheritdoc/>
    public override void OnStart(Activity activity)
    {
        activity.SetTag(AgentHostTelemetry.FoundryAttributeName, AgentHostTelemetry.FoundryAttributeValue);

        if (_projectId is not null)
        {
            activity.SetTag("microsoft.foundry.project.id", _projectId);
        }

        // Session ID and conversation ID are correlation IDs propagated via
        // OTel baggage by the calling service / hosting packages. Stamp them
        // as span attributes so every span (root + framework child) carries
        // them without extra plumbing. The two are independent — no fallback
        // between them.
        var sessionOverride = PlatformSessionTelemetry.Override;
        if (sessionOverride is not null)
        {
            activity.SetTag(PlatformSessionTelemetry.TagName, sessionOverride);
            if (string.IsNullOrEmpty(activity.GetBaggageItem(PlatformSessionTelemetry.BaggageKey)))
            {
                activity.SetBaggage(PlatformSessionTelemetry.BaggageKey, sessionOverride);
            }
        }
        else
        {
            var sessionId = activity.GetBaggageItem(PlatformSessionTelemetry.BaggageKey);
            if (!string.IsNullOrWhiteSpace(sessionId))
            {
                activity.SetTag(PlatformSessionTelemetry.TagName, sessionId);
            }
        }

        var conversationId = activity.GetBaggageItem("azure.ai.agentserver.conversation_id");
        if (!string.IsNullOrWhiteSpace(conversationId))
        {
            activity.SetTag("gen_ai.conversation.id", conversationId);
        }
    }

    /// <inheritdoc/>
    /// <remarks>
    /// The Foundry marker is reaffirmed and agent identity tags are set in <c>OnEnd</c>
    /// so that they take precedence over any values an underlying framework
    /// (e.g. the OpenAI SDK) may have stamped during the span's lifetime.
    /// </remarks>
    public override void OnEnd(Activity activity)
    {
        activity.SetTag(AgentHostTelemetry.FoundryAttributeName, AgentHostTelemetry.FoundryAttributeValue);

        if (_agentName is not null)
        {
            activity.SetTag("gen_ai.agent.name", _agentName);
        }

        if (_agentVersion is not null)
        {
            activity.SetTag("gen_ai.agent.version", _agentVersion);
        }

        if (_agentId is not null)
        {
            activity.SetTag("gen_ai.agent.id", _agentId);
        }

        if (!string.IsNullOrEmpty(_blueprintId))
        {
            activity.SetTag("microsoft.a365.agent.blueprint.id", _blueprintId);
        }

        if (!string.IsNullOrEmpty(_tenantId))
        {
            activity.SetTag("microsoft.tenant.id", _tenantId);
        }

        if (_agentType is not null)
        {
            activity.SetTag("microsoft.foundry.agent.type", _agentType);
        }
    }
}
