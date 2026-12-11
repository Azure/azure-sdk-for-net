// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#pragma warning disable CS0618

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.ResourceManager.Maps.Models;

namespace Azure.ResourceManager.Maps
{
    // Backward compat: Azure Maps Creator was retired on September 30, 2025 and removed in API version 2026-12-01.
    // Preserves the GA 1.1.0 MapsCreatorResource type as obsolete so existing callers remain binary- and source-compatible.
    /// <summary>
    /// A class representing a MapsCreator along with the instance operations that can be performed on it.
    /// </summary>
    [Obsolete("This type is obsolete and will be removed in a future version. Azure Maps Creator was retired on September 30, 2025.", false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public partial class MapsCreatorResource : ArmResource, IJsonModel<MapsCreatorData>, IPersistableModel<MapsCreatorData>
    {
        /// <summary> The resource type for the operations. </summary>
        public static readonly ResourceType ResourceType = "Microsoft.Maps/accounts/creators";

        /// <summary> Initializes a new instance of the <see cref="MapsCreatorResource"/> class for mocking. </summary>
        protected MapsCreatorResource()
        {
        }

        /// <summary> Gets whether or not the current instance has data. </summary>
        public virtual bool HasData => false;

        /// <summary> Gets the data representing this Feature. </summary>
        public virtual MapsCreatorData Data => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Generate the resource identifier of a <see cref="MapsCreatorResource"/> instance. </summary>
        /// <param name="subscriptionId"> The subscriptionId. </param>
        /// <param name="resourceGroupName"> The resourceGroupName. </param>
        /// <param name="accountName"> The accountName. </param>
        /// <param name="creatorName"> The creatorName. </param>
        public static ResourceIdentifier CreateResourceIdentifier(string subscriptionId, string resourceGroupName, string accountName, string creatorName)
        {
            string resourceId = $"/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Maps/accounts/{accountName}/creators/{creatorName}";
            return new ResourceIdentifier(resourceId);
        }

        /// <summary> Get a Maps Creator resource. </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Response<MapsCreatorResource> Get(CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Get a Maps Creator resource. </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Task<Response<MapsCreatorResource>> GetAsync(CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Updates the Maps Creator resource. Only a subset of the parameters may be updated after creation, such as Tags. </summary>
        /// <param name="patch"> The update parameters for Maps Creator. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Response<MapsCreatorResource> Update(MapsCreatorPatch patch, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Updates the Maps Creator resource. Only a subset of the parameters may be updated after creation, such as Tags. </summary>
        /// <param name="patch"> The update parameters for Maps Creator. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Task<Response<MapsCreatorResource>> UpdateAsync(MapsCreatorPatch patch, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Delete a Maps Creator resource. </summary>
        /// <param name="waitUntil"> <see cref="WaitUntil.Completed"/> if the method should wait to return until the long-running operation has completed on the service; <see cref="WaitUntil.Started"/> if it should return after starting the operation. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual ArmOperation Delete(WaitUntil waitUntil, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Delete a Maps Creator resource. </summary>
        /// <param name="waitUntil"> <see cref="WaitUntil.Completed"/> if the method should wait to return until the long-running operation has completed on the service; <see cref="WaitUntil.Started"/> if it should return after starting the operation. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Task<ArmOperation> DeleteAsync(WaitUntil waitUntil, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Add a tag to the current resource. </summary>
        /// <param name="key"> The key for the tag. </param>
        /// <param name="value"> The value for the tag. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Response<MapsCreatorResource> AddTag(string key, string value, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Add a tag to the current resource. </summary>
        /// <param name="key"> The key for the tag. </param>
        /// <param name="value"> The value for the tag. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Task<Response<MapsCreatorResource>> AddTagAsync(string key, string value, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Replace the tags on the resource with the given set. </summary>
        /// <param name="tags"> The set of tags to use as replacement. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Response<MapsCreatorResource> SetTags(IDictionary<string, string> tags, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Replace the tags on the resource with the given set. </summary>
        /// <param name="tags"> The set of tags to use as replacement. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Task<Response<MapsCreatorResource>> SetTagsAsync(IDictionary<string, string> tags, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Removes a tag by key from the resource. </summary>
        /// <param name="key"> The key for the tag. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Response<MapsCreatorResource> RemoveTag(string key, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        /// <summary> Removes a tag by key from the resource. </summary>
        /// <param name="key"> The key for the tag. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Task<Response<MapsCreatorResource>> RemoveTagAsync(string key, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        MapsCreatorData IJsonModel<MapsCreatorData>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        void IJsonModel<MapsCreatorData>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        MapsCreatorData IPersistableModel<MapsCreatorData>.Create(BinaryData data, ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        string IPersistableModel<MapsCreatorData>.GetFormatFromOptions(ModelReaderWriterOptions options) => "J";

        BinaryData IPersistableModel<MapsCreatorData>.Write(ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");
    }
}
