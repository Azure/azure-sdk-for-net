// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;

namespace Azure.Storage.Blobs.Models
{
    /// <summary>
    /// Describes the resource a session is requested for. Used by <see cref="SessionCache"/>
    /// to select, acquire, and invalidate cached sessions independently of the HTTP request shape.
    /// </summary>
    internal class SessionContext
    {
        /// <summary>
        /// The URI of the resource to authenticate.
        /// </summary>
        public Uri Uri { get; set; }
    }
}
