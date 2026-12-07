// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Samples.Models;

namespace Samples
{
    public static class NullableDefaultRuntime
    {
        public static void Run()
        {
            var options = new ModelReaderWriterOptions("J");
            foreach (var wire in new[] { "{}", "{\"properties\":null}" })
            {
                var model = ModelReaderWriter.Read<TestModel>(BinaryData.FromString(wire), options)!;
                if (model.Count != null || model.Properties != null)
                    throw new InvalidOperationException("Missing optional parent must return nullable default without materializing storage.");
            }
            var populated = ModelReaderWriter.Read<TestModel>(BinaryData.FromString("{\"properties\":{\"count\":37}}"), options)!;
            if (populated.Count != 37)
                throw new InvalidOperationException("Getter must retain a present nonzero leaf value.");
            populated.Count = 41;
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(populated, options));
            if (json.RootElement.GetProperty("properties").GetProperty("count").GetInt32() != 41)
                throw new InvalidOperationException("Setter must update the original wire leaf.");
        }
    }
}