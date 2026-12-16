options ??= global::Samples.ModelSerializationExtensions.WireOptions;
global::Azure.Core.XmlWriterContent content = new global::Azure.Core.XmlWriterContent();
content.XmlWriter.WriteStartElement(rootNameHint);
foreach (var item in enumerable)
{
    content.XmlWriter.WriteObjectValue<T>(item, options, childNameHint);
}
content.XmlWriter.WriteEndElement();
return content;
