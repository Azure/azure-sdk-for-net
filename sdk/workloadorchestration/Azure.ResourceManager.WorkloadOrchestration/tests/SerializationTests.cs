// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using Azure.ResourceManager.WorkloadOrchestration.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.WorkloadOrchestration.Tests
{
    public class SerializationTests
    {
        [Test]
        public void EdgeSchemaVersionPropertiesDeserializesStringObjectAndNullValue()
        {
            var fromString = ModelReaderWriter.Read<EdgeSchemaVersionProperties>(
                BinaryData.FromString("""{"value":"schema-text","provisioningState":"Succeeded"}"""));
            Assert.That(fromString.Value, Is.EqualTo("schema-text"));

            var fromObject = ModelReaderWriter.Read<EdgeSchemaVersionProperties>(
                BinaryData.FromString("""{"value":{"rules":{"k":"v"}},"provisioningState":"Succeeded"}"""));
            Assert.That(fromObject.Value, Is.EqualTo("""{"rules":{"k":"v"}}"""));

            var fromNull = ModelReaderWriter.Read<EdgeSchemaVersionProperties>(
                BinaryData.FromString("""{"value":null}"""));
            Assert.That(fromNull.Value, Is.Null);
        }

        [Test]
        public void EdgeConfigTemplateVersionPropertiesDeserializesStringObjectAndNullConfigurations()
        {
            var fromString = ModelReaderWriter.Read<EdgeConfigTemplateVersionProperties>(
                BinaryData.FromString("""{"configurations":"yaml: 1","provisioningState":"Succeeded"}"""));
            Assert.That(fromString.Configurations, Is.EqualTo("yaml: 1"));

            var fromObject = ModelReaderWriter.Read<EdgeConfigTemplateVersionProperties>(
                BinaryData.FromString("""{"configurations":{"setting":42},"provisioningState":"Succeeded"}"""));
            Assert.That(fromObject.Configurations, Is.EqualTo("""{"setting":42}"""));

            var fromNull = ModelReaderWriter.Read<EdgeConfigTemplateVersionProperties>(
                BinaryData.FromString("""{"configurations":null}"""));
            Assert.That(fromNull.Configurations, Is.Null);
        }

        [Test]
        public void EdgeSolutionTemplateVersionPropertiesDeserializesStringObjectAndNullConfigurations()
        {
            var fromString = ModelReaderWriter.Read<EdgeSolutionTemplateVersionProperties>(
                BinaryData.FromString("""{"configurations":"expr","specification":{}}"""));
            Assert.That(fromString.Configurations, Is.EqualTo("expr"));

            var fromObject = ModelReaderWriter.Read<EdgeSolutionTemplateVersionProperties>(
                BinaryData.FromString("""{"configurations":{"nested":{"enabled":true}},"specification":{}}"""));
            Assert.That(fromObject.Configurations, Is.EqualTo("""{"nested":{"enabled":true}}"""));

            var fromNull = ModelReaderWriter.Read<EdgeSolutionTemplateVersionProperties>(
                BinaryData.FromString("""{"configurations":null,"specification":{}}"""));
            Assert.That(fromNull.Configurations, Is.Null);
        }

        [Test]
        public void EdgeSolutionVersionPropertiesDeserializesStringObjectAndNullConfigurations()
        {
            var fromString = ModelReaderWriter.Read<EdgeSolutionVersionProperties>(
                BinaryData.FromString("""{"configuration":"cfg-str","targetLevelConfiguration":"line-str","specification":{}}"""));
            Assert.That(fromString.Configuration, Is.EqualTo("cfg-str"));
            Assert.That(fromString.TargetLevelConfiguration, Is.EqualTo("line-str"));

            var fromObject = ModelReaderWriter.Read<EdgeSolutionVersionProperties>(
                BinaryData.FromString("""{"configuration":{"a":1},"targetLevelConfiguration":{"b":"two"},"specification":{}}"""));
            Assert.That(fromObject.Configuration, Is.EqualTo("""{"a":1}"""));
            Assert.That(fromObject.TargetLevelConfiguration, Is.EqualTo("""{"b":"two"}"""));

            var fromNull = ModelReaderWriter.Read<EdgeSolutionVersionProperties>(
                BinaryData.FromString("""{"configuration":null,"targetLevelConfiguration":null,"specification":{}}"""));
            Assert.That(fromNull.Configuration, Is.Null);
            Assert.That(fromNull.TargetLevelConfiguration, Is.Null);
        }
    }
}
