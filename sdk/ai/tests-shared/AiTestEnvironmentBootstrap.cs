// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using Azure.Core;
using Azure.Identity;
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
            Environment.SetEnvironmentVariable("CLIENTMODEL_DISABLE_BOOTSTRAPPING", "true");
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
