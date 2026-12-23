// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager.DataTransfer.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.DataTransfer
{
    // The emitter maps optional anonymous @bodyRoot inputs to required wrappers without body-location metadata,
    // so the generated methods discard supplied filters and send null request content. Serialize the actual
    // optional bodies until https://github.com/Azure/azure-sdk-for-net/issues/65634 is fixed.
    [CodeGenSuppress("GetFlowsByConnectionAsync", typeof(ListParameterBody), typeof(CancellationToken))]
    [CodeGenSuppress("GetFlowsByConnection", typeof(ListParameterBody), typeof(CancellationToken))]
    [CodeGenSuppress("GetTransferFlowsAsync", typeof(ListTransferFlowsParameterBody), typeof(CancellationToken))]
    [CodeGenSuppress("GetTransferFlows", typeof(ListTransferFlowsParameterBody), typeof(CancellationToken))]
    public partial class DataTransferPipelineResource
    {
        /// <summary>
        /// Lists all Flows associated with the specified Pipeline.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.AzureDataTransfer/pipelines/{pipelineName}/listFlows. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> Pipelines_List. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-06-29-preview. </description>
        /// </item>
        /// <item>
        /// <term> Resource. </term>
        /// <description> <see cref="DataTransferPipelineResource"/>. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="connections"> Optional list of connection resource IDs to filter flows by. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual async Task<Response<PipelineFlowsResult>> GetFlowsByConnectionAsync(IEnumerable<ResourceIdentifier> connections = null, CancellationToken cancellationToken = default)
        {
            using DiagnosticScope scope = _pipelinesClientDiagnostics.CreateScope("DataTransferPipelineResource.GetFlowsByConnection");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext
                {
                    CancellationToken = cancellationToken
                };
                RequestContent content = CreateConnectionIdListContent(connections);
                HttpMessage message = _pipelinesRestClient.CreateGetFlowsByConnectionRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Name, content, context);
                Response result = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                Response<PipelineFlowsResult> response = Response.FromValue(PipelineFlowsResult.FromResponse(result), result);
                if (response.Value == null)
                {
                    throw new RequestFailedException(response.GetRawResponse());
                }
                return response;
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary>
        /// Lists all Flows associated with the specified Pipeline.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.AzureDataTransfer/pipelines/{pipelineName}/listFlows. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> Pipelines_List. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-06-29-preview. </description>
        /// </item>
        /// <item>
        /// <term> Resource. </term>
        /// <description> <see cref="DataTransferPipelineResource"/>. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="connections"> Optional list of connection resource IDs to filter flows by. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual Response<PipelineFlowsResult> GetFlowsByConnection(IEnumerable<ResourceIdentifier> connections = null, CancellationToken cancellationToken = default)
        {
            using DiagnosticScope scope = _pipelinesClientDiagnostics.CreateScope("DataTransferPipelineResource.GetFlowsByConnection");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext
                {
                    CancellationToken = cancellationToken
                };
                RequestContent content = CreateConnectionIdListContent(connections);
                HttpMessage message = _pipelinesRestClient.CreateGetFlowsByConnectionRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Name, content, context);
                Response result = Pipeline.ProcessMessage(message, context);
                Response<PipelineFlowsResult> response = Response.FromValue(PipelineFlowsResult.FromResponse(result), result);
                if (response.Value == null)
                {
                    throw new RequestFailedException(response.GetRawResponse());
                }
                return response;
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary>
        /// Lists the storage and messaging transfer flows that use the specified Pipeline, across all subscriptions and tenants that use it. This is the pipeline approver view; it differs from the subscription and resource group list operations, which only return the caller's own transfer flows. Results do not cross clouds; the remote side of each flow is referenced only through remoteTransferFlowResourceId.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.AzureDataTransfer/pipelines/{pipelineName}/listTransferFlows. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> Pipelines_ListTransferFlows. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-06-29-preview. </description>
        /// </item>
        /// <item>
        /// <term> Resource. </term>
        /// <description> <see cref="DataTransferPipelineResource"/>. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="filter"> Optional filter applied to the storage and messaging transfer flows returned. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="TransferFlowSummary"/> that may take multiple service requests to iterate over. </returns>
        public virtual AsyncPageable<TransferFlowSummary> GetTransferFlowsAsync(TransferFlowFilter filter = null, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            RequestContent content = filter != null
                ? ListTransferFlowsByPipelineRequestBody.ToRequestContent(new ListTransferFlowsByPipelineRequestBody { Flows = filter })
                : null;
            return new Pipelines.GetTransferFlowsAsyncCollectionResultOfT(
                _pipelinesRestClient,
                Guid.Parse(Id.SubscriptionId),
                Id.ResourceGroupName,
                Id.Name,
                content,
                context,
                "DataTransferPipelineResource.GetTransferFlows");
        }

        /// <summary>
        /// Lists the storage and messaging transfer flows that use the specified Pipeline, across all subscriptions and tenants that use it. This is the pipeline approver view; it differs from the subscription and resource group list operations, which only return the caller's own transfer flows. Results do not cross clouds; the remote side of each flow is referenced only through remoteTransferFlowResourceId.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.AzureDataTransfer/pipelines/{pipelineName}/listTransferFlows. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> Pipelines_ListTransferFlows. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-06-29-preview. </description>
        /// </item>
        /// <item>
        /// <term> Resource. </term>
        /// <description> <see cref="DataTransferPipelineResource"/>. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="filter"> Optional filter applied to the storage and messaging transfer flows returned. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="TransferFlowSummary"/> that may take multiple service requests to iterate over. </returns>
        public virtual Pageable<TransferFlowSummary> GetTransferFlows(TransferFlowFilter filter = null, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            RequestContent content = filter != null
                ? ListTransferFlowsByPipelineRequestBody.ToRequestContent(new ListTransferFlowsByPipelineRequestBody { Flows = filter })
                : null;
            return new Pipelines.GetTransferFlowsCollectionResultOfT(
                _pipelinesRestClient,
                Guid.Parse(Id.SubscriptionId),
                Id.ResourceGroupName,
                Id.Name,
                content,
                context,
                "DataTransferPipelineResource.GetTransferFlows");
        }

        private static RequestContent CreateConnectionIdListContent(IEnumerable<ResourceIdentifier> connections)
        {
            if (connections == null)
            {
                return null;
            }

            ConnectionIdList connectionIds = new ConnectionIdList();
            foreach (ResourceIdentifier connection in connections)
            {
                connectionIds.Value.Add(connection);
            }
            return ConnectionIdList.ToRequestContent(connectionIds);
        }
    }
}
