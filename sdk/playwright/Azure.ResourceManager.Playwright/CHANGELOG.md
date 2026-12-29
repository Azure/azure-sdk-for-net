# Release History

## 1.1.0-beta.3 (2026-12-24)

### Features Added

- Upgraded the service API version to `2026-12-01-preview`.
- Added workspace settings for subnet connectivity, session artifacts, storage managed identity, browser proxy, browser profiles, and web bot authentication.
- Added long-running `PlaywrightWorkspaceResource.Update` and `UpdateAsync` overloads that take a `WaitUntil` argument and return `ArmOperation<PlaywrightWorkspaceResource>` and `Task<ArmOperation<PlaywrightWorkspaceResource>>`, respectively. Pass `WaitUntil.Completed` and read the operation's `Value` to access the updated workspace. Existing `Response<PlaywrightWorkspaceResource>`-returning overloads remain supported and wait for completion.

### Breaking Changes

- Workspace updates now follow the service's long-running PATCH semantics, including when an older API version is selected. The legacy `Update` and `UpdateAsync` signatures remain available, but wait for the new long-running operation instead of preserving the previous synchronous request path.
- The fallback paths in `AddTag`, `SetTags`, and `RemoveTag`, and their async counterparts, call the new long-running update overloads rather than overrides of the legacy update overloads.

### Bugs Fixed

- Fixed long-running workspace updates failing when a transport closes polling response streams on disposal.
- Fixed long-running workspace updates leaking intermediate responses or responses with malformed polling content.
- Fixed workspace operations disposing caller-visible responses after interrupted waits or immediate-result conversion failures.
- Fixed concurrent status updates disposing polling responses during delay calculation.

## 1.1.0-beta.2 (2026-06-23)

### Other Changes

- Upgraded dependent Azure.Core to 1.59.0.
- Upgraded dependent Azure.ResourceManager to 1.14.0.

## 1.1.0-beta.1 (2026-04-06)

### Features Added

- Upgraded API version to `2026-02-01-preview`.
  - `PlaywrightWorkspaceData` added property `Identity` of type `ManagedServiceIdentity`.
  - `PlaywrightWorkspacePatch` added property `Identity` of type `ManagedServiceIdentity`.
  - `PlaywrightWorkspaceProperties` added property `Reporting` of type `PlaywrightEnablementStatus?`.
  - `PlaywrightWorkspaceProperties` added property `StorageUri` of type `Uri`.
  - `PlaywrightWorkspaceUpdateProperties` added property `Reporting` of type `PlaywrightEnablementStatus?`.
  - `PlaywrightWorkspaceUpdateProperties` added property `StorageUri` of type `Uri`.

## 1.0.0 (2025-09-05)

### Features Added

First stable release for api-version 2025-09-01.

## 1.0.0-beta.1 (2025-07-30)

### Features Added

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://docs.microsoft.com//dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
