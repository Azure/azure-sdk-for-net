# Emitter Version Dashboard

> **Auto-generated** by `Emitter_Version_Dashboard` on 2026-12-03 00:39:15 UTC.
> Run that script to refresh this file after dependency version changes.

## Latest Published Version Chain

```
@typespec/http-client-csharp (alpha.20261120.2)
  └─ @azure-typespec/http-client-csharp (alpha.20261120.2)
       └─ @azure-typespec/http-client-csharp-mgmt (alpha.20261124.1)
            └─ @azure-typespec/http-client-csharp-provisioning (alpha.20261112.1)
```

## Emitter Versions

| Emitter | Depends On | Dependency Version | Latest on npm | Dependency Commit |
|---|---|---|---|---|
| `@azure-typespec/http-client-csharp` | `@typespec/http-client-csharp` | 1.0.0-alpha.20261202.2 | 1.0.0-alpha.20261120.2 | [4ddcce9](https://github.com/microsoft/typespec/commit/4ddcce9c3cd2966a3e7893cd076701f517bfc457) |
| `@azure-typespec/http-client-csharp-mgmt` | `@azure-typespec/http-client-csharp` | 1.0.0-alpha.20261126.1 | 1.0.0-alpha.20261120.2 | [779994f](https://github.com/Azure/azure-sdk-for-net/commit/779994f9c5eadbf0ee110173b50bae7c17d4e44c) |
| `@azure-typespec/http-client-csharp-provisioning` | `@azure-typespec/http-client-csharp-mgmt` | 1.0.0-alpha.20261125.1 | 1.0.0-alpha.20261124.1 | [f21ac24](https://github.com/Azure/azure-sdk-for-net/commit/f21ac2445134f3c620de5192906fc7866a38e120) |

## Source Files

These are the files where versions are defined:

| File | What it controls |
|---|---|
| [eng/packages/http-client-csharp/package.json](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/packages/http-client-csharp/package.json) | Azure emitter's dependency on `@typespec/http-client-csharp` |
| [eng/packages/http-client-csharp-mgmt/package.json](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/packages/http-client-csharp-mgmt/package.json) | Mgmt emitter's dependency on `@azure-typespec/http-client-csharp` |
| [eng/packages/http-client-csharp-provisioning/package.json](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/packages/http-client-csharp-provisioning/package.json) | Provisioning emitter's dependency on `@azure-typespec/http-client-csharp-mgmt` |
| [eng/centralpackagemanagement/Directory.Generation.Packages.props](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/centralpackagemanagement/Directory.Generation.Packages.props) | NuGet versions for generator packages |
| [eng/centralpackagemanagement/overrides/Azure.Generator.Management.Packages.props](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/centralpackagemanagement/overrides/Azure.Generator.Management.Packages.props) | Management generator's pinned NuGet dependencies |
