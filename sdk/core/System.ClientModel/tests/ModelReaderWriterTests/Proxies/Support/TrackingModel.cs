// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;

namespace System.ClientModel.Tests.ModelReaderWriterTests.Proxies.Support
{
    internal class TrackingModel : PersistableModelProxy<SimpleModel>, IJsonModel<SimpleModel>
    {
        public bool CreateWasCalled { get; private set; }
        public bool WriteWasCalled { get; private set; }
        public object? CapturedProxiedModelOnBinaryCreate { get; private set; }
        public object? CapturedProxiedModelOnReaderCreate { get; private set; }
        public object? CapturedProxiedModelOnWrite { get; private set; }
        public List<object?> ProxiedModelsOnReaderCreate { get; } = [];
        public ModelReaderWriterOptions? CallbackOptions { get; private set; }

        public void Reset()
        {
            CreateWasCalled = false;
            WriteWasCalled = false;
            CapturedProxiedModelOnBinaryCreate = null;
            CapturedProxiedModelOnReaderCreate = null;
            CapturedProxiedModelOnWrite = null;
            ProxiedModelsOnReaderCreate.Clear();
            CallbackOptions = null;
        }

        public override SimpleModel Create(BinaryData data, ModelReaderWriterOptions options)
        {
            CreateWasCalled = true;
            CapturedProxiedModelOnBinaryCreate = options.ProxiedModel;
            CallbackOptions = options;
            return new SimpleModel();
        }

        SimpleModel IJsonModel<SimpleModel>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
        {
            CreateWasCalled = true;
            CapturedProxiedModelOnReaderCreate = options.ProxiedModel;
            ProxiedModelsOnReaderCreate.Add(options.ProxiedModel);
            CallbackOptions = options;
            using var doc = JsonDocument.ParseValue(ref reader);
            return new SimpleModel();
        }

        void IJsonModel<SimpleModel>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            WriteWasCalled = true;
            CapturedProxiedModelOnWrite = options.ProxiedModel;
            CallbackOptions = options;
            writer.WriteStartObject();
            writer.WriteEndObject();
        }

        public override BinaryData Write(ModelReaderWriterOptions options)
        {
            WriteWasCalled = true;
            CapturedProxiedModelOnWrite = options.ProxiedModel;
            CallbackOptions = options;
            return BinaryData.FromString("{}");
        }

        public override string GetFormatFromOptions(ModelReaderWriterOptions options) => "J";
    }
}
