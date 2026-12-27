# Release History

## 1.2.0-beta.2 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.2.0-beta.1 (2026-12-14)

### Features Added

- Added support for API version `2026-07-01` and Advisor recommendation operation links on Resource Health events.

### Breaking Changes

- Some positional-prefix calls to `ArmResourceHealthModelFactory.ResourceHealthEventData` from version `1.1.0` require named arguments because `advisorRecommendations` now precedes `eventSource`.

## 1.1.0 (2026-06-28)

### Features Added

- Upgraded API version to 2025-05-01.

### Other Changes

- Upgraded dependent Azure.Core to 1.59.0.
- Upgraded dependent Azure.ResourceManager to 1.14.0.

## 1.1.0-beta.5 (2025-08-21)

### Features Added

- Make `Azure.ResourceManager.ResourceHealth` AOT-compatible

## 1.1.0-beta.4 (2025-03-11)

### Features Added

- Enable the new model serialization by using the System.ClientModel, refer this [document](https://aka.ms/azsdk/net/mrw) for more details.
- Exposed `JsonModelWriteCore` for model serialization procedure.

## 1.1.0-beta.3 (2023-11-30)

### Features Added

- Enable mocking for extension methods, refer this [document](https://aka.ms/azsdk/net/mocking) for more details.

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to 1.9.0.

## 1.1.0-beta.2 (2023-10-31)

### Features Added

- Model Event has a new parameter arg_query
- Model Event has a new parameter event_sub_type
- Model Event has a new parameter maintenance_id
- Model Event has a new parameter maintenance_type
- Model EventImpactedResource has a new parameter maintenance_end_time
- Model EventImpactedResource has a new parameter maintenance_start_time
- Model EventImpactedResource has a new parameter resource_group
- Model EventImpactedResource has a new parameter resource_name
- Model EventImpactedResource has a new parameter status

### Other Changes

- Upgraded API version to `2023-10-01-preview`

## 1.1.0-beta.1 (2023-05-31)

### Features Added

- Enable the model factory feature for model mocking, more information can be found [here](https://azure.github.io/azure-sdk/dotnet_introduction.html#dotnet-mocking-factory-builder).

### Other Changes

- Upgraded dependent Azure.Core to 1.32.0.
- Upgraded dependent Azure.ResourceManager to 1.6.0.

## 1.0.0 (2023-05-06)

This package is the first stable release of the Azure Resource Health management library.

### Features Added

- Upgraded API version to `2022-10-01`.

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to `1.2.0`.
- Upgraded dependent `Azure.Core` to `1.4.0`.

## 1.0.0-beta.1 (2023-02-21)

### General New Features

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
