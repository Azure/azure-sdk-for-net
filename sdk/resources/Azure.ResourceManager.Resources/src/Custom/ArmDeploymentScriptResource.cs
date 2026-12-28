// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using Azure.Core;

namespace Azure.ResourceManager.Resources
{
    public partial class ArmDeploymentScriptResource
    {
        // The singleton log resource has no generated collection. Keep its pageable API on the parent.
        /// <summary> Gets deployment script logs for this deployment script. </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual Pageable<ScriptLogResource> GetLogs(CancellationToken cancellationToken = default)
        {
            return GeneratorPageableHelpers.CreatePageable(
                _ => _deploymentScriptsRestClient.CreateGetLogsRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Name, null),
                null,
                element => new ScriptLogResource(Client, ScriptLogData.DeserializeScriptLogData(element, ModelSerializationExtensions.WireOptions)),
                _deploymentScriptsClientDiagnostics,
                Pipeline,
                "ArmDeploymentScriptResource.GetLogs",
                "value",
                null,
                cancellationToken);
        }

        /// <summary> Gets deployment script logs for this deployment script. </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual AsyncPageable<ScriptLogResource> GetLogsAsync(CancellationToken cancellationToken = default)
        {
            return GeneratorPageableHelpers.CreateAsyncPageable(
                _ => _deploymentScriptsRestClient.CreateGetLogsRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Name, null),
                null,
                element => new ScriptLogResource(Client, ScriptLogData.DeserializeScriptLogData(element, ModelSerializationExtensions.WireOptions)),
                _deploymentScriptsClientDiagnostics,
                Pipeline,
                "ArmDeploymentScriptResource.GetLogs",
                "value",
                null,
                cancellationToken);
        }
    }
}
