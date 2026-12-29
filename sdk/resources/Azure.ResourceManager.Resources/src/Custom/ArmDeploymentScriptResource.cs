// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Resources
{
    // The existing delete operation sends Accept even though the TypeSpec response has no body.
    [CodeGenSuppress("Delete", typeof(WaitUntil), typeof(CancellationToken))]
    [CodeGenSuppress("DeleteAsync", typeof(WaitUntil), typeof(CancellationToken))]
    public partial class ArmDeploymentScriptResource
    {
        /// <summary> Deletes this deployment script. </summary>
        /// <param name="waitUntil"> Whether to wait until the operation completes. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual async Task<ArmOperation> DeleteAsync(WaitUntil waitUntil, CancellationToken cancellationToken = default)
        {
            using DiagnosticScope scope = _deploymentScriptsClientDiagnostics.CreateScope("ArmDeploymentScriptResource.Delete");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _deploymentScriptsRestClient.CreateDeleteRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Name, context);
                message.Request.Headers.Add("Accept", "application/json");
                Response response = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                RequestUriBuilder uri = message.Request.Uri;
                RehydrationToken token = NextLinkOperationImplementation.GetRehydrationToken(RequestMethod.Delete, uri.ToUri(), uri.ToString(), "None", null, OperationFinalStateVia.OriginalUri.ToString());
                var operation = new ResourcesArmOperation(response, token);
                if (waitUntil == WaitUntil.Completed)
                    await operation.WaitForCompletionResponseAsync(cancellationToken).ConfigureAwait(false);
                return operation;
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Deletes this deployment script. </summary>
        /// <param name="waitUntil"> Whether to wait until the operation completes. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual ArmOperation Delete(WaitUntil waitUntil, CancellationToken cancellationToken = default)
        {
            using DiagnosticScope scope = _deploymentScriptsClientDiagnostics.CreateScope("ArmDeploymentScriptResource.Delete");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _deploymentScriptsRestClient.CreateDeleteRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Name, context);
                message.Request.Headers.Add("Accept", "application/json");
                Response response = Pipeline.ProcessMessage(message, context);
                RequestUriBuilder uri = message.Request.Uri;
                RehydrationToken token = NextLinkOperationImplementation.GetRehydrationToken(RequestMethod.Delete, uri.ToUri(), uri.ToString(), "None", null, OperationFinalStateVia.OriginalUri.ToString());
                var operation = new ResourcesArmOperation(response, token);
                if (waitUntil == WaitUntil.Completed)
                    operation.WaitForCompletionResponse(cancellationToken);
                return operation;
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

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
