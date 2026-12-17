case global::Azure.Core.IXmlSerializable xmlSerializable when !options.ShouldWriteThroughProxy():
    xmlSerializable.Write(writer, nameHint);
    break;
