// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;
using NUnit.Framework.Legacy;
using Assert = NUnit.Framework.Legacy.ClassicAssert;
using Samples.Models;

namespace Samples
{
    public static class HistoricalCollectionRuntime
    {
        public static void Run()
        {
            var model = new TestUpdateRunData();
            Assert.IsNull(model.StrategyStages);
            var values = new List<string> { "first", "second" };
            model.StrategyStages = values;
            Assert.AreSame(values, model.StrategyStages);
            var storage = model.Properties;
            var options = new ModelReaderWriterOptions("J");
            var data = ModelReaderWriter.Write(model, options);
            using var json = JsonDocument.Parse(data);
            Assert.AreEqual("second", json.RootElement.GetProperty("properties").GetProperty("strategy").GetProperty("stages")[1].GetString());
            var read = ModelReaderWriter.Read<TestUpdateRunData>(data, options);
            CollectionAssert.AreEqual(values, read.StrategyStages);
            model.StrategyStages = new List<string> { "replacement" };
            Assert.AreSame(storage, model.Properties);
            Assert.AreEqual("replacement", model.StrategyStages[0]);
            model.StrategyStages = null;
            Assert.IsNull(model.StrategyStages);
        }
    }
}