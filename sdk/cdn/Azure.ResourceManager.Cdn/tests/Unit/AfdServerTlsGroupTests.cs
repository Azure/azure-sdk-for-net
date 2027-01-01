// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Reflection;
using Azure.ResourceManager.Cdn.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Cdn.Tests.Unit
{
    public class AfdServerTlsGroupTests
    {
        [TestCase("SecP256r1MLKEM768")]
        [TestCase("SecP384r1MLKEM1024")]
        [TestCase("X25519MLKEM768")]
        public void HybridGroupsPreserveGaLookupAndWireValues(string wireValue)
        {
            PropertyInfo property = typeof(AfdServerTlsGroup).GetProperty(wireValue, BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase);
            Assert.AreEqual(wireValue, property?.Name);
            Assert.AreEqual(wireValue, property?.GetValue(null)?.ToString());
        }
    }
}
