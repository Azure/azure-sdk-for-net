# Expression Emission Guidelines

To minimize Roslyn `Simplifier.ReduceAsync` fallback during post-processing in upstream `Microsoft.TypeSpec.Generator`, `Azure.Generator.Management` avoids emitting redundant `this.` qualifiers in generated C# expressions.

Although omitting explicit `This.` receivers departs from the expression system's default style, any remaining `this.` expression in a generated file causes upstream post-processing to fall back to Roslyn simplification for that document. When adding or updating expressions in providers, snippets, helpers, and visitors, follow the conventions below.

## Rules

### 1. Omit redundant `this.` on unshadowed instance members

Use an unqualified `MemberExpression` instead of `This.Property(...)`:

```csharp
// Preferred
new MemberExpression(null, "_userAgent")
new MemberExpression(null, "Data")

// Avoid when unshadowed
This.Property("_userAgent")
This.Property("Data")
```

### 2. Omit redundant `this.` on unshadowed instance method calls

Use an unqualified `InvokeMethodExpression` (or `Static().Invoke(...)` when passing `isAsync` directly) instead of `This.Invoke(...)`:

```csharp
// Preferred (sync)
new InvokeMethodExpression(null, "GetTagResource", [])

// Preferred (sync/async flag)
Static().Invoke(canUseTagResourceMethod, [cancellationTokenParam], isAsync)

// Avoid when unshadowed
This.Invoke("GetTagResource", [])
This.Invoke(canUseTagResourceMethod, [cancellationTokenParam], null, isAsync)
```

### 3. Strip `This` in receiver-accepting snippets

Snippet helpers that accept a receiver expression (such as `ArmResourceSnippets` and `ArmCollectionSnippets`) may be called on either `This` or another variable/expression. Check `ReferenceEquals(receiver.Original, This)` (via `InstanceOrNull`) so `This` emits unqualified syntax while non-`This` receivers keep explicit qualification:

```csharp
private static ValueExpression? InstanceOrNull(ScopedApi<ArmResource> resource)
    => ReferenceEquals(resource.Original, This) ? null : resource;
```

## When to keep `this.`

Keep `this.` qualification whenever omitting it would change meaning or break compilation:

- **Shadowing / block-scope collisions:** When a member or custom hook name can collide with an in-scope parameter, local variable, or nested-block declaration in the same enclosing block (for example, `CS0135` with a `foreach` variable). Qualify with `This` only when a collision actually occurs (see `BaseTagMethodProvider.IsShadowedInTagPatchScope` for `[CodeGenTagPatchHook]`).
- **Standalone `this` values:** Passing `This` itself as a value or method argument (not as a member/call qualifier).

## Unit tests

Generator unit tests that inspect pre-Roslyn output strings should expect unqualified instance member accesses and method calls for unshadowed cases, and explicitly assert `this.` qualification only for shadowed/colliding cases.
