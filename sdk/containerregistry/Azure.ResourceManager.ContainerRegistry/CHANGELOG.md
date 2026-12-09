# Release History

## 1.5.0 (2026-12-09)

### Features Added

- Updated the default API version to `2026-11-01` for the stable release.
- Added stable support for regional registry endpoints and IPv4/IPv6 dual-stack connectivity.

### Breaking Changes

- Removed preview-only archive, archive-version, import/export-pipeline, and pipeline-run APIs. Applications using these features must continue using `1.5.0-beta.5`.
- Removed preview-only cache-rule managed identities and additional authentication models, including Google Artifact Registry, AWS Elastic Container Registry, and Microsoft Entra federated identity credential authentication. Applications using these features must continue using `1.5.0-beta.5`.
- Removed preview-only connected-registry managed identities, synchronization results and triggers, authentication-type settings, and disk-capacity properties. The stable API retains token-based synchronization.
- Removed preview-only soft-delete policy, metadata-search, and writable-cache repository settings. Applications using these settings must continue using `1.5.0-beta.5`.

## 1.5.0-beta.5 (2026-12-08)

### Features Added

- Updated API version to `2026-10-15-preview`.
- Added cache-rule authentication support for AWS Elastic Container Registry and Microsoft Entra federated identity credentials.
- Added dedicated authentication update models that support partial updates to cache-rule authentication settings.

### Breaking Changes

- Changed `ContainerRegistryCacheRulePatch.AdditionalAuthenticationProperties` from `ContainerRegistryCacheAuthentication` to `ContainerRegistryCacheAuthenticationUpdateProperties`. For Google Artifact Registry authentication updates, replace `GoogleArtifactRegistryCacheAuthentication` with `GoogleArtifactRegistryCacheAuthenticationUpdateProperties`. Continue using the full authentication model for create/read operations.
- Updated the corresponding cache-rule patch model-factory signature to use `ContainerRegistryCacheAuthenticationUpdateProperties`. Update affected factory calls to pass an authentication update model.

## 1.5.0-beta.4 (2026-09-17)

### Features Added

- Updated API version to 2026-09-01-preview.
- Added `Identity` to `ConnectedRegistryData` and `ConnectedRegistryPatch` for user-assigned managed identity synchronization using `AuthType.ManagedIdentity`.
- Added `AuthType` to `ConnectedRegistrySyncProperties` and `ConnectedRegistrySyncUpdateProperties`, supporting `SyncToken` and `ManagedIdentity`.
- Added read-only `TotalGib` and `AvailableGib` properties to `ConnectedRegistryStatusDetail` for disk space in gibibytes.
- Added `ArmContainerRegistryModelFactory` parameters for mocking the new properties.

### Breaking Changes

- Made `ConnectedRegistrySyncProperties.TokenId` optional and added a constructor accepting only `messageTtl`. Existing constructor calls remain compatible, but null `tokenId` values no longer throw `ArgumentNullException`, and unset `TokenId` values are omitted from requests.
- Changed `ArmContainerRegistryModelFactory` signatures for `ConnectedRegistryData` (the `registrySyncResult` overload), `ConnectedRegistryPatch`, and `ConnectedRegistrySyncUpdateProperties`. Recompile callers and update method-group delegates matching the previous signatures.

## 1.5.0-beta.3 (2026-08-07)

### Features Added

- Updated API version to 2026-03-01-preview.

### Other Changes

- Migrated from AutoRest/Swagger to TypeSpec-based generation.
- Added support for Archive and ArchiveVersion resources.
- Added support for ExportPipeline, ImportPipeline and PipelineRun resources.
- Added missing `[Obsolete]` attribute to `ContainerRegistryAgentPoolPatch` for consistency with other deprecated RegistryTasks types.

## 1.5.0-beta.2 (2026-03-19)

### Features Added

- Upgraded Registry api-version to 2026-01-01-preview.

## 1.5.0-beta.1 (2025-12-10)

### Features Added

- Upgraded RegistryTasks api-version to 2025-03-01-preview.

## 1.4.0 (2025-11-05)

### Features Added

- Upgraded api-version to 2025-11-01.

## 1.3.1 (2025-08-11)

### Features Added

- Make `Azure.ResourceManager.ContainerRegistry` AOT-compatible

## 1.3.0 (2025-04-22)

### Features Added

- Upgraded api-version tag from `package-2022-12` to `package-2025-04`. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/a55917cb512540bc3d0aec760d4e28712c3a4ae0/specification/containerregistry/resource-manager/readme.md.
- Added new classes and methods for the following features
    - Connected Registry
    - Artifact Cache

## 1.3.0-beta.3 (2025-04-10)

### Features Added

- Upgraded api-version tag from 'package-2024-11-preview' to 'package-2025-03-preview'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/cb262725d128f6dfec4622cca03bc9e04e2d0f1f/specification/containerregistry/resource-manager/readme.md.
- Added new struct `RoleAssignmentMode`.
- Added new class `SourceRegistryCredentials`.
- Added new attribute `RoleAssignmentMode` in `ContainerRegistryData` and `ContainerRegistryPatch`.
- Added new attribute `SourceRegistry` in `ContainerRegistryCredentials`.
- Added the following methods to `ContainerRegistryResource` with new signature:
    - `ScheduleRun`
    - `ScheduleRunAsync`
- Added the following methods to `ContainerRegistryRunResource` with new signature:
    - `Cancel`
    - `CancelAsync`
    - `Update`
    - `UpdateAsync`
- Added the following methods to `ContainerRegistryTaskResource` with new signature:
    - `Update`
    - `UpdateAsync`

## 1.3.0-beta.2 (2025-01-24)

### Features Added

- Upgraded api-version tag from 'package-2023-01-preview' to 'package-2024-11-preview'. Tag detail available at https://github.com/Azure/azure-rest-api-specs/blob/0a27976a58c16279e827bda36004d1b74b3d922a/specification/containerregistry/resource-manager/readme.md.

## 1.3.0-beta.1 (2024-10-15)

### Features Added

- Exposed `JsonModelWriteCore` for model serialization procedure.

## 1.2.1 (2024-04-29)

### Features Added

- Enable the new model serialization by using the System.ClientModel, refer this [document](https://aka.ms/azsdk/net/mrw) for more details.
- Add `ArmOperation.Rehydrate` and `ArmOperation.Rehydrate<T>` static methods to rehydrate a long-running operation.

## 1.2.0 (2023-11-21)

### Features Added

- Enable mocking for extension methods, refer this [document](https://aka.ms/azsdk/net/mocking) for more details.

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to 1.9.0.

## 1.2.0-beta.1 (2023-05-29)

### Features Added

- Enable the model factory feature for model mocking, more information can be found [here](https://azure.github.io/azure-sdk/dotnet_introduction.html#dotnet-mocking-factory-builder).

### Other Changes

- Upgraded dependent Azure.Core to 1.32.0.
- Upgraded dependent Azure.ResourceManager to 1.6.0.

## 1.1.0 (2023-02-15)

### Features Added

- Added support for new resources of `ContainerRegistryToken` and `ScopeMap`.
- Added `GenerateCredentials` methods for `ContainerRegistryResource`.

### Other Changes

- Upgraded container registry API version to `2022-12-01`.
- Upgraded dependent `Azure.Core` to `1.28.0`.
- Upgraded dependent `Azure.ResourceManager` to `1.4.0`.

## 1.1.0-beta.3 (2022-10-21)

### Bugs Fixed

- Deprecate `RegistryUri` property and replace it with `RegistryAddress` in `ContainerRegistryImportSource`.

## 1.0.2 (2022-10-21)

### Bug Fixes

- Deprecate `RegistryUri` property and replace it with `RegistryAddress` in `ContainerRegistryImportSource`.

## 1.1.0-beta.2 (2022-09-14)

### Breaking Changes

Modified the following classes to abstract classes and changed their constructors from public to protected:
- `ContainerRegistryRunContent`
- `ContainerRegistryTaskStepProperties`
- `ContainerRegistryTaskStepUpdateContent`

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to 1.3.1.
- Optimized the implementation of methods related to tag operations.

## 1.0.1 (2022-09-13)

### Breaking Changes

Modified the following classes to abstract classes and changed their constructors from public to protected:
- `ContainerRegistryRunContent`
- `ContainerRegistryTaskStepProperties`
- `ContainerRegistryTaskStepUpdateContent`

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to 1.3.1.
- Optimized the implementation of methods related to tag operations.

## 1.1.0-beta.1 (2022-08-26)

### Features Added

- Added support for new resources of ConnectedRegistry, ImportPipeline, ExportPipeline, ContainerRegistryPipelineRun, ContainerRegistryToken and ScopeMap.
- Added GenerateCredentials methods for ContainerRegistryResource.

## 1.0.0 (2022-08-12)

### Breaking Changes

- General renaming and formatting due to requirements of .NET Azure SDK guidelines.

## 1.0.0-beta.1 (2022-07-12)

### Breaking Changes

New design of track 2 initial commit.

### Package Name

The package name has been changed from `Microsoft.Azure.Management.ContainerRegistry` to `Azure.ResourceManager.ContainerRegistry`.

### General New Features

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
