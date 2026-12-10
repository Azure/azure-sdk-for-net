// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

namespace Azure.ResourceManager.Compute.WorkloadManager.Models
{
    public abstract partial class RuntimeBindingProperties
    {
        // Guard null assignment on the optional flattened ExecutionIdentity property:
        // RuntimeIdentityProfile's constructor asserts non-null executionIdentity, so assigning null
        // in the generated setter throws ArgumentNullException instead of clearing IdentityProfile.
        // Tracked by https://github.com/Azure/azure-sdk-for-net/issues/64305.
        /// <summary> The identity made available to the execution runtime. </summary>
        public ExecutionIdentity ExecutionIdentity
        {
            get
            {
                return IdentityProfile is null ? default : IdentityProfile.ExecutionIdentity;
            }
            set
            {
                IdentityProfile = value is null ? default : new RuntimeIdentityProfile(value);
            }
        }
    }
}
