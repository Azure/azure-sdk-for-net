// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.Security.CodeTransparency
{
    /// <summary> Selects the starting ledger for each new automatic registration. </summary>
    public enum CodeTransparencyWriteStrategy
    {
        /// <summary> Rotate across eligible writers on this client. </summary>
        RoundRobin,
        /// <summary> Prefer the first eligible writer in configuration order. </summary>
        Ordered
    }
}
