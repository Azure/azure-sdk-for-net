public static void WriteObjectValue<T>(this global::System.Xml.XmlWriter writer, T value, global::System.ClientModel.Primitives.ModelReaderWriterOptions options = ((global::System.ClientModel.Primitives.ModelReaderWriterOptions)null), string nameHint = ((string)null))
        {
            switch (value)
            {
                case global::Azure.Core.IXmlSerializable xmlSerializable when !options.ShouldWriteThroughProxy():
                    xmlSerializable.Write(writer, nameHint);
                    break;
                case global::System.ClientModel.Primitives.IPersistableModel<T> persistableModel:
                    global::System.BinaryData data = global::System.ClientModel.Primitives.ModelReaderWriter.Write(persistableModel, (options ?? global::Samples.ModelSerializationExtensions.WireOptions).ToXmlOptions(), global::Samples.SamplesContext.Default);
                    using (global::System.IO.Stream stream = data.ToStream())
                    {
                        using (global::System.Xml.XmlReader reader = global::System.Xml.XmlReader.Create(stream, global::Samples.ModelSerializationExtensions.XmlReaderSettings))
                        {
                            reader.MoveToContent();
                            bool isEmptyElement = reader.IsEmptyElement;
                            if ((nameHint != null))
                            {
                                writer.WriteStartElement(reader.Prefix, nameHint, reader.NamespaceURI);
                            }
                            while (reader.MoveToNextAttribute())
                            {
                                if ((reader.NamespaceURI != global::System.Xml.Linq.XNamespace.Xmlns.NamespaceName))
                                {
                                    writer.WriteAttributeString(reader.Prefix, reader.LocalName, reader.NamespaceURI, reader.Value);
                                }
                            }
                            reader.MoveToElement();
                            if (!isEmptyElement)
                            {
                                reader.ReadStartElement();
                                while ((reader.NodeType != global::System.Xml.XmlNodeType.EndElement))
                                {
                                    writer.WriteNode(reader, true);
                                }
                            }
                            if ((nameHint != null))
                            {
                                writer.WriteEndElement();
                            }
                        }
                    }
                    return;
                default:
                    throw new global::System.NotSupportedException($"Not supported type {typeof(T)}");
            }
        }
