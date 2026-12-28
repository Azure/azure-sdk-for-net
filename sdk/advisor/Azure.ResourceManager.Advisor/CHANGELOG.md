# Release History

## 1.0.0-beta.8 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 1.0.0-beta.7 (2026-12-12)

### Features Added

- Upgraded API version to `2026-08-01-preview`.
- Added service group recommendation operations (`AdvisorServiceGroupRecommendationResource`, `AdvisorServiceGroupRecommendationCollection`, `RecommendationListMode`, and `ArmClient` extension methods `GetAdvisorServiceGroupRecommendations`, `GetAdvisorServiceGroupRecommendation`, `GetAdvisorServiceGroupRecommendationAsync`, and `GetAdvisorServiceGroupRecommendationResource`).
- Added subscription-scoped recommendation operations (`SubscriptionResource.GetAdvisorRecommendations`, `GetAdvisorRecommendationsAsync`, `UpdateAdvisorRecommendation`, and `UpdateAdvisorRecommendationAsync`), including `RecommendationListMode` support when listing subscription recommendations.
- Added an optional `filter` parameter to `AdvisorMetadataEntityCollection.GetAll` and `GetAllAsync`.
- Added new properties on `AdvisorRecommendationData` (`Criticality`, `CriticalityScore`, `ScoreChangedOn`, `ServiceGroupId`, `Savings`, `RecommendationStatus`, `CompletionType`, `RecommendationDismissReason`, `PostponementEndsOn`, `LastRefreshedOn`, `CreatedOn`, `TrackedPriority`, and `SuppressionId`) and supporting models (`ResourceRecommendationSavings`, `ResourceRecommendationSavingsDetails`, `RecommendationStatus`, and `RecommendationDismissReason`).

### Breaking Changes

- Removed preview triage resources, collections, extension methods, and related models (`AdvisorTriageResource`, `AdvisorTriageCollection`, `AdvisorTriageData`, `AdvisorTriageRecommendationResource`, `AdvisorTriageRecommendationCollection`, `AdvisorTriageRecommendationData`, `RecommendationRejectContent`, `RecommendationPriorityName`, `RecommendationStatusName`, `RejectingRecommendationReason`, and `AdvisorResiliencyReviewResource.GetAdvisorTriageRecommendation*`).
- Removed `ResiliencyReviewStatus.Triaged`.
- Removed `AdvisorRecommendationResource.Update` and `UpdateAsync` (use `SubscriptionResource.UpdateAdvisorRecommendation` / `UpdateAdvisorRecommendationAsync` for subscription-scoped recommendations, or `AdvisorServiceGroupRecommendationResource.Update` / `UpdateAsync` for service group recommendations).
- Replaced `AdvisorRecommendationData.SuppressionIds` (`IList<Guid>`) with `SuppressionId` (`string`), and removed `AdvisorRecommendationData.IsTracked` and `TrackedProperties` (along with `TrackedRecommendationProperties`, `RecommendationState`, and `RecommendationStateChangeReason`).
- Replaced `AdvisorRecommendationPatch.AdvisorRecommendationPatchTrackedProperties` (dropping the settable tracked `Priority` property) with flattened `RecommendationStatus`, `RecommendationDismissReason`, and `PostponementEndsOn` properties.
- Updated `AdvisorMetadataEntityCollection.GetAll` and `GetAllAsync` signatures by inserting an optional `string filter = null` parameter before `CancellationToken`.
- Updated `ArmAdvisorModelFactory` methods to reflect the added, removed, and updated models.

## 1.0.0-beta.6 (2026-04-17)

### Features Added

Upgraded api-version to 2025-05-01-preview.

### Other Changes

- Upgraded dependent `Azure.Core` to `1.53.0`.
- Upgraded dependent `Azure.ResourceManager` to `1.14.0`.

## 1.0.0-beta.5 (2025-03-11)

### Features Added

- Enable the new model serialization by using the System.ClientModel, refer this [document](https://aka.ms/azsdk/net/mrw) for more details.
- Exposed `JsonModelWriteCore` for model serialization procedure.

## 1.0.0-beta.4 (2023-11-27)

### Features Added

- Enable mocking for extension methods, refer this [document](https://aka.ms/azsdk/net/mocking) for more details.

### Other Changes

- Upgraded dependent `Azure.ResourceManager` to 1.9.0.

## 1.0.0-beta.3 (2023-05-25)

### Features Added

- Enable the model factory feature for model mocking, more information can be found [here](https://azure.github.io/azure-sdk/dotnet_introduction.html#dotnet-mocking-factory-builder).

### Other Changes

- Upgraded dependent Azure.Core to 1.32.0.
- Upgraded dependent Azure.ResourceManager to 1.6.0.

## 1.0.0-beta.2 (2023-02-16)

### Breaking Changes

- Rename some extensions methods

### Other Changes

- Upgraded dependent `Azure.Core` to `1.28.0`.
- Upgraded dependent `Azure.ResourceManager` to `1.4.0`.

## 1.0.0-beta.1 (2022-09-14)

### Breaking Changes

New design of track 2 initial commit.

### Package Name

The package name has been changed from `Microsoft.Azure.Management.Advisor` to `Azure.ResourceManager.Advisor`.

### General New Features

This package follows the [new Azure SDK guidelines](https://azure.github.io/azure-sdk/general_introduction.html), and provides many core capabilities:

    - Support MSAL.NET, Azure.Identity is out of box for supporting MSAL.NET.
    - Support [OpenTelemetry](https://opentelemetry.io/) for distributed tracing.
    - HTTP pipeline with custom policies.
    - Better error-handling.
    - Support uniform telemetry across all languages.

This package is a Public Preview version, so expect incompatible changes in subsequent releases as we improve the product. To provide feedback, submit an issue in our [Azure SDK for .NET GitHub repo](https://github.com/Azure/azure-sdk-for-net/issues).

> NOTE: For more information about unified authentication, please refer to [Microsoft Azure Identity documentation for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme?view=azure-dotnet).
