// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Azure.Core;
using Azure.ResourceManager.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ResourceHealth.Models
{
    // The generated overload inserts advisorRecommendations into the GA parameter order, breaking
    // positional calls that omit trailing arguments. Append it instead, and retain the GA binary signature.
    [CodeGenSuppress("ResourceHealthEventData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(ResourceHealthEventTypeValue?), typeof(EventSubTypeValue?), typeof(ResourceHealthEventOperationLink), typeof(ResourceHealthEventSourceValue?), typeof(ResourceHealthEventStatusValue?), typeof(string), typeof(string), typeof(string), typeof(ResourceHealthEventInsightLevelValue?), typeof(ResourceHealthEventLevelValue?), typeof(bool?), typeof(string), typeof(string), typeof(ResourceHealthEventArticle), typeof(IEnumerable<ResourceHealthEventLink>), typeof(DateTimeOffset?), typeof(DateTimeOffset?), typeof(IEnumerable<ResourceHealthEventImpact>), typeof(ResourceHealthEventRecommendedActions), typeof(IEnumerable<ResourceHealthEventFaq>), typeof(bool?), typeof(bool?), typeof(string), typeof(bool?), typeof(bool?), typeof(int?), typeof(DateTimeOffset?), typeof(string), typeof(int?), typeof(string), typeof(IEnumerable<string>), typeof(double?), typeof(double?), typeof(string), typeof(string), typeof(string))]
    public static partial class ArmResourceHealthModelFactory
    {
        /// <summary> Initializes a new instance of <see cref="ResourceHealth.ResourceHealthEventData"/> for mocking. </summary>
        /// <param name="id"> Fully qualified resource ID. </param>
        /// <param name="name"> Resource name. </param>
        /// <param name="resourceType"> Resource type. </param>
        /// <param name="systemData"> Resource metadata. </param>
        /// <param name="eventType"> Event type. </param>
        /// <param name="eventSubType"> Event sub-type. </param>
        /// <param name="eventSource"> Event source. </param>
        /// <param name="status"> Event status. </param>
        /// <param name="title"> Event title. </param>
        /// <param name="summary"> Event summary. </param>
        /// <param name="header"> Event header. </param>
        /// <param name="level"> Insight level. </param>
        /// <param name="eventLevel"> Event level. </param>
        /// <param name="isEventSensitive"> Whether the event contains sensitive data. </param>
        /// <param name="externalIncidentId"> Incident identifier. </param>
        /// <param name="reason"> Incident reason. </param>
        /// <param name="article"> Event article. </param>
        /// <param name="links"> Event links. </param>
        /// <param name="impactStartOn"> When the event started. </param>
        /// <param name="impactMitigationOn"> When the event was mitigated. </param>
        /// <param name="impact"> Impacted services. </param>
        /// <param name="recommendedActions"> Recommended actions. </param>
        /// <param name="faqs"> Frequently asked questions. </param>
        /// <param name="isHirEvent"> Whether the event has a high incident rate. </param>
        /// <param name="isMicrosoftSupportEnabled"> Whether Microsoft Support is enabled. </param>
        /// <param name="description"> Event communication message. </param>
        /// <param name="isPlatformInitiated"> Whether the event was platform initiated. </param>
        /// <param name="isChatWithUsEnabled"> Whether chat is enabled. </param>
        /// <param name="priority"> Event priority. </param>
        /// <param name="lastUpdateOn"> When the event was last updated. </param>
        /// <param name="hirStage"> High incident rate document stage. </param>
        /// <param name="duration"> Duration in seconds. </param>
        /// <param name="impactType"> Impact type. </param>
        /// <param name="eventTags"> Event metadata tags. </param>
        /// <param name="newRate"> New billing rate. </param>
        /// <param name="oldRate"> Previous billing rate. </param>
        /// <param name="currencyType"> Billing currency. </param>
        /// <param name="billingId"> Billing identifier. </param>
        /// <param name="additionalInformationMessage"> Additional information. </param>
        /// <param name="advisorRecommendations"> Operation for listing Advisor recommendations for this event. </param>
        /// <returns> A new event instance for mocking. </returns>
        public static ResourceHealthEventData ResourceHealthEventData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, ResourceHealthEventTypeValue? eventType = default, EventSubTypeValue? eventSubType = default, ResourceHealthEventSourceValue? eventSource = default, ResourceHealthEventStatusValue? status = default, string title = default, string summary = default, string header = default, ResourceHealthEventInsightLevelValue? level = default, ResourceHealthEventLevelValue? eventLevel = default, bool? isEventSensitive = default, string externalIncidentId = default, string reason = default, ResourceHealthEventArticle article = default, IEnumerable<ResourceHealthEventLink> links = default, DateTimeOffset? impactStartOn = default, DateTimeOffset? impactMitigationOn = default, IEnumerable<ResourceHealthEventImpact> impact = default, ResourceHealthEventRecommendedActions recommendedActions = default, IEnumerable<ResourceHealthEventFaq> faqs = default, bool? isHirEvent = default, bool? isMicrosoftSupportEnabled = default, string description = default, bool? isPlatformInitiated = default, bool? isChatWithUsEnabled = default, int? priority = default, DateTimeOffset? lastUpdateOn = default, string hirStage = default, int? duration = default, string impactType = default, IEnumerable<string> eventTags = default, double? newRate = default, double? oldRate = default, string currencyType = default, string billingId = default, string additionalInformationMessage = default, ResourceHealthEventOperationLink advisorRecommendations = default)
        {
            return new ResourceHealthEventData(
                id,
                name,
                resourceType,
                systemData,
                eventType is null && eventSubType is null && advisorRecommendations is null && eventSource is null && status is null && title is null && summary is null && header is null && level is null && eventLevel is null && isEventSensitive is null && externalIncidentId is null && reason is null && article is null && links is null && impactStartOn is null && impactMitigationOn is null && impact is null && recommendedActions is null && faqs is null && isHirEvent is null && isMicrosoftSupportEnabled is null && description is null && isPlatformInitiated is null && isChatWithUsEnabled is null && priority is null && lastUpdateOn is null && hirStage is null && additionalInformationMessage is null && duration is null && impactType is null && eventTags is null && newRate is null && oldRate is null && currencyType is null && billingId is null ? default : new EventProperties(
                    eventType,
                    eventSubType,
                    advisorRecommendations,
                    eventSource,
                    status,
                    title,
                    summary,
                    header,
                    level,
                    eventLevel,
                    isEventSensitive,
                    externalIncidentId,
                    reason,
                    article,
                    (links ?? new ChangeTrackingList<ResourceHealthEventLink>()).ToList(),
                    impactStartOn,
                    impactMitigationOn,
                    (impact ?? new ChangeTrackingList<ResourceHealthEventImpact>()).ToList(),
                    recommendedActions,
                    (faqs ?? new ChangeTrackingList<ResourceHealthEventFaq>()).ToList(),
                    isHirEvent,
                    isMicrosoftSupportEnabled,
                    description,
                    isPlatformInitiated,
                    isChatWithUsEnabled,
                    priority,
                    lastUpdateOn,
                    hirStage,
                    additionalInformationMessage is null ? default : new ResourceHealthEventAdditionalInformation(additionalInformationMessage, default),
                    duration,
                    impactType,
                    (eventTags ?? new ChangeTrackingList<string>()).ToList(),
                    newRate,
                    oldRate,
                    currencyType,
                    billingId,
                    default),
                default);
        }

        // The generated compatibility body confuses the nested link description with the event description
        // and drops impactStartOn. Forward explicitly to preserve the behavior of the GA factory.
        /// <summary> Initializes a new instance of <see cref="ResourceHealth.ResourceHealthEventData"/> for mocking. </summary>
        /// <param name="id"> Fully qualified resource ID. </param>
        /// <param name="name"> Resource name. </param>
        /// <param name="resourceType"> Resource type. </param>
        /// <param name="systemData"> Resource metadata. </param>
        /// <param name="eventType"> Event type. </param>
        /// <param name="eventSubType"> Event sub-type. </param>
        /// <param name="eventSource"> Event source. </param>
        /// <param name="status"> Event status. </param>
        /// <param name="title"> Event title. </param>
        /// <param name="summary"> Event summary. </param>
        /// <param name="header"> Event header. </param>
        /// <param name="level"> Insight level. </param>
        /// <param name="eventLevel"> Event level. </param>
        /// <param name="isEventSensitive"> Whether the event contains sensitive data. </param>
        /// <param name="externalIncidentId"> Incident identifier. </param>
        /// <param name="reason"> Incident reason. </param>
        /// <param name="article"> Event article. </param>
        /// <param name="links"> Event links. </param>
        /// <param name="impactStartOn"> When the event started. </param>
        /// <param name="impactMitigationOn"> When the event was mitigated. </param>
        /// <param name="impact"> Impacted services. </param>
        /// <param name="recommendedActions"> Recommended actions. </param>
        /// <param name="faqs"> Frequently asked questions. </param>
        /// <param name="isHirEvent"> Whether the event has a high incident rate. </param>
        /// <param name="isMicrosoftSupportEnabled"> Whether Microsoft Support is enabled. </param>
        /// <param name="description"> Event communication message. </param>
        /// <param name="isPlatformInitiated"> Whether the event was platform initiated. </param>
        /// <param name="isChatWithUsEnabled"> Whether chat is enabled. </param>
        /// <param name="priority"> Event priority. </param>
        /// <param name="lastUpdateOn"> When the event was last updated. </param>
        /// <param name="hirStage"> High incident rate document stage. </param>
        /// <param name="duration"> Duration in seconds. </param>
        /// <param name="impactType"> Impact type. </param>
        /// <param name="eventTags"> Event metadata tags. </param>
        /// <param name="newRate"> New billing rate. </param>
        /// <param name="oldRate"> Previous billing rate. </param>
        /// <param name="currencyType"> Billing currency. </param>
        /// <param name="billingId"> Billing identifier. </param>
        /// <param name="additionalInformationMessage"> Additional information. </param>
        /// <returns> A new event instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static ResourceHealthEventData ResourceHealthEventData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, ResourceHealthEventTypeValue? eventType, EventSubTypeValue? eventSubType, ResourceHealthEventSourceValue? eventSource, ResourceHealthEventStatusValue? status, string title, string summary, string header, ResourceHealthEventInsightLevelValue? level, ResourceHealthEventLevelValue? eventLevel, bool? isEventSensitive, string externalIncidentId, string reason, ResourceHealthEventArticle article, IEnumerable<ResourceHealthEventLink> links, DateTimeOffset? impactStartOn, DateTimeOffset? impactMitigationOn, IEnumerable<ResourceHealthEventImpact> impact, ResourceHealthEventRecommendedActions recommendedActions, IEnumerable<ResourceHealthEventFaq> faqs, bool? isHirEvent, bool? isMicrosoftSupportEnabled, string description, bool? isPlatformInitiated, bool? isChatWithUsEnabled, int? priority, DateTimeOffset? lastUpdateOn, string hirStage, int? duration, string impactType, IEnumerable<string> eventTags, double? newRate, double? oldRate, string currencyType, string billingId, string additionalInformationMessage)
        {
            return ResourceHealthEventData(
                id, name, resourceType, systemData, eventType, eventSubType, eventSource, status, title, summary, header,
                level, eventLevel, isEventSensitive, externalIncidentId, reason, article, links, impactStartOn,
                impactMitigationOn, impact, recommendedActions, faqs, isHirEvent, isMicrosoftSupportEnabled, description,
                isPlatformInitiated, isChatWithUsEnabled, priority, lastUpdateOn, hirStage, duration, impactType,
                eventTags, newRate, oldRate, currencyType, billingId, additionalInformationMessage,
                advisorRecommendations: default);
        }
    }
}
