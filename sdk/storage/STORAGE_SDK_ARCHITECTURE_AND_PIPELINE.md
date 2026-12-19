# Azure Storage .NET SDK: Architecture and HTTP Pipeline Guide

> This guide is based on the current `sdk/storage` checkout and the adjacent `sdk/core/Azure.Core` source. It uses Blob Storage as the primary walkthrough because its client hierarchy is representative of the other Storage packages.

## 1. Mental model

The Storage SDK separates a client operation into four layers:

```mermaid
flowchart LR
    A[Public client<br/>BlobServiceClient / BlobContainerClient / BlobClient]
    B[Convenience logic<br/>Validation, transfer, response models]
    C[Generated protocol client<br/>Builds Request and HttpMessage]
    D[HttpPipeline<br/>Authentication, retry, diagnostics, policies]
    E[HttpPipelineTransport<br/>HttpClientTransport by default]
    F[Azure Storage REST service]

    A --> B --> C --> D --> E --> F
```

The responsibilities are:

1. **Public clients** expose the supported SDK API.
2. **Convenience logic** validates options, maps public models, implements paging and large transfers, and starts diagnostic scopes.
3. **Generated protocol clients** translate an operation into an HTTP method, URI, headers, body, response classifier, and `HttpMessage`.
4. **Azure Core pipeline** applies authentication, retry, logging, tracing, user policies, response buffering, and timeout behavior.
5. **The transport** performs the actual network I/O.

This layering is explicitly shared across Blob Storage, Queue Storage, File Shares, and Data Lake Storage.

## 2. Package and shared-source structure

### Service packages

Representative public client hierarchies are:

- Blobs: `BlobServiceClient` → `BlobContainerClient` → `BlobClient`
- Queues: `QueueServiceClient` → `QueueClient`
- File Shares: `ShareServiceClient` → `ShareClient` → `ShareDirectoryClient` / `ShareFileClient`
- Data Lake: service/file-system/path client hierarchy

Each package contains:

- `src/`: public clients, convenience code, models, and protocol customizations
- `src/Generated/`: generated protocol clients and request builders
- `api/`: generated public API baselines
- `tests/`: unit, recorded, and live tests
- `samples/`: usage examples

Generated files should not be edited directly. Storage-specific protocol customizations are placed in non-generated partial files.

### Common Storage infrastructure

Much of the pipeline implementation lives in:

- [`Azure.Storage.Common/src/Shared/`](Azure.Storage.Common/src/Shared/)
- [`Azure.Storage.Common/src/`](Azure.Storage.Common/src/)

Important shared files include:

| File | Responsibility |
|---|---|
| [`StorageClientOptions.cs`](Azure.Storage.Common/src/Shared/StorageClientOptions.cs) | Selects authentication and builds the Storage pipeline |
| [`StorageResponseClassifier.cs`](Azure.Storage.Common/src/Shared/StorageResponseClassifier.cs) | Storage-specific retry and error classification |
| [`StorageClassifierPolicy.cs`](Azure.Storage.Common/src/Shared/StorageClassifierPolicy.cs) | Combines operation classifiers with Storage retry behavior |
| [`StorageRequestFailedDetailsParser.cs`](Azure.Storage.Common/src/Shared/StorageRequestFailedDetailsParser.cs) | Parses Storage error responses |
| [`StorageSharedKeyPipelinePolicy.cs`](Azure.Storage.Common/src/Shared/StorageSharedKeyPipelinePolicy.cs) | Signs Shared Key requests |
| [`StorageBearerTokenChallengeAuthorizationPolicy.cs`](Azure.Storage.Common/src/Shared/StorageBearerTokenChallengeAuthorizationPolicy.cs) | Handles bearer tokens, tenant discovery, and CAE claims challenges |
| [`AzureSasCredentialSynchronousPolicy.cs`](Azure.Storage.Common/src/Shared/AzureSasCredentialSynchronousPolicy.cs) | Adds or refreshes an `AzureSasCredential` signature |
| [`GeoRedundantReadPolicy.cs`](Azure.Storage.Common/src/Shared/GeoRedundantReadPolicy.cs) | Alternates read retries between primary and secondary hosts |
| [`StorageServerTimeoutPolicy.cs`](Azure.Storage.Common/src/Shared/StorageServerTimeoutPolicy.cs) | Adds the Storage service timeout query parameter |
| [`RangeHeaderPolicy.cs`](Azure.Storage.Common/src/Shared/RangeHeaderPolicy.cs) | Converts `Range` to `x-ms-range` |
| [`StorageRequestValidationPipelinePolicy.cs`](Azure.Storage.Common/src/Shared/StorageRequestValidationPipelinePolicy.cs) | Validates echoed request IDs and structured-message acknowledgements |
| [`StorageTelemetryPolicy.cs`](Azure.Storage.Common/src/Shared/StorageTelemetryPolicy.cs) | Adds Storage feature markers such as client-side encryption to the user agent |
| [`ExpectContinuePolicy.cs`](Azure.Storage.Common/src/Shared/ExpectContinuePolicy.cs) | Adds `Expect: 100-continue` |
| [`ExpectContinueOnThrottlePolicy.cs`](Azure.Storage.Common/src/Shared/ExpectContinueOnThrottlePolicy.cs) | Uses `100-continue` after recent throttling |
| [`StorageExtensions.cs`](Azure.Storage.Common/src/StorageExtensions.cs) | Public Storage utilities such as service-timeout scopes |

These files are linked into a service package through MSBuild `Compile` entries. For example, see [`Azure.Storage.Blobs/src/Azure.Storage.Blobs.csproj`](Azure.Storage.Blobs/src/Azure.Storage.Blobs.csproj).

## 3. Client hierarchy and pipeline reuse

A service client builds an `HttpPipeline` once during construction. Child clients reuse that pipeline and the surrounding configuration.

```mermaid
sequenceDiagram
    participant App
    participant Service as BlobServiceClient
    participant Container as BlobContainerClient
    participant Blob as BlobClient
    participant Config as BlobClientConfiguration

    App->>Service: construct with endpoint, credential, BlobClientOptions
    Service->>Service: build HttpPipeline
    Service->>Config: store pipeline, diagnostics, version, credentials, etc.
    App->>Service: GetBlobContainerClient(name)
    Service->>Container: pass shared BlobClientConfiguration
    App->>Container: GetBlobClient(name)
    Container->>Blob: pass shared BlobClientConfiguration
```

Examples of the reuse points:

- `BlobServiceClient.GetBlobContainerClient` in [`BlobServiceClient.cs`](Azure.Storage.Blobs/src/BlobServiceClient.cs)
- `BlobContainerClient.GetBlobClient` in [`BlobContainerClient.cs`](Azure.Storage.Blobs/src/BlobContainerClient.cs)
- `BlobClientConfiguration` in [`BlobClientConfiguration.cs`](Azure.Storage.Blobs/src/Shared/BlobClientConfiguration.cs)
- Base `StorageClientConfiguration` in [`StorageClientConfiguration.cs`](Azure.Storage.Common/src/Shared/StorageClientConfiguration.cs)

The configuration contains the shared pipeline, `ClientDiagnostics`, service version, credential references, and service-specific values.

This design has two practical consequences:

1. Prefer reusing long-lived client instances.
2. Configure transport, retry, diagnostics, and custom policies before constructing the client. Constructing a child client does not create a new policy pipeline.

## 4. Client construction

A Blob client can be created through several credential forms:

```csharp
BlobClientOptions options = new BlobClientOptions();
Uri serviceUri = new Uri("https://account.blob.core.windows.net");

// Microsoft Entra ID / managed identity / workload identity
BlobServiceClient tokenClient = new BlobServiceClient(
    serviceUri,
    new DefaultAzureCredential(),
    options);

// Account key
BlobServiceClient sharedKeyClient = new BlobServiceClient(
    serviceUri,
    new StorageSharedKeyCredential("account", "base64-account-key"),
    options);

// Rotatable SAS credential
BlobServiceClient sasClient = new BlobServiceClient(
    serviceUri,
    new AzureSasCredential("sv=...&sig=..."),
    options);

// SAS embedded in the URI, with no separate auth policy
BlobServiceClient uriSasClient = new BlobServiceClient(
    new Uri("https://account.blob.core.windows.net?sv=...&sig=..."),
    options);

// Connection string
BlobServiceClient connectionStringClient = new BlobServiceClient(
    connectionString,
    options);
```

### What constructors do

The central Blob constructor path is visible in:

- [`BlobServiceClient.cs`](Azure.Storage.Blobs/src/BlobServiceClient.cs)
- [`BlobBaseClient.cs`](Azure.Storage.Blobs/src/BlobBaseClient.cs)

A typical construction flow is:

1. Use a new options instance if none was supplied.
2. Parse a connection string, if applicable.
3. Select or create an authentication policy.
4. Call the package options `Build` method.
5. Create `ClientDiagnostics` from the same options.
6. Store the resulting values in `BlobClientConfiguration`.
7. Construct the generated REST client with the shared pipeline, endpoint, and service version.

For Blobs, the generated REST client is constructed with code equivalent to:

```csharp
new BlobRestClient(
    clientDiagnostics,
    pipeline,
    endpoint,
    serviceVersion);
```

### Authentication selection

`StorageClientOptions.GetAuthenticationPolicy` selects behavior based on credential type:

| Input | Authentication behavior |
|---|---|
| `StorageSharedKeyCredential` | Per-attempt Shared Key signing |
| `TokenCredential` | Bearer-token authentication and challenge handling |
| `AzureSasCredential` | Append or refresh the SAS signature |
| `SharedAccessSignatureCredentials` or a SAS already in the endpoint | No separate authentication policy; SAS is in the URI |
| `null` | Anonymous/public endpoint |

A `BlobClientOptions` overload that accepts `TokenCredential` computes the correct Storage audience. The options also support tenant discovery and a custom audience where appropriate.

`AzureSasCredential` is intended for a base URI that does not already contain a SAS. The SDK validates this condition and then lets the policy manage the signature for the lifetime of the client. This supports replacing or rotating the SAS credential without changing the URI manually.

## 5. How an operation reaches HTTP

The following is the representative path for `BlobClient.GetPropertiesAsync`.

```mermaid
sequenceDiagram
    participant App
    participant Public as BlobBaseClient.GetPropertiesAsync
    participant Internal as GetPropertiesInternal
    participant Rest as BlobRestClient
    participant Message as HttpMessage
    participant Pipeline as HttpPipeline
    participant Transport

    App->>Public: GetPropertiesAsync(conditions, cancellationToken)
    Public->>Internal: async=true, RequestContext with cancellation
    Internal->>Internal: validate conditions and start DiagnosticScope
    Internal->>Rest: GetPropertiesAsync(..., context)
    Rest->>Message: CreateGetPropertiesRequest(..., context)
    Rest->>Pipeline: ProcessMessageAsync(message, context)
    Pipeline->>Pipeline: run policies and retry loop
    Pipeline->>Transport: send attempt
    Transport-->>Pipeline: HTTP response
    Pipeline-->>Rest: Response or final exception
    Rest-->>Internal: raw Response
    Internal-->>Public: Response<BlobProperties>
    Public-->>App: result
```

### Step 1: public API

`BlobBaseClient.GetPropertiesAsync` is in [`BlobBaseClient.cs`](Azure.Storage.Blobs/src/BlobBaseClient.cs). It creates an internal `RequestContext` carrying the cancellation token and calls `GetPropertiesInternal`.

Public sync and async methods use the established Storage pattern:

```csharp
public virtual Response<T> Operation(...) =>
    OperationInternal(..., async: false, ...).EnsureCompleted();

public virtual async Task<Response<T>> OperationAsync(...) =>
    await OperationInternal(..., async: true, ...).ConfigureAwait(false);
```

### Step 2: convenience logic

`GetPropertiesInternal`:

- validates which request conditions are supported;
- begins method logging;
- creates `DiagnosticScope`;
- maps service-specific options, such as lease or encryption headers;
- calls the generated client;
- maps the raw `Response` to `BlobProperties`;
- records and rethrows failures through the correct diagnostic boundary.

Other convenience operations may add more behavior. An upload, for example, may:

- choose single-request or staged upload;
- calculate checksums;
- stream and encrypt content;
- enforce request conditions;
- report progress;
- perform parallel block requests;
- commit a block list.

### Step 3: generated request construction

The request builder is in [`BlobRestClient.RestClient.cs`](Azure.Storage.Blobs/src/Generated/BlobRestClient.RestClient.cs).

For properties it constructs approximately:

- method: `HEAD`
- endpoint: blob URI
- query: snapshot, version ID, and service timeout when supplied
- headers: `x-ms-version`, lease, encryption, conditions, and tag conditions
- classifier: operation-specific success status codes
- message: `Pipeline.CreateMessage(context, classifier)`

The generated operation in [`BlobRestClient.cs`](Azure.Storage.Blobs/src/Generated/BlobRestClient.cs) then calls the pipeline:

```csharp
using HttpMessage message = CreateGetPropertiesRequest(..., context);
return Pipeline.ProcessMessage(message, context);
```

or its async counterpart.

### Step 4: pipeline execution

The generated `ProcessMessage` helper:

- chooses the cancellation token from `RequestContext`;
- calls `HttpPipeline.Send` or `SendAsync`;
- returns the response if it is not classified as an error;
- throws `RequestFailedException` for the final error response unless `ErrorOptions.NoThrow` is requested internally/protocol-level.

The Storage version is in [`ClientPipelineExtensions.cs`](Azure.Storage.Blobs/src/Generated/Internal/ClientPipelineExtensions.cs).

## 6. Pipeline assembly

Storage supplies policy collections to Azure Core’s pipeline builder:

- Storage assembly: [`StorageClientOptions.cs`](Azure.Storage.Common/src/Shared/StorageClientOptions.cs)
- Azure Core assembly: [`HttpPipelineBuilder.cs`](../core/Azure.Core/src/Pipeline/HttpPipelineBuilder.cs)

The resulting policy order is approximately the following. It is important to distinguish the client library’s Storage policies from user-added policies.

```text
1. ReadClientRequestIdPolicy

2. Storage PerCall policies
   - StorageServerTimeoutPolicy
   - RangeHeaderPolicy
   - StorageClassifierPolicy
   - ExpectContinueOnThrottlePolicy, when default 100-continue behavior is used

3. User PerCall policies

4. ClientRequestIdPolicy

5. Core telemetry / User-Agent policy

6. RetryPolicy

   Repeated portion of the pipeline follows for every attempt:

   7. RedirectPolicy
   8. Storage PerRetry policies
      - StorageTelemetryPolicy
      - RangeHeaderPolicy
      - GeoRedundantReadPolicy, when configured
      - explicit Expect-100 policy, when configured
      - StorageRequestValidationPipelinePolicy
      - authentication policy
   9. User PerRetry policies
  10. LoggingPolicy, when enabled
  11. ResponseBodyPolicy
  12. RequestActivityPolicy
  13. User BeforeTransport policies
  14. HttpPipelineTransportPolicy
  15. actual HttpPipelineTransport
```

Policies added for only one request through `RequestContext` are spliced into the matching position. A request-level `PerCall` policy is inserted after the permanent/client-options `PerCall` policies and a request-level `PerRetry` policy after the permanent/client-options `PerRetry` policies.

### The pipeline is a chain, not a list of independent steps

A policy receives the current message and the remaining pipeline:

```csharp
public override async ValueTask ProcessAsync(
    HttpMessage message,
    ReadOnlyMemory<HttpPipelinePolicy> pipeline)
{
    // Mutate request before send.

    await ProcessNextAsync(message, pipeline).ConfigureAwait(false);

    // Inspect the response after the remainder completes.
}
```

For synchronous policies, `HttpPipelineSynchronousPolicy` provides `OnSendingRequest` and `OnReceivedResponse` hooks.

Because policies may execute code after `ProcessNext`, response callbacks unwind in reverse order.

### PerCall versus PerRetry

| Position | Execution |
|---|---|
| `PerCall` | Once for each REST `HttpMessage` |
| `PerRetry` | Once for the initial attempt and again for each retry |
| `BeforeTransport` | Immediately before the transport on every attempt |

A high-level SDK operation is not always one REST request. For example, uploading a large blob can create one `HttpMessage` per block and another for the commit. A `PerCall` policy therefore runs once for each REST request, not necessarily once per `UploadAsync` call.

## 7. Storage policies

### `StorageServerTimeoutPolicy`

[`StorageServerTimeoutPolicy.cs`](Azure.Storage.Common/src/Shared/StorageServerTimeoutPolicy.cs) reads an `HttpMessage` property and appends a `timeout` query parameter if a Storage service timeout scope is active.

It is exposed publicly through:

```csharp
using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))
{
    await service.GetPropertiesAsync();
}
```

The scope uses Azure Core’s `AsyncLocal` message-property mechanism and applies to requests executed within the scope.

This server timeout is not an enforced client-side deadline; the value is sent to Azure Storage for each request.

### `RangeHeaderPolicy`

[`RangeHeaderPolicy.cs`](Azure.Storage.Common/src/Shared/RangeHeaderPolicy.cs) converts the ordinary HTTP `Range` header to Storage’s `x-ms-range` header and removes the original.

It appears both per-call and per-retry. The operation is idempotent and the per-retry occurrence handles headers present on a retry attempt.

### `StorageClassifierPolicy`, `StorageResponseClassifier`, and operation classifiers

Generated REST methods know their operation’s accepted success status codes. For example, `GetProperties` accepts 200, while some operations accept 200 and 206 or 200 and 304.

The generated request builder supplies a `StatusCodeClassifier`. `StorageClassifierPolicy` wraps a non-Storage classifier in `StorageRetriableClassifier` so that operation-specific classification does not discard Storage retry rules.

This distinction matters because there are two independent questions:

1. **Is the response an error for this operation?**
2. **If it is an error, should the request be retried?**

Relevant files:

- [`StorageClassifierPolicy.cs`](Azure.Storage.Common/src/Shared/StorageClassifierPolicy.cs)
- [`StorageResponseClassifier.cs`](Azure.Storage.Common/src/Shared/StorageResponseClassifier.cs)
- [`StorageRetriableClassifier.cs`](Azure.Storage.Common/src/Shared/StorageRetriableClassifier.cs)

### `StorageTelemetryPolicy`

This policy adds Storage-specific feature markers to the user-agent value for supported features, including client-side encryption.

The general SDK/package/runtime user-agent is added earlier by Azure Core’s `TelemetryPolicy` in [`TelemetryPolicy.cs`](../core/Azure.Core/src/Pipeline/Internal/TelemetryPolicy.cs).

### `StorageRequestValidationPipelinePolicy`

[`StorageRequestValidationPipelinePolicy.cs`](Azure.Storage.Common/src/Shared/StorageRequestValidationPipelinePolicy.cs) verifies protocol details that should be consistent, including:

- echoed client request IDs;
- acknowledgement headers for structured-message uploads and downloads.

### `ExpectContinuePolicy` and `ExpectContinueOnThrottlePolicy`

These policies add `Expect: 100-continue` to requests with content.

The default behavior uses `ExpectContinueOnThrottlePolicy` with a one-minute recent-throttle window. A response with 429, 500, or 503 enables `100-continue` for subsequent eligible requests during that window.

Explicit behavior is configured through `BlobClientOptions.Request100ContinueOptions`:

- `Never`
- `Always`
- `Auto`

The Auto mode also supports a throttle interval and minimum content length.

This can avoid sending a large body when the service is likely to reject the request before reading it.

## 8. Authentication policies

### Shared Key

[`StorageSharedKeyPipelinePolicy.cs`](Azure.Storage.Common/src/Shared/StorageSharedKeyPipelinePolicy.cs) executes per retry attempt and:

1. Adds the current `x-ms-date`.
2. Reads request headers and URI parameters.
3. Builds the canonicalized header and resource string.
4. Computes the Storage HMAC-SHA256 signature.
5. Sets `Authorization: SharedKey account:signature`.

It is deliberately late in Storage’s `PerRetry` sequence because the signature depends on the final URI and Storage headers for that attempt.

However, a user policy added at `PerRetry` runs after the Storage authentication policy. A user policy that changes signed request data at that position can invalidate a Shared Key signature. Use `PerCall` before retry/authentication where appropriate, or sign only once the final request is known through a carefully designed custom policy.

### TokenCredential

[`StorageBearerTokenChallengeAuthorizationPolicy.cs`](Azure.Storage.Common/src/Shared/StorageBearerTokenChallengeAuthorizationPolicy.cs):

- authenticates with a `TokenCredential`;
- normally requests the Storage audience scope, `https://storage.azure.com/.default`;
- supplies the request’s client request ID for token correlation;
- can enable tenant discovery;
- handles a bearer challenge’s authorization URI and tenant;
- handles Continuous Access Evaluation claims challenges;
- refreshes authorization on challenge and retry behavior as needed.

Token authentication requires HTTPS when constructing standard Storage clients.

### `AzureSasCredential`

[`AzureSasCredentialSynchronousPolicy.cs`](Azure.Storage.Common/src/Shared/AzureSasCredentialSynchronousPolicy.cs) appends the signature query to the request. It stores the signature history on the message so a changed credential can replace the previous signature during the credential’s lifetime.

A SAS embedded directly in the URI is not an `AzureSasCredential` policy; the query is simply retained as part of each request URI.

## 9. Retry behavior

Storage initializes `ClientOptions.Retry.MaxRetries` to `Constants.MaxReliabilityRetries`. In this checkout that value is 5, so the default Storage setting is five retries after the initial attempt.

The retry infrastructure is Azure Core’s [`RetryPolicy.cs`](../core/Azure.Core/src/Pipeline/RetryPolicy.cs).

### Default settings

The relevant default values are in [`RetryOptions.cs`](../core/Azure.Core/src/RetryOptions.cs):

| Setting | Storage/default behavior |
|---|---:|
| `MaxRetries` | 5 for Storage clients |
| `Mode` | `Exponential` |
| `Delay` | 800 ms base delay |
| `MaxDelay` | 1 minute |
| `NetworkTimeout` | 100 seconds |

### Exponential delays

Azure Core uses a delay strategy with jitter. The exponential calculation starts near the configured base delay and doubles for subsequent retry attempts, capped at `MaxDelay` for the calculated delay.

A `Retry-After` response header takes precedence by selecting the greater of the service-requested interval and the calculated delay. For fixed retry mode, the configured fixed delay is used.

Relevant files:

- [`DelayStrategy.cs`](../core/Azure.Core/src/DelayStrategy.cs)
- [`ExponentialDelayStrategy.cs`](../core/Azure.Core/src/ExponentialDelayStrategy.cs)
- [`FixedDelayStrategy.cs`](../core/Azure.Core/src/FixedDelayStrategy.cs)

### What is retryable

Azure Core normally considers these statuses retryable:

- 408 Request Timeout
- 429 Too Many Requests
- 500 Internal Server Error
- 502 Bad Gateway
- 503 Service Unavailable
- 504 Gateway Timeout

It also retries selected I/O, connection, and non-user cancellation failures.

Storage additionally retries these service/copy-source error codes:

- `InternalError`
- `OperationTimedOut`
- `ServerBusy`

Cancellation requested by the caller’s `CancellationToken` is not retried.

### Multiple failures

If a single transport exception is final, it is rethrown directly. If several attempts produce exceptions and the retry loop exhausts them, Azure Core throws an `AggregateException` containing the attempt failures. A final HTTP service error is represented by `RequestFailedException` with the parsed Storage details.

### Request safety

The pipeline can retry all eligible REST messages. This assumes the service operation or the SDK’s implementation is safe to replay for the applicable operation semantics. Request conditions and idempotency headers should be used where the operation must not race with another writer.

## 10. Network timeout and response buffering

[`ResponseBodyPolicy.cs`](../core/Azure.Core/src/Pipeline/Internal/ResponseBodyPolicy.cs) applies `Retry.NetworkTimeout`.

The policy:

- creates a linked cancellation token for the network attempt;
- distinguishes caller cancellation from a configured timeout;
- buffers ordinary small/model responses;
- streams download responses when the generated/custom operation sets `message.BufferResponse = false`;
- wraps an unbuffered response stream with timeout behavior where needed.

Blob download protocol customizations set `BufferResponse = false` and return the response stream to the caller rather than buffering an entire blob. See [`BlobRestClient.cs`](Azure.Storage.Blobs/src/BlobRestClient.cs).

`Retry.NetworkTimeout` is not a single deadline for an entire multi-request upload or download. It applies to network work governed by the pipeline. Use caller cancellation if the overall operation must have an absolute deadline.

## 11. Geo-redundant read behavior

For services that expose `GeoRedundantSecondaryUri`, configure the secondary endpoint:

```csharp
BlobClientOptions options = new BlobClientOptions
{
    GeoRedundantSecondaryUri = new Uri(
        "https://account-secondary.blob.core.windows.net")
};
```

[`GeoRedundantReadPolicy.cs`](Azure.Storage.Common/src/Shared/GeoRedundantReadPolicy.cs) applies only to `GET` and `HEAD`.

The sequence is:

1. The initial request uses the primary URI.
2. On an eligible retry, the policy changes the request host to the secondary host.
3. If more retries occur, it alternates hosts.
4. A 404 from the secondary marks the resource as not yet replicated.
5. Once that flag is set, subsequent retries do not repeatedly use the secondary for that request.

Writes never use the secondary host.

The classifier also treats a 404 from the secondary as retryable so the request can return to the primary rather than permanently fail on a newly created, not-yet-replicated resource.

## 12. Transport

### Default transport

The transport abstraction is [`HttpPipelineTransport.cs`](../core/Azure.Core/src/Pipeline/HttpPipelineTransport.cs). On current .NET targets, the common default is `HttpClientTransport`; .NET Framework can use `HttpWebRequestTransport` depending on compatibility switches.

[`HttpClientTransport.cs`](../core/Azure.Core/src/Pipeline/HttpClientTransport.cs):

- translates the Azure Core request to `HttpRequestMessage`;
- uses `ResponseHeadersRead`;
- exposes response content as a stream;
- disables ordinary `HttpClient.Timeout` for the SDK-created client because Azure Core applies pipeline timeouts;
- normalizes transport exceptions into SDK exception types;
- allows a supplied `HttpClient`, handler, or factory.

### Custom transport configuration

A normal custom transport example is:

```csharp
SocketsHttpHandler handler = new SocketsHttpHandler
{
    UseProxy = true,
    Proxy = proxy
};

HttpClient httpClient = new HttpClient(handler)
{
    Timeout = Timeout.InfiniteTimeSpan
};

BlobClientOptions options = new BlobClientOptions
{
    Transport = new HttpClientTransport(httpClient)
};

BlobServiceClient client = new BlobServiceClient(
    serviceUri,
    credential,
    options);
```

Reasons to customize the transport include:

- proxy behavior;
- custom TLS/client-certificate setup;
- connection or socket configuration;
- testing with a mock/in-memory transport;
- specialized network routing.

A custom transport is generally expected to be reusable and thread-safe for the lifetime of the SDK clients using it.

## 13. ClientOptions and Storage-specific options

All Storage options derive from Azure Core `ClientOptions`.

See [`ClientOptions.cs`](../core/Azure.Core/src/ClientOptions.cs).

The common configurable areas are:

```csharp
BlobClientOptions options = new BlobClientOptions(
    BlobClientOptions.ServiceVersion.V2026_10_06);

// Azure.Core retry behavior
options.Retry.Mode = RetryMode.Exponential;
options.Retry.MaxRetries = 5;
options.Retry.Delay = TimeSpan.FromSeconds(1);
options.Retry.MaxDelay = TimeSpan.FromMinutes(1);
options.Retry.NetworkTimeout = TimeSpan.FromSeconds(100);

// Azure.Core transport
options.Transport = customTransport;

// Azure.Core diagnostics
options.Diagnostics.ApplicationId = "storage-api";
options.Diagnostics.IsLoggingEnabled = true;
options.Diagnostics.IsDistributedTracingEnabled = true;
options.Diagnostics.IsLoggingContentEnabled = false;

// Storage/Blob behavior
options.GeoRedundantSecondaryUri = secondaryUri;
options.Request100ContinueOptions = new Request100ContinueOptions
{
    Mode = Request100ContinueMode.Auto
};
options.TrimBlobNameSlashes = true;
```

### Blob-specific examples

[`BlobClientOptions.cs`](Azure.Storage.Blobs/src/BlobClientOptions.cs) exposes Blob-related options including:

- `Version`
- `CustomerProvidedKey`
- `EncryptionScope`
- `GeoRedundantSecondaryUri`
- `TransferValidation`
- `TrimBlobNameSlashes`
- `Request100ContinueOptions`
- `Audience`
- `EnableTenantDiscovery`
- client-side encryption internals

The options class also adds Storage-specific safe-to-log header and query parameter names to the diagnostics allowlists.

### Queue-specific examples

[`QueueClientOptions.cs`](Azure.Storage.Queues/src/QueueClientOptions.cs) includes:

- queue service version;
- geo-redundant secondary URI;
- message encoding;
- message decode-failure event;
- audience and tenant discovery;
- common retry, transport, policy, and diagnostics options.

### File Shares-specific examples

[`ShareClientOptions.cs`](Azure.Storage.Files.Shares/src/ShareClientOptions.cs) includes:

- share service version;
- transfer validation;
- trailing-dot handling;
- source trailing-dot handling;
- share token intent for token authentication;
- audience;
- common pipeline options.

## 14. Configuring diagnostics

### Pipeline logging

Azure Core’s [`LoggingPolicy.cs`](../core/Azure.Core/src/Pipeline/Internal/LoggingPolicy.cs) logs requests, responses, durations, exceptions, and optionally body content through `AzureCoreEventSource`.

Default diagnostics logging options are in [`DiagnosticsOptions.cs`](../core/Azure.Core/src/DiagnosticsOptions.cs):

- `IsLoggingEnabled = true`
- `IsLoggingContentEnabled = false`
- `LoggedContentSizeLimit = 4096`
- distributed tracing enabled unless disabled by configuration/environment
- telemetry enabled unless disabled by configuration/environment

Enabling logging in options creates the logging policy. The EventSource still requires a listener to receive events.

```csharp
options.Diagnostics.IsLoggingEnabled = true;
options.Diagnostics.IsLoggingContentEnabled = false;
options.Diagnostics.LoggedContentSizeLimit = 4 * 1024;
```

Do not casually enable body logging for production Storage traffic. Blob and queue payloads can contain sensitive data.

### Header and query sanitization

The pipeline uses a message sanitizer. Headers and query parameters not present in the allowlist are redacted in logs. Storage options append their known non-sensitive diagnostic names.

If adding a custom non-sensitive diagnostic value, it can be added before client construction:

```csharp
options.Diagnostics.LoggedHeaderNames.Add("x-my-safe-header");
options.Diagnostics.LoggedQueryParameters.Add("safe-query-name");
```

Avoid allowlisting secrets or SAS components.

### Distributed tracing

Two kinds of activities are involved:

1. A client operation `DiagnosticScope`, such as the `BlobClient` operation.
2. An HTTP request activity from [`RequestActivityPolicy.cs`](../core/Azure.Core/src/Pipeline/Internal/RequestActivityPolicy.cs).

The HTTP activity:

- records method and sanitized URL;
- records retry count;
- records client and service request IDs;
- records response status;
- injects `traceparent`/`tracestate` where an active W3C activity exists.

```csharp
options.Diagnostics.IsDistributedTracingEnabled = true;
```

An OpenTelemetry, Application Insights, or `System.Diagnostics` listener still needs to observe the produced activities.

### Operation logging

The Storage convenience layer calls helpers in [`LoggingExtensions.cs`](Azure.Storage.Common/src/Shared/LoggingExtensions.cs) to bracket methods and log entry, exit, arguments, and exceptions. This complements the lower-level Azure Core HTTP EventSource logging.

## 15. Adding custom policies

Policies can be attached for the lifetime of all clients built from an options object:

```csharp
BlobClientOptions options = new BlobClientOptions();

options.AddPolicy(
    myOperationPolicy,
    HttpPipelinePosition.PerCall);

options.AddPolicy(
    myRetryAwarePolicy,
    HttpPipelinePosition.PerRetry);

options.AddPolicy(
    myFinalInspectionPolicy,
    HttpPipelinePosition.BeforeTransport);
```

The public configuration API is `ClientOptions.AddPolicy` in [`ClientOptions.cs`](../core/Azure.Core/src/ClientOptions.cs).

### Position guidance

- Use `PerCall` for data that is stable for all attempts and operation-level observation.
- Use `PerRetry` for behavior that must execute on every attempt or react to each response.
- Use `BeforeTransport` to inspect the near-final request before network I/O.

A policy may be shared by multiple clients and threads. Mutable policy instance state must be synchronized or otherwise thread-safe.

### Per-request policies

[`RequestContext.cs`](../core/Azure.Core/src/RequestContext.cs) can attach policies, classifiers, cancellation, and error handling to a single request:

```csharp
RequestContext context = new RequestContext
{
    CancellationToken = cancellationToken
};

context.AddPolicy(policy, HttpPipelinePosition.PerRetry);
context.AddClassifier(404, isError: false);
```

`HttpMessage.ApplyRequestContext` in [`HttpMessage.cs`](../core/Azure.Core/src/HttpMessage.cs):

- freezes the context after use;
- attaches request-level policies;
- combines request-level status classifications with the operation classifier.

In this Storage package, generated protocol methods consume `RequestContext` internally. Most application-facing convenience APIs expose typed per-operation option objects plus a `CancellationToken` instead of exposing the protocol-level `RequestContext` directly.

## 16. Per-operation options

Client options configure every pipeline built from that options object. Operation option models configure one high-level SDK call.

For example, [`BlobUploadOptions.cs`](Azure.Storage.Blobs/src/Models/BlobUploadOptions.cs) controls an upload’s:

- metadata;
- tags;
- standard HTTP headers;
- request conditions;
- progress handler;
- access tier;
- transfer concurrency and sizes;
- immutability policy and legal hold;
- transfer-checksum override.

```csharp
BlobUploadOptions uploadOptions = new BlobUploadOptions
{
    Metadata = new Dictionary<string, string>
    {
        ["category"] = "invoice"
    },
    Conditions = new BlobRequestConditions
    {
        IfNoneMatch = ETag.All
    },
    ProgressHandler = new Progress<long>(
        bytes => Console.WriteLine($"Uploaded {bytes} bytes")),
    TransferOptions = new StorageTransferOptions
    {
        InitialTransferSize = 8 * 1024 * 1024,
        MaximumTransferSize = 16 * 1024 * 1024,
        MaximumConcurrency = 8
    }
};

Response<BlobContentInfo> response = await blob.UploadAsync(
    stream,
    uploadOptions,
    cancellationToken);
```

`StorageTransferOptions` is in [`StorageTransferOptions.cs`](Azure.Storage.Common/src/StorageTransferOptions.cs).

Large Blob uploads use [`PartitionedUploader.cs`](Azure.Storage.Common/src/Shared/PartitionedUploader.cs) behavior. The blob package wires it to single upload, stage-block, and commit-block-list operations in [`BlockBlobClient.cs`](Azure.Storage.Blobs/src/BlockBlobClient.cs).

## 17. Three different timeout concepts

It is useful to separate these concepts:

### 1. `Retry.NetworkTimeout`

Client-side timeout for network operations handled by the pipeline:

```csharp
options.Retry.NetworkTimeout = TimeSpan.FromSeconds(100);
```

This is recreated for each retry attempt. A failure caused by it may be retried if retries remain and the caller did not cancel.

### 2. `CancellationToken`

Application-provided cancellation:

```csharp
await blob.DownloadToAsync(path, cancellationToken);
```

Use a cancellation token with a deadline when the entire high-level operation must stop. Caller cancellation is not retried.

### 3. Storage service timeout

A value sent to the service as a `timeout` query parameter:

```csharp
using (StorageExtensions.CreateServiceTimeoutScope(TimeSpan.FromSeconds(30)))
{
    await service.GetPropertiesAsync();
}
```

This is guidance for the Azure Storage service and is not a local hard deadline.

## 18. Error handling and response details

A final unsuccessful HTTP response normally becomes `RequestFailedException`.

```csharp
try
{
    Response<BlobProperties> response = await blob.GetPropertiesAsync();
    Console.WriteLine(response.Value.ContentLength);
}
catch (RequestFailedException ex)
{
    Console.WriteLine($"Status: {ex.Status}");
    Console.WriteLine($"ErrorCode: {ex.ErrorCode}");
    Console.WriteLine($"RequestId: {ex.GetRawResponse()?.ClientRequestId}");
    throw;
}
```

Storage’s parser in [`StorageRequestFailedDetailsParser.cs`](Azure.Storage.Common/src/Shared/StorageRequestFailedDetailsParser.cs):

- reads XML Storage error bodies;
- reads JSON Storage error bodies;
- falls back to `x-ms-error-code` when there is no body;
- preserves the raw response and additional error data.

Operation-specific helper methods may intentionally classify expected outcomes differently. For example, `CreateIfNotExists`-style methods suppress noise for some expected conflict conditions.

## 19. Full configuration example

```csharp
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Identity;
using Azure.Storage.Blobs;

BlobClientOptions options = new BlobClientOptions(
    BlobClientOptions.ServiceVersion.V2026_10_06);

options.Retry.Mode = RetryMode.Exponential;
options.Retry.MaxRetries = 5;
options.Retry.Delay = TimeSpan.FromSeconds(1);
options.Retry.MaxDelay = TimeSpan.FromSeconds(30);
options.Retry.NetworkTimeout = TimeSpan.FromSeconds(100);

options.Diagnostics.ApplicationId = "inventory-api";
options.Diagnostics.IsLoggingEnabled = true;
options.Diagnostics.IsDistributedTracingEnabled = true;
options.Diagnostics.IsLoggingContentEnabled = false;

options.GeoRedundantSecondaryUri = new Uri(
    "https://account-secondary.blob.core.windows.net");

options.Request100ContinueOptions = new Request100ContinueOptions
{
    Mode = Request100ContinueMode.Auto,
    AutoInterval = TimeSpan.FromMinutes(1),
    ContentLengthThreshold = 1_000_000
};

// The policy object must be safe for concurrent requests.
options.AddPolicy(requestAuditPolicy, HttpPipelinePosition.BeforeTransport);

BlobServiceClient service = new BlobServiceClient(
    new Uri("https://account.blob.core.windows.net"),
    new DefaultAzureCredential(),
    options);

BlobContainerClient container = service.GetBlobContainerClient("documents");
BlobClient blob = container.GetBlobClient("report.pdf");

using CancellationTokenSource cts = new CancellationTokenSource(
    TimeSpan.FromMinutes(5));

await blob.UploadAsync(
    File.OpenRead("report.pdf"),
    new BlobUploadOptions
    {
        Conditions = new BlobRequestConditions
        {
            IfNoneMatch = ETag.All
        },
        TransferOptions = new StorageTransferOptions
        {
            MaximumTransferSize = 16 * 1024 * 1024,
            MaximumConcurrency = 8
        }
    },
    cts.Token);
```

In this example:

- all generated child clients reuse the same pipeline;
- the initial requests use the primary Blob endpoint;
- eligible `GET`/`HEAD` retries may use the secondary endpoint;
- upload `PUT` requests always use the primary endpoint;
- retries, network timeout, diagnostics, and policies apply to every generated REST request;
- the cancellation token applies to the whole high-level upload;
- `BlobUploadOptions` controls this upload only;
- `BlobClientOptions` configured the client-wide pipeline before construction.

## 20. Recommended source-reading order

For a focused walkthrough, read these in order:

1. [`BlobClientOptions.cs`](Azure.Storage.Blobs/src/BlobClientOptions.cs) — public client-wide configuration.
2. [`BlobServiceClient.cs`](Azure.Storage.Blobs/src/BlobServiceClient.cs) — connection/credential construction and pipeline reuse.
3. [`BlobBaseClient.cs`](Azure.Storage.Blobs/src/BlobBaseClient.cs) — a representative convenience operation.
4. [`Generated/BlobRestClient.RestClient.cs`](Azure.Storage.Blobs/src/Generated/BlobRestClient.RestClient.cs) — HTTP request construction.
5. [`Generated/BlobRestClient.cs`](Azure.Storage.Blobs/src/Generated/BlobRestClient.cs) — generated execution and diagnostics.
6. [`StorageClientOptions.cs`](Azure.Storage.Common/src/Shared/StorageClientOptions.cs) — Storage policy assembly and authentication selection.
7. [`HttpPipelineBuilder.cs`](../core/Azure.Core/src/Pipeline/HttpPipelineBuilder.cs) — complete Azure Core policy order.
8. [`HttpPipeline.cs`](../core/Azure.Core/src/Pipeline/HttpPipeline.cs) — policy execution and request-level policy insertion.
9. [`RetryPolicy.cs`](../core/Azure.Core/src/Pipeline/RetryPolicy.cs) — retries, delays, and final exceptions.
10. [`HttpClientTransport.cs`](../core/Azure.Core/src/Pipeline/HttpClientTransport.cs) — final network I/O.

## 21. Practical guidelines

1. **Reuse client instances.** The clients are designed for concurrent reuse and already share optimized transport/pipeline state.
2. **Configure options before construction.** Existing clients have already captured and built their pipeline.
3. **Use operation option models for operation data.** Metadata, request conditions, progress, and transfer sizes belong on the operation call.
4. **Use client options for cross-request behavior.** Retry, transport, diagnostics, service version, geo-redundancy, and authentication behavior belong on the client options.
5. **Treat custom policies as shared, concurrent objects.** Avoid unsynchronized mutable state.
6. **Be cautious with `PerRetry` request mutation.** Authentication may run before a user-added `PerRetry` policy, especially with Shared Key signatures.
7. **Use `BeforeTransport` to inspect final requests.** Do not expose authorization, SAS signatures, or bodies in custom diagnostics.
8. **Use `NetworkTimeout` plus caller cancellation deliberately.** One controls individual network operations; the other can bound the whole high-level transfer.
9. **Do not enable payload logging by default.** Storage bodies and response content can contain confidential data.
10. **Do not edit generated code.** Modify protocol specifications or use established partial/customization mechanisms.
11. **Remember retry boundaries for large operations.** A single Blob upload may create many independent REST requests, each with its own pipeline invocation and retries.
12. **Use request conditions for race-sensitive writes.** They make ETag/lease semantics explicit and reduce accidental overwrite risk.
