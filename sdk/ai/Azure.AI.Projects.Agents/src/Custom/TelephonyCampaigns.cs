// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using Microsoft.Extensions.Options;

namespace Azure.AI.Projects.Agents;

[Experimental("AAIP001")]
[CodeGenSuppress("GetAll", typeof(string), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(string), typeof(RequestOptions))]
[CodeGenSuppress("GetAllAsync", typeof(string), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(string), typeof(RequestOptions))]
[CodeGenSuppress("GetValidationErrors", typeof(string), typeof(string), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(RequestOptions))]
[CodeGenSuppress("GetValidationErrorsAsync", typeof(string), typeof(string), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(RequestOptions))]
public partial class TelephonyCampaigns
{
    /// <summary> Lists the Agent's Campaigns without inline recipients. Filters are live views, not snapshots. </summary>
    /// <param name="agentName"> Owning Agent; never overridden in recipient inputs. </param>
    /// <param name="limit">
    /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the
    /// default is 20.
    /// </param>
    /// <param name="order">
    /// Sort order by the `created_at` timestamp of the objects. `asc` for ascending order and`desc`
    /// for descending order.
    /// </param>
    /// <param name="after"> Opaque last_id bound to scope/filters/order; error cursors also bind instance/round/snapshot and survive cancel, not replacement. Exclusive with before; invalid tokens return 400 invalid_cursor. </param>
    /// <param name="before"> Opaque first_id for backward paging with unchanged scope/filters/order; exclusive with after. </param>
    /// <param name="status"> Filter by Campaign business state. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual CollectionResult<TelephonyCampaign> GetAll(string agentName, int? limit = default, AgentListOrder? order = default, string after = default, string before = default, TelephonyCampaignStatus? status = default, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        return new InternalOpenAICollectionResultOfT<TelephonyCampaign>(
            Pipeline,
            messageGenerator: (localCollectionOptions, localRequestOptions)
                => CreateGetAllRequest(
                    agentName: localCollectionOptions.Filters[0],
                    limit: localCollectionOptions.Limit,
                    order: localCollectionOptions.Order,
                    after: localCollectionOptions.AfterId,
                    before: localCollectionOptions.BeforeId,
                    status: localCollectionOptions.Filters.Count > 1 ? localCollectionOptions.Filters[1] : null,
                    options: localRequestOptions),
            dataItemDeserializer: (e, o) => CustomSerializationHelpers.DeserializeProjectOpenAIType<TelephonyCampaign>(e, o),
            new InternalOpenAICollectionResultOptions(limit, order?.ToString(), after, before, filters: [agentName, status?.ToString()]) { UseBeforeAsContinuation = true },
            cancellationToken.ToRequestOptions());
    }

    /// <summary> Lists the Agent's Campaigns without inline recipients. Filters are live views, not snapshots. </summary>
    /// <param name="agentName"> Owning Agent; never overridden in recipient inputs. </param>
    /// <param name="limit">
    /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the
    /// default is 20.
    /// </param>
    /// <param name="order">
    /// Sort order by the `created_at` timestamp of the objects. `asc` for ascending order and`desc`
    /// for descending order.
    /// </param>
    /// <param name="after"> Opaque last_id bound to scope/filters/order; error cursors also bind instance/round/snapshot and survive cancel, not replacement. Exclusive with before; invalid tokens return 400 invalid_cursor. </param>
    /// <param name="before"> Opaque first_id for backward paging with unchanged scope/filters/order; exclusive with after. </param>
    /// <param name="status"> Filter by Campaign business state. </param>
    /// <param name="options"> The request options. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual CollectionResult<ClientResult> GetAll(string agentName, int? limit = default, string order = default, string after = default, string before = default, TelephonyCampaignStatus? status = default, RequestOptions options = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        return new InternalOpenAICollectionResultOfT<ClientResult>(
            Pipeline,
            messageGenerator: (localCollectionOptions, localRequestOptions)
                => CreateGetAllRequest(
                    agentName: localCollectionOptions.Filters[0],
                    limit: localCollectionOptions.Limit,
                    order: localCollectionOptions.Order,
                    after: localCollectionOptions.AfterId,
                    before: localCollectionOptions.BeforeId,
                    status: localCollectionOptions.Filters.Count > 1 ? localCollectionOptions.Filters[1] : null,
                    options: localRequestOptions),
            pageDeserializer: InternalOpenAIPaginatedListResultOfT<ClientResult>.DeserializeRawPage,
            new InternalOpenAICollectionResultOptions(limit, order, after, before, filters: [agentName, status?.ToString()]) { UseBeforeAsContinuation = true },
            options);
    }

    /// <summary> Lists the Agent's Campaigns without inline recipients. Filters are live views, not snapshots. </summary>
    /// <param name="agentName"> Owning Agent; never overridden in recipient inputs. </param>
    /// <param name="limit">
    /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the
    /// default is 20.
    /// </param>
    /// <param name="order">
    /// Sort order by the `created_at` timestamp of the objects. `asc` for ascending order and`desc`
    /// for descending order.
    /// </param>
    /// <param name="after"> Opaque last_id bound to scope/filters/order; error cursors also bind instance/round/snapshot and survive cancel, not replacement. Exclusive with before; invalid tokens return 400 invalid_cursor. </param>
    /// <param name="before"> Opaque first_id for backward paging with unchanged scope/filters/order; exclusive with after. </param>
    /// <param name="status"> Filter by Campaign business state. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual AsyncCollectionResult<TelephonyCampaign> GetAllAsync(string agentName, int? limit = default, AgentListOrder? order = default, string after = default, string before = default, TelephonyCampaignStatus? status = default, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        return new InternalOpenAIAsyncCollectionResultOfT<TelephonyCampaign>(
            Pipeline,
            messageGenerator: (localCollectionOptions, localRequestOptions)
                => CreateGetAllRequest(
                    agentName: localCollectionOptions.Filters[0],
                    limit: localCollectionOptions.Limit,
                    order: localCollectionOptions.Order,
                    after: localCollectionOptions.AfterId,
                    before: localCollectionOptions.BeforeId,
                    status: localCollectionOptions.Filters.Count > 1 ? localCollectionOptions.Filters[1] : null,
                    options: localRequestOptions),
            dataItemDeserializer: (e, o) => CustomSerializationHelpers.DeserializeProjectOpenAIType<TelephonyCampaign>(e, o),
            new InternalOpenAICollectionResultOptions(limit, order?.ToString(), after, before, filters: [agentName, status?.ToString()]) { UseBeforeAsContinuation = true },
            cancellationToken.ToRequestOptions());
    }

    /// <summary> Lists the Agent's Campaigns without inline recipients. Filters are live views, not snapshots. </summary>
    /// <param name="agentName"> Owning Agent; never overridden in recipient inputs. </param>
    /// <param name="limit">
    /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the
    /// default is 20.
    /// </param>
    /// <param name="order">
    /// Sort order by the `created_at` timestamp of the objects. `asc` for ascending order and`desc`
    /// for descending order.
    /// </param>
    /// <param name="after"> Opaque last_id bound to scope/filters/order; error cursors also bind instance/round/snapshot and survive cancel, not replacement. Exclusive with before; invalid tokens return 400 invalid_cursor. </param>
    /// <param name="before"> Opaque first_id for backward paging with unchanged scope/filters/order; exclusive with after. </param>
    /// <param name="status"> Filter by Campaign business state. </param>
    /// <param name="options"> The reqiuest options. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual AsyncCollectionResult<ClientResult> GetAllAsync(string agentName, int? limit = default, string order = default, string after = default, string before = default, TelephonyCampaignStatus? status = default, RequestOptions options = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        return new InternalOpenAIAsyncCollectionResultOfT<ClientResult>(
            Pipeline,
            messageGenerator: (localCollectionOptions, localRequestOptions)
                => CreateGetAllRequest(
                    agentName: localCollectionOptions.Filters[0],
                    limit: localCollectionOptions.Limit,
                    order: localCollectionOptions.Order,
                    after: localCollectionOptions.AfterId,
                    before: localCollectionOptions.BeforeId,
                    status: localCollectionOptions.Filters.Count > 1 ? localCollectionOptions.Filters[1] : null,
                    options: localRequestOptions),
            pageDeserializer: InternalOpenAIPaginatedListResultOfT<ClientResult>.DeserializeRawPage,
            new InternalOpenAICollectionResultOptions(limit, order, after, before, filters: [agentName, status?.ToString()]) { UseBeforeAsContinuation = true },
            options);
    }

    /// <summary> Lists current-round row validation errors. Results may be partial during preparation; an empty page does not establish success. Execution errors are in CallJobs; non-row failures are in Campaign.error. </summary>
    /// <param name="agentName"> Owning Agent; never overridden in recipient inputs. </param>
    /// <param name="campaignName"> Campaign name. Deleting returns 409 campaign_deleting; absent/deleted returns 404. </param>
    /// <param name="limit">
    /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the
    /// default is 20.
    /// </param>
    /// <param name="after"> Opaque last_id bound to scope/filters/order; error cursors also bind instance/round/snapshot and survive cancel, not replacement. Exclusive with before; invalid tokens return 400 invalid_cursor. </param>
    /// <param name="before"> Opaque first_id for backward paging with unchanged scope/filters/order; exclusive with after. </param>
    /// <param name="order"> Sort invalid rows by their original row_number. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="campaignName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="campaignName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual CollectionResult<TelephonyCampaignValidationError> GetValidationErrors(string agentName, string campaignName, int? limit = default, string after = default, string before = default, AgentListOrder? order = default, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(campaignName, nameof(campaignName));

        return new InternalOpenAICollectionResultOfT<TelephonyCampaignValidationError>(
            Pipeline,
            messageGenerator: (localCollectionOptions, localRequestOptions)
                => CreateGetValidationErrorsRequest(
                    agentName: localCollectionOptions.Filters[0],
                    campaignName: localCollectionOptions.Filters[1],
                    limit: localCollectionOptions.Limit,
                    order: localCollectionOptions.Order,
                    after: localCollectionOptions.AfterId,
                    before: localCollectionOptions.BeforeId,
                    options: localRequestOptions),
            dataItemDeserializer: (e, o) => CustomSerializationHelpers.DeserializeProjectOpenAIType<TelephonyCampaignValidationError>(e, o),
            new InternalOpenAICollectionResultOptions(limit, order?.ToString(), after, before, filters: [agentName, campaignName]) { UseBeforeAsContinuation = true },
            cancellationToken.ToRequestOptions());
    }

    /// <summary> Lists current-round row validation errors. Results may be partial during preparation; an empty page does not establish success. Execution errors are in CallJobs; non-row failures are in Campaign.error. </summary>
    /// <param name="agentName"> Owning Agent; never overridden in recipient inputs. </param>
    /// <param name="campaignName"> Campaign name. Deleting returns 409 campaign_deleting; absent/deleted returns 404. </param>
    /// <param name="limit">
    /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the
    /// default is 20.
    /// </param>
    /// <param name="after"> Opaque last_id bound to scope/filters/order; error cursors also bind instance/round/snapshot and survive cancel, not replacement. Exclusive with before; invalid tokens return 400 invalid_cursor. </param>
    /// <param name="before"> Opaque first_id for backward paging with unchanged scope/filters/order; exclusive with after. </param>
    /// <param name="order"> Sort invalid rows by their original row_number. </param>
    /// <param name="options"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="campaignName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="campaignName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual CollectionResult<ClientResult> GetValidationErrors(string agentName, string campaignName, int? limit = default, string after = default, string before = default, string order = default, RequestOptions options = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(campaignName, nameof(campaignName));

        return new InternalOpenAICollectionResultOfT<ClientResult>(
            Pipeline,
            messageGenerator: (localCollectionOptions, localRequestOptions)
                => CreateGetValidationErrorsRequest(
                    agentName: localCollectionOptions.Filters[0],
                    campaignName: localCollectionOptions.Filters[1],
                    limit: localCollectionOptions.Limit,
                    order: localCollectionOptions.Order,
                    after: localCollectionOptions.AfterId,
                    before: localCollectionOptions.BeforeId,
                    options: localRequestOptions),
            pageDeserializer: InternalOpenAIPaginatedListResultOfT<ClientResult>.DeserializeRawPage,
            new InternalOpenAICollectionResultOptions(limit, order, after, before, filters: [agentName, campaignName]) { UseBeforeAsContinuation = true },
            options);
    }

    /// <summary> Lists current-round row validation errors. Results may be partial during preparation; an empty page does not establish success. Execution errors are in CallJobs; non-row failures are in Campaign.error. </summary>
    /// <param name="agentName"> Owning Agent; never overridden in recipient inputs. </param>
    /// <param name="campaignName"> Campaign name. Deleting returns 409 campaign_deleting; absent/deleted returns 404. </param>
    /// <param name="limit">
    /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the
    /// default is 20.
    /// </param>
    /// <param name="after"> Opaque last_id bound to scope/filters/order; error cursors also bind instance/round/snapshot and survive cancel, not replacement. Exclusive with before; invalid tokens return 400 invalid_cursor. </param>
    /// <param name="before"> Opaque first_id for backward paging with unchanged scope/filters/order; exclusive with after. </param>
    /// <param name="order"> Sort invalid rows by their original row_number. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="campaignName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="campaignName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual AsyncCollectionResult<TelephonyCampaignValidationError> GetValidationErrorsAsync(string agentName, string campaignName, int? limit = default, string after = default, string before = default, AgentListOrder? order = default, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(campaignName, nameof(campaignName));

        return new InternalOpenAIAsyncCollectionResultOfT<TelephonyCampaignValidationError>(
            Pipeline,
            messageGenerator: (localCollectionOptions, localRequestOptions)
                => CreateGetValidationErrorsRequest(
                    agentName: localCollectionOptions.Filters[0],
                    campaignName: localCollectionOptions.Filters[1],
                    limit: localCollectionOptions.Limit,
                    order: localCollectionOptions.Order,
                    after: localCollectionOptions.AfterId,
                    before: localCollectionOptions.BeforeId,
                    options: localRequestOptions),
            dataItemDeserializer: (e, o) => CustomSerializationHelpers.DeserializeProjectOpenAIType<TelephonyCampaignValidationError>(e, o),
            new InternalOpenAICollectionResultOptions(limit, order?.ToString(), after, before, filters: [agentName, campaignName]) { UseBeforeAsContinuation = true },
            cancellationToken.ToRequestOptions());
    }

    /// <summary> Lists current-round row validation errors. Results may be partial during preparation; an empty page does not establish success. Execution errors are in CallJobs; non-row failures are in Campaign.error. </summary>
    /// <param name="agentName"> Owning Agent; never overridden in recipient inputs. </param>
    /// <param name="campaignName"> Campaign name. Deleting returns 409 campaign_deleting; absent/deleted returns 404. </param>
    /// <param name="limit">
    /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the
    /// default is 20.
    /// </param>
    /// <param name="after"> Opaque last_id bound to scope/filters/order; error cursors also bind instance/round/snapshot and survive cancel, not replacement. Exclusive with before; invalid tokens return 400 invalid_cursor. </param>
    /// <param name="before"> Opaque first_id for backward paging with unchanged scope/filters/order; exclusive with after. </param>
    /// <param name="order"> Sort invalid rows by their original row_number. </param>
    /// <param name="options"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="campaignName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="campaignName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual AsyncCollectionResult<TelephonyCampaignValidationError> GetValidationErrorsAsync(string agentName, string campaignName, int? limit = default, string after = default, string before = default, string order = default, RequestOptions options = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(campaignName, nameof(campaignName));

        return new InternalOpenAIAsyncCollectionResultOfT<TelephonyCampaignValidationError>(
            Pipeline,
            messageGenerator: (localCollectionOptions, localRequestOptions)
                => CreateGetValidationErrorsRequest(
                    agentName: localCollectionOptions.Filters[0],
                    campaignName: localCollectionOptions.Filters[1],
                    limit: localCollectionOptions.Limit,
                    order: localCollectionOptions.Order,
                    after: localCollectionOptions.AfterId,
                    before: localCollectionOptions.BeforeId,
                    options: localRequestOptions),
            dataItemDeserializer: (e, o) => CustomSerializationHelpers.DeserializeProjectOpenAIType<TelephonyCampaignValidationError>(e, o),
            new InternalOpenAICollectionResultOptions(limit, order, after, before, filters: [agentName, campaignName]) { UseBeforeAsContinuation = true },
            options);
    }
}
