// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Samples.Models;

namespace Samples
{
    public static class DerivedConstructorRuntime
    {
        public static void Run()
        {
            var model = new DerivedModel("flattened-value", "independent-name");
            if (model.WrapperValue != "flattened-value" || model.Name != "independent-name" || model.Wrapper.Value != "flattened-value")
                throw new InvalidOperationException("Derived initializer must bind flattened and independent base parameters without swapping or defaulting caller values.");
        }
    }
}