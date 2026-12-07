// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.Generator.MgmtTypeSpec.Tests;
using NUnit.Framework;

namespace Azure.Generator.Mgmt.Tests
{
    /// <summary>
    /// Runtime and serialization regression tests for null assignment through flattened forwarding chains
    /// (see #63548 / #63609), using the dedicated fixtures in <c>deep-flatten-null-assignment.tsp</c>.
    /// Wrapper presence is observed through the serialized payload.
    /// </summary>
    internal class DeepFlattenNullAssignmentTests
    {
        private static readonly ModelReaderWriterOptions J = new ModelReaderWriterOptions("J");

        private static DeepFlattenNullTestData Read(string properties)
            => ModelReaderWriter.Read<DeepFlattenNullTestData>(
                BinaryData.FromString("{\"properties\":" + properties + "}"), J, AzureGeneratorMgmtTypeSpecTestsContext.Default)!;

        private static JsonElement Serialize(DeepFlattenNullTestData model)
        {
            using var document = JsonDocument.Parse(ModelReaderWriter.Write(model, J, AzureGeneratorMgmtTypeSpecTestsContext.Default));
            return document.RootElement.Clone();
        }

        private static string Json(DeepFlattenNullTestData model) => Serialize(model).GetProperty("properties").GetRawText();

        // ---- Safe flatten over safe flatten: properties -> chain -> middle -> inner.selectionType ----

        [Test]
        public void ChainNullAssignmentWithAbsentOuterWrapperCreatesNothing()
        {
            var model = new DeepFlattenNullTestData();

            Assert.DoesNotThrow(() => model.ChainMiddleInnerSelectionType = null);

            Assert.That(model.ChainMiddleInnerSelectionType, Is.Null);
            Assert.That(Serialize(model).TryGetProperty("properties", out _), Is.False);
        }

        [TestCase("{\"label\":\"l\"}")]
        [TestCase("{\"label\":\"l\",\"chain\":{}}")]
        [TestCase("{\"label\":\"l\",\"chain\":{\"middle\":{}}}")]
        public void ChainNullAssignmentWithAbsentIntermediateWrapperDoesNotCreateIt(string properties)
        {
            var model = Read(properties);

            Assert.DoesNotThrow(() => model.ChainMiddleInnerSelectionType = null);

            Assert.That(model.ChainMiddleInnerSelectionType, Is.Null);
            Assert.That(Json(model), Is.EqualTo(properties));
        }

        [Test]
        public void ChainNullAssignmentClearsOnlyInnerWrapper()
        {
            var model = Read("{\"label\":\"l\",\"chain\":{\"middle\":{\"inner\":{\"selectionType\":\"s\"}}},\"middle\":{\"mode\":\"m\"}}");
            Assert.That(model.ChainMiddleInnerSelectionType, Is.EqualTo("s"));

            model.ChainMiddleInnerSelectionType = null;

            Assert.That(model.ChainMiddleInnerSelectionType, Is.Null);
            Assert.That(model.Label, Is.EqualTo("l"));
            Assert.That(Json(model), Is.EqualTo("{\"label\":\"l\",\"chain\":{\"middle\":{}},\"middle\":{\"mode\":\"m\"}}"));
        }

        [Test]
        public void ChainNonNullAssignmentCreatesWrappers()
        {
            var model = Read("{\"label\":\"l\"}");

            model.ChainMiddleInnerSelectionType = "s";

            Assert.That(model.ChainMiddleInnerSelectionType, Is.EqualTo("s"));
            Assert.That(Json(model), Is.EqualTo("{\"label\":\"l\",\"chain\":{\"middle\":{\"inner\":{\"selectionType\":\"s\"}}}}"));
        }

        // ---- Safe leaf behind an explicit flatten wrapper that has siblings: properties -> middle -> inner.selectionType ----

        [Test]
        public void SafeLeafNullAssignmentWithAbsentOuterWrapperCreatesNothing()
        {
            var model = new DeepFlattenNullTestData();

            Assert.DoesNotThrow(() => model.InnerSelectionType = null);

            Assert.That(Serialize(model).TryGetProperty("properties", out _), Is.False);
        }

        [Test]
        public void SafeLeafNullAssignmentWithAbsentIntermediateWrapperDoesNotCreateIt()
        {
            var model = Read("{\"label\":\"l\"}");

            model.InnerSelectionType = null;

            Assert.That(Json(model), Is.EqualTo("{\"label\":\"l\"}"));
        }

        [Test]
        public void SafeLeafNullAssignmentPreservesSiblingsAtEveryLevel()
        {
            var model = Read("{\"label\":\"l\",\"middle\":{\"mode\":\"m\",\"note\":\"n\",\"inner\":{\"selectionType\":\"s\"}}}");
            Assert.That(model.InnerSelectionType, Is.EqualTo("s"));

            model.InnerSelectionType = null;

            Assert.That(model.InnerSelectionType, Is.Null);
            Assert.That(model.Label, Is.EqualTo("l"));
            Assert.That(model.Mode, Is.EqualTo("m"));
            Assert.That(model.Note, Is.EqualTo("n"));
            Assert.That(Json(model), Is.EqualTo("{\"label\":\"l\",\"middle\":{\"mode\":\"m\",\"note\":\"n\"}}"));
        }

        [Test]
        public void SafeLeafNonNullAssignmentCreatesWrappersAndSerializes()
        {
            var model = new DeepFlattenNullTestData();

            model.InnerSelectionType = "s";
            // The required siblings of the freshly created wrappers must be supplied before serialization.
            model.Label = "l";
            model.Mode = "m";

            Assert.That(model.InnerSelectionType, Is.EqualTo("s"));
            Assert.That(Json(model), Is.EqualTo("{\"label\":\"l\",\"middle\":{\"mode\":\"m\",\"inner\":{\"selectionType\":\"s\"}}}"));
        }

        // ---- Controls: behavior that must not change ----

        [Test]
        public void ExplicitFlattenNullAssignmentKeepsLazyCreate()
        {
            // Explicit flatten setters are lazy-create-and-assign: the wrappers are created even for null.
            var model = new DeepFlattenNullTestData();

            model.Note = null;

            Assert.That(Serialize(model).GetProperty("properties").TryGetProperty("middle", out _), Is.True);

            model = Read("{\"label\":\"l\"}");

            model.Note = null;

            Assert.That(Serialize(model).GetProperty("properties").TryGetProperty("middle", out _), Is.True);
        }

        [Test]
        public void RequiredNullableLeafNullAssignmentStillCreatesWrapper()
        {
            var model = Read("{\"label\":\"l\"}");

            model.NullableLeafValue = null;

            // null is a legitimate value of a required nullable leaf, so the wrapper is sent with it.
            Assert.That(model.NullableLeafValue, Is.Null);
            Assert.That(Json(model), Is.EqualTo("{\"label\":\"l\",\"nullableLeaf\":{\"value\":null}}"));

            model.NullableLeafValue = "v";
            Assert.That(Json(model), Is.EqualTo("{\"label\":\"l\",\"nullableLeaf\":{\"value\":\"v\"}}"));
        }
    }
}
