// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.Provisioning.CognitiveServices
{
    // The base type can't set its internal HostingType discriminator, so only derived types such as
    // ManagedClusterFoundryAgentHostingConfiguration can be created.
    public abstract partial class FoundryAgentHostingConfiguration
    {
        /// <summary> Creates a new FoundryAgentHostingConfiguration. </summary>
        protected FoundryAgentHostingConfiguration()
        {
        }
    }
}
