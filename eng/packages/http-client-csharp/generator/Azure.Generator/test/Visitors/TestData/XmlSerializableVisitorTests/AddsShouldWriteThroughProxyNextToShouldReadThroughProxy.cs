public static bool ShouldWriteThroughProxy(this global::System.ClientModel.Primitives.ModelReaderWriterOptions options)
        {
            return ((((options != null) && (options != global::Samples.ModelSerializationExtensions.WireOptions)) && (options != global::System.ClientModel.Primitives.ModelReaderWriterOptions.Json)) && (options != global::System.ClientModel.Primitives.ModelReaderWriterOptions.Xml));
        }
