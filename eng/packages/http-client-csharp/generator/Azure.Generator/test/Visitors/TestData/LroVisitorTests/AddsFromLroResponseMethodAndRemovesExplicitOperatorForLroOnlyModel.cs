using global::System.Text.Json.JsonDocument document = global::System.Text.Json.JsonDocument.Parse(response.Content, global::Samples.ModelSerializationExtensions.JsonDocumentOptions);
global::System.Text.Json.JsonElement element = document.RootElement.GetProperty("someResultPath");
if (options.ShouldReadThroughProxy<global::Samples.Models.Foo>(global::Samples.SamplesContext.Default))
{
    return global::System.ClientModel.Primitives.ModelReaderWriter.Read<global::Samples.Models.Foo>(element.GetUtf8Bytes(), options, global::Samples.SamplesContext.Default);
}
return global::Samples.Models.Foo.DeserializeFoo(element, options);
