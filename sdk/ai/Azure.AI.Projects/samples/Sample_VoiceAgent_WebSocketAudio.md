# Stream audio with a Foundry Voice Agent over WebSocket

Send a recorded question over WebSocket and receive an audio response. The sample prints the
response transcript and the raw audio bytes sent and received.

## Prerequisites

- Follow the [Realtime prerequisites and authentication guidance](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/samples/Sample_VoiceAgent.md#prerequisites).
- Set `VOICE_SAMPLE_AUDIO_PATH` to a mono, 16-bit PCM WAV recording at 24 kHz.

The [complete sample](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/tests/Samples/VoiceAgent/Sample_VoiceAgent_WebSocketAudio.cs)
includes the WAV reader. It removes the WAV header before sending audio.

1. Create a voice agent that uses mono PCM16 audio at 24 kHz.

```C# Snippet:Sample_VoiceAgent_WebSocketAudio_Create
string projectEndpoint = Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT");
string modelDeploymentName = Environment.GetEnvironmentVariable("FOUNDRY_REALTIME_MODEL_NAME");
string speechPath = Environment.GetEnvironmentVariable("VOICE_SAMPLE_AUDIO_PATH");
using Stream speechFile = File.OpenRead(speechPath);
byte[] speech = ReadPcmWave(speechFile);
const int audioSampleRate = 24000;
string agentName = $"voice-audio-sample-{Guid.NewGuid():N}".Substring(0, 40);
AIProjectClient projectClient = new(new Uri(projectEndpoint), new DefaultAzureCredential());

VoiceAgentDefinition definition = new()
{
    ModelType = VoiceModelType.SelfDeployed,
    Model = modelDeploymentName,
<<<<<<< HEAD
    Instructions = "Identify the subject of the spoken question in one English sentence. " +
        "You cannot access live information; do not invent facts or promise a lookup.",
    Audio = new VoiceAgentAudioConfig
=======
    Instructions = "Respond briefly and helpfully.",
    Audio = new VoiceAgentAudioConfiguration
>>>>>>> 270c1e0621a1eb4e238e63c938b28677957386a6
    {
        Input = new VoiceAgentAudioInputConfiguration
        {
            Format = new RealtimePcmAudioFormat { Rate = audioSampleRate },
            TurnDetection = null
        },
        Output = new VoiceAgentAudioOutputConfiguration
        {
            Format = new RealtimePcmAudioFormat { Rate = audioSampleRate }
        }
    }
};
definition.OutputModalities.Add(VoiceOutputModality.Audio);
ClientResult<ProjectsAgentVersion> createResult = await projectClient.AgentAdministrationClient.CreateAgentVersionAsync(
    agentName, new ProjectsAgentVersionCreationOptions(definition));
ProjectsAgentVersion agentVersion = createResult;
Console.WriteLine($"Created voice agent {agentName} version {agentVersion.Version}: HTTP {createResult.GetRawResponse().Status}");
```

2. Stream the recording in 20 ms chunks, commit the audio, and request a response. Collect
the returned audio and transcript. Byte counts exclude WAV headers and base64 encoding.

```C# Snippet:Sample_VoiceAgent_WebSocketAudio_Stream
using CancellationTokenSource timeout = new(TimeSpan.FromMinutes(2));
ProjectsRealtimeSessionClientOptions options = new()
{
    Transport = VoiceAgentTransport.Websocket
};
using ProjectsRealtimeSessionClient session = (ProjectsRealtimeSessionClient)
    await projectClient.ProjectsRealtimeClient.StartSessionAsync(
        agentName, intent: null, options: options, cancellationToken: timeout.Token);
long inputAudioBytes = 0;
const int chunkBytes = 960;
for (int offset = 0; offset < speech.Length; offset += chunkBytes)
{
    int count = Math.Min(chunkBytes, speech.Length - offset);
    await session.SendInputAudioAsync(BinaryData.FromBytes(speech.AsMemory(offset, count)), timeout.Token);
    inputAudioBytes += count;
    await Task.Delay(TimeSpan.FromMilliseconds(20), timeout.Token);
}
await session.CommitPendingAudioAsync(timeout.Token);
await session.StartResponseAsync(
    new RealtimeResponseOptions { ToolChoice = RealtimeDefaultToolChoice.None }, timeout.Token);

long outputAudioBytes = 0;
string transcript = string.Empty;
bool sawCompletedResponse = false;
await foreach (RealtimeServerUpdate update in session.ReceiveUpdatesAsync(timeout.Token))
{
    Console.WriteLine($"Received event: {update.Kind}");
    if (update is RealtimeServerUpdateResponseOutputAudioDelta audioDelta)
    {
        outputAudioBytes += audioDelta.Delta.ToArray().Length;
    }
    else if (update is RealtimeServerUpdateResponseOutputAudioTranscriptDone transcriptDone)
    {
        transcript = transcriptDone.Transcript;
    }
    else if (update is RealtimeServerUpdateResponseDone doneUpdate)
    {
        Console.WriteLine($"Response status: {doneUpdate.Response.Status}");
        sawCompletedResponse = doneUpdate.Response.Status == RealtimeResponseStatus.Completed;
        break;
    }
}

const int channels = 1;
int bytesPerSecond = audioSampleRate * channels * sizeof(short);
Console.WriteLine($"Input audio sent: {inputAudioBytes} bytes ({inputAudioBytes / 1024.0:F1} KB), " +
    $"{inputAudioBytes / (double)bytesPerSecond:F2}s PCM16 / {audioSampleRate} Hz / {channels} channel");
Console.WriteLine($"Output audio received: {outputAudioBytes} bytes ({outputAudioBytes / 1024.0:F1} KB), " +
    $"{outputAudioBytes / (double)bytesPerSecond:F2}s PCM16 / {audioSampleRate} Hz / {channels} channel");
Console.WriteLine($"Total audio transferred: {inputAudioBytes + outputAudioBytes} bytes " +
    $"({(inputAudioBytes + outputAudioBytes) / 1024.0:F1} KB)");
Console.WriteLine($"Output transcript: {transcript}");
if (!sawCompletedResponse || inputAudioBytes == 0 || outputAudioBytes == 0)
{
    throw new InvalidOperationException("The voice agent did not complete an audio exchange.");
}
```

3. Delete the temporary agent version, including when the audio exchange fails.

```C# Snippet:Sample_VoiceAgent_WebSocketAudio_Cleanup
using CancellationTokenSource cleanupTimeout = new(TimeSpan.FromSeconds(30));
ClientResult deleteResult = await projectClient.AgentAdministrationClient.DeleteAgentAsync(agentName, cleanupTimeout.Token);
Console.WriteLine($"Deleted voice agent {agentName}: HTTP {deleteResult.GetRawResponse().Status}");
```

For WebRTC signaling requirements, see [transport selection and saved history](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/samples/Sample_VoiceAgent_ReadConversation.md).
