# Release History

## 1.1.0-beta.1 (Unreleased)

### Features Added

- Added support for service API version `2026-05-01-preview`, which is now the default.
- Added solution deployments, solution and configuration-template metadata and schemas, and hierarchy configuration metadata and versions.
- Added bulk solution review, unstaging, hierarchy selection, and solution stage and job state information.

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.0.1 (2026-06-30)

### Other Changes

- Upgraded dependent Azure.Core to 1.59.0.
- Upgraded dependent Azure.ResourceManager to 1.14.0.

## 1.0.0 (2025-09-01)

### Features Added

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://docs.microsoft.com//dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
