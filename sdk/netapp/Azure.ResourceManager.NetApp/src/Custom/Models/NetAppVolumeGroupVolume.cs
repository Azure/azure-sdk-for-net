// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

// Backward-compat wrapper for the GA IsRestoring setter. Other VolumeProperties
// members are flattened by TypeSpec.

#nullable disable

using System;
using System.ComponentModel;

namespace Azure.ResourceManager.NetApp.Models
{
    public partial class NetAppVolumeGroupVolume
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

        /// <summary> Restoring. </summary>
        public bool? IsRestoring
        {
            get => Properties is null ? default : Properties.IsRestoring;
            set { /* setter kept for backward compat; value is read-only from service */ }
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
