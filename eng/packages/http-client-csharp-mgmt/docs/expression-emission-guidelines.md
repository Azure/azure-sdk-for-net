# Expression Emission Guidelines

In upstream `Microsoft.TypeSpec.Generator`, any `this.` expression in a generated file triggers Roslyn `Simplifier.ReduceAsync` fallback. To avoid that overhead, omit redundant `this.` qualifiers in `Azure.Generator.Management` providers, snippets, helpers, and visitors.

## Patterns

- **Instance members:** `new MemberExpression(null, "_userAgent")` instead of `This.Property("_userAgent")`.
- **Instance calls:** `new InvokeMethodExpression(null, "GetTagResource", [])` or `Static().Invoke(method, args, isAsync)` instead of `This.Invoke(...)`.
- **Receiver-accepting snippets:** Strip `This` via `ReferenceEquals(receiver.Original, This) ? null : receiver` (`InstanceOrNull` in `ArmResourceSnippets` / `ArmCollectionSnippets`), keeping qualification for non-`This` receivers.

## Exceptions

Keep `this.` only when required for correctness:
- **Shadowing / scope collisions:** Qualify with `This` only when an identifier collides with an in-scope parameter, local, or nested-block declaration in the same enclosing block (e.g. `BaseTagMethodProvider.IsShadowedInTagPatchScope`).
- **Standalone `this`:** Passing `This` itself as a value or argument.

## Tests

Assert unqualified member/call syntax in pre-Roslyn unit tests for unshadowed cases, and `this.` only for colliding cases.
