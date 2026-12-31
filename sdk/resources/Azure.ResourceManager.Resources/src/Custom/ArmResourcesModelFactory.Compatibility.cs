// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;
using Azure.Core;
using Azure.ResourceManager.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Resources.Models
{
    // Reordered overloads share the published parameter names and make existing named calls ambiguous.
    [CodeGenSuppress(nameof(ArmDeploymentScriptData), typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData),
        typeof(string), typeof(ArmDeploymentScriptManagedIdentity), typeof(IDictionary<string, string>), typeof(AzureLocation))]
    [CodeGenSuppress(nameof(AzureCliScript), typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData),
        typeof(ArmDeploymentScriptManagedIdentity), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(Uri), typeof(IEnumerable<Uri>),
        typeof(string), typeof(string), typeof(IEnumerable<ScriptEnvironmentVariable>), typeof(string), typeof(TimeSpan), typeof(TimeSpan?),
        typeof(ScriptContainerConfiguration), typeof(ScriptStorageConfiguration), typeof(ScriptCleanupOptions?), typeof(ScriptProvisioningState?),
        typeof(ScriptStatus), typeof(BinaryData), typeof(string))]
    [CodeGenSuppress(nameof(AzurePowerShellScript), typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData),
        typeof(ArmDeploymentScriptManagedIdentity), typeof(IDictionary<string, string>), typeof(AzureLocation), typeof(Uri), typeof(IEnumerable<Uri>),
        typeof(string), typeof(string), typeof(IEnumerable<ScriptEnvironmentVariable>), typeof(string), typeof(TimeSpan), typeof(TimeSpan?),
        typeof(ScriptContainerConfiguration), typeof(ScriptStorageConfiguration), typeof(ScriptCleanupOptions?), typeof(ScriptProvisioningState?),
        typeof(ScriptStatus), typeof(BinaryData), typeof(string))]
    public static partial class ArmResourcesModelFactory
    {
        // Preserve the published factory argument order and optional defaults.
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
            return new ArmDeploymentScriptData(id, name, resourceType, systemData, kind is null ? default : new ScriptType(kind), identity, tags ?? new ChangeTrackingDictionary<string, string>(), location, default);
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
            var properties = new AzureCliScriptProperties(
                primaryScriptUri, supportingScriptUris?.ToList() ?? new List<Uri>(), scriptContent, arguments,
                environmentVariables?.ToList() ?? new List<ScriptEnvironmentVariable>(), forceUpdateTag, retentionInterval,
                timeout, containerSettings, storageAccountSettings, cleanupPreference, provisioningState, status, outputs,
                additionalBinaryDataProperties: default, azCliVersion: azCliVersion);
            return new AzureCliScript(id, name, resourceType, systemData, ScriptType.AzureCLI, identity,
                tags ?? new ChangeTrackingDictionary<string, string>(), location, additionalBinaryDataProperties: default, properties: properties);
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
            var properties = new AzurePowerShellScriptProperties(
                primaryScriptUri, supportingScriptUris?.ToList() ?? new List<Uri>(), scriptContent, arguments,
                environmentVariables?.ToList() ?? new List<ScriptEnvironmentVariable>(), forceUpdateTag, retentionInterval,
                timeout, containerSettings, storageAccountSettings, cleanupPreference, provisioningState, status, outputs,
                additionalBinaryDataProperties: default, azPowerShellVersion: azPowerShellVersion);
            return new AzurePowerShellScript(id, name, resourceType, systemData, ScriptType.AzurePowerShell, identity,
                tags ?? new ChangeTrackingDictionary<string, string>(), location, additionalBinaryDataProperties: default, properties: properties);
        }
    }
}
