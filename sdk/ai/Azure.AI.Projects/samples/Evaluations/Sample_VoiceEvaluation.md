# Evaluate voice conversations

These two examples use the existing `EvaluationClient` protocol APIs. They require
service support for the built-in audio evaluators and an eligible audio-input judge
deployment.

Only `FOUNDRY_PROJECT_ENDPOINT` and `FOUNDRY_MODEL_NAME` (the audio judge deployment)
are required environment variables for either sample. The project still needs
dataset upload permissions and storage for the recorded sample. Simulation requires
a chat deployment named `gpt-4.1` (or the optional simulator override) and access to
the managed `gpt-realtime` voice model. The simulator and judge serve different
purposes; an audio judge is not necessarily a chat-capable simulator.

The [runnable sample](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/tests/Samples/Evaluation/Sample_VoiceEvaluation.cs) contains
both workflows and their shared helpers. Authenticate with `DefaultAzureCredential`
as in the other project samples. Result parsing and pagination reuse
[EvaluationSampleBase](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/tests/Samples/Evaluation/EvaluationSampleBase.cs).

## Grade existing recordings

Set the endpoint and judge variables above. By default, the sample uploads the
[bundled synthetic conversation](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/tests/TestData/VoiceEvaluation/Fixture.md)
as a folder dataset, then creates and uploads a separate JSONL dataset referencing
that recording. Both datasets and the working folder are removed after evaluation,
including on failure. No target agent is invoked.

Optionally set `FOUNDRY_DATASET_ID` to reuse an existing registered JSONL dataset
without uploading or deleting any input resources.
Each JSONL row contains a recording reference; the transcript is optional:

```json
{
  "messages": [
    {"role": "user", "content": "When does the Springfield store close?"},
    {"role": "assistant", "content": "Which Springfield location do you mean?"}
  ],
  "conversation_artifacts": {
    "audio": {
      "asset_id": "azureai://accounts/<account>/projects/<project>/datasets/<dataset>/versions/1",
      "asset_file_path": "recordings/conversation.wav"
    }
  }
}
```

Use one compact object per line in the actual JSONL file. The recording must
be registered in the same project. Its reference uses `/datasets/` and a relative
member path, not a local file or SAS URL. `FOUNDRY_DATASET_ID` identifies the JSONL
dataset, not the WAV asset. The default setup normalizes the uploaded recording ID
from `/data/` to `/datasets/`; see [datasets](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/samples/Sample1_Datasets.md) for dataset operations.

The recorded workflow uses task completion, groundedness, customer satisfaction,
and coherence audio evaluators:

```C# Snippet:Sample_VoiceEvaluation_Recorded
string endpoint = GetRequiredVariable("FOUNDRY_PROJECT_ENDPOINT");
string judge = GetRequiredVariable("FOUNDRY_MODEL_NAME");
string datasetId = GetOptionalVariable("FOUNDRY_DATASET_ID");
AIProjectClient project = new(new Uri(endpoint), new DefaultAzureCredential());
EvaluationClient client = project.ProjectOpenAIClient.GetEvaluationClient();

BinaryData definition = CreateDefinition(judge,
    ["task_completion", "groundedness", "customer_satisfaction", "coherence"]);
await WithRecordedDatasetAsync(project.Datasets,
    id => RunEvaluationAsync(client, definition, CreateRecordedRun(id)), datasetId);
```

Its run uses conversation scope and the existing JSONL source:

```C# Snippet:Sample_VoiceEvaluation_RecordedRun
internal static BinaryData CreateRecordedRun(string datasetId)
{
    return BinaryData.FromObjectAsJson(new
    {
        name = "Recorded audio conversation evaluation run",
        evaluation_level = "conversation",
        data_source = new
        {
            type = "jsonl",
            source = new { type = "file_id", id = datasetId }
        }
    });
}
```

The upload helper keeps both inputs until grading and result retrieval finish:

The .NET folder helper uploads bare filenames. This sample registers the containing
blob folder as the audio asset root and uses `conversation.wav` as its member path.

```C# Snippet:Sample_VoiceEvaluation_Upload
internal static async Task WithRecordedDatasetAsync(
    AIProjectDatasetsOperations datasets, Func<string, Task> evaluate, string datasetId = null)
{
    if (!string.IsNullOrWhiteSpace(datasetId))
    {
        await evaluate(datasetId);
        return;
    }

    string name = $"voice-evaluation-{Guid.NewGuid():N}";
    string audioName = $"{name}-audio";
    string directory = Path.Combine(Environment.CurrentDirectory, name);
    Directory.CreateDirectory(directory);
    bool audioCreated = false;
    bool datasetCreated = false;
    try
    {
        string recordings = Path.Combine(directory, "recordings");
        Directory.CreateDirectory(recordings);
        File.Copy(Path.Combine(AppContext.BaseDirectory, "TestData", "VoiceEvaluation", "conversation.wav"),
            Path.Combine(recordings, "conversation.wav"));
        FolderDataset audio = await datasets.UploadFolderAsync(audioName, "1", recordings);
        audioCreated = true;
        // UploadFolder flattens filenames and returns the last blob's URI. Register
        // the containing folder so asset_file_path is relative to that folder.
        using BinaryContent folder = BinaryContent.Create(new FolderDataset(new Uri(audio.DataUri, ".")));
        await datasets.CreateOrUpdateAsync(audioName, "1", folder);
        string jsonl = Path.Combine(directory, "conversations.jsonl");
        File.WriteAllText(jsonl, JsonSerializer.Serialize(new
        {
            messages = new[]
            {
                new { role = "user", content = "When do you close?" },
                new { role = "assistant", content = "We close at nine PM." }
            },
            conversation_artifacts = new
            {
                audio = new { asset_id = audio.Id.Replace("/data/", "/datasets/"), asset_file_path = "conversation.wav" }
            }
        }) + Environment.NewLine);
        FileDataset dataset = await datasets.UploadFileAsync(name, "1", jsonl);
        datasetCreated = true;
        await evaluate(dataset.Id);
    }
    finally
    {
        try
        {
            if (datasetCreated)
            {
                await datasets.DeleteAsync(name, "1");
            }
        }
        finally
        {
            try
            {
                if (audioCreated)
                {
                    await datasets.DeleteAsync(audioName, "1");
                }
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }
}
```

## Simulate and grade a voice-agent call

Set the endpoint and judge variables above. By default, the sample creates a unique
store-hours voice agent backed by managed `gpt-realtime`, enables audio output and
conversation storage, and deletes only the created version after evaluation.

Optional overrides:

| Variable | Default |
| --- | --- |
| `FOUNDRY_AGENT_NAME` | Create a new voice agent |
| `FOUNDRY_AGENT_VERSION` | Latest version of the specified existing agent |
| `FOUNDRY_SIMULATOR_MODEL_NAME` | `gpt-4.1` chat deployment |
| `FOUNDRY_SIMULATOR_VOICE` | `en-US-AvaNeural` |
| `FOUNDRY_VOICE_MODEL_NAME` | `gpt-realtime` for a new agent |
| `FOUNDRY_VOICE_MODEL_TYPE` | `managed`; use `self_deployed` for your own voice deployment |

Existing agents are never changed or deleted. Configure an existing agent for
the store-hours scenario below, or replace the seed for a different task.

The **target agent** handles the call, the **simulator model** generates user turns,
the **voice** renders simulated-user speech, and the **audio judge** scores the result.

```C# Snippet:Sample_VoiceEvaluation_Simulation
string endpoint = GetRequiredVariable("FOUNDRY_PROJECT_ENDPOINT");
string judge = GetRequiredVariable("FOUNDRY_MODEL_NAME");
string agentName = GetOptionalVariable("FOUNDRY_AGENT_NAME");
string agentVersion = GetOptionalVariable("FOUNDRY_AGENT_VERSION");
string simulatorModel = GetOptionalVariable("FOUNDRY_SIMULATOR_MODEL_NAME", "gpt-4.1");
string simulatorVoice = GetOptionalVariable("FOUNDRY_SIMULATOR_VOICE", "en-US-AvaNeural");
string voiceModel = GetOptionalVariable("FOUNDRY_VOICE_MODEL_NAME", "gpt-realtime");
string voiceModelType = GetOptionalVariable("FOUNDRY_VOICE_MODEL_TYPE", "managed");
AIProjectClient project = new(new Uri(endpoint), new DefaultAzureCredential());
EvaluationClient client = project.ProjectOpenAIClient.GetEvaluationClient();

BinaryData definition = CreateDefinition(judge, ["task_completion"]);
await WithVoiceAgentAsync(project.AgentAdministrationClient,
    (name, version) => RunEvaluationAsync(client, definition,
        CreateSimulationRun(name, version, simulatorModel, simulatorVoice)),
    agentName, agentVersion, voiceModel, voiceModelType);
```

The agent helper either reuses the supplied version, discovers the latest version,
or creates a configured voice agent:

```C# Snippet:Sample_VoiceEvaluation_Agent
internal static async Task WithVoiceAgentAsync(
    AgentAdministrationClient agents, Func<string, string, Task> evaluate,
    string agentName = null, string agentVersion = null,
    string voiceModel = "gpt-realtime", string voiceModelType = "managed")
{
    if (!string.IsNullOrWhiteSpace(agentName))
    {
        if (string.IsNullOrWhiteSpace(agentVersion))
        {
            ProjectsAgentRecord existing = await agents.GetAgentAsync(agentName);
            agentVersion = existing.GetLatestVersion().Version;
        }
        await evaluate(agentName, agentVersion);
        return;
    }

    agentName = $"voice-evaluation-{Guid.NewGuid():N}";
    VoiceAgentDefinition definition = new()
    {
        ModelType = new VoiceModelType(voiceModelType),
        Model = voiceModel,
        Instructions = "You are a store assistant. The Springfield, Illinois store closes at nine PM every day. Ask for the location if needed. Answer briefly.",
        Audio = new VoiceAgentAudioConfiguration
        {
            Output = new VoiceAgentAudioOutputConfiguration
            {
                Voice = "en-US-AvaNeural",
                VoiceType = VoiceType.AzureStandard
            }
        },
        Store = true
    };
    definition.OutputModalities.Add(VoiceOutputModality.Audio);
    ProjectsAgentVersion created = await agents.CreateAgentVersionAsync(
        agentName, new ProjectsAgentVersionCreationOptions(definition));
    try
    {
        await evaluate(agentName, created.Version);
    }
    finally
    {
        await agents.DeleteAgentVersionAsync(agentName, created.Version);
    }
}
```

The single inline seed needs no dataset upload. This generates billable
model/agent calls and conversation dataset artifacts:

```C# Snippet:Sample_VoiceEvaluation_SimulationRun
internal static BinaryData CreateSimulationRun(
    string agentName, string agentVersion, string simulatorModel, string simulatorVoice)
{
    return BinaryData.FromObjectAsJson(new
    {
        name = "Voice agent simulation evaluation run",
        evaluation_level = "conversation",
        data_source = new
        {
            type = "azure_ai_user_conversation_simulation",
            source = new
            {
                type = "inline_user_conversation_simulation",
                test_cases = new[]
                {
                    new
                    {
                        test_case_id = "store_hours",
                        test_case_description = "Ask when the store closes today. If asked for a location, say Springfield, Illinois. Do not invent a closing time."
                    }
                }
            },
            target = new { type = "azure_ai_agent", name = agentName, version = agentVersion },
            model_configuration = new
            {
                model = simulatorModel,
                voice_model = new { type = "azure-standard", name = simulatorVoice }
            },
            default_simulation_configuration = new
            {
                max_num_turns = 3,
                conversation_repetitions = 1,
                enable_conversation_dataset_generation = true
            }
        }
    });
}
```

## Configure audio graders

The canonical `builtin.*_audio` evaluator identity selects audio scoring.
Do not send a run-level modality flag, grader `data_mapping`, or client-supplied
`audio_path`; the service obtains the recording from `conversation_artifacts.audio`.

```C# Snippet:Sample_VoiceEvaluation_Definition
internal static BinaryData CreateDefinition(string judge, string[] metrics)
{
    return BinaryData.FromObjectAsJson(new
    {
        name = "Voice conversation evaluation",
        data_source_config = new
        {
            type = "custom",
            item_schema = new
            {
                type = "object",
                properties = new
                {
                    messages = new { type = "array" },
                    conversation_artifacts = new { type = "object" }
                },
                required = new[] { "conversation_artifacts" }
            },
            include_sample_schema = false
        },
        testing_criteria = metrics.Select(metric => new
        {
            type = "azure_ai_evaluator",
            name = metric,
            evaluator_name = $"builtin.{metric}_audio",
            evaluator_version = "1",
            initialization_parameters = new { deployment_name = judge }
        }).ToArray()
    });
}
```

## Read results and clean up

The shared runner polls for up to 10 minutes, prints paginated output items
(numeric scores, reasons and pass/fail) and result counts, then deletes the evaluation.
A low score or failed grading threshold is not an execution error.
On timeout it attempts cancellation, and deletion is still attempted if cancellation fails.
The cleanup uses the client's authenticated pipeline for Foundry's `/cancel` route,
which differs from the cancellation route in the current OpenAI .NET client.
Existing agents and input assets are never deleted. Generated conversation datasets
are not removed by evaluation cleanup.

```C# Snippet:Sample_VoiceEvaluation_Run
internal static async Task<IReadOnlyList<string>> RunEvaluationAsync(
    EvaluationClient client, BinaryData definition, BinaryData runData,
    CancellationToken cancellationToken = default,
    Func<CancellationToken, Task> pollingDelay = null)
{
    using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
    timeout.CancelAfter(TimeSpan.FromMinutes(10));
    RequestOptions options = new() { CancellationToken = timeout.Token };
    using BinaryContent definitionContent = BinaryContent.Create(definition);
    ClientResult evaluation = await client.CreateEvaluationAsync(definitionContent, options);
    string evaluationId = ParseClientResult(evaluation, ["id"])["id"];
    string runId = null;
    string status = null;
    try
    {
        using BinaryContent runContent = BinaryContent.Create(runData);
        ClientResult run = await client.CreateEvaluationRunAsync(evaluationId, runContent, options);
        runId = ParseClientResult(run, ["id"])["id"];
        status = ParseClientResult(run, ["status"])["status"];
        Console.WriteLine($"Evaluation: {evaluationId}, run: {runId}");
        while (status is not ("completed" or "failed" or "canceled" or "cancelled"))
        {
            await (pollingDelay?.Invoke(timeout.Token) ?? Task.Delay(TimeSpan.FromSeconds(5), timeout.Token));
            run = await client.GetEvaluationRunAsync(evaluationId, runId, options);
            status = ParseClientResult(run, ["status"])["status"];
        }
        if (status != "completed")
        {
            throw new InvalidOperationException($"Evaluation run {status}: {GetErrorMessageOrEmpty(run)}");
        }
        IReadOnlyList<string> results = await GetResultsListAsync(client, evaluationId, runId, timeout.Token);
        foreach (string item in results)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine(GetResultsCounts(run));
        using JsonDocument document = JsonDocument.Parse(run.GetRawResponse().Content);
        JsonElement counts = document.RootElement.GetProperty("result_counts");
        if (counts.GetProperty("errored").GetInt32() > 0 || counts.GetProperty("total").GetInt32() == 0)
        {
            throw new InvalidOperationException("The evaluation has execution errors or produced no items.");
        }
        return results;
    }
    finally
    {
        try
        {
            if (runId != null && status is not ("completed" or "failed" or "canceled" or "cancelled"))
            {
                // Foundry's cancellation route differs from the OpenAI SDK's route.
                using PipelineMessage cancel = client.Pipeline.CreateMessage();
                cancel.Request.Method = "POST";
                cancel.Request.Uri = new Uri(
                    $"{client.Endpoint.AbsoluteUri.TrimEnd('/')}/evals/{Uri.EscapeDataString(evaluationId)}/runs/{Uri.EscapeDataString(runId)}/cancel");
                await client.Pipeline.SendAsync(cancel);
                if (cancel.Response.IsError)
                {
                    throw new ClientResultException(cancel.Response);
                }
            }
        }
        finally
        {
            await client.DeleteEvaluationAsync(evaluationId, new RequestOptions());
        }
    }
}
```

Required variables fail early; optional variables treat empty values as absent:

```C# Snippet:Sample_VoiceEvaluation_Environment
private static string GetOptionalVariable(string name, string defaultValue = null) =>
    Environment.GetEnvironmentVariable(name) is string value && !string.IsNullOrWhiteSpace(value)
        ? value
        : defaultValue;

private static string GetRequiredVariable(string name) =>
    Environment.GetEnvironmentVariable(name) is string value && !string.IsNullOrWhiteSpace(value)
        ? value
        : throw new InvalidOperationException($"Set {name} before running this sample.");
```

## Recorded integration coverage

The separate `VoiceEvaluationRecordedTests` fixture exercises these same helpers
through instrumented project and OpenAI clients. The samples retain their live-only
convention. Both recorded tests require every expected grader to complete with a
finite numeric score; a low score or `passed: false` is a valid result, not an
execution failure. Polling delays are omitted during playback.

For recording, configure these variables in the test environment file:

| Workflow | Variables |
| --- | --- |
| Existing recording | `FOUNDRY_VOICE_EVALUATION_PROJECT_ENDPOINT`, `FOUNDRY_VOICE_EVALUATION_MODEL_NAME`, `FOUNDRY_DATASET_ID` |
| Voice simulation | `FOUNDRY_VOICE_SIMULATION_PROJECT_ENDPOINT`, `FOUNDRY_VOICE_SIMULATION_MODEL_NAME`, `FOUNDRY_AGENT_NAME`, `FOUNDRY_AGENT_VERSION`, `FOUNDRY_SIMULATOR_MODEL_NAME`, `FOUNDRY_SIMULATOR_VOICE` |

The workflow-specific model variables identify the audio judge deployment. Separate
endpoints allow recording against different projects. Supply an existing synthetic
JSONL/WAV dataset for the first workflow and an existing store-hours voice agent,
simulator deployment, and supported speech voice for the second. The tests create
and clean up evaluations, but do not provision or delete those input resources.
Use the package's usual test credentials, or `USE_CLI_CREDENTIAL=true` with an
authenticated Azure CLI. Set `CLIENTMODEL_DISABLE_BOOTSTRAPPING=true` to prevent
automatic resource provisioning if a required variable is missing.

To prepare a fresh re-recording fixture, create one short synthetic store-hours
conversation WAV and follow the [dataset upload sample](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/samples/Sample1_Datasets.md)
to upload and register it as a recording asset. Create a separate one-row,
transcript-free JSONL file containing
`{"conversation_artifacts":{"audio":{"asset_id":"<registered recording ID>","asset_file_path":"recordings/conversation.wav"}}}`.
Use the recording's registered `azureai://` ID with `/datasets/` in `asset_id`,
and its actual relative WAV member path in `asset_file_path`, not a local path or
SAS URL. Upload and register this JSONL separately using the same sample, then set
`FOUNDRY_DATASET_ID` to the JSONL dataset ID, not the recording asset ID. The
existing audio judge and, for simulation, voice agent remain prerequisites;
any completed, finite low score is a valid result.

Run these tests through the Azure SDK test runner. To restrict its package-wide
invocation, set
`VSTestTestCaseFilter=FullyQualifiedName~Azure.AI.Projects.Tests.VoiceEvaluationRecordedTests`
in the environment file passed to the runner. Append
`&FullyQualifiedName~RecordedConversationAsync` or
`&FullyQualifiedName~VoiceAgentSimulationAsync` to record just one workflow.
Set `BuildSnippets=true` in that file to select the repository's current LTS test
framework (`net10.0`) without forcing analyzer project references to that framework.
Do not set the global `TargetFramework` environment variable. The voice fixture
and helpers do not have snippet-only conditional behavior.
Use a runner timeout of at least 1800 seconds for both
workflows, or 1200 seconds for one. Recordings
sanitize the project identifiers, judge, dataset, agent, simulator model, and SAS
parameters; playback uses the recorded environment values without live resources.
