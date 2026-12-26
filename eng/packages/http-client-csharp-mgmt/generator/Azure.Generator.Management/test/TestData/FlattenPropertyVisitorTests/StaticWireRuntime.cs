// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Reflection;
using System.Text.Json;
using Assert = NUnit.Framework.Legacy.ClassicAssert;
using Samples.Models;

namespace Samples
{
    public static class StaticWireRuntime
    {
        public static void Run()
        {
            var model = new ParentModel("value", "helper");
            var projection = typeof(ParentModel).GetProperty("WrapperValue") ?? typeof(ParentModel).GetProperty("Value");
            var storage = model.Wrapper;
            projection.SetValue(model, "updated");
            Assert.AreSame(storage, model.Wrapper);
            Assert.AreEqual("helper", storage.Helper);
            var options = new ModelReaderWriterOptions("J");
            var data = ModelReaderWriter.Write(model, options);
            using (var json = JsonDocument.Parse(data))
            {
                Assert.AreEqual("updated", json.RootElement.GetProperty("wrapper").GetProperty("value").GetString());
                Assert.AreEqual("helper", json.RootElement.GetProperty("wrapper").GetProperty("helper").GetString());
            }
            var read = ModelReaderWriter.Read<ParentModel>(data, options);
            Assert.AreEqual("helper", read.Wrapper.Helper);
            projection.SetValue(read, "read-update");
            Assert.AreEqual("helper", read.Wrapper.Helper);
            var factory = typeof(ParentModel).Assembly.GetType("Samples.SamplesModelFactory").GetMethod("ParentModel");
            var created = (ParentModel)factory.Invoke(null, new object[] { "factory-value", "factory-helper" });
            using var factoryJson = JsonDocument.Parse(ModelReaderWriter.Write(created, options));
            Assert.AreEqual("factory-value", factoryJson.RootElement.GetProperty("wrapper").GetProperty("value").GetString());
            Assert.AreEqual("factory-helper", factoryJson.RootElement.GetProperty("wrapper").GetProperty("helper").GetString());
        }
    }
}