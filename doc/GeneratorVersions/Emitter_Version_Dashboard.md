# Emitter Version Dashboard

> **Auto-generated** by `Emitter_Version_Dashboard` on 2026-12-08 02:51:38 UTC.
> Run that script to refresh this file after dependency version changes.

## Latest Published Version Chain

```
@typespec/http-client-csharp (alpha.20261130.4)
  └─ @azure-typespec/http-client-csharp (alpha.20261130.2)
       └─ @azure-typespec/http-client-csharp-mgmt (alpha.20261130.1)
            └─ @azure-typespec/http-client-csharp-provisioning (alpha.20261127.1)
```

## Emitter Versions

| Emitter | Depends On | Dependency Version | Latest on npm | Dependency Commit |
|---|---|---|---|---|
| `@azure-typespec/http-client-csharp` | `@typespec/http-client-csharp` | 1.0.0-alpha.20261207.4 | 1.0.0-alpha.20261130.4 | [f155912](https://github.com/microsoft/typespec/commit/f1559126d580fb47217ba23f33fc5a691a6b212a) |
| `@azure-typespec/http-client-csharp-mgmt` | `@azure-typespec/http-client-csharp` | 1.0.0-alpha.20261207.3 | 1.0.0-alpha.20261130.2 | [2a4a58e](https://github.com/Azure/azure-sdk-for-net/commit/2a4a58ee371abf29adec263a88f556bf34c86e94) |
| `@azure-typespec/http-client-csharp-provisioning` | `@azure-typespec/http-client-csharp-mgmt` | 1.0.0-alpha.20261125.1 | 1.0.0-alpha.20261130.1 | [f21ac24](https://github.com/Azure/azure-sdk-for-net/commit/f21ac2445134f3c620de5192906fc7866a38e120) |

## Source Files

These are the files where versions are defined:

| File | What it controls |
|---|---|
| [eng/packages/http-client-csharp/package.json](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/packages/http-client-csharp/package.json) | Azure emitter's dependency on `@typespec/http-client-csharp` |
| [eng/packages/http-client-csharp-mgmt/package.json](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/packages/http-client-csharp-mgmt/package.json) | Mgmt emitter's dependency on `@azure-typespec/http-client-csharp` |
| [eng/packages/http-client-csharp-provisioning/package.json](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/packages/http-client-csharp-provisioning/package.json) | Provisioning emitter's dependency on `@azure-typespec/http-client-csharp-mgmt` |
| [eng/centralpackagemanagement/Directory.Generation.Packages.props](https://github.com/Azure/azure-sdk-for-net/blob/main/eng/centralpackagemanagement/Directory.Generation.Packages.props) | NuGet versions for generator packages |
