# Release History

## 1.19.0-beta.1 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.18.0 (2026-12-16)

### Features Added

- The configuration and dependency injection APIs are now generally available and no longer require suppressing the `SCME0002` experimental diagnostic. This includes `ClientSettings`, `CredentialSettings`, `IClientBuilder`, `ConfigurationExtensions.GetClientSettings<T>(IConfiguration, string)`, `ConfigurationExtensions.AddClient`, `ConfigurationExtensions.AddKeyedClient`, `AuthenticationPolicy.Create`, and the `ClientPipelineOptions(IConfigurationSection)` constructor. `CredentialResolver`, `AddCredentialResolver<T>`, `GetCredentialSettings`, the `GetClientSettings<T>` overloads that accept a resolver chain, and `IClientBuilder.ConfigureCredential` remain experimental (`SCME0002`), as do `ClientSettings.PostConfigure`, `ClientSettings.CredentialProvider`, `CredentialSettings.TokenProvider`, and `CredentialSettings.AdditionalProperties`.
- Added model proxy support to `ModelReaderWriter`: derive from `PersistableModelProxy<T>` and implement its JSON `Write` and `Create` methods to read and write `T` and the types derived from it in place of the models' own serialization, and add proxies with `ModelReaderWriterOptions.AddProxy` before using the options. A proxy handles every such model by default; override its `CanHandle` methods to select models and payloads. `ResolveProxy` and `ProxiedModel` let serializers apply proxies to nested models. `ClientPipelineOptions.AddProxy` adds proxies for clients constructed with the options until the options are frozen, and clients apply them with `ClientPipelineOptions.TryCreateModelReaderWriterOptions`. These APIs are marked experimental (`SCME0007`) and are subject to change or removal in future updates.

### Breaking Changes

- Removed the experimental `IClientBuilder.PostConfigure` method (`SCME0002`). Use the `configureSettings` callback on `AddClient` or `AddKeyedClient` to modify settings, or `IClientBuilder.ConfigureCredential` to override credential configuration.
- Moving `SCME0002` annotations from configuration types to individual members can require extending narrowly scoped suppressions. For example, calls to inherited `ClientSettings.CredentialProvider` and `ClientSettings.PostConfigure` now produce the diagnostic even when the derived type's declaration suppresses it. These members remain experimental; their signatures and runtime behavior are unchanged.

### Bugs Fixed

- Fixed `PipelineRequestHeaders.Add` and `PipelineRequestHeaders.Set` to reject header values containing carriage return (`\r`), line feed (`\n`), or NUL (`\0`) characters to prevent header injection. These methods now throw `ArgumentException` for such values.

## 1.17.1 (2026-12-14)

### Other Changes

- Upgraded `System.Text.Json` package dependency to 10.0.16 for security fix ([#65582](https://github.com/Azure/azure-sdk-for-net/pull/65582)).

## 1.17.0 (2026-11-04)

### Features Added

- Added `ClientPipeline.Send` and `SendAsync` overloads accepting a `CancellationToken` to override cancellation for a send while preserving applied request options.

### Bugs Fixed

- Fixed invalid JSON when `JsonPatch` replaces string-like values inside stored JSON objects or arrays.

## 1.16.0 (2026-09-16)

### Features Added

- `AsyncStreamingResult` and `AsyncStreamingResult<T>` are now generally available and no longer require suppressing the `SCME0005` experimental diagnostic.
- Added automatic reconnection for eligible non-buffered server-sent event responses after abrupt connection loss, honoring server-provided retry intervals and `Last-Event-ID` when available.

### Breaking Changes

- Renamed the experimental `AsyncStreamingClientResult` and `AsyncStreamingClientResult<T>` types to `AsyncStreamingResult` and `AsyncStreamingResult<T>`, respectively.

## 1.15.0 (2026-08-04)

### Features Added

- Added sealed, one-shot experimental `AsyncStreamingClientResult<T>` (and the `AsyncStreamingClientResult` factory class) for asynchronous streaming responses, with factories for custom producers, server-sent events, and newline-delimited JSON. These types are marked experimental (`SCME0005`) and are subject to change or removal in future updates.

### Bugs Fixed

- Fixed an issue where response content logging could emit more bytes than were actually read when a non-buffered (streaming) response was read into a buffer larger than the response body. Previously, when the read began at offset 0, `MessageLoggingPolicy` logged the entire caller-supplied buffer — including the bytes past the response payload, which for a pooled buffer contain unrelated in-process content — and the configured `MessageContentSizeLimit` was not applied. Only the bytes that were read are now logged. ([#61399](https://github.com/Azure/azure-sdk-for-net/issues/61399))

## 1.14.0 (2026-06-03)

### Features Added

- Added experimental `FileBinaryContent` type for representing a file part within an HTTP request payload, typically as part of a `multipart/form-data` request.
- Added experimental `MultiPartFormContent` type for building `multipart/form-data` request payloads.
- Added a chain-aware `CredentialResolver.TryResolve(IConfigurationSection, Func<IConfigurationSection, AuthenticationTokenProvider?>, out AuthenticationTokenProvider?)` virtual overload. The callback lets a chain-owning resolver resolve child sections back through the active engine — preserving caching, normalization, and ordering — without needing to know about credential sources owned by other packages. The default implementation forwards to the existing two-arg overload (experimental `SCME0002`).

## 1.13.0 (2026-05-18)

### Features Added

- Added `CredentialSettings.TokenProvider` to hold the resolved `AuthenticationTokenProvider` for the credential.

### Breaking Changes

- `IConfiguration.GetCredential(...)` renamed to `IConfiguration.GetCredentialSettings(...)` and its return type changed from `AuthenticationTokenProvider?` to `CredentialSettings?` (experimental `SCME0002`).

### Other Changes

- `ClientSettings.CredentialProvider` will be removed in a future release; migrate to `settings.Credential.TokenProvider` (experimental `SCME0002`).

## 1.12.0 (2026-05-12)

### Features Added

- Added `CredentialSettings.this[string key]` indexer for reading custom properties from the credential configuration section.

### Other Changes

- `AuthenticationPolicy.Create` no longer throws when an ApiKey credential section carries a `Scope` value; `Scope` is ignored for ApiKey auth.

## 1.11.0 (2026-05-05)

### Features Added

- Added `CredentialResolver` abstract class — an extensibility hook that lets credential providers participate in the configuration-driven credential resolution pipeline. Resolvers are invoked in registration order until one produces an `AuthenticationTokenProvider` for a given configuration section.
- Added `IConfiguration.GetCredential(...)` extension overloads on `ConfigurationExtensions` that walk a chain of `CredentialResolver` instances against a named credential section, with optional `configureOverrides` to mutate the section in-flight.
- Added `IConfiguration.GetClientSettings<T>(...)` extension overloads that bind a `ClientSettings`-derived type and resolve its `Credential` via the resolver chain.
- Added `AddCredentialResolver<T>` extension methods on `IServiceCollection` and `IHostApplicationBuilder` that register a `CredentialResolver` once per implementation type (idempotent).
- The DI `AddClient<TClient, TSettings>` / `AddKeyedClient<TClient, TSettings>` paths now auto-resolve credentials from the registered resolver chain, so callers no longer need to wire up provider-specific helpers like `WithAzureCredential` explicitly when a resolver is registered.
- Resolving the same credential section more than once returns the same `AuthenticationTokenProvider` instance.

### Breaking Changes

- `IClientBuilder` no longer inherits from `IHostApplicationBuilder`. The internal `ClientBuilder` implementation now uses composition instead of inheritance. `PostConfigure` return type changed from `IHostApplicationBuilder` to `IClientBuilder`. `AddClient` and `AddKeyedClient` continue to return `IClientBuilder`.

## 1.10.0 (2026-03-16)

### Features Added

- Added `JsonPatch.EnumerateArray` method that iterates over JSON array elements at a specified path, yielding each element as raw UTF-8 bytes.
- Added `CollectionResult<T>.FromPages` and `AsyncCollectionResult<T>.FromPages` static factory methods that create collection result instances from pre-existing pages of values for testing.
- Added `IsReadOnly` property to `ClientPipelineOptions` and `ClientLoggingOptions` so callers can check whether options can still be modified without catching an exception.
- Added `Clone()` method to `ClientPipelineOptions` and `ClientLoggingOptions` that creates a new mutable instance from an existing instance that may be read-only.
- Added `PipelineMessageClassifier.CreateRange(ushort minInclusive, ushort maxInclusive)` factory method for creating classifiers based on status code ranges.
- Added `ConfigurationSchema.json` to the NuGet package via the MSBuild `JsonSchemaSegment` feature, enabling automatic JSON IntelliSense and validation for `appsettings.json` when configuring System.ClientModel-based clients.
- Updated BCL dependencies to 10.x.

### Bugs Fixed

- Fixed implicit conversion operator for `ClientResult<T>` to not throw exceptions on null inputs per Framework Design Guidelines. Null inputs now return `default`.

### Breaking Changes

- Added nullability annotation to the `ClientResult<T>` implicit conversion operator parameter to indicate that null is a valid input. This change was made because throwing exceptions from implicit conversions violates the [Framework Design Guidelines](https://learn.microsoft.com/dotnet/standard/design-guidelines/operator-overloads).

## 1.9.0 (2026-01-27)

### Features Added

- Added core support for Microsoft.Extensions.Configuration and Microsoft.Extensions.DependencyInjection.
- Added `JsonModel<T>` abstract base class that provides a simplified way to implement `IJsonModel<T>` for JSON serialization and deserialization.

### Bugs Fixed

- Fixed an issue with `ClientRetryPolicy` where delays were being calculated using the retry count instead of the attempt count, causing the initial retry to occur without delay and subsequent retries to be performed more quickly than intended.

## 1.8.1 (2025-11-10)

### Bugs Fixed

- Fixed an issue with JsonPatch.TryGetValue throwing instead of returning false in some cases.
- Fixed an issue with JsonPatch decoding special characters in json when using GetString.

## 1.8.0 (2025-10-31)

### Features Added

- Added `ClientRequestId` property to `PipelineRequest` which exposes the value that is used in logging and distributed tracing.

## 1.7.0 (2025-09-22)

### Features Added

- Added `ClientConnection` constructor, accepting credentials and metadata.

- Added `JsonPatch` which allows for applying JSON Patch operations to JSON documents.
## 1.6.1 (2025-08-20)

### Features Added

- Fix the behavior of Roslyn not properly handling partial classes with attributes in different files

## 1.6.0 (2025-08-11)

### Features Added

- Added `UserAgentPolicy` pipeline policy to allow adding the user agent to the request headers.

### Other Changes

- Various updates to the `System.ClientModel.SourceGeneration` package to support `ModelReaderWriterBuildableAttribute`.

## 1.5.1 (2025-07-14)

### Bugs Fixed

- Fixed an issue where System.ClientModel.SourceGeneration was running slowly for large projects with many dependencies.

### Breaking Changes

- The System.ClientModel.SourceGeneration used to auto-discover `IJsonModel<T>`'s that were in the project as well as any types `T` used in `ModelReaderWriter.Read<T>` and `ModelReaderWriter.Write<T>`.  Now you must explicitly add a `ModelReaderWriterBuildableAttribute` with each type that needs to have AOT friendly reading and writing.

## 1.5.0 (2025-07-07)

### Features Added

- Added the following types for 3rd-party Authentication support: `AuthenticationTokenProvider`, `GetTokenOptions`, `AuthenticationToken`, `AuthenticationPolicy`, and `BearerTokenPolicy`.

### Breaking Changes

- **Source Breaking Change**: Updated `IJsonModel<T>.Create` and `IPersistableModel<T>.Create` method return types from `T` to `T?` to allow returning `null` when deserialization fails. This change only affects code with nullable reference types enabled.
  - **For consumers calling these methods**: To fix compilation errors, either:
    - Use null-conditional operators (`?.`) when calling these methods, or
    - Add null-forgiving operators (`!`) if you're certain the result won't be null, or
    - Add explicit null checks before using the returned value
  - **For implementers of these interfaces**: Update method signatures in your models to return `T?` instead of `T`, and decide whether to return `null` or throw exceptions in error scenarios

## 1.5.0-beta.1 (2025-06-13)

### Features Added

- Added the following types for 3rd-party Authentication support: `AuthenticationTokenProvider`, `GetTokenOptions`, `AuthenticationToken`, `AuthenticationPolicy`, and `BearerTokenPolicy`.

## 1.4.2 (2025-06-05)

### Bugs Fixed

- First part of performance improvements for System.ClientModel.SourceGeneration to shorten lengthy builds.

## 1.4.1 (2025-05-09)

### Bugs Fixed

- Fixed an issue when a model builder was both IEnumerable and IPersistable.

## 1.4.0 (2025-05-02)

### Features Added

- Added additional supported scenarios to System.ClientModel.SourceGeneration.

### Other Changes

- Upgraded versions of dependencies on System.Diagnostics.DiagnosticSource, System.Text.Json, and Microsoft.Extensions.Logging.Abstractions.
- Renamed `ActivityExtensions.MarkFailed` to `ActivityExtensions.MarkClientActivityFailed`.
- Made `int maxSize` parameter to `ClientCache` constructor required and removed default value.
- Changed `IEquatable<object> clientId` parameter to `object clientId` in `ClientCache.GetClient`
- Renamed `ConnectionCollection` to `ClientConnectionCollection`
- Renamed `ConnectionProvider` to `ClientConnectionProvider`
- Renamed `ToCollection` to `ConvertCollectionBuilder` in `ModelReadWriteTypeBuilder`
- Renamed `AddKeyValuePair` to `AddItemWithKey` in `ModelReadWriteTypeBuilder`

## 1.4.0-beta.6 (2025-04-28)

### Features Added

- Added additional supported scenarios to System.ClientModel.SourceGeneration.

## 1.4.0-beta.5 (2025-04-23)

### Features Added

- Added additional supported scenarios to System.ClientModel.SourceGeneration.

## 1.4.0-beta.4 (2025-04-21)

### Features Added

- Added additional supported scenarios to System.ClientModel.SourceGeneration.

## 1.4.0-beta.3 (2025-04-16)

### Bugs Fixed

- System.ClientModel.SourceGeneration adds the Default property even when no type builders exist.

## 1.4.0-beta.2 (2025-04-14)

### Features Added

- Added extensions to `System.Diagnostics.Activity` and `System.Diagnostics.ActivitySource` to simplify instrumentation of client libraries
- Added new overloads to `System.ClientModel.ModelReaderWriter` which take in a new
[ModelReaderWriterContext](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/System.ClientModel/src/docs/ModelReaderWriterContext.md)
which allows reading and writing of collections of `IPersistableModel<>`.  In addition any calls to the new overloads are AOT compatible.

## 1.4.0-beta.1 (2025-03-06)

### Features Added

- Added new connection management types in the `System.ClientModel.Primitives` namespace:
  - `ConnectionProvider`: Abstract base class for managing client connections, including retrieval of connection settings and subclient caching.
  - `ClientConnection`: Readonly struct that encapsulates connection options with support for API key, token, or no authentication.
  - `ConnectionCollection`: A keyed collection of client connections, supporting JSON serialization and providing an enhanced debugger view.
  - `ClientCache`: Implements an LRU-based cache for efficient reuse of client instances and optimized retrieval.

### Bugs Fixed

- Removed debugging statement in pipeline creation when applying the `ClientLoggingOptions.AllowedHeaderNames` option.

## 1.3.0 (2025-02-11)

### Features Added

- Added default logging with sanitization to Event Source.
  - Added new logging options type to configure logging behavior, disable all logging, or opt to use ILogger instead.

### Other Changes

- Use `BinaryData.Empty` for `PipelineResponse.Content` when HTTP message has no content ([#46669](https://github.com/Azure/azure-sdk-for-net/pull/46669)).

## 1.2.1 (2024-10-09)

### Bugs Fixed

- Upgraded `System.Text.Json` package dependency to 6.0.10 for security fix ([#46134](https://github.com/Azure/azure-sdk-for-net/pull/46508)).

## 1.2.0 (2024-10-03)

### Other Changes

- Upgraded `System.Memory.Data` package dependency to 6.0.0 ([#46134](https://github.com/Azure/azure-sdk-for-net/pull/46134)).

## 1.1.0 (2024-09-17)

### Other Changes

- Removed implicit cast from `string` to `ApiKeyCredential` ([#45554](https://github.com/Azure/azure-sdk-for-net/pull/45554)).
- Upgraded `System.Text.Json` package dependency to 6.0.9 ([#45416](https://github.com/Azure/azure-sdk-for-net/pull/45416)).
- Removed `PageCollection<T>` and related types in favor of using `CollectionResult<T>` and related types as the return values from paginated service endpoints ([#45961](https://github.com/Azure/azure-sdk-for-net/pull/45961)).

## 1.1.0-beta.7 (2024-08-14)

### Features Added

- Added `JsonModelConverter` to allow integration with System.Text.Json.

### Other Changes

- Removed `ReturnWhen` enum in favor of using bool `waitUntilCompleted` parameter in third-party client LRO method signatures.
- Added abstract `UpdateStatus` method to `OperationResult`.

## 1.1.0-beta.6 (2024-08-01)

### Features Added

- Added `OperationResult` and `ReturnWhen` types to support long-running operations.

### Bugs Fixed

- Added support for delaying retrying a request until after the interval specified on a response `Retry-After` header.

## 1.1.0-beta.5 (2024-07-11)

### Features Added

- Added `AsyncPageCollection<T>` and `PageCollection<T>` types as return types from paginated service operations, and `ContinuationToken` type for resuming collection state across processes.

### Other Changes

- Renamed `AsyncResultCollection<T>` and `ResultCollection<T>` to `AsyncCollectionResult<T>` and `CollectionResult<T>` to standardize use of the `Result` suffix in type names.
- Removed `AsyncPageableCollection<T>` and `PageableCollection<T>` that previously represented collections of items rather than collections of pages of items, and renamed `ResultPage<T>` to `PageResult<T>`.

## 1.1.0-beta.4 (2024-05-16)

### Features Added

- Added `BufferResponse` property to `RequestOptions` so protocol method callers can turn off response buffering if desired.
- Added `AsyncResultCollection<T>` and `ResultCollection<T>` for clients to return from service methods where the service response contains a collection of values.
- Added `AsyncPageableCollection<T>`, `PageableCollection<T>` and `ResultPage<T>` for clients to return from service methods where collection values are delivered to the client over one or more service responses.
- Added `SetRawResponse` method to `ClientResult` to allow the response held by the result to be changed, for example by derived types that obtain multiple responses from polling the service.

### Other Changes

- `ClientResult.GetRawResponse` will now throw `InvalidOperationException` if called before the result's raw response is set, for example by collection result types that delay sending a request to the service until the collection is enumerated.

## 1.1.0-beta.3 (2024-04-04)

### Features Added

- Added protected `Apply(PipelineMessage)` method to `RequestOptions` so that derived types can extend its functionality.
- Added `Create(Stream)` overload to `BinaryContent`.

### Other Changes

- Removed `[Serializable]` attribute and serialization constructor from `ClientResultException`.
- Made `value` parameter nullable in `PipelineMessage.SetProperty` method.
- Made `options` parameter to `PipelineMessage.Apply` nullable.

## 1.1.0-beta.2 (2024-02-29)

### Features Added

- Added `ExtractResponse` method to `PipelineMessage` to enable returning an undisposed `PipelineResponse` from protocol methods.
- Added `CreateAsync` factory method to `ClientResultException` to allow creating exceptions in an async context.
- Added an implicit cast from `string` to `ApiKeyCredential`.
- Added an implicit cast from `ClientResult<T>` to `T`.

### Other Changes

- Changed `HttpClientPipelineTransport.Shared` and `ClientRetryPolicy.Default` from static readonly fields to static properties.
- Changed `PipelineResponse.Content` property from abstract to virtual.
- Removed the `ResponseBufferingPolicy` and moved response buffering functionality into `PipelineTransport`.
- Made `CancellationToken` parameter passed to `BinaryContent.WriteTo` optional.

## 1.1.0-beta.1 (2024-02-01)

### Features Added

- Initial preview release of convenience types in the System.ClientModel namespace, including `ClientResult<T>`, `KeyCredential`, and `ClientResultException`.
- Initial preview release of pipeline types, including `ClientPipeline`, `PipelinePolicy`, and `PipelineMessage`.

## 1.0.0 (2024-01-03)

### Features Added

- Initial release of ModelReaderWriter APIs for reading and writing models in different formats.

## 1.0.0-beta.2 (2023-12-14)

### Other Changes

- `ModelReaderWriter` and `ModelReaderWriterOptions` have moved to System.ClientModel.Primitives namespace
- `JsonModelConverter` was removed.

## 1.0.0-beta.1 (2023-11-22)

### Features Added

- ModelReaderWriter APIs for reading and writing models in different formats.
