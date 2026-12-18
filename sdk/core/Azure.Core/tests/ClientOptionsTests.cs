// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Azure.Core.Pipeline;
using Azure.Core.Samples;
using Azure.Core.TestFramework;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace Azure.Core.Tests
{
    [NonParallelizable]
    public class ClientOptionsTests
    {
#pragma warning disable SCME0007 // Model proxies are experimental
        [Test]
        public void AddProxy_RejectsNull()
        {
            var options = new TestClientOptions();

            Assert.Throws<ArgumentNullException>(() => options.AddProxy<TestJsonModel>(null!));
            Assert.IsFalse(options.TryCreateModelReaderWriterOptions("W", out _));
        }

        [Test]
        public void TryCreateModelReaderWriterOptions_WithoutProxies_ReturnsFalse()
        {
            var options = new TestClientOptions();

            Assert.IsFalse(options.TryCreateModelReaderWriterOptions("W", out ModelReaderWriterOptions modelOptions));
            Assert.IsNull(modelOptions);
        }

        [Test]
        public void TryCreateModelReaderWriterOptions_NullFormat_Throws()
        {
            var options = new TestClientOptions();

            Assert.AreEqual("format", Assert.Throws<ArgumentNullException>(() => options.TryCreateModelReaderWriterOptions(null!, out _))!.ParamName);
        }

        [Test]
        public void AddProxy_AppliesToModelReaderWriterOptionsCreatedFromTheOptions()
        {
            var options = new TestClientOptions();
            options.AddProxy(new LabelProxy("proxy"));

            ModelReaderWriterOptions modelOptions = CreateModelReaderWriterOptions(options);
            TestJsonModel read = ModelReaderWriter.Read<TestJsonModel>(BinaryData.FromString("{\"name\":\"payload\",\"value\":7}"), modelOptions)!;

            Assert.AreEqual("proxy:original", WriteName("original", modelOptions));
            Assert.AreEqual("proxy", read.Name);
            Assert.AreEqual(7, read.Value);
        }

        [Test]
        public void TryCreateModelReaderWriterOptions_ReturnsANewCopyEachTime()
        {
            var options = new TestClientOptions();
            options.AddProxy(new LabelProxy("first", handles: "a"));

            Assert.IsTrue(options.TryCreateModelReaderWriterOptions("W", out ModelReaderWriterOptions first));
            Assert.IsTrue(options.TryCreateModelReaderWriterOptions("W", out ModelReaderWriterOptions second));
            Assert.AreEqual("W", first.Format);
            Assert.AreNotSame(first, second);

            // The copy doesn't see proxies added to the client options afterward.
            options.AddProxy(new LabelProxy("later", handles: "b"));
            Assert.AreEqual("first:a", WriteName("a", first));
            Assert.AreEqual("b", WriteName("b", first));
            Assert.AreEqual("later:b", WriteName("b", CreateModelReaderWriterOptions(options)));
        }

        [Test]
        public void AddProxy_OnDefault_IsCopiedIntoOptionsCreatedAfterward()
        {
            // Options created with the protected constructors copy the proxies added to ClientOptions.Default so far.
            var before = new TestClientOptions();
            ClientOptions.Default.AddProxy(new LabelProxy("default", handles: "a"));
            var after = new TestClientOptions();
            after.AddProxy(new LabelProxy("after", handles: "b"));

            Assert.IsFalse(before.TryCreateModelReaderWriterOptions("W", out _));
            ModelReaderWriterOptions afterOptions = CreateModelReaderWriterOptions(after);
            Assert.AreEqual("default:a", WriteName("a", afterOptions));
            Assert.AreEqual("after:b", WriteName("b", afterOptions));

            // Proxies added to the copy don't flow back to ClientOptions.Default.
            Assert.AreEqual("b", WriteName("b", CreateModelReaderWriterOptions(new TestClientOptions())));
        }

        [Test]
        public void AddProxy_TakesPrecedenceOverDefaultForTheSameModel()
        {
            ClientOptions.Default.AddProxy(new LabelProxy("default"));
            var options = new TestClientOptions();
            options.AddProxy(new LabelProxy("options"));

            // The options' own proxies come before the ones copied from ClientOptions.Default, so they handle the model first.
            ModelReaderWriterOptions modelOptions = CreateModelReaderWriterOptions(options);
            TestJsonModel read = ModelReaderWriter.Read<TestJsonModel>(BinaryData.FromString("{\"name\":\"payload\",\"value\":1}"), modelOptions)!;

            Assert.AreEqual("options:a", WriteName("a", modelOptions));
            Assert.AreEqual("options", read.Name);
        }

        [Test]
        public void AddProxy_OnDefault_HandlesModelsTheOptionsProxiesDecline()
        {
            ClientOptions.Default.AddProxy(new LabelProxy("default"));
            var options = new TestClientOptions();
            options.AddProxy(new LabelProxy("options", handles: "a"));

            // The options' proxy declines "b", so the catch-all proxy copied from ClientOptions.Default writes it.
            ModelReaderWriterOptions modelOptions = CreateModelReaderWriterOptions(options);

            Assert.AreEqual("options:a", WriteName("a", modelOptions));
            Assert.AreEqual("default:b", WriteName("b", modelOptions));
        }

        [Test]
        public void AddProxy_OnDefault_IsNotCopiedIntoOptionsCreatedFromConfiguration()
        {
            // Options created from an IConfigurationSection don't copy anything from ClientOptions.Default, including proxies.
            ClientOptions.Default.AddProxy(new LabelProxy("default"));
            IConfigurationSection section = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string> { { "TestClient:Retry:MaxRetries", "5" } })
                .Build()
                .GetSection("TestClient");

            var options = new ConfigurationClientOptions(section);

            Assert.AreEqual(5, options.Retry.MaxRetries);
            Assert.IsFalse(options.TryCreateModelReaderWriterOptions("W", out _));
        }

        // Builds the options a client uses to read and write models from the proxies added to its client options.
        private static ModelReaderWriterOptions CreateModelReaderWriterOptions(ClientOptions clientOptions)
        {
            Assert.IsTrue(clientOptions.TryCreateModelReaderWriterOptions("W", out ModelReaderWriterOptions options));
            return options;
        }

        private static string WriteName(string name, ModelReaderWriterOptions options)
        {
            BinaryData written = ModelReaderWriter.Write(new TestJsonModel { Name = name }, options);
            using JsonDocument document = JsonDocument.Parse(written);
            return document.RootElement.GetProperty("name").GetString()!;
        }
#pragma warning restore SCME0007 // Model proxies are experimental

        [TearDown]
        public void TearDown()
        {
            Core.ClientOptions.ResetDefaultOptions();
        }

        [Theory]
        [TestCase("true")]
        [TestCase("TRUE")]
        [TestCase("1")]
        public void CanDisableDistributedTracingWithEnvironmentVariable(string value)
        {
            try
            {
                Environment.SetEnvironmentVariable("AZURE_TRACING_DISABLED", value);

                Core.ClientOptions.ResetDefaultOptions();

                var testOptions = new TestClientOptions();
                Assert.False(testOptions.Diagnostics.IsDistributedTracingEnabled);
            }
            finally
            {
                Environment.SetEnvironmentVariable("AZURE_TRACING_DISABLED", null);
            }
        }

        [Test]
        public void UsesDefaultApplicationId()
        {
            try
            {
                DiagnosticsOptions.DefaultApplicationId = "Global-application-id";

                var testOptions = new TestClientOptions();
                Assert.AreEqual("Global-application-id", testOptions.Diagnostics.ApplicationId);
            }
            finally
            {
                DiagnosticsOptions.DefaultApplicationId = null;
            }
        }

        [Theory]
        [TestCase("true")]
        [TestCase("TRUE")]
        [TestCase("1")]
        public void CanDisableTelemetryWithEnvironmentVariable(string value)
        {
            try
            {
                Environment.SetEnvironmentVariable("AZURE_TELEMETRY_DISABLED", value);

                Core.ClientOptions.ResetDefaultOptions();

                var testOptions = new TestClientOptions();
                Assert.False(testOptions.Diagnostics.IsTelemetryEnabled);
            }
            finally
            {
                Environment.SetEnvironmentVariable("AZURE_TELEMETRY_DISABLED", null);
            }
        }

#if NETCOREAPP
        [Test]
        public void DefaultTransportIsHttpClientTransport()
        {
            var options = new TestClientOptions();

            Assert.IsInstanceOf<HttpClientTransport>(options.Transport);
        }
#else
        [Test]
        public void DefaultTransportIsHttpWebRequestTransport()
        {
            var options = new TestClientOptions();

            Assert.IsInstanceOf<HttpWebRequestTransport>(options.Transport);
            Assert.IsFalse(options.IsCustomTransportSet);
        }

        [Test]
        public void IsCustomTransportSetIsTrueAfterCallingTransportSetter()
        {
            var options = new TestClientOptions();
            options.Transport = new MockTransport();

            Assert.IsTrue(options.IsCustomTransportSet);
        }

        [Test]
        public void DefaultTransportIsHttpClientTransportIfEnvVarSet()
        {
            string oldValue = Environment.GetEnvironmentVariable("AZURE_CORE_DISABLE_HTTPWEBREQUESTTRANSPORT");

            try
            {
                Environment.SetEnvironmentVariable("AZURE_CORE_DISABLE_HTTPWEBREQUESTTRANSPORT", "true");

                Core.ClientOptions.ResetDefaultOptions();

                var options = new TestClientOptions();

                Assert.IsInstanceOf<HttpClientTransport>(options.Transport);
                Assert.IsFalse(options.IsCustomTransportSet);
            }
            finally
            {
                Environment.SetEnvironmentVariable("AZURE_CORE_DISABLE_HTTPWEBREQUESTTRANSPORT", oldValue);
            }
        }

        [Test]
        public void DefaultTransportIsHttpClientTransportIfSwitchIsSet()
        {
            AppContext.TryGetSwitch("Azure.Core.Pipeline.DisableHttpWebRequestTransport", out bool oldSwitch);

            try
            {
                AppContext.SetSwitch("Azure.Core.Pipeline.DisableHttpWebRequestTransport", true);

                Core.ClientOptions.ResetDefaultOptions();

                var options = new TestClientOptions();

                Assert.IsInstanceOf<HttpClientTransport>(options.Transport);
                Assert.IsFalse(options.IsCustomTransportSet);
            }
            finally
            {
                AppContext.SetSwitch("Azure.Core.Pipeline.DisableHttpWebRequestTransport", oldSwitch);
            }
        }

#endif

        [TestCaseSource(nameof(ClientOptionsTestValues))]
        public void GlobalConfigurationIsApplied(Func<ClientOptions, object> set, Func<ClientOptions, object> get)
        {
            var initial = get(Core.ClientOptions.Default);
            var expected = set(Core.ClientOptions.Default);
            var testOptions = new TestClientOptions();

            Assert.AreNotEqual(initial, expected);
            Assert.AreEqual(expected, get(testOptions));
        }

        public static IEnumerable<object[]> ClientOptionsTestValues()
        {
            object[] M(Func<ClientOptions, object> set, Func<ClientOptions, object> get) => new[] { set, get };

            yield return M(o => o.Transport = new MockTransport(), o => o.Transport);
            yield return M(o =>
            {
                var policy = new PipelineSamples.StopwatchPolicy();
                o.AddPolicy(policy, HttpPipelinePosition.PerCall);
                return policy;
            }, o => o.Policies?.LastOrDefault(p => p.Position == HttpPipelinePosition.PerCall).Policy);

            yield return M(o =>
            {
                var policy = new PipelineSamples.StopwatchPolicy();
                o.AddPolicy(policy, HttpPipelinePosition.PerRetry);
                return policy;
            }, o => o.Policies?.LastOrDefault(p => p.Position == HttpPipelinePosition.PerRetry).Policy);

            yield return M(o =>
            {
                var policy = new PipelineSamples.StopwatchPolicy();
                o.AddPolicy(policy, HttpPipelinePosition.BeforeTransport);
                return policy;
            }, o => o.Policies?.LastOrDefault(p => p.Position == HttpPipelinePosition.BeforeTransport).Policy);

            yield return M(o => o.Retry.Delay = TimeSpan.FromDays(5), o => o.Retry.Delay);
            yield return M(o => o.Retry.Mode = RetryMode.Fixed, o => o.Retry.Mode);
            yield return M(o => o.Retry.MaxDelay = TimeSpan.FromDays(5), o => o.Retry.MaxDelay);
            yield return M(o => o.Retry.NetworkTimeout = TimeSpan.FromDays(5), o => o.Retry.NetworkTimeout);
            yield return M(o => o.Retry.MaxRetries = 44, o => o.Retry.MaxRetries);

            yield return M(o => o.RetryPolicy = new TestRetryPolicy(), o => o.RetryPolicy);

            yield return M(o => o.Diagnostics.ApplicationId = "a", o => o.Diagnostics.ApplicationId);
            yield return M(o => o.Diagnostics.IsLoggingEnabled = false, o => o.Diagnostics.IsLoggingEnabled);
            yield return M(o => o.Diagnostics.IsTelemetryEnabled = false, o => o.Diagnostics.IsTelemetryEnabled);
            yield return M(o => o.Diagnostics.IsLoggingContentEnabled = true, o => o.Diagnostics.IsLoggingContentEnabled);
            yield return M(o => o.Diagnostics.LoggedContentSizeLimit = 100, o => o.Diagnostics.LoggedContentSizeLimit);
            yield return M(o => o.Diagnostics.IsDistributedTracingEnabled = false, o => o.Diagnostics.IsDistributedTracingEnabled);

            yield return M(o =>
            {
                o.Diagnostics.LoggedHeaderNames.Add("abc");
                return "abc";
            }, o => o.Diagnostics.LoggedHeaderNames.LastOrDefault());

            yield return M(o =>
            {
                o.Diagnostics.LoggedQueryParameters.Add("abc");
                return "abc";
            }, o => o.Diagnostics.LoggedQueryParameters.LastOrDefault());
        }

        [Test]
        public void AcceptsCustomDiagnosticsOptions([Values(true, false)] bool useCustomOptions)
        {
            var target = new TestClienOptionsWithDiagnostics(useCustomOptions);

            if (useCustomOptions)
            {
                Assert.NotNull(target.Diagnostics);
                Assert.That(target.Diagnostics, Is.TypeOf(typeof(TestDiagnosticsOptions)));
                Assert.AreNotEqual(target.Diagnostics, ClientOptions.Default.Diagnostics);
            }
            else
            {
                Assert.IsNull(target.Diagnostics);
            }
        }

        [Test]
        public void DefaultMaxApplicationIdLengthIs24()
        {
            var options = new TestClientOptionsWithCustomMaxApplicationIdLength();
            Assert.AreEqual(24, options.GetMaxApplicationIdLength());
        }

        [Test]
        public void ApplicationIdExceedingDefaultMaxLengthIsAcceptedByOptions()
        {
            var options = new TestClientOptions();
            var longApplicationId = new string('a', 25);

            options.Diagnostics.ApplicationId = longApplicationId;

            Assert.AreEqual(longApplicationId, options.Diagnostics.ApplicationId);
        }

        [TestCase(23)]
        [TestCase(0)]
        [TestCase(-1)]
        public void SettingMaxApplicationIdLengthBelowDefaultThrows(int maxLength)
        {
            var options = new TestClientOptions();

            var ex = Assert.Throws<ArgumentOutOfRangeException>(() => options.Diagnostics.MaxApplicationIdLength = maxLength);
            Assert.That(ex.Message, Does.Contain("MaxApplicationIdLength must be at least 24"));
        }

        [Test]
        public void SettingMaxApplicationIdLengthToLargeValueSucceeds()
        {
            var options = new TestClientOptionsWithCustomMaxApplicationIdLength(1000);

            Assert.AreEqual(1000, options.GetMaxApplicationIdLength());
        }

        private class TestClientOptions : ClientOptions
        {
        }

        private class ConfigurationClientOptions : ClientOptions
        {
            public ConfigurationClientOptions(IConfigurationSection section) : base(section, null)
            {
            }
        }

#pragma warning disable SCME0007 // Model proxies are experimental
        // Writes "label:name" and reads models named after the label. When handles is set, it only writes models with
        // that name.
        private sealed class LabelProxy : PersistableModelProxy<TestJsonModel>
        {
            private readonly string _label;
            private readonly string _handles;

            public LabelProxy(string label, string handles = null)
            {
                _label = label;
                _handles = handles;
            }

            public override bool CanHandle(TestJsonModel model, ModelReaderWriterOptions options)
                => _handles is null || model.Name == _handles;

            public override void Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            {
                var original = (TestJsonModel)options.ProxiedModel!;
                writer.WriteStartObject();
                writer.WriteString("name", $"{_label}:{original.Name}");
                writer.WriteNumber("value", original.Value);
                writer.WriteEndObject();
            }

            public override TestJsonModel Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            {
                using JsonDocument document = JsonDocument.ParseValue(ref reader);
                return new TestJsonModel { Name = _label, Value = document.RootElement.GetProperty("value").GetInt32() };
            }
        }
#pragma warning restore SCME0007 // Model proxies are experimental

        private class TestClientOptionsWithCustomMaxApplicationIdLength : ClientOptions
        {
            public TestClientOptionsWithCustomMaxApplicationIdLength(int maxApplicationIdLength = 24)
            {
                MaxApplicationIdLength = maxApplicationIdLength;
            }

            public int GetMaxApplicationIdLength() => MaxApplicationIdLength;
        }

        private class TestDiagnosticsOptions : DiagnosticsOptions
        {
            public int MeExtraProperty { get; set; }
        }

        private class TestClienOptionsWithDiagnostics : ClientOptions
        {
            public TestClienOptionsWithDiagnostics(bool setCustomDiagnosticsOptions)
                : base(setCustomDiagnosticsOptions ? new TestDiagnosticsOptions() : null)
            { }

            /// <summary>
            /// Gets the credential diagnostic options.
            /// </summary>
            public new TestDiagnosticsOptions Diagnostics => base.Diagnostics as TestDiagnosticsOptions;
        }

        private class TestRetryPolicy : RetryPolicy
        {
        }
    }
}
