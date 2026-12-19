# Token credentials: Azure Storage vs. Cosmos V4

> **Purpose:** Compare how Azure Storage and the current native-backed Cosmos V4 client accept and use `TokenCredential`, with emphasis on option placement, scope/audience selection, token acquisition, caching, cancellation, challenge behavior, transport ownership, and runtime identity isolation.
>
> **Current Cosmos V4 status:** The public `CosmosClient` constructor accepts `TokenCredential`; `CosmosClient.CreateAsync` remains available for eager initialization. The native driver requests a token through a purpose-built FFI callback implemented by `NativeTokenProvider`. This is not an Azure.Core bearer-token `HttpPipelinePolicy`, and the current contract does not demonstrate Continuous Access Evaluation/claims-challenge support.

## 1. One-sentence distinction

**Storage creates a managed bearer-token pipeline policy that authorizes managed `HttpMessage` attempts; Cosmos passes the credential to a native account/driver and lets Rust request tokens from managed code through a bounded FFI callback.**

## 2. At-a-glance comparison

| Area | Azure Storage | Cosmos V4 | Consequence |
|---|---|---|---|
| Credential type | Azure.Core `TokenCredential` | Azure.Core `TokenCredential` | Both can use `DefaultAzureCredential`, `ManagedIdentityCredential`, or another Azure.Core credential. |
| Identity-chain options | `DefaultAzureCredentialOptions`, passed when creating the credential | The same `DefaultAzureCredentialOptions` | Identity acquisition is independent of the Storage/Cosmos client options type. |
| Service client entry point | `BlobServiceClient(endpoint, credential, BlobClientOptions)` | `new CosmosClient(endpoint, credential, options)` | Both offer constructors; Cosmos defers account setup to the first service operation. |
| Service token-audience options | `BlobClientOptions.Audience` | No public audience option on `CosmosClientOptions` | Storage selects the managed scope; Cosmos receives the scope requested by the native driver. |
| Tenant discovery option | `BlobClientOptions.EnableTenantDiscovery` | No equivalent public client option | Storage supports managed bearer challenges that can discover tenant/resource information. |
| Token-acquisition owner | Managed `StorageBearerTokenChallengeAuthorizationPolicy` | Managed callback bridge `NativeTokenProvider`, invoked by the native driver | Both eventually call `TokenCredential`, but at different runtime boundaries. |
| Token cache owner | Azure.Core token cache in the managed auth policy | Native driver/account authentication state | Cache behavior is managed in Storage and native in Cosmos. |
| Scope input | Constructed from `BlobAudience` and converted to `/.default` | Scope bytes are supplied by Rust in a token callback request | The .NET Cosmos bridge does not currently hardcode a Cosmos scope. |
| Authorization header construction | Managed Storage policy adds `Authorization: Bearer ...` to each HTTP attempt | Rust owns the native request and authorization header | A Storage custom transport/policy can observe the managed header; Cosmos has no equivalent public per-attempt HTTP hook. |
| Challenge handling | Storage handles bearer challenge, tenant discovery, resource/audience changes, and CAE claims | Current callback carries request ID, scope, token, expiry, and error | No equivalent CAE claims-challenge path is demonstrated in the current V4 bridge. |
| Credential callback threading | Runs inside the managed pipeline invocation | Native thread copies request data and launches managed async acquisition off-thread | Cosmos avoids running arbitrary credential code inline on the native callback thread. |
| Token acquisition timeout | Primarily controlled through credential/pipeline behavior and operation cancellation | Explicit one-minute bounded callback reply in `NativeTokenProvider.RespondAsync` | Cosmos bounds the FFI reply even if a credential ignores cancellation. |
| Operation cancellation | Caller cancellation flows through managed pipeline and token acquisition | Public Cosmos cancellation controls admission/wait; callback shutdown has separate cancellation; admitted native work can continue | Cancellation semantics are not identical across the SDKs. |
| Runtime/authentication isolation | One credential is held by each Storage client/pipeline | Clients on one `CosmosRuntime` may share native caches, including authentication state | Cosmos callers should use separate runtimes for identity isolation. |
| Management-operation authorization | Token credential is used for Blob data-plane operations according to RBAC | Token client supports item/data operations and supported reads; SQL data-plane management writes still require account-key auth in the current implementation | Token support does not imply that every Cosmos operation accepts token auth today. |

## 3. Two different kinds of “options”

It is important to separate these two configuration layers.

### 3.1 Credential options

Credential options configure identity acquisition and are the same basic concept for both SDKs:

```csharp
DefaultAzureCredentialOptions credentialOptions = new DefaultAzureCredentialOptions
{
    ExcludeInteractiveBrowserCredential = true
};

TokenCredential credential =
    new DefaultAzureCredential(credentialOptions);
```

Other examples:

```csharp
TokenCredential managedIdentity =
    new ManagedIdentityCredential();
```

```csharp
TokenCredential userAssignedManagedIdentity =
    new ManagedIdentityCredential(
        ManagedIdentityId.FromUserAssignedClientId(clientId));
```

These options control how the application obtains an access token. They do not configure Storage retry, Cosmos native routing, or either service's HTTP transport.

### 3.2 Service client options

Service client options configure the SDK after a credential has been selected.

Storage:

```csharp
BlobClientOptions blobOptions = new BlobClientOptions();
```

Cosmos V4:

```csharp
CosmosClientOptions cosmosOptions = new CosmosClientOptions();
```

The token-related members exposed by each service options type are different because their authentication implementation boundaries are different.

## 4. Storage token credential flow

### 4.1 Basic construction

```csharp
using Azure.Core;
using Azure.Identity;
using Azure.Storage.Blobs;

TokenCredential credential = new DefaultAzureCredential();

BlobClientOptions options = new BlobClientOptions();

BlobServiceClient service = new BlobServiceClient(
    new Uri("https://account.blob.core.windows.net/"),
    credential,
    options);
```

Token authentication requires HTTPS.

The identity must have suitable Storage Blob data-plane RBAC permissions. Azure subscription/resource `Contributor` alone is not equivalent to Storage data access.

### 4.2 Audience option

The default audience is equivalent to the Storage resource audience:

```text
https://storage.azure.com
```

and is converted to a default scope:

```text
https://storage.azure.com/.default
```

Use the default explicitly:

```csharp
BlobClientOptions options = new BlobClientOptions
{
    Audience = BlobAudience.DefaultAudience
};
```

Use an account-specific audience when required:

```csharp
BlobClientOptions options = new BlobClientOptions
{
    Audience = BlobAudience.CreateBlobServiceAccountAudience("account")
};
```

A custom audience is also possible through the `BlobAudience` value type:

```csharp
BlobClientOptions options = new BlobClientOptions
{
    Audience = new BlobAudience("https://custom-resource.example")
};
```

### 4.3 Tenant discovery

```csharp
BlobClientOptions options = new BlobClientOptions
{
    Audience = BlobAudience.DefaultAudience,
    EnableTenantDiscovery = true
};
```

When tenant discovery is enabled, the Storage bearer policy can initially defer authorization and use the service's bearer challenge to identify the tenant and resource scope.

This option affects the managed authentication policy. It is not a generic `TokenCredential` option.

### 4.4 Managed pipeline behavior

At client construction, `BlobServiceClient` selects an authorization policy:

```csharp
credential.AsPolicy(
    options?.Audience?.ToString() is { Length: > 0 }
        ? options.Audience.Value.CreateDefaultScope()
        : BlobAudience.DefaultAudience.CreateDefaultScope(),
    options)
```

`StorageClientOptions.AsPolicy` creates:

```csharp
new StorageBearerTokenChallengeAuthorizationPolicy(
    credential,
    scope,
    options is ISupportsTenantIdChallenges
    {
        EnableTenantDiscovery: true
    })
```

The policy eventually creates a `TokenRequestContext` and calls the credential through Azure.Core. On the request it sets:

```http
Authorization: Bearer <token>
```

The policy participates in the same managed pipeline as retry, diagnostics, logging, custom policies, and the terminal transport.

### 4.5 Storage flow

```text
BlobClientOptions
    -> Audience + EnableTenantDiscovery
    -> StorageBearerTokenChallengeAuthorizationPolicy
    -> Azure.Core token cache
    -> TokenCredential.GetTokenAsync(TokenRequestContext)
    -> Authorization header on HttpMessage
    -> RetryPolicy / other policies
    -> HttpPipelineTransport
```

Because this is a managed `HttpPipelinePolicy`, customer pipeline policies and a custom transport exist around the same request abstraction.

## 5. Cosmos V4 token credential flow

### 5.1 Basic construction

```csharp
using Azure.Core;
using Azure.Data.Cosmos;
using Azure.Identity;

TokenCredential credential = new DefaultAzureCredential();

CosmosClientOptions options = new CosmosClientOptions
{
    Operation = new CosmosOperationOptions
    {
        EndToEndTimeout = TimeSpan.FromSeconds(10),
        ThrottlingRetry = new CosmosThrottlingRetryOptions
        {
            MaxRetryCount = 3,
            MaxRetryWaitTime = TimeSpan.FromSeconds(5)
        }
    },
    DiagnosticsVerbosity = CosmosDiagnosticsVerbosity.Detailed
};

using CosmosClient client = new CosmosClient(
    new Uri("https://account.documents.azure.com/"),
    credential,
    options);
```

The current `CosmosClientOptions` has no token-specific `Audience` or `EnableTenantDiscovery` property. Its operation, routing, runtime, and diagnostics options affect the native logical-operation path; token acquisition is wired separately through the `TokenCredential` constructor argument.

### 5.2 Native scope request

The native driver decides the scope it needs and calls managed code through an FFI callback. The callback request contains:

```text
request id
scope bytes
scope length
```

Managed `NativeTokenProvider` creates the Azure.Core request:

```csharp
AccessToken accessToken =
    await credential.GetTokenAsync(
        new TokenRequestContext(new[] { nativeRequestedScope }),
        cancellationToken);
```

It returns:

```text
request id
status
token bytes
token expiration (Unix seconds)
error bytes, if any
```

back to the native driver using `cosmos_token_request_complete`.

No managed Cosmos source currently constructs or hardcodes a Cosmos scope string. Scope selection is delegated to Rust.

### 5.3 Callback and threading boundary

The native-to-managed token callback intentionally does not execute arbitrary credential code inline on the native thread.

```csharp
[UnmanagedCallersOnly]
private static unsafe int GetToken(
    nint cookie,
    NativeTokenAbi.Request* request)
{
    // Copy scope from borrowed native memory.
    // Schedule RespondAsync and return to native immediately.
}
```

The asynchronous continuation then performs:

```csharp
await Task.CompletedTask
    .ConfigureAwait(ConfigureAwaitOptions.ForceYielding);

token.ThrowIfCancellationRequested();

AccessToken result = await credential.GetTokenAsync(
    new TokenRequestContext(new[] { scope }),
    token).ConfigureAwait(false);
```

This preserves a narrow FFI contract without calling general managed middleware from the native request thread.

### 5.4 Reply timeout and credential failures

Token acquisition is bounded by a one-minute managed wait:

```csharp
AccessToken result = await acquisition.WaitAsync(
    TimeSpan.FromMinutes(1),
    _clock,
    _stopping);
```

Failure behavior includes:

- timeout -> an error reply is sent to Rust;
- provider shutdown -> cancellation error reply;
- credential exception -> generic “Token acquisition failed” text;
- missing token -> failure;
- late credential completion -> result is observed, token buffers are disposed/zeroed, and the request is not replied to twice.

Sensitive credential exception details are intentionally not copied into the native error.

### 5.5 Cosmos V4 flow

```text
new CosmosClient(endpoint, credential, options)
    -> first service operation
    -> NativeCosmosClient construction
    -> cosmos_account_ref_with_credential
    -> native provider callbacks registered

Rust needs token
    -> FFI GetToken(requestId, scope)
    -> NativeTokenProvider.RespondAsync
    -> TokenCredential.GetTokenAsync(TokenRequestContext(scope))
    -> cosmos_token_request_complete(requestId, token, expiry/error)
    -> Rust owns Authorization header and physical request
```

### 5.6 Token caching and renewal

The native driver requests tokens as needed through the callback. Native driver/account state owns token caching and renewal decisions.

The managed bridge processes one request at a time but does not own the driver's cache policy. A subsequent native request for the same or another scope can result in another credential call, according to native state and expiry.

### 5.7 Cosmos operation option separation

Token options are not mixed into `CosmosOperationOptions`.

For example, this configures native retry/routing behavior, not token acquisition:

```csharp
CosmosClientOptions options = new CosmosClientOptions
{
    Operation = new CosmosOperationOptions
    {
        EndToEndTimeout = TimeSpan.FromSeconds(8),
        ConsistencyStrategy = CosmosReadConsistencyStrategy.Session,
        ThrottlingRetry = new CosmosThrottlingRetryOptions
        {
            MaxRetryCount = 3,
            MaxRetryWaitTime = TimeSpan.FromSeconds(4)
        }
    }
};
```

A caller supplies the credential separately:

```csharp
using CosmosClient client = new CosmosClient(
    endpoint,
    credential,
    options);
```

## 6. Construction and override examples

### 6.1 Storage: token plus custom audience and tenant discovery

```csharp
TokenCredential credential =
    new DefaultAzureCredential();

BlobClientOptions options = new BlobClientOptions
{
    Audience = BlobAudience.CreateBlobServiceAccountAudience(
        "account"),
    EnableTenantDiscovery = true
};

BlobServiceClient service = new BlobServiceClient(
    new Uri("https://account.blob.core.windows.net/"),
    credential,
    options);
```

### 6.2 Cosmos V4: token plus native client options

```csharp
TokenCredential credential =
    new DefaultAzureCredential();

CosmosClientOptions options = new CosmosClientOptions
{
    Routing = CosmosRoutingStrategy.PreferredRegions("eastus"),
    Operation = new CosmosOperationOptions
    {
        ConsistencyStrategy = CosmosReadConsistencyStrategy.Session,
        EndToEndTimeout = TimeSpan.FromSeconds(8),
        ThrottlingRetry = new CosmosThrottlingRetryOptions
        {
            MaxRetryCount = 3,
            MaxRetryWaitTime = TimeSpan.FromSeconds(4)
        }
    },
    DiagnosticsVerbosity = CosmosDiagnosticsVerbosity.Detailed
};

using CosmosClient client = new CosmosClient(
    new Uri("https://account.documents.azure.com/"),
    credential,
    options);
```

There is no current Cosmos equivalent of:

```csharp
options.Audience = ...;
options.EnableTenantDiscovery = true;
```

The native driver is responsible for selecting the scope supplied to the callback.

## 7. Cancellation comparison

### Storage

```csharp
await blobClient.GetPropertiesAsync(
    cancellationToken: cancellationToken);
```

The token flows through the Azure.Core request pipeline. Caller cancellation reaches request processing, token acquisition, retry, and transport work.

### Cosmos V4

Optional eager initialization:

```csharp
using CosmosClient client = await CosmosClient.CreateAsync(
    endpoint,
    credential,
    options,
    cancellationToken);
```

Point operation:

```csharp
CosmosItemResponse response = await container.ReadItemAsync(
    itemId,
    partitionKey,
    cancellationToken: cancellationToken);
```

Public cancellation can:

- prevent operation admission;
- stop waiting for a result;
- bound feed/page waits;
- bound the caller's wait for account bootstrap on first use or during eager initialization;
- cancel a token callback during provider shutdown or timeout handling.

Cancellation does **not** mean that an already admitted native write is guaranteed to be aborted. Cosmos code and tests preserve late-result observation and warn that a canceled write may already have completed.

## 8. Token-related diagnostics and sensitive data

### Storage

Azure.Core logging policy and tracing can observe managed request metadata. The Storage options configure which headers and query values are safe to log, while authentication credentials and SAS/query secrets remain sanitized.

Payload logging should remain disabled by default.

### Cosmos V4

The token bridge deliberately avoids exposing token material and credential exception details in diagnostics.

`NativeTokenProvider`:

- copies the native-requested scope;
- obtains an access token;
- returns token and expiry only through the completion ABI;
- zeros managed token bytes after Rust copies the reply;
- returns generic failure text;
- does not put raw credential exceptions in diagnostics.

Cosmos operation diagnostics expose service and attempt metadata, not token bytes:

- endpoint and region;
- HTTP/substatus;
- latency;
- request charge;
- attempt count;
- service headers;
- copied diagnostic JSON.

## 9. Runtime and identity isolation

Storage normally uses the options and credential to build a managed client pipeline. Cosmos can share a native runtime across clients.

```csharp
CosmosRuntime runtime = new CosmosRuntime(
    new CosmosRuntimeOptions
    {
        ApplicationId = "orders-worker"
    });

CosmosClientOptions options = new CosmosClientOptions
{
    Runtime = runtime
};

using CosmosClient client = new CosmosClient(
    endpoint,
    credential,
    options);
```

The runtime documentation states that clients targeting one account on the same runtime can share native caches, including authentication state. Use separate runtimes when identities must be isolated.

In particular:

```csharp
using CosmosRuntime tenantA = new CosmosRuntime();
using CosmosRuntime tenantB = new CosmosRuntime();
```

and attach clients using different credentials to those separate runtimes when shared native authentication state would be undesirable.

## 10. Current credential limitations

### Storage

Current managed token behavior includes:

- default or custom Storage audience;
- optional tenant discovery;
- Azure.Core token cache;
- retry-aware managed bearer policy;
- CAE claims challenges;
- per-attempt pipeline interception/diagnostics around the managed request.

### Cosmos V4

Current behavior includes:

- account-key or `TokenCredential` authentication;
- native scope request through FFI;
- managed async `TokenCredential.GetTokenAsync` bridge;
- one-minute reply timeout;
- token expiry transfer;
- provider shutdown cancellation;
- generic/redacted failure replies;
- native token cache/renewal decisions.

Current gaps or boundaries:

- no public audience option;
- no public tenant-discovery option;
- no demonstrated CAE claims-challenge input;
- no managed per-attempt bearer policy;
- no public custom HTTP transport;
- some data-plane management writes still require an account key;
- managed cancellation is not a guarantee of native operation abort;
- scope selection is currently delegated to Rust and may need explicit public documentation as the ABI/API matures.

## 11. Why the options are not equivalent

```csharp
BlobClientOptions options = new BlobClientOptions
{
    Audience = BlobAudience.DefaultAudience,
    EnableTenantDiscovery = true
};
```

belongs in Storage because the managed bearer policy chooses and uses the token scope.

```csharp
CosmosClientOptions options = new CosmosClientOptions
{
    Operation = new CosmosOperationOptions
    {
        EndToEndTimeout = TimeSpan.FromSeconds(8)
    },
    DiagnosticsVerbosity = CosmosDiagnosticsVerbosity.Detailed
};
```

does not contain token-audience options because the native driver owns that part of the authentication lifecycle and invokes the managed credential callback only when it has a scope to satisfy.

This is why deriving `CosmosClientOptions` from `ClientOptions` would not automatically make authentication more standard. The important behavior is not the base class; it is where scope selection, token caching, challenge processing, header placement, and transport execution happen.

## 12. Concise design guidance

1. Keep credential-chain configuration on `TokenCredential` or `DefaultAzureCredentialOptions`.
2. Keep Storage audience/tenant-discovery configuration on `BlobClientOptions`.
3. Keep current Cosmos token scope selection in the native driver, unless API review requires an explicit audience override.
4. Keep the Cosmos FFI callback narrow: request ID, scope, token/expiry, and generic error.
5. Do not expose raw token or credential exceptions in diagnostics.
6. Do not imply that a Cosmos callback is an Azure.Core per-attempt `HttpPipelinePolicy`.
7. Use separate `CosmosRuntime` instances where identity isolation matters.
8. Document that Cosmos cancellation can stop the managed wait without rolling back an admitted native write.
9. If CAE or custom claims input becomes required, add a deliberate ABI contract rather than inferring support from token renewal.

## 13. Relevant source locations

### Storage

- `sdk/storage/Azure.Storage.Blobs/src/BlobServiceClient.cs`
- `sdk/storage/Azure.Storage.Blobs/src/BlobClientOptions.cs`
- `sdk/storage/Azure.Storage.Blobs/src/Models/BlobAudience.cs`
- `sdk/storage/Azure.Storage.Common/src/Shared/StorageClientOptions.cs`
- `sdk/storage/Azure.Storage.Common/src/Shared/StorageBearerTokenChallengeAuthorizationPolicy.cs`

### Cosmos V4 public client

- `sdk/cosmosdb/Azure.Data.Cosmos/src/CosmosClient.cs`
- `sdk/cosmosdb/Azure.Data.Cosmos/src/CosmosClientOptions.cs`
- `sdk/cosmosdb/Azure.Data.Cosmos/src/CosmosRuntime.cs`
- `sdk/cosmosdb/Azure.Data.Cosmos/src/CosmosOperationOptions.cs`
- `sdk/cosmosdb/Azure.Data.Cosmos/samples/CreateAndRead/Example.cs`

### Cosmos V4 native token bridge

- `sdk/cosmosdb/Azure.Data.Cosmos/src/Interop/NativeTokenProvider.cs`
- `sdk/cosmosdb/Azure.Data.Cosmos/src/Interop/NativeTokenAbi.cs`
- `sdk/cosmosdb/Azure.Data.Cosmos/src/Interop/NativeCosmosClient.cs`
- `sdk/cosmosdb/Azure.Data.Cosmos/tests/Azure.Data.Cosmos.Tests/TokenParityTests.cs`
