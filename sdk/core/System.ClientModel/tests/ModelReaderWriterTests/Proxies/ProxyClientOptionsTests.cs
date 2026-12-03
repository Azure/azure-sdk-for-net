// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using ClientModel.Tests.Mocks;
using NUnit.Framework;

namespace System.ClientModel.Tests.ModelReaderWriterTests.Proxies
{
    /// <summary>
    /// Behavior of <see cref="ClientPipelineOptions.AddProxy{T}(PersistableModelProxy{T})"/>.
    /// </summary>
    public class ProxyClientOptionsTests
    {
        private const string SpecialToolJson = "{\"type\":\"special\",\"name\":\"docs\"}";
        private const string OtherToolJson = "{\"type\":\"other\",\"name\":\"docs\"}";

        private static TestTool Read(string json, ModelReaderWriterOptions? options)
            => ModelReaderWriter.Read<TestTool>(BinaryData.FromString(json), options)!;

        // Builds the options a client uses to read and write models from the proxies added to its client options.
        private static ModelReaderWriterOptions CreateModelReaderWriterOptions(ClientPipelineOptions clientOptions)
        {
            var options = new ModelReaderWriterOptions("J");
            options.AddProxies(clientOptions.ModelProxies);
            return options;
        }

        [Test]
        public void ClientOptions_AddProxy_RejectsNull()
        {
            var options = new ClientPipelineOptions();

            Assert.Throws<ArgumentNullException>(() => options.AddProxy<TestTool>(null!));
            Assert.IsTrue(options.ModelProxies.IsEmpty);
        }

        [Test]
        public void ClientOptions_AddProxy_AppliesToModelReaderWriterOptionsBuiltFromTheOptions()
        {
            var options = new ClientPipelineOptions();
            options.AddProxy(new DerivedTestToolProxy("special"));

            ModelReaderWriterOptions modelOptions = CreateModelReaderWriterOptions(options);
            Assert.That(Read(SpecialToolJson, modelOptions), Is.InstanceOf<DerivedTestTool>());
            Assert.That(Read(OtherToolJson, modelOptions).GetType(), Is.EqualTo(typeof(TestTool)));
        }

        // Creating a pipeline freezes the client options, so both entry points must reject new proxies.
        [TestCase(false, TestName = "ClientOptions_AddProxy_AfterFreeze_Throws")]
        [TestCase(true, TestName = "ClientOptions_AddProxy_AfterCreatingAPipeline_Throws")]
        public void ClientOptions_AddProxy_AfterFreeze_Throws(bool createPipeline)
        {
            var options = new ClientPipelineOptions
            {
                Transport = new MockPipelineTransport("transport", 200)
            };
            options.AddProxy(new DerivedTestToolProxy("special"));

            if (createPipeline)
            {
                ClientPipeline.Create(options);
            }
            else
            {
                options.Freeze();
            }

            Assert.Throws<InvalidOperationException>(() => options.AddProxy(new DerivedTestToolProxy("other")));

            ModelReaderWriterOptions modelOptions = CreateModelReaderWriterOptions(options);
            Assert.That(Read(SpecialToolJson, modelOptions), Is.InstanceOf<DerivedTestTool>());
            Assert.That(Read(OtherToolJson, modelOptions).GetType(), Is.EqualTo(typeof(TestTool)));
        }

        [Test]
        public void ClientOptionsClone_OfFrozenOptionsAcceptsNewProxies()
        {
            var options = new ClientPipelineOptions();
            options.AddProxy(new DerivedTestToolProxy("special"));
            options.Freeze();

            ClientPipelineOptions clone = options.Clone();
            clone.AddProxy(new DerivedTestToolProxy("other"));

            ModelReaderWriterOptions cloneOptions = CreateModelReaderWriterOptions(clone);
            Assert.That(Read(SpecialToolJson, cloneOptions), Is.InstanceOf<DerivedTestTool>());
            Assert.That(Read(OtherToolJson, cloneOptions), Is.InstanceOf<DerivedTestTool>());
            Assert.That(Read(OtherToolJson, CreateModelReaderWriterOptions(options)).GetType(), Is.EqualTo(typeof(TestTool)));
        }
    }
}
