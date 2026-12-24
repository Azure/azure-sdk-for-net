// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ComponentModel;
using Azure.ResourceManager.SqlVirtualMachine.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.SqlVirtualMachine
{
    // TODO: Remove this workaround after https://github.com/microsoft/typespec/issues/11696 is fixed.
    public partial class SqlVmData
    {
        // Retain the legacy property as an alias for the resource name.
        /// <summary> Gets the name of the SQL virtual machine. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This property is obsolete and will be removed in a future version. Please use Name instead.")]
        public string SqlVmName => Name;

        /// <summary> Operating System of the current SQL Virtual Machine. </summary>
        [CodeGenMember("OSType")]
        public SqlVmOsType? OsType => Properties?.OsType;
    }
}
