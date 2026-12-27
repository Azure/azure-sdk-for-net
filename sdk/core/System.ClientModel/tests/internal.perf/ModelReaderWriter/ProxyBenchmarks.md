# ModelReaderWriter proxy benchmarks

`ProxyResolutionBenchmark` measures what proxy resolution costs on `ModelReaderWriter.Read<T>` and
`ModelReaderWriter.Write<T>` with JSON (`J`) options. Run it from the repository root in PowerShell:

```powershell
$project = 'sdk\core\System.ClientModel\tests\internal.perf\System.ClientModel.Tests.Internal.Perf.csproj'
$env:UseProjectReferenceToAzureClients = 'true' # Also inherited by generated BenchmarkDotNet builds.
dotnet build $project -c Release -f net10.0 /p:UseProjectReferenceToAzureClients=true

# Smoke test: checks every fixture, but isn't performance evidence.
dotnet run --no-build --project $project -c Release -f net10.0 -- --filter '*ProxyResolutionBenchmark*' --job Dry

# Measurement.
dotnet run --no-build --project $project -c Release -f net10.0 -- --filter '*ProxyResolutionBenchmark*' --launchCount 2 --warmupCount 5 --iterationCount 15 --exporters json
```

Use `*ProxyResolutionBenchmark.Read_*` or `*ProxyResolutionBenchmark.Write_*` to run one category. The benchmark's job
doesn't change the host's power plan.

## Scenarios

Every operation reads or writes the same seven-property class and payload with reused options. Building the payload and
model, adding proxies, and checking the fixtures happen in global setup. Proxies are added for `BenchmarkModel`, so a
lookup miss checks `BenchmarkModel` and then `System.Object` before the model's own serialization runs. The
`DerivedModel` scenarios write a `DerivedBenchmarkModel` through the same proxies, which adds one base-class lookup.

| Suffix | Proxies | Model types with proxies | Proxy that handles the model |
| --- | ---: | ---: | --- |
| NoProxy | 0 | 0 | none |
| Direct_1Key | 1 | 1 | the only proxy, which handles every model |
| Direct_10Keys | 10 | 10 | the one for `BenchmarkModel`; the other nine are for other types |
| LookupMiss_1OtherKey | 1 | 1 | none; the proxy is for another type |
| LookupMiss_10OtherKeys | 10 | 10 | none; every proxy is for another type |
| Conditional_1Entry | 1 | 1 | the only proxy |
| Conditional_FirstOf10 | 10 | 1 | the first |
| Conditional_LastOf10 | 10 | 1 | the tenth |
| AllDecline_1Entry | 1 | 1 | none; one `CanHandle` call |
| AllDecline_10Entries | 10 | 1 | none; ten `CanHandle` calls |
| DerivedModel_LastOf10 (write only) | 10 | 1 | the tenth, through the base class |
| DerivedModel_AllDecline_10Entries (write only) | 10 | 1 | none; ten `CanHandle` calls through the base class |

Conditional proxies check the `"type"` discriminator with `Utf8JsonReader` on reads and compare the model's
discriminator on writes. Read and write baselines are grouped separately, so ratios never compare a read with a write.
Writes that select a proxy allocate one small object that binds the proxy to the model. BenchmarkDotNet's `Allocated`
column is bytes allocated per operation, not memory held by the added proxies.
