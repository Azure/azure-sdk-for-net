// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ComponentModel;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA public constructor and mutable property setters on output model CheckElasticResourceAvailabilityResult.
    public partial class CheckElasticResourceAvailabilityResult
    {
        // Preserve 1.21.0 GA public constructor with optional defaults.
        /// <summary> Initializes a new instance of <see cref="CheckElasticResourceAvailabilityResult"/>. </summary>
        /// <param name="isAvailable"> True indicates name is valid and available. False indicates the name is invalid, unavailable, or both. </param>
        /// <param name="reason"> Invalid indicates the name provided does not match Azure NetApp Files naming requirements. AlreadyExists indicates that the name is already in use and is therefore unavailable. </param>
        /// <param name="message"> If reason == invalid, provide the user with the reason why the given name is invalid, and provide the resource naming requirements so that the user can select a valid name. If reason == AlreadyExists, explain that resource name is already in use, and direct them to select a different name. </param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public CheckElasticResourceAvailabilityResult(
            CheckElasticResourceAvailabilityStatus? isAvailable = default,
            CheckElasticResourceAvailabilityReason? reason = default,
            string message = null)
        {
            IsAvailable = isAvailable;
            Reason = reason;
            Message = message;
        }

        /// <summary> True indicates name is valid and available. False indicates the name is invalid, unavailable, or both. </summary>
        public CheckElasticResourceAvailabilityStatus? IsAvailable { get; set; }

        /// <summary> Invalid indicates the name provided does not match Azure NetApp Files naming requirements. AlreadyExists indicates that the name is already in use and is therefore unavailable. </summary>
        public CheckElasticResourceAvailabilityReason? Reason { get; set; }

        /// <summary> If reason == invalid, provide the user with the reason why the given name is invalid, and provide the resource naming requirements so that the user can select a valid name. If reason == AlreadyExists, explain that resource name is already in use, and direct them to select a different name. </summary>
        public string Message { get; set; }
    }
}
