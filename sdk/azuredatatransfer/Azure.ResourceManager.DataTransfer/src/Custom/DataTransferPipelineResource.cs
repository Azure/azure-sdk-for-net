// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager.DataTransfer.Models;
using Azure.ResourceManager.Resources;
using Azure.ResourceManager.Resources.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.DataTransfer
{
    // Workaround for https://github.com/Azure/azure-sdk-for-net/issues/65634 (anonymous @bodyRoot action serialization)
    // and https://github.com/Azure/azure-sdk-for-net/issues/65635 (typed LRO Update + tag helpers).
    [CodeGenSuppress("GetFlowsByConnectionAsync", typeof(ListParameterBody), typeof(CancellationToken))]
    [CodeGenSuppress("GetFlowsByConnection", typeof(ListParameterBody), typeof(CancellationToken))]
    [CodeGenSuppress("GetTransferFlowsAsync", typeof(ListTransferFlowsParameterBody), typeof(CancellationToken))]
    [CodeGenSuppress("GetTransferFlows", typeof(ListTransferFlowsParameterBody), typeof(CancellationToken))]
    [CodeGenSuppress("UpdateAsync", typeof(WaitUntil), typeof(DataTransferPipelinePatch), typeof(CancellationToken))]
    [CodeGenSuppress("Update", typeof(WaitUntil), typeof(DataTransferPipelinePatch), typeof(CancellationToken))]
    public partial class DataTransferPipelineResource
    {
        /// <summary>
        /// Applies partial updates to an existing Pipeline resource. This operation supports patch semantics and returns the updated Pipeline.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.AzureDataTransfer/pipelines/{pipelineName}. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> Pipelines_Update. </description>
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
        /// <param name="waitUntil"> <see cref="WaitUntil.Completed"/> if the method should wait to return until the long-running operation has completed on the service; <see cref="WaitUntil.Started"/> if it should return after starting the operation. For more information on long-running operations, please see <see href="https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/Azure.Core/samples/LongRunningOperations.md"> Azure.Core Long-Running Operation samples</see>. </param>
        /// <param name="patch"> The request body containing the updated Pipeline properties. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="patch"/> is null. </exception>
        public virtual async Task<ArmOperation<DataTransferPipelineResource>> UpdateAsync(WaitUntil waitUntil, DataTransferPipelinePatch patch, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(patch, nameof(patch));

            using DiagnosticScope scope = _pipelinesClientDiagnostics.CreateScope("DataTransferPipelineResource.Update");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext
                {
                    CancellationToken = cancellationToken
                };
                HttpMessage message = _pipelinesRestClient.CreateUpdateRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Name, DataTransferPipelinePatch.ToRequestContent(patch), context);
                Response response = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                DataTransferArmOperation<DataTransferPipelineResource> operation = new DataTransferArmOperation<DataTransferPipelineResource>(
                    new DataTransferPipelineResourceOperationSource(Client),
                    _pipelinesClientDiagnostics,
                    Pipeline,
                    message.Request,
                    response,
                    OperationFinalStateVia.Location);
                if (waitUntil == WaitUntil.Completed)
                {
                    await operation.WaitForCompletionAsync(cancellationToken).ConfigureAwait(false);
                }
                return operation;
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary>
        /// Applies partial updates to an existing Pipeline resource. This operation supports patch semantics and returns the updated Pipeline.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.AzureDataTransfer/pipelines/{pipelineName}. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> Pipelines_Update. </description>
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
        /// <param name="waitUntil"> <see cref="WaitUntil.Completed"/> if the method should wait to return until the long-running operation has completed on the service; <see cref="WaitUntil.Started"/> if it should return after starting the operation. For more information on long-running operations, please see <see href="https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/Azure.Core/samples/LongRunningOperations.md"> Azure.Core Long-Running Operation samples</see>. </param>
        /// <param name="patch"> The request body containing the updated Pipeline properties. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="patch"/> is null. </exception>
        public virtual ArmOperation<DataTransferPipelineResource> Update(WaitUntil waitUntil, DataTransferPipelinePatch patch, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(patch, nameof(patch));

            using DiagnosticScope scope = _pipelinesClientDiagnostics.CreateScope("DataTransferPipelineResource.Update");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext
                {
                    CancellationToken = cancellationToken
                };
                HttpMessage message = _pipelinesRestClient.CreateUpdateRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Name, DataTransferPipelinePatch.ToRequestContent(patch), context);
                Response response = Pipeline.ProcessMessage(message, context);
                DataTransferArmOperation<DataTransferPipelineResource> operation = new DataTransferArmOperation<DataTransferPipelineResource>(
                    new DataTransferPipelineResourceOperationSource(Client),
                    _pipelinesClientDiagnostics,
                    Pipeline,
                    message.Request,
                    response,
                    OperationFinalStateVia.Location);
                if (waitUntil == WaitUntil.Completed)
                {
                    operation.WaitForCompletion(cancellationToken);
                }
                return operation;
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

        /// <summary> Add a tag to the current resource. </summary>
        /// <param name="key"> The key for the tag. </param>
        /// <param name="value"> The value for the tag. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="key"/> or <paramref name="value"/> is null. </exception>
        public virtual async Task<Response<DataTransferPipelineResource>> AddTagAsync(string key, string value, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(key, nameof(key));
            Argument.AssertNotNull(value, nameof(value));

            using DiagnosticScope scope = _pipelinesClientDiagnostics.CreateScope("DataTransferPipelineResource.AddTag");
            scope.Start();
            try
            {
                if (await CanUseTagResourceAsync(cancellationToken).ConfigureAwait(false))
                {
                    Response<TagResource> originalTags = await GetTagResource().GetAsync(cancellationToken).ConfigureAwait(false);
                    originalTags.Value.Data.TagValues[key] = value;
                    await GetTagResource().CreateOrUpdateAsync(WaitUntil.Completed, originalTags.Value.Data, cancellationToken).ConfigureAwait(false);
                    RequestContext context = new RequestContext
                    {
                        CancellationToken = cancellationToken
                    };
                    HttpMessage message = _pipelinesRestClient.CreateGetRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Name, context);
                    Response result = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                    Response<DataTransferPipelineData> response = Response.FromValue(DataTransferPipelineData.FromResponse(result), result);
                    return Response.FromValue(new DataTransferPipelineResource(Client, response.Value), response.GetRawResponse());
                }
                else
                {
                    DataTransferPipelineData current = (await GetAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).Value.Data;
                    DataTransferPipelinePatch patch = new DataTransferPipelinePatch();
                    foreach (KeyValuePair<string, string> tag in current.Tags)
                    {
                        patch.Tags.Add(tag);
                    }
                    patch.Tags[key] = value;
                    ArmOperation<DataTransferPipelineResource> result = await UpdateAsync(WaitUntil.Completed, patch, cancellationToken: cancellationToken).ConfigureAwait(false);
                    return Response.FromValue(result.Value, result.GetRawResponse());
                }
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Add a tag to the current resource. </summary>
        /// <param name="key"> The key for the tag. </param>
        /// <param name="value"> The value for the tag. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="key"/> or <paramref name="value"/> is null. </exception>
        public virtual Response<DataTransferPipelineResource> AddTag(string key, string value, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(key, nameof(key));
            Argument.AssertNotNull(value, nameof(value));

            using DiagnosticScope scope = _pipelinesClientDiagnostics.CreateScope("DataTransferPipelineResource.AddTag");
            scope.Start();
            try
            {
                if (CanUseTagResource(cancellationToken))
                {
                    Response<TagResource> originalTags = GetTagResource().Get(cancellationToken);
                    originalTags.Value.Data.TagValues[key] = value;
                    GetTagResource().CreateOrUpdate(WaitUntil.Completed, originalTags.Value.Data, cancellationToken);
                    RequestContext context = new RequestContext
                    {
                        CancellationToken = cancellationToken
                    };
                    HttpMessage message = _pipelinesRestClient.CreateGetRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Name, context);
                    Response result = Pipeline.ProcessMessage(message, context);
                    Response<DataTransferPipelineData> response = Response.FromValue(DataTransferPipelineData.FromResponse(result), result);
                    return Response.FromValue(new DataTransferPipelineResource(Client, response.Value), response.GetRawResponse());
                }
                else
                {
                    DataTransferPipelineData current = Get(cancellationToken: cancellationToken).Value.Data;
                    DataTransferPipelinePatch patch = new DataTransferPipelinePatch();
                    foreach (KeyValuePair<string, string> tag in current.Tags)
                    {
                        patch.Tags.Add(tag);
                    }
                    patch.Tags[key] = value;
                    ArmOperation<DataTransferPipelineResource> result = Update(WaitUntil.Completed, patch, cancellationToken: cancellationToken);
                    return Response.FromValue(result.Value, result.GetRawResponse());
                }
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Replace the tags on the resource with the given set. </summary>
        /// <param name="tags"> The tags to set on the resource. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="tags"/> is null. </exception>
        public virtual async Task<Response<DataTransferPipelineResource>> SetTagsAsync(IDictionary<string, string> tags, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(tags, nameof(tags));

            using DiagnosticScope scope = _pipelinesClientDiagnostics.CreateScope("DataTransferPipelineResource.SetTags");
            scope.Start();
            try
            {
                if (await CanUseTagResourceAsync(cancellationToken).ConfigureAwait(false))
                {
                    TagResourceData tagData = new TagResourceData(new Tag());
                    tagData.TagValues.ReplaceWith(tags);
                    await GetTagResource().CreateOrUpdateAsync(WaitUntil.Completed, tagData, cancellationToken).ConfigureAwait(false);
                    RequestContext context = new RequestContext
                    {
                        CancellationToken = cancellationToken
                    };
                    HttpMessage message = _pipelinesRestClient.CreateGetRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Name, context);
                    Response result = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                    Response<DataTransferPipelineData> response = Response.FromValue(DataTransferPipelineData.FromResponse(result), result);
                    return Response.FromValue(new DataTransferPipelineResource(Client, response.Value), response.GetRawResponse());
                }
                else
                {
                    DataTransferPipelineData current = (await GetAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).Value.Data;
                    DataTransferPipelinePatch patch = new DataTransferPipelinePatch();
                    patch.Tags.ReplaceWith(tags);
                    ArmOperation<DataTransferPipelineResource> result = await UpdateAsync(WaitUntil.Completed, patch, cancellationToken: cancellationToken).ConfigureAwait(false);
                    return Response.FromValue(result.Value, result.GetRawResponse());
                }
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Replace the tags on the resource with the given set. </summary>
        /// <param name="tags"> The tags to set on the resource. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="tags"/> is null. </exception>
        public virtual Response<DataTransferPipelineResource> SetTags(IDictionary<string, string> tags, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(tags, nameof(tags));

            using DiagnosticScope scope = _pipelinesClientDiagnostics.CreateScope("DataTransferPipelineResource.SetTags");
            scope.Start();
            try
            {
                if (CanUseTagResource(cancellationToken))
                {
                    TagResourceData tagData = new TagResourceData(new Tag());
                    tagData.TagValues.ReplaceWith(tags);
                    GetTagResource().CreateOrUpdate(WaitUntil.Completed, tagData, cancellationToken);
                    RequestContext context = new RequestContext
                    {
                        CancellationToken = cancellationToken
                    };
                    HttpMessage message = _pipelinesRestClient.CreateGetRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Name, context);
                    Response result = Pipeline.ProcessMessage(message, context);
                    Response<DataTransferPipelineData> response = Response.FromValue(DataTransferPipelineData.FromResponse(result), result);
                    return Response.FromValue(new DataTransferPipelineResource(Client, response.Value), response.GetRawResponse());
                }
                else
                {
                    DataTransferPipelineData current = Get(cancellationToken: cancellationToken).Value.Data;
                    DataTransferPipelinePatch patch = new DataTransferPipelinePatch();
                    patch.Tags.ReplaceWith(tags);
                    ArmOperation<DataTransferPipelineResource> result = Update(WaitUntil.Completed, patch, cancellationToken: cancellationToken);
                    return Response.FromValue(result.Value, result.GetRawResponse());
                }
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Removes a tag by key from the resource. </summary>
        /// <param name="key"> The key for the tag. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="key"/> is null. </exception>
        public virtual async Task<Response<DataTransferPipelineResource>> RemoveTagAsync(string key, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(key, nameof(key));

            using DiagnosticScope scope = _pipelinesClientDiagnostics.CreateScope("DataTransferPipelineResource.RemoveTag");
            scope.Start();
            try
            {
                if (await CanUseTagResourceAsync(cancellationToken).ConfigureAwait(false))
                {
                    Response<TagResource> originalTags = await GetTagResource().GetAsync(cancellationToken).ConfigureAwait(false);
                    originalTags.Value.Data.TagValues.Remove(key);
                    await GetTagResource().CreateOrUpdateAsync(WaitUntil.Completed, originalTags.Value.Data, cancellationToken).ConfigureAwait(false);
                    RequestContext context = new RequestContext
                    {
                        CancellationToken = cancellationToken
                    };
                    HttpMessage message = _pipelinesRestClient.CreateGetRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Name, context);
                    Response result = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                    Response<DataTransferPipelineData> response = Response.FromValue(DataTransferPipelineData.FromResponse(result), result);
                    return Response.FromValue(new DataTransferPipelineResource(Client, response.Value), response.GetRawResponse());
                }
                else
                {
                    DataTransferPipelineData current = (await GetAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).Value.Data;
                    DataTransferPipelinePatch patch = new DataTransferPipelinePatch();
                    foreach (KeyValuePair<string, string> tag in current.Tags)
                    {
                        patch.Tags.Add(tag);
                    }
                    patch.Tags.Remove(key);
                    ArmOperation<DataTransferPipelineResource> result = await UpdateAsync(WaitUntil.Completed, patch, cancellationToken: cancellationToken).ConfigureAwait(false);
                    return Response.FromValue(result.Value, result.GetRawResponse());
                }
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Removes a tag by key from the resource. </summary>
        /// <param name="key"> The key for the tag. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="key"/> is null. </exception>
        public virtual Response<DataTransferPipelineResource> RemoveTag(string key, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(key, nameof(key));

            using DiagnosticScope scope = _pipelinesClientDiagnostics.CreateScope("DataTransferPipelineResource.RemoveTag");
            scope.Start();
            try
            {
                if (CanUseTagResource(cancellationToken))
                {
                    Response<TagResource> originalTags = GetTagResource().Get(cancellationToken);
                    originalTags.Value.Data.TagValues.Remove(key);
                    GetTagResource().CreateOrUpdate(WaitUntil.Completed, originalTags.Value.Data, cancellationToken);
                    RequestContext context = new RequestContext
                    {
                        CancellationToken = cancellationToken
                    };
                    HttpMessage message = _pipelinesRestClient.CreateGetRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Name, context);
                    Response result = Pipeline.ProcessMessage(message, context);
                    Response<DataTransferPipelineData> response = Response.FromValue(DataTransferPipelineData.FromResponse(result), result);
                    return Response.FromValue(new DataTransferPipelineResource(Client, response.Value), response.GetRawResponse());
                }
                else
                {
                    DataTransferPipelineData current = Get(cancellationToken: cancellationToken).Value.Data;
                    DataTransferPipelinePatch patch = new DataTransferPipelinePatch();
                    foreach (KeyValuePair<string, string> tag in current.Tags)
                    {
                        patch.Tags.Add(tag);
                    }
                    patch.Tags.Remove(key);
                    ArmOperation<DataTransferPipelineResource> result = Update(WaitUntil.Completed, patch, cancellationToken: cancellationToken);
                    return Response.FromValue(result.Value, result.GetRawResponse());
                }
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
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
