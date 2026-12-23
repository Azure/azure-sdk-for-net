// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microsoft.Azure.WebJobs.Extensions.WebPubSubForSocketIO.Tests
{
    public class UtilitiesTests
    {
        [TestCase('\uFFFD')]
        [TestCase('\uD800')]
        [TestCase('\uDC00')]
        public void ValidateIdentifierRejectsInvalidCharacters(char character)
        {
            var exception = Assert.Throws<ArgumentException>(() =>
                Utilities.ValidateIdentifier("room-" + character + "-suffix", "Room"));

            Assert.AreEqual("Room", exception.ParamName);
        }

        // Some test values cannot be expressed as attribute arguments.
        private static readonly string[] InvalidCharacterSequences = { "room\uD800", "\uDC00\uD800", "\uD800\uD800\uDC00" };

        [TestCaseSource(nameof(InvalidCharacterSequences))]
        public void ValidateIdentifierRejectsInvalidSequences(string name)
        {
            Assert.Throws<ArgumentException>(() => Utilities.ValidateIdentifier(name, "Room"));
        }

        [TestCase("房间\U0001F600")]
        [TestCase(@"literal-\ud800")]
        [TestCase(null)]
        [TestCase("")]
        public void ValidateIdentifierAllowsValidNames(string name)
        {
            Assert.DoesNotThrow(() => Utilities.ValidateIdentifier(name, "Room"));
        }

        [TestCase('\uFFFD')]
        [TestCase('\uD800')]
        [TestCase('\uDC00')]
        public void GetGroupNameRejectsInvalidNamespace(char invalid)
        {
            var exception = Assert.Throws<ArgumentException>(() => Utilities.GetGroupNameByNamespace("/" + invalid));
            Assert.AreEqual("Namespace", exception.ParamName);

            exception = Assert.Throws<ArgumentException>(() => Utilities.GetGroupNameByNamespaceRoom("/" + invalid, "rm"));
            Assert.AreEqual("Namespace", exception.ParamName);
        }

        [TestCase('\uFFFD')]
        [TestCase('\uD800')]
        [TestCase('\uDC00')]
        public void GetGroupNameRejectsInvalidRoom(char character)
        {
            var invalid = character.ToString();
            var exception = Assert.Throws<ArgumentException>(() => Utilities.GetGroupNameByNamespaceRoom("/ns", "rm" + invalid));
            Assert.AreEqual("Room", exception.ParamName);

            exception = Assert.Throws<ArgumentException>(() => Utilities.GetGroupNameByNamespaceRoom("/ns", invalid, "SocketId"));
            Assert.AreEqual("SocketId", exception.ParamName);
        }

        [Test]
        public void GetGroupNameKeepsValidNamesUnchanged()
        {
            Assert.AreEqual("0~L25z~", Utilities.GetGroupNameByNamespace("/ns"));
            Assert.AreEqual("0~L25z~cm0x", Utilities.GetGroupNameByNamespaceRoom("/ns", "rm1"));
            Assert.AreEqual("0~L25z~5oi_6Ze08J-YgA", Utilities.GetGroupNameByNamespaceRoom("/ns", "房间\U0001F600"));
        }

        [TestCase('\uFFFD')]
        [TestCase('\uD800')]
        [TestCase('\uDC00')]
        public void GenerateRoomFilterRejectsInvalidRoomLists(char character)
        {
            var invalid = character.ToString();
            var exception = Assert.Throws<ArgumentException>(() => Utilities.GenerateRoomFilter("/ns", new[] { "rm1", invalid }, null, false));
            Assert.AreEqual("Rooms", exception.ParamName);

            exception = Assert.Throws<ArgumentException>(() => Utilities.GenerateRoomFilter("/ns", new[] { "rm1" }, new[] { "ex1", invalid }, false));
            Assert.AreEqual("ExceptRooms", exception.ParamName);

            exception = Assert.Throws<ArgumentException>(() => Utilities.GenerateRoomFilter("/" + invalid, null, null, true));
            Assert.AreEqual("Namespace", exception.ParamName);
        }

        public static IEnumerable<TestCaseData> GenerateRoomFilterTestCases()
        {
            const string ns = "ns/";

            yield return new TestCaseData(ns, null, null, false).Returns(string.Empty);
            yield return new TestCaseData(ns, null, null, true).Returns("'0~bnMv~' in groups");
            yield return new TestCaseData(ns, new[] { "g1" }, null, false).Returns("'0~bnMv~ZzE' in groups");
            yield return new TestCaseData(ns, new[] { "g1" }, null, true).Returns("'0~bnMv~ZzE' in groups");
            yield return new TestCaseData(ns, null, new[] { "g1" }, false).Returns("not ('0~bnMv~ZzE' in groups)");
            yield return new TestCaseData(ns, null, new[] { "g1" }, true).Returns("'0~bnMv~' in groups and not ('0~bnMv~ZzE' in groups)");
            yield return new TestCaseData(ns, new[] { "g1", "g2" }, null, false).Returns("'0~bnMv~ZzE' in groups or '0~bnMv~ZzI' in groups");
            yield return new TestCaseData(ns, new[] { "g1", "g2" }, Array.Empty<string>(), true).Returns("'0~bnMv~ZzE' in groups or '0~bnMv~ZzI' in groups");
            yield return new TestCaseData(ns, null, new[] { "g1", "g2" }, false).Returns("not ('0~bnMv~ZzE' in groups) and not ('0~bnMv~ZzI' in groups)");
            yield return new TestCaseData(ns, new[] { "g1" }, new[] { "g2" }, false).Returns("'0~bnMv~ZzE' in groups and not ('0~bnMv~ZzI' in groups)");
            yield return new TestCaseData(ns, new[] { "g1", "g2" }, new[] { "g3" }, true).Returns("('0~bnMv~ZzE' in groups or '0~bnMv~ZzI' in groups) and not ('0~bnMv~ZzM' in groups)");
            yield return new TestCaseData(ns, new[] { "g1", "g2" }, new[] { "g3", "g4" }, false).Returns("('0~bnMv~ZzE' in groups or '0~bnMv~ZzI' in groups) and not ('0~bnMv~ZzM' in groups) and not ('0~bnMv~ZzQ' in groups)");
        }

        [TestCaseSource(nameof(GenerateRoomFilterTestCases))]
        public string GenerateRoomFilter(string @namespace, IList<string> rooms, IList<string> exceptRooms, bool containsNamespace)
        {
            return Utilities.GenerateRoomFilter(@namespace, rooms, exceptRooms, containsNamespace);
        }
    }
}
