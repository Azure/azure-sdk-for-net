# Release History

## 1.3.0-beta.5 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.3.0-beta.4 (2026-12-17)

### Features Added

- Upgraded the service API version to `2026-12-10-preview`.
- Added `ConfluentOfferDetail.SaasResourceId` (`ResourceIdentifier`) and the corresponding `ArmConfluentModelFactory.ConfluentOfferDetail` parameter for the ARM SaaS resource ID.

## 1.3.0-beta.3 (2026-12-14)

### Features Added

- Upgraded the service API version to `2026-10-21-preview`.
- Added Confluent monitor resources and tag rules for selecting Azure logs sent to Confluent.

### Bugs Fixed

- Restored JSON serialization and deserialization for the backward-compatible `SCClusterRecord` and `SCEnvironmentRecord` models.

### Other Changes

- Updated preview connector model names from `1.3.0-beta.2` with Confluent-specific names.
- Updated preview `ActivateSaaSParameterContent.SaasGuid` (and its constructor and model factory parameters) from `string` to `Guid`.

## 1.3.0-beta.2 (2026-09-04)

### Features Added

- Upgraded API version to v2026_06_02_preview.

### Other Changes

- Upgraded Azure.Core to 1.61.0.
- Upgraded Azure.ResourceManager to 1.14.0.

## 1.3.0-beta.1 (2026-03-18)

### Features Added

- Migrated from AutoRest/Swagger to TypeSpec-based code generation.
- Upgraded API version from `2024-02-13` to `2025-08-18-preview`.
- Added new resource types: `SCEnvironmentRecordResource`, `SCClusterRecordResource`, `ConfluentConnectorResource`, and `TopicRecordResource`.
- Environment and cluster records are now modeled as ARM resources with full CRUD support.

### Breaking Changes

- Deprecated flat organization-level methods (`GetEnvironments`, `GetClusters`, `GetSchemaRegistryClusters`, `CreateApiKey`, `GetCluster`, `GetSchemaRegistryCluster`) in favor of the new resource hierarchy pattern (organization → environment → cluster).

## 1.2.1 (2025-03-11)

### Features Added

- Exposed `JsonModelWriteCore` for model serialization procedure.

## 1.2.0 (2024-03-06)

### Features Added

- Enable the new model serialization by using the System.ClientModel, refer this [document](https://aka.ms/azsdk/net/mrw) for more details.
- Upgraded api-version tag from 'package-2021-12-01' to 'package-2024-02'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/fca48bec19cc5aab0a45c0769bfca0f667164dbf/specification/confluent/resource-manager/readme.md

### Other Changes

- Upgraded Azure.Core from 1.36.0 to 1.38.0.
- Upgraded Azure.ResourceManager from 1.9.0 to 1.10.2.

## 1.1.0 (2023-11-27)

### Features Added

- Enable mocking for extension methods, refer this [document](https://aka.ms/azsdk/net/mocking) for more details.

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to 1.9.0.

## 1.1.0-beta.1 (2023-05-29)

### Features Added

- Enable the model factory feature for model mocking, more information can be found [here](https://azure.github.io/azure-sdk/dotnet_introduction.html#dotnet-mocking-factory-builder).

### Other Changes

- Upgraded dependent Azure.Core to 1.32.0.
- Upgraded dependent Azure.ResourceManager to 1.6.0.

## 1.0.1 (2023-02-16)

### Other Changes

- Upgraded dependent `Azure.Core` to `1.28.0`.
- Upgraded dependent `Azure.ResourceManager` to `1.4.0`.

## 1.0.0 (2022-09-13)

This release is the first stable release of the Confluent management library.

### Breaking Changes

Polishing since last public beta release:
- Corrected the format of all `Guid` type properties / parameters.
- Corrected the suffix of `DateTimeOffset` properties / parameters.
- Optimized the name of some models and functions.

### Other Changes

- Upgraded dependent Azure.ResourceManager to 1.3.1.
- Optimized the implementation of methods related to tag operations.

## 1.0.0-beta.1 (2022-08-18)

### Breaking Changes

New design of track 2 initial commit.

### Package Name

The package name has been changed from `Microsoft.Azure.Management.Confluent` to `Azure.ResourceManager.Confluent`.

### General New Features

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
