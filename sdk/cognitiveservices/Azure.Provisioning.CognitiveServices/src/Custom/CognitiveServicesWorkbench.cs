// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Diagnostics.CodeAnalysis;

namespace Azure.Provisioning.CognitiveServices
{
    public partial class CognitiveServicesWorkbench
    {
        // The spec moves workbench createOrUpdate and update to new operations in
        // 2026-09-15-preview, and generation only emits the versions of the new operations.
        // The earlier operations on the same route support these versions.
        public static partial class ResourceVersions
        {
            /// <summary> API version "2026-03-15-preview". </summary>
            [Experimental("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW = "2026-03-15-preview";
            /// <summary> API version "2026-05-15-preview". </summary>
            [Experimental("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW = "2026-05-15-preview";
            /// <summary> API version "2026-07-15-preview". </summary>
            [Experimental("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW = "2026-07-15-preview";
        }
    }
}
