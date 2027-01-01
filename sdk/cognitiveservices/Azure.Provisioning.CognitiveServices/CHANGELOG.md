# Release History

## 1.3.0-beta.2 (Unreleased)

### Features Added

- Updated the default API version to `2026-11-15-preview`, and added `ResourceVersions` constants for newer stable API versions, such as `2026-11-01`, and for preview API versions.
- Added the `AdapterDeployment`, `ArcDeployment`, `AttachedAksCluster`, `CognitiveServicesAccountCostControl`, `CognitiveServicesCompute`, `CognitiveServicesManagedComputeDeployment`, `CognitiveServicesProjectCostControl`, `CognitiveServicesWorkbench`, `RaiBinding`, and `RaiRego` resources and their related models.
- Added Agent Control Specification (ACS) manifests, Rego references, egress policies, and custom external safety providers to `RaiPolicyProperties`. Added the `AgentStartup`, `PreModelCall`, `PostModelCall`, and `AgentShutdown` values to `RaiPolicyContentSource`. The typed models for ACS annotator declarations, annotation bindings, and tool entries don't expose host-defined settings yet ([#60666](https://github.com/Azure/azure-sdk-for-net/issues/60666)).
- Added agent hosting configurations, capability settings, the cost control Application Insights connection, Foundry auto-upgrade settings, trusted certificate sources, and `IsA365LoggingEnabled` to `CognitiveServicesAccountProperties`. Added capability settings and tool controls to `CognitiveServicesProjectProperties`.
- Added `ContextCacheContainerId` and `SpeculativeDecoding` to `CognitiveServicesAccountDeploymentProperties`.
- Added `CognitiveServicesConnectionCategory.OpenApi` and `ServiceAccountProvisioningState.ExtensionUnreachable`.

### Breaking Changes

- Changed the default API version from `2026-05-01` to the preview version `2026-11-15-preview`. When no `resourceVersion` is passed, resources now use this preview API version, without the `AZPROVISION001` diagnostic that the preview `ResourceVersions` constants report. The obsolete `CognitiveServicesProjectCapabilityHost` still defaults to `2025-09-01`. To keep using a stable API version, pass one explicitly, such as `CognitiveServicesAccount.ResourceVersions.V2026_11_01`.
- Renamed `ServiceTagOutboundRule`, `ServiceTagOutboundRuleAction`, `ServiceTagOutboundRuleCategory`, `ServiceTagOutboundRuleDestination`, and `ServiceTagOutboundRuleStatus` to `CognitiveServicesServiceTagOutboundRule`, `CognitiveServicesServiceTagOutboundRuleAction`, `CognitiveServicesServiceTagOutboundRuleCategory`, `CognitiveServicesServiceTagOutboundRuleDestination`, and `CognitiveServicesServiceTagOutboundRuleStatus`. `CognitiveServicesOutboundRuleBasicProperties.Category` and `CognitiveServicesOutboundRuleBasicProperties.Status` now use the renamed enums.
- Renamed `CognitiveServicesManagedNetworkConfiguration.FirewallPublicIpAddress` to `FirewallPublicIPAddress`.

### Bugs Fixed

### Other Changes

## 1.3.0-beta.1 (2026-08-18)

### Features Added

- Regenerated with the TypeSpec-based provisioning generator.
- Updated default API version to `2026-05-01`.

## 1.2.0 (2025-12-09)

### Features Added

- Updated to use latest API version.
- Added new Cognitive Services resources.

## 1.1.0 (2025-06-16)

### Features Added

- Updated to use latest API version.

## 1.0.0 (2024-10-25)

### Features Added

- The new Azure.Provisioning experience.

## 1.0.0-beta.1 (2024-10-04)

### Features Added

- Preview of the new Azure.Provisioning experience.
