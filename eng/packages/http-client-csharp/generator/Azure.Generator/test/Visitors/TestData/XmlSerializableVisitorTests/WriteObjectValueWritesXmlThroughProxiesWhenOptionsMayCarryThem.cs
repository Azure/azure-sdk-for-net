case global::Azure.Core.IXmlSerializable xmlSerializable:
    if ((((((options != null) && (options != global::Samples.ModelSerializationExtensions.WireOptions)) && (options != global::System.ClientModel.Primitives.ModelReaderWriterOptions.Json)) && (options != global::System.ClientModel.Primitives.ModelReaderWriterOptions.Xml)) && (value is global::System.ClientModel.Primitives.IPersistableModel<T> xmlModel)))
    {
        writer.WriteXmlThroughProxies(xmlModel, options, nameHint);
    }
    else
    {
        xmlSerializable.Write(writer, nameHint);
    }
    break;
