# Azure Management Generator (`http-client-csharp-mgmt`)

- **Omit redundant `this.` qualifiers** when emitting unshadowed instance member accesses and method calls in `Azure.Generator.Management` so generated files avoid Roslyn `Simplifier.ReduceAsync` fallback. Keep `this.` only when needed to avoid local/parameter shadowing or when passing `this` as a value. See [docs/expression-emission-guidelines.md](docs/expression-emission-guidelines.md).
