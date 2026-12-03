// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using static System.ClientModel.Tests.ModelReaderWriterTests.Proxies.Support.BinaryContentHelper;

namespace System.ClientModel.Tests.ModelReaderWriterTests.Proxies
{
    /// <summary>
    /// Behavior of <see cref="ModelReaderWriterOptions.AddProxy{T}(PersistableModelProxy{T})"/>.
    /// </summary>
    public class ProxyRegistrationTests
    {
        private static readonly BinaryData AnimalJson = BinaryData.FromString("{\"name\":\"payload\"}");

        [Test]
        public void AddProxy_AfterUse_AppliesToLaterOperations()
        {
            var options = new ModelReaderWriterOptions("J");
            var model = new Animal { Name = "original" };
            Assert.AreEqual("{\"name\":\"original\"}", ModelReaderWriter.Write(model, options).ToString());
            Assert.AreEqual("payload", ModelReaderWriter.Read<Animal>(AnimalJson, options)!.Name);

            options.AddProxy(new LabelProxy<Animal>("added"));

            Assert.AreEqual("added", GetLabel(ModelReaderWriter.Write(model, options)));
            Assert.AreEqual("added", ModelReaderWriter.Read<Animal>(AnimalJson, options)!.Name);
        }

        [Test]
        public void AddProxy_WhileOtherThreadsUseTheOptions_DoesNotDisruptThem()
        {
            const int users = 4;
            var options = new ModelReaderWriterOptions("J");
            options.AddProxy(new LabelProxy<Animal>("first"));
            var model = new Animal { Name = "original" };
            long serializations = 0;
            using var done = new ManualResetEventSlim();

            Task[] tasks = Enumerable.Range(0, users).Select(_ => Task.Run(() =>
            {
                while (!done.IsSet)
                {
                    if (GetLabel(ModelReaderWriter.Write(model, options)) != "first" ||
                        ModelReaderWriter.Read<Animal>(AnimalJson, options)!.Name != "first")
                    {
                        throw new InvalidOperationException("A proxy added concurrently changed the selected proxy.");
                    }
                    Interlocked.Increment(ref serializations);
                }
            })).ToArray();

            try
            {
                // Proxies for the same type are consulted after the first one, and proxies for a derived type don't apply
                // to an Animal, so the added proxies must not change what the other threads observe. Each addition waits
                // for another serialization, so additions and serialization interleave.
                for (int i = 0; i < 100; i++)
                {
                    long seen = Interlocked.Read(ref serializations);
                    options.AddProxy(new LabelProxy<Animal>($"later-{i}"));
                    options.AddProxy(new LabelProxy<SpecialAnimal>($"special-{i}"));
                    Assert.IsTrue(SpinWait.SpinUntil(() => Interlocked.Read(ref serializations) > seen, TimeSpan.FromSeconds(30)));
                }
            }
            finally
            {
                done.Set();
                Assert.IsTrue(Task.WaitAll(tasks, TimeSpan.FromSeconds(30)));
            }
        }

        [Test]
        public void AddProxy_FromSeveralThreadsAtOnce_KeepsEveryProxy()
        {
            const int threads = 4;
            const int proxiesPerThread = 50;
            var options = new ModelReaderWriterOptions("J");
            using var start = new Barrier(threads);

            Task[] tasks = Enumerable.Range(0, threads).Select(thread => Task.Run(() =>
            {
                start.SignalAndWait(TimeSpan.FromSeconds(30));
                for (int i = 0; i < proxiesPerThread; i++)
                {
                    string name = $"{thread}-{i}";
                    options.AddProxy(new LabelProxy<Animal>(name, handledName: name));
                }
            })).ToArray();
            Assert.IsTrue(Task.WaitAll(tasks, TimeSpan.FromSeconds(30)));

            for (int thread = 0; thread < threads; thread++)
            {
                for (int i = 0; i < proxiesPerThread; i++)
                {
                    string name = $"{thread}-{i}";
                    Assert.AreEqual(name, GetLabel(ModelReaderWriter.Write(new Animal { Name = name }, options)), name);
                }
            }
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

        [Test]
        public void BinaryContent_SelectsModelProxyAtCreation()
        {
            var options = new ModelReaderWriterOptions("J");
            options.AddProxy(new LabelProxy<Animal>("created"));
            var model = new SpecialAnimal { Name = "parent", Child = new SpecialAnimal { Name = "child" } };
            using BinaryContent content = BinaryContent.Create<Animal>(model, options);

            // A proxy for the more derived type is consulted first by models resolved afterward.
            options.AddProxy(new LabelProxy<SpecialAnimal>("added"));

            // The body's model keeps the proxy selected at creation; nested models are resolved when the body is written.
            using JsonDocument written = JsonDocument.Parse(WriteToBinaryData(content).ToMemory());
            Assert.AreEqual("created", written.RootElement.GetProperty("label").GetString());
            Assert.AreEqual("added", written.RootElement.GetProperty("child").GetProperty("label").GetString());

            using BinaryContent later = BinaryContent.Create<Animal>(model, options);
            using JsonDocument laterWritten = JsonDocument.Parse(WriteToBinaryData(later).ToMemory());
            Assert.AreEqual("added", laterWritten.RootElement.GetProperty("label").GetString());
            Assert.AreEqual("added", laterWritten.RootElement.GetProperty("child").GetProperty("label").GetString());
        }

        private static string? GetLabel(BinaryData data)
        {
            using JsonDocument document = JsonDocument.Parse(data);
            return document.RootElement.TryGetProperty("label", out JsonElement label) ? label.GetString() : null;
        }

        public class Animal : IJsonModel<Animal>
        {
            public string Name { get; set; } = "";

            public Animal? Child { get; set; }

            void IJsonModel<Animal>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                writer.WriteStartObject();
                writer.WriteString("name"u8, Name);
                if (Child is not null)
                {
                    writer.WritePropertyName("child"u8);
                    ((IJsonModel<Animal>)Child).Write(writer, options);
                }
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

        // Handles every TAnimal (no CanHandle overrides), or with handledName only the models with that name. Writes its
        // label and resolves nested children through the received options; reads produce a TAnimal named after the label.
        private sealed class LabelProxy<TAnimal> : PersistableModelProxy<TAnimal> where TAnimal : Animal, new()
        {
            private readonly string _label;
            private readonly string? _handledName;

            public LabelProxy(string label, string? handledName = null)
            {
                _label = label;
                _handledName = handledName;
            }

            public override bool CanHandle(TAnimal model, ModelReaderWriterOptions options)
                => _handledName is null || model.Name == _handledName;

            public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                var animal = (Animal)options.ProxiedModel!;
                writer.WriteStartObject();
                writer.WriteString("label"u8, _label);
                if (animal.Child is not null)
                {
                    writer.WritePropertyName("child"u8);
                    options.ResolveProxy((IJsonModel<Animal>)animal.Child).Write(writer, options);
                }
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
