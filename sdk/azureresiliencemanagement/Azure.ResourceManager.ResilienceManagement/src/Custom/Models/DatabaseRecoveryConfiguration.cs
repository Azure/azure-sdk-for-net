// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Text.Json;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    // Workaround for https://github.com/Azure/typespec-azure/issues/6491
    // and https://github.com/microsoft/typespec/issues/12905.
    // DatabaseRecoveryConfiguration is a shared abstract base without its own discriminator value; keep its constructor protected and dispatch concrete database subtypes.
    // Remove after a generator upgrade provides the abstract base, restricted constructor, subtype dispatch, and unknown-model proxy.
    [PersistableModelProxy(typeof(UnknownDatabaseRecoveryConfiguration))]
    [CodeGenSuppress("DatabaseRecoveryConfiguration", typeof(WorkloadType))]
    [CodeGenSuppress("DeserializeDatabaseRecoveryConfiguration", typeof(JsonElement), typeof(ModelReaderWriterOptions))]
    public abstract partial class DatabaseRecoveryConfiguration
    {
        /// <summary> Initializes a new instance of <see cref="DatabaseRecoveryConfiguration"/>. </summary>
        /// <param name="workloadType"> The workload type represented by this configuration. </param>
        private protected DatabaseRecoveryConfiguration(WorkloadType workloadType) : base(workloadType)
        {
        }

        internal static DatabaseRecoveryConfiguration DeserializeDatabaseRecoveryConfiguration(JsonElement element, ModelReaderWriterOptions options)
        {
            if (element.ValueKind == JsonValueKind.Null)
            {
                return null;
            }
            if (element.TryGetProperty("workloadType"u8, out JsonElement discriminator))
            {
                switch (discriminator.GetString())
                {
                    case "SqlDatabaseInAzureVm":
                        return SqlDatabaseInAzureVmRecoveryConfiguration.DeserializeSqlDatabaseInAzureVmRecoveryConfiguration(element, options);
                    case "SapHanaInAzureVm":
                        return SapHanaInAzureVmRecoveryConfiguration.DeserializeSapHanaInAzureVmRecoveryConfiguration(element, options);
                    case "SapAseInAzureVm":
                        return SapAseInAzureVmRecoveryConfiguration.DeserializeSapAseInAzureVmRecoveryConfiguration(element, options);
                    case "OracleInAzureVm":
                        return OracleInAzureVmRecoveryConfiguration.DeserializeOracleInAzureVmRecoveryConfiguration(element, options);
                }
            }
            return UnknownDatabaseRecoveryConfiguration.DeserializeUnknownDatabaseRecoveryConfiguration(element, options);
        }
    }
}
