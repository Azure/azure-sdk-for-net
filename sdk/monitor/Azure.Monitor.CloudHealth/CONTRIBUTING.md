# Contributing

See the [repository contributing guide](https://github.com/Azure/azure-sdk-for-net/blob/main/CONTRIBUTING.md) for prerequisites and general build instructions.

## Testing

Live tests are opt-in and skipped unless `AZURE_TEST_MODE=Live`. They query an existing health model with a root entity and do not provision resources.

Set `CLOUDHEALTH_ENDPOINT` to the model's data-plane URL. Configure `AZURE_TENANT_ID`, `AZURE_CLIENT_ID`, and `AZURE_CLIENT_SECRET` for an application with data-plane access using the [shared authentication guidance](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/identity/Azure.Identity/README.md#service-principal-with-secret).

From the repository root:

```bash
export AZURE_TEST_MODE=Live
export AZURE_DISABLE_BOOTSTRAPPING=true
dotnet test sdk/monitor/Azure.Monitor.CloudHealth/tests/Azure.Monitor.CloudHealth.Tests.csproj \
  --framework net10.0 --filter "FullyQualifiedName~CloudHealthLiveTests"
```

On Apple Silicon, append `-- RunConfiguration.TargetPlatform=ARM64` to the command.

## Test resources

The [test resource template](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/monitor/Azure.Monitor.CloudHealth/test-resources.bicep) provisions a health model with exactly two entities (`root` and `child`), a `root -> child` relationship, and model-scoped Reader access for the test identity. It creates no monitoring workspaces or signal sources.

The [live-test pipeline](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/monitor/Azure.Monitor.CloudHealth/tests.yml) deploys and cleans up these resources. For local deployment and cleanup, follow the [shared test resource guide](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/common/TestResources/README.md). Local tests can still use an existing model.
