// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;
using Azure.ResourceManager.WorkloadOrchestration.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.WorkloadOrchestration.Tests
{
    public class SerializationTests
    {
        [Test]
        public void EdgeSchemaVersionPropertiesRoundTripsStringObjectAndNullValue()
        {
            var fromString = ModelReaderWriter.Read<EdgeSchemaVersionProperties>(
                BinaryData.FromString("""{"value":"schema-text","provisioningState":"Succeeded"}"""));
            Assert.That(fromString.ValueData.ToObjectFromJson<string>(), Is.EqualTo("schema-text"));

            var fromObject = ModelReaderWriter.Read<EdgeSchemaVersionProperties>(
                BinaryData.FromString("""{"value":{"rules":{"k":"v"}},"provisioningState":"Succeeded"}"""));
            Assert.That(fromObject.ValueData.ToString(), Is.EqualTo("""{"rules":{"k":"v"}}"""));

            var fromNull = ModelReaderWriter.Read<EdgeSchemaVersionProperties>(
                BinaryData.FromString("""{"value":null}"""));
            Assert.That(fromNull.ValueData.ToString(), Is.EqualTo("null"));

            var objectModel = EdgeSchemaVersionProperties.FromValueData(BinaryData.FromString("""{"rules":{"k":"v"}}"""));
            using JsonDocument objectDoc = JsonDocument.Parse(ModelReaderWriter.Write(objectModel));
            Assert.That(objectDoc.RootElement.GetProperty("value").ValueKind, Is.EqualTo(JsonValueKind.Object));
            Assert.That(objectDoc.RootElement.GetProperty("value").GetProperty("rules").GetProperty("k").GetString(), Is.EqualTo("v"));

            var stringModel = EdgeSchemaVersionProperties.FromValueData(BinaryData.FromObjectAsJson("schema-text"));
            using JsonDocument stringDoc = JsonDocument.Parse(ModelReaderWriter.Write(stringModel));
            Assert.That(stringDoc.RootElement.GetProperty("value").ValueKind, Is.EqualTo(JsonValueKind.String));
            Assert.That(stringDoc.RootElement.GetProperty("value").GetString(), Is.EqualTo("schema-text"));
            Assert.Throws<ArgumentNullException>(() => _ = EdgeSchemaVersionProperties.FromValueData(null));

#pragma warning disable CS0618
            Assert.That(fromString.Value, Is.EqualTo("schema-text"));
            Assert.That(fromObject.Value, Is.EqualTo("""{"rules":{"k":"v"}}"""));
            Assert.That(fromNull.Value, Is.Null);

            var legacyCtor = new EdgeSchemaVersionProperties("legacy-schema");
            Assert.That(legacyCtor.Value, Is.EqualTo("legacy-schema"));
            using JsonDocument legacyDoc = JsonDocument.Parse(ModelReaderWriter.Write(legacyCtor));
            Assert.That(legacyDoc.RootElement.GetProperty("value").ValueKind, Is.EqualTo(JsonValueKind.String));
            Assert.That(legacyDoc.RootElement.GetProperty("value").GetString(), Is.EqualTo("legacy-schema"));

            var namedLegacyCtor = new EdgeSchemaVersionProperties(value: "named-schema");
            Assert.That(namedLegacyCtor.Value, Is.EqualTo("named-schema"));

            legacyCtor.Value = null;
            Assert.That(legacyCtor.ValueData, Is.Null);
            Assert.That(legacyCtor.Value, Is.Null);
            Assert.Throws<ArgumentNullException>(() => _ = new EdgeSchemaVersionProperties(null));
            Assert.Throws<ArgumentNullException>(() => _ = new EdgeSchemaVersionProperties(value: null));
#pragma warning restore CS0618
        }

        [Test]
        public void EdgeConfigTemplateVersionPropertiesRoundTripsStringObjectAndNullConfigurations()
        {
            var fromString = ModelReaderWriter.Read<EdgeConfigTemplateVersionProperties>(
                BinaryData.FromString("""{"configurations":"yaml: 1","provisioningState":"Succeeded"}"""));
            Assert.That(fromString.ConfigurationsData.ToObjectFromJson<string>(), Is.EqualTo("yaml: 1"));

            var fromObject = ModelReaderWriter.Read<EdgeConfigTemplateVersionProperties>(
                BinaryData.FromString("""{"configurations":{"setting":42},"provisioningState":"Succeeded"}"""));
            Assert.That(fromObject.ConfigurationsData.ToString(), Is.EqualTo("""{"setting":42}"""));

            var fromNull = ModelReaderWriter.Read<EdgeConfigTemplateVersionProperties>(
                BinaryData.FromString("""{"configurations":null}"""));
            Assert.That(fromNull.ConfigurationsData.ToString(), Is.EqualTo("null"));

            var objectModel = EdgeConfigTemplateVersionProperties.FromConfigurationsData(BinaryData.FromString("""{"setting":42}"""));
            using JsonDocument objectDoc = JsonDocument.Parse(ModelReaderWriter.Write(objectModel));
            Assert.That(objectDoc.RootElement.GetProperty("configurations").ValueKind, Is.EqualTo(JsonValueKind.Object));
            Assert.That(objectDoc.RootElement.GetProperty("configurations").GetProperty("setting").GetInt32(), Is.EqualTo(42));
            Assert.Throws<ArgumentNullException>(() => _ = EdgeConfigTemplateVersionProperties.FromConfigurationsData(null));

#pragma warning disable CS0618
            Assert.That(fromString.Configurations, Is.EqualTo("yaml: 1"));
            Assert.That(fromObject.Configurations, Is.EqualTo("""{"setting":42}"""));
            Assert.That(fromNull.Configurations, Is.Null);

            var legacyCtor = new EdgeConfigTemplateVersionProperties("yaml: 2");
            Assert.That(legacyCtor.Configurations, Is.EqualTo("yaml: 2"));
            using JsonDocument legacyDoc = JsonDocument.Parse(ModelReaderWriter.Write(legacyCtor));
            Assert.That(legacyDoc.RootElement.GetProperty("configurations").ValueKind, Is.EqualTo(JsonValueKind.String));
            Assert.That(legacyDoc.RootElement.GetProperty("configurations").GetString(), Is.EqualTo("yaml: 2"));

            var namedLegacyCtor = new EdgeConfigTemplateVersionProperties(configurations: "yaml: 3");
            Assert.That(namedLegacyCtor.Configurations, Is.EqualTo("yaml: 3"));

            legacyCtor.Configurations = null;
            Assert.That(legacyCtor.ConfigurationsData, Is.Null);
            Assert.That(legacyCtor.Configurations, Is.Null);
            Assert.Throws<ArgumentNullException>(() => _ = new EdgeConfigTemplateVersionProperties(null));
            Assert.Throws<ArgumentNullException>(() => _ = new EdgeConfigTemplateVersionProperties(configurations: null));
#pragma warning restore CS0618
        }

        [Test]
        public void EdgeSolutionTemplateVersionPropertiesRoundTripsStringObjectAndNullConfigurations()
        {
            var fromString = ModelReaderWriter.Read<EdgeSolutionTemplateVersionProperties>(
                BinaryData.FromString("""{"configurations":"expr","specification":{}}"""));
            Assert.That(fromString.ConfigurationsData.ToObjectFromJson<string>(), Is.EqualTo("expr"));

            var fromObject = ModelReaderWriter.Read<EdgeSolutionTemplateVersionProperties>(
                BinaryData.FromString("""{"configurations":{"nested":{"enabled":true}},"specification":{}}"""));
            Assert.That(fromObject.ConfigurationsData.ToString(), Is.EqualTo("""{"nested":{"enabled":true}}"""));

            var fromNull = ModelReaderWriter.Read<EdgeSolutionTemplateVersionProperties>(
                BinaryData.FromString("""{"configurations":null,"specification":{}}"""));
            Assert.That(fromNull.ConfigurationsData, Is.Null);

            var objectModel = new EdgeSolutionTemplateVersionProperties(new Dictionary<string, BinaryData>())
            {
                ConfigurationsData = BinaryData.FromString("""{"nested":{"enabled":true}}"""),
            };
            using JsonDocument objectDoc = JsonDocument.Parse(ModelReaderWriter.Write(objectModel));
            Assert.That(objectDoc.RootElement.GetProperty("configurations").ValueKind, Is.EqualTo(JsonValueKind.Object));
            Assert.That(objectDoc.RootElement.GetProperty("configurations").GetProperty("nested").GetProperty("enabled").GetBoolean(), Is.True);
            Assert.Throws<ArgumentNullException>(() => _ = new EdgeSolutionTemplateVersionProperties(null));

#pragma warning disable CS0618
            Assert.That(fromString.Configurations, Is.EqualTo("expr"));
            Assert.That(fromObject.Configurations, Is.EqualTo("""{"nested":{"enabled":true}}"""));
            Assert.That(fromNull.Configurations, Is.Null);

            var legacyCtor = new EdgeSolutionTemplateVersionProperties("legacy-expr", new Dictionary<string, BinaryData>());
            Assert.That(legacyCtor.Configurations, Is.EqualTo("legacy-expr"));
            using JsonDocument legacyDoc = JsonDocument.Parse(ModelReaderWriter.Write(legacyCtor));
            Assert.That(legacyDoc.RootElement.GetProperty("configurations").ValueKind, Is.EqualTo(JsonValueKind.String));
            Assert.That(legacyDoc.RootElement.GetProperty("configurations").GetString(), Is.EqualTo("legacy-expr"));

            var namedLegacyCtor = new EdgeSolutionTemplateVersionProperties(configurations: "named-expr", specification: new Dictionary<string, BinaryData>());
            Assert.That(namedLegacyCtor.Configurations, Is.EqualTo("named-expr"));

            legacyCtor.Configurations = null;
            Assert.That(legacyCtor.ConfigurationsData, Is.Null);
            Assert.That(legacyCtor.Configurations, Is.Null);
            Assert.Throws<ArgumentNullException>(() => _ = new EdgeSolutionTemplateVersionProperties(null, new Dictionary<string, BinaryData>()));
            Assert.Throws<ArgumentNullException>(() => _ = new EdgeSolutionTemplateVersionProperties("expr", null));
#pragma warning restore CS0618
        }

        [Test]
        public void EdgeSolutionVersionPropertiesDeserializesStringObjectAndNullConfigurations()
        {
            var fromString = ModelReaderWriter.Read<EdgeSolutionVersionProperties>(
                BinaryData.FromString("""{"configuration":"cfg-str","targetLevelConfiguration":"line-str","specification":{}}"""));
            Assert.That(fromString.ConfigurationData.ToObjectFromJson<string>(), Is.EqualTo("cfg-str"));
            Assert.That(fromString.TargetLevelConfigurationData.ToObjectFromJson<string>(), Is.EqualTo("line-str"));

            var fromObject = ModelReaderWriter.Read<EdgeSolutionVersionProperties>(
                BinaryData.FromString("""{"configuration":{"a":1},"targetLevelConfiguration":{"b":"two"},"specification":{}}"""));
            Assert.That(fromObject.ConfigurationData.ToString(), Is.EqualTo("""{"a":1}"""));
            Assert.That(fromObject.TargetLevelConfigurationData.ToString(), Is.EqualTo("""{"b":"two"}"""));

            var fromNull = ModelReaderWriter.Read<EdgeSolutionVersionProperties>(
                BinaryData.FromString("""{"configuration":null,"targetLevelConfiguration":null,"specification":{}}"""));
            Assert.That(fromNull.ConfigurationData, Is.Null);
            Assert.That(fromNull.TargetLevelConfigurationData, Is.Null);

#pragma warning disable CS0618
            Assert.That(fromString.Configuration, Is.EqualTo("cfg-str"));
            Assert.That(fromString.TargetLevelConfiguration, Is.EqualTo("line-str"));
            Assert.That(fromObject.Configuration, Is.EqualTo("""{"a":1}"""));
            Assert.That(fromObject.TargetLevelConfiguration, Is.EqualTo("""{"b":"two"}"""));
            Assert.That(fromNull.Configuration, Is.Null);
            Assert.That(fromNull.TargetLevelConfiguration, Is.Null);
#pragma warning restore CS0618
        }
    }
}
