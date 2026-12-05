// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Collections.Generic;
using NUnit.Framework;

namespace System.ClientModel.Tests.ModelReaderWriterTests.Proxies.Support
{
    /// <summary>
    /// Tracks the options each pass-through test passed in so the test models can assert, from inside the
    /// serialization callbacks, that they received the caller's options instance.
    /// </summary>
    internal static class PassThroughOptionsTracker
    {
        [ThreadStatic]
        private static ModelReaderWriterOptions? s_defaultOptions;

        internal static Dictionary<object, ModelReaderWriterOptions> OptionsMap { get; } = [];

        internal static ModelReaderWriterOptions? DefaultOptions
        {
            get => s_defaultOptions;
            set => s_defaultOptions = value;
        }

        internal static void AssertOptions(object model, ModelReaderWriterOptions options)
        {
            OptionsMap.TryGetValue(model, out var passedInOptions);
            Assert.AreSame(passedInOptions ?? DefaultOptions, options);
        }
    }
}
