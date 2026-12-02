// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ComponentModel;
using Azure.ResourceManager.NetApp.Models;

namespace Azure.ResourceManager.NetApp
{
    // The spec now generates the GA ETag shape. The remaining custom member restores the
    // GA setter for IsRestoring, which is read-only in the current service contract.
    public partial class NetAppVolumeData
    {
        private NetAppLdapServerType? _ldapServerType;
        private BreakthroughMode? _breakthroughMode;
        private BreakthroughMode? _breakthroughModeOld;

        // The current service API omits this field; retain it for callers using older versions.
        /// <summary> Gets or sets whether subvolumes are enabled. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This property is obsolete and will be removed in a future version.")]
        public EnableNetAppSubvolume? EnableSubvolumes
        {
            get => SubvolumeEnablement.ToLegacy(Properties?.EnableSubvolumes);
            set => (Properties ??= new VolumeProperties()).EnableSubvolumes = SubvolumeEnablement.FromLegacy(value);
        }

        // The new spec marks isRestoring as read-only; restore the GA setter for source compat.
        /// <summary> Restoring. </summary>
        public bool? IsRestoring
        {
            get
            {
                return Properties is null ? default : Properties.IsRestoring;
            }
            [EditorBrowsable(EditorBrowsableState.Never)]
            set
            {
                // Setter retained for backward compatibility; isRestoring is read-only on the
                // service, so the value is not propagated to the request payload.
            }
        }

        // Language and LargeVolumeType must forward to Properties because generated
        // serialization reads and writes them through VolumeProperties.
        /// <summary> Language supported for volume. </summary>
        public NetAppVolumeLanguage? Language
        {
            get => Properties?.Language;
            set => (Properties ??= new VolumeProperties()).Language = value;
        }

        /// <summary> The type of the LDAP server. </summary>
        public NetAppLdapServerType? LdapServerType
        {
            get => _ldapServerType;
            set => _ldapServerType = value;
        }

        /// <summary> Specifies whether volume is a Large Volume or Regular Volume. </summary>
        public LargeVolumeType? LargeVolumeType
        {
            get => Properties?.LargeVolumeType;
            set => (Properties ??= new VolumeProperties()).LargeVolumeType = value;
        }

        /// <summary> Breakthrough mode. </summary>
        public BreakthroughMode? BreakthroughMode
        {
            get => _breakthroughMode;
            set => _breakthroughMode = value;
        }

        /// <summary>
        /// Legacy breakthrough mode field retained for service-compatibility.
        /// Use <see cref="BreakthroughMode"/> for new code.
        /// </summary>
        [Obsolete("Use BreakthroughMode instead.")]
        public BreakthroughMode? BreakthroughModeOld
        {
            get => _breakthroughModeOld;
            set => _breakthroughModeOld = value;
        }
    }
}
