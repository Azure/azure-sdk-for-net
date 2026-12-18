# Sample for use of an Agent with the GA Computer Use tool in Azure.AI.Extensions.OpenAI

This sample uses the GA `computer` tool and processes all actions in each `computer_call` in order. For the preview `computer_use_preview` tool and its singular `Action`, use the [preview sample](Sample10_ComputerUse.md).

Set `FOUNDRY_PROJECT_ENDPOINT` to your project endpoint. Deploy a GA-compatible model, such as `gpt-5.4`, and set `COMPUTER_USE_GA_DEPLOYMENT_NAME` to that deployment's name. Do not use the `computer-use-preview` model with this tool. The shared test resources continue to provision the preview deployment; provision the GA deployment separately.

## Create the clients

```C# Snippet:Sample_CreateAgentClient_ComputerUseGA
var projectEndpoint = System.Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT");
var modelDeploymentName = System.Environment.GetEnvironmentVariable("COMPUTER_USE_GA_DEPLOYMENT_NAME");
AIProjectClient projectClient = new(endpoint: new Uri(projectEndpoint), tokenProvider: new DefaultAzureCredential());
OpenAIFileClient fileClient = projectClient.ProjectOpenAIClient.GetOpenAIFileClient();
```

## Upload the screenshots

Use the three screenshots in `tests/Samples/Assets` to simulate the browser.

Synchronous sample:
```C# Snippet:Sample_ReadImageFile_ComputerUseGA_Sync
private static string UploadImageFile(OpenAIFileClient fileClient, string name, [CallerFilePath] string pth = "")
{
    var dirName = Path.GetDirectoryName(pth) ?? "";
    OpenAIFile uploadedFile = fileClient.UploadFile(Path.Combine(dirName, name), FileUploadPurpose.Assistants);
    return uploadedFile.Id;
}
```

Asynchronous sample:
```C# Snippet:Sample_ReadImageFile_ComputerUseGA_Async
private static async Task<string> UploadImageFileAsync(OpenAIFileClient fileClient, string name, [CallerFilePath] string pth = "")
{
    var dirName = Path.GetDirectoryName(pth) ?? "";
    OpenAIFile uploadedFile = await fileClient.UploadFileAsync(Path.Combine(dirName, name), FileUploadPurpose.Assistants);
    return uploadedFile.Id;
}
```

Synchronous sample:
```C# Snippet:Sample_ReadImageFilesToDictionaries_ComputerUseGA_Sync
Dictionary<string, string> screenshots = new() {
    { "browser_search", UploadImageFile(fileClient, "Assets/cua_browser_search.png")},
    { "search_typed", UploadImageFile(fileClient, "Assets/cua_search_typed.png")},
    { "search_results", UploadImageFile(fileClient, "Assets/cua_search_results.png")},
};
```

Asynchronous sample:
```C# Snippet:Sample_ReadImageFilesToDictionaries_ComputerUseGA_Async
Dictionary<string, string> screenshots = new() {
    { "browser_search", await UploadImageFileAsync(fileClient, "Assets/cua_browser_search.png")},
    { "search_typed", await UploadImageFileAsync(fileClient, "Assets/cua_search_typed.png")},
    { "search_results", await UploadImageFileAsync(fileClient, "Assets/cua_search_results.png")},
};
```

## Create an agent with the GA tool

Synchronous sample:
```C# Snippet:Sample_CreateAgent_ComputerUseGA_Sync
DeclarativeAgentDefinition agentDefinition = new(model: modelDeploymentName)
{
    Instructions = "You are a computer automation assistant.\n\n" +
                   "Be direct and efficient. When you reach the search results page, read and describe the actual search result titles and descriptions you can see.",
    Tools = {
        new ComputerTool(),
    }
};
ProjectsAgentVersion agentVersion = projectClient.AgentAdministrationClient.CreateAgentVersion(
    agentName: "myAgent",
    options: new(agentDefinition)
);
```

Asynchronous sample:
```C# Snippet:Sample_CreateAgent_ComputerUseGA_Async
DeclarativeAgentDefinition agentDefinition = new(model: modelDeploymentName)
{
    Instructions = "You are a computer automation assistant.\n\n" +
                   "Be direct and efficient. When you reach the search results page, read and describe the actual search result titles and descriptions you can see.",
    Tools = {
        new ComputerTool(),
    }
};
ProjectsAgentVersion agentVersion = await projectClient.AgentAdministrationClient.CreateAgentVersionAsync(
    agentName: "myAgent",
    options: new(agentDefinition)
);
```

## Process each batch of actions

Apply actions in order before returning a screenshot for the call. For example, typing and pressing Enter in one batch must advance the simulated browser from the search page to the results page. Screenshot-only actions preserve the current state.

```C# Snippet:Sample_ProcessComputerUseCall_ComputerUseGA
internal static string ProcessComputerUseCall(ComputerCallResponseItem item, string oldScreenshot)
{
    string currentScreenshot = oldScreenshot;
    foreach (ComputerCallAction action in item.Actions)
    {
        switch (action.Kind)
        {
            case ComputerCallActionKind.Type:
                Console.WriteLine($"  Typing text \"{action.TypeText}\" - Simulating keyboard input");
                currentScreenshot = "search_typed";
                break;
            case ComputerCallActionKind.KeyPress:
                HashSet<string> codes = [.. action.KeyPressKeyCodes];
                if (codes.Contains("Return") || codes.Contains("ENTER"))
                {
                    if (string.Equals(currentScreenshot, "search_typed"))
                    {
                        Console.WriteLine("  -> Detected ENTER key press, when search field was populated, displaying results.");
                        currentScreenshot = "search_results";
                    }
                    else
                    {
                        Console.WriteLine("  -> Detected ENTER key press, on results or unpopulated search, do nothing.");
                    }
                }
                else
                {
                    Console.WriteLine($"  Key press: {action.KeyPressKeyCodes.Aggregate("", (agg, next) => agg + "+" + next)} - Simulating key combination");
                }
                break;
            case ComputerCallActionKind.Click:
                Console.WriteLine($"  Click at ({action.ClickCoordinates.Value.X}, {action.ClickCoordinates.Value.Y}) - Simulating click on UI element");
                if (string.Equals(currentScreenshot, "search_typed"))
                {
                    Console.WriteLine("  -> Assuming click on Search button when search field was populated, displaying results.");
                    currentScreenshot = "search_results";
                }
                else
                {
                    Console.WriteLine("  -> Assuming click on Search on results or when search was not populated, do nothing.");
                }
                break;
            case ComputerCallActionKind.Drag:
                string pathStr = action.DragPath.ToArray().Select(p => $"{p.X}, {p.Y}").Aggregate("", (agg, next) => $"{agg} -> {next}");
                Console.WriteLine($"  Drag path: {pathStr} - Simulating drag operation");
                break;
            case ComputerCallActionKind.Scroll:
                Console.WriteLine($"  Scroll at ({action.ScrollCoordinates.Value.X}, {action.ScrollCoordinates.Value.Y}) - Simulating scroll action");
                break;
            case ComputerCallActionKind.Screenshot:
                Console.WriteLine("  Taking screenshot - Capturing current screen state");
                break;
            default:
                break;
        }
        Console.WriteLine($"  -> Action processed: {action.Kind}");
    }

    return currentScreenshot;
}
```

## Run the response loop

These helpers check that each response completes.

Synchronous sample:
```C# Snippet:Sample_CreateNextResponse_ComputerUseGA_Sync
public static ResponseResult CreateResponse(ResponsesClient responseClient, CreateResponseOptions options)
{
    ResponseResult response = responseClient.CreateResponse(options);
    Assert.That(response.Status, Is.EqualTo(ResponseStatus.Completed));
    return response;
}
```

Asynchronous sample:
```C# Snippet:Sample_CreateNextResponse_ComputerUseGA_Async
public static async Task<ResponseResult> CreateResponseAsync(ResponsesClient responseClient, CreateResponseOptions options)
{
    ResponseResult response = await responseClient.CreateResponseAsync(options);
    Assert.That(response.Status, Is.EqualTo(ResponseStatus.Completed));
    return response;
}
```

Send the initial screenshot and prompt. Return one screenshot output per computer call, after processing all of its actions.

Synchronous sample:
```C# Snippet:Sample_CreateResponse_ComputerUseGA_Sync
ProjectResponsesClient responseClient = projectClient.ProjectOpenAIClient.GetProjectResponsesClientForAgent(agentVersion.Name);
CreateResponseOptions responseOptions = new()
{
    TruncationMode = ResponseTruncationMode.Auto,
    InputItems =
    {
        ResponseItem.CreateUserMessageItem(
        [
            ResponseContentPart.CreateInputTextPart("I need you to help me search for 'OpenAI news'. Please type 'OpenAI news' and submit the search. Once you see search results, the task is complete."),
            ResponseContentPart.CreateInputImagePart(imageFileId: screenshots["browser_search"], imageDetailLevel: ResponseImageDetailLevel.High)
        ]),
    },
};
string currentScreenshot = "browser_search";
int limitIteration = 10;
ResponseResult response;
do
{
    response = CreateResponse(responseClient, responseOptions);
    responseOptions.InputItems.Clear();
    responseOptions.PreviousResponseId = response.Id;
    foreach (ResponseItem responseItem in response.OutputItems)
    {
        if (responseItem is ComputerCallResponseItem computerCall)
        {
            currentScreenshot = ProcessComputerUseCall(computerCall, currentScreenshot);
            responseOptions.InputItems.Add(ResponseItem.CreateComputerCallOutputItem(callId: computerCall.CallId, output: ComputerCallOutput.CreateScreenshotOutput(screenshotImageFileId: screenshots[currentScreenshot])));
        }
    }
    limitIteration--;
} while (responseOptions.InputItems.Count > 0 && limitIteration > 0);
Console.WriteLine(response.GetOutputText());
```

Asynchronous sample:
```C# Snippet:Sample_CreateResponse_ComputerUseGA_Async
ProjectResponsesClient responseClient = projectClient.ProjectOpenAIClient.GetProjectResponsesClientForAgent(agentVersion.Name);
CreateResponseOptions responseOptions = new()
{
    TruncationMode = ResponseTruncationMode.Auto,
    InputItems =
    {
        ResponseItem.CreateUserMessageItem(
        [
            ResponseContentPart.CreateInputTextPart("I need you to help me search for 'OpenAI news'. Please type 'OpenAI news' and submit the search. Once you see search results, the task is complete."),
            ResponseContentPart.CreateInputImagePart(imageFileId: screenshots["browser_search"], imageDetailLevel: ResponseImageDetailLevel.High)
        ]),
    },
};
string currentScreenshot = "browser_search";
int limitIteration = 10;
ResponseResult response;
do
{
    response = await CreateResponseAsync(responseClient, responseOptions);
    responseOptions.PreviousResponseId = response.Id;
    responseOptions.InputItems.Clear();
    foreach (ResponseItem responseItem in response.OutputItems)
    {
        if (responseItem is ComputerCallResponseItem computerCall)
        {
            currentScreenshot = ProcessComputerUseCall(computerCall, currentScreenshot);
            responseOptions.InputItems.Add(ResponseItem.CreateComputerCallOutputItem(callId: computerCall.CallId, output: ComputerCallOutput.CreateScreenshotOutput(screenshotImageFileId: screenshots[currentScreenshot])));
        }
    }
    limitIteration--;
} while (responseOptions.InputItems.Count > 0 && limitIteration > 0);
Console.WriteLine(response.GetOutputText());
```

## Clean up

Delete the agent version and uploaded files.

Synchronous sample:
```C# Snippet:Sample_Cleanup_ComputerUseGA_Sync
projectClient.AgentAdministrationClient.DeleteAgentVersion(agentName: agentVersion.Name, agentVersion: agentVersion.Version);
foreach (string fileId in screenshots.Values)
{
    fileClient.DeleteFile(fileId);
}
```

Asynchronous sample:
```C# Snippet:Sample_Cleanup_ComputerUseGA_Async
await projectClient.AgentAdministrationClient.DeleteAgentVersionAsync(agentName: agentVersion.Name, agentVersion: agentVersion.Version);
foreach (string fileId in screenshots.Values)
{
    await fileClient.DeleteFileAsync(fileId);
}
```
