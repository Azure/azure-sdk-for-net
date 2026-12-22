// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Text.Json;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    // Workaround for https://github.com/Azure/typespec-azure/issues/6491
    // and https://github.com/microsoft/typespec/issues/12905.
    // DatabaseRecoveryConfig is a shared abstract base without its own discriminator value; keep its constructor protected and dispatch concrete database subtypes.
    // Remove after a generator upgrade provides the abstract base, restricted constructor, subtype dispatch, and unknown-model proxy.
    [PersistableModelProxy(typeof(UnknownDatabaseRecoveryConfig))]
    [CodeGenSuppress("DatabaseRecoveryConfig", typeof(WorkloadType))]
    [CodeGenSuppress("DeserializeDatabaseRecoveryConfig", typeof(JsonElement), typeof(ModelReaderWriterOptions))]
    public abstract partial class DatabaseRecoveryConfig
    {
        /// <summary> Initializes a new instance of <see cref="DatabaseRecoveryConfig"/>. </summary>
        /// <param name="workloadType"> The workload type represented by this configuration. </param>
        private protected DatabaseRecoveryConfig(WorkloadType workloadType) : base(workloadType)
        {
        }

        internal static DatabaseRecoveryConfig DeserializeDatabaseRecoveryConfig(JsonElement element, ModelReaderWriterOptions options)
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
                        return SqlDatabaseInAzureVmRecoveryConfig.DeserializeSqlDatabaseInAzureVmRecoveryConfig(element, options);
                    case "SapHanaInAzureVm":
                        return SapHanaInAzureVmRecoveryConfig.DeserializeSapHanaInAzureVmRecoveryConfig(element, options);
                    case "SapAseInAzureVm":
                        return SapAseInAzureVmRecoveryConfig.DeserializeSapAseInAzureVmRecoveryConfig(element, options);
                    case "OracleInAzureVm":
                        return OracleInAzureVmRecoveryConfig.DeserializeOracleInAzureVmRecoveryConfig(element, options);
                }
            }
            return UnknownDatabaseRecoveryConfig.DeserializeUnknownDatabaseRecoveryConfig(element, options);
        }
    }
}
