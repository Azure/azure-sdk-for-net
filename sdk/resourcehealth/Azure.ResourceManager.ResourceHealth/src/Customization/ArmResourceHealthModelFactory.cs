// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using Azure.Core;
using Azure.ResourceManager.Models;

namespace Azure.ResourceManager.ResourceHealth.Models
{
    public static partial class ArmResourceHealthModelFactory
    {
        // The generated 39-parameter compatibility overload currently maps the event description into
        // a null-URI advisorRecommendations link and drops impactStartOn
        // (https://github.com/Azure/azure-sdk-for-net/issues/65359). Delegate explicitly to the
        // generated 40-parameter overload until the generator fix ships.
        /// <summary> Initializes a new instance of <see cref="ResourceHealth.ResourceHealthEventData"/> for mocking. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="eventType"> Type of event. </param>
        /// <param name="eventSubType"> Sub-type of event. </param>
        /// <param name="eventSource"> Source of event. </param>
        /// <param name="status"> Current status of event. </param>
        /// <param name="title"> Title text of event. </param>
        /// <param name="summary"> Summary text of event. Use fetchEventDetails endpoint to get summary of sensitive events. </param>
        /// <param name="header"> Header text of event. </param>
        /// <param name="level"> Level of insight. </param>
        /// <param name="eventLevel"> Level of event. </param>
        /// <param name="isEventSensitive"> If true the event may contains sensitive data. Use the post events/{trackingId}/fetchEventDetails endpoint to fetch sensitive data see https://learn.microsoft.com/en-us/azure/service-health/security-advisories-elevated-access. </param>
        /// <param name="externalIncidentId"> The id of the Incident. </param>
        /// <param name="reason"> The reason for the Incident. </param>
        /// <param name="article"> Article of event. </param>
        /// <param name="links"> Useful links of event. </param>
        /// <param name="impactStartOn"> It provides the Timestamp for when the health impacting event started. </param>
        /// <param name="impactMitigationOn"> It provides the Timestamp for when the health impacting event resolved. </param>
        /// <param name="impact"> List services impacted by the service health event. </param>
        /// <param name="recommendedActions"> Recommended actions of event. </param>
        /// <param name="faqs"> Frequently asked questions for the service health event. </param>
        /// <param name="isHirEvent"> It provides information if the event is High incident rate event or not. </param>
        /// <param name="isMicrosoftSupportEnabled"> Tells if we want to enable or disable Microsoft Support for this event. </param>
        /// <param name="description"> Contains the communication message for the event, that could include summary, root cause and other details. Use fetchEventDetails endpoint to get description of sensitive events. </param>
        /// <param name="isPlatformInitiated"> Is true if the event is platform initiated. </param>
        /// <param name="isChatWithUsEnabled"> Tells if we want to enable or disable Microsoft Support for this event. </param>
        /// <param name="priority"> Priority level of the event. Has value from 0 to 23. 0 is the highest priority. Service issue events have higher priority followed by planned maintenance and health advisory. Critical events have higher priority followed by error, warning and informational. Furthermore, active events have higher priority than resolved. </param>
        /// <param name="lastUpdateOn"> It provides the Timestamp for when the health impacting event was last updated. </param>
        /// <param name="hirStage"> Stage for HIR Document. </param>
        /// <param name="duration"> duration in seconds. </param>
        /// <param name="impactType"> The type of the impact. </param>
        /// <param name="eventTags">
        /// A list of metadata tags associated with the event. Possible values include:
        /// -Action Recommended: Action may be required by you to avoid possible disruptions or mitigate risks for your services. It is recommended to evaluate these actions and the potential impact on your services.
        /// <list type="bullet"><item><description>False Positive: After investigation, we've determined your service is healthy and service issues did not impact your services as originally communicated.</description></item><item><description>Preliminary PIR: For our largest, most impactful service issues a Preliminary Post Incident Review (PIR) is published generally within 72 hours of mitigation, to summarize what we have learned so far from the still-in-progress investigation.</description></item><item><description>Final PIR: For service issues, a Final Post Incident Review (PIR) may be published to provide additional details or learnings. Sometimes this requires us to complete an internal retrospective, generally within 14 days of mitigation.</description></item></list>
        /// </param>
        /// <param name="newRate"> Billing rate change information - new rate. </param>
        /// <param name="oldRate"> Billing rate change information - old rate. </param>
        /// <param name="currencyType"> Billing currency type information. Example: USD, CAD. </param>
        /// <param name="billingId"> Billing identifier information. </param>
        /// <param name="additionalInformationMessage"> Additional information Message. </param>
        /// <returns> A new <see cref="ResourceHealth.ResourceHealthEventData"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static ResourceHealthEventData ResourceHealthEventData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, ResourceHealthEventTypeValue? eventType, EventSubTypeValue? eventSubType, ResourceHealthEventSourceValue? eventSource, ResourceHealthEventStatusValue? status, string title, string summary, string header, ResourceHealthEventInsightLevelValue? level, ResourceHealthEventLevelValue? eventLevel, bool? isEventSensitive, string externalIncidentId, string reason, ResourceHealthEventArticle article, IEnumerable<ResourceHealthEventLink> links, DateTimeOffset? impactStartOn, DateTimeOffset? impactMitigationOn, IEnumerable<ResourceHealthEventImpact> impact, ResourceHealthEventRecommendedActions recommendedActions, IEnumerable<ResourceHealthEventFaq> faqs, bool? isHirEvent, bool? isMicrosoftSupportEnabled, string description, bool? isPlatformInitiated, bool? isChatWithUsEnabled, int? priority, DateTimeOffset? lastUpdateOn, string hirStage, int? duration, string impactType, IEnumerable<string> eventTags, double? newRate, double? oldRate, string currencyType, string billingId, string additionalInformationMessage)
        {
            return ResourceHealthEventData(
                id: id,
                name: name,
                resourceType: resourceType,
                systemData: systemData,
                eventType: eventType,
                eventSubType: eventSubType,
                advisorRecommendations: default,
                eventSource: eventSource,
                status: status,
                title: title,
                summary: summary,
                header: header,
                level: level,
                eventLevel: eventLevel,
                isEventSensitive: isEventSensitive,
                externalIncidentId: externalIncidentId,
                reason: reason,
                article: article,
                links: links,
                impactStartOn: impactStartOn,
                impactMitigationOn: impactMitigationOn,
                impact: impact,
                recommendedActions: recommendedActions,
                faqs: faqs,
                isHirEvent: isHirEvent,
                isMicrosoftSupportEnabled: isMicrosoftSupportEnabled,
                description: description,
                isPlatformInitiated: isPlatformInitiated,
                isChatWithUsEnabled: isChatWithUsEnabled,
                priority: priority,
                lastUpdateOn: lastUpdateOn,
                hirStage: hirStage,
                duration: duration,
                impactType: impactType,
                eventTags: eventTags,
                newRate: newRate,
                oldRate: oldRate,
                currencyType: currencyType,
                billingId: billingId,
                additionalInformationMessage: additionalInformationMessage);
        }
    }
}
