// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Primitives;
using Azure.Generator.Management.Tests.TestHelpers;
using Microsoft.TypeSpec.Generator.Primitives;
using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Azure.Generator.Management.Tests.Providers
{
    public class WriteAdditionalFilesTests
    {
        [SetUp]
        public void SetUp()
        {
            ManagementMockHelpers.LoadMockPlugin();
        }

        [Test]
        public void GetReadmeContentContainsPackageName()
        {
            var scaffolding = new TestableNewManagementProjectScaffolding();
            string content = scaffolding.TestGetReadmeContent("Azure.ResourceManager.Test");
            Assert.That(content.Contains("Azure.ResourceManager.Test"), Is.True);
            Assert.That(content.Contains("management client library for .NET"), Is.True);
            Assert.That(content.Contains("Getting started"), Is.True);
            Assert.That(content.Contains("Install the package"), Is.True);
            Assert.That(content.Contains("Authenticate the Client"), Is.True);
            Assert.That(content.Contains("mgmt_quickstart.md"), Is.True);
        }

        [Test]
        public void GetReadmeContentUsesCorrectGrammar()
        {
            var scaffolding = new TestableNewManagementProjectScaffolding();
            string content = scaffolding.TestGetReadmeContent("Azure.ResourceManager.Test");
            Assert.That(content.Contains("a [Microsoft Azure subscription]"), Is.True);
            Assert.That(content.Contains("an [Microsoft Azure subscription]"), Is.False);
        }

        [Test]
        public void GetTestProjectContentContainsProjectReference()
        {
            var scaffolding = new TestableNewManagementProjectScaffolding();
            string content = scaffolding.TestGetTestProjectContent("Azure.ResourceManager.Test");
            Assert.That(content.Contains(@"<ProjectReference Include=""..\src\Azure.ResourceManager.Test.csproj"" />"), Is.True);
            Assert.That(content.Contains("<Project Sdk=\"Microsoft.NET.Sdk\">"), Is.True);
        }

        [Test]
        public void GetTestProjectFileContentDefersManagementReferencesToRepositoryTargets()
        {
            var scaffolding = new TestableNewManagementProjectScaffolding();
            var project = XElement.Parse(scaffolding.TestGetTestProjectFileContent());

            var frameworkReference = project.Descendants("ProjectReference")
                .Single(reference => (string?)reference.Attribute("Include") == "$(AzureCoreTestFramework)");
            Assert.That((string?)frameworkReference.Attribute("Condition"), Is.EqualTo("'$(IsMgmtLibrary)' != 'true'"));

            var packageGroup = project.Elements("ItemGroup")
                .Single(group => group.Elements("PackageReference").Any());
            Assert.That((string?)packageGroup.Attribute("Condition"),
                Is.EqualTo("'$(IsMgmtLibrary)' != 'true' and '$(IsStorageTest)' != 'true'"));
            Assert.That(packageGroup.Elements("PackageReference").Select(reference => (string?)reference.Attribute("Include")),
                Is.EquivalentTo(new[] { "NUnit", "NUnit3TestAdapter", "Microsoft.NET.Test.Sdk", "Moq" }));
        }

        [Test]
        public void GetTestProjectFileContentPreservesTestSettingsAndSourceReference()
        {
            var scaffolding = new TestableNewManagementProjectScaffolding();
            string originalOutputDir = ManagementClientGenerator.Instance.Configuration.OutputDirectory;
            string packageName = ManagementClientGenerator.Instance.Configuration.PackageName;

            try
            {
                SetOutputDirectory(@"C:\repo\eng\test\" + packageName);
                var project = XElement.Parse(scaffolding.TestGetTestProjectFileContent());

                Assert.That(project.Descendants("TargetFrameworks").Single().Value, Is.EqualTo("$(RequiredTargetFrameworks)"));
                Assert.That(project.Descendants("IsTestProject").Single().Value, Is.EqualTo("true"));
                var sourceReference = project.Descendants("ProjectReference")
                    .Single(reference => (string?)reference.Attribute("Include") == $@"..\src\{packageName}.csproj");
                Assert.That(sourceReference.Attribute("Condition"), Is.Null);
            }
            finally
            {
                SetOutputDirectory(originalOutputDir);
            }
        }

        [Test]
        public void GetTestProjectFileContentOmitsTestSettingsForSdkOutput()
        {
            var scaffolding = new TestableNewManagementProjectScaffolding();
            string originalOutputDir = ManagementClientGenerator.Instance.Configuration.OutputDirectory;
            string packageName = ManagementClientGenerator.Instance.Configuration.PackageName;

            try
            {
                SetOutputDirectory(@"C:\repo\sdk\test\" + packageName);
                var project = XElement.Parse(scaffolding.TestGetTestProjectFileContent());

                Assert.That(project.Elements("PropertyGroup"), Is.Empty);
                Assert.That(project.Descendants("TargetFrameworks"), Is.Empty);
                Assert.That(project.Descendants("IsTestProject"), Is.Empty);
                Assert.That(project.Descendants("ProjectReference").Any(reference =>
                    (string?)reference.Attribute("Include") == $@"..\src\{packageName}.csproj"), Is.True);
            }
            finally
            {
                SetOutputDirectory(originalOutputDir);
            }
        }

        [Test]
        public void BuildCompileIncludesAddsExperimentalAttributePolyfill()
        {
            var scaffolding = new TestableNewManagementProjectScaffolding();

            var compileInclude = scaffolding.TestBuildCompileIncludes().Single();
            Assert.That(compileInclude.Include, Is.EqualTo("$(AzureCoreSharedSources)ExperimentalAttribute.cs"));
            Assert.That(compileInclude.LinkBase, Is.EqualTo("Shared/Core"));
        }

        [Test]
        public void GetSolutionFileContentIncludesTestProject()
        {
            var scaffolding = new TestableNewManagementProjectScaffolding();
            string originalOutputDir = ManagementClientGenerator.Instance.Configuration.OutputDirectory;
            string packageName = ManagementClientGenerator.Instance.Configuration.PackageName;

            try
            {
                SetOutputDirectory(@"C:\repo\sdk\test\" + packageName);

                string content = scaffolding.TestGetSolutionFileContent();
                Assert.That(content.Contains($@"<Project Path=""src/{packageName}.csproj"" />"), Is.True);
                Assert.That(content.Contains($@"<Project Path=""tests/{packageName}.Tests.csproj"" />"), Is.True);
            }
            finally
            {
                SetOutputDirectory(originalOutputDir);
            }
        }

        [Test]
        public async Task WriteAdditionalFilesSkipsNonSdkDirectory()
        {
            // The test output directory is under eng/, not sdk/, so files should NOT be created
            string outputDir = ManagementClientGenerator.Instance.Configuration.OutputDirectory;
            string packageName = ManagementClientGenerator.Instance.Configuration.PackageName;
            string readmePath = Path.Combine(outputDir, "README.md");
            string changelogPath = Path.Combine(outputDir, "CHANGELOG.md");
            string propsPath = Path.Combine(outputDir, "Directory.Build.props");
            string testCsprojPath = Path.Combine(outputDir, "tests", $"{packageName}.Tests.csproj");

            try
            {
                // Clean any pre-existing files
                if (File.Exists(readmePath)) File.Delete(readmePath);
                if (File.Exists(changelogPath)) File.Delete(changelogPath);
                if (File.Exists(propsPath)) File.Delete(propsPath);
                if (File.Exists(testCsprojPath)) File.Delete(testCsprojPath);

                var scaffolding = new TestableNewManagementProjectScaffolding();
                await scaffolding.TestWriteAdditionalFiles();

                // Files should NOT be created since output is not under sdk/
                Assert.That(File.Exists(readmePath), Is.False);
                Assert.That(File.Exists(changelogPath), Is.False);
                Assert.That(File.Exists(propsPath), Is.False);
                Assert.That(File.Exists(testCsprojPath), Is.False);
            }
            finally
            {
                if (File.Exists(readmePath)) File.Delete(readmePath);
                if (File.Exists(changelogPath)) File.Delete(changelogPath);
                if (File.Exists(propsPath)) File.Delete(propsPath);
                if (File.Exists(testCsprojPath)) File.Delete(testCsprojPath);
            }
        }

        /// <summary>
        /// Testable wrapper that exposes protected virtual methods for testing.
        /// </summary>
        private class TestableNewManagementProjectScaffolding : NewManagementProjectScaffolding
        {
            public string TestGetReadmeContent(string packageName) => GetReadmeContent(packageName);
            public string TestGetTestProjectContent(string packageName) => GetTestProjectContent(packageName);
            public string TestGetTestProjectFileContent() => GetTestProjectFileContent();
            public string TestGetSolutionFileContent() => GetSolutionFileContent();
            public Task TestWriteAdditionalFiles() => WriteAdditionalFiles();
            public IReadOnlyList<CSharpProjectCompileInclude> TestBuildCompileIncludes() => BuildCompileIncludes();
        }

        private static void SetOutputDirectory(string outputDirectory)
        {
            object configuration = ManagementClientGenerator.Instance.Configuration;
            const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

            PropertyInfo? property = configuration.GetType().GetProperty("OutputDirectory", Flags);
            if (property?.CanWrite == true)
            {
                property.SetValue(configuration, outputDirectory);
                return;
            }

            FieldInfo? field = configuration.GetType().GetField("<OutputDirectory>k__BackingField", Flags)
                ?? configuration.GetType().GetField("_outputDirectory", Flags);

            Assert.That(field, Is.Not.Null, "Unable to set Configuration.OutputDirectory for test.");
            field!.SetValue(configuration, outputDirectory);
        }
    }
}
