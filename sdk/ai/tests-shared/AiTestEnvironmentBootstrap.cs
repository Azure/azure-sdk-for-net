// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using Azure.Core;
using Azure.Identity;
using Microsoft.ClientModel.TestFramework;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;

[assembly: Azure.AI.Tests.Shared.AiTestEnvironmentBootstrap.SampleConsoleOutput]

namespace Azure.AI.Tests.Shared
{
    /// <summary>
    /// Shared credential and console output setup for the Foundry test projects.
    /// </summary>
    internal static class AiTestEnvironmentBootstrap
    {
        private const string ServiceDirectory = "ai";
        private const string DisableBootstrappingSwitch = "CLIENTMODEL_DISABLE_BOOTSTRAPPING";

        public static TokenCredential CreateCredential()
        {
            string tenantId = Environment.GetEnvironmentVariable("AZURE_TENANT_ID");
            if (string.Equals(Environment.GetEnvironmentVariable("TF_BUILD"), "true", StringComparison.OrdinalIgnoreCase))
            {
                string pipelineTenantId = GetRequiredPipelineVariable("AZURESUBSCRIPTION_TENANT_ID");
                if (!string.IsNullOrWhiteSpace(tenantId) &&
                    !string.Equals(tenantId, pipelineTenantId, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("The Azure Pipelines service connection tenant does not match AZURE_TENANT_ID.");
                }

                // DefaultAzureCredential can select the agent's managed identity instead of the service connection.
                GetRequiredPipelineVariable("SYSTEM_OIDCREQUESTURI");
                return new AzurePipelinesCredential(
                    pipelineTenantId,
                    GetRequiredPipelineVariable("AZURESUBSCRIPTION_CLIENT_ID"),
                    GetRequiredPipelineVariable("AZURESUBSCRIPTION_SERVICE_CONNECTION_ID"),
                    GetRequiredPipelineVariable("SYSTEM_ACCESSTOKEN"));
            }

            return string.IsNullOrWhiteSpace(tenantId)
                ? new DefaultAzureCredential()
                : new DefaultAzureCredential(new DefaultAzureCredentialOptions { TenantId = tenantId });
        }

        private static string GetRequiredPipelineVariable(string name)
        {
            string value = Environment.GetEnvironmentVariable(name);
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException($"Azure Pipelines live tests require {name} from an authorized AzureCLI or AzurePowerShell task.");
            }

            return value;
        }

        public static void DisableResourceBootstrapping()
        {
            Environment.SetEnvironmentVariable(DisableBootstrappingSwitch, "true");
        }

        public static string BootstrappingScriptPath
        {
            get
            {
                var root = TestEnvironment.RepositoryRoot;
                if (string.IsNullOrEmpty(root))
                {
                    return null;
                }

                var scriptPath = Path.Combine(root, "eng", "scripts", "New-TestResources-Bootstrapper.ps1");
                return $"\"{scriptPath}\" {ServiceDirectory}";
            }
        }

        public static Dictionary<string, string> ReadEnvironmentFile(IDictionary<string, string> seed, out bool environmentFileFound)
        {
            environmentFileFound = false;
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (seed != null)
            {
                foreach (var entry in seed)
                {
                    values[entry.Key] = entry.Value;
                }
            }

            var root = TestEnvironment.RepositoryRoot;
            if (string.IsNullOrEmpty(root) || !TestEnvironment.IsWindows)
            {
                return values;
            }

            var serviceDirectory = Path.Combine(root, "sdk", ServiceDirectory);
            var candidates = new[]
            {
                Path.Combine(serviceDirectory, "test-resources.bicep.env"),
                Path.Combine(serviceDirectory, "test-resources.json.env"),
            };

            foreach (var candidate in candidates)
            {
                if (!File.Exists(candidate))
                {
                    continue;
                }

#pragma warning disable CA1416 // DPAPI env files are only produced/consumed on Windows.
                var decrypted = ProtectedData.Unprotect(File.ReadAllBytes(candidate), null, DataProtectionScope.CurrentUser);
#pragma warning restore CA1416
                using var document = JsonDocument.Parse(decrypted);
                foreach (var property in document.RootElement.EnumerateObject())
                {
                    values[property.Name] = property.Value.GetString();
                }

                environmentFileFound = true;
                break;
            }

            return values;
        }

        public static void ConfigureResourceBootstrapping(TestEnvironment environment, bool environmentFileFound)
        {
            if (environmentFileFound ||
                string.Equals(Environment.GetEnvironmentVariable(DisableBootstrappingSwitch), "true", StringComparison.OrdinalIgnoreCase))
            {
                DisableResourceBootstrapping();
                return;
            }

            environment.PathToTestResourceBootstrappingScript = BootstrappingScriptPath;
        }

        [AttributeUsage(AttributeTargets.Assembly)]
        internal sealed class SampleConsoleOutputAttribute : TestActionAttribute
        {
            public override ActionTargets Targets => ActionTargets.Test;

            public override void AfterTest(ITest test)
            {
                if (test.IsSuite || test.ClassName?.Contains(".Tests.Samples.") != true)
                {
                    return;
                }

                string directory = Path.Combine(
                    TestContext.CurrentContext.WorkDirectory, "TestResults", "sample-console-output", Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(directory);
                string path = Path.Combine(directory, "console-output.txt");
                File.WriteAllText(path, TestExecutionContext.CurrentContext.CurrentResult.Output);
                TestContext.AddTestAttachment(path, "Sample console output");
            }
        }
    }
}
