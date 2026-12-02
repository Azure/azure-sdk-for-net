// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Collections.Generic;
using ClientModel.Tests.Mocks;
using NUnit.Framework;

namespace System.ClientModel.Tests.ModelReaderWriterTests.Proxies
{
    /// <summary>
    /// Behavior of proxy registration on <see cref="ClientPipelineOptions"/>.
    /// </summary>
    public class ProxyClientOptionsTests
    {
        private const string SpecialToolJson = "{\"type\":\"special\",\"name\":\"docs\"}";
        private const string OtherToolJson = "{\"type\":\"other\",\"name\":\"docs\"}";

        private static TestTool Read(string json, ModelReaderWriterOptions? options)
            => ModelReaderWriter.Read<TestTool>(BinaryData.FromString(json), options)!;

        // Builds the options a client uses to read and write models from the proxies on its client options.
        private static ModelReaderWriterOptions CreateModelReaderWriterOptions(ClientPipelineOptions clientOptions)
        {
            var options = new ModelReaderWriterOptions("J");
            foreach (PersistableModelProxy proxy in clientOptions.PersistableModelProxies)
            {
                options.Proxies.Add(proxy);
            }
            return options;
        }

        [Test]
        public void ClientOptions_PersistableModelProxiesRejectNull()
        {
            var options = new ClientPipelineOptions();

            Assert.Throws<ArgumentNullException>(() => options.PersistableModelProxies.Add(null!));
            Assert.Throws<ArgumentNullException>(() => options.PersistableModelProxies.Insert(0, null!));
            Assert.That(options.PersistableModelProxies, Is.Empty);
        }

        [Test]
        public void ClientOptions_PersistableModelProxiesCreateModelReaderWriterOptionsThatUseTheProxy()
        {
            var options = new ClientPipelineOptions();
            Assert.That(options.PersistableModelProxies, Is.Empty);
            Assert.IsFalse(options.PersistableModelProxies.IsReadOnly);

            var proxy = new DerivedTestToolProxy("special");
            options.PersistableModelProxies.Add(proxy);

            Assert.That(options.PersistableModelProxies, Is.EqualTo(new PersistableModelProxy[] { proxy }));
            ModelReaderWriterOptions registrations = CreateModelReaderWriterOptions(options);
            Assert.That(Read(SpecialToolJson, registrations), Is.InstanceOf<DerivedTestTool>());
            Assert.That(Read(OtherToolJson, registrations).GetType(), Is.EqualTo(typeof(TestTool)));
        }

        // Creating a pipeline freezes the client options, so both entry points must freeze the registrations.
        [TestCase(false, TestName = "ClientOptions_FreezeFreezesRegisteredProxies")]
        [TestCase(true, TestName = "ClientOptions_CreatingAPipelineFreezesRegisteredProxies")]
        public void ClientOptions_FreezeFreezesRegisteredProxies(bool createPipeline)
        {
            var options = new ClientPipelineOptions
            {
                Transport = new MockPipelineTransport("transport", 200)
            };
            options.PersistableModelProxies.Add(new DerivedTestToolProxy("special"));
            IList<PersistableModelProxy> registrations = options.PersistableModelProxies;
            Assert.IsFalse(registrations.IsReadOnly);

            if (createPipeline)
            {
                ClientPipeline.Create(options);
            }
            else
            {
                options.Freeze();
            }

            Assert.IsTrue(registrations.IsReadOnly);
            Assert.AreSame(registrations, options.PersistableModelProxies);
            Assert.Throws<InvalidOperationException>(() => registrations.Add(new DerivedTestToolProxy("other")));
            Assert.Throws<InvalidOperationException>(() => registrations.Insert(0, new DerivedTestToolProxy("other")));
            Assert.Throws<InvalidOperationException>(() => registrations[0] = new DerivedTestToolProxy("other"));
            Assert.Throws<InvalidOperationException>(() => registrations.Remove(registrations[0]));
            Assert.Throws<InvalidOperationException>(() => registrations.RemoveAt(0));
            Assert.Throws<InvalidOperationException>(() => registrations.Clear());
            Assert.AreEqual(1, registrations.Count);

            ModelReaderWriterOptions modelOptions = CreateModelReaderWriterOptions(options);
            Assert.That(Read(SpecialToolJson, modelOptions), Is.InstanceOf<DerivedTestTool>());
            Assert.That(Read(OtherToolJson, modelOptions).GetType(), Is.EqualTo(typeof(TestTool)));
        }

        [Test]
        public void ClientOptions_PersistableModelProxiesFirstAccessedAfterCreatingAPipelineAreReadOnly()
        {
            var options = new ClientPipelineOptions
            {
                Transport = new MockPipelineTransport("transport", 200)
            };

            ClientPipeline.Create(options);

            Assert.IsTrue(options.PersistableModelProxies.IsReadOnly);
            Assert.That(options.PersistableModelProxies, Is.Empty);
            Assert.Throws<InvalidOperationException>(
                () => options.PersistableModelProxies.Add(new DerivedTestToolProxy("other")));
        }

        [Test]
        public void ClientOptionsClone_OfFrozenOptionsAcceptsNewProxies()
        {
            var options = new ClientPipelineOptions();
            var special = new DerivedTestToolProxy("special");
            options.PersistableModelProxies.Add(special);
            options.Freeze();

            ClientPipelineOptions clone = options.Clone();
            Assert.IsFalse(clone.PersistableModelProxies.IsReadOnly);
            Assert.That(clone.PersistableModelProxies, Is.EqualTo(new PersistableModelProxy[] { special }));
            clone.PersistableModelProxies.Add(new DerivedTestToolProxy("other"));

            Assert.That(Read(OtherToolJson, CreateModelReaderWriterOptions(clone)), Is.InstanceOf<DerivedTestTool>());
            Assert.That(Read(OtherToolJson, CreateModelReaderWriterOptions(options)).GetType(), Is.EqualTo(typeof(TestTool)));
            Assert.That(options.PersistableModelProxies, Is.EqualTo(new PersistableModelProxy[] { special }));
        }
    }
}
