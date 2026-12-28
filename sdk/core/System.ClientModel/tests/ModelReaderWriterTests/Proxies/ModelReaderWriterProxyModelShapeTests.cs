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
    public class ModelReaderWriterProxyModelShapeTests
    {
        // The 999 case is a regression: a proxy that overrides CanHandle for a value-type (struct) model used to
        // throw InvalidCastException because variance does not apply to value types. Proxies have no
        // where T : class constraint, so it must route through the proxy.
        // A handling proxy produces the 999 sentinel; a declining proxy falls through to the struct model itself.
        [TestCase(true, 1, 999, TestName = "Read_StructModel_Proxy_Handles")]
        [TestCase(false, 42, 42, TestName = "Read_StructModel_Proxy_Declines_FallsToModel")]
        public void Read_StructModel_Proxy(bool handle, int input, int expected)
        {
            var options = new ModelReaderWriterOptions("J");
            options.AddProxy(new StructModelProxy(handle));

            StructModel? result = ModelReaderWriter.Read<StructModel>(BinaryData.FromString($"{{\"number\":{input}}}"), options);

            Assert.IsTrue(result.HasValue);
            Assert.AreEqual(expected, result!.Value.Number);
        }

        [Test]
        public void Write_StructModel_Proxy_Handles()
        {
            var options = new ModelReaderWriterOptions("J");
            options.AddProxy(new StructModelProxy(handle: true));

            var model = new StructModel { Number = 1 };
            var data = ModelReaderWriter.Write(model, options);

            Assert.AreEqual("{\"number\":999}", data.ToString());
        }

        [TestCase(true, TestName = "Read_StructModel_ReentrantProxy_Throws")]
        [TestCase(false, TestName = "Write_StructModel_ReentrantProxy_Throws")]
        public void StructModel_ReentrantProxy_Throws(bool read)
        {
            var options = new ModelReaderWriterOptions("J");
            options.AddProxy(new ReentrantStructModelProxy());

            var exception = Assert.Throws<InvalidOperationException>(() =>
            {
                if (read)
                {
                    ModelReaderWriter.Read<StructModel>(BinaryData.FromString("{\"number\":1}"), options);
                }
                else
                {
                    ModelReaderWriter.Write(new StructModel { Number = 1 }, options);
                }
            });
            StringAssert.Contains("reenter", exception!.Message);
            Assert.IsNull(options.ProxiedModel);
        }

        [Test]
        public void ConditionalProxy_CustomPlainTextFormat_RoundTrips()
        {
            // A proxy can take over for a caller-defined, non-JSON format. When the "PT" (plain text)
            // format is chosen, the proxy writes a plain-text representation instead of JSON.
            var options = new ModelReaderWriterOptions("PT");
            options.AddProxy(new PlainTextFormatProxy());

            BinaryData data = ModelReaderWriter.Write(new PlainTextModel { Value = "world" }, options);
            PlainTextModel? read = ModelReaderWriter.Read<PlainTextModel>(data, options);

            Assert.AreEqual("PlainText: world", data.ToString());
            Assert.IsNotNull(read);
            Assert.AreEqual("world", read!.Value);
        }

        [Test]
        public void ConditionalProxy_CustomPlainTextFormat_DeclinesForJsonFormat()
        {
            // The same proxy declines when the format is not "PT", so the base model writes JSON.
            var options = new ModelReaderWriterOptions("J");
            options.AddProxy(new PlainTextFormatProxy());

            BinaryData data = ModelReaderWriter.Write(new PlainTextModel { Value = "hello" }, options);

            Assert.AreEqual("{\"value\":\"hello\"}", data.ToString());
        }

        [TestCase("J")]
        [TestCase("W")]
        public void Write_JsonFormat_UsesProxyJsonWriter(string format)
        {
            var options = new ModelReaderWriterOptions(format);
            var proxy = new WireFormatProxy("J");
            options.AddProxy(proxy);
            var model = new PlainTextModel { Value = "hello" };
            const string expected = "{\"value\":\"proxied: hello\"}";

            Assert.AreEqual(expected, ModelReaderWriter.Write(model, options).ToString());
            Assert.AreEqual(expected, WriteBinaryContent(model, options).ToString());
            Assert.AreEqual(2, proxy.JsonWriteCount);
            Assert.AreEqual(0, proxy.PlainTextWriteCount);
            Assert.AreEqual(2, proxy.CanHandleCount);
            Assert.IsNull(options.ProxiedModel);
        }

        [Test]
        public void Write_UsesSelectedProxyWireFormat()
        {
            var options = new ModelReaderWriterOptions("W");
            var proxy = new WireFormatProxy("PT");
            options.AddProxy(proxy);
            var model = new PlainTextModel { Value = "hello" };

            Assert.AreEqual("proxied: hello", ModelReaderWriter.Write(model, options).ToString());
            using BinaryContent content = BinaryContent.Create(model, options);
            Assert.IsNull(content.MediaType);
            Assert.AreEqual("proxied: hello", WriteToBinaryData(content).ToString());
            Assert.AreEqual(2, proxy.PlainTextWriteCount);
            Assert.AreEqual(0, proxy.JsonWriteCount);
            Assert.IsNull(options.ProxiedModel);
        }

        [Test]
        public void Proxy_ReimplementingJsonModelInterface_IsCalledThroughTheInterface()
        {
            var options = new ModelReaderWriterOptions("J");
            options.AddProxy(new ReimplementingProxy());
            var model = new PlainTextModel { Value = "hello" };
            const string expected = "{\"value\":\"interface\"}";

            Assert.AreEqual(expected, ModelReaderWriter.Write(model, options).ToString());
            Assert.AreEqual(expected, WriteBinaryContent(model, options).ToString());
            Assert.AreEqual("interface", options.ResolveProxy((IPersistableModel<PlainTextModel>)model).Write(options).ToString());
            Assert.AreEqual("interface", ModelReaderWriter.Read<PlainTextModel>(BinaryData.FromString("{}"), options)!.Value);
            Assert.AreEqual("interface", ModelReaderWriter.Read<List<PlainTextModel>>(BinaryData.FromString("[{}]"), options)![0].Value);
        }

        [Test]
        public void Proxy_ReimplementingInterfaces_InheritedDefaultsCallTheInterfaces()
        {
            var json = new ModelReaderWriterOptions("J");
            var wire = new ModelReaderWriterOptions("W");
            json.AddProxy(new PartiallyReimplementingProxy());
            wire.AddProxy(new PartiallyReimplementingProxy());
            var model = new PlainTextModel { Value = "hello" };

            Assert.AreEqual("interface", ModelReaderWriter.Read<PlainTextModel>(BinaryData.FromString("{}"), json)!.Value);
            Assert.AreEqual("{\"value\":\"interface\"}", json.ResolveProxy((IPersistableModel<PlainTextModel>)model).Write(json).ToString());
            // The reimplemented wire format isn't JSON, so the inherited JSON writer rejects it.
            Assert.Throws<FormatException>(() => ModelReaderWriter.Write(model, wire));
        }

        private static void WriteValue(Utf8JsonWriter writer, string value)
        {
            writer.WriteStartObject();
            writer.WriteString("value", value);
            writer.WriteEndObject();
        }

        /// <summary>
        /// A proxy that reimplements <see cref="IJsonModel{T}"/>; serialization calls the interface methods.
        /// </summary>
        private sealed class ReimplementingProxy : PersistableModelProxy<PlainTextModel>, IJsonModel<PlainTextModel>
        {
            public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options) => WriteValue(writer, "class");

            public override PlainTextModel Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            {
                reader.Skip();
                return new PlainTextModel { Value = "class" };
            }

            public override BinaryData Write(ModelReaderWriterOptions options) => BinaryData.FromString("class");

            public override PlainTextModel Create(BinaryData data, ModelReaderWriterOptions options)
                => new PlainTextModel { Value = "class" };

            void IJsonModel<PlainTextModel>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options) => WriteValue(writer, "interface");

            PlainTextModel IJsonModel<PlainTextModel>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            {
                reader.Skip();
                return new PlainTextModel { Value = "interface" };
            }

            BinaryData IPersistableModel<PlainTextModel>.Write(ModelReaderWriterOptions options)
                => BinaryData.FromString("interface");

            PlainTextModel IPersistableModel<PlainTextModel>.Create(BinaryData data, ModelReaderWriterOptions options)
                => new PlainTextModel { Value = "interface" };

            string IPersistableModel<PlainTextModel>.GetFormatFromOptions(ModelReaderWriterOptions options) => "J";
        }

        /// <summary>
        /// A proxy that reimplements the JSON members and the wire format, and inherits the default
        /// <see cref="PersistableModelProxy{T}.Write(ModelReaderWriterOptions)"/> and
        /// <see cref="PersistableModelProxy{T}.Create(BinaryData, ModelReaderWriterOptions)"/>.
        /// </summary>
        private sealed class PartiallyReimplementingProxy : PersistableModelProxy<PlainTextModel>, IJsonModel<PlainTextModel>
        {
            public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options) => WriteValue(writer, "class");

            public override PlainTextModel Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            {
                reader.Skip();
                return new PlainTextModel { Value = "class" };
            }

            void IJsonModel<PlainTextModel>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options) => WriteValue(writer, "interface");

            PlainTextModel IJsonModel<PlainTextModel>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            {
                reader.Skip();
                return new PlainTextModel { Value = "interface" };
            }

            string IPersistableModel<PlainTextModel>.GetFormatFromOptions(ModelReaderWriterOptions options) => "X";
        }

        /// <summary>
        /// A proxy whose wire format is configurable: it writes JSON through its JSON writer and plain text
        /// through <see cref="PersistableModelProxy{T}.Write(ModelReaderWriterOptions)"/>.
        /// </summary>
        private sealed class WireFormatProxy : PersistableModelProxy<PlainTextModel>
        {
            private readonly string _wireFormat;
            internal int JsonWriteCount { get; private set; }
            internal int PlainTextWriteCount { get; private set; }
            internal int CanHandleCount { get; private set; }

            internal WireFormatProxy(string wireFormat) => _wireFormat = wireFormat;

            public override bool CanHandle(PlainTextModel model, ModelReaderWriterOptions options)
            {
                CanHandleCount++;
                return true;
            }

            public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                JsonWriteCount++;
                writer.WriteStartObject();
                writer.WriteString("value", $"proxied: {((PlainTextModel)options.ProxiedModel!).Value}");
                writer.WriteEndObject();
            }

            public override PlainTextModel Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
                => throw new NotSupportedException();

            public override string GetFormatFromOptions(ModelReaderWriterOptions options) => _wireFormat;

            public override BinaryData Write(ModelReaderWriterOptions options)
            {
                string format = options.Format == "W" ? _wireFormat : options.Format;
                if (format == "J")
                {
                    return base.Write(options);
                }

                PlainTextWriteCount++;
                return BinaryData.FromString($"proxied: {((PlainTextModel)options.ProxiedModel!).Value}");
            }
        }

        /// <summary>
        /// A proxy that takes over only when the caller-chosen format is "PT" (plain text),
        /// producing a plain-text representation instead of JSON. The condition reads
        /// <see cref="ModelReaderWriterOptions.Format"/>, proving a proxy can key on the format.
        /// </summary>
        private class PlainTextFormatProxy : PersistableModelProxy<PlainTextModel>
        {
            private const string Prefix = "PlainText: ";

            public override bool CanHandle(PlainTextModel model, ModelReaderWriterOptions options)
                => options.Format == "PT";

            public override bool CanHandle(ReadOnlyMemory<byte> data, ModelReaderWriterOptions options)
                => options.Format == "PT";

            public override bool CanHandle(Utf8JsonReader reader, ModelReaderWriterOptions options)
                => options.Format == "PT";

            // The proxy declines every JSON operation, so its JSON members are never called.
            public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
                => throw new NotSupportedException();

            public override PlainTextModel Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
                => throw new NotSupportedException();

            public override PlainTextModel Create(BinaryData data, ModelReaderWriterOptions options)
            {
                string s = data.ToString();
                return new PlainTextModel { Value = s.StartsWith(Prefix, StringComparison.Ordinal) ? s.Substring(Prefix.Length) : s };
            }

            public override BinaryData Write(ModelReaderWriterOptions options)
                => BinaryData.FromString($"{Prefix}{((PlainTextModel)options.ProxiedModel!).Value}");

            public override string GetFormatFromOptions(ModelReaderWriterOptions options) => "PT";
        }

        /// <summary>
        /// A value-type (struct) model used to verify proxies work for structs (no where T : class). Like generated
        /// struct models, it also implements <see cref="IJsonModel{T}"/> of object, which non-generic reads require.
        /// </summary>
        private struct StructModel : IJsonModel<StructModel>, IJsonModel<object>
        {
            public int Number { get; set; }

            StructModel IJsonModel<StructModel>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            {
                using var doc = JsonDocument.ParseValue(ref reader);
                return new StructModel { Number = doc.RootElement.TryGetProperty("number", out var n) ? n.GetInt32() : 0 };
            }

            StructModel IPersistableModel<StructModel>.Create(BinaryData data, ModelReaderWriterOptions options)
            {
                using var doc = JsonDocument.Parse(data);
                return new StructModel { Number = doc.RootElement.TryGetProperty("number", out var n) ? n.GetInt32() : 0 };
            }

            string IPersistableModel<StructModel>.GetFormatFromOptions(ModelReaderWriterOptions options) => "J";

            void IJsonModel<StructModel>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                writer.WriteStartObject();
                writer.WriteNumber("number"u8, Number);
                writer.WriteEndObject();
            }

            BinaryData IPersistableModel<StructModel>.Write(ModelReaderWriterOptions options)
                => BinaryData.FromString($"{{\"number\":{Number}}}");

            void IJsonModel<object>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
                => ((IJsonModel<StructModel>)this).Write(writer, options);

            object IJsonModel<object>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
                => ((IJsonModel<StructModel>)this).Create(ref reader, options);

            BinaryData IPersistableModel<object>.Write(ModelReaderWriterOptions options)
                => ((IPersistableModel<StructModel>)this).Write(options);

            object IPersistableModel<object>.Create(BinaryData data, ModelReaderWriterOptions options)
                => ((IPersistableModel<StructModel>)this).Create(data, options);

            string IPersistableModel<object>.GetFormatFromOptions(ModelReaderWriterOptions options) => "J";
        }

        /// <summary>
        /// A proxy over the value-type <see cref="StructModel"/> that produces a sentinel value when it handles the model.
        /// </summary>
        private class StructModelProxy : PersistableModelProxy<StructModel>
        {
            private readonly bool _handle;

            public StructModelProxy(bool handle)
            {
                _handle = handle;
            }

            public override bool CanHandle(StructModel model, ModelReaderWriterOptions options) => _handle;
            public override bool CanHandle(ReadOnlyMemory<byte> data, ModelReaderWriterOptions options) => _handle;
            public override bool CanHandle(Utf8JsonReader reader, ModelReaderWriterOptions options) => _handle;

            public override StructModel Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            {
                using var doc = JsonDocument.ParseValue(ref reader);
                return new StructModel { Number = 999 };
            }

            public override StructModel Create(BinaryData data, ModelReaderWriterOptions options)
                => new StructModel { Number = 999 };

            public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                writer.WriteStartObject();
                writer.WriteNumber("number"u8, 999);
                writer.WriteEndObject();
            }

            public override BinaryData Write(ModelReaderWriterOptions options)
                => BinaryData.FromString("{\"number\":999}");
        }

        /// <summary>
        /// A proxy that falls back to <see cref="ModelReaderWriter"/> with the struct model or payload it is handling,
        /// which selects this proxy again.
        /// </summary>
        private sealed class ReentrantStructModelProxy : PersistableModelProxy<StructModel>
        {
            private int _depth;

            public override StructModel Create(BinaryData data, ModelReaderWriterOptions options)
                => Reenter(() => ModelReaderWriter.Read<StructModel>(data, options));

            public override StructModel Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
                => throw new NotSupportedException();

            // Unboxes the model; ModelReaderWriter boxes it again.
            public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
                => Reenter(() => ModelReaderWriter.Write((StructModel)options.ProxiedModel!, options));

            private TResult Reenter<TResult>(Func<TResult> operation)
            {
                if (++_depth > 25)
                {
                    Assert.Fail("The re-entry guard did not stop the recursion.");
                }

                try
                {
                    return operation();
                }
                finally
                {
                    _depth--;
                }
            }
        }
    }
}
