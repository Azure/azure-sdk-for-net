# Azure AI Projects Agents client library for .NET

Develop Agents using the Azure AI Foundry platform, leveraging an extensive ecosystem of models, tools, and capabilities from OpenAI, Microsoft, and other LLM providers.

**Note:** This package is dedicated to performing CRUD operations on Agents and can be used to enable telemetry.

[Product documentation][product_doc]
| [Samples][samples]
| [API reference documentation][api_ref_docs]
| [Package (NuGet)][nuget]
| [SDK source code][source_code]

## Table of contents

- [Getting started](#getting-started)
  - [Prerequisites](#prerequisites)
  - [Install the package](#install-the-package)
  - [Authenticate the client](#authenticate-the-client)
- [Key concepts](#key-concepts)
  - [Service API versions](#service-api-versions)
  - [Select a service API version](#select-a-service-api-version)
  - [Voice Agent feature stages](#voice-agent-feature-stages)
- [Additional concepts](#additional-concepts)
- [Examples](#examples)
  - [Voice Agents REST administration and telephony](#voice-agents-rest-administration-and-telephony)
  - [Declarative Agents](#declarative-agents)
    - [Agent version drafts](#agent-version-drafts)
  - [Hosted Agents](#hosted-agents)
    - [Hosted Agents from Docker images](#hosted-docker-based)
    - [Hosted Agents from Code](#hosted-code-based)
    - [Enabling and disabling Hosted Agents](#hosted-agent-management)
  - [External Agents](#external-agents)
  - [Toolboxes](#toolboxes)
  - [Sessions](#sessions)
  - [Skills](#skills)
  - [Agent endpoints](#agent-endpoints)
  - [Streaming the logs](#streaming-the-logs)
  - [Agent optimization](#agent-optimization)
- [Tracing](#tracing)
  - [Enabling GenAI Tracing](#enabling-genai-tracing)
  - [Tracing to Azure Monitor](#tracing-to-azure-monitor)
  - [Tracing to Console](#tracing-to-console)
  - [Enabling content recording](#enabling-content-recording)
- [Troubleshooting](#troubleshooting)
- [Next steps](#next-steps)
- [Contributing](#contributing)

## Getting started

### Prerequisites

To use Azure AI Agents capabilities, you must have an [Azure subscription](https://azure.microsoft.com/free/dotnet/). This will allow you to create an Azure AI resource and get a connection URL.

### Install the package

Install the client library for .NET with [NuGet](https://www.nuget.org/ ):

```dotnetcli
dotnet add package Azure.AI.Projects.Agents
```

To install latest beta version please run:

```dotnetcli
dotnet add package Azure.AI.Projects.Agents --prerelease
```


> You must have an [Azure subscription](https://azure.microsoft.com/free/dotnet/). In order to take advantage of the C# 8.0 syntax, it is recommended that you compile using the [.NET Core SDK](https://dotnet.microsoft.com/download) 3.0 or higher with a [language version](https://docs.microsoft.com/dotnet/csharp/language-reference/configure-language-version#override-a-default) of `latest`.

### Authenticate the client

To be able to create, update, and delete Agents, please use `AgentAdministrationClient`. It is a good practice to only allow these operations for users with elevated permissions, for example, administrators.

```C# Snippet:Sample_Agents_CreateAgentClientCRUD
var projectEndpoint = System.Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT");
var modelDeploymentName = System.Environment.GetEnvironmentVariable("FOUNDRY_MODEL_NAME");
AgentAdministrationClient agentsClient = new(endpoint: new Uri(projectEndpoint), tokenProvider: new DefaultAzureCredential());
```

## Key concepts

### Service API versions

When clients send REST requests to the endpoint, one of the query parameters is `api-version`. It allows us to select the API versions supporting different features. The current stable version is `v1` (default).

#### Select a service API version

The API version may be set by supplying the `version` parameter to the `AgentAdministrationClientOptions` constructor as shown in the example code below.

```C# Snippet:Sample_Agents_API_version
AgentAdministrationClientOptions options = new(version: AgentAdministrationClientOptions.ServiceVersion.V1);
AgentAdministrationClient agentsClient = new(endpoint: new Uri(projectEndpoint), tokenProvider: new DefaultAzureCredential(), options: options);
```

### Voice Agent feature stages

Voice Agent features have individual release stages in the `v1` service contract:

| Stage | Features |
| --- | --- |
| GA | Realtime and cascaded voice agents; agent generation and version management; persisted Realtime conversations, responses, and items; heard/generated audio and conversation recordings; audio, voice, transcription, avatar, and soundscape configuration; function, MCP, system, and toolbox tools; delegate subagents; Twilio and Teams Phone Extensibility bindings, calls, transfers, and direct outbound call jobs. |
| Preview | Native GPT Live; inline subagents and handoff; SIP addresses and bindings; telephony campaigns; post-call delivery, including `VoiceAgentDefinition.PostCall`. |

Preview models and members retain the `AAIP001` experimental opt-in. The `VoiceAgents=V1Preview` feature header remains available for operations or configurations that require preview features; GA configurations do not require a blanket Voice Agents preview opt-in. Shared base types can represent both GA and preview variants without making every variant experimental.

The client does not automatically opt GA Voice Agent reads, non-SIP telephony operations, or `agents:generate` into preview. Native GPT Live conversation operations and telephony campaigns always send their required `VoiceAgents=V1Preview` opt-in. Conditional features require an explicit caller opt-in: pass `foundryFeatures: "VoiceAgents=V1Preview"` when creating or updating a definition that uses native Live, inline/Handoff, or post-call delivery. For protocol operations accepting `RequestOptions`, use `SetHeader("Foundry-Features", "VoiceAgents=V1Preview")`; for typed telephony methods, configure a caller pipeline policy when operating on SIP resources. The SDK preserves explicitly supplied feature headers rather than replacing them with unrelated defaults.

Existing `BetaVoiceAgents...` client names are retained for compatibility and do not determine a feature's release stage. `AAIP002` separately identifies members that depend on experimental OpenAI SDK types, even when the Foundry feature is GA. The NuGet package's prerelease version is also independent of the service's per-feature stages.

Service availability still depends on the selected model, provider, and deployment. Soundscapes are rendered only for telephony calls, not direct WebSocket or browser WebRTC sessions, and are not mixed into persisted conversation recordings. Configuring the GA `gpt-live-transcribe` transcription model does not make the native GPT Live protocol GA.

### Additional concepts

The Azure.AI.Projects.Agents framework is organized so that for each call requiring a REST API request, there are synchronous and asynchronous counterparts, where the latter has the "Async" suffix. For example, the following code demonstrates the creation of a `ProjectsAgentVersion` object.

Synchronous call:
```C# Snippet:Sample_Agents_CreateAgentVersionCRUD_Sync
DeclarativeAgentDefinition agentDefinition = new(model: modelDeploymentName)
{
    Instructions = "You are a prompt agent."
};
ProjectsAgentVersion agentVersion1 = agentsClient.CreateAgentVersion(
    agentName: "myAgent1",
    options: new(agentDefinition));
Console.WriteLine($"Agent created (id: {agentVersion1.Id}, name: {agentVersion1.Name}, version: {agentVersion1.Version})");
ProjectsAgentVersion agentVersion2 = agentsClient.CreateAgentVersion(
    agentName: "myAgent2",
    options: new(agentDefinition));
Console.WriteLine($"Agent created (id: {agentVersion2.Id}, name: {agentVersion2.Name}, version: {agentVersion2.Version})");
```

Asynchronous call:

```C# Snippet:Sample_Agents_CreateAgentVersionCRUD_Async
DeclarativeAgentDefinition agentDefinition = new(model: modelDeploymentName)
{
    Instructions = "You are a prompt agent."
};
ProjectsAgentVersion agentVersion1 = await agentsClient.CreateAgentVersionAsync(
    agentName: "myAgent1",
    options: new(agentDefinition));
Console.WriteLine($"Agent created (id: {agentVersion1.Id}, name: {agentVersion1.Name}, version: {agentVersion1.Version})");
ProjectsAgentVersion agentVersion2 = await agentsClient.CreateAgentVersionAsync(
    agentName: "myAgent2",
    options: new(agentDefinition));
Console.WriteLine($"Agent created (id: {agentVersion2.Id}, name: {agentVersion2.Name}, version: {agentVersion2.Version})");
```

In most of the code snippets we will show only the asynchronous sample for brevity. Please refer to the individual [samples][samples] for both synchronous and asynchronous code.

## Examples

### Voice Agents REST administration and telephony

Use the [Voice Agents REST sample](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects.Agents/samples/Sample_VoiceAgents_REST.md) to create and inspect a
typed voice agent definition and to read existing telephony bindings, call history, call jobs,
transfer targets, and campaign status. The telephony examples are read-only and do not place calls
or submit campaigns.

For runtime scenarios that use WebSockets, realtime sessions, or GPT Live audio, see the
[`Azure.AI.Projects` voice agent sample](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/samples/Sample_VoiceAgent.md) and
[`Azure.AI.Projects` GPT Live sample](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/samples/Sample_VoiceAgent_Live.md).

### Declarative Agents

When creating Agents, we need to supply Agent definitions to the constructor. To create a declarative prompt Agent, use the `DeclarativeAgentDefinition`:

```C# Snippet:Sample_Agents_CreateAgentVersionCRUD_Async
DeclarativeAgentDefinition agentDefinition = new(model: modelDeploymentName)
{
    Instructions = "You are a prompt agent."
};
ProjectsAgentVersion agentVersion1 = await agentsClient.CreateAgentVersionAsync(
    agentName: "myAgent1",
    options: new(agentDefinition));
Console.WriteLine($"Agent created (id: {agentVersion1.Id}, name: {agentVersion1.Name}, version: {agentVersion1.Version})");
ProjectsAgentVersion agentVersion2 = await agentsClient.CreateAgentVersionAsync(
    agentName: "myAgent2",
    options: new(agentDefinition));
Console.WriteLine($"Agent created (id: {agentVersion2.Id}, name: {agentVersion2.Name}, version: {agentVersion2.Version})");
```

The code above will result in the creation of a `ProjectsAgentVersion` object, which is the data object containing the Agent's name and version.

#### Agent version drafts

**Note:** This is a preview feature; to use it the `AAIP001` warning needs to be ignored.

```C#
#pragma warning disable AAIP001
```

If the Agent Version is not ready for production, it may be created with the `Draft` flag set to `true`. The draft Agent version
is a string like `draft-1784249270168`. The draft will not be set as the Agent's latest version.

Create `AgentAdministrationClient` with the draft feature enabled:

```C# Snippet:Sample_CreateAgentClient_AgentsDraft
var projectEndpoint = System.Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT");
var modelDeploymentName = System.Environment.GetEnvironmentVariable("FOUNDRY_MODEL_NAME");
AgentAdministrationClient agentsClient = new(endpoint: new Uri(projectEndpoint), tokenProvider: new DefaultAzureCredential());
```

Create a draft version:

```C# Snippet:Sample_CreateDraft_AgentsDraft_Async
agentDefinition = new(model: modelDeploymentName)
{
    Instructions = "You are a prompt agent which gives wrong answers with 0.1 probability."
};
ProjectsAgentVersion agentVersionDraft = await agentsClient.CreateAgentVersionAsync(
    agentName: agent.Name,
    options: new(agentDefinition)
    {
        Draft = true
    }
);
Console.WriteLine($"Agent created draft name: {agentVersionDraft.Name}, version: {agentVersionDraft.Version}");
agent = await agentsClient.GetAgentAsync(agentName: agentVersion1.Name);
Console.WriteLine($"The latest version of agent \"{agent.Name}\" is still {agent.Versions.Latest.Version}.");
```

By default, draft versions are not listed. To include them, `includeDrafts` needs to be set to `true`.

```C# Snippet:Sample_ListReleaseAgentsWithDrafts_AgentsDraft_Async
Console.WriteLine($"Here are \"release\" versions of the agent {agent.Name}:");
await foreach (ProjectsAgentVersion agentVersion in agentsClient.GetAgentVersionsAsync(agentName: agent.Name, includeDrafts: true))
{
    Console.WriteLine($"    {agentVersion.Version}, is draft: {agentVersion.Draft ?? false}");
}
```

### Hosted Agents

Hosted agents simplify custom agent deployment in a fully controlled environment ([see more](https://learn.microsoft.com/azure/ai-foundry/agents/concepts/hosted-agents)).

#### Hosted Agents from Docker images<a id="hosted-docker-based"></a>

To create a hosted agent from an existing Docker image, please use the `HostedAgentDefinition` while creating the AgentVersion object.

```C# Snippet:Sample_Agents_ImageBasedHostedAgentDefinition_HostedAgent
private static HostedAgentDefinition GetAgentDefinition(string dockerImage)
{
    HostedAgentDefinition agentDefinition = new(
        versions: [new ProtocolVersionRecord(ProjectsAgentProtocol.Responses, "1.0.0")],
        cpu: "0.5",
        memory: "1Gi"
    )
    {
        ContainerConfiguration = new(dockerImage),
    };
    return agentDefinition;
}
```

The following code will deploy the hosted Agent.
```C# Snippet:Sample_Agents_Deployment_HostedAgent
Uri uriEndpoint = new(projectEndpoint);
AgentAdministrationClient agentsClient = new(endpoint: new Uri(projectEndpoint), tokenProvider: new DefaultAzureCredential());
HostedAgentDefinition agentDefinition = GetAgentDefinition(
    dockerImage: dockerImage
);
ProjectsAgentVersionCreationOptions creationOptions = new(agentDefinition);
creationOptions.Metadata["enableVnextExperience"] = "true";
ProjectsAgentVersion agentVersion = await agentsClient.CreateAgentVersionAsync(
    agentName: hostedAgentName,
    options: creationOptions);
while (agentVersion.Status != AgentVersionStatus.Active && agentVersion.Status != AgentVersionStatus.Failed)
{
    await Task.Delay(TimeSpan.FromMilliseconds(500));
    agentVersion = await agentsClient.GetAgentVersionAsync(agentName: agentVersion.Name, agentVersion: agentVersion.Version);
}
if (agentVersion.Status != AgentVersionStatus.Active)
{
    throw new InvalidOperationException($"Agent deployment failed, status: {agentVersion.Status}.");
}
```

#### Hosted Agents from Code<a id="hosted-code-based"></a>

Hosted Agents can also be deployed using local code. To deploy the Agent from code, please prepare the folder with the Agent code and dependencies.
In the example below, we use C# source code.

1. Create a project and add `Azure.AI.AgentServer.Responses` package as a dependency.

```bash
dotnet new console --name EchoAgent --output EchoAgent
dotnet add package Azure.AI.AgentServer.Responses --prerelease
```

2. Populate the code in Program.cs

```C#
using Azure.AI.AgentServer.Responses;
using Azure.AI.AgentServer.Responses.Models;

ResponsesServer.Run<EchoHandler>();

public class EchoHandler : ResponseHandler
{
    public override IAsyncEnumerable<ResponseStreamEvent> CreateAsync(
        CreateResponse request,
        ResponseContext context,
        CancellationToken cancellationToken)
    {
        return new TextResponse(context, request,
            createText: async ct =>
            {
                var input = await context.GetInputTextAsync(cancellationToken: ct);
                return $"Echo: {input}";
            });
    }
}
```

3. Compile the application.

```bash
dotnet publish
```

This will create the publish output in the `bin\Release\net%version%\publish\` folder, where `%version%` is the .NET version used to build the application.
4. Copy the contents of `publish` folder to `Assets/AgentsCode`.
**Note:** In this example we are uploading the project. It is also possible to place source codes and a C# project file to the `Assets/AgentsCode` folder. In this case we will need to set `dependencyResolution: CodeDependencyResolution.RemoteBuild`.

Prepare the metadata for Agent:

```C# Snippet:Sample_CodeAgentMetadata_CodeAgentProj
private static AgentVersionFromCodeMetadata GetAgentMetadata()
{
    HostedAgentDefinition agentDefinition = new(
        cpu: "0.5",
        memory: "1Gi"
    )
    {
        Versions = { new ProtocolVersionRecord(ProjectsAgentProtocol.Responses, "1.0.0") },
        CodeConfiguration = new(
            runtime: "dotnet_10",
            entryPoint: ["dotnet", "EchoAgent.dll"],
            dependencyResolution: CodeDependencyResolution.Bundled
        ),
    };
    AgentVersionFromCodeMetadata metadata = new(agentDefinition);
    metadata.Metadata["enableVnextExperience"] = "true";
    return metadata;
}
```

Deploy the Agent.

```C# Snippet:Sample_CodeAgentDeployment_CodeAgentProj_Async
AgentAdministrationClient agentsClient = new(endpoint: new Uri(projectEndpoint), tokenProvider: new DefaultAzureCredential());
ProjectsAgentVersion agentVersion = await agentsClient.CreateAgentVersionFromCodeAsync(
    agentName: "myCodeAgent",
    filePath: GetDirectory(Path.Combine(["AgentsCode"])),
    metadata: GetAgentMetadata()
);
while (agentVersion.Status != AgentVersionStatus.Active && agentVersion.Status != AgentVersionStatus.Failed)
{
    await Task.Delay(500);
    agentVersion = await agentsClient.GetAgentVersionAsync(agentName: agentVersion.Name, agentVersion: agentVersion.Version);
}
if (agentVersion.Status != AgentVersionStatus.Active)
{
    throw new InvalidOperationException($"The Agent deployment failed, status: {agentVersion.Status}");
}
```

#### Enabling and disabling Hosted Agents<a id="hosted-agent-management"></a>

Hosted agents may be disabled. In this case, the task running in an existing session will complete, but no new tasks
or session creations will be allowed. An attempt to create a session on a disabled Agent will result in a 403 error.

```C# Snippet:Sample_DisableTheAgent_HostedAgentSessionsAgents_Async
await agentsClient.DisableAgentAsync(agentVersion.Name);
// The new session cannot be created.
try
{
    await agentsClient.CreateSessionAsync(agentVersion.Name, new VersionReferenceIndicator(agentVersion.Version));
    throw new InvalidOperationException("Stopped Agent was unexpectedly able to create session.");
}
catch (ClientResultException ex)
{
    if (ex.Status != 403)
    {
        throw;
    }
    Console.WriteLine(ex.Message);
}
```

The disabled Agent may be enabled, and it will be able to accept requests and sessions again.

```C# Snippet:Sample_EnableTheAgent_HostedAgentSessionsAgents_Async
await agentsClient.EnableAgentAsync(agentVersion.Name);
ProjectAgentSession session2 = await agentsClient.CreateSessionAsync(agentVersion.Name, new VersionReferenceIndicator(agentVersion.Version));
Console.WriteLine($"The session {session2.AgentSessionId} was created.");
```

### External Agents

**Note:** This is a preview feature; to use it the `AAIP001` warning needs to be ignored.

In this example we will demonstrate management of External Agents step by step. External Agents are the third-party Agents
hosted outside Foundry (for example, on GCP or AWS). Registration is metadata-only: Foundry records the agent definition to
light up observability experiences (traces, evaluations) over customer-emitted OpenTelemetry data.

To create an External Agent, we need to provide the `ExternalAgentDefinition` with an `OpenTelemetry` agent identifier,
used to attribute customer-emitted spans to this Foundry agent, in the `CreateAgentVersionAsync` or `CreateAgentVersion` method.

```C# Snippet:Sample_CreateAgentVersion_ExternalAgentsCRUD_Async
ExternalAgentDefinition agentDefinition = new()
{
    OtelAgentId = "sample-external-agent",
};
ProjectsAgentVersionCreationOptions agentOptions = new(agentDefinition)
{
    Description = "External agent registered by the azure-ai-projects sample.",
    Metadata = {
        { "sample", "external_agents_crud" },
        { "status", "created" }
    }
};
ProjectsAgentVersion agentVersion = await agentsClient.CreateAgentVersionAsync(
    agentName: "myExternalAgent1",
    options: agentOptions);
Console.WriteLine($"Agent created (id: {agentVersion.Id}, name: {agentVersion.Name}, version: {agentVersion.Version})");
```

### Toolboxes

Toolboxes allow us to store tools in Azure so that they can be retrieved and used by the Agents.

In the example below we create two versions of an MCP tool and save them to Azure.
```C# Snippet:Sample_CreateToolbox_ToolboxesAgentsCRUD_Async
McpToolboxTool tool = new(serverLabel: "api-specs")
{
    Name = "mcp-tool",
    Description = "Sample MCP tool",
    ServerUri = new Uri("https://gitmcp.io/Azure/azure-rest-api-specs"),
    ToolCallApprovalPolicy = new McpToolCallApprovalPolicy(DefaultMcpToolCallApprovalPolicy.AlwaysRequireApproval)
};
ToolboxVersion toolBox1 = await toolboxClient.CreateVersionAsync(
    name: toolboxName,
    tools: [tool],
    description: "Example toolbox created by the azure-ai-projects sample.",
    metadata: new Dictionary<string, string> {
        {"team", "Engineers"}
    }
);
ToolboxVersion toolBox2 = await toolboxClient.CreateVersionAsync(
    name: toolboxName,
    tools: [tool],
    description: "Another toolbox created by the azure-ai-projects sample.",
    metadata: new Dictionary<string, string> {
        {"team", "Data scientists"}
    }
);
string status = "unknown status";
toolBox1.Metadata?.TryGetValue("team", out status);
Console.WriteLine($"Toolbox: {toolBox1.Name}, version: {toolBox1.Version}, (tools: {toolBox1.Tools.Count}) (team: {status}).");
```

There are two objects which help to work with the Toolboxes: `ToolboxRecord` and `ToolboxVersion`. `ToolboxRecord` can be retrieved by
name, and it contains the default version of the Toolbox.

```C# Snippet:Sample_GetToolbox_ToolboxesAgentsCRUD_Async
ToolboxRecord record = await toolboxClient.GetAsync(name: toolBox1.Name);
Console.WriteLine($"The default version for a toolbox {record.Name} is {record.DefaultVersion}");
```

The name of the Toolbox and its version allow us to get the `ToolboxVersion`, which contains the tools that can be used by an Agent.

```C# Snippet:Sample_GetToolboxVersion_ToolboxesAgentsCRUD_Async
ToolboxVersion toolBox = await toolboxClient.GetVersionAsync(record.Name, record.DefaultVersion);
Console.WriteLine($"Retrieved toolbox: {toolBox.Name} ({toolBox.Id})");
```

### Sessions

Sessions allow multiple users to use the same hosted Agent within their own sandboxed environment. In the example below we create two
sessions for the same agent version.

```C# Snippet:Sample_CreateSessions_SessionsCRUD_Async
string sessionId1 = Guid.NewGuid().ToString();
string sessionId2 = Guid.NewGuid().ToString();
ProjectAgentSession session1 = await agentsClient.CreateSessionAsync(
    agentName: agentVersion.Name,
    agentSessionId: sessionId1,
    versionIndicator: new VersionReferenceIndicator(agentVersion.Version)
);
Console.WriteLine($"Created session with ID {session1.AgentSessionId}");
ProjectAgentSession session2 = await agentsClient.CreateSessionAsync(
    agentName: agentVersion.Name,
    agentSessionId: sessionId2,
    versionIndicator: new VersionReferenceIndicator(agentVersion.Version)
);
Console.WriteLine($"Created session with ID {session2.AgentSessionId}");
while (session1.Status != AgentSessionStatus.Failed && session1.Status != AgentSessionStatus.Active)
{
    await Task.Delay(TimeSpan.FromMilliseconds(500));
    session1 = await agentsClient.GetSessionAsync(agentName: agentVersion.Name, sessionId: session1.AgentSessionId);
}
while (session2.Status != AgentSessionStatus.Failed && session2.Status != AgentSessionStatus.Active)
{
    await Task.Delay(TimeSpan.FromMilliseconds(500));
    session2 = await agentsClient.GetSessionAsync(agentName: agentVersion.Name, sessionId: session2.AgentSessionId);
}
```

It is also possible to upload files to the session store, so that they will only be accessible inside their session.
To use this feature we need to create the `AgentSessionFiles` client:

```C# Snippet:Sample_CreateAgentAndSession_SessionFiles_Async
ProjectsAgentVersion agentVersion = await agentsClient.GetAgentVersionAsync(
    agentName: hostedAgentName,
    agentVersion: hostedAgentVersion);
string sessionId = Guid.NewGuid().ToString("N");
ProjectAgentSession session = await agentsClient.CreateSessionAsync(
    agentName: agentVersion.Name,
    agentSessionId: sessionId,
    versionIndicator: new VersionReferenceIndicator(agentVersion.Version)
);
AgentSessionFiles sessionClient = agentsClient.GetAgentSessionFiles(agentVersion.Name, session.AgentSessionId);
while (session.Status != AgentSessionStatus.Failed && session.Status != AgentSessionStatus.Active)
{
    await Task.Delay(TimeSpan.FromMilliseconds(500));
    session = await agentsClient.GetSessionAsync(agentName: agentVersion.Name, sessionId: session.AgentSessionId);
}
```

### Skills

**Note:** This is a preview feature; to use it the `AAIP001` warning needs to be ignored.

Skills can be used to provide portable packages of instructions for Agents. `Azure.AI.Projects.Agents` allows
managing skills in Microsoft Foundry. Skills may be created from a folder with instructions or on-the-fly.

```C# Snippet:Sample_CreateSkill_SkillsCRUD_Async
AgentsSkill skillFromFile = await skillsClient.CreateSkillVersionFromFilesAsync("roll-dice", GetDirectory("roll-dice"));
Console.WriteLine($"Created skillfrom directory {skillFromFile.Name}, Id: {skillFromFile.Id}");
SkillInlineContent content = new(
    description: "Calculates the sum of two numbers.",
    instructions: """
        To calculate the sum  run
        bash:
        echo $((<first> + <second>))
        powershell:
        (<first> + <second>)
        Replace <first> and <second> by the actual summation arguments.
    """
);
SkillVersion simpleSkill = await skillsClient.CreateSkillVersionAsync(name: "simple-skill", inlineContent: content);
Console.WriteLine($"Created skill {simpleSkill.Name}: {simpleSkill.Description}");
```

For more information on skills, please see the [Microsoft Learn](https://learn.microsoft.com/agent-framework/agents/skills) page.

### Agent endpoints

**Note:** This is a preview feature; to use it the `AAIP001` warning needs to be ignored.

The hosted agent can be further configured by using the `PatchAgentObject` and `PatchAgentObjectAsync` methods.
1. Retrieve the agent

```C# Snippet:Sample_GetAgentAndCreateSession_AgentsEndpoint_Async
ProjectsAgentVersion agentVersion = await agentsClient.GetAgentVersionAsync(
    agentName: hostedAgentName,
    agentVersion: hostedAgentVersion);
Console.WriteLine($"Retrieved agent {agentVersion.Name}, v. {agentVersion.Version}");
```

2. Create the skill.

```C# Snippet:Sample_CreateSkill_AgentsEndpoint_Async
SkillInlineContent content = new(
    description: "Calculates the sum of two numbers.",
    instructions: """
        To calculate the sum  run
        bash:
        echo $((<first> + <second>))
        powershell:
        (<first> + <second>)
        Replace <first> and <second> by the actual summation arguments.
        """
);
SkillVersion simpleSkill = await skillsClient.CreateSkillVersionAsync(name: "simpleSkill", inlineContent: content);
```

3. We will configure the hosted agent so that it will route 74% of the traffic to the endpoint and will also
make it aware of the skill we have created.

```C# Snippet:Sample_CreateEndpoint_AgentsEndpoint_Async
AgentEndpointConfiguration config = new()
{
    VersionSelector = new() { VersionSelectionRules = { new FixedRatioVersionSelectionRule(agentVersion: agentVersion.Version, trafficPercentage: 74) } },
    ProtocolConfiguration = new()
    {
        Responses = new()
    }
};
AgentCard card = new() { Version = "1", Skills = { new AgentCardSkill(id: simpleSkill.Id, name: SKILL) } };
PatchAgentOptions patchOptions = new()
{
    AgentEndpoint = config,
    AgentCard = card
};
ProjectsAgentRecord patchedRecord = await agentsClient.PatchAgentAsync(
    agentName: hostedAgentName,
    patchAgentOptions: patchOptions);
Console.WriteLine($"The Agent {patchedRecord.Name} was patched.");
```

### Streaming the logs

The most probable reason for an error during session creation is the failure of a main script in the agent container.
The hosted agent container logs can be streamed using `AgentAdministrationClient` methods `GetSessionLogStream`
and `GetSessionLogStreamAsync`.

```C# Snippet:Sample_Agents_StreamLogs_HostedAgentLogStreaming
ProjectAgentSession session = await agentsClient.CreateSessionAsync(
    agentName: agentVersion.Name,
    versionIndicator: new VersionReferenceIndicator(agentVersion.Version)
);
SessionLogEvent logEvent = await agentsClient.GetSessionLogStreamAsync(agentName: agentVersion.Name, agentVersion: agentVersion.Version, sessionId: session.AgentSessionId);
Console.WriteLine(logEvent.Data);
```

### Agent optimization

Agent performance may be improved by optimizing the models used, skill text, system prompt, and tool descriptions. The `AgentOptimizationJobs` client allows
managing these tasks.

```C# Snippet:Sample_CreateClient_AgentsOptimizationCandidates
var projectEndpoint = System.Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT");
var modelDeploymentName = System.Environment.GetEnvironmentVariable("FOUNDRY_MODEL_NAME");
var anotherModelDeploymentName = System.Environment.GetEnvironmentVariable("FOUNDRY_MODEL_NAME2");
AgentAdministrationClient agentsClient = new(endpoint: new Uri(projectEndpoint), tokenProvider: new DefaultAzureCredential());
AgentOptimizationJobs jobsClient = agentsClient.GetAgentOptimizationJobs();
AgentOptimizationJobCandidates candidatesClient = agentsClient.GetAgentOptimizationJobCandidates();
```

An Agent optimization job accepts optimization criteria, evaluators, and several models as parameters. It also accepts baselines used as an optimization starting point.
Several models need to be defined for different purposes:
  - `OptimizationModelConfiguration` - reads the Agent evaluation result and reason and creates the improved target description: system prompt, tool description or skill.
  - `evaluationModel` - used for Agent evaluation.
  - `ModelSearchSpace` - the models considered during Agent optimization.

```C# Snippet:Sample_CreateOptimizationJob_AgentsOptimizationCandidates_Async
AgentOptimizationConfiguration conf = new(
    evaluationConfiguration: new(
        trainingSet: GetDataset(0, 7),
        evaluators: [new AgentOptimizationEvaluator(name: "builtin.meteor_score")],
        evaluationModel: new(modelDeploymentName)
    )
    {
        ValidationSet = GetDataset(7, 3),
    },
    candidateSearchConfiguration: new()
    {
        MaxCandidates = 3,
    },
    agentOptimizationSpace: new()
    {
        TargetAttributes = { TargetAttribute.Skills, TargetAttribute.Instructions, TargetAttribute.Model },
        ModelSearchSpace = { modelDeploymentName, anotherModelDeploymentName }
    }
);
AgentOptimizationJob job = new(optimizationModelConfiguration: new(modelDeploymentName), optimizationConfiguration: conf)
{
    DisplayName = "Sample agent optimization",
    TargetConfiguration = new AgentOptimizationFoundryAgentTargetConfiguration(name: agentVersion.Name)
    {
        Version = agentVersion.Version,
    },
};
OperationResult jobOperation = await jobsClient.CreateAsync(waitUntilCompleted: true, job: job, operationId: null, cancellationToken: default);
AgentOptimizationJob submittedJob = AgentOptimizationJob.FromClientResult(await jobOperation.UpdateStatusAsync());
Console.WriteLine($"Submitted optimization job: {submittedJob.Id}");
```

After the job has completed, the optimization candidates may be listed along with the optimized parameters:

```C# Snippet:Sample_ListCandidates_AgentsOptimizationCandidates
await foreach (AgentOptimizationCandidate candidate in candidatesClient.GetCandidatesAsync(jobId: submittedJob.Id, expand: [AgentOptimizationCandidateExpand.Mutations]))
{
    Console.WriteLine("======================================================");
    if (candidate.Status == AgentOptimizationCandidateStatus.Failed)
    {
        Console.WriteLine($"The candidate {candidate.CandidateId} has failed.");
    }
    else
    {
        Console.WriteLine($"Candidate ID: {candidate.CandidateId}, Candidate name: {candidate.Name ?? "<no name>"}, Candidate evaluation ID:  {candidate.Evaluation.EvalId}, Score: {candidate.Evaluation.Score}.");
        if (candidate.Output is AgentOptimizationAgentCandidateOutput agentOutput)
        {
            DisplayMutations(agentOutput.Mutations);
        }
        else if (candidate.Output != null)
        {
            throw new InvalidOperationException($"The candidate {candidate.CandidateId} has unexpected output: {candidate.Output.Type}");
        }
    }
    Console.WriteLine("======================================================");
}
```

## Tracing

**Note:** Tracing functionality is in preliminary preview and is subject to change. Spans, attributes, and events may be modified in future versions.

> **Environment variable values:** All tracing-related environment variables accept `true` (case-insensitive) or `1` as equivalent enabling values.

### Enabling GenAI Tracing

Tracing requires enabling GenAI-specific OpenTelemetry support. One way to do this is to set the `AZURE_EXPERIMENTAL_ENABLE_GENAI_TRACING` environment variable value to `true`. You can also enable the feature with the following code:
```C# Snippet:Sample_Agents_EnableGenAITracing
AppContext.SetSwitch("Azure.Experimental.EnableGenAITracing", true);
```

> **Precedence:** If both the `AppContext` switch and the environment variable are set, the `AppContext` switch takes priority. No exception is thrown on conflict. If neither is set, the value defaults to `false`.

**Important:** When you enable `Azure.Experimental.EnableGenAITracing`, the SDK automatically enables the `Azure.Experimental.EnableActivitySource` flag, which is required for the OpenTelemetry instrumentation to function.

You can add an Application Insights Azure resource to your Microsoft Foundry project. If one was enabled, you can get the Application Insights connection string, configure your AI Projects client, and observe traces in Azure Monitor. Typically, you might want to start tracing before you create a client or Agent.

### Tracing to Azure Monitor

First, set the `APPLICATIONINSIGHTS_CONNECTION_STRING` environment variable to point to your Azure Monitor resource.

For tracing to Azure Monitor from your application, the preferred option is to use Azure.Monitor.OpenTelemetry.AspNetCore. Install the package with [NuGet](https://www.nuget.org/ ):
```dotnetcli
dotnet add package Azure.Monitor.OpenTelemetry.AspNetCore
```

More information about using the Azure.Monitor.OpenTelemetry.AspNetCore package can be found [here](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/monitor/Azure.Monitor.OpenTelemetry.AspNetCore/README.md).

Another option is to use Azure.Monitor.OpenTelemetry.Exporter package. Install the package with [NuGet](https://www.nuget.org/ ):
```dotnetcli
dotnet add package Azure.Monitor.OpenTelemetry.Exporter
```

Here is an example how to set up tracing to Azure Monitor using Azure.Monitor.OpenTelemetry.Exporter:
```C# Snippet:Sample_Agents_SetupTracingToAzureMonitor
var tracerProvider = Sdk.CreateTracerProviderBuilder()
    .AddSource("Azure.AI.Projects.*")
    .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("AgentTracingSample"))
    .AddAzureMonitorTraceExporter().Build();
```

### Tracing to Console

For tracing to console from your application, install the OpenTelemetry.Exporter.Console with [NuGet](https://www.nuget.org/ ):

```dotnetcli
dotnet add package OpenTelemetry.Exporter.Console
```

Here is an example how to set up tracing to console:
```C# Snippet:Sample_Agents_SetupTracingToConsole
var tracerProvider = Sdk.CreateTracerProviderBuilder()
                .AddSource("Azure.AI.Projects.*") // Add the required sources name
                .SetResourceBuilder(OpenTelemetry.Resources.ResourceBuilder.CreateDefault().AddService("AgentTracingSample"))
                .AddConsoleExporter() // Export traces to the console
                .Build();
```

### Enabling content recording

Content recording controls whether message contents and tool call related details, such as parameters and return values, are captured with the traces. This data may include sensitive user information.

To enable content recording, set the `OTEL_INSTRUMENTATION_GENAI_CAPTURE_MESSAGE_CONTENT` environment variable to `true`. Alternatively, you can control content recording with the following code:
```C# Snippet:Sample_Agents_ResponsesEnableGenAITracing
AppContext.SetSwitch("Azure.Experimental.TraceGenAIMessageContent", false);
```

If neither the environment variable nor the `AppContext` switch is set, content recording defaults to `false`.

> **Precedence:** If both the `AppContext` switch and the environment variable are set, the `AppContext` switch takes priority. No exception is thrown on conflict.


## Troubleshooting

Any operation that fails will throw a [ClientResultException][ClientResultException]. The exception's `Status` will hold the HTTP response status code. The exception's `Message` contains a detailed message that may be helpful in diagnosing the issue:

```C# Snippet:Sample_Agent_ErrorHandling
try
{
    ProjectsAgentVersion agent = await agentsClient.GetAgentVersionAsync(
        agentName: "agent_which_dies_not_exist", agentVersion: "1");
}
catch (ClientResultException e) when (e.Status == 404)
{
    Console.WriteLine($"Exception status code: {e.Status}");
    Console.WriteLine($"Exception message: {e.Message}");
}
```

To further diagnose and troubleshoot issues, you can enable logging following the [Azure SDK logging documentation](https://learn.microsoft.com/dotnet/azure/sdk/logging). This allows you to capture additional insights into request and response details, which can be particularly helpful when diagnosing complex issues.

## Next steps

Beyond the introductory scenarios discussed, the AI Agents client library offers support for additional scenarios to help take advantage of the full feature set of the AI services. To help explore some of these scenarios, the AI Agents client library offers a set of samples to serve as an illustration for common scenarios. Please see the [Samples][samples].

## Contributing

See the [Azure SDK CONTRIBUTING.md][aiprojects_contrib] for details on building, testing, and contributing to this library.

<!-- LINKS -->
[style-guide-msft]: https://docs.microsoft.com/style-guide/capitalization
[style-guide-cloud]: https://aka.ms/azsdk/cloud-style-guide

![Impressions](https://azure-sdk-impressions.azurewebsites.net/api/impressions/azure-sdk-for-net/sdk/ai/Azure.AI.Projects.Agents/README.png)

<!-- LINKS -->
[ClientResultException]: https://learn.microsoft.com/dotnet/api/system.clientmodel.clientresultexception
[samples]: https://aka.ms/azsdk/Azure.AI.Projects.Agents/net/samples
[api_ref_docs]: https://aka.ms/azsdk/azure-ai-projects-v2/api-reference-v1
[nuget]: https://aka.ms/azsdk/Azure.AI.Projects.Agents/package
[source_code]: https://aka.ms/Azure.AI.Projects.Agents/net/code
[product_doc]: https://aka.ms/azsdk/azure-ai-projects-v2/product-doc
[azure_identity]: https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet
[azure_identity_dac]: https://learn.microsoft.com/dotnet/api/azure.identity.defaultazurecredential?view=azure-dotnet
[aiprojects_contrib]: https://github.com/Azure/azure-sdk-for-net/blob/main/CONTRIBUTING.md
[cla]: https://cla.microsoft.com
[code_of_conduct]: https://opensource.microsoft.com/codeofconduct/
[code_of_conduct_faq]: https://opensource.microsoft.com/codeofconduct/faq/
[email_opencode]: mailto:opencode@microsoft.com
