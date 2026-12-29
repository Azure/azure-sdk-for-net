# Release History

## 1.0.0-beta.2 (Unreleased)

### Features Added

- Updated the default resource API version to `2026-09-01-preview` and added `2026-04-16` where supported.
- Added `DesktopVirtualizationDiffDiskPlacement.NvmeDisk`.

### Breaking Changes

- Renamed `VirtualApplication.ShortcutsExtensionPutShortcutOnDesktop` to `VirtualApplication.ShortcutsExtensionShouldPutShortcutOnDesktop`.
- Changed `VirtualApplicationGroup.DeploymentScope` from `ReadOnlyDeploymentScope` to `DesktopVirtualizationDeploymentScope` and removed `ReadOnlyDeploymentScope`.
- Removed the `V2026_04_01_PREVIEW` resource-version fields. Use `V2026_09_01_PREVIEW`, or `V2026_04_16` where available.

### Bugs Fixed

### Other Changes

## 1.0.0-beta.1 (2026-08-14)

### Features Added

- Initial preview of `Azure.Provisioning.DesktopVirtualization`.
