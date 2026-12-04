// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Text.Json;
using NUnit.Framework;

namespace System.ClientModel.Tests.ModelReaderWriterTests.Proxies
{
    /// <summary>
    /// Behavior of <see cref="ModelReaderWriterOptions.AddProxy{T}(PersistableModelProxy{T})"/>.
    /// </summary>
    public class ProxyRegistrationTests
    {
        private static readonly BinaryData AnimalJson = BinaryData.FromString("{\"name\":\"payload\"}");

        [TestCase("Write")]
        [TestCase("Read")]
        [TestCase("BinaryContent")]
        public void AddProxy_AfterTheOptionsAreUsed_Throws(string firstUse)
        {
            var options = new ModelReaderWriterOptions("J");
            options.AddProxy(new LabelProxy<Animal>("first"));
            Use(options, firstUse);

            var exception = Assert.Throws<InvalidOperationException>(() => options.AddProxy(new LabelProxy<SpecialAnimal>("added")));
            StringAssert.Contains("used", exception!.Message);
            // The proxies added before the first use still apply.
            Assert.AreEqual("first", GetLabel(ModelReaderWriter.Write(new SpecialAnimal(), options)));
        }

        [Test]
        public void AddProxy_AfterUseWithoutProxies_Throws()
        {
            var options = new ModelReaderWriterOptions("J");
            Assert.AreEqual("{\"name\":\"original\"}", ModelReaderWriter.Write(new Animal { Name = "original" }, options).ToString());

            Assert.Throws<InvalidOperationException>(() => options.AddProxy(new LabelProxy<Animal>("added")));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void AddProxy_OnSharedOptions_Throws(bool xml)
        {
            ModelReaderWriterOptions shared = xml ? ModelReaderWriterOptions.Xml : ModelReaderWriterOptions.Json;

            Assert.Throws<InvalidOperationException>(() => shared.AddProxy(new LabelProxy<Animal>("proxy")));
            Assert.IsFalse(shared.HasProxies);
        }

        [Test]
        public void AddProxy_NullProxy_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new ModelReaderWriterOptions("J").AddProxy<Animal>(null!));
            Assert.Throws<ArgumentNullException>(() => new ClientPipelineOptions().AddProxy<Animal>(null!));
        }

        private static void Use(ModelReaderWriterOptions options, string operation)
        {
            switch (operation)
            {
                case "Write":
                    ModelReaderWriter.Write(new Animal(), options);
                    break;
                case "Read":
                    ModelReaderWriter.Read<Animal>(AnimalJson, options);
                    break;
                case "BinaryContent":
                    using (BinaryContent.Create<Animal>(new Animal(), options))
                    {
                    }
                    break;
            }
        }

        private static string? GetLabel(BinaryData data)
        {
            using JsonDocument document = JsonDocument.Parse(data);
            return document.RootElement.TryGetProperty("label", out JsonElement label) ? label.GetString() : null;
        }

        public class Animal : IJsonModel<Animal>
        {
            public string Name { get; set; } = "";

            void IJsonModel<Animal>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                writer.WriteStartObject();
                writer.WriteString("name"u8, Name);
                writer.WriteEndObject();
            }

            Animal IJsonModel<Animal>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            {
                using JsonDocument document = JsonDocument.ParseValue(ref reader);
                return new Animal { Name = document.RootElement.GetProperty("name").GetString()! };
            }

            BinaryData IPersistableModel<Animal>.Write(ModelReaderWriterOptions options)
                => throw new NotSupportedException();

            Animal IPersistableModel<Animal>.Create(BinaryData data, ModelReaderWriterOptions options)
            {
                using JsonDocument document = JsonDocument.Parse(data);
                return new Animal { Name = document.RootElement.GetProperty("name").GetString()! };
            }

            string IPersistableModel<Animal>.GetFormatFromOptions(ModelReaderWriterOptions options) => "J";
        }

        public class SpecialAnimal : Animal
        {
        }

        // Handles every TAnimal: writes its label, and reads produce a TAnimal named after the label.
        private sealed class LabelProxy<TAnimal> : PersistableModelProxy<TAnimal> where TAnimal : Animal, new()
        {
            private readonly string _label;

            public LabelProxy(string label) => _label = label;

            public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                writer.WriteStartObject();
                writer.WriteString("label"u8, _label);
                writer.WriteEndObject();
            }

            public override TAnimal Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            {
                using JsonDocument document = JsonDocument.ParseValue(ref reader);
                return new TAnimal { Name = _label };
            }
        }
    }
}
