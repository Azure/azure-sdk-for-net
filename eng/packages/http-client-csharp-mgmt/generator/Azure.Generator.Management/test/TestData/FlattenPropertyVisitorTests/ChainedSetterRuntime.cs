// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Samples.Models;

namespace Samples
{
    public static class ChainedSetterRuntime
    {
        public static void Run()
        {
            var options = new ModelReaderWriterOptions("J");
            var constructed = new LevelOneModel("constructor-value");
            Check(constructed, "constructor-value", options);
            foreach (var wire in new[] { "{}", "{\"levelTwo\":null}", "{\"levelTwo\":{}}", "{\"levelTwo\":{\"levelThree\":null}}", "{\"levelTwo\":{\"levelThree\":{\"value\":\"original\"}}}" })
            {
                var model = ModelReaderWriter.Read<LevelOneModel>(BinaryData.FromString(wire), options)!;
                model.LevelThreeValue = "assigned";
                Check(model, "assigned", options);
                model.LevelThreeValue = "reassigned";
                Check(model, "reassigned", options);
            }
        }

        private static void Check(LevelOneModel model, string expected, ModelReaderWriterOptions options)
        {
            if (model.LevelThreeValue != expected || model.LevelTwo.LevelThreeValue != expected || model.LevelTwo.LevelThree.Value != expected)
                throw new InvalidOperationException("Chained setter must recover intermediate storage and delegate the caller value to the leaf.");
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(model, options));
            if (json.RootElement.GetProperty("levelTwo").GetProperty("levelThree").GetProperty("value").GetString() != expected)
                throw new InvalidOperationException("Chained setter must preserve the exact nested wire shape.");
            var roundTrip = ModelReaderWriter.Read<LevelOneModel>(ModelReaderWriter.Write(model, options), options)!;
            if (roundTrip.LevelThreeValue != expected)
                throw new InvalidOperationException("Assigned chained value must round-trip.");
        }
    }
}