// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.ClientModel.Tests.ModelReaderWriterTests.Proxies.Support;
using System.Collections.Generic;
using System.Text.Json;
using NUnit.Framework;

namespace System.ClientModel.Tests.ModelReaderWriterTests.Proxies
{
    public class ModelReaderWriterProxiedModelTests
    {
        [Test]
        public void ProxiedModel_IsSetToOriginalModel_DuringProxyWrite()
        {
            var options = new ModelReaderWriterOptions("J");
            var proxy = new TrackingModel();
            options.Proxies.Add(proxy);

            var model = new SimpleModel();
            ModelReaderWriter.Write(model, options);

            Assert.AreSame(model, proxy.CapturedProxiedModelOnWrite,
                "ProxiedModel must be set to the original model when proxy.Write is called, " +
                "so the proxy can read the model's state during serialization.");
        }

        [Test]
        public void ProxiedModel_IsSetToOriginalModel_DuringProxyCreateBinaryData()
        {
            var options = new ModelReaderWriterOptions("J");
            var proxy = new TrackingModel();
            options.Proxies.Add(proxy);

            var model = new SimpleModel();
            var data = BinaryData.FromString("{}");
            options.ReadWithChain<SimpleModel>((IPersistableModel<SimpleModel>)model, data);

            Assert.AreSame(model, proxy.CapturedProxiedModelOnBinaryCreate,
                "ProxiedModel must be set to the original model when proxy.Create(BinaryData) is called, " +
                "so the proxy knows which model instance it is acting on behalf of.");
        }

        [Test]
        public void ProxiedModel_IsSetToRequestedTypeInstance_DuringProxyCreateReader()
        {
            var options = new ModelReaderWriterOptions("J");
            var proxy = new TrackingModel();
            options.Proxies.Add(proxy);

            SimpleModel? result = JsonSerializer.Deserialize<SimpleModel>("{}", CreateSerializerOptions(options));

            Assert.IsNotNull(result);
            Assert.IsInstanceOf<SimpleModel>(proxy.CapturedProxiedModelOnReaderCreate,
                "ProxiedModel must be set to an empty instance of the requested type when proxy.Create(ref reader) " +
                "is called through JsonModelConverter.");
            Assert.AreNotSame(result, proxy.CapturedProxiedModelOnReaderCreate);
        }

        [Test]
        public void ProxiedModel_IsNull_WhenNoProxyExists_Write()
        {
            var options = new ModelReaderWriterOptions("J");
            var model = new SimpleModel();

            var resolved = options.ResolveProxy<SimpleModel>((IPersistableModel<SimpleModel>)model);

            Assert.AreSame(model, resolved,
                "ResolveProxy must return the model itself when no proxy is registered.");
            Assert.IsNull(options.ProxiedModel,
                "ProxiedModel must remain null when no proxy is registered, " +
                "because there is no proxy that needs to access the original model.");
        }

        [Test]
        public void ProxiedModel_IsStillSetAfterSuccessfulProxyRead()
        {
            var options = new ModelReaderWriterOptions("J");
            var proxy = new TrackingModel();
            options.Proxies.Add(proxy);

            var model = new SimpleModel();
            var data = BinaryData.FromString("{}");
            options.ReadWithChain<SimpleModel>((IPersistableModel<SimpleModel>)model, data);

            Assert.AreSame(model, options.ProxiedModel,
                "ProxiedModel must remain set to the original model after a proxy successfully handles a read, " +
                "because downstream code may still need to reference the original model.");
        }

        [Test]
        public void ProxiedModel_IsCorrectForEachProxy_InChain()
        {
            var options = new ModelReaderWriterOptions("J");
            var proxy1 = new ChainProxy(handleRead: true);
            var proxy2 = new ChainProxy(handleRead: false);

            options.Proxies.Add(proxy1);
            options.Proxies.Add(proxy2);

            var model = new SimpleModel();
            var data = BinaryData.FromString("{}");
            options.ReadWithChain<SimpleModel>((IPersistableModel<SimpleModel>)model, data);

            Assert.IsNull(proxy2.CapturedProxiedModelOnCreate,
                "proxy2 was never reached because proxy1 handled — CapturedProxiedModelOnCreate must be null.");
            Assert.AreSame(model, proxy1.CapturedProxiedModelOnCreate,
                "ProxiedModel must be set to the original model when the proxy that handles the read " +
                "is called. ProxiedModel must not leak state between chain attempts.");
        }

        [Test]
        public void ProxiedModel_IsCorrectForEachProxy_InChain_ReaderPath()
        {
            var options = new ModelReaderWriterOptions("J");
            var proxy1 = new ChainProxy(handleRead: true);
            var proxy2 = new ChainProxy(handleRead: false);

            options.Proxies.Add(proxy1);
            options.Proxies.Add(proxy2);

            JsonSerializer.Deserialize<SimpleModel>("{}", CreateSerializerOptions(options));

            Assert.IsNull(proxy2.CapturedProxiedModelOnCreate,
                "proxy2 was never reached because proxy1 handled — CapturedProxiedModelOnCreate must be null.");
            Assert.IsInstanceOf<SimpleModel>(proxy1.CapturedProxiedModelOnCreate,
                "ProxiedModel must be set when the proxy that handles the read " +
                "in the reader-based chain is called.");
        }

        [Test]
        public void ProxiedModel_IsSetPerElement_InCollection()
        {
            var options = new ModelReaderWriterOptions("J");
            var proxy = new TrackingModel();
            options.Proxies.Add(proxy);

            List<SimpleModel>? models = ModelReaderWriter.Read<List<SimpleModel>>(BinaryData.FromString("[{},{},{}]"), options);

            Assert.AreEqual(3, models!.Count, "Expected 3 elements to be read from the collection.");
            Assert.AreEqual(3, proxy.ProxiedModelsOnReaderCreate.Count,
                "The proxy must read each element of the collection.");
            foreach (object? proxiedModel in proxy.ProxiedModelsOnReaderCreate)
            {
                Assert.IsInstanceOf<SimpleModel>(proxiedModel,
                    "ProxiedModel must be set when reading each element of a collection.");
            }
        }

        private static JsonSerializerOptions CreateSerializerOptions(ModelReaderWriterOptions options)
            => new() { Converters = { new JsonModelConverter(options) } };
    }
}
