// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.ResourceManager.Cdn.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Cdn.Tests.Unit
{
    public class AfdServerTlsGroupTests
    {
        [TestCase("SecP256r1MLKEM768")]
        [TestCase("SecP384r1MLKEM1024")]
        [TestCase("X25519MLKEM768")]
        public void HybridGroupsPreserveWireValues(string wireValue)
        {
            (AfdServerTlsGroup legacy, AfdServerTlsGroup current) = wireValue switch
            {
                "SecP256r1MLKEM768" => (AfdServerTlsGroup.SecP256r1MLKEM768, AfdServerTlsGroup.Secp256r1MlKem768),
                "SecP384r1MLKEM1024" => (AfdServerTlsGroup.SecP384r1MLKEM1024, AfdServerTlsGroup.Secp384r1MlKem1024),
                _ => (AfdServerTlsGroup.X25519MLKEM768, AfdServerTlsGroup.X25519MlKem768),
            };

            Assert.AreEqual(wireValue, legacy.ToString());
            Assert.AreEqual(wireValue, current.ToString());
        }
    }
}
