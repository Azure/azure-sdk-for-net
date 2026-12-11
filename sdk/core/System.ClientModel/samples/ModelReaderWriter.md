
# System.ClientModel-based ModelReaderWriter samples

## Read and write persistable models

Client library authors can implement the `IPersistableModel<T>` or `IJsonModel<T>` interfaces on strongly-typed model implementations.  If they do, end-users of service clients can then read and write those models in cases where they need to persist them to a backing store.

The example below shows how to write a persistable model to `BinaryData`.

```C# Snippet:Readme_Write_Simple
InputModel model = new InputModel();
BinaryData data = ModelReaderWriter.Write(model);
```

The example below shows how to read JSON to create a strongly-typed model instance.

```C# Snippet:Readme_Read_Simple
string json = @"{
      ""x"": 1,
      ""y"": 2,
      ""z"": 3
    }";
OutputModel? model = ModelReaderWriter.Read<OutputModel>(BinaryData.FromString(json));
```

## Read and Write with System.Text.Json

Client library users can use any model that implements `IJsonModel<T>` with `JsonSerializer` by using the `JsonModelConverter` provided.  Add this converter to your `JsonSerializerOptions` and `JsonSerializer` will use the logic defined by `IJsonModel<T>`.

The example below shows how to serialize an `IJsonModel<T>` with `JsonSerializer`

```C# Snippet:Readme_Stj_Write_Sample
JsonSerializerOptions options = new JsonSerializerOptions()
{
    Converters = { new JsonModelConverter() }
};

InputModel model = new InputModel();
string data = JsonSerializer.Serialize(model);
```

The example below shows how to deserialize an `IJsonModel<T>` with `JsonSerializer`

```C# Snippet:Readme_Stj_Read_Sample
JsonSerializerOptions options = new JsonSerializerOptions()
{
    Converters = { new JsonModelConverter() }
};

string json = @"{
      ""x"": 1,
      ""y"": 2,
      ""z"": 3
    }";
OutputModel? model = JsonSerializer.Deserialize<OutputModel>(json, options);
```

## Using a Proxy

In more advanced scenarios a library user might want to override the behavior of how a model is read or written. In this case you can derive a proxy from `PersistableModelProxy<T>`, implement its JSON `Write` and `Create` methods, and add it with `ModelReaderWriterOptions.AddProxy`. The proxy's other serialization methods use the JSON methods by default; override them to support another format. The proxy only applies to the `ModelReaderWriterOptions` instance it's added to, giving you more flexibility to turn it on or off. Add proxies before using the options: once the options have been used to read or write a model, `AddProxy` throws.

Model proxies are experimental. Using them produces the `SCME0007` diagnostic, which you can suppress as described in [Experimental Feature Diagnostics](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/System.ClientModel/src/docs/ExperimentalFeatures.md).

For a client that uses `ClientPipelineOptions`, add a proxy with the client options' `AddProxy` method **before constructing the client**. Proxies can't be added once the client pipeline is created:

```C# Snippet:Readme_ClientOptions_AddProxy
var clientOptions = new ClientPipelineOptions();
clientOptions.AddProxy(new OutputModelProxy());
// Pass clientOptions to the generated client constructor.
```

The client applies these proxies when it's constructed: it calls `TryCreateModelReaderWriterOptions` once and uses the returned options for every operation, including request bodies. When no proxies were added, the method returns `false`, so the client keeps its shared options:

```C# Snippet:Readme_ClientOptions_TryCreate
public class ModelProxyClient
{
    private static readonly ModelReaderWriterOptions s_wireOptions = new("W");
    private readonly ModelReaderWriterOptions _modelReaderWriterOptions;

    public ModelProxyClient(ClientPipelineOptions options)
    {
        // Created once per client and used for every operation. Clients without proxies share s_wireOptions.
        _modelReaderWriterOptions = options.TryCreateModelReaderWriterOptions("W", out ModelReaderWriterOptions? mrwOptions)
            ? mrwOptions
            : s_wireOptions;
    }

    public BinaryData Write(OutputModel model) => ModelReaderWriter.Write(model, _modelReaderWriterOptions);
}
```

Generated clients do this in their constructors; support in published generated clients requires the separate generator change. An Azure client that installs its own proxy internally needs no additional customer registration.

The direct `ModelReaderWriterOptions` examples below are for standalone model serialization rather than client construction.

### Unconditional Proxy

A proxy that doesn't override `CanHandle` handles every model and payload of the type it's registered for, including derived types. Derive from `PersistableModelProxy<T>` and add it with `AddProxy`.

Using a proxy with the following definition

```C# Snippet:Readme_Read_Proxy_ClassStub
public class OutputModelProxy : PersistableModelProxy<OutputModel>
```

The example below shows how to read JSON to create a strongly-typed model instance using a proxy.

```C# Snippet:Readme_Read_Proxy
string json = @"{
      ""x"": 1,
      ""y"": 2,
      ""z"": 3
    }";

ModelReaderWriterOptions options = new ModelReaderWriterOptions("W");
options.AddProxy(new OutputModelProxy());

OutputModel? model = ModelReaderWriter.Read<OutputModel>(BinaryData.FromString(json), options);
```

Using a proxy with the following definition

```C# Snippet:Readme_Write_Proxy_ClassStub
public class InputModelProxy : PersistableModelProxy<InputModel>
```

The example below shows how to write a model to `BinaryData` using a proxy. `ModelReaderWriter.Write` writes the model through the first registered proxy that handles it, or with the model's own serialization if none does.

```C# Snippet:Readme_Write_Proxy
InputModel model = new InputModel();

ModelReaderWriterOptions options = new ModelReaderWriterOptions("W");
options.AddProxy(new InputModelProxy());

BinaryData data = ModelReaderWriter.Write(model, options);
```

To fall back to a model's own serialization, call the model's methods directly; while a proxy writes, `options.ProxiedModel` is the original model. Passing the model or payload a proxy is handling back to `ModelReaderWriter` with the same options throws an `InvalidOperationException`, because it would select the same proxy again. A `JsonModelConverter` that uses the same options can't detect this, so reading the value again through it recurses until the stack overflows.

### Conditional proxy

A conditional proxy inspects the data or model before deciding whether to handle it. Override the `CanHandle` methods of `PersistableModelProxy<T>`, which return `true` by default. `CanHandle(T, …)` selects the models the proxy writes. For JSON, `CanHandle(Utf8JsonReader, …)` selects the payloads it reads, on every read path. Override `CanHandle(ReadOnlyMemory<byte>, …)` only to inspect payloads in another format. On writes, `options.ProxiedModel` is the original model being serialized, not the proxy.

```C# Snippet:Readme_Conditional_Proxy
public class DerivedModelProxy : PersistableModelProxy<BaseModel>
{
    // Only handle if the JSON contains "kind": "derived"
    public override bool CanHandle(Utf8JsonReader reader, ModelReaderWriterOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        return doc.RootElement.TryGetProperty("kind", out var kind)
            && kind.GetString() == "derived";
    }

    public override bool CanHandle(BaseModel model, ModelReaderWriterOptions options) => model is DerivedModel;

    public override BaseModel Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        return new DerivedModel();
    }

    public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
    {
        // options.ProxiedModel is the original DerivedModel being written.
        writer.WriteStartObject();
        writer.WriteString("kind", "derived");
        writer.WriteEndObject();
    }
}
```

Proxies work with a library's generated `ModelReaderWriterContext`; pass it to `ModelReaderWriter` or `JsonModelConverter` as usual for AOT-compatible serialization:

```C# Snippet:Readme_Proxy_Explicit_Context
var options = new ModelReaderWriterOptions("J");
options.AddProxy(new DerivedModelProxy());
BinaryData data = ModelReaderWriter.Write(model, options, MyProjectContext.Default);
```

#### Multiple proxies and the chain of responsibility

Multiple proxies can be added for the same model type to form a chain of responsibility. Proxies for the same type are used in the order they were added. A proxy that doesn't override `CanHandle` always matches, so proxies after it for the same type are not consulted.

For each candidate proxy:
- Its `CanHandle` method is called; if it returns `true` then this proxy is used or returned.
- If nothing matches, the model itself is used or returned.

```C# Snippet:Readme_Proxy_Chain
string json = @"{
      ""x"": 1,
      ""y"": 2,
      ""z"": 3
    }";
ModelReaderWriterOptions options = new ModelReaderWriterOptions("W");

// Higher-priority proxy added first — consulted first in the chain
options.AddProxy(new OutputModelProxyOverride());

// Base library adds a fallback proxy
options.AddProxy(new OutputModelProxy());

OutputModel? model = ModelReaderWriter.Read<OutputModel>(BinaryData.FromString(json), options);
```

#### Derived models

A proxy derived from `PersistableModelProxy<T>` is considered for `T` and every type derived from it; use `CanHandle` to select the derived types it applies to.

**Write path:** Use `ModelReaderWriter.Write(model, options)`. Proxies for the model's runtime type are consulted first, then proxies for each of its base classes, so the same instance produces identical output whether it is written as `BaseModel` or `DerivedModel`. Interfaces implemented by a model are not consulted; to restrict a proxy to models implementing an interface, check for it in `CanHandle`.

**Read path:** Use `ModelReaderWriter.Read<T>(data, options)`. Matching starts at the requested model type `T` and continues through its base classes. A proxy selected for a base class must return a model assignable to `T`; otherwise an `InvalidOperationException` is thrown.

### Writing nested models with proxies

Proxy registration does not automatically intercept every model in an object graph.
Each model or proxy serializer that writes child models must use a proxy-aware path
and forward the `ModelReaderWriterOptions` it receives. This applies even
when the parent and child have the same model type.

Calling a child's original `IJsonModel<T>.Write` method directly bypasses its proxy,
even if the options are forwarded. Using `ModelReaderWriterOptions.Json` or omitting
the options from a child `ModelReaderWriter.Write` call also loses the registered
proxies.

For streaming JSON, resolve the child's proxy before writing it:
`options.ResolveProxy((IJsonModel<TChild>)child).Write(writer, options)`.
`ResolveProxy` returns the child itself if no proxy handles it; otherwise it returns
an object that writes the child through the selected proxy, not the proxy instance
itself. `options.ProxiedModel` returns the model of the proxy call that is running,
so it refers to the child only while the child's proxy writes it, and to the parent
again afterward.

For example, suppose `Node` implements `IJsonModel<Node>` and has `Name` and
`Node? Child` properties. The following method belongs to a proxy for `Node`:

```C# Snippet:Readme_Nested_Proxy_Write
public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
{
    Node parent = (Node)options.ProxiedModel!;

    writer.WriteStartObject();
    writer.WritePropertyName("child");
    if (parent.Child is null)
    {
        writer.WriteNullValue();
    }
    else
    {
        options.ResolveProxy((IJsonModel<Node>)parent.Child).Write(writer, options);
    }

    writer.WriteString("name", parent.Name);
    writer.WriteEndObject();
}
```

Both proxy-aware dispatch and forwarding the received options are required at
each level where nested proxy behavior is expected. This is a requirement for
authors of model and proxy serializers, not an extra step for callers that
register proxies and use a client.

When the appropriate `ModelReaderWriterContext` is available, recursively calling
`ModelReaderWriter.Write(child, options, context)` is another proxy-aware path,
but it returns `BinaryData` rather than writing directly to the existing
`Utf8JsonWriter`.
