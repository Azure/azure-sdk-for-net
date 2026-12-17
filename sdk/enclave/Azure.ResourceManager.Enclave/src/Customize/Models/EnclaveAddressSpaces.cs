// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Azure.ResourceManager.Enclave.Models
{
    // Preserved for backward compatibility with 1.0.0 (2026-04-01) after EnclaveAddressSpacesModel
    // was removed in 2026-10-01-preview.
    /// <summary>
    /// Enclave Address Spaces.
    /// This model was removed in api-version 2026-10-01-preview.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public partial class EnclaveAddressSpaces
    {
        /// <summary> Keeps track of any properties unknown to the library. </summary>
        private protected readonly IDictionary<string, BinaryData> _additionalBinaryDataProperties;

        /// <summary> Initializes a new instance of <see cref="EnclaveAddressSpaces"/>. </summary>
        internal EnclaveAddressSpaces()
        {
        }

        /// <summary> Initializes a new instance of <see cref="EnclaveAddressSpaces"/>. </summary>
        /// <param name="enclaveAddressSpace"> Enclave Address Space. </param>
        /// <param name="managedAddressSpace"> Managed Address Space. </param>
        /// <param name="additionalBinaryDataProperties"> Keeps track of any properties unknown to the library. </param>
        internal EnclaveAddressSpaces(string enclaveAddressSpace, string managedAddressSpace, IDictionary<string, BinaryData> additionalBinaryDataProperties)
        {
            EnclaveAddressSpace = enclaveAddressSpace;
            ManagedAddressSpace = managedAddressSpace;
            _additionalBinaryDataProperties = additionalBinaryDataProperties;
        }

        /// <summary> Enclave Address Space. </summary>
        public string EnclaveAddressSpace { get; }

        /// <summary> Managed Address Space. </summary>
        public string ManagedAddressSpace { get; }
    }
}
