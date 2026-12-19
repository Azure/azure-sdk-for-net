# Release History

## 1.11.0-beta.2 (Unreleased)

### Features Added

- Internal Network SDKStats now report accepted, retried, and dropped item counts alongside request counts. A shared regional POST counts once per participating customer, while item counts reflect each customer's delivery outcomes.

### Breaking Changes

### Bugs Fixed

- Fixed fixed-rate and rate-limited sampling to hash the lowercase trace ID supplied by OpenTelemetry instead of converting it to uppercase. This changes which traces are retained at partial sampling rates without changing the configured sampling ratio or rate limit.
- Fixed the envelope `sampleRate` (shown as `itemCount` in Application Insights) for sampled telemetry. ([#59110](https://github.com/Azure/azure-sdk-for-net/issues/59110))
  - Requests, dependencies, and exceptions recorded on spans now use the `microsoft.sample_rate` value stamped on each span by the sampler, instead of always deriving it from `SamplingRatio`. Previously, with rate-limited sampling (`TracesPerSecond`), `itemCount` was always 1. If `SamplingRatio` was also set, `itemCount` came from `SamplingRatio` even though rate-limited sampling was in effect.
  - The fixed-rate sampler now also stamps `microsoft.sample_rate` on the spans it keeps when `SamplingRatio` is below 1. The reported value is unchanged, except that ratios below 0.5% are now reported unrounded instead of as 0.
  - With trace-based log sampling (`EnableTraceBasedLogsSampler`, the default), logs kept because their span was sampled in now carry that span's sample rate. Logs without a span are unchanged.
  - `microsoft.sample_rate` no longer appears in custom dimensions on requests, dependencies, or logs. It is now sent as the envelope `sampleRate`.
- Fixed standard metrics extraction using the wrong schema version. ([65084](https://github.com/Azure/azure-sdk-for-net/pull/65084))
- Fixed request URL malformed when `url.query` has no leading `?` ([65273](https://github.com/Azure/azure-sdk-for-net/pull/65273))

### Other Changes

## 1.11.0-beta.1 (2026-11-09)

### Features Added

- Added Network SDK statistics for multi-endpoint routing.
- Added Attach SDK statistics per customer connection string observed in newly exported telemetry for multi-endpoint routing. A configured connection string alone no longer produces Attach in this mode, and offline-storage replays do not create or refresh Attach associations. Single-endpoint Attach is unchanged.
- Multi-endpoint routing reads a new `microsoft.ingestion_auth` attribute. Telemetry marked `"aad"` is sent and stored separately from instrumentation-key telemetry for the same endpoint, in preparation for Microsoft Entra ID support.
- Multi-endpoint routing can now be used with `AzureMonitorExporterOptions.Credential`. Only telemetry marked `"aad"` is sent with a token, scoped to the audience in the `Azure.Monitor.OpenTelemetry.Exporter.MultiEndpointAadAudience` AppContext value (public cloud by default). Without a credential, telemetry marked `"aad"` is dropped.
- Added the experimental `Azure.Monitor.OpenTelemetry.Exporter.Experimental.gen_ai_input_output_limit_increase` AppContext switch. When enabled, the custom property truncation limit for `gen_ai.input.messages` and `gen_ai.output.messages` increases from 256 KiB to 4 MiB (characters) to support GenAI multimodal content. Limits are unchanged by default: 256 KiB for GenAI attributes and 8 KiB for all other custom properties.

### Bugs Fixed

- Network request duration includes attempts that fail before receiving a response, including offline-storage replays.
- Network SDK statistics report the full recognized distro version when available, otherwise the full exporter version, including after late resource initialization. Runtime versions are untruncated and cloud-role context is omitted.
- Fixed a multi-endpoint offline-storage race where disk-size recounts discarded in-progress write reservations, potentially allowing storage to exceed its shared budget. ([#63845](https://github.com/Azure/azure-sdk-for-net/pull/63845))
- Multi-endpoint Attach SDK statistics refresh version and attachment mode after late resource initialization.
- Attach SDK statistics use monotonic time for reporting intervals and association expiry, avoiding delays caused by system clock adjustments.
- Microsoft OpenTelemetry SDK statistics use the standard collector endpoint for all customer regions while retaining each item's EU/non-EU SDK statistics instrumentation key and customer key. Non-distro Breeze routing is unchanged.
- Uploading telemetry from offline storage (at startup, on retry, and at shutdown) is no longer recorded as an HTTP dependency by HttpClient instrumentation.
  ([#63821](https://github.com/Azure/azure-sdk-for-net/issues/63821))
- Fixed `LogFilteringProcessor` behavior in .net 11 when `RandomTraceId` is set. ([64084](https://github.com/Azure/azure-sdk-for-net/pull/64084))

### Other Changes

- Updated `OpenTelemetry` and `OpenTelemetry.Extensions.Hosting` from 1.18.0 to 1.20.1, and `OpenTelemetry.PersistentStorage.FileSystem` from 1.1.1 to 1.1.3.
- Removed registry-owned locks from multi-endpoint Attach SDK statistics observation and collection. Endpoint regions are cached, and observation is skipped when both stats regions are disabled.

## 1.10.0 (2026-10-05)

### Features Added

- Added the `Azure.Monitor.OpenTelemetry.Exporter.StorageSubDirectory` AppContext value, settable with `AppContext.SetData` or a `runtimeconfig.json` configProperty, so that the processes or entry points of one application can share a persistent storage directory. By default the directory name is derived from the process name and `AppContext.BaseDirectory`, which splits storage when components of one application differ in either, and a component that runs rarely never drains its backlog. When set, the value replaces those two inputs; the instrumentation key and user name still contribute, so different users and resources stay isolated. Behaviour is unchanged when the value is not set.
  ([#62997](https://github.com/Azure/azure-sdk-for-net/issues/62997))

### Bugs Fixed

- SDK statistics sent to the Microsoft OpenTelemetry distro's configured ingestion endpoint (the `Azure.Monitor.OpenTelemetry.Exporter.RouteSdkStatsToDistroEndpoint` AppContext switch) now carry the same region-matched SDK statistics instrumentation key as the existing SDK statistics endpoint, instead of an all-zero placeholder. Only the destination differs on the distro path.
  ([#63342](https://github.com/Azure/azure-sdk-for-net/pull/63342))

## 1.10.0-beta.1 (2026-09-16)

### Features Added

- Enable AOT compatibility validation for Azure Monitor OpenTelemetry Exporter
  ([#62850](https://github.com/Azure/azure-sdk-for-net/pull/62850))

- Multi-endpoint routing now maps the `microsoft.multi_endpoint_cloud_role` attribute to `ai.cloud.role` for traces and logs. Missing or invalid values use `unknown_service`, while `ai.cloud.roleInstance` remains host-derived. The attribute is read from Activity tags for traces and `LogRecord.Attributes` for logs, and only affects cloud role when multi-endpoint routing is enabled.
  ([#62909](https://github.com/Azure/azure-sdk-for-net/pull/62909))

- Added multi-endpoint routing for traces, off by default and enabled with the `Azure.Monitor.OpenTelemetry.EnableMultiEndpointRouting` AppContext switch. When enabled, an Activity carrying the `microsoft.instrumentation_key` and `microsoft.ingestion_endpoint` attributes is sent to that endpoint instead of the exporter's own; Activities without both attributes are dropped. Live Metrics is disabled while the switch is on, and sampling defaults to fixed-rate rather than rate-limited because a per-process rate limit would be shared across every destination the process carries. The switch cannot be combined with Microsoft Entra ID authentication, because the credential is scoped to the exporter's own audience and would be sent to endpoints supplied by telemetry.
  ([#62707](https://github.com/Azure/azure-sdk-for-net/pull/62707))

- Extended multi-endpoint routing to logs, off by default and enabled with the same `Azure.Monitor.OpenTelemetry.EnableMultiEndpointRouting` AppContext switch used for traces. When enabled, a `LogRecord` carrying the `microsoft.instrumentation_key` and `microsoft.ingestion_endpoint` attributes is sent to that endpoint instead of the exporter's own; log records without both attributes are dropped. The two routing attributes are consumed for routing and are not emitted as custom properties. Routing reads only `LogRecord.Attributes`, not logging scopes. Live Metrics disablement and the Microsoft Entra ID restriction that apply to multi-endpoint traces apply to logs as well, since both are enforced on the shared transmitter.
  ([#62885](https://github.com/Azure/azure-sdk-for-net/pull/62885))

- Extended multi-endpoint routing to metrics, off by default and enabled with the same `Azure.Monitor.OpenTelemetry.EnableMultiEndpointRouting` AppContext switch used for traces and logs. A measurement carrying the `microsoft.instrumentation_key` and `microsoft.ingestion_endpoint` dimensions is sent to that endpoint instead of the exporter's own; measurements without both are dropped. Unlike traces and logs, the routing values are supplied as dimensions at measurement time rather than stamped afterwards, because a metric's dimensions are part of its aggregation key: each destination becomes its own time series, and one instrument can feed several endpoints. Routing is applied per `MetricPoint`, the three routing dimensions are consumed rather than emitted as custom properties, and `microsoft.multi_endpoint_cloud_role` sets `ai.cloud.role` as it does for traces and logs. Standard metrics and performance counters are not collected while the switch is on: routed destinations are not sent standard metrics, and a process-scoped performance counter has no single owner among the destinations a routed process carries.
  ([#62957](https://github.com/Azure/azure-sdk-for-net/pull/62957))

- A connection string is no longer required when multi-endpoint routing is enabled. Routing takes every destination from the telemetry itself, so a process that only routes has no component of its own to name, and previously had to nominate one that received nothing. Telemetry carrying valid routing attributes is still sent to the endpoint it names; telemetry without them is dropped, as it already was. SDK statistics are not collected in this configuration, because they identify a component by instrumentation key and select their region from its ingestion endpoint, neither of which exists without a connection string. Behaviour is unchanged when a connection string is configured, and unchanged when the switch is off: a missing connection string is still an error.
  ([#63004](https://github.com/Azure/azure-sdk-for-net/pull/63004))

### Other Changes

- Added self-diagnostics for multi-endpoint routing, including rejected telemetry, endpoint delivery, partition limits, and storage eviction.
  ([#62925](https://github.com/Azure/azure-sdk-for-net/pull/62925))

## 1.9.0 (2026-09-04)

### Features Added
- Add support for project id attributes propagation
  ([#62052](https://github.com/Azure/azure-sdk-for-net/pull/62052))

- Shutting down a provider (including `Dispose()`) now writes pending telemetry to offline storage and uploads it in the background instead of blocking on ingestion. Short-lived applications such as CLI tools previously lost this telemetry, because they exit before a transmission completes; the telemetry is now durable before exit, and delivery is completed by a background drain in this or a subsequent run. `ForceFlush` is unchanged by default and can be opted in with the `Azure.Monitor.OpenTelemetry.Exporter.PersistOnForceFlush` AppContext switch, which applies to traces and logs only: a metric reader cannot distinguish a caller's flush from its periodic collection, so metric `ForceFlush` always transmits. The previous behavior can be restored with the `Azure.Monitor.OpenTelemetry.Exporter.DisablePersistOnShutdown` AppContext switch.
  ([#61818](https://github.com/Azure/azure-sdk-for-net/pull/61818))

- How long shutdown waits for that background drain can now be set through the `Azure.Monitor.OpenTelemetry.Exporter.ShutdownDrainBudgetMilliseconds` AppContext data value, using either `AppContext.SetData` or a `runtimeconfig.json` configProperty. `Dispose()` passes a finite timeout, so by default part of that window is spent delivering telemetry and process exit tracks ingestion latency. Short-lived applications should set this to `0`, which makes exit cost only the file write: measured at 2.7 ms regardless of ingestion latency, against 2011 ms with a two second ingestion delay. The default is unchanged, so long-running services keep delivering their final batch within the window `Dispose()` allows. A single-run CI job, where no later run exists to drain storage, should not raise this value but set the `Azure.Monitor.OpenTelemetry.Exporter.DisablePersistOnShutdown` switch with a bounded `Retry.NetworkTimeout`: raising the budget cannot guarantee delivery, because `Shutdown()` waits on the drain for no time at all and `Dispose()` is capped by the five second grace period OpenTelemetry allows it.
  ([#62340](https://github.com/Azure/azure-sdk-for-net/pull/62340))

### Bugs Fixed

- The ingestion redirect cache is now keyed by the endpoint it was issued for. A redirect returned by one ingestion endpoint could previously be applied to a request bound for another.
  ([#62707](https://github.com/Azure/azure-sdk-for-net/pull/62707))

- Telemetry left in offline storage by a process that exited during a transmission is no longer stranded permanently. A leased blob is renamed so that it matches neither the storage provider's blob enumeration nor its retention sweep, and the provider only reclaims those leases on a two minute maintenance timer that a short-lived process never reaches. Expired leases are now reclaimed when storage is drained.
  ([#61818](https://github.com/Azure/azure-sdk-for-net/pull/61818))

- Offline storage is now drained shortly after startup rather than only after the process has been running for two minutes, so telemetry persisted by a previous run is uploaded even when no single run is long-lived.
  ([#61818](https://github.com/Azure/azure-sdk-for-net/pull/61818))

- Telemetry is no longer dropped when the offline storage directory reaches its size cap. The oldest stored telemetry is evicted to make room.
  ([#61818](https://github.com/Azure/azure-sdk-for-net/pull/61818))

- Statsbeat no longer holds up process exit. It exports once more as its meter provider is disposed, which put an ingestion round trip on the exit path; that final export now runs in the background, and its network timeout is bounded at five seconds rather than the pipeline default of 100 seconds. The customer SDK stats meter provider is instead left to live for the process lifetime, so it never exports on the exit path at all; its stats are delivered by its own periodic reader.
  ([#62340](https://github.com/Azure/azure-sdk-for-net/pull/62340))

- Log fields are now culture-invariant. ([#61996](https://github.com/Azure/azure-sdk-for-net/pull/61996))
- Added the `telemetrySuccess` dimension to `Item_Dropped_Count` for request and dependency telemetry.
  ([#62081](https://github.com/Azure/azure-sdk-for-net/pull/62081))

### Other Changes

- Updated OpenTelemetry dependencies to 1.18.0 and `OpenTelemetry.PersistentStorage.FileSystem` to 1.1.1.
  ([#62698](https://github.com/Azure/azure-sdk-for-net/pull/62698))

- Improved activity conversion performance by reading recognized attributes from a fixed index instead of scanning the tag list for each one. Every span shape converts faster, by about a third for spans carrying Application Insights override attributes, and each conversion rents fewer pooled buffers. Standard metrics no longer collect the tags they never read.
  ([#62614](https://github.com/Azure/azure-sdk-for-net/pull/62614))
  - Fixed pooled tag buffers being leaked whenever converting an activity failed, and retaining tag keys and values after being returned to the pool.
  - Fixed the buffer rent size being process-wide mutable state written without synchronization.
  - Fixed an activity tag with a null key dropping the remaining tags from custom properties.
  - Removed two attribute lookups that could never match. `http.server_name` and `server.socket.address` are still exported as custom properties, unchanged.

## 1.8.3 (2026-07-24)

### Bugs Fixed

- Hardened ingestion and Live Metrics redirect handling to reject untrusted destinations before replaying telemetry or caching the redirect. Redirect targets must now use HTTPS and match an approved Azure Monitor trust boundary, preventing credentials and telemetry from being forwarded to attacker-controlled endpoints.
  ([#61244](https://github.com/Azure/azure-sdk-for-net/pull/61244))

### Other Changes

- Customer SDK stats are now on by default; opt out with `APPLICATIONINSIGHTS_SDKSTATS_DISABLED=true`. `dropCode`/`retryCode` dimension values now use the spec's SCREAMING_SNAKE_CASE (e.g. `CLIENT_EXCEPTION`).

## 1.8.2 (2026-06-30)

### Features Added

- Added support for the Microsoft OpenTelemetry distro's SDK statistics: a new internal meter subscription and an AppContext switch (`Azure.Monitor.OpenTelemetry.Exporter.RouteSdkStatsToDistroEndpoint`) that lets the distro redirect SDK statistics to its own ingestion path. The ingestion destination and an on/off signal are resolved at startup by fetching a remote configuration; on success the configured destination is used, an explicit remote disable signal turns SDK statistics off, and any other outcome falls back to the existing region-derived ingestion endpoint so SDK statistics keep flowing. The AppContext switch has no effect on Statsbeat for callers that do not opt in.
  ([#59811](https://github.com/Azure/azure-sdk-for-net/pull/59811))

- Subscribed the Statsbeat `MeterProvider` to the Microsoft OpenTelemetry distro's Network SDKStats meter (`MicrosoftOpenTelemetryNetworkSdkStatsMeter`) so distro-emitted Network statistics flow through the existing Statsbeat cadence when the distro runs with a non-Azure-Monitor exporter.
  ([#60209](https://github.com/Azure/azure-sdk-for-net/pull/60209))

- Subscribed the Statsbeat `MeterProvider` to the Microsoft OpenTelemetry distro's Feature SDKStats meter (`MicrosoftOpenTelemetryFeatureSdkStatsMeter`) so distro-emitted Feature statistics reach the Statsbeat ingestion path. The distro uses an independent, spec-aligned bit map to avoid collisions with the classic Application Insights SDK's `FeatureStatsbeatMeter`.
  ([#59529](https://github.com/Azure/azure-sdk-for-net/pull/59529))

- Added Network SDKStats reporting, emitting the short-interval Network statistics defined in the Application Insights SDKStats spec on a 15-minute cadence: `Request_Success_Count`, `Request_Failure_Count`, `Request_Duration`, `Retry_Count`, `Throttle_Count`, and `Exception_Count`, each with the spec-defined dimensions (including `host`, `statusCode`, and `exceptionType`).
  ([#59909](https://github.com/Azure/azure-sdk-for-net/pull/59909), [#60018](https://github.com/Azure/azure-sdk-for-net/pull/60018))

### Other Changes

- Updated customer SDK stats dimension key names to use camelCase (`computeType`, `telemetryType`, `dropCode`, `dropReason`, `retryCode`, `retryReason`).
  ([#59902](https://github.com/Azure/azure-sdk-for-net/pull/59902))

## 1.8.1 (2026-05-20)

### Features Added

- Added GenAI main agent attribution support. Automatically propagates `microsoft.gen_ai.main_agent.*` attributes from parent spans to child spans and log records, enabling end-to-end tracing of AI agent orchestration.
  ([#59368](https://github.com/Azure/azure-sdk-for-net/pull/59368))

## 1.8.0 (2026-04-29)

### Other Changes

- Pulled in OpenTelemetry dependency updates.

## 1.7.0 (2026-03-27)

### Features Added

- Added `ApplicationInsightsRestClientSettings` to support creating a `ApplicationInsightsRestClient` from `IConfiguration`, including configuration-based credential resolution and dependency injection registration.
  ([#56891](https://github.com/Azure/azure-sdk-for-net/pull/56891))

### Bugs Fixed

- Fixed AOT warning regression by using the source generator for `ConfigurationBinder` calls.
  ([#56368](https://github.com/Azure/azure-sdk-for-net/pull/56368))

### Other Changes

* Update OpenTelemetry dependencies
  - OpenTelemetry 1.15.1
  - OpenTelemetry.Extensions.Hosting 1.15.1
  ([#57549](https://github.com/Azure/azure-sdk-for-net/pull/57549))
* Made `AzureMonitorLogExporter`, `AzureMonitorMetricExporter`, and `AzureMonitorTraceExporter` public for direct use when configuring OpenTelemetry.
   ([#56344](https://github.com/Azure/azure-sdk-for-net/pull/56344))
* Made options `EnablePerformanceCounters` and `EnableStandardMetrics` public in `AzureMonitorExporterOptions`.
   ([#56344](https://github.com/Azure/azure-sdk-for-net/pull/56344))

## 1.6.0 (2026-01-28)

### Other Changes

* The customer-facing SDK stats feature
  metric names have been updated to match the stable specification.
  - **Metric names changed**: `preview.item.success.count` → `Item_Success_Count`,
    `preview.item.dropped.count` → `Item_Dropped_Count`,
    `preview.item.retry.count` → `Item_Retry_Count`.
  - **New environment variable**: To enable, set environment variable
    `APPLICATIONINSIGHTS_SDKSTATS_DISABLED=false`.
  - The old environment variable `APPLICATIONINSIGHTS_SDKSTATS_ENABLED_PREVIEW`
    is no longer recognized.

## 1.6.0-beta.2 (2026-01-12)

### Breaking Changes
* **Default Sampler Changed** ([#54942](https://github.com/Azure/azure-sdk-for-net/pull/54942)): The default sampling behavior has been changed from
  `ApplicationInsightsSampler` with 100% sampling (all traces sampled) to
  `RateLimitedSampler` with 5.0 traces per second. This change significantly
  reduces telemetry volume for high-traffic applications and provides better
  cost optimization out of the box.
  **Impact**: Applications with more than 5 requests per second will see fewer
  traces exported by default.
  **Migration**: To maintain the previous behavior (100% sampling), explicitly
  configure the sampler:
  ```csharp
  // Option 1: Set SamplingRatio and clear TracesPerSecond
  builder.Services.AddOpenTelemetry()
      .UseAzureMonitorExporter(options =>
      {
          options.SamplingRatio = 1.0f;
          options.TracesPerSecond = null;
      });
  // Option 2: Use environment variables
  // OTEL_TRACES_SAMPLER=microsoft.fixed_percentage
  // OTEL_TRACES_SAMPLER_ARG=1.0
  ```

### Bugs Fixed

* Fixed performance counter metrics not using configured resource attributes
  (cloud_RoleName and cloud_RoleInstance), which previously showed
  "unknown_service:appName" instead of the configured values.
  ([#54944](https://github.com/Azure/azure-sdk-for-net/pull/54944))

## 1.6.0-beta.1 (2025-12-03)

### Features Added
* Added Microsoft override attributes to preserve exact Application Insights
  semantics when exporting telemetry data.
  ([#54023](https://github.com/Azure/azure-sdk-for-net/pull/54023))
  * Request: `microsoft.request.name`, `microsoft.request.url`,
    `microsoft.request.source`, `microsoft.request.resultCode`
  * Dependency: `microsoft.dependency.type`, `microsoft.dependency.target`,
    `microsoft.dependency.name`, `microsoft.dependency.data`,
    `microsoft.dependency.resultCode`
  * Operation: `microsoft.operation.name`

### Other Changes
* Added distinct SDK version labels for all Application Insights shim packages
  to enable accurate attribution and visibility of exporter, distro, and shim
  telemetry during migration and analysis.
  ([#54011](https://github.com/Azure/azure-sdk-for-net/pull/54011))

## 1.5.0 (2025-11-14)

### Features Added

* Enabled resource metrics export by default.
  ([#53432](https://github.com/Azure/azure-sdk-for-net/pull/53432))

* Added `EnableTraceBasedLogSampler` property to `AzureMonitorExporterOptions`
  to enable filtering logs based on trace sampling decisions, reducing log
  volume while maintaining trace-log correlation.
  ([#53441](https://github.com/Azure/azure-sdk-for-net/pull/53441))

* Update OpenTelemetry dependencies
  ([#53910](https://github.com/Azure/azure-sdk-for-net/pull/53910))
  - OpenTelemetry 1.14.0

## 1.5.0-beta.1 (2025-10-16)

### Features Added

* Added mapping for `enduser.pseudo.id` attribute to `user_Id`

* Added support for configuring sampling via OpenTelemetry environment
  variables:
  * `OTEL_TRACES_SAMPLER` (supported values: `microsoft.rate_limited`,
    `microsoft.fixed_percentage`).
  * `OTEL_TRACES_SAMPLER_ARG` (rate limit in traces/sec for
  `microsoft.rate_limited`, sampling ratio 0.0 - 1.0 for
  `microsoft.fixed_percentage`). This now applies to both
  `UseAzureMonitorExporter` and the direct
  `Sdk.CreateTracerProviderBuilder().AddAzureMonitorTraceExporter(...)` path.
  ([#52720](https://github.com/Azure/azure-sdk-for-net/pull/52720))

* Added handling of stable database client span semantic conventions
  ([#53050](https://github.com/Azure/azure-sdk-for-net/pull/53050))

## 1.4.0 (2025-05-08)

### Other Changes

* Changed `AzureMonitorLogExporter` to be internal to match the other Exporters (Trace and Metric).
  ([#49849](https://github.com/Azure/azure-sdk-for-net/pull/49849))

* Update OpenTelemetry dependencies
  ([#49861](https://github.com/Azure/azure-sdk-for-net/pull/49861))
  - OpenTelemetry 1.12.0

## 1.4.0-beta.3 (2025-04-01)

### Features Added

* Added support for emitting Application Insights Custom Events.
  ([#48378](https://github.com/Azure/azure-sdk-for-net/pull/48378))

* Added new api `UseAzureMonitorExporter` which automatically enables logging, tracing, and metrics.
  Additional calls to `WithLogging`, `WithMetrics`, and `WithTracing` are NOT required.
  However, you may still need to enable specific tracing/metric sources/meters separately.
  ([#48402](https://github.com/Azure/azure-sdk-for-net/pull/48402))
  - Added support for LiveMetrics when using the `UseAzureMonitorExporter` api.

### Bugs Fixed

* Fixed an issue where array attributes on metrics weren't exported correctly.
  ([#47300](https://github.com/Azure/azure-sdk-for-net/pull/47300))

* Always set Dependency.Target to "server.address" and "server.port" if present.
  ([#48317](https://github.com/Azure/azure-sdk-for-net/pull/48317))

### Other Changes

* Update OpenTelemetry dependencies
  ([#48574](https://github.com/Azure/azure-sdk-for-net/pull/48574))
  - OpenTelemetry 1.11.2
  - OpenTelemetry.PersistentStorage.FileSystem 1.0.1

## 1.4.0-beta.2 (2024-10-11)

### Bugs Fixed

* RPC attributes are now correctly exported to Application Insights as custom properties.
  ([#45316](https://github.com/Azure/azure-sdk-for-net/pull/45316))
* Fixed an issue where unmapped attributes were dropped from telemetry.
  ([#45909](https://github.com/Azure/azure-sdk-for-net/pull/45909))

## 1.4.0-beta.1 (2024-07-12)

### Bugs Fixed

* Added the `LogRecord.CategoryName` field to log and exception telemetry.
  Previously the `CategoryName` field was omitted, which was inconsistent with
  expected `ILogger` behavior, and with Application Insights classic behavior.
  ([#44754](https://github.com/Azure/azure-sdk-for-net/pull/44754))

### Features Added

* Added `LoggerProviderBuilder.AddAzureMonitorLogExporter` registration extension.
  ([#44617](https://github.com/Azure/azure-sdk-for-net/pull/44617))

### Other Changes

* Changed `AzureMonitorLogExporter` to be public.
  This will allow users to write custom processors for filtering logs.
  (This feature was originally introduced in 1.3.0-beta.1)
  ([#44511](https://github.com/Azure/azure-sdk-for-net/pull/44511))

* Update OpenTelemetry dependencies
  ([#44650](https://github.com/Azure/azure-sdk-for-net/pull/44650))
  - OpenTelemetry 1.9.0

## 1.3.0 (2024-06-07)

### Other Changes

* Changed `AzureMonitorLogExporter` to be internal.
  This will be changed back to public in our next Beta while we experiment with options to enable log filtering.
  ([#44479](https://github.com/Azure/azure-sdk-for-net/pull/44479))

## 1.3.0-beta.2 (2024-05-08)

### Features Added

* All three signals (Traces, Metrics, and Logs) now support OpenTelemetry's ["service.version"](https://github.com/open-telemetry/semantic-conventions/tree/main/docs/resource#service) in Resource attributes.
  This is mapped as [Application Version](https://learn.microsoft.com/azure/azure-monitor/app/data-model-complete#application-version) in Application Insights.
  ([#42174](https://github.com/Azure/azure-sdk-for-net/pull/42174))
* Turned off internal spans and logs in exporter HTTP pipeline
  ([#43359](https://github.com/Azure/azure-sdk-for-net/pull/43359))

### Bugs Fixed
* The success or failure of an incoming HTTP request is now determined by the status code only when the Activity Status is `Unset`
  ([#43594](https://github.com/Azure/azure-sdk-for-net/pull/43594), based on [#41993](https://github.com/Azure/azure-sdk-for-net/issues/41993))

### Other Changes

* Update OpenTelemetry dependencies
  ([#43688](https://github.com/Azure/azure-sdk-for-net/pull/43688))
  - OpenTelemetry 1.8.1

## 1.3.0-beta.1 (2024-02-08)

### Bugs Fixed

* Fixed an issue where `_OTELRESOURCE_` metrics were emitted with duplicated
  timestamps. This fix ensures accurate and distinct timestamping for all
  `_OTELRESOURCE_` metrics.
  ([#41761](https://github.com/Azure/azure-sdk-for-net/pull/41761))

* Fixed an issue where tags associated with Exceptions were not being included.
  Now, tags linked to an `ActivityEvent` following the [otel convention for storing exception](https://github.com/open-telemetry/semantic-conventions/blob/main/docs/exceptions/exceptions-spans.md) are correctly exported as Custom Properties.
  ([#41767](https://github.com/Azure/azure-sdk-for-net/pull/41767))

### Other Changes

* Changed `AzureMonitorLogExporter` to be public.
  This will allow users to write custom processors for filtering logs.
  ([#41553](https://github.com/Azure/azure-sdk-for-net/pull/41553))

## 1.2.0 (2024-01-24)

### Other Changes

* Update OpenTelemetry dependencies
  ([#41398](https://github.com/Azure/azure-sdk-for-net/pull/41398))
  - OpenTelemetry 1.7.0

## 1.1.0 (2023-11-29)

### Features Added

* Added NET6 target framework to support Trimming.
  ([#38459](https://github.com/Azure/azure-sdk-for-net/pull/38459))
* Added support for Trimming and AOT.
  ([#38459](https://github.com/Azure/azure-sdk-for-net/pull/38459))

### Bugs Fixed

* Fixed an issue where `OriginalFormat` persisted in TraceTelemetry properties
  with IncludeFormattedMessage set to true on [
  OpenTelemetryLoggerOptions](https://github.com/open-telemetry/opentelemetry-dotnet/blob/main/src/OpenTelemetry/Logs/ILogger/OpenTelemetryLoggerOptions.cs)
  of the OpenTelemetry LoggerProvider. This fix prevents data duplication in
  message fields and properties.
  ([#39308](https://github.com/Azure/azure-sdk-for-net/pull/39308))

* Fixed an issue related to the processing of scopes that do not conform to a
  key-value pair structure.
  ([#39453](https://github.com/Azure/azure-sdk-for-net/pull/39453))
   * **Previous Behavior**: Logging a scope with a statement like
     `logger.BeginScope("SomeScopeValue")` would result in adding
     'SomeScopeValue' to the properties using a key that follows the pattern
     'scope->*'. Additionally, 'OriginalFormatScope_*' keys were used to handle
     formatted strings within the scope.
   * **New Behavior**:
     * Non-key-value pair scopes are no longer added to the properties,
       resulting in cleaner and more efficient log output.
     * 'OriginalFormatScope_*' keys have been removed.
     * In case of duplicate keys within the scopes, only the first entry is
     retained, while all subsequent duplicate entries are discarded.

* Resolved an issue where activity tags of various object types, including
  double, float, and others, were previously formatted using
  `CultureInfo.CurrentCulture`. This behavior caused inconsistencies in tag
  value formatting depending on the regional settings of the machine where the
  application was running. Such inconsistencies could lead to challenges in data
  analysis and cause test failures in environments with differing cultural
  settings. The fix ensures uniform and culture-independent formatting of
  activity tag values, aligning with consistent data representation.
  ([#39470](https://github.com/Azure/azure-sdk-for-net/issues/39470))

## 1.0.0 (2023-09-20)

### Bugs Fixed

* Fixed an issue during network failures which prevented the exporter to store
  the telemetry offline for retrying at a later time.
  ([#38832](https://github.com/Azure/azure-sdk-for-net/pull/38832))

### Other Changes

* Update OpenTelemetry dependencies
  ([#38430](https://github.com/Azure/azure-sdk-for-net/pull/38430))
  ([#38568](https://github.com/Azure/azure-sdk-for-net/pull/38568))
  - OpenTelemetry 1.6.0
  - OpenTelemetry.PersistentStorage.FileSystem 1.0.0

## 1.0.0-beta.14 (2023-08-09)

### Breaking Changes

* Location ip on server spans will now be set using `client.address` tag key on
  activity instead of `http.client_ip`.
  ([#37707](https://github.com/Azure/azure-sdk-for-net/pull/37707))
* Removing `ServiceVersion.V2020_09_15_Preview`. This is no longer in use and
  the exporter has already defaulted to the latest `ServiceVersion.v2_1`.
  ([#37996](https://github.com/Azure/azure-sdk-for-net/pull/37996))
* Remove Nullable Annotations from the Exporter's public API.
  ([#37996](https://github.com/Azure/azure-sdk-for-net/pull/37996))

### Bugs Fixed

* Fixed an issue causing no telemetry if SDK Version string exceeds max length.
  ([#37807](https://github.com/Azure/azure-sdk-for-net/pull/37807))

### Other Changes

* Update OpenTelemetry dependencies
  ([#37837](https://github.com/Azure/azure-sdk-for-net/pull/37837))
  - OpenTelemetry 1.5.1

## 1.0.0-beta.13 (2023-07-13)

### Features Added

* Added `ApplicationInsightsSampler` to the exporter, enabling users to customize the sampling rate using the `SamplingRatio` property.
  ([#36972](https://github.com/Azure/azure-sdk-for-net/pull/36972))

### Other Changes

* Updated Exporter to read v1.21.0 of the OpenTelemetry Semantic Conventions attributes for HTTP.
  For more information see [Semantic conventions for HTTP spans](https://github.com/open-telemetry/opentelemetry-specification/blob/v1.21.0/specification/trace/semantic_conventions/http.md).
  ([#37464](https://github.com/Azure/azure-sdk-for-net/pull/37464))
  ([#37357](https://github.com/Azure/azure-sdk-for-net/pull/37357))
* Update OpenTelemetry dependencies
  ([#36859](https://github.com/Azure/azure-sdk-for-net/pull/36859))
  - OpenTelemetry 1.5.0
* Remove metric namespace mapping.
  ([#36968](https://github.com/Azure/azure-sdk-for-net/pull/36968))

## 1.0.0-beta.12 (2023-06-06)

### Features Added

* Add support for Authenticated User Id.
  ([#36509](https://github.com/Azure/azure-sdk-for-net/pull/36509))
* Add `db.name` to custom properties.
  ([#36389](https://github.com/Azure/azure-sdk-for-net/pull/36389))

### Bugs Fixed

* Fixed an issue which resulted in standard metrics getting exported to backends other than Azure Monitor, when Azure Monitor metric exporter was used with other exporters such as otlp side by side.
  ([#36369](https://github.com/Azure/azure-sdk-for-net/pull/36369))

### Other Changes

* Removed `_OTELRESOURCE_` export from Logs and Metrics.
  ([#36430](https://github.com/Azure/azure-sdk-for-net/pull/36430))

## 1.0.0-beta.11 (2023-05-09)

### Features Added

* [Resource](https://github.com/open-telemetry/opentelemetry-specification/blob/main/specification/resource/sdk.md) attributes will now be exported as custom dimensions on Metric telemetry with the name `_OTELRESOURCE_`. This Metric will be included in every batch of telemetry items sent to the ingestion service. ([#36063](https://github.com/Azure/azure-sdk-for-net/pull/36063))

### Other Changes

* Update OpenTelemetry dependencies
  ([#35664](https://github.com/Azure/azure-sdk-for-net/pull/35664))
  - OpenTelemetry.PersistentStorage.FileSystem 1.0.0-beta2

## 1.0.0-beta.10 (2023-04-11)

### Bugs Fixed

- Fixed an issue of when using ILogger to log an Exception a custom message would override the exception message.
  ([#33860](https://github.com/Azure/azure-sdk-for-net/pull/33860))

## 1.0.0-beta.9 (2023-03-14)

### Other Changes

- Changed Attach Statsbeat name as per spec
- Upgraded dependent `Azure.Core` to `1.30.0` due to an [issue in `ArrayBackedPropertyBag`](https://github.com/Azure/azure-sdk-for-net/pull/34800) in `Azure.Core` version `1.29.0`.

## 1.0.0-beta.8 (2023-03-07)

### Features Added

* AAD can now be configured via `AzureMonitorExporterOptions`
  ([#34555](https://github.com/Azure/azure-sdk-for-net/pull/34555))

* Connection String can now be provided via
  `APPLICATIONINSIGHTS_CONNECTION_STRING` environment variable
  ([#34275](https://github.com/Azure/azure-sdk-for-net/pull/34275))

* `dependencies\duration` and `requests\duration` standard metrics will now be
  exported by default when trace exporter is used alongside metric exporter
  ([#34010](https://github.com/Azure/azure-sdk-for-net/pull/34010))
  ([#33955](https://github.com/Azure/azure-sdk-for-net/pull/33955))

* Added support for named options ([#33803](https://github.com/Azure/azure-sdk-for-net/pull/33803))

### Bugs Fixed

* Fixed an issue of missing logs due to unhandled exception. ([#34423](https://github.com/Azure/azure-sdk-for-net/pull/34423))

### Other Changes

* Update OpenTelemetry dependencies
  ([#34551](https://github.com/Azure/azure-sdk-for-net/pull/34551))
  - OpenTelemetry 1.4.0

## 1.0.0-beta.7 (2023-02-07)

### Features Added

* Added support for parsing AADAudience from ConnectionString ([#33593](https://github.com/Azure/azure-sdk-for-net/pull/33593))
* Activity Events (SpanEvents), except those representing Exception, will be exported to TraceTelemetry table ([#32980](https://github.com/Azure/azure-sdk-for-net/pull/32980))
  Exceptions reported via ActivityEvents will continue to be exported to ExceptionTelemetry table

### Bugs Fixed

* 4xx errors on Request telemetry will now be reported as failures ([#33617](https://github.com/Azure/azure-sdk-for-net/pull/33617))

### Other Changes

* Update OpenTelemetry dependencies
  ([#33859](https://github.com/Azure/azure-sdk-for-net/pull/33859))
  - OpenTelemetry 1.4.0-rc.3

## 1.0.0-beta.6 (2023-01-10)

### Features Added

* AAD Support ([#32986](https://github.com/Azure/azure-sdk-for-net/pull/32986))

### Other Changes

* Update OpenTelemetry dependencies
  ([#33152](https://github.com/Azure/azure-sdk-for-net/pull/33152))
  - OpenTelemetry 1.4.0-rc.1

## 1.0.0-beta.5 (2022-11-08)

### Features Added

* Add support for exporting Histogram Min and Max ([#32072](https://github.com/Azure/azure-sdk-for-net/pull/32072))
* Add support for exporting UpDownCounter and ObservableUpDownCounter ([#32170](https://github.com/Azure/azure-sdk-for-net/pull/32170))

### Other Changes

* Update OpenTelemetry dependencies ([#32047](https://github.com/Azure/azure-sdk-for-net/pull/32047))
  - OpenTelemetry v1.4.0-beta.2
* Debugging Output now includes Telemetry sent from storage ([#32172](https://github.com/Azure/azure-sdk-for-net/pull/32172))

## 1.0.0-beta.4 (2022-10-07)

### Features Added

* A public "AddAzureMonitorExporter" method is now available for all three signals
  - `AddAzureMonitorTraceExporter()` for Traces (available in previous version)
  - `AddAzureMonitorMetricExporter()` for Metrics ([#26651](https://github.com/Azure/azure-sdk-for-net/pull/26651))
  - `AddAzureMonitorLogExporter()` for Logs ([#26355](https://github.com/Azure/azure-sdk-for-net/pull/26355))
* Added support for offline storage when ingestion endpoint is unavailable. This is enabled by default.
  - Default directory is "Microsoft\AzureMonitor" ([#31073](https://github.com/Azure/azure-sdk-for-net/pull/31073))
  - Users may override the default location by setting `AzureMonitorExporterOptions.StorageDirectory` ([#26494](https://github.com/Azure/azure-sdk-for-net/pull/26494))
  - Users may disable by setting `AzureMonitorExporterOptions.DisableOfflineStorage` ([#28446](https://github.com/Azure/azure-sdk-for-net/pull/28446))
* Added support for exception telemetry from ILogger ([#26670](https://github.com/Azure/azure-sdk-for-net/pull/26670))
* Support for exporting Activity exception event ([#29676](https://github.com/Azure/azure-sdk-for-net/pull/29676))
* Added support for sampling using [Application Insights based sampler](https://www.nuget.org/packages/OpenTelemetry.Extensions.AzureMonitor/) ([#31118](https://github.com/Azure/azure-sdk-for-net/pull/31118))

### Breaking Changes

* Request and Dependency Success criteria will now be decided based on
  `Activity.Status` ([#31024](https://github.com/Azure/azure-sdk-for-net/pull/31024))
* Changed `AzureMonitorTraceExporter` to internal ([#31067](https://github.com/Azure/azure-sdk-for-net/pull/31067))

### Bugs Fixed

* Fix shared RoleName/RoleInstance between Trace and Log Exporter ([#26438](https://github.com/Azure/azure-sdk-for-net/pull/26438))

### Other Changes

* Update OpenTelemetry dependencies ([#31065](https://github.com/Azure/azure-sdk-for-net/pull/31065))
  - OpenTelemetry v1.3.1
  - OpenTelemetry.Extensions.PersistentStorage v1.0.0-beta.1

## 1.0.0-beta.3 (2021-10-04)

* [Update SdkVersion to include pre-release part](https://github.com/Azure/azure-sdk-for-net/pull/24290)
* [Remove otel.status_code from custom properties](https://github.com/Azure/azure-sdk-for-net/pull/24250)
* [Update Request operation name to use http.route/http.url path](https://github.com/Azure/azure-sdk-for-net/pull/24222)
* [Update Http Dependency name to httpUrl path and target for Db dependency](https://github.com/Azure/azure-sdk-for-net/pull/24211)
* [Rename EventSource](https://github.com/Azure/azure-sdk-for-net/pull/24176)
* [Update Request Name to match Operation Name](https://github.com/Azure/azure-sdk-for-net/pull/24059)
* [Fix success field logic for request and dependency](https://github.com/Azure/azure-sdk-for-net/pull/23757)
* [Default cloud_RoleInstance to HostName](https://github.com/Azure/azure-sdk-for-net/pull/23592)
* [Add InProc dependency type and update Db target mapping](https://github.com/Azure/azure-sdk-for-net/pull/23541)
* [Add ai.location.ip and ai.user.userAgent mapping](https://github.com/Azure/azure-sdk-for-net/pull/23524)
* [Operation name mapping for ActivityKind = SERVER](https://github.com/Azure/azure-sdk-for-net/pull/23448)
* [Update Dependency Type and Target mapping for Http and Db](https://github.com/Azure/azure-sdk-for-net/pull/23330)
* [Update Http Request mapping](https://github.com/Azure/azure-sdk-for-net/pull/23206)
* [Add ActivityLinks Support](https://github.com/Azure/azure-sdk-for-net/pull/23110)
* [Update OpenTelemetry Package versions](https://github.com/Azure/azure-sdk-for-net/pull/23059)

## 1.0.0-beta.2 (2021-03-04)

* [Set Remote Dependency Telemetry semantics](https://github.com/Azure/azure-sdk-for-net/issues/17026)
* [Supports sending EventSource and Telemetry output to the debug trace](https://github.com/Azure/azure-sdk-for-net/issues/16893)

## 1.0.0-beta.1 (2020-11-06)

* Initial release of Azure Monitor Exporter for [OpenTelemetry .NET](https://github.com/open-telemetry/opentelemetry-dotnet)

This is a beta version, so breaking changes are possible in subsequent releases as we improve the product. To provide feedback, please submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).
