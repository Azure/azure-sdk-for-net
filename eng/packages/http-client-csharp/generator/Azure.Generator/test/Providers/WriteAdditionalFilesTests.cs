// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Primitives;
using Azure.Generator.Tests.TestHelpers;
using NUnit.Framework;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Azure.Generator.Tests.Providers
{
    public class WriteAdditionalFilesTests
    {
        [SetUp]
        public void SetUp()
        {
            MockHelpers.LoadMockGenerator();
        }

        [Test]
        public void GetReadmeContentContainsPackageName()
        {
            var scaffolding = new TestableNewAzureProjectScaffolding();
            string content = scaffolding.TestGetReadmeContent("Azure.Test.Package");
            Assert.IsTrue(content.Contains("Azure.Test.Package"));
            Assert.IsTrue(content.Contains("client library for .NET"));
            Assert.IsTrue(content.Contains("Getting started"));
            Assert.IsTrue(content.Contains("Install the package"));
        }

        [Test]
        public void GetReadmeContentProvidesDefaultDescription()
        {
            var scaffolding = new TestableNewAzureProjectScaffolding();
            string content = scaffolding.TestGetReadmeContent("Azure.Test.Package");

            Assert.That(content, Does.Contain("The Azure.Test.Package client library provides access to Azure services from .NET applications, with support for authentication, retries, and diagnostics."));
            Assert.That(content, Does.Not.Contain("TODO"));
            Assert.That(content, Does.Not.Contain("rich experience"));
        }

        [Test]
        public void GetSourceProjectFileContentProvidesDefaultDescription()
        {
            var scaffolding = new TestableNewAzureProjectScaffolding();
            var project = XDocument.Parse(scaffolding.TestGetSourceProjectFileContent());
            string? description = project.Root?.Element("PropertyGroup")?.Element("Description")?.Value;

            Assert.That(description, Is.EqualTo($"The {AzureClientGenerator.Instance.Configuration.PackageName} client library provides access to Azure services from .NET applications, with support for authentication, retries, and diagnostics."));
            Assert.That(description, Does.Not.Contain("TODO"));
            Assert.That(description, Does.Not.Contain("rich experience"));
        }

        [Test]
        public void GetReadmeContentUsesCorrectGrammar()
        {
            var scaffolding = new TestableNewAzureProjectScaffolding();
            string content = scaffolding.TestGetReadmeContent("Azure.Test.Package");
            Assert.IsTrue(content.Contains("a [Microsoft Azure subscription]"));
            Assert.IsFalse(content.Contains("an [Microsoft Azure subscription]"));
        }

        [TestCase("sdk", "Azure.Test.Package", true)]
        [TestCase("sdk", "Microsoft.Test.Package", true)]
        [TestCase("sdk", "Samples", false)]
        [TestCase("sdk", "Microsoft.Legacy.Management.Test", false)]
        [TestCase("eng", "Azure.Test.Package", false)]
        [TestCase("standalone/sdk", "Azure.Test.Package", false)]
        public void GetTestProjectFileContentUsesAzureTemplate(string outputFolder, string packageName, bool inheritsTestSettings)
        {
            var repo = Directory.CreateTempSubdirectory();
            try
            {
                File.WriteAllText(Path.Combine(repo.FullName, "Directory.Build.props"), "<Project />");
                var eng = repo.CreateSubdirectory("eng");
                File.WriteAllText(Path.Combine(eng.FullName, "Directory.Build.Common.props"), "<Project />");
                MockHelpers.LoadMockGenerator(
                    configurationJson: $$"""{ "package-name": "{{packageName}}" }""",
                    outputDirectory: Path.Combine(repo.FullName, outputFolder, "service", packageName));

                string content = new TestableNewAzureProjectScaffolding().TestGetTestProjectFileContent();
                var project = XElement.Parse(content);
                var properties = project.Element("PropertyGroup");

                if (inheritsTestSettings)
                {
                    Assert.That(properties, Is.Null);
                }
                else
                {
                    Assert.That(properties?.Element("TargetFrameworks")?.Value, Is.EqualTo("$(RequiredTargetFrameworks)"));
                    Assert.That(properties?.Element("IsTestProject")?.Value, Is.EqualTo("true"));
                }

                Assert.That(project.Descendants("ProjectReference").Select(reference => (string?)reference.Attribute("Include")),
                    Is.EqualTo(new[] { "$(AzureCoreTestFramework)", $@"..\src\{packageName}.csproj" }));
                Assert.That(project.Descendants("PackageReference").Select(reference => (string?)reference.Attribute("Include")),
                    Is.EqualTo(new[] { "NUnit", "NUnit3TestAdapter", "Microsoft.NET.Test.Sdk", "Moq" }));
                Assert.That(content, Does.Not.Contain("<NoWarn>").And.Not.Contain("SessionRecords").And.EndWith("\n"));
            }
            finally
            {
                repo.Delete(recursive: true);
            }
        }

        [Test]
        public void GetChangelogContentContainsReleaseHistory()
        {
            var scaffolding = new TestableNewAzureProjectScaffolding();
            string content = scaffolding.TestGetChangelogContent("Azure.Test.Package");
            Assert.IsTrue(content.Contains("# Release History"));
            Assert.IsTrue(content.Contains("## 1.0.0-beta.1 (Unreleased)"));
            Assert.IsTrue(content.Contains("### Features Added"));
        }

        [Test]
        public void GetDirectoryBuildPropsContentContainsMSBuildImport()
        {
            var scaffolding = new TestableNewAzureProjectScaffolding();
            string content = scaffolding.TestGetDirectoryBuildPropsContent();
            Assert.IsTrue(content.Contains("GetDirectoryNameOfFileAbove"));
            Assert.IsTrue(content.Contains("Directory.Build.props"));
            Assert.IsTrue(content.Contains("<Project"));
        }

        [Test]
        public async Task WriteAdditionalFilesSkipsNonSdkDirectory()
        {
            // The test output directory is under eng/, not sdk/, so files should NOT be created
            string outputDir = AzureClientGenerator.Instance.Configuration.OutputDirectory;
            string readmePath = Path.Combine(outputDir, "README.md");
            string changelogPath = Path.Combine(outputDir, "CHANGELOG.md");
            string propsPath = Path.Combine(outputDir, "Directory.Build.props");

            try
            {
                // Clean any pre-existing files
                if (File.Exists(readmePath)) File.Delete(readmePath);
                if (File.Exists(changelogPath)) File.Delete(changelogPath);
                if (File.Exists(propsPath)) File.Delete(propsPath);

                var scaffolding = new TestableNewAzureProjectScaffolding();
                await scaffolding.TestWriteAdditionalFiles();

                // Files should NOT be created since output is not under sdk/
                Assert.IsFalse(File.Exists(readmePath));
                Assert.IsFalse(File.Exists(changelogPath));
                Assert.IsFalse(File.Exists(propsPath));
            }
            finally
            {
                if (File.Exists(readmePath)) File.Delete(readmePath);
                if (File.Exists(changelogPath)) File.Delete(changelogPath);
                if (File.Exists(propsPath)) File.Delete(propsPath);
            }
        }

        /// <summary>
        /// Testable wrapper that exposes protected virtual methods for testing.
        /// </summary>
        private class TestableNewAzureProjectScaffolding : NewAzureProjectScaffolding
        {
            public string TestGetSourceProjectFileContent() => GetSourceProjectFileContent();
            public string TestGetReadmeContent(string packageName) => GetReadmeContent(packageName);
            public string TestGetChangelogContent(string packageName) => GetChangelogContent(packageName);
            public string TestGetDirectoryBuildPropsContent() => GetDirectoryBuildPropsContent("TestPackage");
            public string TestGetTestProjectFileContent() => GetTestProjectFileContent();
            public Task TestWriteAdditionalFiles() => WriteAdditionalFiles();
        }
    }
}
