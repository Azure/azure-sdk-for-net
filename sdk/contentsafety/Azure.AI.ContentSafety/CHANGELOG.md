# Release History

## 1.1.0-beta.2 (Unreleased)

### Features Added

- Added service version `2027-02-01-preview` (`ContentSafetyClientOptions.ServiceVersion.V2027_02_01_Preview`), now the default.
- Added `AnalyzeTextOptions.IncludeCategoryDescriptions` to request category descriptions in text analysis results.
- Added `TextCategoriesAnalysis.Description`, returned when `IncludeCategoryDescriptions` is `true`.
- Added service version `2026-10-15-preview` and Agent Hooks context evaluation models (for example `AgentContext` and `AgentEvaluationResult`) used by `UnifiedModerate`.

### Breaking Changes

- `UnifiedModerate` now accepts `AgentContext` and returns `AgentEvaluationResult`. The previous `UnifiedModerateConfig`, `UnifiedModerateResult`, and related `Acs*` and `UnifiedModerate*` types were removed.

### Bugs Fixed

### Other Changes

## 1.1.0-beta.1 (2026-09-18)

### Features Added

- Added `UnifiedModerate` and `UnifiedModerateAsync` operations for the `2026-09-01-preview` service API.
- Exposed `JsonModelWriteCore` for model serialization procedure.
- Added `ContentSafetyClientSettings` to support creating a `ContentSafetyClient` from `IConfiguration`, including configuration-based credential resolution and dependency injection registration.
- Added `BlocklistClientSettings` to support creating a `BlocklistClient` from `IConfiguration`, including configuration-based credential resolution and dependency injection registration.

## 1.0.0 (2023-12-15)

### Features Added

- Support Microsoft Entra ID Authentication
- Support 8 severity level for AnalyzeText

### Breaking Changes

Contract change for AnalyzeText, AnalyzeImage, Blocklist management related methods

#### AnalyzeText

- AnalyzeTextOptions
  - Renamed BreakByBlocklists to HaltOnBlocklistHit
  - Added AnalyzeTextOutputType
- AnalyzeTextResult
  - Renamed BlocklistsMatchResults to BlocklistsMatch
  - Replaced TextAnalyzeSeverityResult by TextCategoriesAnalysis

#### AnalyzeImage

- AnalyzeImageOptions
  - Replaced ImageData by ContentSafetyImageData
  - Added AnalyzeImageOutputType
- AnalyzeImageResult
  - Replaced ImageAnalyzeSeverityResult by ImageCategoriesAnalysis

#### Blocklist management

- Added BlocklistAsyncClient
- Renamed AddBlockItemsOptions to AddOrUpdateTextBlocklistItemsOptions
- Renamed AddBlockItemsResult to AddOrUpdateTextBlocklistItemsResult
- Renamed RemoveBlockItemsOptions to RemoveTextBlocklistItemsOptions
- Renamed TextBlockItemInfo to TextBlocklistItem

## 1.0.0-beta.1 (2023-06-06)

- Initial version
