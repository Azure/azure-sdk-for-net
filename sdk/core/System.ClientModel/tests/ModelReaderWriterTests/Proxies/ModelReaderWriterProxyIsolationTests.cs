// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.ClientModel.Tests.ModelReaderWriterTests.Proxies.Support;
using System.Collections.Concurrent;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using static System.ClientModel.Tests.ModelReaderWriterTests.Proxies.Support.BinaryContentHelper;

namespace System.ClientModel.Tests.ModelReaderWriterTests.Proxies
{
    public class ModelReaderWriterProxyIsolationTests
    {
        [Test]
        public void ClientWireOptions_ConcurrentReadsDoNotShareExecutionState()
        {
            using var barrier = new Barrier(2);
            var proxy = new ConcurrentReadProxy(barrier);
            var wireOptions = new ModelReaderWriterOptions("W");
            wireOptions.Proxies.Add(proxy);

            Task first = Task.Factory.StartNew(
                () => ModelReaderWriter.Read<SimpleModel>(BinaryData.FromString("{}"), wireOptions),
                CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            Task second = Task.Factory.StartNew(
                () => ModelReaderWriter.Read<SimpleModel>(BinaryData.FromString("{}"), wireOptions),
                CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            Task.WaitAll(first, second);

            var calls = proxy.Observed.ToArray();
            Assert.AreEqual(2, calls.Length);
            Assert.AreSame(wireOptions, calls[0].Options);
            Assert.AreSame(wireOptions, calls[1].Options);
            Assert.IsNotNull(calls[0].Model);
            Assert.IsNotNull(calls[1].Model);
            Assert.AreNotSame(calls[0].Model, calls[1].Model);
            Assert.IsNull(wireOptions.ProxiedModel);
        }

        [Test]
        public void ClientWireOptions_ConcurrentWritesDoNotShareExecutionState()
        {
            using var barrier = new Barrier(2);
            var proxy = new ConcurrentWriteProxy(barrier);
            var wireOptions = new ModelReaderWriterOptions("W");
            wireOptions.Proxies.Add(proxy);

            Task<string> first = Task.Factory.StartNew(
                () => ModelReaderWriter.Write(new PlainTextModel { Value = "first" }, wireOptions).ToString(),
                CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            Task<string> second = Task.Factory.StartNew(
                () => ModelReaderWriter.Write(new PlainTextModel { Value = "second" }, wireOptions).ToString(),
                CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            Task.WaitAll(first, second);

            Assert.AreEqual("{\"value\":\"first\"}", first.Result);
            Assert.AreEqual("{\"value\":\"second\"}", second.Result);
            var calls = proxy.Observed.ToArray();
            Assert.AreEqual(2, calls.Length);
            Assert.AreSame(wireOptions, calls[0]);
            Assert.AreSame(wireOptions, calls[1]);
            Assert.IsNull(wireOptions.ProxiedModel);
        }

        [Test]
        public void BinaryContent_ProxyWriteDoesNotMutateCallerOptions()
        {
            using var barrier = new Barrier(1);
            var proxy = new ConcurrentWriteProxy(barrier);
            var options = new ModelReaderWriterOptions("J");
            options.Proxies.Add(proxy);

            Assert.AreEqual("{\"value\":\"original\"}",
                WriteBinaryContent(new PlainTextModel { Value = "original" }, options).ToString());
            Assert.IsNull(options.ProxiedModel);
            Assert.AreSame(options, proxy.Observed.ToArray()[0]);
        }

        [Test]
        public void BinaryContent_ConcurrentProxyWritesDoNotShareExecutionState()
        {
            using var barrier = new Barrier(2);
            var proxy = new ConcurrentWriteProxy(barrier);
            var options = new ModelReaderWriterOptions("J");
            options.Proxies.Add(proxy);

            Task<string> first = Task.Factory.StartNew(
                () => WriteBinaryContent(new PlainTextModel { Value = "first" }, options).ToString(),
                CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            Task<string> second = Task.Factory.StartNew(
                () => WriteBinaryContent(new PlainTextModel { Value = "second" }, options).ToString(),
                CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            Task.WaitAll(first, second);

            Assert.AreEqual("{\"value\":\"first\"}", first.Result);
            Assert.AreEqual("{\"value\":\"second\"}", second.Result);
            Assert.IsNull(options.ProxiedModel);
            var calls = proxy.Observed.ToArray();
            Assert.AreEqual(2, calls.Length);
            Assert.AreSame(options, calls[0]);
            Assert.AreSame(options, calls[1]);
        }

        [Test]
        public void BinaryContent_NestedDeferredBodiesDoNotShareProxyState()
        {
            var options = new ModelReaderWriterOptions("J");
            options.Proxies.Add(new DeferredBodiesParentProxy());
            options.Proxies.Add(new ProxiedValueProxy());

            string json = ModelReaderWriter.Write(new SimpleModel(), options).ToString();

            Assert.AreEqual("[{\"proxied\":\"first\"},{\"proxied\":\"second\"}]", json);
        }

        // Forwards the received options to two BinaryContent instances and only
        // serializes them after both exist.
        private sealed class DeferredBodiesParentProxy : PersistableModelProxy<SimpleModel>, IJsonModel<SimpleModel>
        {
            SimpleModel IJsonModel<SimpleModel>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
                => throw new NotSupportedException();

            public override SimpleModel Create(BinaryData data, ModelReaderWriterOptions options)
                => throw new NotSupportedException();

            void IJsonModel<SimpleModel>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                using BinaryContent first = BinaryContent.Create(new PlainTextModel { Value = "first" }, options);
                using BinaryContent second = BinaryContent.Create(new PlainTextModel { Value = "second" }, options);

                writer.WriteStartArray();
                foreach (BinaryContent content in new[] { first, second })
                {
                    writer.WriteRawValue(WriteToBinaryData(content).ToMemory().Span);
                }
                writer.WriteEndArray();
            }

            public override BinaryData Write(ModelReaderWriterOptions options)
                => throw new NotSupportedException();

            public override string GetFormatFromOptions(ModelReaderWriterOptions options) => "J";
        }

        private sealed class ProxiedValueProxy : PersistableModelProxy<PlainTextModel>, IJsonModel<PlainTextModel>
        {
            PlainTextModel IJsonModel<PlainTextModel>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
                => throw new NotSupportedException();

            public override PlainTextModel Create(BinaryData data, ModelReaderWriterOptions options)
                => throw new NotSupportedException();

            void IJsonModel<PlainTextModel>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                writer.WriteStartObject();
                writer.WriteString("proxied"u8, ((PlainTextModel)options.ProxiedModel!).Value);
                writer.WriteEndObject();
            }

            public override BinaryData Write(ModelReaderWriterOptions options)
                => throw new NotSupportedException();

            public override string GetFormatFromOptions(ModelReaderWriterOptions options) => "J";
        }

        private sealed class ConcurrentWriteProxy : PersistableModelProxy<PlainTextModel>, IJsonModel<PlainTextModel>
        {
            private readonly Barrier _barrier;
            internal ConcurrentBag<ModelReaderWriterOptions> Observed { get; } = new();

            internal ConcurrentWriteProxy(Barrier barrier) => _barrier = barrier;

            PlainTextModel IJsonModel<PlainTextModel>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
                => new PlainTextModel();

            public override PlainTextModel Create(BinaryData data, ModelReaderWriterOptions options)
                => new PlainTextModel();

            void IJsonModel<PlainTextModel>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                if (!_barrier.SignalAndWait(TimeSpan.FromSeconds(10)))
                {
                    throw new TimeoutException("Concurrent proxy writes did not overlap.");
                }

                Observed.Add(options);
                writer.WriteStartObject();
                writer.WriteString("value"u8, ((PlainTextModel)options.ProxiedModel!).Value);
                writer.WriteEndObject();
            }

            public override BinaryData Write(ModelReaderWriterOptions options)
                => BinaryData.FromString("{}");

            public override string GetFormatFromOptions(ModelReaderWriterOptions options) => "J";
        }

        private sealed class ConcurrentReadProxy : PersistableModelProxy<SimpleModel>
        {
            private readonly Barrier _barrier;
            internal ConcurrentBag<(ModelReaderWriterOptions Options, object? Model)> Observed { get; } = new();

            internal ConcurrentReadProxy(Barrier barrier) => _barrier = barrier;

            public override SimpleModel Create(BinaryData data, ModelReaderWriterOptions options)
            {
                if (!_barrier.SignalAndWait(TimeSpan.FromSeconds(10)))
                {
                    throw new TimeoutException("Concurrent proxy reads did not overlap.");
                }

                Observed.Add((options, options.ProxiedModel));
                return new SimpleModel();
            }

            public override BinaryData Write(ModelReaderWriterOptions options)
                => BinaryData.FromString("{}");

            public override string GetFormatFromOptions(ModelReaderWriterOptions options) => "J";
        }
    }
}
