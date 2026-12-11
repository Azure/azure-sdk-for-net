// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ComponentModel;

namespace Azure.ResourceManager.SqlVirtualMachine
{
    public partial class SqlVmGroupData
    {
        // Retain the legacy property as an alias for the resource name.
        /// <summary> Gets the name of the SQL virtual machine group. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This property is obsolete and will be removed in a future version. Please use Name instead.")]
        public string SqlVmGroupName => Name;
    }
}
