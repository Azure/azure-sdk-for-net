// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    // Workaround for https://github.com/Azure/typespec-azure/issues/6491
    // and https://github.com/microsoft/typespec/issues/12905.
    // Expose this leaf database recovery config publicly and initialize its fixed discriminator value.
    // Remove after a generator upgrade emits the public subtype and parameterless constructor with its fixed discriminator.
    [CodeGenSuppress("SqlDatabaseInAzureVmRecoveryConfiguration", typeof(WorkloadType))]
    public partial class SqlDatabaseInAzureVmRecoveryConfiguration
    {
        /// <summary> Initializes a new instance of <see cref="SqlDatabaseInAzureVmRecoveryConfiguration"/>. </summary>
        public SqlDatabaseInAzureVmRecoveryConfiguration() : base(WorkloadType.SqlDatabaseInAzureVm)
        {
        }
    }
}
