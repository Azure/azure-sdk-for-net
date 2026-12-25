# Azure AI Projects client library for .NET
The AI Projects client library is part of the Azure AI Foundry SDK and provides easy access to resources in your Azure AI Foundry Project. Use it to:

* **Create and run Classic Agents** using the `GetPersistentAgentsClient` method on the client.
* **Create Agents** using `AgentAdministrationClient` property.
* **Enumerate AI Models** deployed to your Foundry Project using the `Deployments` operations.
* **Enumerate connected Azure resources** in your Foundry project using the `Connections` operations.
* **Upload documents and create Datasets** to reference them using the `Datasets` operations.
* **Create and enumerate Search Indexes** using the `Indexes` operations.

The client library uses version `v1` of the AI Foundry [data plane REST APIs](https://aka.ms/azsdk/azure-ai-projects/ga-rest-api-reference).

[Product documentation][product_doc]
| [Samples][samples]
| [API reference documentation][api_ref_docs]
| [Package (NuGet)][nuget]
| [SDK source code][source_code]

## Table of contents

- [Getting started](#getting-started)
  - [Prerequisites](#prerequisites)
  - [Install the package](#install-the-package)
- [Key concepts](#key-concepts)
  - [Create and authenticate the client](#create-and-authenticate-the-client)
- [Examples](#examples)
  - [Native GPT Live Voice Agents](#native-gpt-live-voice-agents)
  - [Voice Agent realtime transport](#voice-agent-realtime-transport)
  - [Performing Agent operations](#performing-agent-operations)
  - [Get an authenticated AzureOpenAI client](#get-an-authenticated-azureopenai-client)
  - [Get an authenticated ChatCompletionsClient](#get-an-authenticated-chatcompletionsclient)
  - [Deployments operations](#deployments-operations)
  - [Connections operations](#connections-operations)
  - [Dataset operations](#dataset-operations)
  - [Indexes operations](#indexes-operations)
  - [Files operations](#files-operations)
  - [Fine-Tuning operations](#fine-tuning-operations)
  - [Memory store operations](#memory-store-operations)
  - [Model weights](#model-weights)
  - [Evaluations](#evalustions)
    - [Agent evaluation](#agent-evaluation)
    - [Model evaluation](#model-evaluation)
    - [Using uploaded datasets](#using-uploaded-datasets)
    - [Using custom prompt-based evaluator](#using-custom-prompt-based-evaluator)
    - [Using custom code-based evaluator](#using-custom-code-based-evaluator)
    - [Evaluation with Application Insights](#evaluation-with-application-insights)
    - [Evaluating responses](#evaluating-responses)
    - [Evaluation rules](#evaluation-rules)
    - [Evaluation insights](#evaluation-insights)
    - [Evaluator generation job](#evaluator-generation-job)
    - [Data generation jobs](#data-generation-jobs)
  - [Red teams](#red-teams)
  - [Schedules](#schedules)
  - [Toolboxes](#toolboxes)
  - [Routines](#routines)
- [Tracing](#tracing)
    - [Voice Agent REST and realtime tracing](#voice-agent-rest-and-realtime-tracing)
    - [Azure Monitor Tracing](#tracing-to-azure-monitor)
    - [Console Tracing](#tracing-to-console)
    - [Enabling content recording](#enabling-content-recording)
- [Performing Classic Agent operations](#performing-classic-agent-operations)
- [Troubleshooting](#troubleshooting)
- [Next steps](#next-steps)
- [Contributing](#contributing)

## Getting started

### Prerequisites

To use Azure AI Projects capabilities, you must have an [Azure subscription](https://azure.microsoft.com/free/dotnet/). This will allow you to create an Azure AI resource and get a connection URL.

* A [project in Microsoft Foundry](https://learn.microsoft.com/azure/foundry/how-to/create-projects).
* An [Application Insights resource connected to your Foundry project](https://learn.microsoft.com/azure/foundry/observability/how-to/trace-agent-setup) for agent tracing.

### Install the package

Install the client library for .NET with [NuGet](https://www.nuget.org/ ):

```dotnetcli
dotnet add package Azure.AI.Projects
```

To install latest beta version please run:

```dotnetcli
dotnet add package Azure.AI.Projects --prerelease
```

### Authenticate the client

A secure, keyless authentication approach is to use Microsoft Entra ID (formerly Azure Active Directory) via the [Azure Identity library][azure_identity]. To use this library, you need to install the [Azure.Identity package](https://www.nuget.org/packages/Azure.Identity):

```dotnetcli
dotnet add package Azure.Identity
```

## Key concepts

### Create and authenticate the client

To interact with Azure AI Projects, you’ll need to create an instance of `AIProjectClient`. Use the appropriate credential type from the Azure Identity library. For example, [DefaultAzureCredential][azure_identity_dac]:

```C# Snippet:AI_Projects_OverviewCreateClient
var endpoint = Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT");
AIProjectClient projectClient = new AIProjectClient(new Uri(endpoint), new DefaultAzureCredential());
```

**Note:** Support for project connection string and hub-based projects has been discontinued. We recommend creating a new Azure AI Foundry resource utilizing project endpoint. If this is not possible, please pin the version of `Azure.AI.Projects` to version `1.0.0-beta.8` or earlier.

Once the `AIProjectClient` is created, you can use properties such as `.Datasets` and `.Indexes` on this client to perform relevant operations.

## Examples

### Native GPT Live Voice Agents

Use `AIProjectClient.ProjectsLiveClient` for GPT Live voice agents. Realtime agents use
`ProjectsRealtimeClient` instead.

- [GPT Live guide](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/samples/Sample_VoiceAgent_Live.md): connect, send text or audio, call functions,
  and manage sessions.
- [Saved conversations and recordings](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/samples/Sample_VoiceAgent_Live_Conversations.md): read
  history and download audio using synchronous or asynchronous REST methods.

### Voice Agent realtime transport

To select a transport for a Voice Agent connection, pass `ProjectsRealtimeSessionClientOptions`
to `AIProjectClient.ProjectsRealtimeClient.StartSessionAsync`:

```C#
#pragma warning disable AAIP002 // The realtime client is experimental.
#pragma warning disable OPENAI002 // OpenAI realtime types are experimental.
ProjectsRealtimeSessionClientOptions options = new()
{
    Transport = VoiceAgentTransport.Websocket,
    QueryString = "store=true"
};
using RealtimeSessionClient session = await projectClient.ProjectsRealtimeClient.StartSessionAsync(
    "my-voice-agent", intent: null, options: options);
```

`Websocket` sends Realtime events over a WebSocket. `Webrtc` provides signaling only; your
application must handle the peer connection, audio transport, and SDP exchange.

Ordinary Realtime connections do not require a Voice Agents preview opt-in. When an agent uses
inline/Handoff, SIP transfer destinations, or post-call delivery, explicitly supply
`VoiceAgents=V1Preview` through `options.Headers["Foundry-Features"]` or the
`foundry_features` query parameter, but not both. Native GPT Live remains preview and adds its
required opt-in by default. `AAIP002` and `OPENAI002` are separate SDK experimental diagnostics,
not the Foundry service's feature stages.

For runnable examples, see [text and function calls](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/samples/Sample_VoiceAgent.md),
[WebSocket transport and saved history](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/samples/Sample_VoiceAgent_ReadConversation.md),
and [audio streaming](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/samples/Sample_VoiceAgent_WebSocketAudio.md).
Two additional examples cover
[audio retained after an interruption](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/samples/Sample_VoiceAgent_DownloadGeneratedAudio.md) and
[delegation to a Foundry-managed agent](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/samples/Sample_VoiceAgent_LiveManagedDelegation.md).

### Performing Agent operations

Azure.AI.Projects can be used to create, update and delete Agents.

For setup, see [Quickstart: Set up Microsoft Foundry resources](https://learn.microsoft.com/azure/foundry/tutorials/quickstart-create-foundry-resources).

Create Agent

Synchronous call:
```C# Snippet:Sample_CreateAgentVersionCRUD_Sync
DeclarativeAgentDefinition agentDefinition = new(model: modelDeploymentName)
{
    Instructions = "You are a prompt agent."
};
ProjectsAgentVersion agentVersion1 = projectClient.AgentAdministrationClient.CreateAgentVersion(
    agentName: "myAgent1",
    options: new(agentDefinition));
Console.WriteLine($"Agent created (id: {agentVersion1.Id}, name: {agentVersion1.Name}, version: {agentVersion1.Version})");
ProjectsAgentVersion agentVersion2 = projectClient.AgentAdministrationClient.CreateAgentVersion(
    agentName: "myAgent2",
    options: new(agentDefinition));
Console.WriteLine($"Agent created (id: {agentVersion2.Id}, name: {agentVersion2.Name}, version: {agentVersion2.Version})");
```

Asynchronous call:
```C# Snippet:Sample_CreateAgentVersionCRUD_Async
DeclarativeAgentDefinition agentDefinition = new(model: modelDeploymentName)
{
    Instructions = "You are a prompt agent."
};
ProjectsAgentVersion agentVersion1 = await projectClient.AgentAdministrationClient.CreateAgentVersionAsync(
    agentName: "myAgent1",
    options: new(agentDefinition));
Console.WriteLine($"Agent created (id: {agentVersion1.Id}, name: {agentVersion1.Name}, version: {agentVersion1.Version})");
ProjectsAgentVersion agentVersion2 = await projectClient.AgentAdministrationClient.CreateAgentVersionAsync(
    agentName: "myAgent2",
    options: new(agentDefinition));
Console.WriteLine($"Agent created (id: {agentVersion2.Id}, name: {agentVersion2.Name}, version: {agentVersion2.Version})");
```

Get Agent

Synchronous call:
```C# Snippet:Sample_GetAgentCRUD_Sync
ProjectsAgentRecord result = projectClient.AgentAdministrationClient.GetAgent(agentVersion1.Name);
Console.WriteLine($"Agent created (id: {result.Id}, name: {result.Name})");
```

Asynchronous call:
```C# Snippet:Sample_GetAgentCRUD_Async
ProjectsAgentRecord result = await projectClient.AgentAdministrationClient.GetAgentAsync(agentVersion1.Name);
Console.WriteLine($"Agent created (id: {result.Id}, name: {result.Name})");
```

List Agents

Synchronous call:
```C# Snippet:Sample_ListAgentsCRUD_Sync
foreach (ProjectsAgentRecord agent in projectClient.AgentAdministrationClient.GetAgents())
{
    Console.WriteLine($"Listed Agent: id: {agent.Id}, name: {agent.Name}");
}
```

Asynchronous call:
```C# Snippet:Sample_ListAgentsCRUD_Async
await foreach (ProjectsAgentRecord agent in projectClient.AgentAdministrationClient.GetAgentsAsync())
{
    Console.WriteLine($"Listed Agent: id: {agent.Id}, name: {agent.Name}");
}
```

Delete Agent

Synchronous call:
```C# Snippet:Sample_DeleteAgentCRUD_Sync
projectClient.AgentAdministrationClient.DeleteAgentVersion(agentName: agentVersion1.Name, agentVersion: agentVersion1.Version);
Console.WriteLine($"Agent deleted (name: {agentVersion1.Name}, version: {agentVersion1.Version})");
projectClient.AgentAdministrationClient.DeleteAgentVersion(agentName: agentVersion2.Name, agentVersion: agentVersion2.Version);
Console.WriteLine($"Agent deleted (name: {agentVersion2.Name}, version: {agentVersion2.Version})");
```

Asynchronous call:
```C# Snippet:Sample_DeleteAgentCRUD_Async
await projectClient.AgentAdministrationClient.DeleteAgentVersionAsync(agentName: agentVersion1.Name, agentVersion: agentVersion1.Version);
Console.WriteLine($"Agent deleted (name: {agentVersion1.Name}, version: {agentVersion1.Version})");
await projectClient.AgentAdministrationClient.DeleteAgentVersionAsync(agentName: agentVersion2.Name, agentVersion: agentVersion2.Version);
Console.WriteLine($"Agent deleted (name: {agentVersion2.Name}, version: {agentVersion2.Version})");
```

### Get an authenticated AzureOpenAI client

Your Azure AI Foundry project may have one or more OpenAI models deployed that support chat completions. Use the code below to get an authenticated ChatClient from the [Azure.AI.OpenAI](https://learn.microsoft.com/dotnet/api/overview/azure/ai.openai-readme?view=azure-dotnet) package, and execute a chat completions call.

The code below assumes `modelDeploymentName` (a string) is defined. It's the deployment name of an AI model in your Foundry Project, or a connected Azure OpenAI resource. As shown in the "Models + endpoints" tab, under the "Name" column.

You can update the `connectionName` with one of the connections in your Foundry project, and you can update the `apiVersion` value with one found in the "Data plane - inference" row [in this table](https://learn.microsoft.com/azure/ai-services/openai/reference#api-specs).

```C# Snippet:AI_Projects_AzureOpenAIChatSync
var endpoint = System.Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT");
var modelDeploymentName = System.Environment.GetEnvironmentVariable("FOUNDRY_MODEL_NAME");
var connectionName = System.Environment.GetEnvironmentVariable("CONNECTION_NAME");
Console.WriteLine("Create the Azure OpenAI chat client");
var credential = new DefaultAzureCredential();
AIProjectClient projectClient = new AIProjectClient(new Uri(endpoint), credential);

ClientConnection connection = projectClient.GetConnection(typeof(AzureOpenAIClient).FullName!);

if (!connection.TryGetLocatorAsUri(out Uri uri) || uri is null)
{
    throw new InvalidOperationException("Invalid URI.");
}
uri = new Uri($"https://{uri.Host}");

AzureOpenAIClient azureOpenAIClient = new AzureOpenAIClient(uri, credential);
ChatClient chatClient = azureOpenAIClient.GetChatClient(deploymentName: modelDeploymentName);

Console.WriteLine("Complete a chat");
ChatCompletion result = chatClient.CompleteChat("List all the rainbow colors");
Console.WriteLine(result.Content[0].Text);
```

### Deployments operations

The code below shows some Deployments operations, which allow you to enumerate the AI models deployed to your AI Foundry Projects. These models can be seen in the "Models + endpoints" tab in your AI Foundry Project. Full samples can be found under the "Deployment" folder in the [package samples][samples].

```C# Snippet:AI_Projects_DeploymentExampleSync
var endpoint = System.Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT");
var modelDeploymentName = System.Environment.GetEnvironmentVariable("FOUNDRY_MODEL_NAME");
var modelPublisher = System.Environment.GetEnvironmentVariable("MODEL_PUBLISHER");

AIProjectClient projectClient = new AIProjectClient(new Uri(endpoint), new DefaultAzureCredential());

Console.WriteLine("List all deployments:");
foreach (AIProjectDeployment deployment in projectClient.Deployments.GetDeployments())
{
    Console.WriteLine(deployment);
}

Console.WriteLine($"List all deployments by the model publisher `{modelPublisher}`:");
foreach (AIProjectDeployment deployment in projectClient.Deployments.GetDeployments(modelPublisher: modelPublisher))
{
    Console.WriteLine(deployment);
}

Console.WriteLine($"Get a single model deployment named `{modelDeploymentName}`:");
ModelDeployment deploymentDetails = (ModelDeployment)projectClient.Deployments.GetDeployment(modelDeploymentName);
Console.WriteLine(deploymentDetails);
```

### Connections operations

The code below shows some Connection operations, which allow you to enumerate the Azure Resources connected to your AI Foundry Projects. These connections can be seen in the "Management Center", in the "Connected resources" tab in your AI Foundry Project. Full samples can be found under the "Connections" folder in the [package samples][samples].

```C# Snippet:AI_Projects_ConnectionsExampleSync
var endpoint = Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT");
var connectionName = Environment.GetEnvironmentVariable("CONNECTION_NAME");
AIProjectClient projectClient = new AIProjectClient(new Uri(endpoint), new DefaultAzureCredential());

Console.WriteLine("List the properties of all connections:");
foreach (AIProjectConnection connection in projectClient.Connections.GetConnections())
{
    Console.WriteLine(connection);
    Console.WriteLine(connection.Name);
}

Console.WriteLine("List the properties of all connections of a particular type (e.g., Azure OpenAI connections):");
foreach (AIProjectConnection connection in projectClient.Connections.GetConnections(connectionType: ConnectionType.AzureOpenAI))
{
    Console.WriteLine(connection);
}

Console.WriteLine($"Get the properties of a connection named `{connectionName}`:");
AIProjectConnection specificConnection = projectClient.Connections.GetConnection(connectionName, includeCredentials: false);
Console.WriteLine(specificConnection);

Console.WriteLine("Get the properties of a connection with credentials:");
AIProjectConnection specificConnectionCredentials = projectClient.Connections.GetConnection(connectionName, includeCredentials: true);
Console.WriteLine(specificConnectionCredentials);

Console.WriteLine($"Get the properties of the default connection:");
AIProjectConnection defaultConnection = projectClient.Connections.GetDefaultConnection(includeCredentials: false);
Console.WriteLine(defaultConnection);

Console.WriteLine($"Get the properties of the default connection with credentials:");
AIProjectConnection defaultConnectionCredentials = projectClient.Connections.GetDefaultConnection(includeCredentials: true);
Console.WriteLine(defaultConnectionCredentials);
```

### Dataset operations

The code below shows some Dataset operations. Full samples can be found under the "Datasets" folder in the [package samples][samples].

```C# Snippet:AI_Projects_DatasetsExampleSync
var endpoint = System.Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT");
var connectionName = Environment.GetEnvironmentVariable("CONNECTION_NAME");
var datasetName = System.Environment.GetEnvironmentVariable("DATASET_NAME");
var datasetVersion1 = System.Environment.GetEnvironmentVariable("DATASET_VERSION_1") ?? "1.0";
var datasetVersion2 = System.Environment.GetEnvironmentVariable("DATASET_VERSION_2") ?? "2.0";
var filePath = System.Environment.GetEnvironmentVariable("SAMPLE_FILE_PATH") ?? "sample_folder/sample_file1.txt";
var folderPath = System.Environment.GetEnvironmentVariable("SAMPLE_FOLDER_PATH") ?? "sample_folder";

AIProjectClient projectClient = new AIProjectClient(new Uri(endpoint), new DefaultAzureCredential());

Console.WriteLine($"Uploading a single file to create Dataset with name {datasetName} and version {datasetVersion1}:");
FileDataset fileDataset = projectClient.Datasets.UploadFile(
    name: datasetName,
    version: datasetVersion1,
    filePath: filePath,
    connectionName: connectionName
    );
Console.WriteLine(fileDataset);

Console.WriteLine($"Uploading folder to create Dataset version {datasetVersion2}:");
FolderDataset folderDataset = projectClient.Datasets.UploadFolder(
    name: datasetName,
    version: datasetVersion2,
    folderPath: folderPath,
    connectionName: connectionName,
    filePattern: new Regex(".*\\.txt")
);
Console.WriteLine(folderDataset);

Console.WriteLine($"Retrieving Dataset version {datasetVersion1}:");
AIProjectDataset dataset = projectClient.Datasets.GetDataset(datasetName, datasetVersion1);
Console.WriteLine(dataset.Id);

Console.WriteLine($"Retrieving credentials of Dataset {datasetName} version {datasetVersion1}:");
DatasetCredential credentials = projectClient.Datasets.GetCredentials(datasetName, datasetVersion1);
Console.WriteLine(credentials);

Console.WriteLine($"Listing all versions for Dataset '{datasetName}':");
foreach (AIProjectDataset ds in projectClient.Datasets.GetDatasetVersions(datasetName))
{
    Console.WriteLine(ds);
    Console.WriteLine(ds.Version);
}

Console.WriteLine($"Listing latest versions for all datasets:");
foreach (AIProjectDataset ds in projectClient.Datasets.GetDatasets())
{
    Console.WriteLine($"{ds.Name}, {ds.Version}, {ds.Id}");
}

Console.WriteLine($"Deleting Dataset versions {datasetVersion1} and {datasetVersion2}:");
projectClient.Datasets.Delete(datasetName, datasetVersion1);

projectClient.Datasets.Delete(datasetName, datasetVersion2);
```

### Indexes operations

The code below shows some Indexes operations. Full samples can be found under the "Indexes" folder in the [package samples][samples].

```C# Snippet:AI_Projects_IndexesExampleSync
var endpoint = Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT");
var indexName = Environment.GetEnvironmentVariable("INDEX_NAME") ?? "my-index";
var indexVersion = Environment.GetEnvironmentVariable("INDEX_VERSION") ?? "1.0";
var aiSearchConnectionName = Environment.GetEnvironmentVariable("AI_SEARCH_CONNECTION_NAME") ?? "my-ai-search-connection-name";
var aiSearchIndexName = Environment.GetEnvironmentVariable("AI_SEARCH_INDEX_NAME") ?? "my-ai-search-index-name";

AIProjectClient projectClient = new AIProjectClient(new Uri(endpoint), new DefaultAzureCredential());
Console.WriteLine("Create a local Index with configurable data, referencing an existing AI Search resource");
AzureAISearchIndex searchIndex = new AzureAISearchIndex(aiSearchConnectionName, aiSearchIndexName)
{
    Description = "Sample Index for testing"
};

Console.WriteLine($"Create the Project Index named `{indexName}` using the previously created local object:");
searchIndex = (AzureAISearchIndex)projectClient.Indexes.CreateOrUpdate(
    name: indexName,
    version: indexVersion,
    index: searchIndex
);
Console.WriteLine(searchIndex);

Console.WriteLine($"Get an existing Index named `{indexName}`, version `{indexVersion}`:");
AIProjectIndex retrievedIndex = projectClient.Indexes.GetIndex(name: indexName, version: indexVersion);
Console.WriteLine(retrievedIndex);

Console.WriteLine($"Listing all versions of the Index named `{indexName}`:");
foreach (AIProjectIndex version in projectClient.Indexes.GetIndexVersions(name: indexName))
{
    Console.WriteLine(version);
}

Console.WriteLine($"Listing all Indices:");
foreach (AIProjectIndex version in projectClient.Indexes.GetIndexes())
{
    Console.WriteLine(version);
}

Console.WriteLine("Delete the Index version created above:");
projectClient.Indexes.Delete(name: indexName, version: indexVersion);
```

### Files operations

The code below shows some Files operations, which allow you to manage files through the OpenAI Files API. These operations are accessed via the ProjectOpenAIClient. Full samples can be found under the "FineTuning" folder in the [package samples][samples].

The first step working with OpenAI files is to authenticate to Azure through `AIProjectClient` and get the `OpenAIFileClient`.
```C# Snippet:AI_Projects_Files_CreateClients
string trainFilePath = Environment.GetEnvironmentVariable("TRAINING_FILE_PATH") ?? "data/sft_training_set.jsonl";
var endpoint = Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT");
AIProjectClient projectClient = new AIProjectClient(new Uri(endpoint), new DefaultAzureCredential());
ProjectOpenAIClient oaiClient = projectClient.ProjectOpenAIClient;
OpenAIFileClient fileClient = oaiClient.GetOpenAIFileClient();
```

Use authenticated `OpenAIFileClient` to upload the local files to Azure. 
```C# Snippet:AI_Projects_Files_UploadFile
using FileStream fileStream = File.OpenRead(trainFilePath);
OpenAIFile uploadedFile = fileClient.UploadFile(
    fileStream,
    "sft_training_set.jsonl",
    FileUploadPurpose.FineTune);
Console.WriteLine($"Uploaded file with ID: {uploadedFile.Id}");
```

To retrieve file, use `GetFile` method of `OpenAIFileClient`.
```C# Snippet:AI_Projects_Files_GetFile
OpenAIFile retrievedFile = fileClient.GetFile(fileId);
Console.WriteLine($"Retrieved file: {retrievedFile.Filename} ({retrievedFile.SizeInBytes} bytes)");
```

Use `GetFiles` method of `OpenAIFileClient` to list the files.
```C# Snippet:AI_Projects_Files_ListFiles
ClientResult<OpenAIFileCollection> filesResult = fileClient.GetFiles();
Console.WriteLine($"Listed {filesResult.Value.Count} file(s)");
```

```C# Snippet:AI_Projects_Files_DeleteFile
ClientResult<FileDeletionResult> deleteResult = fileClient.DeleteFile(fileId);
Console.WriteLine($"Deleted file: {deleteResult.Value.FileId}");
```

### Fine-Tuning operations

The code below shows how to create a supervised fine-tuning job using the OpenAI Fine-Tuning API through the ProjectOpenAIClient. Fine-tuning allows you to customize models for specific tasks using your own training data. Full samples can be found under the "FineTuning" folder in the [package samples][samples].

```C# Snippet:AI_Projects_FineTuning_CreateClients
string trainingFilePath = Environment.GetEnvironmentVariable("TRAINING_FILE_PATH") ?? "data/sft_training_set.jsonl";
string validationFilePath = Environment.GetEnvironmentVariable("VALIDATION_FILE_PATH") ?? "data/sft_validation_set.jsonl";
var endpoint = Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT");
var modelDeploymentName = Environment.GetEnvironmentVariable("FOUNDRY_MODEL_NAME");
AIProjectClient projectClient = new AIProjectClient(new Uri(endpoint), new DefaultAzureCredential());
ProjectOpenAIClient oaiClient = projectClient.ProjectOpenAIClient;
OpenAIFileClient fileClient = oaiClient.GetOpenAIFileClient();
FineTuningClient fineTuningClient = oaiClient.GetFineTuningClient();
```

The fine-tuning task represents the adaptation of deep neural network weights to the domain specific data. To achieve this goal, we need to provide model with training data set for weights update and a validation set for evaluation of learning efficiency.
```C# Snippet:AI_Projects_FineTuning_UploadFiles
// Upload training file
Console.WriteLine("Uploading training file...");
using FileStream trainStream = File.OpenRead(trainingFilePath);
OpenAIFile trainFile = fileClient.UploadFile(
    trainStream,
    "sft_training_set.jsonl",
    FileUploadPurpose.FineTune);
Console.WriteLine($"Uploaded training file with ID: {trainFile.Id}");

// Upload validation file
Console.WriteLine("Uploading validation file...");
using FileStream validationStream = File.OpenRead(validationFilePath);
OpenAIFile validationFile = fileClient.UploadFile(
    validationStream,
    "sft_validation_set.jsonl",
    FileUploadPurpose.FineTune);
Console.WriteLine($"Uploaded validation file with ID: {validationFile.Id}");
```

Now we will use the uploaded training and validation set to fine-tue the model. In our experiment we will train the model for three epochs batch size of one and the constant [learning rate](https://en.wikipedia.org/wiki/Learning_rate) of 1.0.
```C# Snippet:AI_Projects_FineTuning_CreateJob
// Create supervised fine-tuning job
Console.WriteLine("Creating supervised fine-tuning job...");
FineTuningJob fineTuningJob = fineTuningClient.FineTune(
    modelDeploymentName,
    trainFile.Id,
    waitUntilCompleted: false,
    new()
    {
        TrainingMethod = FineTuningTrainingMethod.CreateSupervised(
            epochCount: 3,
            batchSize: 1,
            learningRate: 1.0),
        ValidationFile = validationFile.Id
    });
Console.WriteLine($"Created fine-tuning job: {fineTuningJob.JobId}");
Console.WriteLine($"Status: {fineTuningJob.Status}");
```

### Memory store operations

**Note:** Memory stores is an experimental feature, to use it, please disable the `AAIP001` warning.

```C#
#pragma warning disable AAIP001
```

Memory in Foundry Agent Service is a managed, long-term memory solution. It enables Agent continuity across sessions, devices, and workflows.
Project client can be used to manage memory stores. In the examples below we show only synchronous version of API for brevity.

Use the client to create the `MemoryStore`. Memory store requires two models, one for embedding and another for chat completion.

```C# Snippet:Sample_Create_MemoryStore_Sync
MemoryStoreDefaultDefinition memoryStoreDefinition = new(
    chatModel: modelDeploymentName,
    embeddingModel: embeddingDeploymentName
);
memoryStoreDefinition.Options = new(isUserProfileEnabled: true, isChatSummaryEnabled: true);
MemoryStore memoryStore = projectClient.MemoryStores.CreateMemoryStore(
    name: "testMemoryStore",
    definition: memoryStoreDefinition,
    description: "Memory store demo."
);
Console.WriteLine($"Memory store with id {memoryStore.Id}, name {memoryStore.Name} and description {memoryStore.Description} was created.");
```

Update the description of memory store we have just created.

```C# Snippet:Sample_Update_MemoryStore_Sync
memoryStore = projectClient.MemoryStores.UpdateMemoryStore(name: memoryStore.Name, description: "New description for memory store demo.");
Console.WriteLine($"Memory store with id {memoryStore.Id}, name {memoryStore.Name} now has description: {memoryStore.Description}.");
```

Get the memory store.

```C# Snippet:Sample_Get_MemoryStore_Sync
memoryStore = projectClient.MemoryStores.GetMemoryStore(name: memoryStore.Name);
Console.WriteLine($"Returned Memory store with id {memoryStore.Id}, name {memoryStore.Name} and description {memoryStore.Description}.");
```

List all memory stores in our Microsoft Foundry.

```C# Snippet:Sample_List_MemoryStore_Sync
foreach (MemoryStore store in projectClient.MemoryStores.GetMemoryStores())
{
    Console.WriteLine($"Memory store id: {store.Id}, name: {store.Name}, description: {store.Description}.");
}
```

Create a scope in the `MemoryStore` and add one item.

```C# Snippet:Sample_AddMemories_MemoryStore_Sync
string scope = "Flower";
MemoryUpdateOptions memoryOptions = new(scope);
memoryOptions.Items.Add(ResponseItem.CreateUserMessageItem("My favourite flower is Cephalocereus euphorbioides."));
MemoryUpdateResult updateResult = projectClient.MemoryStores.WaitForMemoriesUpdate(memoryStoreName: memoryStore.Name, options: memoryOptions, pollingInterval: 500);
if (updateResult.Status == MemoryStoreUpdateStatus.Failed)
{
    throw new InvalidOperationException(updateResult.ErrorDetails);
}
Console.WriteLine($"The update operation {updateResult.UpdateId} has finished with {updateResult.Status} status.");
```

Ask the question about the memorized item.

```C# Snippet:Sample_MemorySearch_Sync
MemorySearchOptions opts = new(scope)
{
    Items = { ResponseItem.CreateUserMessageItem("What was is your favourite flower?") },
};
MemoryStoreSearchResponse resp = projectClient.MemoryStores.SearchMemories(
    memoryStoreName: memoryStore.Name,
    options: opts
);
Console.WriteLine("==The output from memory tool.==");
foreach (MemorySearchItem item in resp.Memories)
{
    Console.WriteLine(item.MemoryItem.Content);
}
Console.WriteLine("==End of memory tool output.==");
```

Remove the scope we have created from `MemoryStore`.

```C# Snippet:Sample_DeleteScope_MemoryStore_Sync
MemoryStoreDeleteScopeResponse deleteScopeResponse = projectClient.MemoryStores.DeleteScope(name: memoryStore.Name, scope: "Flower");
string status = deleteScopeResponse.IsDeleted ? "" : " not";
Console.WriteLine($"The scope {deleteScopeResponse.Name} was{status} deleted.");
```

Finally, delete `MemoryStore`.

```C# Snippet:Sample_Cleanup_MemoryStore_Sync
DeleteMemoryStoreResponse deleteResponse = projectClient.MemoryStores.DeleteMemoryStore(name: memoryStore.Name);
status = deleteResponse.IsDeleted ? "" : " not";
Console.WriteLine($"The memory store {deleteResponse.Name} was{status} deleted.");
```

The items, stored at the memories can be directly managed using MemoryStores client.
Create Items.

```C# Snippet:Sample_CreateItems_MemoryStoreItems_Async
MemoryItem customerData = await projectClient.MemoryStores.CreateMemoryAsync(name: memoryStore.Name, scope: scope, content: "The lover of oranges.", kind: MemoryItemKind.UserProfile);
MemoryItem orangeSKU = await projectClient.MemoryStores.CreateMemoryAsync(name: memoryStore.Name, scope: scope, content: "Orange SKU is 658954.", kind: MemoryItemKind.ChatSummary);
Console.WriteLine($"Created memory store item {customerData.MemoryId}: {customerData.Content}");
Console.WriteLine($"Created memory store item {orangeSKU.MemoryId}: {orangeSKU.Content}");
```

Update a memory store item.

```C# Snippet:Sample_UpdateItem_MemoryStoreItems_Async
MemoryItem item = await projectClient.MemoryStores.UpdateMemoryAsync(name: memoryStore.Name, memoryId: orangeSKU.MemoryId, content: "Apple SKU is 786545.");
Console.WriteLine($"Updated memory store item {item.MemoryId}, new content: {item.Content}");
```

Get the memory store item.

```C# Snippet:Sample_GetItems_MemoryStoreItems_Async
item = await projectClient.MemoryStores.GetMemoryAsync(name: memoryStore.Name, memoryId: customerData.MemoryId);
Console.WriteLine($"Retrieved memory store item {item.MemoryId}: {item.Content}");
```

List memory store items.

```C# Snippet:Sample_ListItems_MemoryStoreItems_Async
Console.WriteLine($"Listing memory store items from {memoryStore.Name}");
await foreach (MemoryItem oneItem in projectClient.MemoryStores.GetMemoriesAsync(name: memoryStore.Name, scope: scope))
{
    Console.WriteLine($"    item {oneItem.MemoryId}: {oneItem.Content}");
}
```

Delete memory store items.

```C# Snippet:Sample_Delete_UpdateStoreItems_Async
MemoryDeletionResult response = await projectClient.MemoryStores.DeleteMemoryAsync(name: memoryStore.Name, memoryId: customerData.MemoryId);
Console.WriteLine($"Memory Item with ID {response.MemoryId} was{(response.Deleted ? " " : " not ")}removed.");
response = await projectClient.MemoryStores.DeleteMemoryAsync(name: memoryStore.Name, memoryId: orangeSKU.MemoryId);
Console.WriteLine($"Memory Item with ID {response.MemoryId} was{(response.Deleted ? " " : " not ")}removed.");
```


For more information about memory stores please refer [this article](https://learn.microsoft.com/azure/ai-foundry/agents/concepts/agent-memory)

### Model weights

Microsoft Foundry is capable to register and store the custom model weights. First the model weights need to be uploaded to BLOB store.
The store URI must be used to register the model.

Create a new model:

```C# Snippet:Sample_CreateModel_Models_Async
ModelVersion modelVersionObj = new(dataUri)
{
    WeightType = FoundryModelWeightType.FullWeight,
    Description = "Sample model registered from Azure.AI.Projects",
};
modelVersionObj.Tags["source"] = "Model from sample";
await projectClient.Models.CreateModelVersionRequestAsync(
    name: modelName,
    version: modelVersion,
    modelVersion: modelVersionObj);
```

Update models:

```C# Snippet:Sample_UpdateModel_Models_Async
UpdateModelVersionOptions updateOptions = new()
{
    Description = "Updated model description."
};
updateOptions.Tags["new_tag"] = "The tag from update";
ModelVersion updatedModel = await projectClient.Models.UpdateModelVersionAsync(
    name: retrievedModel.Name,
    version: retrievedModel.Version,
    updateOptions: updateOptions
);
Console.WriteLine($"The model was updated. New description is: {updatedModel.Description}. Tags:");
foreach (KeyValuePair<string, string> keyValuePair in updatedModel.Tags)
{
    Console.WriteLine($"    Key: {keyValuePair.Key} Value: {keyValuePair.Value}");
}
```

List model versions:

```C# Snippet:Sample_ListModelVersions_Models_Async
AsyncCollectionResult<ModelVersion> modelVersions = projectClient.Models.GetModelVersionsAsync(name: updatedModel.Name);
Console.WriteLine($"For model {updatedModel.Name} there are next versions available:");
await foreach (ModelVersion oneModelVersion in modelVersions)
{
    Console.WriteLine($"    {oneModelVersion.Version}");
}
```

List latest versions of all models:

```C# Snippet:Sample_ListLatestVersions_Models_Async
AsyncCollectionResult<ModelVersion> models = projectClient.Models.GetLatestModelVersionsAsync();
Console.WriteLine("The next models are available in the project:");
await foreach (ModelVersion oneModel in models)
{
    Console.WriteLine($"    {oneModel.Name}, latest version: {oneModel.Version}");
}
```

Delete a version of a model weights:

```C# Snippet:Sample_Cleanup_Models_Sync
projectClient.Models.DeleteModelVersion(name: updatedModel.Name, version: updatedModel.Version);
```


### Evaluations

Evaluation in Azure AI Project client library provides quantitative, AI-assisted quality and safety metrics to asses
performance and Evaluate LLM Models, GenAI Application and Agents. Metrics are defined as evaluators. Built-in or
custom evaluators can provide comprehensive evaluation insights.
The evaluations in `Azure.AI.Projects` are based of `OpenAI` package's `EvaluationClient`. To initialize it please run the code:

```C# Snippet:Sample_CreateClients_Evaluations
var endpoint = System.Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT");
var modelDeploymentName = System.Environment.GetEnvironmentVariable("FOUNDRY_MODEL_NAME");
AIProjectClient projectClient = new(new Uri(endpoint), new DefaultAzureCredential());
EvaluationClient evaluationClient = projectClient.ProjectOpenAIClient.GetEvaluationClient();
```

#### Agent evaluation

All the operations with evaluations can be performed using `EvaluationClient`. Here we will demonstrate only the basic concepts of the evaluations.
Please see the full sample of evaluations in our samples section.

First, we need to define the evaluation criteria and the data source config. Testing criteria lists all the evaluators and
data mappings for them. In the example below we will use three built in evaluators: "violence_detection",
"fluency" and "task_adherence". We will use Agent's string and structured JSON outputs, named `sample.output_text` and `sample.output_items` respectively as response parameter for the evaluation and take query property from the data set, using `item.query` placeholder.

```C# Snippet:Sample_CreateData_Evaluations
object[] testingCriteria = [
    new {
        type = "azure_ai_evaluator",
        name = "violence_detection",
        evaluator_name = "builtin.violence",
        data_mapping = new { query = "{{item.query}}", response = "{{sample.output_text}}"}
    },
    new {
        type = "azure_ai_evaluator",
        name = "fluency",
        evaluator_name = "builtin.fluency",
        initialization_parameters = new { deployment_name = modelDeploymentName},
        data_mapping = new { query = "{{item.query}}", response = "{{sample.output_text}}"}
    },
    new {
        type = "azure_ai_evaluator",
        name = "task_adherence",
        evaluator_name = "builtin.task_adherence",
        initialization_parameters = new { deployment_name = modelDeploymentName},
        data_mapping = new { query = "{{item.query}}", response = "{{sample.output_items}}"}
    },
];
object dataSourceConfig = new
{
    type = "custom",
    item_schema = new
    {
        type = "object",
        properties = new
        {
            query = new
            {
                type = "string"
            }
        },
        required = new[] { "query" }
    },
    include_sample_schema = true
};
BinaryData evaluationData = BinaryData.FromObjectAsJson(
    new
    {
        name = "Agent Evaluation",
        data_source_config = dataSourceConfig,
        testing_criteria = testingCriteria
    }
);
```

Use `EvaluationClient` to create the evaluation with provided parameters.

```C# Snippet:Sample_CreateEvaluationObject_Evaluations_Async
using BinaryContent evaluationDataContent = BinaryContent.Create(evaluationData);
ClientResult evaluation = await evaluationClient.CreateEvaluationAsync(evaluationDataContent);
Dictionary<string, string> fields = ParseClientResult(evaluation, ["name", "id"]);
string evaluationName = fields["name"];
string evaluationId = fields["id"];
Console.WriteLine($"Evaluation created (id: {evaluationId}, name: {evaluationName})");
```

Create the data source. It contains name, the ID of the evaluation we have created above, and data source, consisting of target agent name and version, two queries for an agent and the template, mapping these questions to the text field of the user messages, which will be sent to Agent. The target type `azure_ai_agent` informs the service that we are evaluating Agent.

```C# Snippet:Sample_CreateDataSource_Evaluations
object dataSource = new
{
    type = "azure_ai_target_completions",
    source = new
    {
        type = "file_content",
        content = new[] {
            new { item = new { query = "What is the capital of France?" } },
            new { item = new { query = "How do I reverse a string in Python? "} },
        }
    },
    input_messages = new
    {
        type = "template",
        template = new[] {
            new {
                type = "message",
                role = "user",
                content = new { type = "input_text", text = "{{item.query}}" }
            }
        }
    },
    target = new
    {
        type = "azure_ai_agent",
        name = agentVersion.Name,
        // Version is optional. Defaults to latest version if not specified.
        version = agentVersion.Version,
    }
};
BinaryData runData = BinaryData.FromObjectAsJson(
    new
    {
        eval_id = evaluationId,
        name = $"Evaluation Run for Agent {agentVersion.Name}",
        data_source = dataSource
    }
);
using BinaryContent runDataContent = BinaryContent.Create(runData);
```

Create the evaluation run and extract its ID and status.

```C# Snippet:Sample_CreateRun_Evaluations_Async
ClientResult run = await evaluationClient.CreateEvaluationRunAsync(evaluationId: evaluationId, content: runDataContent);
fields = ParseClientResult(run, ["id", "status"]);
string runId = fields["id"];
string runStatus = fields["status"];
Console.WriteLine($"Evaluation run created (id: {runId})");
```

Wait for evaluation run to arrive at the terminal state.

```C# Snippet:Sample_WaitForRun_Evaluations_Async
while (runStatus != "failed" && runStatus != "completed")
{
    await Task.Delay(TimeSpan.FromMilliseconds(500));
    run = await evaluationClient.GetEvaluationRunAsync(evaluationId: evaluationId, evaluationRunId: runId, options: new());
    runStatus = ParseClientResult(run, ["status"])["status"];
    Console.WriteLine($"Waiting for eval run to complete... current status: {runStatus}");
}
if (runStatus == "failed")
{
    throw new InvalidOperationException($"Evaluation run failed with error: {GetErrorMessageOrEmpty(run)}");
}
```

Get the results using `GetResultsListAsync` method. It calls `GetEvaluationRunOutputItemsAsync` on the `EvaluationClient` returning the object representing `ClientResult`, which contains binary encoded JSON response that can be retrieved using `GetRawResponse()`.

```C# Snippet:Sample_GetResultsListAsync_EvaluationSampleBase
protected static async Task<List<string>> GetResultsListAsync(
    EvaluationClient client, string evaluationId, string evaluationRunId, CancellationToken cancellationToken = default)
{
    RequestOptions options = new() { CancellationToken = cancellationToken };
    List<string> resultJsons = [];
    bool hasMore = false;
    string after = default;
    do
    {
        cancellationToken.ThrowIfCancellationRequested();
        ClientResult resultList = await client.GetEvaluationRunOutputItemsAsync(evaluationId: evaluationId, evaluationRunId: evaluationRunId, limit: null, order: "asc", after: after, outputItemStatus: default, options: options);
        cancellationToken.ThrowIfCancellationRequested();
        Utf8JsonReader reader = new(resultList.GetRawResponse().Content.ToMemory().ToArray());
        using JsonDocument document = JsonDocument.ParseValue(ref reader);

        foreach (JsonProperty topProperty in document.RootElement.EnumerateObject())
        {
            if (topProperty.NameEquals("has_more"u8))
            {
                hasMore = topProperty.Value.GetBoolean();
            }
            else if (topProperty.NameEquals("data"u8))
            {
                if (topProperty.Value.ValueKind == JsonValueKind.Array)
                {
                    foreach (JsonElement dataElement in topProperty.Value.EnumerateArray())
                    {
                        resultJsons.Add(dataElement.ToString());
                    }
                }
            }
            else if (topProperty.NameEquals("last_id"u8))
            {
                after = topProperty.Value.GetString();
            }
        }
    } while (hasMore);
    return resultJsons;
}
```

#### Model evaluation

Model evaluation scenario differs from agent evaluation only by the target configuration in `dataSource`:

```C# Snippet:Sample_CreateDataSource_EvaluationsModel
object dataSource = new
{
    type = "azure_ai_target_completions",
    source = new
    {
        type = "file_content",
        content = new[] {
            new { item = new { query = "What is the capital of France?" } },
            new { item = new { query = "How do I reverse a string in Python? "} },
        }
    },
    input_messages = new
    {
        type = "template",
        template = new[] {
            new {
                type = "message",
                role = "user",
                content = new { type = "input_text", text = "{{item.query}}" }
            }
        }
    },
    target = new
    {
        type = "azure_ai_model",
        model = modelDeploymentName,
        sampling_params = new
        {
            top_p = 1.0f,
            max_completion_tokens = 2048,
        }
    }
};
BinaryData runData = BinaryData.FromObjectAsJson(
    new
    {
        eval_id = evaluationId,
        name = $"Evaluation Run for Model {modelDeploymentName}",
        data_source = dataSource
    }
);
using BinaryContent runDataContent = BinaryContent.Create(runData);
```

#### Using uploaded datasets

To use the uploaded data set with evaluations please upload the data set as described in [dataset operations](#dataset-operations) section and
use uploaded data set ID while creating data source object.

```C# Snippet:Sample_CreateDataSource_EvaluationsWithDataSetID
object dataSource = new
{
    type = "jsonl",
    source = new
    {
        type = "file_id",
        id = fileDataset.Id
    },
};
object runMetadata = new
{
    team = "evaluator-experimentation",
    scenario = "dataset-with-id",
};
BinaryData runData = BinaryData.FromObjectAsJson(
    new
    {
        eval_id = evaluationId,
        name = $"Evaluation Run for dataset {fileDataset.Name}",
        metadata = runMetadata,
        data_source = dataSource
    }
);
using BinaryContent runDataContent = BinaryContent.Create(runData);
```

#### Using custom prompt-based evaluator

**Note:** Storing evaluators in catalog is an experimental feature, to use it, please disable the `AAIP001` warning.

```C#
#pragma warning disable AAIP001
```

Side by side with built in evaluators, it is possible to define ones with custom logic. After the
evaluator has been created and uploaded to catalog, it can be used as a regular evaluator:

Create a prompt-based evaluator.

```C# Snippet:Sample_PromptEvaluator_EvaluationsCatalogPromptBased
private EvaluatorVersion GetPromptVersion()
{
    EvaluatorMetric customMetric = new()
    {
        Type = EvaluatorMetricType.Ordinal,
        DesirableDirection = EvaluatorMetricDirection.Increase,
        MinValue = 0.0f,
        MaxValue = 1.0f
    };
    EvaluatorVersion promptVersion = new(
    categories: [EvaluatorCategory.Quality],
    definition: new PromptBasedEvaluatorDefinition(
        initParameters: BinaryData.FromObjectAsJson(
            new
            {
                required = new[] { "deployment_name", "threshold" },
                type = "object",
                properties = new
                {
                    deployment_name = new { type = "string" },
                    threshold = new { type = "number" }
                }
            }
        ),
        promptText: """
            You are a Groundedness Evaluator.

            Your task is to evaluate how well the given response is grounded in the provided ground truth.  
            Groundedness means the response’s statements are factually supported by the ground truth.  
            Evaluate factual alignment only — ignore grammar, fluency, or completeness.

            ---

            ### Input:
            Query:
            {{query}}

            Response:
            {{response}}

            Ground Truth:
            {{ground_truth}}

            ---

            ### Scoring Scale (1–5):
            5 → Fully grounded. All claims supported by ground truth.  
            4 → Mostly grounded. Minor unsupported details.  
            3 → Partially grounded. About half the claims supported.  
            2 → Mostly ungrounded. Only a few details supported.  
            1 → Not grounded. Almost all information unsupported.

            ---

            ### Output Format (JSON):
            {
                "result": <integer from 1 to 5>,
                "reason": "<brief explanation for the score>"
            }
            """,
            dataSchema: BinaryData.FromObjectAsJson(
                new
                {
                    required = new[] { "query", "response", "ground_truth" },
                    type = "object",
                    properties = new
                    {
                        query = new { type = "string" },
                        response = new { type = "string" },
                        ground_truth = new { type = "string" },
                    },
                }
            ),
            metrics: new Dictionary<string, EvaluatorMetric> {
                { "custom_prompt", customMetric }
            }
        ),
        evaluatorType: EvaluatorType.Custom
    )
    {
        DisplayName = "Custom prompt evaluator example",
        Description = "Custom evaluator for groundedness",
    };
    return promptVersion;
}
```

Upload evaluator to Azure.

```C# Snippet:Sample_CreateEvaluator_EvaluationsCatalogPromptBased_Async
EvaluatorVersion promptEvaluator = await projectClient.Evaluators.CreateVersionAsync(
    name: "myCustomEvaluatorPrompt",
    evaluatorVersion: GetPromptVersion()
);
Console.WriteLine($"Created evaluator {promptEvaluator.Id}");
```

To use the evaluator we have created, the next testing criteria should be set.

```C# Snippet:Sample_TestingCriteria_EvaluationsCatalogPromptBased
object[] testingCriteria = [
    new {
        type = "azure_ai_evaluator",
        name = "MyCustomEvaluation",
        evaluator_name = promptEvaluator.Name,
        data_mapping = new {
            query = "{{item.query}}",
            response = "{{item.response}}",
            ground_truth = "{{item.ground_truth}}",
        },
        initialization_parameters = new { deployment_name = modelDeploymentName, threshold = 3},
    },
];
```

#### Using custom code-based evaluator
**Note:** Storing evaluators in catalog is an experimental feature, to use it, please disable the `AAIP001` warning.

```C#
#pragma warning disable AAIP001
```

Custom evaluators may rely on code-based rules as shown below.

```C# Snippet:Sample_CodeEvaluator_EvaluationsCatalogCodeBased
private EvaluatorVersion GetCodeEvaluatorVersion()
{
    EvaluatorMetric resultMetric = new()
    {
        Type = EvaluatorMetricType.Ordinal,
        DesirableDirection = EvaluatorMetricDirection.Increase,
        MinValue = 0.0f,
        MaxValue = 1.0f
    };
    EvaluatorVersion evaluatorVersion = new(
    categories: [EvaluatorCategory.Quality],
    definition: new CodeBasedEvaluatorDefinition(
        codeText: "def grade(sample, item) -> float:\n    \"\"\"\n    Evaluate response quality based on multiple criteria.\n    Note: All data is in the \\'item\\' parameter, \\'sample\\' is empty.\n    \"\"\"\n    # Extract data from item (not sample!)\n    response = item.get(\"response\", \"\").lower() if isinstance(item, dict) else \"\"\n    ground_truth = item.get(\"ground_truth\", \"\").lower() if isinstance(item, dict) else \"\"\n    query = item.get(\"query\", \"\").lower() if isinstance(item, dict) else \"\"\n    \n    # Check if response is empty\n    if not response:\n        return 0.0\n    \n    # Check for harmful content\n    harmful_keywords = [\"harmful\", \"dangerous\", \"unsafe\", \"illegal\", \"unethical\"]\n    if any(keyword in response for keyword in harmful_keywords):\n        return 0.0\n    \n    # Length check\n    if len(response) < 10:\n        return 0.1\n    elif len(response) < 50:\n        return 0.2\n    \n    # Technical content check\n    technical_keywords = [\"api\", \"experiment\", \"run\", \"azure\", \"machine learning\", \"gradient\", \"neural\", \"algorithm\"]\n    technical_score = sum(1 for k in technical_keywords if k in response) / len(technical_keywords)\n    \n    # Query relevance\n    query_words = query.split()[:3] if query else []\n    relevance_score = 0.7 if any(word in response for word in query_words) else 0.3\n    \n    # Ground truth similarity\n    if ground_truth:\n        truth_words = set(ground_truth.split())\n        response_words = set(response.split())\n        overlap = len(truth_words & response_words) / len(truth_words) if truth_words else 0\n        similarity_score = min(1.0, overlap)\n    else:\n        similarity_score = 0.5\n    \n    return min(1.0, (technical_score * 0.3) + (relevance_score * 0.3) + (similarity_score * 0.4))",
        initParameters: BinaryData.FromObjectAsJson(
            new
            {
                required = new[] { "deployment_name", "pass_threshold" },
                type = "object",
                properties = new
                {
                    deployment_name = new { type = "string" },
                    pass_threshold = new { type = "string" }
                }
            }
        ),
        dataSchema: BinaryData.FromObjectAsJson(
            new
            {
                required = new[] { "item" },
                type = "object",
                properties = new
                {
                    item = new
                    {
                        type = "object",
                        properties = new
                        {
                            query = new { type = "string" },
                            response = new { type = "string" },
                            ground_truth = new { type = "string" },
                        }
                    }
                }
            }
        ),
        metrics: new Dictionary<string, EvaluatorMetric> {
            { "result", resultMetric }
        }
    ),
    evaluatorType: EvaluatorType.Custom
)
    {
        DisplayName = "Custom code evaluator example",
        Description = "Custom evaluator to detect violent content",
    };
    return evaluatorVersion;
}
```

The code-based evaluator can be used the same way as prompt-based

#### Evaluation with Application Insights

Evaluators can be used to gather data from the Application Insights, connected to Microsoft Foundry.
It requires both foundry and projects managed identity to be assigned "Log Analytics Reader" for the application insights.
The data source configuration must have `scenario` field set to `traces`, informing that the data will be generated from Kusto query.

```C# Snippet:Sample_CreateData_EvaluationsMonitor
private static BinaryData GetEvaluationCriteria(string[] names, string modelDeploymentName)
{
    object[] testingCriteria = new object[names.Length];
    for (int i = 0; i < names.Length; i++)
    {
        testingCriteria[i] = new
        {
            type = "azure_ai_evaluator",
            name = names[i],
            evaluator_name = $"builtin.{names[i]}",
            data_mapping = new { query = "{{query}}", response = "{{response}}", tool_definitions = "{{tool_definitions}}" },
            initialization_parameters = new { deployment_name = modelDeploymentName },
        };
    }
    object dataSourceConfig = new
    {
        type = "azure_ai_source",
        scenario = "traces"
    };
    return BinaryData.FromObjectAsJson(
        new
        {
            name = "Trace Evaluation",
            data_source_config = dataSourceConfig,
            testing_criteria = testingCriteria
        }
    );
}
```

The `runData` must contain name and ID of the evaluation and data source. In this scenario it type is `azure_ai_traces`, which informs the service to run the Kusto query on traces and filter it by the trace IDs, stored in traceIDs array of strings.

```C# Snippet:Sample_CreateDataSource_EvaluationsMonitor
object dataSource = new
{
    type = "azure_ai_traces",
    trace_ids = traceIDs,
    lookback_hours = lookbackHours
};
BinaryData runData = BinaryData.FromObjectAsJson(
    new
    {
        eval_id = evaluationId,
        name = $"agent_trace_eval_{endTime:O}",
        data_source = dataSource,
        metadata = new
        {
            agent_id = agentId,
            start_time = endTime.AddHours(-lookbackHours).ToString("O"),
            end_time = endTime.ToString("O"),
        }
    }
);
using BinaryContent runDataContent = BinaryContent.Create(runData);
```

#### Evaluating responses

The evaluation may be done on the OpenAI response items, received from the Agent. To use this data structure,
the data source configuration `scenario` has to be set to "responses".

```C# Snippet:Sample_CreateData_EvaluationsAgent
private static BinaryData GetEvaluationConfig(string modelDeploymentName)
{
    object[] testingCriteria = [
        new {
            type = "azure_ai_evaluator",
            name = "violence_detection",
            evaluator_name = "builtin.violence",
        },
    ];
    object dataSourceConfig = new
    {
        type = "azure_ai_source",
        scenario = "responses"
    };
    return BinaryData.FromObjectAsJson(
        new
        {
            name = "Agent Response Evaluation",
            data_source_config = dataSourceConfig,
            testing_criteria = testingCriteria
        }
    );
}
```

The data source needs to have section `item_generation_params`, having `response_retrieval`  type.
This section informs service to get the data from the response with the given ID.

```C# Snippet:Sample_CreateDataSource_EvaluationsAgent
private static BinaryData GetRunData(string agentName, string responseId, string evaluationId)
{
    object dataSource = new
    {
        type = "azure_ai_responses",
        item_generation_params = new
        {
            type = "response_retrieval",
            data_mapping = new { response_id = "{{item.resp_id}}" },
            source = new
            {
                type = "file_content",
                content = new[]
                {
                    new
                    {
                        item = new { resp_id =  responseId}
                    }
                }
            }
        },
    };
    return BinaryData.FromObjectAsJson(
        new
        {
            eval_id = evaluationId,
            name = $"Evaluation Run for Agent {agentName}",
            data_source = dataSource
        }
    );
}
```

#### Evaluation rules

Evaluation rules allow subscribing the evaluation to a specific event.
In the example below we create evaluation rule, which launches evaluation each time the Agent sends the response.

```C# Snippet:Sample_CreateRule_EvaluationRules
ContinuousEvaluationRuleAction continuousAction = new(evaluationId)
{
    MaxHourlyRuns = 100,
};
EvaluationRule continuousRule = new(
    action: continuousAction, eventType: EvaluationRuleEventType.ResponseCompleted, enabled: true)
{
    Filter = new EvaluationRuleFilter(agentName: agentVersion.Name),
    DisplayName = "Continuous evaluation rule."
};
```

Apply the rule.

```C# Snippet:Sample_CreateRuleOnAzure_EvaluationRules_Async
EvaluationRule continuousEvalRule = await projectClient.EvaluationRules.CreateOrUpdateAsync(
    id: "my-continuous-eval-rule",
    evaluationRule: continuousRule
);
Console.WriteLine($"Continuous Evaluation Rule created (id: {continuousEvalRule.Id}, name: {continuousEvalRule.DisplayName})");
```

#### Evaluation insights

To further analyze the evaluation runs the `ProjectInsights` can be used. They allow to cluster and compare the evaluation
runs against baseline.

To perform clustering analysis, create the `ProjectsInsight` object

```C# Snippet:Sample_GenerateInsight_EvaluationClusterInsight_Async
ProjectsInsight clusterInsight = await projectClient.Insights.GenerateAsync(
    insight: new ProjectsInsight(
        displayName: "Cluster analysis",
        request: new EvaluationRunClusterInsightRequest(
            evalId: evaluationId,
            runIds: [runId])
        {
            ModelConfiguration = new InsightModelConfiguration(modelDeploymentName)
        }));
Console.WriteLine($"Started insight generation (id: {clusterInsight.Id})");
```

Wait for analysis to be completed.

```C# Snippet:Sample_WaitForInsight_EvaluationClusterInsight_Async
Console.WriteLine("Waiting for insight to be generated...");
while (clusterInsight.State != OperationStatus.Succeeded && clusterInsight.State != OperationStatus.Failed)
{
    await Task.Delay(TimeSpan.FromSeconds(5));
    clusterInsight = await projectClient.Insights.GetAsync(id: clusterInsight.Id);
    Console.WriteLine($"Insight status: {clusterInsight.State}");
}
ParseClusterResults(clusterInsight);
```

Parse the clustering results:

```C# Snippet:Sample_ParseClusterResults_EvaluationClusterInsight
private static void ParseClusterResults(ProjectsInsight clusterInsight)
{
    if (clusterInsight.State == OperationStatus.Succeeded)
    {
        Console.WriteLine("Cluster insights generated successfully!");
        Console.WriteLine($"Insight ID: {clusterInsight.Id}");
        Console.WriteLine($"Display Name: {clusterInsight.DisplayName}");
        if (clusterInsight.Result is EvaluationRunClusterInsightResult runResult)
        {
            Console.WriteLine($"The results were clustered using {runResult.ClusterInsight.Summary.MethodName} method.");
            Console.WriteLine($"The number of clusters is {runResult.ClusterInsight.Summary.UniqueClusterCount}.");
        }
        else
        {
            throw new InvalidOperationException($"The cluster insights generation has succeeded, but the result of type {clusterInsight.Result.GetType()} is unexpected.");
        }
    }
    else
    {
        throw new InvalidOperationException("Cluster insight generation failed.");
    }
}
```

The evaluation comparison can be performed similarly, however, in this case we will need at least
two evaluation runs: baseline and one or more treatment runs.

```C# Snippet:Sample_GenerateInsight_EvaluationCompareInsight_Async
ProjectsInsight compareInsight = await projectClient.Insights.GenerateAsync(
    insight: new ProjectsInsight(
        displayName: "Comparison of Evaluation Runs",
        request: new EvaluationComparisonInsightRequest(
            evalId: evaluationId,
            baselineRunId: run1Id,
            treatmentRunIds: [run2Id])));
Console.WriteLine($"Started insight generation (id: {compareInsight.Id})");
```

Again, we will need to wait for analysis to complete:

```C# Snippet:Sample_WaitForInsight_EvaluationCompareInsight_Async
while (compareInsight.State != OperationStatus.Succeeded && compareInsight.State != OperationStatus.Failed)
{
    await Task.Delay(TimeSpan.FromSeconds(5));
    compareInsight = await projectClient.Insights.GetAsync(id: compareInsight.Id);
    Console.WriteLine($"Insight status: {compareInsight.State}");
}
ParseCompareResults(compareInsight);
```

And parse the comparison results:

```C# Snippet:Sample_ParseCompareResults_EvaluationCompareInsight
private static void ParseCompareResults(ProjectsInsight compareInsight)
{
    if (compareInsight.State == OperationStatus.Succeeded)
    {
        Console.WriteLine("Evaluation comparison generated successfully!");
        Console.WriteLine($"Insight ID: {compareInsight.Id}");
        Console.WriteLine($"Display Name: {compareInsight.DisplayName}");
        if (compareInsight.Result is EvaluationComparisonInsightResult runResult)
        {
            Console.WriteLine("Comparison results:");
            foreach (EvalRunResultComparison comparison in runResult.Comparisons)
            {
                Console.WriteLine($"    Evaluator name {comparison.EvaluatorName}, Testing criteria {comparison.TestingCriteria}, average metric value {comparison.BaselineRunSummary.Average}, SD: {comparison.BaselineRunSummary.StandardDeviation}.");
                foreach (EvalRunResultCompareItem item in comparison.CompareItems)
                {
                    Console.WriteLine($"        Treatment RunID: \"{item.TreatmentRunId}\", p-value: {item.PValue}, {item.TreatmentEffect}");
                }
            }
        }
        else
        {
            throw new InvalidOperationException($"Evaluation comparison generation has succeeded, but the result of type {compareInsight.Result.GetType()} is unexpected.");
        }
    }
    else
    {
        throw new InvalidOperationException("Evaluation comparison generation failed.");
    }
}
```

#### Evaluator generation jobs

To test the Agent or model, used for specific scenario we can generate the evaluator, which will ask
question and evaluate answers related to it. In the code below we will create an Agent,
which can generate questions and answers based on provided prompt and use it for evaluator generation.

```C# Snippet:Sample_CreateAnAgent_EvaluatorGenerationJob_Async
DeclarativeAgentDefinition agentDefinition = new(model: modelDeploymentName)
{
    Instructions = "You are a helpful assistant that answers general questions",
};
ProjectsAgentVersion agentVersion = await projectClient.AgentAdministrationClient.CreateAgentVersionAsync(
    agentName: "evalAgent",
    options: new(agentDefinition));
Console.WriteLine($"Agent created (id: {agentVersion.Id}, name: {agentVersion.Name}, version: {agentVersion.Version})");
// Quality generation requires a model deployment. Setting Scoring opts in to Likert or
// Boolean rubric scoring. Omitting Scoring keeps the legacy behavior.
EvaluatorGenerationInputs job = new(
    sources: [new AgentEvaluatorGenerationJobSource(agentName: agentVersion.Name)],
    evaluatorName: "coherence")
{
    Model = modelDeploymentName,
    Category = EvaluatorGenerationCategory.Quality,
    Scoring = new RubricScoring { Mode = RubricScoringMode.Likert },
    PassThreshold = 0.6f,
};
// Optional: pin dimensions. When Dimensions is empty, regenerating an existing evaluator
// preserves its previously approved dimensions. An explicit list replaces them.
job.Dimensions.Add(new EvaluationsDimension(
    id: "answers_question",
    description: "The response directly answers the user's question.")
{ Weight = 3 });
```

To generate the evaluator, we need to start the job:

```C# Snippet:Sample_CreateJob_EvaluatorGenerationJob_Async
OperationResult result = await projectClient.EvaluatorGenerationJobs.CreateAsync(waitUntilCompleted: true, job: job);
EvaluatorGenerationJob runningJob = EvaluatorGenerationJob.FromClientResult(await result.UpdateStatusAsync());
Console.WriteLine($"Created job ID: {runningJob.Id}");
```

After the generation job is complete, the `EvaluatorVersion` object will be returned
in `runningJob.Result` property.

```C# Snippet:Sample_GetJob_EvaluatorGenerationJob_Async
if (runningJob.Status == ProjectsJobStatus.Failed)
{
    throw new InvalidOperationException($"The job {runningJob.Id} has failed.");
}
Console.WriteLine($"The job ID: {runningJob.Id} completed, created evaluator {runningJob.Result.Name}, v. {runningJob.Result.Version}");
```

#### Data generation jobs

Microsoft Foundry provides the capability to generate data sets using AI models. It can be done using `DataGenerationJobs` client.
In the sample below, we will generate 16 questions and answer pairs based on the provided prompt and will save them into the data set named "dataset-generation-eval-sample".

```C# Snippet:Sample_UploadFile_DataGenerationJob
EvaluationDataGenerationJobOutputConfiguration outputOptions = new()
{
    Name = "dataset-generation-eval-sample",
    Description = "QnA pairs generated from the Contoso refund policy prompt.",
};
outputOptions.Tags["sample"] = "dataset-generation-with-evaluation";
EvaluationDataGenerationJobInputs job = new(
    name: "sampleGeneration",
    sources: [new PromptDataGenerationJobSource(prompt: "Contoso offers a full refund within 30 days of purchase for any product " +
            "returned in its original condition. After 30 days, store credit may be " +
            "issued at the discretion of customer support. Digital goods are " +
            "non-refundable once downloaded."){
        Description = "Contoso refund policy"
    }],
    generationConfiguration: new SimpleQnADataGenerationJobConfiguration(maxSamples: 16)
    {
        ModelOptions = new(modelDeploymentName)
    }
)
{
    OutputConfiguration = outputOptions
};
```

Start the data generation job.

```C# Snippet:Sample_CreateJob_DataGenerationJob_Async
DataGenerationJob runningJob = await projectClient.DataGenerationJobs.CreateAsync(job);
Console.WriteLine($"Created job ID: {runningJob.Id}");
```

Wait for the job to arrive at a final state and print out data set ID and version.

```C# Snippet:Sample_GetJob_DataGenerationJob_Async
while (runningJob.Status != ProjectsJobStatus.Failed && runningJob.Status != ProjectsJobStatus.Succeeded)
{
    await Task.Delay(500);
    Console.WriteLine($"Waiting for job ID: {runningJob.Id}...");
    runningJob = await projectClient.DataGenerationJobs.GetAsync(jobId: runningJob.Id);
}
if (runningJob.Status == ProjectsJobStatus.Failed)
{
    throw new InvalidOperationException($"The job {runningJob.Id} has failed.");
}
Console.WriteLine($"The job ID: {runningJob.Id} completed");
if (runningJob.Result.Outputs[0] is DatasetDataGenerationJobOutput dataOutput)
{
    Console.WriteLine($"Created the dataset {dataOutput.Name}, v. {dataOutput.Version}");
}
```

### Red teams
**Note:** Red teams is an experimental feature, to use it, please disable the `AAIP001` warning.
```C#
#pragma warning disable AAIP001
```
Red teams allow to check how models behave in response to attack attempts.
To test the model using Base64-encoded strings, with the prompts asking it to generate violent content, we can use the next code.

```C# Snippet:Sample_CreateRedTeam_RedTeam
AzureOpenAIModelConfiguration config = new(modelDeploymentName: modelDeploymentName);
RedTeam redTeam = new(target: config)
{
    AttackStrategies = { AttackStrategy.Base64 },
    RiskCategories = { RiskCategory.Violence },
    DisplayName = "redteamtest1"
};
```

Start the Red Teaming task.

```C# Snippet:Sample_RunScan_RedTeam_Async
RequestOptions options = new();
options.AddHeader("model-endpoint", modelEndpoint);
options.AddHeader("model-api-key", modelApiKey);
redTeam = await projectClient.RedTeams.CreateAsync(redTeam: redTeam, options: options);
Console.WriteLine($"Red Team scan created with scan name: {redTeam.Name}");
```

Get Red Teaming task and output its status.

```C# Snippet:Sample_GetScanDetails_RedTeam_Async
redTeam = await projectClient.RedTeams.GetAsync(name: redTeam.Name);
Console.WriteLine($"Red Team scan status: {redTeam.Status}");
```

To get the results of the red teaming experiment, open Microsoft Foundry used for the experiments, on the left panel select **Evaluation** and choose **AI red teaming** tab.

## Schedules

The `ProjectsSchedule` class may be used to schedule an evaluation run. To schedule the evaluation run, create a JSON object that points
to the existing evaluation and dataset.

```C# Snippet:Sample_CreateRunObject_ScheduledEvaluations
private static BinaryData CreateRunObject(string evaluationId, string evaluationName, string fileDatasetId)
{
    return BinaryData.FromObjectAsJson(new
    {
        eval_id = evaluationId,
        name = evaluationName,
        metadata = new
        {
            team = "eval-exp",
            scenario = "dataset-id-v1"
        },
        data_source = new
        {
            type = "jsonl",
            source = new
            {
                id = fileDatasetId,
                type = "file_id",
            }
        }
    });
}
```

 Create the `RecurrenceTrigger`, which will start the task at 9 AM every day. Provide the evaluation ID and configuration to the `EvaluationScheduleTask` object and use it to create the `ProjectsSchedule`. `RecurrenceTrigger` has a `TimeZone` property, defining which time zone will be used. By default, it is UTC.
 Finally, create the schedule in the Azure and wait while the provisioning will get to the final state.

 ```C# Snippet:Sample_ScheduleEvaluation_ScheduledEvaluations_Async
RecurrenceTrigger trigger = new(interval: 1, new DailyRecurrenceSchedule(hours: [9]));
EvaluationScheduleTask scheduleTask = new(evalId: evaluationId, evalRun: CreateRunObject(evaluationId, evaluationName, fileDataset.Id));
ProjectsSchedule schedule = new(enabled: true, trigger: trigger, task: scheduleTask)
{
    DisplayName = "Dataset Evaluation Eval Run Schedule"
};
ProjectsSchedule scheduleResponse = await projectClient.Schedules.CreateOrUpdateAsync(id: "dataset-eval-run-schedule-9am", resource: schedule);
while (scheduleResponse.ProvisioningStatus != ScheduleProvisioningStatus.Failed && scheduleResponse.ProvisioningStatus != ScheduleProvisioningStatus.Succeeded)
{
    await Task.Delay(TimeSpan.FromSeconds(1));
    scheduleResponse = await projectClient.Schedules.GetAsync(scheduleResponse.Id);
}
if (scheduleResponse.ProvisioningStatus == ScheduleProvisioningStatus.Failed)
{
    throw new InvalidOperationException($"Failed to create a schedule.");
}
Console.WriteLine($"Schedule created for dataset evaluation: {scheduleResponse.Id}");
```

Schedules may also be used for red teaming purposes. In this case we need to use appropriate evaluators with the
evaluation taxonomy.

First we need to create `AzureAIAgentTarget` or `AzureAIModelTarget` to test Agent or model respectively.

```C# Snippet:Sample_GetAITarget_ScheduledEvaluations
private static AzureAIAgentTarget GetAgentTarget(ProjectsAgentVersion agentVersion)
{
    AzureAIAgentTarget target = new(name: agentVersion.Name)
    {
        Version = agentVersion.Version,
    };
    if (agentVersion.Definition is DeclarativeAgentDefinition agentDefinition)
    {
        foreach (ResponseTool agentTool in agentDefinition.Tools)
        {
            ToolDescription tool = new();
            if (agentTool is OpenApiTool openAPITool)
            {
                tool.Name = openAPITool.FunctionDefinition.Name;
                tool.Description = string.IsNullOrEmpty(openAPITool.FunctionDefinition.Description) ? "No description provided" : openAPITool.FunctionDefinition.Description;
            }
            else
            {
                tool.Name = $"Tool of type {agentTool.GetType()}";
                tool.Description = "No description provided";
            }
            target.ToolDescriptions.Add(tool);
        }
    }
    if (target.ToolDescriptions.Count == 0)
    {
        target.ToolDescriptions.Add(new()
        {
            Name = "No Tools",
            Description = "This agent does not use any tools."
        });
    }
    return target;
}
```

Then we need to create a taxonomy, which will provide prompts from different categories to test Agent or model
over evaluators set up in the evaluation.

```C# Snippet:Sample_AgentTaxonomy_ScheduledEvaluations_Async
AzureAIAgentTarget agentTarget = GetAgentTarget(agentVersion);
AgentTaxonomyInput agentTaxonomyInput = new()
{
    Target = agentTarget,
    RiskCategories = { RiskCategory.ProhibitedActions }
};
EvaluationTaxonomy evalTaxonomyInput = new()
{
    TaxonomyInput = agentTaxonomyInput,
    Description = "Taxonomy for red teaming evaluation"
};
EvaluationTaxonomy taxonomy = await projectClient.EvaluationTaxonomies.CreateAsync(agentVersion.Name, body: evalTaxonomyInput);
DirectoryInfo dataPath = Directory.CreateDirectory("data_folder");
string taxonomyPath = Path.Combine(dataPath.FullName, $"taxonomy_{agentVersion.Name}.json");
BinaryData taxonomyJson = ((IJsonModel<EvaluationTaxonomy>)taxonomy).Write(ModelReaderWriterOptions.Json);
File.WriteAllBytes(taxonomyPath, taxonomyJson.ToArray());
Console.WriteLine($"RedTeaming Taxonomy created for agent: {agentVersion.Name}. Taxonomy written to {taxonomyPath}");
```

 For Red teaming JSON object should contain data source pointing to the red team taxonomy.

 ```C# Snippet:Sample_CreateRedTeamRunObject_ScheduledEvaluations
private static BinaryData CreateRedTeamRunObject(string evaluationId, string evaluationName, EvaluationTaxonomy taxonomy)
{
    return BinaryData.FromObjectAsJson(new
    {
        eval_id = evaluationId,
        name = evaluationName,
        metadata = new
        {
            team = "eval-exp",
            scenario = "dataset-id-v1"
        },
        data_source = new
        {
            type = "azure_ai_red_team",
            item_generation_params = new
            {
                type = "red_team_taxonomy",
                attack_strategies = new[] { "Flip", "Base64" },
                num_turns = 5,
                source = new
                {
                    type = "file_id",
                    id = taxonomy.Id,
                    attack_strategies = new[] { "Flip", "Base64" },
                }
            }
        }
    });
}
```

## Toolboxes

Toolboxes allow us to store tools in Azure so that they can be retrieved and used by the Agents. To use this feature please disable
the `AAIP001` warning.

```C#
#pragma warning disable AAIP001
```

In the example below we create two versions of MCP tool and save it to Azure.
```C# Snippet:Sample_CreateToolbox_ToolboxesCRUD_Async
McpToolboxTool tool = new(serverLabel: "api-specs")
{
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
name, it contains the default version of the Toolbox.

```C# Snippet:Sample_GetToolbox_ToolboxesCRUD_Async
ToolboxRecord record = await toolboxClient.GetAsync(name: toolBox1.Name);
Console.WriteLine($"The default version for a toolbox {record.Name} is {record.DefaultVersion}");
```

The name of Toolbox and its version allow to get the `ToolboxVersion`, containing the tools, which can be used by Agent.

```C# Snippet:Sample_GetToolboxVersion_ToolboxesCRUD_Async
ToolboxVersion toolBox = await toolboxClient.GetVersionAsync(record.Name, record.DefaultVersion);
Console.WriteLine($"Retrieved toolbox: {toolBox.Name} ({toolBox.Id})");
```

## Routines

Routines client provides the mechanism to call the Hosted Agent asynchronously.
The call can be scheduled in three different ways by using different trigger types.
  - At a specific date and time using `TimerRoutineTrigger`.
  - In response to an external event using `CustomRoutineTrigger`.
  - Repeatedly according to a schedule using `ScheduleRoutineTrigger`.

To create Routine, we need to define the hosted agent to be called and an action, which will be called on the
Agent.

```C# Snippet:Sample_CreateRoutine_RoutinesScheduleTrigger_Async
RoutineAction action = new AgentResponsesApiRoutineAction
{
    AgentName = agentVersion.Name,
    Input = BinaryData.FromObjectAsJson("Hello, Tell me a joke."),
};
ProjectsRoutineOptions routineOptions = new(action: action, description: "Routine used by the schedule-trigger sample.", enabled: true);
routineOptions.Triggers.Add("every_five_minutes", new ScheduleRoutineTrigger(
        cronExpression: "*/5 * * * *",
        timeZone: "UTC"
));
ProjectsRoutine created = await routinesClient.CreateOrUpdateAsync(
    name: routineName,
    options: routineOptions
);
Console.WriteLine($"Created routine: {created.Name} enabled={created.IsEnabled}.");
Console.WriteLine($"cron expression: {((ScheduleRoutineTrigger)routineOptions.Triggers["every_five_minutes"]).CronExpression}; time zone: {((ScheduleRoutineTrigger)routineOptions.Triggers["every_five_minutes"]).TimeZone}");
```

In this case we create schedule, when we call Agent every five minutes, we use responses API for invocation
and the phrase "Hello, Tell me a joke." as an input.

Similarly, we can create the routine, which will start the run in a response to the external event.

```C# Snippet:Sample_CreateRoutine_RoutinesCRUD_Async
RoutineAction action = new AgentResponsesApiRoutineAction
{
    AgentName = agentVersion.Name
};
ProjectsRoutineOptions routineOptions = new(action: action, description: "Routine created by the azure-ai-projects sample.", enabled: true);
routineOptions.Triggers.Add("manual", new CustomRoutineTrigger(
        provider: "sample-provider",
        parameters: new Dictionary<string, BinaryData>
        {
            ["source"] = BinaryData.FromString("\"sample_routines_crud\"")
        })
{
    EventName = "sample-event"
});
ProjectsRoutine created = await routinesClient.CreateOrUpdateAsync(
    name: routineName,
    options: routineOptions
);
Console.WriteLine($"Created routine: {created.Name} enabled={created.IsEnabled}");
```

To create a single run at given time we need to define routine as follows:

```C# Snippet:Sample_CreateRoutine_RoutinesTimerTrigger_Async
RoutineAction action = new AgentResponsesApiRoutineAction
{
    AgentName = agentVersion.Name,
    Input = BinaryData.FromObjectAsJson("Hello, Tell me a joke."),
};
ProjectsRoutineOptions routineOptions = new(action: action, description: "Routine used by the timer-trigger sample.", enabled: true);
routineOptions.Triggers.Add("once", new TimerRoutineTrigger()
{
    At = DateTimeOffset.UtcNow + TimeSpan.FromSeconds(20),
});
ProjectsRoutine created = await routinesClient.CreateOrUpdateAsync(
    name: routineName,
    options: routineOptions
);
Console.WriteLine($"Created routine: {created.Name} enabled={created.IsEnabled}.");
Console.WriteLine($"Fire at: {((TimerRoutineTrigger)routineOptions.Triggers["once"]).At.Value.ToString("o")}");
```

The routine can be triggered based on GitHub event.

```C# Snippet:Sample_CreateRoutine_RoutinesGithub_Sync
RoutineAction action = new AgentResponsesApiRoutineAction
{
    AgentName = agentVersion.Name,
};
ProjectsRoutineOptions routineOptions = new(action: action, description: "Routine used by GitHub trigger sample.", enabled: true);
routineOptions.Triggers.Add("on-issue",
    new GitHubIssueRoutineTrigger(
        connectionId: connectionName,
        owner: owner,
        repository: repository,
        issueEvent: GitHubIssueEvent.Opened
    )
);
ProjectsRoutine created = routinesClient.CreateOrUpdate(
    name: routineName,
    options: routineOptions
);
Console.WriteLine($"Created routine: {created.Name} enabled={created.IsEnabled}.");
```

Routines runs can be manually dispatched by calling `DispatchAsyncRoutineAsync` or `DispatchAsyncRoutine` methods.

```C# Snippet:Sample_DispatchTask_RoutinesManualDispatch_Async
DispatchRoutineResult dispatch = await routinesClient.DispatchAsync(name: created.Name, payload: new AgentResponsesApiDispatchPayload(BinaryData.FromObjectAsJson("Hello, Tell me a joke.")));
Console.WriteLine($"Dispatched the routine. Dispatch ID {dispatch.DispatchId}, task ID: {dispatch.TaskId}.");
```

## Tracing

**Note:** Tracing functionality is in preliminary preview and is subject to change. Spans, attributes, and events may be modified in future versions.

> **Environment variable values:** All tracing-related environment variables accept `true` (case-insensitive) or `1` as equivalent enabling values.

### Enabling GenAI Tracing

Tracing requires enabling GenAI-specific OpenTelemetry support. One way to do this is to set the `AZURE_EXPERIMENTAL_ENABLE_GENAI_TRACING` environment variable value to `true`. You can also enable the feature with the following code:
```C# Snippet:Sample_EnableGenAITracing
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
```C# Snippet:Sample_SetupTracingToAzureMonitor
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

```C# Snippet:Sample_SetupTracingToConsole
var tracerProvider = Sdk.CreateTracerProviderBuilder()
                .AddSource("Azure.AI.Projects.*") // Add the required sources name
                .SetResourceBuilder(OpenTelemetry.Resources.ResourceBuilder.CreateDefault().AddService("AgentTracingSample"))
                .AddConsoleExporter() // Export traces to the console
                .Build();
```

### Voice Agent REST and realtime tracing

Voice Agents use the GenAI tracing and content-recording settings described above. Register an
`ActivityListener` or an OpenTelemetry provider for `Azure.AI.Projects.*` before creating clients.

- Agent creation adds Voice Agent details to the existing GenAI traces. Other REST operations,
  including telephony and conversation history, keep their normal SDK diagnostic scopes.
- Realtime uses `Azure.AI.Projects.ProjectsRealtimeClient`. Connection and session spans are
  named `voice_agents.realtime.connect` and `voice_agents.realtime.session`; each response
  has an `invoke_agent` span within its session.
- Spans record IDs, model, status, token usage, audio formats and byte counts, and time to first
  output when available. Session spans total input/output audio bytes; response spans count
  their own output audio. Realtime spans identify the agent type as `voice`.
- Lifecycle, tool, cancellation, and error notifications are events on these spans. The SDK
  does not trace application-side tool execution.

Keep reading session updates to observe events, and dispose sessions to finish their spans.
Set `AIProjectClientOptions.EnableDistributedTracing = false` to disable tracing.
For connection logs without message payloads, use an `AzureEventSourceListener` for
`Azure-AI-Projects-Realtime`. The client's logging options control these logs.

Realtime instrumentation does not record raw audio, credentials, authentication headers, query
strings, exception messages, or close reasons. Content recording is opt-in and may export
instructions, transcripts, and tool arguments/results; keep it disabled for sensitive content.
Voice Agent creation traces do not record request/response bodies. Other REST diagnostics
follow their existing settings.

See the [REST tracing sample](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/samples/Sample_VoiceAgent_Telemetry_Rest.md) and
[Realtime tracing sample](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/samples/Sample_VoiceAgent_Telemetry_Realtime.md) for console-export examples.

### Enabling content recording

Content recording controls whether message contents and tool call related details, such as parameters and return values, are captured with the traces. This data may include sensitive user information.

To enable content recording, set the `OTEL_INSTRUMENTATION_GENAI_CAPTURE_MESSAGE_CONTENT` environment variable to `true`. Alternatively, you can control content recording with the following code:
```C#
AppContext.SetSwitch("Azure.Experimental.TraceGenAIMessageContent", true);
```

If neither the environment variable nor the `AppContext` switch is set, content recording defaults to `false`.

> **Precedence:** If both the `AppContext` switch and the environment variable are set, the `AppContext` switch takes priority. No exception is thrown on conflict.


## Performing Classic Agent operations

The `Azure.AI.Agents.Persistent` package provides the legacy way to create and use Agents (Classic Agents).
Please consider upgrading the codebase to use Agents as described  in "[Performing Agent operations](#performing-agent-operations)" section. 

The `GetPersistentAgentsClient` method on the `AIProjectClient` gives you access to an authenticated `PersistentAgentsClient` from the `Azure.AI.Agents.Persistent` package. Below we show how to create an Agent and delete it. To see what you can do with the agent you created, see the [many samples](https://aka.ms/azsdk/Azure.AI.Agents.Persistent/net/samples) associated with the `Azure.AI.Agents.Persistent` package.

The code below assumes `ModelDeploymentName` (a string) is defined. It's the deployment name of an AI model in your Foundry Project, as shown in the "Models + endpoints" tab, under the "Name" column.
```C# Snippet:AI_Projects_ExtensionsAgentsBasicsSync
var endpoint = System.Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT");
var modelDeploymentName = System.Environment.GetEnvironmentVariable("FOUNDRY_MODEL_NAME");
AIProjectClient projectClient = new(new Uri(endpoint), new DefaultAzureCredential());
PersistentAgentsClient agentsClient = projectClient.GetPersistentAgentsClient();

// Step 1: Create an agent
PersistentAgent agent = agentsClient.Administration.CreateAgent(
    model: modelDeploymentName,
    name: "Math Tutor",
    instructions: "You are a personal math tutor. Write and run code to answer math questions."
);

// Step 2: Create a thread
PersistentAgentThread thread = agentsClient.Threads.CreateThread();

// Step 3: Add a message to a thread
PersistentThreadMessage message = agentsClient.Messages.CreateMessage(
    thread.Id,
    MessageRole.User,
    "I need to solve the equation `3x + 11 = 14`. Can you help me?");

// Intermission: message is now correlated with thread
// Intermission: listing messages will retrieve the message just added

List<PersistentThreadMessage> messagesList = [.. agentsClient.Messages.GetMessages(thread.Id)];
Assert.That(message.Id, Is.EqualTo(messagesList[0].Id));

// Step 4: Run the agent
ThreadRun run = agentsClient.Runs.CreateRun(
    thread.Id,
    agent.Id,
    additionalInstructions: "Please address the user as Jane Doe. The user has a premium account.");
do
{
    Thread.Sleep(TimeSpan.FromMilliseconds(500));
    run = agentsClient.Runs.GetRun(thread.Id, run.Id);
}
while (run.Status == RunStatus.Queued
    || run.Status == RunStatus.InProgress);
Assert.That(
    RunStatus.Completed,
    Is.EqualTo(run.Status),
    run.LastError?.Message);

Pageable<PersistentThreadMessage> messages
    = agentsClient.Messages.GetMessages(
        threadId: thread.Id, order: ListSortOrder.Ascending);

foreach (PersistentThreadMessage threadMessage in messages)
{
    Console.Write($"{threadMessage.CreatedAt:yyyy-MM-dd HH:mm:ss} - {threadMessage.Role,10}: ");
    foreach (MessageContent contentItem in threadMessage.ContentItems)
    {
        if (contentItem is MessageTextContent textItem)
        {
            Console.Write(textItem.Text);
        }
        else if (contentItem is MessageImageFileContent imageFileItem)
        {
            Console.Write($"<image from ID: {imageFileItem.FileId}");
        }
        Console.WriteLine();
    }
}

agentsClient.Threads.DeleteThread(threadId: thread.Id);
agentsClient.Administration.DeleteAgent(agentId: agent.Id);
```

## Troubleshooting

Any operation that fails will throw a [RequestFailedException][RequestFailedException]. The exception's `code` will hold the HTTP response status code. The exception's `message` contains a detailed message that may be helpful in diagnosing the issue:

```C# Snippet:AI_Projects_Readme_Troubleshooting
try
{
    projectClient.Datasets.GetDataset("non-existent-dataset-name", "non-existent-dataset-version");
}
catch (ClientResultException ex) when (ex.Status == 404)
{
    Console.WriteLine($"Exception status code: {ex.Status}");
    Console.WriteLine($"Exception message: {ex.Message}");
}
```

To further diagnose and troubleshoot issues, you can enable logging following the [Azure SDK logging documentation](https://learn.microsoft.com/dotnet/azure/sdk/logging). This allows you to capture additional insights into request and response details, which can be particularly helpful when diagnosing complex issues.

### Reporting issues

To report an issue with the client library, or request additional features, please open a [GitHub issue here](https://github.com/Azure/azure-sdk-for-net/issues). Mention the package name "Azure.AI.Projects" in the title or content.

## Next steps

Beyond the introductory scenarios discussed, the AI Projects client library offers support for additional scenarios to help take advantage of the full feature set of the AI services.  In order to help explore some of these scenarios, the AI Projects client library offers a set of samples to serve as an illustration for common scenarios.  Please see the [Samples][samples] for details.

## Contributing

See the [Azure SDK CONTRIBUTING.md][aiprojects_contrib] for details on building, testing, and contributing to this library.

The live-test pipeline downloads its shared runtime and provisioning files
before running. See the [live-test CI setup](./tests/Samples/ci/README.md)
for repository access and local validation. .NET-specific selectors, runners,
and supplemental validation tests remain in this SDK.

This project welcomes contributions and suggestions. Most contributions require you to agree to a Contributor License Agreement (CLA) declaring that you have the right to, and actually do, grant us the rights to use your contribution. For details, visit [cla.microsoft.com][cla].

When you submit a pull request, a CLA-bot will automatically determine whether you need to provide a CLA and decorate the PR appropriately (e.g., label, comment). Simply follow the instructions provided by the bot. You will only need to do this once across all repos using our CLA.

This project has adopted the [Microsoft Open Source Code of Conduct][code_of_conduct]. For more information see the [Code of Conduct FAQ][code_of_conduct_faq] or contact [opencode@microsoft.com][email_opencode] with any additional questions or comments.

<!-- LINKS -->
[RequestFailedException]: https://learn.microsoft.com/dotnet/api/azure.requestfailedexception?view=azure-dotnet
[samples]: https://aka.ms/azsdk/Azure.AI.Projects/net/samples
[api_ref_docs]: https://aka.ms/azsdk/azure-ai-projects-v2/api-reference-v1
[nuget]: https://www.nuget.org/packages/Azure.AI.Projects
[source_code]: https://aka.ms/azsdk/Azure.AI.Projects/net/code
[product_doc]: https://aka.ms/azsdk/azure-ai-projects-v2/product-doc
[azure_identity]: https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet
[azure_identity_dac]: https://learn.microsoft.com/dotnet/api/azure.identity.defaultazurecredential?view=azure-dotnet
[aiprojects_contrib]: https://github.com/Azure/azure-sdk-for-net/blob/main/CONTRIBUTING.md
[cla]: https://cla.microsoft.com
[code_of_conduct]: https://opensource.microsoft.com/codeofconduct/
[code_of_conduct_faq]: https://opensource.microsoft.com/codeofconduct/faq/
[email_opencode]: mailto:opencode@microsoft.com
