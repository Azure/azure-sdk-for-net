// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.NetApp.Models
{
    // Preserve 1.21.0 GA optional parameter defaults and null-safe AllowedClients initialization (generated ctor calls allowedClients.ToList()).
    [CodeGenSuppress(
        "ElasticExportPolicyRule",
        typeof(int?),
        typeof(ElasticUnixAccessRule?),
        typeof(ElasticNfsv3Access?),
        typeof(ElasticNfsv4Access?),
        typeof(IEnumerable<string>),
        typeof(ElasticRootAccess?))]
    public partial class ElasticExportPolicyRule
    {
        // Preserve 1.21.0 GA optional parameter defaults and initialize AllowedClients with ChangeTrackingList when null.
        /// <summary> Initializes a new instance of <see cref="ElasticExportPolicyRule"/>. </summary>
        /// <param name="ruleIndex"> Order index. </param>
        /// <param name="unixAccessRule"> Read only / Read and write access. </param>
        /// <param name="nfsv3"> Allows NFSv3 protocol. Enable only for NFSv3 type volumes. </param>
        /// <param name="nfsv4"> Allows NFSv4 protocol. Enable only for NFSv4 type volumes. </param>
        /// <param name="allowedClients"> Client ingress specification as comma separated string with IPv4 CIDRs, IPv4 host addresses and host names. </param>
        /// <param name="rootAccess"> Indicates whether root access to the volume is granted to clients affected by this rule. </param>
        public ElasticExportPolicyRule(
            int? ruleIndex = default,
            ElasticUnixAccessRule? unixAccessRule = default,
            ElasticNfsv3Access? nfsv3 = default,
            ElasticNfsv4Access? nfsv4 = default,
            IEnumerable<string> allowedClients = null,
            ElasticRootAccess? rootAccess = default)
        {
            RuleIndex = ruleIndex;
            UnixAccessRule = unixAccessRule;
            Nfsv3 = nfsv3;
            Nfsv4 = nfsv4;
            AllowedClients = allowedClients is null ? (IList<string>)new ChangeTrackingList<string>() : new List<string>(allowedClients);
            RootAccess = rootAccess;
        }
    }
}
