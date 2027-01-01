// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Diagnostics.CodeAnalysis;

namespace Azure.Provisioning.CognitiveServices
{
    public partial class RaiPolicy
    {
        // TypeSpec generation only emits the configured service versions. Restore the constants
        // that were public in 1.2.0 so existing source continues to compile.
        public static partial class ResourceVersions
        {
            /// <summary> API version "2017-04-18". Retained for compatibility with previous Azure.Provisioning.CognitiveServices releases. </summary>
            public static readonly string V2017_04_18 = "2017-04-18";
            /// <summary> API version "2021-04-30". Retained for compatibility with previous Azure.Provisioning.CognitiveServices releases. </summary>
            public static readonly string V2021_04_30 = "2021-04-30";
            /// <summary> API version "2021-10-01". Retained for compatibility with previous Azure.Provisioning.CognitiveServices releases. </summary>
            public static readonly string V2021_10_01 = "2021-10-01";
            /// <summary> API version "2022-03-01". Retained for compatibility with previous Azure.Provisioning.CognitiveServices releases. </summary>
            public static readonly string V2022_03_01 = "2022-03-01";
            /// <summary> API version "2022-10-01". Retained for compatibility with previous Azure.Provisioning.CognitiveServices releases. </summary>
            public static readonly string V2022_10_01 = "2022-10-01";
            /// <summary> API version "2022-12-01". Retained for compatibility with previous Azure.Provisioning.CognitiveServices releases. </summary>
            public static readonly string V2022_12_01 = "2022-12-01";
            /// <summary> API version "2023-05-01". Retained for compatibility with previous Azure.Provisioning.CognitiveServices releases. </summary>
            public static readonly string V2023_05_01 = "2023-05-01";
            /// <summary> API version "2024-10-01". Retained for compatibility with previous Azure.Provisioning.CognitiveServices releases. </summary>
            public static readonly string V2024_10_01 = "2024-10-01";
            /// <summary> API version "2025-06-01". Retained for compatibility with previous Azure.Provisioning.CognitiveServices releases. </summary>
            public static readonly string V2025_06_01 = "2025-06-01";
            /// <summary> API version "2025-09-01". Retained for compatibility with previous Azure.Provisioning.CognitiveServices releases. </summary>
            public static readonly string V2025_09_01 = "2025-09-01";

            // The spec moves raiPolicies get, createOrUpdate, and delete to new operations in
            // 2026-09-15-preview, and generation only emits the versions of the new operations.
            // The earlier operations on the same route support these versions.
            /// <summary> API version "2025-10-01-preview". </summary>
            [Experimental("AZPROVISION001")]
            public static readonly string V2025_10_01_PREVIEW = "2025-10-01-preview";
            /// <summary> API version "2025-12-01". </summary>
            public static readonly string V2025_12_01 = "2025-12-01";
            /// <summary> API version "2026-01-15-preview". </summary>
            [Experimental("AZPROVISION001")]
            public static readonly string V2026_01_15_PREVIEW = "2026-01-15-preview";
            /// <summary> API version "2026-03-01". </summary>
            public static readonly string V2026_03_01 = "2026-03-01";
            /// <summary> API version "2026-03-15-preview". </summary>
            [Experimental("AZPROVISION001")]
            public static readonly string V2026_03_15_PREVIEW = "2026-03-15-preview";
            /// <summary> API version "2026-05-01". </summary>
            public static readonly string V2026_05_01 = "2026-05-01";
            /// <summary> API version "2026-05-15-preview". </summary>
            [Experimental("AZPROVISION001")]
            public static readonly string V2026_05_15_PREVIEW = "2026-05-15-preview";
            /// <summary> API version "2026-07-01". </summary>
            public static readonly string V2026_07_01 = "2026-07-01";
            /// <summary> API version "2026-07-15-preview". </summary>
            [Experimental("AZPROVISION001")]
            public static readonly string V2026_07_15_PREVIEW = "2026-07-15-preview";
            /// <summary> API version "2026-09-01". </summary>
            public static readonly string V2026_09_01 = "2026-09-01";
        }
    }
}
