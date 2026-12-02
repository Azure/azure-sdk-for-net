// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ComponentModel;
using System.Reflection;
using NUnit.Framework;

namespace Azure.Compute.Batch.Tests.UnitTests
{
    public class BatchNodeOptionTests
    {
        [TestCase(typeof(BatchNodeDeallocateOption))]
        [TestCase(typeof(BatchNodeDeallocationOption))]
        [TestCase(typeof(BatchNodeRebootKind))]
        [TestCase(typeof(BatchNodeReimageOption))]
        public void RetainedDataIsPreservedButHidden(Type optionType)
        {
            PropertyInfo retainedData = optionType.GetProperty("RetainedData", BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(retainedData);
            Assert.AreEqual("retaineddata", retainedData.GetValue(null).ToString());
            Assert.AreEqual(EditorBrowsableState.Never, retainedData.GetCustomAttribute<EditorBrowsableAttribute>().State);
            Assert.IsNull(optionType.GetField("RetainedDataValue", BindingFlags.NonPublic | BindingFlags.Static));
            CollectionAssert.AreEquivalent(
                new[] { "requeue", "terminate", "taskcompletion", "retaineddata" },
                Array.ConvertAll(
                    optionType.GetProperties(BindingFlags.Public | BindingFlags.Static),
                    property => property.GetValue(null).ToString()));
        }
    }
}
