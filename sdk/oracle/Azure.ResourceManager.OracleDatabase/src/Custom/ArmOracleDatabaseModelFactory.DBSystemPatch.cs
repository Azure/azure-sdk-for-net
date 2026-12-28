// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using System.Linq;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.OracleDatabase.Models
{
    // Preserve the optional parameters shipped in 1.3.0 when the update wrapper is renamed.
    [CodeGenSuppress("OracleDBSystemPatch", typeof(IEnumerable<string>), typeof(IDictionary<string, string>), typeof(DBSystemSourceType?))]
    public static partial class ArmOracleDatabaseModelFactory
    {
        /// <summary> Creates a DB system patch for mocking. </summary>
        /// <param name="zones"> The availability zones. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="dbSystemUpdateSource"> The source of the database for creating a new database. </param>
        /// <returns> A new <see cref="Models.OracleDBSystemPatch"/> instance. </returns>
        public static OracleDBSystemPatch OracleDBSystemPatch(IEnumerable<string> zones = default, IDictionary<string, string> tags = default, DBSystemSourceType? dbSystemUpdateSource = default)
        {
            return new OracleDBSystemPatch((zones ?? new ChangeTrackingList<string>()).ToList(), tags ?? new ChangeTrackingDictionary<string, string>(), dbSystemUpdateSource is null ? default : new DBSystemUpdateProperties(dbSystemUpdateSource, default), default);
        }
    }
}
