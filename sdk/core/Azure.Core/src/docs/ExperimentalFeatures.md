# Experimental Feature Diagnostics

This document lists the experimental feature diagnostic IDs used in Azure.Core to mark APIs that are under development and subject to change.

## SCME0002 - Microsoft.Extensions.Configuration Integration Experimental API

### Description

The `Microsoft.Extensions.Configuration` and `Microsoft.Extensions.DependencyInjection` integration APIs are experimental features for configuring Azure SDK clients using .NET configuration patterns. These APIs are subject to change or removal in future updates as we gather feedback and refine the implementation.

### Affected APIs

- `Azure.Core.ClientOptions` constructor that accepts `IConfigurationSection`
- `Azure.Core.DiagnosticsOptions` constructor that accepts `IConfigurationSection`
- `Azure.Identity.ConfigurationExtensions` - Extension methods for `IConfiguration`, `IServiceCollection`, and `IHostApplicationBuilder`
  - `GetAzureClientSettings<T>` - Creates client settings from configuration with Azure credential resolution. Overloads accept caller-supplied `CredentialResolver` chains in addition to the built-in `AzureCredentialResolver`.
  - `GetAzureCredentialSettings` - Returns a `CredentialSettings` bound from a credential section, with `TokenProvider` populated by the built-in `AzureCredentialResolver` when it claims the section. For inline ApiKey sections `Key` is populated and `TokenProvider` is `null`, letting callers dispatch on either shape without binding a `ClientSettings`. Returns `null` only when the section does not exist; never throws.
  - `AddAzureCredentialResolver` (on `IServiceCollection` and `IHostApplicationBuilder`) - Idempotently registers the `AzureCredentialResolver` in DI so libraries that want their own credential sources can compose with the Azure built-in chain.
  - `AddAzureClient<TClient, TSettings>` - Registers an Azure client in the DI container. The built-in `AzureCredentialResolver` is added automatically.
  - `AddKeyedAzureClient<TClient, TSettings>` - Registers a keyed Azure client in the DI container. The built-in `AzureCredentialResolver` is added automatically.
- `Azure.Identity.AzureCredentialResolver` - A `System.ClientModel.Primitives.CredentialResolver` that resolves Azure credential configuration sections (api-key, chained, single-source) into `TokenCredential` instances. Used implicitly by the Azure-flavored extensions; can also be registered directly via `AddCredentialResolver<AzureCredentialResolver>()` or `AddAzureCredentialResolver()`.

### Example Usage

See [ConfigurationAndDependencyInjection.md](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/Azure.Core/src/docs/ConfigurationAndDependencyInjection.md) for detailed examples, including the
[Custom Credential Resolvers](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/Azure.Core/src/docs/ConfigurationAndDependencyInjection.md#for-library-authors-custom-credential-resolvers)
section for library authors who want to publish their own credential sources.

### Composing with the Base `AddClient`

`AddAzureClient` is sugar that registers the `AzureCredentialResolver` for you and
then calls the base `AddClient`. If you prefer to call `AddClient` directly, register
the resolver explicitly first to get the same behavior:

```C# Snippet:Azure_Core_Samples_AzureClient_AddAzureClientEquivalence
#pragma warning disable SCME0002

// These two are equivalent:
builder.AddAzureClient<MyClient, MyClientSettings>("MyClient");

builder.AddAzureCredentialResolver();
builder.AddClient<MyClient, MyClientSettings>("MyClient");

#pragma warning restore SCME0002
```

### Suppression

If you want to use these experimental APIs and accept the risk that they may change, you can suppress the warning:

```csharp
#pragma warning disable SCME0002 // Type is for evaluation purposes only and is subject to change or removal in future updates.
```

Or in your project file:

```xml
<PropertyGroup>
  <NoWarn>$(NoWarn);SCME0002</NoWarn>
</PropertyGroup>
```

## SCME0007 - Model Proxy Experimental APIs

### Description

Model proxies are an experimental feature for reading and writing a model in place of the model's own serialization. Add a proxy derived from `System.ClientModel.Primitives.PersistableModelProxy<T>` to a client's options with `ClientOptions.AddProxy`. Clients apply them by calling `ClientOptions.TryCreateModelReaderWriterOptions` when they're constructed; clients that don't call it ignore the proxies. Add proxies before constructing a client: unlike `ClientPipelineOptions`, `ClientOptions` can't be frozen, so `AddProxy` doesn't throw afterward, but clients that were already constructed don't use the new proxy. Proxies added to `ClientOptions.Default` are copied into options created afterward, except options created from an `IConfigurationSection`. They come after the options' own proxies, so for the same model type, they're consulted only for the models and payloads that the options' own proxies decline. These APIs mirror the same methods on `System.ClientModel.Primitives.ClientPipelineOptions` and are subject to change or removal in future updates.

### Affected APIs

- `Azure.Core.ClientOptions.AddProxy<T>` method
- `Azure.Core.ClientOptions.TryCreateModelReaderWriterOptions` method

### Example Usage

See the "Using a Proxy" section of [ModelReaderWriter.md](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/System.ClientModel/samples/ModelReaderWriter.md).

### Suppression

If you want to use these experimental APIs and accept the risk that they may change, you can suppress the warning:

```csharp
#pragma warning disable SCME0007 // Type is for evaluation purposes only and is subject to change or removal in future updates.
```

Or in your project file:

```xml
<PropertyGroup>
  <NoWarn>$(NoWarn);SCME0007</NoWarn>
</PropertyGroup>
```

## AZID0001 - Identity: AdditionalQueryParameters Experimental API

### Description

The `AdditionalQueryParameters` property on `TokenCredentialOptions` allows forwarding extra query string parameters to MSAL during authentication. Each entry maps a parameter name to its value and a flag that controls whether the parameter is part of the token cache key.

### Affected APIs

- `Azure.Identity.TokenCredentialOptions.AdditionalQueryParameters`

### Suppression

```csharp
#pragma warning disable AZID0001
```

Or in your project file:

```xml
<PropertyGroup>
  <NoWarn>$(NoWarn);AZID0001</NoWarn>
</PropertyGroup>
```

## AZID0003 - Identity: TokenRequestCallback Experimental API

### Description

The `TokenRequestCallback` property on MSAL-backed credential options types allows customizing the token request before it is sent to the identity provider. The callback receives a `TokenRequestCallbackContext` which exposes `BodyParameters` for adding custom body parameters to the OAuth token request.

### Affected APIs

- `Azure.Identity.TokenRequestCallbackContext`
- `TokenRequestCallback` property on:
  - `Azure.Identity.ClientSecretCredentialOptions`
  - `Azure.Identity.ClientCertificateCredentialOptions`
  - `Azure.Identity.ClientAssertionCredentialOptions`
  - `Azure.Identity.OnBehalfOfCredentialOptions`
  - `Azure.Identity.AuthorizationCodeCredentialOptions`
  - `Azure.Identity.DeviceCodeCredentialOptions`
  - `Azure.Identity.InteractiveBrowserCredentialOptions`

### Example Usage

```csharp
#pragma warning disable AZID0003

var credential = new ClientSecretCredential(tenantId, clientId, clientSecret, new ClientSecretCredentialOptions
{
    TokenRequestCallback = data =>
    {
        data.BodyParameters["custom_param"] = "value";
    }
});

#pragma warning restore AZID0003
```

### Suppression

```csharp
#pragma warning disable AZID0003
```

Or in your project file:

```xml
<PropertyGroup>
  <NoWarn>$(NoWarn);AZID0003</NoWarn>
</PropertyGroup>
```

## AZID0004 - Identity: mTLS Token Binding Experimental API

### Description

The mTLS token binding and proof-of-possession APIs enable proof-of-possession token support for managed identity scenarios. These APIs allow transport-level certificate binding for token requests, enabling mTLS-based token binding on supported Azure VMs. The `EnableMtlsProofOfPossession` option is enabled by default and controls mTLS proof-of-possession token acquisition when the underlying requirements are met; set it to `false` to opt out and use bearer tokens. These APIs are experimental and subject to change as the feature matures.

### Affected APIs

- `Azure.Core.Pipeline.BearerTokenAuthenticationPolicy` constructors accepting `HttpPipelineTransportOptions`
- `Azure.Core.Pipeline.BearerTokenAuthenticationPolicy.TransportOptionsChanged` event
- `Azure.Core.Pipeline.BearerTokenAuthenticationPolicy.OnTransportOptionsChanged` method
- `Azure.Identity.ManagedIdentityCredentialOptions.EnableMtlsProofOfPossession` property

### Example Usage

```csharp
#pragma warning disable AZID0004

// mTLS proof-of-possession is enabled by default. Set it to false to opt out and use bearer tokens.
var credential = new ManagedIdentityCredential(new ManagedIdentityCredentialOptions
{
    EnableMtlsProofOfPossession = false
});

#pragma warning restore AZID0004
```

### Suppression

```csharp
#pragma warning disable AZID0004
```

Or in your project file:

```xml
<PropertyGroup>
  <NoWarn>$(NoWarn);AZID0004</NoWarn>
</PropertyGroup>
```
