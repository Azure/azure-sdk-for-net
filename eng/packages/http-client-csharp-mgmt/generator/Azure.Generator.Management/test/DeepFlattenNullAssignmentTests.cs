// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json.Nodes;
using Azure.Generator.MgmtTypeSpec.Tests;
using Azure.Generator.MgmtTypeSpec.Tests.Models;
using NUnit.Framework;

namespace Azure.Generator.Mgmt.Tests
{
    /// <summary>
    /// Runtime and serialization regression tests for null assignment through flattened forwarding chains
    /// (see #63548 / #63609), using the <c>deepMiddle</c>, <c>chain</c> and <c>nullableLeaf</c> members of
    /// <c>MultiFlattenProperties</c>. Wrapper presence is observed through the serialized payload.
    /// </summary>
    internal class DeepFlattenNullAssignmentTests
    {
        private const string OnlyChannel = "{\"channel\":\"Rapid\"}";

        private static readonly ModelReaderWriterOptions J = new ModelReaderWriterOptions("J");

        private static MultiFlattenTestData Read(string properties)
            => ModelReaderWriter.Read<MultiFlattenTestData>(
                BinaryData.FromString("{\"properties\":" + properties + "}"), J, AzureGeneratorMgmtTypeSpecTestsContext.Default)!;

        private static JsonObject Serialize(MultiFlattenTestData model)
            => JsonNode.Parse(ModelReaderWriter.Write(model, J, AzureGeneratorMgmtTypeSpecTestsContext.Default).ToString())!.AsObject();

        private static void AssertProperties(MultiFlattenTestData model, string expected)
        {
            var actual = Serialize(model)["properties"];
            Assert.That(JsonNode.DeepEquals(actual, JsonNode.Parse(expected)), Is.True, $"Expected {expected} but was {actual?.ToJsonString()}");
        }

        // ---- Safe flatten over safe flatten: properties -> chain -> middle -> inner.selectionType ----

        [Test]
        public void ChainNullAssignmentWithAbsentOuterWrapperCreatesNothing()
        {
            var model = new MultiFlattenTestData();

            Assert.DoesNotThrow(() => model.ChainMiddleInnerSelectionType = null);

            Assert.That(model.ChainMiddleInnerSelectionType, Is.Null);
            Assert.That(Serialize(model).ContainsKey("properties"), Is.False);
        }

        [TestCase(OnlyChannel)]
        [TestCase("{\"channel\":\"Rapid\",\"chain\":{}}")]
        [TestCase("{\"channel\":\"Rapid\",\"chain\":{\"middle\":{}}}")]
        public void ChainNullAssignmentWithAbsentIntermediateWrapperDoesNotCreateIt(string properties)
        {
            var model = Read(properties);

            Assert.DoesNotThrow(() => model.ChainMiddleInnerSelectionType = null);

            Assert.That(model.ChainMiddleInnerSelectionType, Is.Null);
            AssertProperties(model, properties);
        }

        [Test]
        public void ChainNullAssignmentClearsOnlyInnerWrapper()
        {
            var model = Read("{\"channel\":\"Stable\",\"chain\":{\"middle\":{\"inner\":{\"selectionType\":\"s\"}}},\"deepMiddle\":{\"mode\":\"m\"}}");
            Assert.That(model.ChainMiddleInnerSelectionType, Is.EqualTo("s"));

            model.ChainMiddleInnerSelectionType = null;

            Assert.That(model.ChainMiddleInnerSelectionType, Is.Null);
            Assert.That(model.Channel, Is.EqualTo(FlattenChannel.Stable));
            AssertProperties(model, "{\"channel\":\"Stable\",\"chain\":{\"middle\":{}},\"deepMiddle\":{\"mode\":\"m\"}}");
        }

        [Test]
        public void ChainNonNullAssignmentCreatesWrappers()
        {
            var model = Read(OnlyChannel);

            model.ChainMiddleInnerSelectionType = "s";

            Assert.That(model.ChainMiddleInnerSelectionType, Is.EqualTo("s"));
            AssertProperties(model, "{\"channel\":\"Rapid\",\"chain\":{\"middle\":{\"inner\":{\"selectionType\":\"s\"}}}}");
        }

        // ---- Safe leaf behind an explicit flatten wrapper that has siblings: properties -> deepMiddle -> deepInner.selectionType ----

        [Test]
        public void SafeLeafNullAssignmentWithAbsentOuterWrapperCreatesNothing()
        {
            var model = new MultiFlattenTestData();

            Assert.DoesNotThrow(() => model.DeepInnerSelectionType = null);

            Assert.That(Serialize(model).ContainsKey("properties"), Is.False);
        }

        [Test]
        public void SafeLeafNullAssignmentWithAbsentIntermediateWrapperDoesNotCreateIt()
        {
            var model = Read(OnlyChannel);

            model.DeepInnerSelectionType = null;

            AssertProperties(model, OnlyChannel);
        }

        [Test]
        public void SafeLeafNullAssignmentPreservesSiblingsAtEveryLevel()
        {
            var model = Read("{\"channel\":\"Stable\",\"disabled\":true,\"deepMiddle\":{\"mode\":\"m\",\"deepNote\":\"n\",\"deepInner\":{\"selectionType\":\"s\"}}}");
            Assert.That(model.DeepInnerSelectionType, Is.EqualTo("s"));

            model.DeepInnerSelectionType = null;

            Assert.That(model.DeepInnerSelectionType, Is.Null);
            Assert.That(model.Channel, Is.EqualTo(FlattenChannel.Stable));
            Assert.That(model.Disabled, Is.True);
            Assert.That(model.Mode, Is.EqualTo("m"));
            Assert.That(model.DeepNote, Is.EqualTo("n"));
            AssertProperties(model, "{\"channel\":\"Stable\",\"disabled\":true,\"deepMiddle\":{\"mode\":\"m\",\"deepNote\":\"n\"}}");
        }

        [Test]
        public void SafeLeafNonNullAssignmentCreatesWrappersAndSerializes()
        {
            var model = new MultiFlattenTestData();

            model.DeepInnerSelectionType = "s";
            // The required siblings of the freshly created wrappers must be supplied before serialization.
            model.Channel = FlattenChannel.Rapid;
            model.Mode = "m";

            Assert.That(model.DeepInnerSelectionType, Is.EqualTo("s"));
            AssertProperties(model, "{\"channel\":\"Rapid\",\"deepMiddle\":{\"mode\":\"m\",\"deepInner\":{\"selectionType\":\"s\"}}}");
        }

        // ---- Controls: behavior that must not change ----

        [Test]
        public void ExplicitFlattenNullAssignmentKeepsLazyCreate()
        {
            // Explicit flatten setters are lazy-create-and-assign: the wrappers are created even for null.
            var model = new MultiFlattenTestData();

            model.DeepNote = null;
            // The outer wrapper cannot serialize without its required member; this does not create deepMiddle.
            model.Channel = FlattenChannel.Rapid;

            Assert.That(Serialize(model)["properties"]!.AsObject().ContainsKey("deepMiddle"), Is.True);

            model = Read(OnlyChannel);

            model.DeepNote = null;

            Assert.That(Serialize(model)["properties"]!.AsObject().ContainsKey("deepMiddle"), Is.True);

            // A required reference leaf (the wrapper has no public parameterless constructor) must not be
            // mistaken for a clearing setter by the forwarding setter above it.
            model = new MultiFlattenTestData();
            model.Mode = null;
            model.Channel = FlattenChannel.Rapid;

            Assert.That(Serialize(model)["properties"]!.AsObject().ContainsKey("deepMiddle"), Is.True);
        }

        [Test]
        public void RequiredNullableLeafNullAssignmentStillCreatesWrapper()
        {
            var model = Read(OnlyChannel);

            model.NullableLeafValue = null;

            // null is a legitimate value of a required nullable leaf, so the wrapper is sent with it.
            Assert.That(model.NullableLeafValue, Is.Null);
            AssertProperties(model, "{\"channel\":\"Rapid\",\"nullableLeaf\":{\"value\":null}}");

            model.NullableLeafValue = "v";
            AssertProperties(model, "{\"channel\":\"Rapid\",\"nullableLeaf\":{\"value\":\"v\"}}");
        }
    }
}
