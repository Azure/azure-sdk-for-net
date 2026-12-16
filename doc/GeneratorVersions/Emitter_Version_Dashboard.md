# Emitter Version Dashboard

> **Auto-generated** by `Emitter_Version_Dashboard` on 2026-12-16 02:08:37 UTC.
> Run that script to refresh this file after dependency version changes.

## Latest Published Version Chain

```
@typespec/http-client-csharp (alpha.20261207.5)
  └─ @azure-typespec/http-client-csharp (alpha.20261208.2)
       └─ @azure-typespec/http-client-csharp-mgmt (alpha.20261208.2)
            └─ @azure-typespec/http-client-csharp-provisioning (alpha.20261208.1)
```

## Emitter Versions

| Emitter | Depends On | Dependency Version | Latest on npm | Dependency Commit |
|---|---|---|---|---|
| `@azure-typespec/http-client-csharp` | `@typespec/http-client-csharp` | 1.0.0-alpha.20261215.9 | 1.0.0-alpha.20261207.5 | [0894b0b](https://github.com/microsoft/typespec/commit/0894b0b10605c1b2a36d825496018f3b08921ade) |
| `@azure-typespec/http-client-csharp-mgmt` | `@azure-typespec/http-client-csharp` | 1.0.0-alpha.20261210.2 | 1.0.0-alpha.20261208.2 | [e980711](https://github.com/Azure/azure-sdk-for-net/commit/e9807110be7f027f5e677bae56ea28ccc0a4ddfe) |
| `@azure-typespec/http-client-csharp-provisioning` | `@azure-typespec/http-client-csharp-mgmt` | 1.0.0-alpha.20261208.1 | 1.0.0-alpha.20261208.2 | [cc75ab8](https://github.com/Azure/azure-sdk-for-net/commit/cc75ab803d444cf42aa2b4369b0f63147ce13e44) |

## Source Files

These are the files where versions are defined:

| File | What it controls |
|---|---|
| [eng/packages/http-client-csharp/package.json](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/packages/http-client-csharp/package.json) | Azure emitter's dependency on `@typespec/http-client-csharp` |
| [eng/packages/http-client-csharp-mgmt/package.json](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/packages/http-client-csharp-mgmt/package.json) | Mgmt emitter's dependency on `@azure-typespec/http-client-csharp` |
| [eng/packages/http-client-csharp-provisioning/package.json](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/packages/http-client-csharp-provisioning/package.json) | Provisioning emitter's dependency on `@azure-typespec/http-client-csharp-mgmt` |
| [eng/centralpackagemanagement/Directory.Generation.Packages.props](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/centralpackagemanagement/Directory.Generation.Packages.props) | NuGet versions for generator packages |
