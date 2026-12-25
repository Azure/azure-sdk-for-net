# Creating and using an Azure Storage client with retry and diagnostics

> This guide uses Azure Blob Storage as the concrete example. The same `Azure.Core` pipeline concepts apply to Queue Storage and Azure Files; service-specific client and operation option types change.

## 1. What the example configures

The sample below creates one reusable `BlobServiceClient` and configures:

- Microsoft Entra ID authentication through `DefaultAzureCredential`;
- retry count, delay, mode, maximum delay, and network timeout;
- Azure.Core request/response diagnostics and distributed tracing;
- a custom final-attempt observer policy;
- `Expect: 100-continue` behavior for uploads;
- optional custom `HttpClient` transport;
- caller cancellation for the complete high-level workflow;
- create, upload, list, read, properties, download, and delete operations.

The client and child clients are intended to be long-lived and reused.

## 2. Prerequisites

Install the packages:

```powershell
dotnet add package Azure.Storage.Blobs
dotnet add package Azure.Identity
```

Set these environment variables or replace them with your application configuration:

```powershell
$env:AZURE_STORAGE_BLOB_ENDPOINT = "https://<account>.blob.core.windows.net/"
$env:AZURE_STORAGE_CONTAINER = "sample-container"
```

`DefaultAzureCredential` must be able to obtain a token. For local development that can mean Azure CLI/Developer CLI authentication; in Azure it can use managed identity. The selected identity must have a role that permits the operations, for example **Storage Blob Data Contributor** for Blob data operations.

Do not put an account key, SAS, client secret, or access token in source control.

## 3. Complete runnable example

The sample uses the default Azure.Core HTTP transport. It adds a small policy only to observe final requests and responses; the policy does not modify authenticated request data.

```csharp
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Core;
using Azure.Core.Diagnostics;
using Azure.Core.Pipeline;
using Azure.Identity;
using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace StorageClientSample;

public static class Program
{
    public static async Task Main()
    {
        Uri endpoint = new Uri(
            Environment.GetEnvironmentVariable("AZURE_STORAGE_BLOB_ENDPOINT")
            ?? throw new InvalidOperationException(
                "Set AZURE_STORAGE_BLOB_ENDPOINT, for example https://account.blob.core.windows.net/"));

        string containerName =
            Environment.GetEnvironmentVariable("AZURE_STORAGE_CONTAINER")
            ?? "sample-container";

        // Keep this listener alive for as long as Azure.Core EventSource logging is needed.
        // IsLoggingContentEnabled remains false in the options below, so payloads are not logged.
        using AzureEventSourceListener eventSourceListener =
            AzureEventSourceListener.CreateConsoleLogger(EventLevel.Informational);

        BlobClientOptions options = CreateOptions();

        // One long-lived client and pipeline. Child clients below reuse this pipeline.
        TokenCredential credential = new DefaultAzureCredential();
        BlobServiceClient serviceClient = new BlobServiceClient(
            endpoint,
            credential,
            options);

        BlobContainerClient containerClient =
            serviceClient.GetBlobContainerClient(containerName);
        BlobClient blobClient = containerClient.GetBlobClient("hello.txt");

        // This token bounds the complete workflow, including all REST requests and retries.
        using CancellationTokenSource cancellation =
            new CancellationTokenSource(TimeSpan.FromMinutes(5));

        try
        {
            // 1. Create the container if needed.
            await containerClient.CreateIfNotExistsAsync(
                cancellationToken: cancellation.Token);

            // 2. Upload content. This operation may generate one or more REST requests,
            //    depending on the content size and transfer options.
            BlobUploadOptions uploadOptions = new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = "text/plain; charset=utf-8"
                },
                Metadata = new Dictionary<string, string>
                {
                    ["source"] = "pipeline-sample"
                },
                TransferOptions = new StorageTransferOptions
                {
                    InitialTransferSize = 8 * 1024 * 1024,
                    MaximumTransferSize = 16 * 1024 * 1024,
                    MaximumConcurrency = 4
                }
            };

            Response<BlobContentInfo> uploadResponse = await blobClient.UploadAsync(
                BinaryData.FromString("Hello from Azure Storage."),
                uploadOptions,
                cancellation.Token);

            Console.WriteLine($"Upload status: {uploadResponse.GetRawResponse().Status}");

            // 3. Read typed properties and raw response metadata.
            Response<BlobProperties> propertiesResponse =
                await blobClient.GetPropertiesAsync(
                    cancellationToken: cancellation.Token);

            BlobProperties properties = propertiesResponse.Value;
            Console.WriteLine($"Blob length: {properties.ContentLength}");
            Console.WriteLine($"Service request ID: {propertiesResponse.GetRawResponse().Headers.RequestId}");

            // 4. List blobs. Paging can create multiple service requests; the same
            //    retry and diagnostics pipeline is used for every page request.
            await foreach (BlobItem item in containerClient.GetBlobsAsync(
                new GetBlobsOptions { Prefix = "hello" },
                cancellation.Token))
            {
                Console.WriteLine($"Listed blob: {item.Name}");
            }

            // 5. Download to a file. DownloadToAsync uses the pipeline while streaming
            //    into the destination rather than buffering the complete blob in memory.
            string downloadPath = Path.Combine(
                Path.GetTempPath(),
                $"storage-sample-{Guid.NewGuid():N}.txt");

            await blobClient.DownloadToAsync(
                downloadPath,
                cancellationToken: cancellation.Token);

            string downloadedText = await File.ReadAllTextAsync(
                downloadPath,
                cancellation.Token);
            Console.WriteLine($"Downloaded: {downloadedText}");
            File.Delete(downloadPath);

            // 6. Delete the blob if it exists.
            Response<bool> deleted = await blobClient.DeleteIfExistsAsync(
                cancellationToken: cancellation.Token);
            Console.WriteLine($"Deleted: {deleted.Value}");
        }
        catch (RequestFailedException exception)
        {
            Console.Error.WriteLine($"Storage failed with HTTP {exception.Status}.");
            Console.Error.WriteLine($"Service error code: {exception.ErrorCode}");
            Console.Error.WriteLine(
                $"Service request ID: {exception.GetRawResponse()?.Headers.RequestId}");
            throw;
        }
    }

    private static BlobClientOptions CreateOptions()
    {
        BlobClientOptions options = new BlobClientOptions();

        // HTTP retry behavior. This configures the Azure.Core RetryPolicy that is
        // automatically included by HttpPipelineBuilder.
        options.Retry.Mode = RetryMode.Exponential;
        options.Retry.MaxRetries = 5;
        options.Retry.Delay = TimeSpan.FromSeconds(1);
        options.Retry.MaxDelay = TimeSpan.FromSeconds(30);

        // Timeout for each individual network operation. The cancellation token in Main
        // is the better control for bounding the whole workflow.
        options.Retry.NetworkTimeout = TimeSpan.FromSeconds(100);

        // Diagnostics options configure Azure.Core's standard LoggingPolicy,
        // RequestActivityPolicy, user-agent telemetry, and sanitization.
        options.Diagnostics.ApplicationId = "storage-pipeline-sample";
        options.Diagnostics.IsLoggingEnabled = true;
        options.Diagnostics.IsDistributedTracingEnabled = true;
        options.Diagnostics.IsTelemetryEnabled = true;

        // Keep this false unless payload logging is explicitly required. Storage request
        // and response bodies can contain confidential application data.
        options.Diagnostics.IsLoggingContentEnabled = false;
        options.Diagnostics.LoggedContentSizeLimit = 4 * 1024;

        // Observe every attempt immediately before transport. This policy is diagnostic
        // only: it does not alter signed request data.
        options.AddPolicy(
            new AttemptDiagnosticsPolicy(Console.WriteLine),
            HttpPipelinePosition.BeforeTransport);

        // Optional upload behavior for eligible requests with a body. Auto starts using
        // Expect: 100-continue after recent throttling/server errors.
        options.Request100ContinueOptions = new Request100ContinueOptions
        {
            Mode = Request100ContinueMode.Auto,
            AutoInterval = TimeSpan.FromMinutes(1),
            ContentLengthThreshold = 1_000_000
        };

        return options;
    }
}

/// <summary>
/// Thread-safe, diagnostic-only policy. It logs only the host, path, method, retry
/// number, client request ID, status, and service request ID. It deliberately does not
/// log query strings, authorization headers, SAS values, or request/response content.
/// </summary>
internal sealed class AttemptDiagnosticsPolicy : HttpPipelineSynchronousPolicy
{
    private readonly Action<string> _write;

    public AttemptDiagnosticsPolicy(Action<string> write)
    {
        _write = write ?? throw new ArgumentNullException(nameof(write));
    }

    public override void OnSendingRequest(HttpMessage message)
    {
        _write(
            $"[Storage request] attempt={message.ProcessingContext.RetryNumber} " +
            $"method={message.Request.Method} " +
            $"host={message.Request.Uri.Host} " +
            $"path={message.Request.Uri.Path} " +
            $"clientRequestId={message.Request.ClientRequestId}");
    }

    public override void OnReceivedResponse(HttpMessage message)
    {
        if (!message.HasResponse)
        {
            return;
        }

        _write(
            $"[Storage response] attempt={message.ProcessingContext.RetryNumber} " +
            $"status={message.Response.Status} " +
            $"clientRequestId={message.Response.ClientRequestId} " +
            $"serviceRequestId={message.Response.Headers.RequestId ?? "-"}");
    }
}
```

## 4. Where each policy is attached

The complete policy path is built once in the client constructor.

```text
BlobClientOptions
    -> standard retry configuration
    -> standard diagnostics configuration
    -> optional user policies
    -> BlobServiceClient constructor
    -> HttpPipelineBuilder
    -> HttpPipeline
    -> generated REST client
```

The sample attaches the custom observer with:

```csharp
options.AddPolicy(
    new AttemptDiagnosticsPolicy(Console.WriteLine),
    HttpPipelinePosition.BeforeTransport);
```

`BeforeTransport` is inside the retry loop, so it executes once per physical attempt. It runs after the Storage authentication policy and immediately before the transport.

That placement is useful for diagnostics because the request is in its nearly final form. It is not generally a safe place to mutate a Shared Key-signed request.

## 5. Retry policy: recommended configuration

The standard and recommended retry configuration is:

```csharp
BlobClientOptions options = new BlobClientOptions();

options.Retry.Mode = RetryMode.Exponential;
options.Retry.MaxRetries = 5;
options.Retry.Delay = TimeSpan.FromSeconds(1);
options.Retry.MaxDelay = TimeSpan.FromSeconds(30);
options.Retry.NetworkTimeout = TimeSpan.FromSeconds(100);

BlobServiceClient client = new BlobServiceClient(
    endpoint,
    new DefaultAzureCredential(),
    options);
```

Azure.Core automatically inserts a retry policy. There is no need to add a retry policy separately when this form is used.

`MaxRetries` means retries after the initial attempt. Five therefore permits up to six total attempts.

### Supplying an explicit `RetryPolicy`

Set `RetryPolicy` only when the standard `RetryOptions` object cannot express the required behavior:

```csharp
BlobClientOptions options = new BlobClientOptions();

options.RetryPolicy = new RetryPolicy(
    maxRetries: 5,
    delayStrategy: DelayStrategy.CreateExponentialDelayStrategy(
        initialDelay: TimeSpan.FromSeconds(1),
        maxDelay: TimeSpan.FromSeconds(30)));

// NetworkTimeout is still used by the response/network policy.
options.Retry.NetworkTimeout = TimeSpan.FromSeconds(100);
```

When `RetryPolicy` is set, it replaces the retry policy otherwise built from `Retry.Mode`, `Retry.Delay`, `Retry.MaxDelay`, and `Retry.MaxRetries`. Do not configure both as though the values will be merged.

A custom retry policy controls all attempts and should honor the caller cancellation token, response classification, retry count, and request processing context correctly. Prefer the standard `RetryOptions` unless custom behavior is genuinely necessary.

## 6. Diagnostics policy: standard plus custom

### Standard diagnostics configuration

```csharp
options.Diagnostics.ApplicationId = "my-storage-worker";
options.Diagnostics.IsLoggingEnabled = true;
options.Diagnostics.IsDistributedTracingEnabled = true;
options.Diagnostics.IsTelemetryEnabled = true;
options.Diagnostics.IsLoggingContentEnabled = false;
options.Diagnostics.LoggedContentSizeLimit = 4 * 1024;
```

These options cause Azure.Core to create the standard pipeline diagnostics:

- `LoggingPolicy` for request/response EventSource logging;
- `RequestActivityPolicy` for distributed tracing and trace propagation;
- telemetry/user-agent policy;
- sanitized header and query logging;
- Storage-specific allowed diagnostic header/query names.

The options enable policies; a logging listener or tracing exporter is still required to consume the events/activities.

### Console EventSource listener

For local debugging:

```csharp
using AzureEventSourceListener listener =
    AzureEventSourceListener.CreateConsoleLogger(EventLevel.Informational);
```

Keep the listener alive while the client is used.

### OpenTelemetry or Application Insights

Keep `IsDistributedTracingEnabled = true` and connect a standard Activity/OpenTelemetry listener or exporter for Azure activities. A trace exporter is preferable to body logging in production.

Do not treat the custom policy as a substitute for distributed tracing. It is intended for small, local observations about final request attempts.

## 7. Policy positions

| Position | Frequency | Typical use |
|---|---:|---|
| `PerCall` | Once per generated REST `HttpMessage` | Request-wide state or a header that must be present before authentication and remain for all retries |
| `PerRetry` | Once for the initial attempt and each retry | Retry-aware observation or behavior |
| `BeforeTransport` | Once immediately before each transport send | Final read-only inspection of the outgoing attempt |

A large upload or pageable list can create multiple `HttpMessage` instances, so `PerCall` does not necessarily mean once per public `UploadAsync` or list enumeration.

Custom policies can be shared by many concurrent calls and must therefore be thread-safe.

### Safe diagnostic addition

```csharp
options.AddPolicy(
    new AttemptDiagnosticsPolicy(Console.WriteLine),
    HttpPipelinePosition.BeforeTransport);
```

### Avoid mutating signed data after authentication

For Shared Key authentication, the signing policy is late in Storage's per-retry policy sequence. A user `PerRetry` policy is placed after that Storage sequence. If such a policy changes a header or URI element included in the signature, the Shared Key signature can become invalid.

Prefer:

- read-only observation at `BeforeTransport`;
- a `PerCall` policy when a stable request mutation must happen before authentication;
- the built-in SDK options instead of a custom low-level policy when possible.

## 8. Custom transport

The default transport is sufficient for most applications. Customize it only when the application requires specific proxy, TLS, certificate, connection, or handler behavior.

```csharp
SocketsHttpHandler handler = new SocketsHttpHandler
{
    AllowAutoRedirect = false,
    UseCookies = false,
    PooledConnectionLifetime = TimeSpan.FromMinutes(5)
};

using HttpClient httpClient = new HttpClient(handler)
{
    // Azure.Core owns the network timeout through Retry.NetworkTimeout.
    Timeout = Timeout.InfiniteTimeSpan
};

BlobClientOptions options = CreateOptions();
options.Transport = new HttpClientTransport(httpClient);

BlobServiceClient client = new BlobServiceClient(
    endpoint,
    new DefaultAzureCredential(),
    options);

// Use client while httpClient remains alive.
```

Keep the custom `HttpClient`/handler alive for at least as long as the Storage client. A separate `HttpClient` or transport per operation loses connection reuse and is not recommended.

## 9. Authentication examples

### Recommended token credential

```csharp
TokenCredential credential = new DefaultAzureCredential();

BlobServiceClient client = new BlobServiceClient(
    new Uri("https://account.blob.core.windows.net/"),
    credential,
    options);
```

Token authentication requires HTTPS. The selected identity needs the appropriate Storage data-plane RBAC role; management-plane roles alone do not grant Blob data access.

### Shared key

```csharp
StorageSharedKeyCredential credential =
    new StorageSharedKeyCredential(accountName, accountKey);

BlobServiceClient client = new BlobServiceClient(
    serviceUri,
    credential,
    options);
```

Shared-key signing is performed by a Storage pipeline policy for each attempt.

### Rotatable SAS credential

```csharp
AzureSasCredential credential = new AzureSasCredential(sasToken);

BlobServiceClient client = new BlobServiceClient(
    serviceUriWithoutSas,
    credential,
    options);
```

Use this constructor when the SAS is supplied separately and may need to be updated. The URI passed to this overload must not already contain the SAS.

### SAS embedded in the URI

```csharp
BlobServiceClient client = new BlobServiceClient(
    new Uri("https://account.blob.core.windows.net/?sv=...&sig=..."),
    options);
```

### Connection string

```csharp
BlobServiceClient client = new BlobServiceClient(
    connectionString,
    options);
```

A connection string can resolve a Shared Key credential or SAS and construct the service endpoint.

## 10. Client-level and operation-level options

### Client-level

Configure these before constructing the client:

```csharp
options.Retry.MaxRetries = 5;
options.Retry.NetworkTimeout = TimeSpan.FromSeconds(100);
options.Transport = transport;
options.Diagnostics.IsDistributedTracingEnabled = true;
options.AddPolicy(policy, HttpPipelinePosition.BeforeTransport);
```

These affect every request made by the pipeline.

### Operation-level

Pass operation-specific values on the operation:

```csharp
BlobUploadOptions upload = new BlobUploadOptions
{
    Metadata = new Dictionary<string, string>
    {
        ["category"] = "reports"
    },
    Conditions = new BlobRequestConditions
    {
        IfMatch = existingEtag
    },
    TransferOptions = new StorageTransferOptions
    {
        MaximumTransferSize = 16 * 1024 * 1024,
        MaximumConcurrency = 8
    }
};

await blob.UploadAsync(content, upload, cancellationToken);
```

Operation options do not rebuild the pipeline. They flow into the generated REST request and convenience transfer logic.

## 11. Three timeout controls

These values serve different purposes:

| Control | Purpose |
|---|---|
| `CancellationToken` | Bounds the complete public operation and propagates caller cancellation through retries and transfers |
| `options.Retry.NetworkTimeout` | Applies to individual network operations and may produce a retryable timeout |
| `StorageExtensions.CreateServiceTimeoutScope(...)` | Sends a service `timeout` query parameter; it is not a client-side hard deadline |

Service timeout example:

```csharp
using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))
{
    await service.GetPropertiesAsync(cancellationToken);
}
```

For a workflow-wide upper bound, use `CancellationTokenSource` and pass its token to the public methods.

## 12. More operation examples

### Check existence and use a condition

```csharp
Response<bool> exists = await blob.ExistsAsync(cancellationToken);

if (!exists.Value)
{
    await blob.UploadAsync(
        BinaryData.FromString("first version"),
        new BlobUploadOptions
        {
            // Fail with 412 if another writer creates the blob first.
            Conditions = new BlobRequestConditions
            {
                IfNoneMatch = ETag.All
            }
        },
        cancellationToken);
}
```

### Read into memory for a small blob

```csharp
Response<BlobDownloadResult> result =
    await blob.DownloadContentAsync(cancellationToken: cancellationToken);

string text = result.Value.Content.ToString();
```

### Stream a large download

```csharp
Response<BlobDownloadStreamingResult> result =
    await blob.DownloadStreamingAsync(
        cancellationToken: cancellationToken);

await using Stream stream = result.Value.Content;
await stream.CopyToAsync(destination, cancellationToken);
```

### List one page at a time

```csharp
await foreach (Page<BlobItem> page in container
    .GetBlobsAsync(new GetBlobsOptions { Prefix = "reports/" })
    .AsPages(pageSizeHint: 100))
{
    foreach (BlobItem item in page.Values)
    {
        Console.WriteLine(item.Name);
    }
}
```

### Delete safely

```csharp
Response<bool> deleted = await blob.DeleteIfExistsAsync(
    cancellationToken: cancellationToken);
```

## 13. Geo-redundant reads

If the account supports read-access geo-redundancy and the secondary Blob endpoint is known, configure it on the options:

```csharp
options.GeoRedundantSecondaryUri = new Uri(
    "https://account-secondary.blob.core.windows.net/");
```

The Storage geo-redundant policy applies to `GET` and `HEAD` retries. The first request uses the primary host. Eligible retries can use the secondary host. Writes continue to use the primary endpoint.

Do not configure a secondary URI merely because it was copied from another storage account; it must correspond to the same account and redundancy configuration.

## 14. Practical production guidance

1. Create one `BlobServiceClient` per endpoint/credential/options set and reuse it.
2. Reuse container and blob clients; they share the parent pipeline.
3. Configure options before constructing the first client.
4. Do not mutate the options to reconfigure an existing client.
5. Prefer `options.Retry`; use a replacement `RetryPolicy` only when required.
6. Use `CancellationToken` for workflow-level cancellation.
7. Keep request/response body logging disabled unless it is explicitly necessary and safe.
8. Never log `Authorization`, `sig`, SAS query strings, account keys, or message bodies.
9. Make custom policies thread-safe.
10. Use `PerCall` for stable request data, `PerRetry` for retry-aware behavior, and `BeforeTransport` for read-only final inspection.
11. Use conditions such as `IfMatch` or `IfNoneMatch` where concurrent writers matter.
12. Configure a custom transport only for a demonstrated application requirement; otherwise use the default shared transport.
13. Handle `RequestFailedException` and retain `Status`, `ErrorCode`, and the service request ID.

## 15. Relevant source locations

- [`Azure.Storage.Blobs/src/BlobClientOptions.cs`](Azure.Storage.Blobs/src/BlobClientOptions.cs)
- [`Azure.Storage.Common/src/Shared/StorageClientOptions.cs`](Azure.Storage.Common/src/Shared/StorageClientOptions.cs)
- [`../core/Azure.Core/src/ClientOptions.cs`](../core/Azure.Core/src/ClientOptions.cs)
- [`../core/Azure.Core/src/RetryOptions.cs`](../core/Azure.Core/src/RetryOptions.cs)
- [`../core/Azure.Core/src/DiagnosticsOptions.cs`](../core/Azure.Core/src/DiagnosticsOptions.cs)
- [`../core/Azure.Core/src/Pipeline/HttpPipelineBuilder.cs`](../core/Azure.Core/src/Pipeline/HttpPipelineBuilder.cs)
- [`../core/Azure.Core/src/Pipeline/RetryPolicy.cs`](../core/Azure.Core/src/Pipeline/RetryPolicy.cs)
- [`../core/Azure.Core/src/Pipeline/HttpPipelineSynchronousPolicy.cs`](../core/Azure.Core/src/Pipeline/HttpPipelineSynchronousPolicy.cs)
- [`../core/Azure.Core/src/Pipeline/HttpClientTransport.cs`](../core/Azure.Core/src/Pipeline/HttpClientTransport.cs)
- [`Azure.Storage.Blobs/samples/Sample01b_HelloWorldAsync.cs`](Azure.Storage.Blobs/samples/Sample01b_HelloWorldAsync.cs)
- [`Azure.Storage.Blobs/samples/Sample02_Auth.cs`](Azure.Storage.Blobs/samples/Sample02_Auth.cs)
