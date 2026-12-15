// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ComponentModel;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Compute.Batch
{
    [CodeGenSuppress("RetainedData")]
    [CodeGenSuppress("RetainedDataValue")]
    public readonly partial struct BatchNodeDeallocationOption
    {
        /// <summary> Retains task data on the node. Supported only by service version 2025-06-01; use <see cref="TaskCompletion"/> with newer versions. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static BatchNodeDeallocationOption RetainedData => new("retaineddata");
    }
}
