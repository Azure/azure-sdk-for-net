// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.ResourceManager.OracleDatabase.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.OracleDatabase.Tests
{
    public class OracleDBSystemFactoryCompatibilityTests
    {
        [Test]
        public void SourcePropertyReflectsFactoryAndWritesMutations()
        {
            var patch = ArmOracleDatabaseModelFactory.OracleDBSystemPatch(dbSystemUpdateSource: DBSystemSourceType.None);
            Assert.That(patch.DbSystemUpdateSource, Is.EqualTo(DBSystemSourceType.None));

            var updated = new DBSystemSourceType("Updated");
            patch.DbSystemUpdateSource = updated;
            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(patch, new ModelReaderWriterOptions("W"), AzureResourceManagerOracleDatabaseContext.Default));
            Assert.That(document.RootElement.GetProperty("properties").GetProperty("source").GetString(), Is.EqualTo(updated.ToString()));

            patch.DbSystemUpdateSource = null;
            using JsonDocument cleared = JsonDocument.Parse(ModelReaderWriter.Write(patch, new ModelReaderWriterOptions("W"), AzureResourceManagerOracleDatabaseContext.Default));
            Assert.That(cleared.RootElement.GetProperty("properties").TryGetProperty("source", out _), Is.False);

            var empty = new OracleDBSystemPatch { DbSystemUpdateSource = null };
            using JsonDocument emptyDocument = JsonDocument.Parse(ModelReaderWriter.Write(empty, new ModelReaderWriterOptions("W"), AzureResourceManagerOracleDatabaseContext.Default));
            Assert.That(emptyDocument.RootElement.TryGetProperty("properties", out _), Is.False);
        }

        [Test]
        public void SourcePropertyReflectsDeserializedPayload()
        {
            var patch = ModelReaderWriter.Read<OracleDBSystemPatch>(BinaryData.FromString("{\"properties\":{\"source\":\"None\"}}"), new ModelReaderWriterOptions("W"), AzureResourceManagerOracleDatabaseContext.Default);
            Assert.That(patch.DbSystemUpdateSource, Is.EqualTo(DBSystemSourceType.None));
        }

        [Test]
        public void ClearingSourcePreservesUnknownNestedProperties()
        {
            var options = new ModelReaderWriterOptions("J");
            var patch = ModelReaderWriter.Read<OracleDBSystemPatch>(BinaryData.FromString("{\"properties\":{\"source\":\"None\",\"futureProperty\":42}}"), options, AzureResourceManagerOracleDatabaseContext.Default);
            patch.DbSystemUpdateSource = null;
            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(patch, options, AzureResourceManagerOracleDatabaseContext.Default));
            var properties = document.RootElement.GetProperty("properties");
            Assert.That(properties.TryGetProperty("source", out _), Is.False);
            Assert.That(properties.GetProperty("futureProperty").GetInt32(), Is.EqualTo(42));
        }

        [Test]
        public void FactoryPreservesOptionalArgumentsAndSource()
        {
            var patch = ArmOracleDatabaseModelFactory.OracleDBSystemPatch(dbSystemUpdateSource: DBSystemSourceType.None);
            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(patch, new ModelReaderWriterOptions("W"), AzureResourceManagerOracleDatabaseContext.Default));
            Assert.That(document.RootElement.GetProperty("properties").GetProperty("source").GetString(), Is.EqualTo(DBSystemSourceType.None.ToString()));

            var empty = ArmOracleDatabaseModelFactory.OracleDBSystemPatch();
            using JsonDocument emptyDocument = JsonDocument.Parse(ModelReaderWriter.Write(empty, new ModelReaderWriterOptions("W"), AzureResourceManagerOracleDatabaseContext.Default));
            Assert.That(emptyDocument.RootElement.TryGetProperty("properties", out _), Is.False);
        }
    }
}
