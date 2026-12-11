// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#pragma warning disable CS0618

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Azure.Core;
using Azure.ResourceManager.Maps;
using Azure.ResourceManager.Models;

namespace Azure.ResourceManager.Maps.Models
{
    public static partial class ArmMapsModelFactory
    {
        // Workaround for https://github.com/Azure/azure-sdk-for-net/issues/65208:
        // The generated compatibility overload passes default (null) for Locations, PrivateEndpointConnections,
        // and Cors. This custom overload initializes collection properties with ChangeTrackingList so they are
        // non-null while preserving undefined serialization behavior, and forwards corsRulesValue.
        /// <summary> Additional Maps account properties. </summary>
        /// <param name="uniqueId"> A unique identifier for the Maps Account. </param>
        /// <param name="disableLocalAuth"> Allows toggle functionality on Azure Policy to disable Azure Maps local authentication support. This will disable Shared Keys and Shared Access Signature Token authentication from any usage. </param>
        /// <param name="provisioningState"> The provisioning state of the Maps account resource, Account updates can only be performed on terminal states. Terminal states: `Succeeded` and `Failed`. </param>
        /// <param name="linkedResources"> The array of associated resources to the Maps account. Linked resource in the array cannot individually update, you must update all linked resources in the array together. These resources may be used on operations on the Azure Maps REST API. Access is controlled by the Maps Account Managed Identity(s) permissions to those resource(s). </param>
        /// <param name="corsRulesValue"> The list of CORS rules. </param>
        /// <param name="encryption"> All encryption configuration for a resource. </param>
        /// <returns> A new <see cref="Models.MapsAccountProperties"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static MapsAccountProperties MapsAccountProperties(Guid? uniqueId, bool? disableLocalAuth, string provisioningState, IEnumerable<MapsLinkedResource> linkedResources, IEnumerable<MapsCorsRule> corsRulesValue, MapsEncryption encryption)
        {
            return new MapsAccountProperties(
                uniqueId,
                disableLocalAuth,
                provisioningState,
                linkedResources is null ? new ChangeTrackingList<MapsLinkedResource>() : linkedResources.ToList(),
                corsRulesValue is null ? default : new MapsCorsRules(corsRulesValue.ToList(), default),
                encryption,
                new ChangeTrackingList<MapsLocationItem>(),
                new ChangeTrackingList<MapsPrivateEndpointConnectionData>(),
                default,
                default);
        }

        // Workaround for https://github.com/Azure/azure-sdk-for-net/issues/65208:
        // The generated compatibility overload passes default (null) for Locations, PrivateEndpointConnections,
        // and Cors. This custom overload initializes collection properties with ChangeTrackingList so they are
        // non-null while preserving undefined serialization behavior, and forwards corsRulesValue and provisioningState.
        /// <summary> Parameters used to update an existing Maps Account. </summary>
        /// <param name="tags"> Gets or sets a list of key value pairs that describe the resource. These tags can be used in viewing and grouping this resource across resource groups. </param>
        /// <param name="kind"> Get or Set Kind property. </param>
        /// <param name="sku"> The SKU of this account. </param>
        /// <param name="identity"> Managed service identity (system assigned and/or user assigned identities). </param>
        /// <param name="uniqueId"> A unique identifier for the Maps Account. </param>
        /// <param name="disableLocalAuth"> Allows toggle functionality on Azure Policy to disable Azure Maps local authentication support. This will disable Shared Keys and Shared Access Signature Token authentication from any usage. </param>
        /// <param name="provisioningState"> The provisioning state of the Maps account resource, Account updates can only be performed on terminal states. Terminal states: `Succeeded` and `Failed`. </param>
        /// <param name="linkedResources"> The array of associated resources to the Maps account. Linked resource in the array cannot individually update, you must update all linked resources in the array together. These resources may be used on operations on the Azure Maps REST API. Access is controlled by the Maps Account Managed Identity(s) permissions to those resource(s). </param>
        /// <param name="corsRulesValue"> The list of CORS rules. </param>
        /// <param name="encryption"> All encryption configuration for a resource. </param>
        /// <returns> A new <see cref="Models.MapsAccountPatch"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static MapsAccountPatch MapsAccountPatch(IDictionary<string, string> tags, MapsAccountKind? kind, MapsSku sku, ManagedServiceIdentity identity, Guid? uniqueId, bool? disableLocalAuth, string provisioningState, IEnumerable<MapsLinkedResource> linkedResources, IEnumerable<MapsCorsRule> corsRulesValue, MapsEncryption encryption)
        {
            return new MapsAccountPatch(
                tags ?? new ChangeTrackingDictionary<string, string>(),
                kind,
                sku,
                identity,
                uniqueId is null && disableLocalAuth is null && provisioningState is null && linkedResources is null && corsRulesValue is null && encryption is null
                    ? default
                    : new MapsAccountUpdateProperties(
                        uniqueId,
                        disableLocalAuth,
                        provisioningState,
                        linkedResources is null ? new ChangeTrackingList<MapsLinkedResource>() : linkedResources.ToList(),
                        corsRulesValue is null ? default : new MapsCorsRules(corsRulesValue.ToList(), default),
                        encryption,
                        new ChangeTrackingList<MapsLocationItem>(),
                        new ChangeTrackingList<MapsPrivateEndpointConnectionData>(),
                        default,
                        default),
                default);
        }

        // Backward compat: Azure Maps Creator was retired on September 30, 2025 and removed in API version 2026-12-01.
        // Preserves the GA 1.1.0 model factory method as obsolete so existing callers remain binary- and source-compatible.
        /// <summary> Initializes a new instance of <see cref="Maps.MapsCreatorData"/>. </summary>
        /// <param name="id"> The id. </param>
        /// <param name="name"> The name. </param>
        /// <param name="resourceType"> The resourceType. </param>
        /// <param name="systemData"> The systemData. </param>
        /// <param name="tags"> The tags. </param>
        /// <param name="location"> The location. </param>
        /// <param name="properties"> The Creator resource properties. </param>
        /// <returns> A new <see cref="Maps.MapsCreatorData"/> instance for mocking. </returns>
        [Obsolete("This method is obsolete and will be removed in a future version. Azure Maps Creator was retired on September 30, 2025.", false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static MapsCreatorData MapsCreatorData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, IDictionary<string, string> tags = default, AzureLocation location = default, MapsCreatorProperties properties = default)
        {
            tags ??= new ChangeTrackingDictionary<string, string>();
            return new MapsCreatorData(id, name, resourceType, systemData, tags, location, properties);
        }

        // Backward compat: Azure Maps Creator was retired on September 30, 2025 and removed in API version 2026-12-01.
        // Preserves the GA 1.1.0 model factory method as obsolete so existing callers remain binary- and source-compatible.
        /// <summary> Initializes a new instance of <see cref="Models.MapsCreatorProperties"/>. </summary>
        /// <param name="provisioningState"> The state of the resource provisioning, terminal states: Succeeded, Failed, Canceled. </param>
        /// <param name="storageUnits"> The storage units to be allocated. Integer values from 1 to 100, inclusive. </param>
        /// <returns> A new <see cref="Models.MapsCreatorProperties"/> instance for mocking. </returns>
        [Obsolete("This method is obsolete and will be removed in a future version. Azure Maps Creator was retired on September 30, 2025.", false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static MapsCreatorProperties MapsCreatorProperties(string provisioningState = default, int storageUnits = default)
        {
            return new MapsCreatorProperties(provisioningState, storageUnits);
        }

        // Backward compat: Azure Maps Creator was retired on September 30, 2025 and removed in API version 2026-12-01.
        // Preserves the GA 1.1.0 model factory method as obsolete so existing callers remain binary- and source-compatible.
        /// <summary> Initializes a new instance of <see cref="Models.MapsCreatorPatch"/>. </summary>
        /// <param name="tags"> Gets or sets a list of key value pairs that describe the resource. These tags can be used in viewing and grouping this resource across resource groups. </param>
        /// <param name="provisioningState"> The state of the resource provisioning, terminal states: Succeeded, Failed, Canceled. </param>
        /// <param name="storageUnits"> The storage units to be allocated. Integer values from 1 to 100, inclusive. </param>
        /// <returns> A new <see cref="Models.MapsCreatorPatch"/> instance for mocking. </returns>
        [Obsolete("This method is obsolete and will be removed in a future version. Azure Maps Creator was retired on September 30, 2025.", false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static MapsCreatorPatch MapsCreatorPatch(IDictionary<string, string> tags = default, string provisioningState = default, int? storageUnits = default)
        {
            tags ??= new ChangeTrackingDictionary<string, string>();
            return new MapsCreatorPatch(tags, provisioningState, storageUnits);
        }
    }
}
