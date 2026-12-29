// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using Azure.Core;
using Azure.ResourceManager.Models;

namespace Azure.ResourceManager.Resources.Models
{
    public static partial class ArmResourcesModelFactory
    {
        // Restore the published optional parameters and tracked properties after rebasing to ResourceData.
        /// <summary> Creates deployment script data for mocking. </summary>
        /// <param name="id"> The resource identifier. </param>
        /// <param name="name"> The resource name. </param>
        /// <param name="resourceType"> The resource type. </param>
        /// <param name="systemData"> The resource metadata. </param>
        /// <param name="identity"> The managed identity. </param>
        /// <param name="location"> The deployment script location. </param>
        /// <param name="tags"> The resource tags. </param>
        /// <param name="kind"> The script type. </param>
        /// <returns> A deployment script model. </returns>
        public static ArmDeploymentScriptData ArmDeploymentScriptData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, ArmDeploymentScriptManagedIdentity identity = default, AzureLocation location = default, IDictionary<string, string> tags = default, string kind = default)
        {
            var result = new ArmDeploymentScriptData(id, name, resourceType, systemData, kind is null ? default : new ScriptType(kind), identity, default) { Location = location };
            if (tags != null)
                foreach (var tag in tags)
                    result.Tags.Add(tag);
            return result;
        }

        // Preserve the published factory argument order and optional defaults.
        /// <summary> Creates an Azure CLI script for mocking. </summary>
        /// <param name="id"> The resource identifier. </param>
        /// <param name="name"> The resource name. </param>
        /// <param name="resourceType"> The resource type. </param>
        /// <param name="systemData"> The resource metadata. </param>
        /// <param name="identity"> The managed identity. </param>
        /// <param name="location"> The deployment script location. </param>
        /// <param name="tags"> The resource tags. </param>
        /// <param name="containerSettings"> The container settings. </param>
        /// <param name="storageAccountSettings"> The storage settings. </param>
        /// <param name="cleanupPreference"> The cleanup preference. </param>
        /// <param name="provisioningState"> The provisioning state. </param>
        /// <param name="status"> The execution status. </param>
        /// <param name="outputs"> The script outputs. </param>
        /// <param name="primaryScriptUri"> The script URI. </param>
        /// <param name="supportingScriptUris"> Supporting script URIs. </param>
        /// <param name="scriptContent"> The script body. </param>
        /// <param name="arguments"> The script arguments. </param>
        /// <param name="environmentVariables"> The environment variables. </param>
        /// <param name="forceUpdateTag"> The update tag. </param>
        /// <param name="retentionInterval"> The retention interval. </param>
        /// <param name="timeout"> The execution timeout. </param>
        /// <param name="azCliVersion"> The Azure CLI version. </param>
        /// <returns> An Azure CLI script model. </returns>
        public static AzureCliScript AzureCliScript(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, ArmDeploymentScriptManagedIdentity identity = default, AzureLocation location = default, IDictionary<string, string> tags = default, ScriptContainerConfiguration containerSettings = default, ScriptStorageConfiguration storageAccountSettings = default, ScriptCleanupOptions? cleanupPreference = default, ScriptProvisioningState? provisioningState = default, ScriptStatus status = default, BinaryData outputs = default, Uri primaryScriptUri = default, IEnumerable<Uri> supportingScriptUris = default, string scriptContent = default, string arguments = default, IEnumerable<ScriptEnvironmentVariable> environmentVariables = default, string forceUpdateTag = default, TimeSpan retentionInterval = default, TimeSpan? timeout = default, string azCliVersion = default)
        {
            var result = AzureCliScript(id, name, resourceType, systemData, identity, primaryScriptUri, supportingScriptUris, scriptContent, arguments, environmentVariables, forceUpdateTag, retentionInterval, timeout, containerSettings, storageAccountSettings, cleanupPreference, provisioningState, status, outputs, azCliVersion);
            return SetTrackedProperties(result, location, tags);
        }

        // Preserve the published factory argument order and optional defaults.
        /// <summary> Creates an Azure PowerShell script for mocking. </summary>
        /// <param name="id"> The resource identifier. </param>
        /// <param name="name"> The resource name. </param>
        /// <param name="resourceType"> The resource type. </param>
        /// <param name="systemData"> The resource metadata. </param>
        /// <param name="identity"> The managed identity. </param>
        /// <param name="location"> The deployment script location. </param>
        /// <param name="tags"> The resource tags. </param>
        /// <param name="containerSettings"> The container settings. </param>
        /// <param name="storageAccountSettings"> The storage settings. </param>
        /// <param name="cleanupPreference"> The cleanup preference. </param>
        /// <param name="provisioningState"> The provisioning state. </param>
        /// <param name="status"> The execution status. </param>
        /// <param name="outputs"> The script outputs. </param>
        /// <param name="primaryScriptUri"> The script URI. </param>
        /// <param name="supportingScriptUris"> Supporting script URIs. </param>
        /// <param name="scriptContent"> The script body. </param>
        /// <param name="arguments"> The script arguments. </param>
        /// <param name="environmentVariables"> The environment variables. </param>
        /// <param name="forceUpdateTag"> The update tag. </param>
        /// <param name="retentionInterval"> The retention interval. </param>
        /// <param name="timeout"> The execution timeout. </param>
        /// <param name="azPowerShellVersion"> The Azure PowerShell version. </param>
        /// <returns> An Azure PowerShell script model. </returns>
        public static AzurePowerShellScript AzurePowerShellScript(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, ArmDeploymentScriptManagedIdentity identity = default, AzureLocation location = default, IDictionary<string, string> tags = default, ScriptContainerConfiguration containerSettings = default, ScriptStorageConfiguration storageAccountSettings = default, ScriptCleanupOptions? cleanupPreference = default, ScriptProvisioningState? provisioningState = default, ScriptStatus status = default, BinaryData outputs = default, Uri primaryScriptUri = default, IEnumerable<Uri> supportingScriptUris = default, string scriptContent = default, string arguments = default, IEnumerable<ScriptEnvironmentVariable> environmentVariables = default, string forceUpdateTag = default, TimeSpan retentionInterval = default, TimeSpan? timeout = default, string azPowerShellVersion = default)
        {
            var result = AzurePowerShellScript(id, name, resourceType, systemData, identity, primaryScriptUri, supportingScriptUris, scriptContent, arguments, environmentVariables, forceUpdateTag, retentionInterval, timeout, containerSettings, storageAccountSettings, cleanupPreference, provisioningState, status, outputs, azPowerShellVersion);
            return SetTrackedProperties(result, location, tags);
        }

        private static T SetTrackedProperties<T>(T model, AzureLocation location, IDictionary<string, string> tags) where T : ArmDeploymentScriptData
        {
            model.Location = location;
            if (tags != null)
                foreach (var tag in tags)
                    model.Tags.Add(tag);
            return model;
        }
    }
}
