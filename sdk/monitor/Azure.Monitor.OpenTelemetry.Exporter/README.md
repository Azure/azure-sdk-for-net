# Azure Monitor Exporter client library for .NET

The [OpenTelemetry .NET](https://github.com/open-telemetry/opentelemetry-dotnet) exporters which send [telemetry data](https://learn.microsoft.com/azure/azure-monitor/app/data-model) to [Azure Monitor](https://learn.microsoft.com/azure/azure-monitor/app/app-insights-overview) following the [OpenTelemetry Specification](https://github.com/open-telemetry/opentelemetry-specification).

## Getting started

### Prerequisites

- **Azure Subscription:**  To use Azure services, including Azure Monitor Exporter for [OpenTelemetry .NET](https://github.com/open-telemetry/opentelemetry-dotnet), you'll need a subscription.  If you do not have an existing Azure account, you may sign up for a [free trial](https://azure.microsoft.com/free/dotnet/) or use your [Visual Studio Subscription](https://visualstudio.microsoft.com/subscriptions/) benefits when you [create an account](https://azure.microsoft.com/account).
- **Azure Application Insights Connection String:** To send telemetry data to the monitoring service you'll need connection string from Azure Application Insights. If you are not familiar with creating Azure resources, you may wish to follow the step-by-step guide for [Create an Application Insights resource](https://learn.microsoft.com/azure/azure-monitor/app/create-new-resource) and [copy the connection string](https://learn.microsoft.com/azure/azure-monitor/app/sdk-connection-string?tabs=net#find-your-connection-string).

### Migrating from Application Insights SDK

If you are currently using the Application Insights SDK and want to migrate to OpenTelemetry, please follow our [migration guide](https://learn.microsoft.com/azure/azure-monitor/app/opentelemetry-dotnet-migrate?tabs=console).

### Already using OpenTelemetry?

If you are currently using OpenTelemetry and want to send telemetry data to Azure Monitor, please follow our [getting started guide](https://learn.microsoft.com/azure/azure-monitor/app/opentelemetry-enable?tabs=net).

### Install the package

#### Latest Version: [![Nuget](https://img.shields.io/nuget/vpre/Azure.Monitor.OpenTelemetry.Exporter.svg)](https://www.nuget.org/packages/Azure.Monitor.OpenTelemetry.Exporter/)

Install the Azure Monitor Exporter for OpenTelemetry .NET with [NuGet](https://www.nuget.org/):
```dotnetcli
dotnet add package Azure.Monitor.OpenTelemetry.Exporter
```

#### Nightly builds

Nightly builds are available from this repo's [dev feed](https://github.com/Azure/azure-sdk-for-net/blob/main/CONTRIBUTING.md#nuget-package-dev-feed).
These are provided without support and are not intended for production workloads.

### Add the Exporter (per signal)

The following examples demonstrate how to add the `AzureMonitorExporter` to your OpenTelemetry configuration.

It's important to keep the `TracerProvider`, `MeterProvider`, and `LoggerFactory` instances active throughout the process lifetime. These must be properly disposed when your application is shutting down to flush any remaining telemetry items.

- Traces
    ```csharp
    var tracerProvider = Sdk.CreateTracerProviderBuilder()
        .AddAzureMonitorTraceExporter(options => options.ConnectionString = "InstrumentationKey=00000000-0000-0000-0000-000000000000")
        .Build();
    ```

  For a complete example see [TraceDemo.cs](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/monitor/Azure.Monitor.OpenTelemetry.Exporter/tests/Azure.Monitor.OpenTelemetry.Exporter.Demo/Traces/TraceDemo.cs).

- Metrics
    ```csharp
    var meterProvider = Sdk.CreateMeterProviderBuilder()
        .AddAzureMonitorMetricExporter(options => options.ConnectionString = "InstrumentationKey=00000000-0000-0000-0000-000000000000")
        .Build();
    ```

  For a complete example see [MetricDemo.cs](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/monitor/Azure.Monitor.OpenTelemetry.Exporter/tests/Azure.Monitor.OpenTelemetry.Exporter.Demo/Metrics/MetricDemo.cs).

- Logs
    ```csharp
    var loggerFactory = LoggerFactory.Create(builder =>
    {
        builder.AddOpenTelemetry(logging =>
        {
            logging.AddAzureMonitorLogExporter(options => options.ConnectionString = "InstrumentationKey=00000000-0000-0000-0000-000000000000");
        });
    });
    ```

  For a complete example see [LogDemo.cs](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/monitor/Azure.Monitor.OpenTelemetry.Exporter/tests/Azure.Monitor.OpenTelemetry.Exporter.Demo/Logs/LogDemo.cs).

### Add the Exporter for all signals

Starting with the `1.4.0-beta.3` version you can use the cross-cutting `UseAzureMonitorExporter` extension to simplify registration of the OTLP exporter for all signals (traces, metrics, and logs).

> [!NOTE]
> The cross cutting extension is currently only available when using the `AddOpenTelemetry` extension in the
  [OpenTelemetry.Extensions.Hosting](https://www.nuget.org/packages/OpenTelemetry.Extensions.Hosting) package.

The following example demonstrates how to add the `AzureMonitorExporter` to your OpenTelemetry configuration by using a single API.
To use this API, you need to add OpenTelemetry to a `ServiceCollection`.
This approach will also enable LiveMetrics.
LiveMetrics can be disabled by setting `options.EnableLiveMetrics = false`.

```csharp
appBuilder.Services.AddOpenTelemetry()
    .UseAzureMonitorExporter(options => {
        options.ConnectionString = "InstrumentationKey=00000000-0000-0000-0000-000000000000";
    });
```

### Authenticate the client

Azure Active Directory (AAD) authentication is an optional feature that can be used with the Azure Monitor Exporter.
This is made easy with the [Azure Identity library](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/identity/Azure.Identity/README.md), which provides support for authenticating Azure SDK clients with their corresponding Azure services.

There are two options to enable AAD authentication. Note that if both have been set AzureMonitorExporterOptions will take precedence.

1. Set your `Credential` to the `AzureMonitorExporterOptions`.

    ```csharp
    var credential = new DefaultAzureCredential();

    var tracerProvider = Sdk.CreateTracerProviderBuilder()
        .AddAzureMonitorTraceExporter(options =>
        {
            options.ConnectionString = "InstrumentationKey=00000000-0000-0000-0000-000000000000";
            options.Credential = credential;
        })
        .Build();
    ```

2. Provide your `Credential` to the AddAzureMonitorExporter method.

    ```csharp
    var credential = new DefaultAzureCredential();

    var tracerProvider = Sdk.CreateTracerProviderBuilder()
        .AddAzureMonitorTraceExporter(options => options.ConnectionString = "InstrumentationKey=00000000-0000-0000-0000-000000000000", credential)
        .Build();
    ```

## Key concepts

Some key concepts for .NET include:

- [Overview of .NET distributed tracing](https://learn.microsoft.com/dotnet/core/diagnostics/distributed-tracing):
  Distributed tracing is a diagnostic technique that helps engineers localize failures and performance issues within applications, especially those that may be distributed across multiple machines or processes.

- [Overview of Logging in .NET](https://learn.microsoft.com/dotnet/core/extensions/logging):
  .NET supports a logging API that works with a variety of built-in and third-party logging providers.

Some key concepts for Azure Monitor include:

- [IP Addresses used by Azure Monitor](https://learn.microsoft.com/azure/azure-monitor/app/ip-addresses#outgoing-ports):
  This exporter sends traces to the configured Azure Monitor Resource using HTTPS.
  You might need to know IP addresses if the app or infrastructure that you're monitoring is hosted behind a firewall.

Some key concepts for OpenTelemetry include:

- [OpenTelemetry](https://opentelemetry.io/):
  OpenTelemetry is a set of libraries used to collect and export telemetry data
  (metrics, logs, and traces) for analysis in order to understand your software's performance and behavior.

- [Instrumentation](https://github.com/open-telemetry/opentelemetry-specification/blob/master/specification/overview.md#instrumentation-libraries):
  The ability to call the OpenTelemetry API directly by any application is
  facilitated by instrumentation. A library that enables OpenTelemetry observability for another library is called an Instrumentation Library.

- [Tracing Signal](https://github.com/open-telemetry/opentelemetry-specification/blob/main/specification/overview.md#tracing-signal):
  Trace refers to distributed tracing. It can be thought of as a directed acyclic graph (DAG) of Spans, where the edges between Spans are defined as parent/child relationship.

- [Sampling](https://github.com/open-telemetry/opentelemetry-specification/blob/master/specification/trace/sdk.md#sampling):
  Sampling is a mechanism to control the noise and overhead introduced by OpenTelemetry by reducing the number of samples of traces collected and sent to the backend.
  **Default Sampling**: By default, the Azure Monitor Exporter uses `RateLimitedSampler` with a rate of 5.0 traces per second. This provides cost-effective telemetry collection for most applications. To change the sampling behavior:

    - **For rate-limited sampling**: Set `TracesPerSecond` in `AzureMonitorExporterOptions`:

      ```csharp
      .AddAzureMonitorTraceExporter(options => {
          options.TracesPerSecond = 10.0; // Sample 10 traces per second
      })
      ```

    - **For percentage-based sampling**: Set `SamplingRatio` and clear `TracesPerSecond`:

      ```csharp
      .AddAzureMonitorTraceExporter(options => {
          options.SamplingRatio = 0.5f; // Sample 50% of traces
          options.TracesPerSecond = null;
      })
      ```

    - **Via environment variables**:

      ```
      OTEL_TRACES_SAMPLER=microsoft.rate_limited
      OTEL_TRACES_SAMPLER_ARG=10
      ```

      or

      ```
      OTEL_TRACES_SAMPLER=microsoft.fixed_percentage
      OTEL_TRACES_SAMPLER_ARG=0.5
      ```

- [Metric Signal](https://github.com/open-telemetry/opentelemetry-specification/blob/main/specification/overview.md#metric-signal):
  OpenTelemetry allows to record raw measurements or metrics with predefined aggregation and a set of attributes (dimensions).

- [Log Signal](https://github.com/open-telemetry/opentelemetry-specification/blob/main/specification/overview.md#log-signal):
  A recording of an event. Typically the record includes a timestamp indicating when the event happened as well as other data that describes what happened, where it happened, etc.

For more information on the OpenTelemetry project, please review the [OpenTelemetry Specifications](https://github.com/open-telemetry/opentelemetry-specification).

### Custom property truncation

Span, span event, log record, and log scope attributes are exported as custom properties. Keys longer than 150 characters are dropped, and values are truncated to the following lengths (in characters):

| Attributes | Max length |
| --- | --- |
| `gen_ai.input.messages`, `gen_ai.output.messages` | 256 KiB (`256 * 1024`); 4 MiB (`4 * 1024 * 1024`) when the `gen_ai_input_output_limit_increase` experimental switch is enabled |
| `gen_ai.system_instructions`, `gen_ai.tool.definitions`, `gen_ai.tool.call.arguments`, `gen_ai.tool.call.result`, `gen_ai.evaluation.explanation` | 256 KiB (`256 * 1024`) |
| All other attributes | 8 KiB (`8 * 1024`) |

Values truncated at these limits are cut at the character boundary, so a truncated JSON value is no longer valid JSON.

#### Larger GenAI input and output messages (experimental)

GenAI input and output messages can carry multimodal content, such as base64-encoded images or audio, that exceeds 256 KiB. To keep `gen_ai.input.messages` and `gen_ai.output.messages` up to 4 MiB, enable the `Azure.Monitor.OpenTelemetry.Exporter.Experimental.gen_ai_input_output_limit_increase` `AppContext` switch. It is read once, so set it before building your providers:

```csharp
AppContext.SetSwitch("Azure.Monitor.OpenTelemetry.Exporter.Experimental.gen_ai_input_output_limit_increase", true);
```

Or declare it in `runtimeconfig.template.json` so that it is baked into the application:

```json
{
  "configProperties": {
    "Azure.Monitor.OpenTelemetry.Exporter.Experimental.gen_ai_input_output_limit_increase": true
  }
}
```

The same setting can be declared in the project file with `<RuntimeHostConfigurationOption Include="Azure.Monitor.OpenTelemetry.Exporter.Experimental.gen_ai_input_output_limit_increase" Value="true" />`.

On .NET Framework, which does not use `runtimeconfig.json`, declare it in `app.config` or `web.config` instead:

```xml
<configuration>
  <runtime>
    <AppContextSwitchOverrides value="Azure.Monitor.OpenTelemetry.Exporter.Experimental.gen_ai_input_output_limit_increase=true" />
  </runtime>
</configuration>
```

With the switch enabled, multimodal messages can produce large telemetry items. Telemetry is sent uncompressed, up to 512 items per request, and the offline storage cap (50 MiB) is not configurable. If you capture such content, consider limiting content capture in your GenAI instrumentation, or increasing `AzureMonitorExporterOptions.Retry.NetworkTimeout` for slow networks.

## Telemetry delivery on shutdown

Uploading telemetry takes an ingestion round trip, which can take several seconds. A process that
exits before that completes would lose whatever was still buffered. To avoid that, shutdown writes
pending telemetry to persistent storage first and leaves delivery to a background upload, either in
the remaining moments of this process or in a later run.

Nothing needs to be configured for this. The defaults below apply as soon as offline storage is
enabled, which it is unless you set `DisableOfflineStorage`.

Use a private `StorageDirectory` whose path contains no symbolic links or Windows junctions.
If the exporter cannot use a storage directory, it can still send telemetry directly, but it
cannot save failed transmissions there for retry.

### What happens by default

| Operation | Behavior | Time added to the operation |
| --- | --- | --- |
| `Shutdown()` | Writes pending telemetry to disk, starts a background upload, does not wait for it | file write only |
| `Dispose()` | Same, but waits up to the drain budget for the upload to finish | up to 2 seconds |
| `ForceFlush()` | Uploads directly, without going through storage | until ingestion answers |

`Shutdown()` and `Dispose()` differ because OpenTelemetry passes a different timeout for each:
`Shutdown()` passes `Timeout.Infinite`, which is treated as "do not block exit", while `Dispose()`
passes a 5 second grace period, part of which is spent trying to deliver before exit.

`ForceFlush()` is left alone because callers that flush explicitly are usually asking for delivery,
not durability. It is bounded only by `Retry.NetworkTimeout`, which defaults to 100 seconds.

### Changing the behavior

All three settings are `AppContext` values. Set them before building your providers, or declare them
in `runtimeconfig.template.json` so they are baked into the application:

```json
{
  "configProperties": {
    "Azure.Monitor.OpenTelemetry.Exporter.ShutdownDrainBudgetMilliseconds": 0
  }
}
```

Equivalently, in code:

```csharp
AppContext.SetData("Azure.Monitor.OpenTelemetry.Exporter.ShutdownDrainBudgetMilliseconds", 0);
AppContext.SetSwitch("Azure.Monitor.OpenTelemetry.Exporter.PersistOnForceFlush", true);
```

| Setting | Type | Default | Effect |
| --- | --- | --- | --- |
| `...ShutdownDrainBudgetMilliseconds` | int | `2000` | How long `Dispose()` may wait for the background upload |
| `...PersistOnForceFlush` | switch | `false` | Makes `ForceFlush()` persist instead of upload |
| `...DisablePersistOnShutdown` | switch | `false` | Restores the previous behavior: shutdown uploads and blocks |

Raising the drain budget has a ceiling. `Dispose()` only ever grants the drain what is left of the
five second grace period OpenTelemetry gives it, and `Shutdown()` does not wait on the drain at all,
so a value above about five seconds behaves the same as five seconds.

### Choosing a value for your application

**Command-line tools and other short-lived processes** care about exit latency, and there will be a
later run to deliver the backlog. Set the drain budget to `0` so exit costs only the file write:

```json
{ "configProperties": { "Azure.Monitor.OpenTelemetry.Exporter.ShutdownDrainBudgetMilliseconds": 0 } }
```

Be aware of the trade-off: with a budget of `0`, a process that always exits within a few hundred
milliseconds may never finish an upload, so telemetry accumulates on disk until some run lives long
enough to drain it. Ingestion rejects telemetry older than 48 hours. If your tool runs briefly and
infrequently, prefer a small non-zero budget such as `500` over `0`.

**Single-run CI jobs** have no later run, and the agent is usually discarded when the job ends, so
anything left on disk is gone. Block until ingestion answers by disabling the feature and bounding
the network timeout instead:

```csharp
AppContext.SetSwitch("Azure.Monitor.OpenTelemetry.Exporter.DisablePersistOnShutdown", true);

builder.AddAzureMonitorTraceExporter(options =>
{
    options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);
});
```

**Long-running services** should keep the defaults. The 2 second budget fits inside a typical
graceful shutdown window and delivers the final batch without leaving it for a restart.

**Multiple applications on one machine** should each set `StorageDirectory` to a separate path.
Concurrent processes may share a directory safely, but separate directories keep one application's
backlog from filling another's storage quota.

**One application made of several processes or entry points** may find its telemetry split across
several storage directories, because the directory name is derived from the process name and
application base directory. A component that runs rarely then never drains its own backlog. Give
each component the same `Azure.Monitor.OpenTelemetry.Exporter.StorageSubDirectory` value so they
share one directory:

```json
{ "configProperties": { "Azure.Monitor.OpenTelemetry.Exporter.StorageSubDirectory": "my-app" } }
```

The value replaces only the process name and base directory in the name. The instrumentation key
and user name still contribute, so different users and Application Insights resources stay
isolated. Setting or changing the value moves storage to a new directory, and any backlog left in
the previous one is not delivered.

## Examples

Refer to [`Program.cs`](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/monitor/Azure.Monitor.OpenTelemetry.Exporter/tests/Azure.Monitor.OpenTelemetry.Exporter.Demo/Program.cs) for a complete demo.

### Log Scopes

Log [scopes](https://learn.microsoft.com/dotnet/core/extensions/logging#log-scopes) allow you to add additional properties to the logs generated by your application.
Although the Azure Monitor Exporter does support scopes, this feature is off by default in OpenTelemetry.
To leverage log scopes, you must explicitly enable them.

To include the scope with your logs, set `OpenTelemetryLoggerOptions.IncludeScopes` to `true` in your application's configuration:
```csharp
var loggerFactory = LoggerFactory.Create(builder =>
{
    builder.AddOpenTelemetry(logging =>
    {
        logging.AddAzureMonitorLogExporter(options => options.ConnectionString = "InstrumentationKey=00000000-0000-0000-0000-000000000000");
        logging.IncludeScopes = true;
    });
});
```

When using `ILogger` scopes, use a `List<KeyValuePair<string, object?>>` or `IReadOnlyList<KeyValue<string, object?>>` as the state for best performance.
All logs written within the context of the scope will include the specified information.
Azure Monitor will add these scope values to the Log's CustomProperties.
```csharp
List<KeyValuePair<string, object?>> scope =
[
    new("scopeKey", "scopeValue")
];

using (logger.BeginScope(scope))
{
    logger.LogInformation("Example message.");
}
```

In scenarios involving multiple scopes or a single scope with multiple key-value pairs, if duplicate keys are present,
only the first occurrence of the key-value pair from the outermost scope will be recorded.
However, when the same key is utilized both within a logging scope and directly in the log statement, the value specified in the log message template will take precedence.

### CustomEvents

Azure Monitor relies on OpenTelemetry's Log Signal to create CustomEvents.
For .NET, users will use ILogger and place an attribute named `"microsoft.custom_event.name"` in the message template.
Severity and CategoryName are not recorded in the CustomEvent.

#### via ILogger.Log methods

To send a CustomEvent via ILogger, include the `"microsoft.custom_event.name"` attribute in the message template.

Note: This example shows `LogInformation`, but any Log method can be used.
Severity is not recorded, but depending on your configuration it may be filtered out.
Users should take care to select a severity for CustomEvents that is not filtered out by their configuration.

```csharp
var loggerFactory = LoggerFactory.Create(builder =>
{
    builder.AddOpenTelemetry(logging =>
    {
        logging.AddAzureMonitorLogExporter();
    });
});

var logger = loggerFactory.CreateLogger(logCategoryName);
logger.LogInformation("{microsoft.custom_event.name} {key1} {key2}", "MyCustomEventName", "value1", "value2");
```

This example generates a CustomEvent structured like this:

```json
{
    "name": "Event",
    "data": {
        "baseType": "EventData",
        "baseData": {
            "name": "MyCustomEventName",
            "properties": {
                "key1": "value1",
                "key2": "value2"
            }
        }
    }
}
```

## Troubleshooting

The Azure Monitor exporter uses EventSource for its own internal logging. The exporter logs are available to any EventListener by opting into the source named "OpenTelemetry-AzureMonitor-Exporter".

OpenTelemetry also provides it's own [self-diagnostics feature](https://github.com/open-telemetry/opentelemetry-dotnet/blob/main/src/OpenTelemetry/README.md#troubleshooting) to collect internal logs.
An example of this is available in our demo project [here](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/monitor/Azure.Monitor.OpenTelemetry.Exporter/tests/Azure.Monitor.OpenTelemetry.Exporter.Demo/OTEL_DIAGNOSTICS.json).

## Next steps

For more information on Azure SDK, please refer to [this website](https://azure.github.io/azure-sdk/)

## Contributing

See [CONTRIBUTING.md](https://github.com/Azure/azure-sdk-for-net/blob/main/CONTRIBUTING.md) for details on contribution process.

## AOT (Ahead-of-Time) Support

This library supports usage in .NET applications compiled with [AOT (Ahead-of-Time) compilation](https://learn.microsoft.com/dotnet/core/deploying/native-aot/).
All core features of the Azure Monitor Exporter are compatible with AOT, including telemetry export for traces, metrics, and logs.

**Important:**  
While AOT is supported, automatic configuration binding from `appsettings.json` or other `IConfiguration` sources is **not** supported in AOT-compiled applications.
This is due to .NET limitations on reflection-based binding APIs (such as `ConfigurationBinder.Bind` and `Get<T>()`) in AOT scenarios.  
  
**Workaround:**  
In AOT scenarios, you can configure the Azure Monitor Exporter using one of the following approaches:

- **Environment Variable:** Set the `APPLICATIONINSIGHTS_CONNECTION_STRING` environment variable to configure the connection string.

- **Programmatic Configuration:** Set the `AzureMonitorExporterOptions` directly in your application code:
    ```csharp
    builder.Services.AddOpenTelemetry()
        .UseAzureMonitorExporter(options =>
        {
            options.ConnectionString = "<your-connection-string>";
            // Set other options as needed
        });
    ```

## Multi-endpoint routing with Microsoft Entra ID

With multi-endpoint routing enabled (the `Azure.Monitor.OpenTelemetry.EnableMultiEndpointRouting` AppContext switch), each telemetry item names its destination with the `microsoft.instrumentation_key` and `microsoft.ingestion_endpoint` attributes. To send to a resource that uses Microsoft Entra ID authentication:

- Add `microsoft.ingestion_auth = "aad"` to that resource's telemetry. Resources with local authentication disabled require it; telemetry without it is sent without a token.
- Set the same `AzureMonitorExporterOptions.Credential` on every exporter. One identity is used for all destinations and needs the Monitoring Metrics Publisher role on each resource that receives `"aad"` telemetry. Without a credential, `"aad"` telemetry is dropped.
- Outside the public cloud, set the audience:

    ```csharp
    AppDomain.CurrentDomain.SetData("Azure.Monitor.OpenTelemetry.Exporter.MultiEndpointAadAudience", "https://monitor.azure.cn/");
    ```
