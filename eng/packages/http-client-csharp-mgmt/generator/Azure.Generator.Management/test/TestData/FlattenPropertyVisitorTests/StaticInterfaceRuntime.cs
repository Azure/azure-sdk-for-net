// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Samples.Models;

namespace Samples
{
    public static class StaticInterfaceRuntime
    {
        private static string Helper<T>() where T : IStaticHelper => T.Helper;

        public static void Run()
        {
            if (Helper<WrapperModel>() != "default")
                throw new InvalidOperationException("Static explicit interface implementation must remain eligible and callable.");
            var model = new ParentModel("constructor-value");
            if (model.WrapperValue != "constructor-value")
                throw new InvalidOperationException("Flattened constructor must preserve the caller value.");
            model.WrapperValue = "setter-value";
            var options = new ModelReaderWriterOptions("J");
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(model, options));
            if (json.RootElement.GetProperty("wrapper").GetProperty("value").GetString() != "setter-value")
                throw new InvalidOperationException("Static helper must not change instance wire storage.");
            if (ModelReaderWriter.Read<ParentModel>(ModelReaderWriter.Write(model, options), options)!.WrapperValue != "setter-value")
                throw new InvalidOperationException("Instance value must round-trip alongside the static interface helper.");
        }
    }
}