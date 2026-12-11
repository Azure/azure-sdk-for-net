if ((options.Format == "X"))
{
    global::Azure.Core.XmlWriterContent content = new global::Azure.Core.XmlWriterContent();
    content.XmlWriter.WriteObjectValue(this, options, "TestElement");
    return content;
}
return global::Azure.Core.RequestContent.Create(this, options);
