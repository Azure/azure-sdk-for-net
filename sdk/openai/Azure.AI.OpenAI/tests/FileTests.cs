// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading.Tasks;
using Azure.AI.OpenAI.Files;
using OpenAI.Files;
using OpenAI.TestFramework;

namespace Azure.AI.OpenAI.Tests;

public class FileTests : AoaiTestBase<OpenAIFileClient>
{
    public FileTests(bool isAsync) : base(isAsync)
    {
    }

    [Test]
    [Category("Smoke")]
    public void CanCreateClient() => Assert.That(GetTestClient(), Is.InstanceOf<OpenAIFileClient>());

    [RecordedTest]
#if !AZURE_OPENAI_GA
    [TestCase(AzureOpenAIClientOptions.ServiceVersion.V2024_10_01_Preview)]
    //[TestCase(AzureOpenAIClientOptions.ServiceVersion.V2024_12_01_Preview)]
    //[TestCase(AzureOpenAIClientOptions.ServiceVersion.V2025_01_01_Preview)]
#else
    [TestCase(AzureOpenAIClientOptions.ServiceVersion.V2024_10_21)]
#endif
    [TestCase(null)]
    public async Task CanUploadAndDeleteFiles(AzureOpenAIClientOptions.ServiceVersion? version)
    {
        OpenAIFileClient client = GetTestClient(GetTestClientOptions(version));
        OpenAIFile file = await client.UploadFileAsync(
            BinaryData.FromString("hello, world!"),
            "test_file_delete_me.txt",
            FileUploadPurpose.Assistants);
        Validate(file);
        FileDeletionResult deletionResult = await client.DeleteFileAsync(file.Id);
        Assert.That(deletionResult.FileId, Is.EqualTo(file.Id));
        Assert.IsTrue(deletionResult.Deleted);

        file = await client.UploadFileAsync(
            BinaryData.FromString(@"{""text"":""hello, world!""}"),
            "test_file_delete_me.jsonl",
            FileUploadPurpose.Batch);
        Validate(file);
    }

    [RecordedTest]
#if !AZURE_OPENAI_GA
    [TestCase(AzureOpenAIClientOptions.ServiceVersion.V2024_10_01_Preview)]
    [TestCase(AzureOpenAIClientOptions.ServiceVersion.V2024_12_01_Preview)]
    [TestCase(AzureOpenAIClientOptions.ServiceVersion.V2025_01_01_Preview)]
#else
    [TestCase(AzureOpenAIClientOptions.ServiceVersion.V2024_10_21)]
#endif
    [TestCase(null)]
    public async Task CanListFiles(AzureOpenAIClientOptions.ServiceVersion? version)
    {
        OpenAIFileClient client = GetTestClient(GetTestClientOptions(version));
        OpenAIFileCollection files = await client.GetFilesAsync();
        Assert.That(files, Has.Count.GreaterThan(0));
    }

    [RecordedTest]
    [TestCase(null)]
    public async Task CanUploadWithExpiration(AzureOpenAIClientOptions.ServiceVersion? version)
    {
        OpenAIFileClient client = GetTestClient(GetTestClientOptions(version));
        AzureFileExpirationOptions expirationOptions = new(3600, AzureFileExpirationAnchor.CreatedAt);
        OpenAIFile file = await client.UploadFileAsync(
            BinaryData.FromString(@"{""text"":""hello, there, world!""}"),
            "test_file_delete_me_please.jsonl",
            FileUploadPurpose.Batch,
            expirationOptions);
        Validate(file);
        Assert.That(file.GetAzureOpenAIFileStatus(), Is.EqualTo(AzureOpenAIFileStatus.Processed));
    }

    [Test]
    public async Task ExpirationOptionsSerializeAsMultipartFormFields()
    {
        string? capturedBody = null;
        using System.Net.Http.HttpClient httpClient = new(new CaptureRequestHandler(body => capturedBody = body));
        AzureOpenAIClientOptions options = new()
        {
            Transport = new System.ClientModel.Primitives.HttpClientPipelineTransport(httpClient),
        };
        AzureOpenAIClient client = new(new Uri("https://example.openai.azure.com"), new System.ClientModel.ApiKeyCredential("test-key"), options);
        OpenAIFileClient fileClient = client.GetOpenAIFileClient();

        AzureFileExpirationOptions expirationOptions = new(1209600, AzureFileExpirationAnchor.CreatedAt);
        await fileClient.UploadFileAsync(
            BinaryData.FromString("{}").ToStream(),
            "test.jsonl",
            FileUploadPurpose.Batch,
            expirationOptions);

        Assert.That(capturedBody, Is.Not.Null);
        Assert.That(capturedBody, Does.Contain("name=expires_after.seconds"));
        Assert.That(capturedBody, Does.Contain("1209600"));
        Assert.That(capturedBody, Does.Contain("name=expires_after.anchor"));
        Assert.That(capturedBody, Does.Contain("created_at"));
    }

    private sealed class CaptureRequestHandler(Action<string> onBody) : System.Net.Http.HttpMessageHandler
    {
        protected override async Task<System.Net.Http.HttpResponseMessage> SendAsync(System.Net.Http.HttpRequestMessage request, System.Threading.CancellationToken cancellationToken)
        {
            if (request.Content is not null)
            {
                onBody(await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false));
            }
            return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new System.Net.Http.StringContent("{\"id\":\"file-123\",\"bytes\":2,\"created_at\":1744607747,\"filename\":\"test.jsonl\",\"object\":\"file\",\"purpose\":\"batch\",\"status\":\"processed\"}", System.Text.Encoding.UTF8, "application/json")
            };
        }
    }

    private static TestClientOptions GetTestClientOptions(AzureOpenAIClientOptions.ServiceVersion? version)
    {
        return version is null ? new TestClientOptions() : new TestClientOptions(version.Value);
    }
}
