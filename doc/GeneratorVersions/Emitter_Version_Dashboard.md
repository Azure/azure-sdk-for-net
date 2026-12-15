# Emitter Version Dashboard

> **Auto-generated** by `Emitter_Version_Dashboard` on 2026-12-15 03:26:57 UTC.
> Run that script to refresh this file after dependency version changes.

## Latest Published Version Chain

```
@typespec/http-client-csharp (alpha.20261207.5)
  └─ @azure-typespec/http-client-csharp (alpha.20261207.4)
       └─ @azure-typespec/http-client-csharp-mgmt (alpha.20261207.2)
            └─ @azure-typespec/http-client-csharp-provisioning (alpha.20261207.1)
```

## Emitter Versions

| Emitter | Depends On | Dependency Version | Latest on npm | Dependency Commit |
|---|---|---|---|---|
| `@azure-typespec/http-client-csharp` | `@typespec/http-client-csharp` | 1.0.0-alpha.20261214.10 | 1.0.0-alpha.20261207.5 | [b11bf5e](https://github.com/microsoft/typespec/commit/b11bf5ebcf7e462fd10a4638f856bedebdfdbaca) |
| `@azure-typespec/http-client-csharp-mgmt` | `@azure-typespec/http-client-csharp` | 1.0.0-alpha.20261214.4 | 1.0.0-alpha.20261207.4 | [53e0ff0](https://github.com/Azure/azure-sdk-for-net/commit/53e0ff0929a14f7aff0c6b01483457da45880aa8) |
| `@azure-typespec/http-client-csharp-provisioning` | `@azure-typespec/http-client-csharp-mgmt` | 1.0.0-alpha.20261208.1 | 1.0.0-alpha.20261207.2 | [cc75ab8](https://github.com/Azure/azure-sdk-for-net/commit/cc75ab803d444cf42aa2b4369b0f63147ce13e44) |

## Source Files

These are the files where versions are defined:

| File | What it controls |
|---|---|
| [eng/packages/http-client-csharp/package.json](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/packages/http-client-csharp/package.json) | Azure emitter's dependency on `@typespec/http-client-csharp` |
| [eng/packages/http-client-csharp-mgmt/package.json](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/packages/http-client-csharp-mgmt/package.json) | Mgmt emitter's dependency on `@azure-typespec/http-client-csharp` |
| [eng/packages/http-client-csharp-provisioning/package.json](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/packages/http-client-csharp-provisioning/package.json) | Provisioning emitter's dependency on `@azure-typespec/http-client-csharp-mgmt` |
| [eng/centralpackagemanagement/Directory.Generation.Packages.props](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/centralpackagemanagement/Directory.Generation.Packages.props) | NuGet versions for generator packages |
