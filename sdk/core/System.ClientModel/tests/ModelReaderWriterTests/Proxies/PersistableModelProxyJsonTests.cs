// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.ClientModel.Tests.ModelReaderWriterTests.Proxies.Support;
using System.Collections.Generic;
using System.Text.Json;
using NUnit.Framework;
using static System.ClientModel.Tests.ModelReaderWriterTests.Proxies.Support.BinaryContentHelper;

namespace System.ClientModel.Tests.ModelReaderWriterTests.Proxies
{
    // The proxies in these tests implement only the JSON members of PersistableModelProxy<T>; the base class
    // supplies the IPersistableModel<T> members.
    public class PersistableModelProxyJsonTests
    {
        private const string Proxied = "{\"value\":\"proxied: hello\"}";
        private const string Payload = "{\"value\":\"payload\"}";

        [Test]
        public void JsonProxy_WritesOnEveryPath()
        {
            ModelReaderWriterOptions json = CreateOptions("J", new JsonOnlyProxy());
            ModelReaderWriterOptions wire = CreateOptions("W", new JsonOnlyProxy());
            var model = new PlainTextModel { Value = "hello" };

            Assert.AreEqual(Proxied, ModelReaderWriter.Write(model, json).ToString(), "ModelReaderWriter, J");
            Assert.AreEqual(Proxied, ModelReaderWriter.Write(model, wire).ToString(), "ModelReaderWriter, W");
            using (BinaryContent content = BinaryContent.Create(model, wire))
            {
                Assert.AreEqual("application/json", content.MediaType);
                Assert.AreEqual(Proxied, WriteToBinaryData(content).ToString(), "BinaryContent");
            }
            Assert.AreEqual($"{{\"child\":{Proxied}}}", ModelReaderWriter.Write(new ParentModel { Child = model }, json).ToString(), "Nested model");
            Assert.AreEqual($"[{Proxied}]", ModelReaderWriter.Write(new List<PlainTextModel> { model }, json).ToString(), "Collection");
            Assert.AreEqual(Proxied, JsonSerializer.Serialize(model, CreateConverterOptions(json)), "JsonModelConverter");
            Assert.AreEqual(Proxied, json.ResolveProxy((IPersistableModel<PlainTextModel>)model).Write(json).ToString(), "IPersistableModel<T>.Write");
            Assert.IsNull(json.ProxiedModel);
        }

        [Test]
        public void JsonProxy_ReadsOnEveryPath_WithReaderAtStartOfValue()
        {
            var proxy = new JsonOnlyProxy();
            ModelReaderWriterOptions json = CreateOptions("J", proxy);
            ModelReaderWriterOptions wire = CreateOptions("W", proxy);

            Assert.AreEqual("proxied: payload", ModelReaderWriter.Read<PlainTextModel>(BinaryData.FromString(Payload), json)!.Value, "ModelReaderWriter, J");
            Assert.AreEqual("proxied: payload", ModelReaderWriter.Read<PlainTextModel>(BinaryData.FromString(Payload), wire)!.Value, "ModelReaderWriter, W");
            Assert.AreEqual("proxied: payload", ModelReaderWriter.Read<List<PlainTextModel>>(BinaryData.FromString($"[{Payload}]"), json)![0].Value, "Collection");
            Assert.AreEqual("proxied: payload", JsonSerializer.Deserialize<PlainTextModel>(Payload, CreateConverterOptions(json))!.Value, "JsonModelConverter");
            CollectionAssert.AreEqual(
                new[] { JsonTokenType.StartObject, JsonTokenType.StartObject, JsonTokenType.StartObject, JsonTokenType.StartObject },
                proxy.ReaderTokenTypes);
        }

        [Test]
        public void JsonProxy_JsonWritesUseTheJsonWriterDirectly()
        {
            var proxy = new WriteCountingProxy();
            ModelReaderWriterOptions json = CreateOptions("J", proxy);
            ModelReaderWriterOptions wire = CreateOptions("W", proxy);
            var model = new PlainTextModel { Value = "hello" };

            ModelReaderWriter.Write(model, json);
            ModelReaderWriter.Write(model, wire);
            WriteBinaryContent(model, wire);
            ModelReaderWriter.Write(new ParentModel { Child = model }, json);
            ModelReaderWriter.Write(new List<PlainTextModel> { model }, json);
            JsonSerializer.Serialize(model, CreateConverterOptions(json));

            // Every JSON write calls the proxy's IJsonModel<T>.Write with the caller's writer; none takes the
            // slower path through IPersistableModel<T>.Write and a BinaryData copy.
            Assert.AreEqual(6, proxy.JsonWriteCount);
            Assert.AreEqual(0, proxy.PersistableWriteCount);
        }

        [TestCase("X", "J", TestName = "DefaultSerialization_NonJsonFormat_ThrowsFormatException")]
        [TestCase("W", "X", TestName = "DefaultSerialization_NonJsonWireFormat_ThrowsFormatException")]
        public void DefaultSerialization_UnsupportedFormat_ThrowsFormatException(string format, string wireFormat)
        {
            ModelReaderWriterOptions options = CreateOptions(format, new WireFormatJsonProxy(wireFormat));

            Assert.Throws<FormatException>(() => ModelReaderWriter.Write(new PlainTextModel(), options));
            Assert.Throws<FormatException>(() => ModelReaderWriter.Read<PlainTextModel>(BinaryData.FromString(Payload), options));
            Assert.IsNull(options.ProxiedModel);
        }

        [Test]
        public void DefaultSerialization_NullArgument_ThrowsArgumentNullException()
        {
            var proxy = new JsonOnlyProxy();

            Assert.AreEqual("options", Assert.Throws<ArgumentNullException>(() => proxy.Write(null!))!.ParamName);
            Assert.AreEqual("data", Assert.Throws<ArgumentNullException>(() => proxy.Create(null!, ModelReaderWriterOptions.Json))!.ParamName);
            Assert.AreEqual("options", Assert.Throws<ArgumentNullException>(() => proxy.Create(BinaryData.FromString(Payload), null!))!.ParamName);
            Assert.AreEqual("options", Assert.Throws<ArgumentNullException>(() => proxy.CanHandle(ReadOnlyMemory<byte>.Empty, null!))!.ParamName);
        }

        [Test]
        public void ReaderCanHandle_SelectsPayloadsOnEveryReadPath()
        {
            ModelReaderWriterOptions options = CreateOptions("J", new JsonOnlyProxy { OnlyReads = "payload" });
            const string Other = "{\"value\":\"other\"}";

            Assert.AreEqual("proxied: payload", ModelReaderWriter.Read<PlainTextModel>(BinaryData.FromString(Payload), options)!.Value, "ModelReaderWriter, handled");
            Assert.AreEqual("other", ModelReaderWriter.Read<PlainTextModel>(BinaryData.FromString(Other), options)!.Value, "ModelReaderWriter, declined");
            List<PlainTextModel> items = ModelReaderWriter.Read<List<PlainTextModel>>(BinaryData.FromString($"[{Payload},{Other}]"), options)!;
            Assert.AreEqual("proxied: payload", items[0].Value, "Collection, handled");
            Assert.AreEqual("other", items[1].Value, "Collection, declined");
        }

        [Test]
        public void DefaultDataCanHandle_DoesNotParseNonJsonOrEmptyData()
        {
            var proxy = new WireFormatJsonProxy("X") { OnlyReads = "payload" };
            ReadOnlyMemory<byte> xml = BinaryData.FromString("<value>payload</value>").ToMemory();

            Assert.IsTrue(proxy.CanHandle(xml, new ModelReaderWriterOptions("X")), "X");
            Assert.IsTrue(proxy.CanHandle(xml, new ModelReaderWriterOptions("W")), "W resolving to X");
            Assert.IsTrue(proxy.CanHandle(ReadOnlyMemory<byte>.Empty, ModelReaderWriterOptions.Json), "Empty");
        }

        private static ModelReaderWriterOptions CreateOptions<T>(string format, PersistableModelProxy<T> proxy)
        {
            var options = new ModelReaderWriterOptions(format);
            options.AddProxy(proxy);
            return options;
        }

        private static JsonSerializerOptions CreateConverterOptions(ModelReaderWriterOptions options)
            => new() { Converters = { new JsonModelConverter(options) } };

        private class JsonOnlyProxy : PersistableModelProxy<PlainTextModel>
        {
            internal List<JsonTokenType> ReaderTokenTypes { get; } = [];
            internal int JsonWriteCount { get; private set; }

            // When set, the proxy reads only payloads whose "value" matches. Only the reader overload of CanHandle
            // checks it, so reads through ModelReaderWriter rely on the default data overload to consult it.
            internal string? OnlyReads { get; set; }

            public override bool CanHandle(Utf8JsonReader reader, ModelReaderWriterOptions options)
            {
                if (OnlyReads is null)
                {
                    return true;
                }
                using JsonDocument document = JsonDocument.ParseValue(ref reader);
                return document.RootElement.GetProperty("value").GetString() == OnlyReads;
            }

            public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                JsonWriteCount++;
                writer.WriteStartObject();
                writer.WriteString("value"u8, $"proxied: {((PlainTextModel)options.ProxiedModel!).Value}");
                writer.WriteEndObject();
            }

            public override PlainTextModel Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            {
                ReaderTokenTypes.Add(reader.TokenType);
                using JsonDocument document = JsonDocument.ParseValue(ref reader);
                return new PlainTextModel { Value = $"proxied: {document.RootElement.GetProperty("value").GetString()}" };
            }
        }

        private sealed class WriteCountingProxy : JsonOnlyProxy
        {
            internal int PersistableWriteCount { get; private set; }

            public override BinaryData Write(ModelReaderWriterOptions options)
            {
                PersistableWriteCount++;
                return base.Write(options);
            }
        }

        private sealed class WireFormatJsonProxy : JsonOnlyProxy
        {
            private readonly string _wireFormat;

            internal WireFormatJsonProxy(string wireFormat) => _wireFormat = wireFormat;

            public override string GetFormatFromOptions(ModelReaderWriterOptions options) => _wireFormat;
        }

        // Writes its child the way generated serializers write nested models.
        private sealed class ParentModel : IJsonModel<ParentModel>
        {
            public PlainTextModel Child { get; set; } = new();

            void IJsonModel<ParentModel>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                writer.WriteStartObject();
                writer.WritePropertyName("child"u8);
                options.ResolveProxy((IJsonModel<PlainTextModel>)Child).Write(writer, options);
                writer.WriteEndObject();
            }

            ParentModel IJsonModel<ParentModel>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
                => throw new NotSupportedException();

            BinaryData IPersistableModel<ParentModel>.Write(ModelReaderWriterOptions options) => ModelReaderWriter.Write(this, options);

            ParentModel IPersistableModel<ParentModel>.Create(BinaryData data, ModelReaderWriterOptions options)
                => throw new NotSupportedException();

            string IPersistableModel<ParentModel>.GetFormatFromOptions(ModelReaderWriterOptions options) => "J";
        }
    }
}
