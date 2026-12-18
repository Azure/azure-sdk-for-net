# Release History

## 5.19.0 (2026-11-02)

- Batch functions now automatically renew message or session locks using
  `MaxAutoLockRenewalDuration`, including time spent waiting to fill a batch.
  The existing five-minute default now applies to batches. Set the duration
  to zero to restore batch processing without automatic renewal; this also
  disables renewal for single-message functions in the same host.

### Bugs Fixed

- Fixed Functions drain mode to release accepted Service Bus sessions after
  in-flight handlers complete, allowing other instances to process those
  sessions without waiting for host shutdown. (#58170)

### Other Changes

- Updated `Microsoft.Azure.WebJobs` and `Microsoft.Azure.WebJobs.Extensions.Rpc` to 3.0.48, which updates the transitive gRPC dependencies from 2.49.0 to 2.67.0. This addresses the outdated `Grpc.Net.Client` dependency in isolated-worker extension output reported in [Azure/azure-functions-dotnet-worker#3511](https://github.com/Azure/azure-functions-dotnet-worker/issues/3511).

## 5.18.0 (2026-09-09)

### Bugs Fixed

- Fixed a memory leak on the scale-only host path where `MessagingProvider` and its cached `ServiceBusClient`s were never disposed on host teardown. `AddServiceBusScaleForTrigger` now forces construction of `CleanupService`, which the DI container then disposes automatically, tearing down the cached clients and releasing their AMQP connections, CBS-refresh timers, and heartbeat timers. Previously these stayed registered on the process-wide static `TimerQueue` for the life of the process, because a scale-only host (`ConfigureWebJobsScale`) does not initialize `IExtensionConfigProvider`s — the binding path's normal route into `CleanupService`.
- Fixed overly aggressive scale-out in `ServiceBusScaleMonitor`. When queue time is increasing, the monitor now votes to scale out only once the most recent sample's queue latency reaches 2 seconds, matching Scale Controller V2 behavior. - AB#32302750
- Fixed AMQP map key deserialization in the settlement path so that `AmqpSymbol` keys use their underlying value rather than `ToString()`. (#60653)
- Fixed a log message in `ServiceBusMetricsProvider` that was missing string interpolation and emitted literal placeholder text instead of the entity type and path. (#60818)

### Other Changes

- Replaced scaling warning/error log calls with standardized `LogFunctionScaleWarning` extension method to enable Scale Controller App Insights diagnostics.
- Added diagnostic logging for the two paths where `ServiceBusScaleMonitor` votes to not scale without explanation — no metrics available, and fewer metric samples than required for a scale decision — along with metric value logging in `ServiceBusMetricsProvider`. (#60818)
- Added a `net10.0` target and updated .NET runtime dependencies to the 10.x line. The package now targets `net10.0`, `net8.0`, and `netstandard2.0`.
- Removed the direct `Microsoft.Extensions.Hosting` package reference.

## 5.17.0 (2025-06-20)

### Other Changes

- Updating .NET runtime dependencies to the 8.x line, the Azure extensions to 1.12.0, and the latest dependencies for the Functions host.

- Updated the `Microsoft.Azure.Amqp` dependency to 2.7.0, which contains several bug fixes. _(see: [commits](https://github.com/Azure/azure-amqp/commits/hotfix/))_

## 5.16.6 (2025-04-08)

### Other Changes

- Bump dependency on `Azure.Messaging.ServiceBus` to 7.19.0

## 5.16.5 (2025-03-14)

Updated GetProcessorCount to not override the processor count for flex consumption. (#45970)

### Other Changes

- Updating .NET runtime dependencies to the 6.x line, the Azure extensions to 1.8.0, and the latest dependencies for the Functions host.

## 5.16.4 (2024-08-08)

### Other Changes

- Bump dependency on `Azure.Messaging.ServiceBus` to 7.18.1. Previous release still depended on 7.17.5.

## 5.16.3 (2024-08-01)

### Other Changes

- Bump dependency on `Azure.Messaging.ServiceBus` to 7.18.1.

## 5.16.2 (2024-07-25)

### Other Changes

- When the trigger's connection property is set to a valid connection string instead of an informational name, the mistake will be detected and sensitive information will be redacted from the error message to avoid accidental capture in logs and similar mechanisms.

## 5.16.1 (2024-06-13)

### Other Changes

- To mitigate a vulnerability, updating the transitive dependency for `Azure.Identity` to v1.11.4 via version bump to `Microsoft.Extensions.Azure`.

## 5.16.0 (2024-05-30)

### Features Added

- Adding support for `ServiceBusSessionMessageActions` and `RenewMessageLock` use in the isolated worker model.

## 5.15.1 (2024-04-17)

### Other Changes

- To mitigate a [disclosure vulnerability](https://github.com/advisories/GHSA-wvxc-855f-jvrv), updating the transitive dependency for `Azure.Identity` to v1.11.1 via version bump to `Microsoft.Extensions.Azure`.

## 5.14.0 (2024-03-14)

### Features Added

- Added the `MaxMessageBatchSize` property to the `ServiceBusTrigger` attribute to allow configuring the maximum number of messages to process in a batch at the function level.

## 5.13.6 (2024-03-05)

### Other Changes

- Updated the `Azure.Messaging.ServiceBus`, which includes a new build of the AMQP transport library.  One notable but fix addresses an obscure race condition when a cancellation token is signaled while service operations are being invoked concurrently which caused those operations to hang.  Another notable fix is for an obscure race condition that occurred when attempting to complete a message which caused the operation to hang.

## 5.13.5 (2023-12-04)

### Bugs Fixed

- Fixed cleanup behavior when targeting .NET Framework so that Service Bus clients are properly disposed.

### Other Changes

- Updated the `Azure.Messaging.ServiceBus` dependency, which includes optimized defaults of the host platform to be
  used for AMQP buffers.  This offers non-trivial performance increase on Linux-based platforms and a minor
  improvement on macOS. This update also enables support for TLS 1.3. Additionally, this update contains a fix for
  session messages to ensure FIFO ordering.

## 5.13.4 (2023-11-09)

### Other Changes

- Bump dependency on `Microsoft.Extensions.Azure` to prevent transitive dependency on deprecated version of `Azure.
  Identity`.

## 5.13.3 (2023-10-20)

### Bugs Fixed

- Fixed issue where deadlettering a message without specifying properties to modify could throw
  an exception from out of proc extension.
- Include underlying exception details in RpcException when a failure occurs.

## 5.13.2 (2023-10-18)

### Other Changes

- Updated proto service definition to use StringValue rather than string for deadletter error reason and description.

## 5.13.1 (2023-10-17)

### Bugs Fixed

- Fixed the disposal pattern for cached Service Bus clients so that they are disposed only on
  host shutdown.

### Other Changes

- Updated the proto service definition to use bytes for application properties.

## 5.13.0 (2023-10-11)

### Features Added

- Added `MaxConcurrentCallsPerSession` to `ServiceBusOptions` to allow configuring the maximum number of concurrent calls per session.

### Other Changes

- Added dependency on Grpc libraries in order to support message settlement from isolated worker.

## 5.12.0 (2023-08-11)

### Bugs Fixed

- When binding to a `CancellationToken`, the token will no longer be signaled when in Drain Mode.
  To detect if the function app is in Drain Mode, use dependency injection to inject the
  `IDrainModeManager`, and check the `IsDrainModeEnabled` property.

## 5.11.0 (2023-06-06)

### Bugs Fixed

- Fixed issue where the main entity was not queried by the scale monitor when listening to the deadletter queue.

### Other Changes

- Updated dependency on `Azure.Messaging.ServiceBus` to 7.15.0.

## 5.10.0 (2023-05-10)

### Features Added

- Added `MinMessageBatchSize` and `MaxBatchWaitTime` to `ServiceBusOptions` to allow configuring the minimum number of messages to process in a batch and the maximum time to wait for a batch to be filled before processing.

## 5.9.0 (2023-02-23)

### Features Added

- Target-based scaling support has been added, allowing instances for Service Bus-triggered Functions to more accurately calculate their scale needs and adjust more quickly as the number of messages waiting to be processed changes.

## 5.8.1 (2022-11-09)

### Bugs Fixed

- Fixed issue where custom `MessagingProvider` could be replaced by the library `MessagingProvider`.

## 5.8.0 (2022-10-11)

### Features Added

- Support binding to `PartitionKey` and `TransactionPartitionKey`.
- Add `PeekMessagesAsync` method to `ServiceBusReceiveActions`.
- Add `DeadletterMessageAsync` overload to `ServiceBusMessageActions` that allows passing the properties dictionary in addition to the deadletter error reason and description.

### Bugs Fixed

- Fixed resource string usage to prevent `MissingManifestResourceException` when throwing exceptions from the extension.

### Other Changes

- Update exception messages to link to the [troubleshooting guide](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/servicebus/Azure.Messaging.ServiceBus/TROUBLESHOOTING.md).

## 5.7.0 (2022-08-11)

### Features Added

- Added distributed tracing span when for functions that process a batch of messages.

### Bugs Fixed

- Fixed issue related to function apps that are bound to multiple namespaces using the same entity names, which caused messages to not be processed from the second namespace.

## 5.6.0 (2022-07-28)

### Features Added

- Added ability to register a callback for ` SessionInitializingAsync` and `SessionClosingAsync` to the `ServiceBusOptions`. _(A community contribution, courtesy of [danielmarbach](https://github.com/danielmarbach))_

### Bugs Fixed

- `SessionIdleTimeout` now will be applied for batch functions in addition to single-message
  functions.

## 5.5.1 (2022-06-07)

### Bugs Fixed

- Fixed race condition when starting up function app.

## 5.5.0 (2022-05-16)

### Bugs Fixed

- Updated dependency on `Azure.Messaging.ServiceBus` to benefit from bug fix.
- Messages will now be abandoned if the function invocation throws for multiple dispatch functions. This was already the behavior for single dispatch functions.

## 5.4.0 (2022-05-10)

### Features Added

- Added the `ServiceBusReceiveActions` type to support receiving additional messages from a function invocation.
- Added the ability to bind to the `SessionId` property.

## 5.3.0 (2022-03-09)

### Acknowledgments
Thank you to our developer community members who helped to make the Service Bus client library better with their contributions to this release:

- Daniel Marbach  _([GitHub](https://github.com/danielmarbach))_

### Features Added

- Added the ability to renew message and session locks using the `ServiceBusMessageActions` and `ServiceBusSessionActions`.

### Bugs Fixed

- Ignore scheduled/deferred messages when computing scale monitor metrics. _(A community contribution, courtesy of [danielmarbach](https://github.com/danielmarbach))_

## 5.2.0 (2021-12-08)

### Features Added

- Add listener details.
- Add protected constructors to `ServiceBusMessageActions` and `ServiceBusSessionMessageActions` for mocking.

### Bugs Fixed

- Make `ServiceBusMessageActions` thread-safe.

## 5.1.0 (2021-11-10)

### Features Added
- Added `EnableCrossEntityTransactions` option
- Added ability to bind to `ServiceBusClient`

## 5.0.0 (2021-10-21)

### Features Added
- Added DynamicConcurrency support.
- General availability of Microsoft.Azure.WebJobs.Extensions.ServiceBus 5.0.0.

## 5.0.0-beta.6 (2021-09-07)

### Features Added
- Support binding to `BinaryData` instances.

## 5.0.0-beta.5 (2021-07-07)

### Breaking Changes
- Renamed `ServiceBusEntityType` property to `EntityType`.
- Renamed `messageActions` and `sessionActions` parameters to `actions` in `MessageProcessor` and `SessionMessageProcessor`.
- Renamed `MaxBatchSize` to `MaxMessageBatchSize` in `ServiceBusOptions`.

## 5.0.0-beta.4 (2021-06-22)

### Added
- Added `AutoCompleteMessages` property to `ServiceBusTriggerAttribute` which allows configuring autocompletion at the function level.

### Key Bug Fixes
- Fix binding for DateTime parameters
- Avoid exception that occurred when a function settles messages and `AutoCompleteMessages` is true for multiple dispatch functions.
- Avoid null reference exception that could occur when no messages are available for a multiple dispatch function.

## 5.0.0-beta.3 (2021-05-18)

### Added
- Added `JsonSerializerSettings` property to `ServiceBusOptions`.

### Breaking Changes
- Made `Constants` class internal.
- Made `ServiceBusWebJobsStartup` class internal.
- Renamed `EntityType` to `ServiceBusEntityType`.
- Removed `receiver` parameter from `MessageProcessor` constructor.
- Removed `client` parameter from `SessionMessageProcessor` constructor.

### Key Bug Fixes
- The web proxy specified in configuration is now respected.
- Binding to JObject is now supported.

## 5.0.0-beta.2 (2021-04-07)

### Added
- Add AAD support

### Breaking Changes
- Changed the API signatures for the methods in `MessagingProvider`.
- Added `receiver` parameter to `MessageProcessor` constructor.
- Added `client` parameter to `SessionMessageProcessor` constructor.

## 5.0.0-beta.1 (2021-03-23)

- The initial release of Microsoft.Azure.WebJobs.Extensions.ServiceBus 5.0.0
