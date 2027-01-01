// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#pragma warning disable SCME0001
using System.ClientModel.Primitives;
using System.Text.Json;
using Assert = NUnit.Framework.Legacy.ClassicAssert;
using Samples.Models;

namespace Samples
{
    public static class SafeDynamicRuntime
    {
        public static void Run()
        {
            var model = new ParentModel("original");
            Assert.IsNull(typeof(ParentModel).GetProperty("Wrapper"));
            var storage = model.Wrapper;
            model.WrapperValue = "updated";
            Assert.AreSame(storage, model.Wrapper);
            var options = new ModelReaderWriterOptions("J");
            using (var beforePatch = JsonDocument.Parse(ModelReaderWriter.Write(model, options)))
            {
                Assert.AreEqual("updated", beforePatch.RootElement.GetProperty("wrapper").GetProperty("value").GetString());
            }
            storage.Patch.Set("$.value"u8, "patched");
            storage.Patch.Set("$.custom"u8, 29);
            var data = ModelReaderWriter.Write(model, options);
            using var json = JsonDocument.Parse(data);
            Assert.AreEqual("patched", json.RootElement.GetProperty("wrapper").GetProperty("value").GetString());
            Assert.AreEqual(29, json.RootElement.GetProperty("wrapper").GetProperty("custom").GetInt32());
            Assert.IsFalse(json.RootElement.TryGetProperty("wrapperValue", out _));
            Assert.AreEqual("patched", ModelReaderWriter.Read<ParentModel>(data, options).WrapperValue);
            model.Wrapper = null;
            model.WrapperValue = "reconstructed";
            Assert.AreNotSame(storage, model.Wrapper);
            model.Wrapper.Patch.Set("$.custom"u8, 41);
            using var reconstructed = JsonDocument.Parse(ModelReaderWriter.Write(model, options));
            Assert.AreEqual("reconstructed", reconstructed.RootElement.GetProperty("wrapper").GetProperty("value").GetString());
            Assert.AreEqual(41, reconstructed.RootElement.GetProperty("wrapper").GetProperty("custom").GetInt32());
        }
    }
}