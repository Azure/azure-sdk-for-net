// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.ResourceManager.MongoCluster.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.MongoCluster.Tests
{
    public class ServiceManagedFailoverSerializationTests
    {
        [TestCase("Enabled")]
        [TestCase("Disabled")]
        [TestCase("FutureMode")]
        public void FailoverPropertiesRoundTripThroughContext(string mode)
        {
            BinaryData data = BinaryData.FromString($"{{\"mode\":\"{mode}\",\"futureProperty\":true}}");
            ServiceManagedFailoverProperties model = ModelReaderWriter.Read<ServiceManagedFailoverProperties>(
                data, ModelReaderWriterOptions.Json, AzureResourceManagerMongoClusterContext.Default);

            Assert.AreEqual(new MongoClusterServiceManagedFailoverMode(mode), model.Mode);

            BinaryData serialized = ((IPersistableModel<ServiceManagedFailoverProperties>)model).Write(ModelReaderWriterOptions.Json);
            using JsonDocument document = JsonDocument.Parse(serialized.ToString());
            Assert.AreEqual(mode, document.RootElement.GetProperty("mode").GetString());
            Assert.IsTrue(document.RootElement.GetProperty("futureProperty").GetBoolean());
        }
    }
}
