// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Linq;
using System.Text.Json;
using Azure.Core;
using Azure.Generator.MgmtTypeSpec.Tests;
using Azure.Generator.MgmtTypeSpec.Tests.Models;
using Azure.ResourceManager.Models;
using NUnit.Framework;

namespace Azure.Generator.Mgmt.Tests
{
    /// <summary>
    /// Runtime + serialization regression tests for null assignment through multi-level forwarding chains
    /// (see #63548 / #63609), using fixtures that already exist in Mgmt-TypeSpec. Wrapper presence is observed
    /// through the public serialization surface rather than by reflecting over internal properties.
    /// <para>
    /// Deep chain (safe flatten over safe flatten): <c>FooData.ComputeFleetVmCapacityReservationGroupId</c> forwards
    /// <c>Properties</c> -> <c>ComputeFleetVmProfile</c> -> <c>CapacityReservation</c> to the direct null-clearing
    /// setter of <c>CapacityReservationProfile.CapacityReservationGroupId</c> (required <c>TestSubResource.id</c>).
    /// <c>FooProperties</c> is the wrapper that holds the cleared chain; its required members
    /// (<c>Something</c>, <c>Prop1</c>) are the required siblings that must survive a null assignment.
    /// </para>
    /// <para>
    /// Explicit control (nested <c>@flattenProperty</c>): <c>IssueTestResourcePatch.InnerValue</c> forwards
    /// <c>Properties</c> -> <c>NestedConfig</c>, whose required reference leaf must keep lazy-create-and-assign semantics.
    /// </para>
    /// </summary>
    internal class DeepFlattenNullAssignmentTests
    {
        private const string GroupId = "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Compute/capacityReservationGroups/crg";
        private const string FooPrefix = "{\"location\":\"westus\",\"properties\":{\"something\":{\"type\":\"None\"},\"prop1\":[\"a\",\"b\"],\"boolValue\":true";

        private static readonly ModelReaderWriterOptions J = new ModelReaderWriterOptions("J");

        private static T Read<T>(string json) where T : class, IPersistableModel<T>
            => ModelReaderWriter.Read<T>(BinaryData.FromString(json), J, AzureGeneratorMgmtTypeSpecTestsContext.Default)!;

        private static JsonElement Serialize<T>(T model) where T : class, IPersistableModel<T>
            => JsonDocument.Parse(ModelReaderWriter.Write(model, J, AzureGeneratorMgmtTypeSpecTestsContext.Default)).RootElement.Clone();

        /// <summary>A Foo whose wrapper (<c>FooProperties</c>) has its required members set, plus optional JSON members.</summary>
        private static FooData Foo(string extraProperties = "") => Read<FooData>(FooPrefix + extraProperties + "}}");

        private static void AssertRequiredSiblingsPreserved(FooData model, ManagedServiceIdentity? something)
        {
            Assert.That(model.Something, Is.SameAs(something));
            Assert.That(model.Something!.ManagedServiceIdentityType, Is.EqualTo(ManagedServiceIdentityType.None));
            Assert.That(model.Prop1.ToArray(), Is.EqualTo(new[] { "a", "b" }));
            Assert.That(model.BoolValue, Is.True);

            var json = Serialize(model).GetProperty("properties");
            Assert.That(json.GetProperty("something").GetProperty("type").GetString(), Is.EqualTo("None"));
            Assert.That(json.GetProperty("prop1").EnumerateArray().Select(e => e.GetString()).ToArray(), Is.EqualTo(new[] { "a", "b" }));
            Assert.That(json.GetProperty("boolValue").GetBoolean(), Is.True);
        }

        // ---- Deep safe-flatten chain: FooData -> Properties -> ComputeFleetVmProfile -> CapacityReservation -> group id ----

        [Test]
        public void DeepNullAssignmentWithAbsentOuterWrapperCreatesNothing()
        {
            var model = Read<FooData>("{}");
            Assert.That(model.Something, Is.Null, "no FooProperties wrapper exists yet");

            Assert.DoesNotThrow(() => model.ComputeFleetVmCapacityReservationGroupId = null);

            // Materializing FooProperties here would leave its required members unset and make serialization throw.
            Assert.That(model.Something, Is.Null);
            Assert.That(model.ComputeFleetVmCapacityReservationGroupId, Is.Null);
            JsonElement root = default;
            Assert.DoesNotThrow(() => root = Serialize(model));
            Assert.That(root.GetProperty("properties").ValueKind, Is.EqualTo(JsonValueKind.Null));
        }

        [Test]
        public void DeepNullAssignmentWithAbsentMiddleWrappersDoesNotCreateThem()
        {
            // FooProperties exists; ComputeFleetVmProfile is absent.
            var model = Foo();
            var something = model.Something;

            model.ComputeFleetVmCapacityReservationGroupId = null;

            Assert.That(model.ComputeFleetVmCapacityReservationGroupId, Is.Null);
            AssertRequiredSiblingsPreserved(model, something);
            Assert.That(Serialize(model).GetProperty("properties").TryGetProperty("computeFleetVmProfile", out _), Is.False);

            // FooProperties and ComputeFleetVmProfile exist; CapacityReservation (the deepest forwarding level) is absent.
            model = Foo(",\"computeFleetVmProfile\":{}");
            something = model.Something;
            Assert.That(Serialize(model).GetProperty("properties").TryGetProperty("computeFleetVmProfile", out _), Is.True);

            model.ComputeFleetVmCapacityReservationGroupId = null;

            AssertRequiredSiblingsPreserved(model, something);
            var profile = Serialize(model).GetProperty("properties").GetProperty("computeFleetVmProfile");
            Assert.That(profile.TryGetProperty("capacityReservation", out _), Is.False);

            // Every forwarding wrapper exists; only the leaf (capacityReservationGroup) is absent. Clearing keeps them all.
            model = Foo(",\"computeFleetVmProfile\":{\"capacityReservation\":{}}");
            something = model.Something;

            Assert.DoesNotThrow(() => model.ComputeFleetVmCapacityReservationGroupId = null);

            AssertRequiredSiblingsPreserved(model, something);
            var capacityReservation = Serialize(model).GetProperty("properties")
                .GetProperty("computeFleetVmProfile").GetProperty("capacityReservation");
            Assert.That(capacityReservation.TryGetProperty("capacityReservationGroup", out _), Is.False);
        }

        [Test]
        public void DeepNullAssignmentWithExistingWrappersClearsOnlyDeepLeaf()
        {
            var model = Foo(",\"computeFleetVmProfile\":{\"capacityReservation\":{\"capacityReservationGroup\":{\"id\":\"" + GroupId + "\"}}}");
            var something = model.Something;
            Assert.That(model.ComputeFleetVmCapacityReservationGroupId?.ToString(), Is.EqualTo(GroupId));

            model.ComputeFleetVmCapacityReservationGroupId = null;

            Assert.That(model.ComputeFleetVmCapacityReservationGroupId, Is.Null);
            AssertRequiredSiblingsPreserved(model, something);
            // The existing wrappers stay in place; only the group leaf is cleared.
            var capacityReservation = Serialize(model).GetProperty("properties")
                .GetProperty("computeFleetVmProfile").GetProperty("capacityReservation");
            Assert.That(capacityReservation.TryGetProperty("capacityReservationGroup", out _), Is.False);
        }

        [Test]
        public void DeepNonNullAssignmentWithAbsentWrappersCreatesChain()
        {
            var model = Foo();
            var something = model.Something;
            Assert.That(Serialize(model).GetProperty("properties").TryGetProperty("computeFleetVmProfile", out _), Is.False);

            model.ComputeFleetVmCapacityReservationGroupId = new ResourceIdentifier(GroupId);

            Assert.That(model.ComputeFleetVmCapacityReservationGroupId?.ToString(), Is.EqualTo(GroupId));
            var id = Serialize(model).GetProperty("properties").GetProperty("computeFleetVmProfile")
                .GetProperty("capacityReservation").GetProperty("capacityReservationGroup").GetProperty("id").GetString();
            Assert.That(id, Is.EqualTo(GroupId));
            AssertRequiredSiblingsPreserved(model, something);
        }

        // ---- Explicit-flatten control: IssueTestResourcePatch -> Properties -> NestedConfig -> InnerValue (explicit, required leaf) ----

        [Test]
        public void ExplicitFlattenNullAssignmentWithAbsentWrapperKeepsLazyCreateSemantics()
        {
            var model = new IssueTestResourcePatch();
            Assert.That(Serialize(model).TryGetProperty("properties", out _), Is.False);

            model.InnerValue = null;

            // Explicit flatten setters are lazy-create-and-assign: both wrappers are created even for null.
            var nested = Serialize(model).GetProperty("properties").GetProperty("nestedConfig");
            Assert.That(nested.GetProperty("innerValue").ValueKind, Is.EqualTo(JsonValueKind.Null));
            Assert.That(model.InnerValue, Is.Null);
        }

        [Test]
        public void ExplicitFlattenNonNullAssignmentWithAbsentWrapperCreatesChainAndSerializes()
        {
            var model = new IssueTestResourcePatch();

            model.InnerValue = "value";

            Assert.That(model.InnerValue, Is.EqualTo("value"));
            var nested = Serialize(model).GetProperty("properties").GetProperty("nestedConfig");
            Assert.That(nested.GetProperty("innerValue").GetString(), Is.EqualTo("value"));
        }

        [Test]
        public void ExplicitFlattenNullAssignmentWithExistingWrappersPreservesWrappersAndSiblings()
        {
            var model = new IssueTestResourcePatch { DisplayName = "name", InnerFlag = true, InnerValue = "value" };

            model.InnerValue = null;

            Assert.That(model.InnerValue, Is.Null);
            Assert.That(model.DisplayName, Is.EqualTo("name"));
            Assert.That(model.InnerFlag, Is.True);

            // The wrappers are kept (not cleared) and the siblings still serialize.
            var properties = Serialize(model).GetProperty("properties");
            Assert.That(properties.GetProperty("displayName").GetString(), Is.EqualTo("name"));
            var nested = properties.GetProperty("nestedConfig");
            Assert.That(nested.GetProperty("innerValue").ValueKind, Is.EqualTo(JsonValueKind.Null));
            Assert.That(nested.GetProperty("innerFlag").GetBoolean(), Is.True);
        }
    }
}
