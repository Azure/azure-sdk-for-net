// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Azure.Core;
using Azure.ResourceManager.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Quota.Models
{
    // Generation retains flattened GA factories only as hidden overloads without defaults.
    // Replace those copies, and the expanded comment overloads, to preserve GA source calls.
    [CodeGenSuppress("QuotaProperties", typeof(QuotaLimitJsonObject), typeof(string), typeof(QuotaRequestResourceName), typeof(string), typeof(TimeSpan?), typeof(bool?), typeof(BinaryData))]
    [CodeGenSuppress("QuotaProperties", typeof(QuotaLimitJsonObject), typeof(string), typeof(QuotaRequestResourceName), typeof(string), typeof(TimeSpan?), typeof(bool?), typeof(BinaryData), typeof(string))]
    [CodeGenSuppress("QuotaSubRequestDetail", typeof(QuotaRequestResourceName), typeof(string), typeof(string), typeof(QuotaRequestState?), typeof(string), typeof(Guid?), typeof(QuotaLimitJsonObject))]
    [CodeGenSuppress("QuotaSubRequestDetail", typeof(QuotaRequestResourceName), typeof(string), typeof(string), typeof(QuotaRequestState?), typeof(string), typeof(Guid?), typeof(QuotaLimitJsonObject), typeof(string))]
    [CodeGenSuppress("GroupQuotaDetails", typeof(string), typeof(long?), typeof(string), typeof(string), typeof(string), typeof(string), typeof(long?), typeof(IEnumerable<SubscriptionAllocatedQuota>))]
    [CodeGenSuppress("GroupQuotaLimitProperties", typeof(string), typeof(long?), typeof(string), typeof(string), typeof(string), typeof(string), typeof(long?), typeof(IEnumerable<SubscriptionAllocatedQuota>))]
    [CodeGenSuppress("QuotaRequestDetailData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(QuotaRequestState?), typeof(string), typeof(ServiceErrorDetail), typeof(DateTimeOffset?), typeof(IEnumerable<QuotaSubRequestDetail>))]
    public static partial class ArmQuotaModelFactory
    {
        // The generated compatibility copy loses GA's optional arguments and discoverability
        // when comment is appended. Keep the original contract and forward to the expanded factory.
        /// <summary> Initializes quota properties for mocking. </summary>
        /// <param name="limit"> Resource quota limit properties. </param>
        /// <param name="unit"> The quota units. </param>
        /// <param name="name"> Resource name. </param>
        /// <param name="resourceTypeName"> Resource type. </param>
        /// <param name="quotaPeriod"> Quota usage aggregation period. </param>
        /// <param name="isQuotaApplicable"> Whether quota can be requested. </param>
        /// <param name="properties"> Resource provider properties. </param>
        /// <returns> Quota properties for mocking. </returns>
        public static QuotaProperties QuotaProperties(QuotaLimitJsonObject limit = default, string unit = default, QuotaRequestResourceName name = default, string resourceTypeName = default, TimeSpan? quotaPeriod = default, bool? isQuotaApplicable = default, BinaryData properties = default)
        {
            return QuotaProperties(limit, unit, name, resourceTypeName, quotaPeriod, isQuotaApplicable, properties, default);
        }

        // Defaults on both the seven- and eight-argument overloads make existing partial
        // calls ambiguous. Require all arguments only on this new, unshipped overload.
        /// <summary> Initializes quota properties, including the request comment, for mocking. </summary>
        /// <param name="limit"> Resource quota limit properties. </param>
        /// <param name="unit"> The quota units. </param>
        /// <param name="name"> Resource name. </param>
        /// <param name="resourceTypeName"> Resource type. </param>
        /// <param name="quotaPeriod"> Quota usage aggregation period. </param>
        /// <param name="isQuotaApplicable"> Whether quota can be requested. </param>
        /// <param name="properties"> Resource provider properties. </param>
        /// <param name="comment"> Reason for the quota request. </param>
        /// <returns> Quota properties for mocking. </returns>
        public static QuotaProperties QuotaProperties(QuotaLimitJsonObject limit, string unit, QuotaRequestResourceName name, string resourceTypeName, TimeSpan? quotaPeriod, bool? isQuotaApplicable, BinaryData properties, string comment)
        {
            return new QuotaProperties(limit, unit, name, resourceTypeName, quotaPeriod, isQuotaApplicable, properties, comment, default);
        }

        // Appending comment otherwise leaves the shipped seven-argument factory hidden
        // and required-only. Preserve its optional argument names, order and visibility.
        /// <summary> Initializes a quota subrequest for mocking. </summary>
        /// <param name="name"> Resource name. </param>
        /// <param name="resourceTypeName"> Resource type. </param>
        /// <param name="unit"> Quota limit units. </param>
        /// <param name="provisioningState"> Quota request status. </param>
        /// <param name="message"> Status message. </param>
        /// <param name="subRequestId"> Quota request ID. </param>
        /// <param name="limit"> Resource quota limit properties. </param>
        /// <returns> A quota subrequest for mocking. </returns>
        public static QuotaSubRequestDetail QuotaSubRequestDetail(QuotaRequestResourceName name = default, string resourceTypeName = default, string unit = default, QuotaRequestState? provisioningState = default, string message = default, Guid? subRequestId = default, QuotaLimitJsonObject limit = default)
        {
            return QuotaSubRequestDetail(name, resourceTypeName, unit, provisioningState, message, subRequestId, limit, default);
        }

        // Keep the new comment overload required-only so GA calls with omitted or named
        // optional arguments continue to bind to their original seven-argument method.
        /// <summary> Initializes a quota subrequest, including its comment, for mocking. </summary>
        /// <param name="name"> Resource name. </param>
        /// <param name="resourceTypeName"> Resource type. </param>
        /// <param name="unit"> Quota limit units. </param>
        /// <param name="provisioningState"> Quota request status. </param>
        /// <param name="message"> Status message. </param>
        /// <param name="subRequestId"> Quota request ID. </param>
        /// <param name="limit"> Resource quota limit properties. </param>
        /// <param name="comment"> Reason submitted with the quota request. </param>
        /// <returns> A quota subrequest for mocking. </returns>
        public static QuotaSubRequestDetail QuotaSubRequestDetail(QuotaRequestResourceName name, string resourceTypeName, string unit, QuotaRequestState? provisioningState, string message, Guid? subRequestId, QuotaLimitJsonObject limit, string comment)
        {
            return new QuotaSubRequestDetail(name, resourceTypeName, unit, provisioningState, message, subRequestId, limit, comment, default);
        }

        // Reshaping the flattened name and allocation models produced a hidden GA copy
        // without defaults. Rebuild that shape while retaining GA's visible optional signature.
        /// <summary> Initializes group quota details for mocking. </summary>
        /// <param name="resourceName"> Resource name. </param>
        /// <param name="limit"> Group quota limit. </param>
        /// <param name="comment"> Quota request comment. </param>
        /// <param name="unit"> Usage units. </param>
        /// <param name="value"> Resource name value. </param>
        /// <param name="localizedValue"> Resource display name. </param>
        /// <param name="availableLimit"> Available group quota. </param>
        /// <param name="allocatedToSubscriptionsValue"> Quota allocated to subscriptions. </param>
        /// <returns> Group quota details for mocking. </returns>
        public static GroupQuotaDetails GroupQuotaDetails(string resourceName = default, long? limit = default, string comment = default, string unit = default, string value = default, string localizedValue = default, long? availableLimit = default, IEnumerable<SubscriptionAllocatedQuota> allocatedToSubscriptionsValue = default)
        {
            return new GroupQuotaDetails(
                resourceName, limit, comment, unit,
                value is null && localizedValue is null ? default : new GroupQuotaDetailsName(value, localizedValue, default),
                availableLimit,
                allocatedToSubscriptionsValue is null ? default : new AllocatedQuotaToSubscriptionList(allocatedToSubscriptionsValue.ToList(), default),
                default);
        }

        // The generator also drops defaults and hides the derived flattened factory;
        // restore its GA order rather than exposing the nested implementation models.
        /// <summary> Initializes group quota limit properties for mocking. </summary>
        /// <param name="resourceName"> Resource name. </param>
        /// <param name="limit"> Group quota limit. </param>
        /// <param name="comment"> Quota request comment. </param>
        /// <param name="unit"> Usage units. </param>
        /// <param name="value"> Resource name value. </param>
        /// <param name="localizedValue"> Resource display name. </param>
        /// <param name="availableLimit"> Available group quota. </param>
        /// <param name="allocatedToSubscriptionsValue"> Quota allocated to subscriptions. </param>
        /// <returns> Group quota limit properties for mocking. </returns>
        public static GroupQuotaLimitProperties GroupQuotaLimitProperties(string resourceName = default, long? limit = default, string comment = default, string unit = default, string value = default, string localizedValue = default, long? availableLimit = default, IEnumerable<SubscriptionAllocatedQuota> allocatedToSubscriptionsValue = default)
        {
            return new GroupQuotaLimitProperties(
                resourceName, limit, comment, unit,
                value is null && localizedValue is null ? default : new GroupQuotaDetailsName(value, localizedValue, default),
                availableLimit,
                allocatedToSubscriptionsValue is null ? default : new AllocatedQuotaToSubscriptionList(allocatedToSubscriptionsValue.ToList(), default),
                default);
        }

        // The properties wrapper is now internal, so generation keeps only a hidden
        // flattened compatibility method. Preserve GA's optional factory and field mapping.
        /// <summary> Initializes quota request details for mocking. </summary>
        /// <param name="id"> Resource ID. </param>
        /// <param name="name"> Resource name. </param>
        /// <param name="resourceType"> Resource type. </param>
        /// <param name="systemData"> Resource system metadata. </param>
        /// <param name="provisioningState"> Quota request status. </param>
        /// <param name="message"> Status message. </param>
        /// <param name="error"> Request error details. </param>
        /// <param name="requestSubmitOn"> Request submission time. </param>
        /// <param name="value"> Quota subrequests. </param>
        /// <returns> Quota request details for mocking. </returns>
        public static QuotaRequestDetailData QuotaRequestDetailData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, QuotaRequestState? provisioningState = default, string message = default, ServiceErrorDetail error = default, DateTimeOffset? requestSubmitOn = default, IEnumerable<QuotaSubRequestDetail> value = default)
        {
            return new QuotaRequestDetailData(
                id, name, resourceType, systemData,
                provisioningState is null && message is null && error is null && requestSubmitOn is null && value is null
                    ? default
                    : new QuotaRequestProperties(provisioningState, message, error, requestSubmitOn, value?.ToList() ?? new List<QuotaSubRequestDetail>(), default),
                default);
        }

        /// <summary> Initializes a new instance of <see cref="Models.GroupQuotaDetails"/>. </summary>
        /// <param name="resourceName"> The resource name, such as SKU name. </param>
        /// <param name="limit"> The current Group Quota Limit at the parentId level. </param>
        /// <param name="comment"> Any comment related to quota request. </param>
        /// <param name="unit"> The usages units, such as Count and Bytes. When requesting quota, use the **unit** value returned in the GET response in the request body of your PUT operation. </param>
        /// <param name="value"> Resource name. </param>
        /// <param name="localizedValue"> Resource display name. </param>
        /// <param name="availableLimit"> The available Group Quota Limit at the MG level. This Group quota can be allocated to subscription(s). </param>
        /// <param name="allocatedToSubscriptionsValue"> Quota allocated to subscriptions. </param>
        /// <returns> A new <see cref="Models.GroupQuotaDetails"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static GroupQuotaDetails GroupQuotaDetails(string resourceName, long? limit, string comment, string unit, long? availableLimit = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Quota.Models.SubscriptionAllocatedQuota> allocatedToSubscriptionsValue = null, string value = null, string localizedValue = null)
        {
            return GroupQuotaDetails(
                resourceName,
                limit,
                comment,
                unit,
                value,
                localizedValue,
                availableLimit,
                allocatedToSubscriptionsValue);
        }

        /// <summary> Initializes a new instance of <see cref="Models.GroupQuotaLimitProperties"/>. </summary>
        /// <param name="resourceName"> The resource name, such as SKU name. </param>
        /// <param name="limit"> The current Group Quota Limit at the parentId level. </param>
        /// <param name="comment"> Any comment related to quota request. </param>
        /// <param name="unit"> The usages units, such as Count and Bytes. When requesting quota, use the **unit** value returned in the GET response in the request body of your PUT operation. </param>
        /// <param name="value"> Resource name. </param>
        /// <param name="localizedValue"> Resource display name. </param>
        /// <param name="availableLimit"> The available Group Quota Limit at the MG level. This Group quota can be allocated to subscription(s). </param>
        /// <param name="allocatedToSubscriptionsValue"> Quota allocated to subscriptions. </param>
        /// <returns> A new <see cref="Models.GroupQuotaLimitProperties"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static GroupQuotaLimitProperties GroupQuotaLimitProperties(string resourceName, long? limit, string comment, string unit, long? availableLimit = null, System.Collections.Generic.IEnumerable<Azure.ResourceManager.Quota.Models.SubscriptionAllocatedQuota> allocatedToSubscriptionsValue = null, string value = null, string localizedValue = null)
        {
            return GroupQuotaLimitProperties(
                resourceName,
                limit,
                comment,
                unit,
                value,
                localizedValue,
                availableLimit,
                allocatedToSubscriptionsValue);
        }

        // Add this custom code because its properties order changed, but the changed properties are all string, this actually replaces its generated overload.
        /// <summary> Initializes a new instance of <see cref="Models.GroupQuotaRequestBase"/>. </summary>
        /// <param name="limit"> The new quota limit for the subscription. The incremental quota will be allocated from pre-approved group quota. </param>
        /// <param name="value"> Resource name. </param>
        /// <param name="localizedValue"> Resource display name. </param>
        /// <param name="region"> Location/Azure region for the quota requested for resource. </param>
        /// <param name="comments"> GroupQuota Request comments and details for request. This is optional paramter to provide more details related to the requested resource. </param>
        /// <returns> A new <see cref="Models.GroupQuotaRequestBase"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static GroupQuotaRequestBase GroupQuotaRequestBase(long? limit = default(long?), string region = null, string comments = null, string value = null, string localizedValue = null)
        {
            return new GroupQuotaRequestBase(
                new GroupQuotaRequestBaseProperties(limit, default, comments, region, null),
                additionalBinaryDataProperties: null);
        }

        /// <summary> Initializes a new instance of <see cref="T:Azure.ResourceManager.Quota.Models.GroupQuotaEntityBase" />. </summary>
        /// <param name="displayName"> Display name of the GroupQuota entity. </param>
        /// <param name="provisioningState"> Provisioning state of the operation. </param>
        /// <returns> A new <see cref="T:Azure.ResourceManager.Quota.Models.GroupQuotaEntityBase" /> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static GroupQuotaEntityBase GroupQuotaEntityBase(string displayName, QuotaRequestStatus? provisioningState)
        {
            return GroupQuotaEntityBase(displayName: displayName, groupType: default, provisioningState: provisioningState);
        }

        /// <summary> Initializes a new instance of <see cref="T:Azure.ResourceManager.Quota.Models.GroupQuotasEntityProperties" />. </summary>
        /// <param name="displayName"> Display name of the GroupQuota entity. </param>
        /// <param name="provisioningState"> Provisioning state of the operation. </param>
        /// <returns> A new <see cref="T:Azure.ResourceManager.Quota.Models.GroupQuotasEntityProperties" /> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static GroupQuotasEntityProperties GroupQuotasEntityProperties(string displayName, QuotaRequestStatus? provisioningState)
        {
            return GroupQuotasEntityProperties(displayName: displayName, groupType: default, provisioningState: provisioningState);
        }
    }
}
