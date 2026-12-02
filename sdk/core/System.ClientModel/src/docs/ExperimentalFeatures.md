# Experimental Feature Diagnostics

This document lists the experimental feature diagnostic IDs used in System.ClientModel to mark APIs that are under development and subject to change.

## SCME0001 - JsonPatch Experimental API

### Description

The `JsonPatch` type and related APIs are experimental features for applying JSON patches to models. These APIs are subject to change or removal in future updates as we gather feedback and refine the implementation.

### Affected APIs

- `System.ClientModel.Primitives.JsonPatch`

### Example Usage

See [JsonPatch.md](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/System.ClientModel/src/docs/JsonPatch.md) for detailed examples.

### Suppression

If you want to use these experimental APIs and accept the risk that they may change, you can suppress the warning:

```csharp
#pragma warning disable SCME0001 // Type is for evaluation purposes only and is subject to change or removal in future updates.
```

Or in your project file:

```xml
<PropertyGroup>
  <NoWarn>$(NoWarn);SCME0001</NoWarn>
</PropertyGroup>
```

## SCME0002 - Microsoft.Extensions.Configuration Integration Experimental API

### Description

The Microsoft.Extensions.Configuration and Microsoft.Extensions.DependencyInjection integration APIs are experimental features for configuring SDK clients using .NET configuration patterns. These APIs are subject to change or removal in future updates as we gather feedback and refine the implementation.

### Affected APIs

- `System.ClientModel.Primitives.ClientSettings`
- `System.ClientModel.Primitives.IClientBuilder`
- `System.ClientModel.Primitives.ConfigurationExtensions`
- `System.ClientModel.Primitives.CredentialSettings`
- `System.ClientModel.Primitives.AuthenticationPolicy.Create` method
- `System.ClientModel.Primitives.ClientPipelineOptions` constructor that accepts `IConfigurationSection`

### Example Usage

See [ConfigurationAndDependencyInjection.md](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/System.ClientModel/src/docs/ConfigurationAndDependencyInjection.md) for detailed examples.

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

## SCME0003 - JsonModel<T> Experimental API

### Description

The `JsonModel<T>` abstract base class is an experimental feature that provides a simplified way to implement `IJsonModel<T>` for JSON serialization and deserialization. This API is subject to change or removal in future updates as we gather feedback and refine the implementation.

### Affected APIs

- `System.ClientModel.Primitives.JsonModel<T>`

### Example Usage

```csharp
#pragma warning disable SCME0003
public class MyModel : JsonModel<MyModel>
{
    public string Name { get; set; }

    protected override void WriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options)
    {
        writer.WriteStartObject();
        writer.WriteString("name", Name);
        writer.WriteEndObject();
    }

    protected override MyModel CreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
    {
        // Read and return model from JSON
        // ...
    }
}
#pragma warning restore SCME0003
```

### Suppression

If you want to use these experimental APIs and accept the risk that they may change, you can suppress the warning:

```csharp
#pragma warning disable SCME0003 // Type is for evaluation purposes only and is subject to change or removal in future updates.
```

Or in your project file:

```xml
<PropertyGroup>
  <NoWarn>$(NoWarn);SCME0003</NoWarn>
</PropertyGroup>
```

## SCME0004 - FileBinaryContent and MultiPartFormContent Experimental APIs

### Description

The `FileBinaryContent` and `MultiPartFormContent` types are experimental features for representing a file part within an HTTP request payload and for assembling a `multipart/form-data` payload, respectively. These APIs are subject to change or removal in future updates as we gather feedback and refine the implementation.

### Affected APIs

- `System.ClientModel.FileBinaryContent`
- `System.ClientModel.MultiPartFormContent`

### Example Usage

```csharp
#pragma warning disable SCME0004
FileBinaryContent fileContent = new FileBinaryContent("path/to/myDog.jpg");
string caption = "My dog";

using MultiPartFormContent content = new MultiPartFormContent();
content.Add("photo", fileContent);
content.Add("caption", caption);

// Pass `content` to a service method that accepts a BinaryContent and
// expects a `multipart/form-data` request.
#pragma warning restore SCME0004
```

### Suppression

If you want to use these experimental APIs and accept the risk that they may change, you can suppress the warning:

```csharp
#pragma warning disable SCME0004 // Type is for evaluation purposes only and is subject to change or removal in future updates.
```

Or in your project file:

```xml
<PropertyGroup>
  <NoWarn>$(NoWarn);SCME0004</NoWarn>
</PropertyGroup>
```

## SCME0006 - Long-Running Operation Methods

### Description

System.ClientModel long-running operation methods are experimental while the API shape for starting, polling, and rehydrating operations is finalized.

### Affected APIs

- Generated client methods that return `System.ClientModel.Primitives.OperationResult`

### Suppression

If you want to use these experimental APIs and accept the risk that they may change, you can suppress the warning:

```csharp
#pragma warning disable SCME0006 // API is for evaluation purposes only and is subject to change or removal in future updates.
```

Or in your project file:

```xml
<PropertyGroup>
  <NoWarn>$(NoWarn);SCME0006</NoWarn>
</PropertyGroup>
```

## SCME0007 - Model Proxy Experimental APIs

### Description

Model proxies are an experimental feature for reading and writing a model in place of the model's own serialization. Derive a proxy from `PersistableModelProxy<T>` and add it to `ModelReaderWriterOptions.Proxies`, or to `ClientPipelineOptions.PersistableModelProxies` for clients constructed with those options. These APIs are subject to change or removal in future updates as we gather feedback and refine the implementation.

### Affected APIs

- `System.ClientModel.Primitives.PersistableModelProxy`
- `System.ClientModel.Primitives.PersistableModelProxy<T>`
- `System.ClientModel.Primitives.ClientPipelineOptions.PersistableModelProxies`
- `System.ClientModel.Primitives.ModelReaderWriterOptions.Proxies`
- `System.ClientModel.Primitives.ModelReaderWriterOptions.ProxiedModel`
- `System.ClientModel.Primitives.ModelReaderWriterOptions.ResolveProxy<T>` methods

### Example Usage

See the "Using a Proxy" section of [ModelReaderWriter.md](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/System.ClientModel/samples/ModelReaderWriter.md) for detailed examples.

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
