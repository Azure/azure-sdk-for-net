// Copyright (c) .NET Foundation. All rights reserved.
// Licensed under the MIT License. See License.txt in the project root for license information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Core;
using Azure.Messaging.WebPubSub;
using Moq;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Microsoft.Azure.WebJobs.Extensions.WebPubSubForSocketIO.Tests
{
    public class SocketIOAsyncCollectorTests
    {
        private Mock<WebPubSubServiceClient> _service;
        private SocketLifetimeStore _socketLifetimeStore;
        private WebPubSubForSocketIOAsyncCollector _collector;

        public SocketIOAsyncCollectorTests()
        {
        }

        [SetUp]
        public void Init()
        {
            _service = new();
            _socketLifetimeStore = new();
            _collector = new(new WebPubSubForSocketIOService(_service.Object), _socketLifetimeStore);
        }

        [Test]
        public void NullServiceThrows()
        {
            Assert.Throws<ArgumentNullException>(() => new WebPubSubForSocketIOAsyncCollector(null, null));
        }

        [Test]
        public void NullServiceThrows2()
        {
            Assert.Throws<ArgumentNullException>(() => new WebPubSubForSocketIOAsyncCollector(new WebPubSubForSocketIOService(_service.Object), null));
        }

        [Test]
        public void NullWebPubSubActionThrows()
        {
            Assert.ThrowsAsync<ArgumentNullException>(async () => await _collector.AddAsync(null));
        }

        [TestCase("rm", "0~L25z~cm0")]
        [TestCase("房间\U0001F600", "0~L25z~5oi_6Ze08J-YgA")]
        public async Task SendToRoomTest(string room, string group)
        {
            await _collector.AddAsync(SocketIOAction.CreateSendToRoomsAction(new[] { room }, "event", new string[] { "abc" }, @namespace: "/ns"));
            _service.Verify(x => x.SendToGroupAsync(group, It.Is<RequestContent>(c =>
            AssertContentData(c, "42/ns,[\"event\",\"abc\"]")),
            ContentType.TextPlain, It.IsAny<IList<string>>(), "", It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [Test]
        public async Task SendToRoomParameterlessTest()
        {
            await _collector.AddAsync(SocketIOAction.CreateSendToRoomsAction(new[] { "rm" }, "event", null, @namespace: "/ns"));
            _service.Verify(x => x.SendToGroupAsync("0~L25z~cm0", It.Is<RequestContent>(c =>
            AssertContentData(c, "42/ns,[\"event\"]")),
            ContentType.TextPlain, It.IsAny<IList<string>>(), "", It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [Test]
        public async Task SendToRoomExcludeTest()
        {
            await _collector.AddAsync(SocketIOAction.CreateSendToRoomsAction(new[] { "rm" }, "event", new string[] { "abc" }, new[] { "sid" }, @namespace: "/ns"));
            _service.Verify(x => x.SendToGroupAsync("0~L25z~cm0", It.Is<RequestContent>(c =>
            AssertContentData(c, "42/ns,[\"event\",\"abc\"]")),
            ContentType.TextPlain, It.IsAny<IList<string>>(), "not ('0~L25z~c2lk' in groups)", It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [Test]
        public async Task SendToRoomWithComplexTest()
        {
            await _collector.AddAsync(SocketIOAction.CreateSendToRoomsAction(new[] { "rm" }, "event", new object[] { 1, "abc", new { a = 1, b = true } }, @namespace: "/ns"));
            _service.Verify(x => x.SendToGroupAsync("0~L25z~cm0", It.Is<RequestContent>(c =>
            AssertContentData(c, "42/ns,[\"event\",1,\"abc\",{\"a\":1,\"b\":true}]")),
            ContentType.TextPlain, It.IsAny<IList<string>>(), "", It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [Test]
        public async Task SendToRoomCtsTest()
        {
            using var cts = new CancellationTokenSource(1000);
            await _collector.AddAsync(SocketIOAction.CreateSendToRoomsAction(new[] { "rm" }, "event", new string[] { "abc" }, @namespace: "/ns"), cts.Token);
            _service.Verify(x => x.SendToGroupAsync("0~L25z~cm0", It.Is<RequestContent>(c =>
            AssertContentData(c, "42/ns,[\"event\",\"abc\"]")), ContentType.TextPlain, It.IsAny<IList<string>>(), "", It.Is<RequestContext>(x => x.CancellationToken == cts.Token)), Times.Once);
        }

        [Test]
        public async Task SendToRoomsTest()
        {
            await _collector.AddAsync(SocketIOAction.CreateSendToRoomsAction(new[] { "rm", "rm2" }, "ev", new string[] { "abc" }, @namespace: "/ns"));
            _service.Verify(x => x.SendToAllAsync(It.Is<RequestContent>(c =>
            AssertContentData(c, "42/ns,[\"ev\",\"abc\"]")),
            ContentType.TextPlain, It.IsAny<IList<string>>(), It.Is<string>(f => f == "'0~L25z~cm0' in groups or '0~L25z~cm0y' in groups"), It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [Test]
        public async Task SendToRoomsExceptTest()
        {
            await _collector.AddAsync(SocketIOAction.CreateSendToRoomsAction(new[] { "rm", "rm2" }, "ev", new string[] { "abc" }, new[] { "ex1" }, @namespace: "/ns"));
            _service.Verify(x => x.SendToAllAsync(It.Is<RequestContent>(c =>
            AssertContentData(c, "42/ns,[\"ev\",\"abc\"]")),
            ContentType.TextPlain, It.IsAny<IList<string>>(), It.Is<string>(f => f == "('0~L25z~cm0' in groups or '0~L25z~cm0y' in groups) and not ('0~L25z~ZXgx' in groups)"), It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [Test]
        public async Task SendToRoomsMultipleExceptTest()
        {
            await _collector.AddAsync(SocketIOAction.CreateSendToRoomsAction(new[] { "rm", "rm2" }, "ev", new string[] { "abc" }, new[] { "ex1", "ex2" }, @namespace: "/ns"));
            _service.Verify(x => x.SendToAllAsync(It.Is<RequestContent>(c =>
            AssertContentData(c, "42/ns,[\"ev\",\"abc\"]")),
            ContentType.TextPlain, It.IsAny<IList<string>>(), It.Is<string>(f => f == "('0~L25z~cm0' in groups or '0~L25z~cm0y' in groups) and not ('0~L25z~ZXgx' in groups) and not ('0~L25z~ZXgy' in groups)"), It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [Test]
        public async Task SendToLocalSocketTest()
        {
            // Simulate the socket is in local
            _socketLifetimeStore.AddSocket("socket1", "/ns", "conn1");
            await _collector.AddAsync(SocketIOAction.CreateSendToSocketAction("socket1", "event", new string[] { "abc" }, @namespace: "/ns"));
            _service.Verify(x => x.SendToConnectionAsync("conn1", It.Is<RequestContent>(c =>
            AssertContentData(c, "42/ns,[\"event\",\"abc\"]")),
            ContentType.TextPlain, It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [Test]
        public async Task SendToGlobalSocketTest()
        {
            await _collector.AddAsync(SocketIOAction.CreateSendToSocketAction("socket1", "event", new string[] { "abc" }, @namespace: "/ns"));
            _service.Verify(x => x.SendToGroupAsync("0~L25z~c29ja2V0MQ", It.Is<RequestContent>(c =>
            AssertContentData(c, "42/ns,[\"event\",\"abc\"]")),
            ContentType.TextPlain, It.IsAny<IList<string>>(), null, It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [Test]
        public async Task SendToNamespaceTest()
        {
            await _collector.AddAsync(SocketIOAction.CreateSendToNamespaceAction("event", new string[] { "abc" }, @namespace: "/ns"));
            _service.Verify(x => x.SendToGroupAsync("0~L25z~", It.Is<RequestContent>(c =>
            AssertContentData(c, "42/ns,[\"event\",\"abc\"]")),
            ContentType.TextPlain, It.IsAny<IList<string>>(), "", It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [Test]
        public async Task SendToNamespaceTestExclude()
        {
            await _collector.AddAsync(SocketIOAction.CreateSendToNamespaceAction("event", new string[] { "abc" }, new string[] { "sid" }, @namespace: "/ns"));
            _service.Verify(x => x.SendToGroupAsync("0~L25z~", It.Is<RequestContent>(c =>
            AssertContentData(c, "42/ns,[\"event\",\"abc\"]")),
            ContentType.TextPlain, It.IsAny<IList<string>>(), "not ('0~L25z~c2lk' in groups)", It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [Test]
        public async Task AddLocalSocketToRoomTest()
        {
            _socketLifetimeStore.AddSocket("socket1", "/ns", "conn1");
            await _collector.AddAsync(SocketIOAction.CreateAddSocketToRoomAction("socket1", "rm1", "/ns"));
            _service.Verify(x => x.AddConnectionToGroupAsync("0~L25z~cm0x", "conn1", It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [TestCase("rm1", "0~L25z~cm0x")]
        [TestCase("房间\U0001F600", "0~L25z~5oi_6Ze08J-YgA")]
        public async Task AddGlobalSocketToRoomTest(string room, string group)
        {
            await _collector.AddAsync(SocketIOAction.CreateAddSocketToRoomAction("socket1", room, "/ns"));
            _service.Verify(x => x.AddConnectionsToGroupsAsync(It.Is<IEnumerable<string>>(x => x.Contains(group)), "'0~L25z~c29ja2V0MQ' in groups", It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [TestCase("\uFFFD", "/ns", "socket1", "Room")]
        [TestCase("rm1", "/\uFFFD", "socket1", "Namespace")]
        [TestCase("rm1", "/ns", "socket\uFFFD", "SocketId")]
        public void AddSocketToRoomRejectsInvalidIdentifier(string room, string socketNamespace, string socketId, string parameterName)
        {
            var action = SocketIOAction.CreateAddSocketToRoomAction(socketId, room, socketNamespace);

            var exception = Assert.ThrowsAsync<ArgumentException>(() => _collector.AddAsync(action));

            Assert.AreEqual(parameterName, exception.ParamName);
            _service.VerifyNoOtherCalls();
        }

        [TestCase(false)]
        [TestCase(true)]
        public void AddSocketToRoomRejectsInvalidRoom(bool cached)
        {
            if (cached)
            {
                _socketLifetimeStore.AddSocket("socket1", "/ns", "conn1");
            }
            var action = SocketIOAction.CreateAddSocketToRoomAction("socket1", "\uD800", "/ns");

            var exception = Assert.ThrowsAsync<ArgumentException>(() => _collector.AddAsync(action));

            Assert.AreEqual("Room", exception.ParamName);
            _service.VerifyNoOtherCalls();
        }

        [TestCase('\uFFFD')]
        [TestCase('\uD800')]
        public void AddSocketToRoomRejectsInvalidCachedNamespace(char character)
        {
            _socketLifetimeStore.AddSocket("socket1", "/" + character, "conn1");
            var action = SocketIOAction.CreateAddSocketToRoomAction("socket1", "rm1", "/ns");

            var exception = Assert.ThrowsAsync<InvalidOperationException>(() => _collector.AddAsync(action));

            StringAssert.Contains("cached namespace", exception.Message);
            _service.VerifyNoOtherCalls();
        }

        [Test]
        public void AddSocketToRoomValidatesChangesAfterConversion()
        {
            var input = JObject.Parse(@"{ actionName: ""addSocketToRoom"", socketId: ""socket1"", room: ""rm1"" }");
            var action = (AddSocketToRoomAction)WebPubSubForSocketIOConfigProvider.ConvertToSocketIOAction(input);
            action.Room = "\uFFFD";

            Assert.ThrowsAsync<ArgumentException>(() => _collector.AddAsync(action));

            _service.VerifyNoOtherCalls();
        }

        [TestCase("rm1", "0~L25z~cm0x")]
        [TestCase("房间\U0001F600", "0~L25z~5oi_6Ze08J-YgA")]
        public async Task RemoveLocalSocketToRoomTest(string room, string group)
        {
            _socketLifetimeStore.AddSocket("socket1", "/ns", "conn1");
            await _collector.AddAsync(SocketIOAction.CreateRemoveSocketFromRoomAction("socket1", room, "/ns"));
            _service.Verify(x => x.RemoveConnectionFromGroupAsync(group, "conn1", It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [Test]
        public async Task RemoveGlobalSocketToRoomTest()
        {
            await _collector.AddAsync(SocketIOAction.CreateRemoveSocketFromRoomAction("socket1", "rm1", "/ns"));
            _service.Verify(x => x.RemoveConnectionsFromGroupsAsync(It.Is<IEnumerable<string>>(x => x.Contains("0~L25z~cm0x")), "'0~L25z~c29ja2V0MQ' in groups", It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [Test]
        public async Task DisconnectSocketsTest()
        {
            await _collector.AddAsync(SocketIOAction.CreateDisconnectSocketsAction(new[] { "socket1", "socket2" }, false, @namespace: "/ns"));
            _service.Verify(x => x.SendToAllAsync(It.Is<RequestContent>(c => AssertContentData(c, "41/ns,")),
                ContentType.TextPlain,
                It.IsAny<IList<string>>(),
                It.Is<string>(f => f == "'0~L25z~c29ja2V0MQ' in groups or '0~L25z~c29ja2V0Mg' in groups"),
                It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [Test]
        public async Task DisconnectSocketsInDefaultNsTest()
        {
            await _collector.AddAsync(SocketIOAction.CreateDisconnectSocketsAction(new[] { "socket1", "socket2" }, false));
            _service.Verify(x => x.SendToAllAsync(It.Is<RequestContent>(c => AssertContentData(c, "41")),
                ContentType.TextPlain,
                It.IsAny<IList<string>>(),
                It.Is<string>(f => f == "'0~Lw~c29ja2V0MQ' in groups or '0~Lw~c29ja2V0Mg' in groups"),
                It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [Test]
        public async Task DisconnectNamespaceTest()
        {
            await _collector.AddAsync(SocketIOAction.CreateDisconnectSocketsAction(null, false, @namespace: "/ns"));
            _service.Verify(x => x.SendToAllAsync(It.Is<RequestContent>(c => AssertContentData(c, "41/ns,")),
                ContentType.TextPlain,
                It.IsAny<IList<string>>(),
                It.Is<string>(f => f == "'0~L25z~' in groups"),
                It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [Test]
        public async Task DisconnectSocketsAndCloseConnectionTest()
        {
            await _collector.AddAsync(SocketIOAction.CreateDisconnectSocketsAction(new[] { "socket1", "socket2" }, true, @namespace: "/ns"));
            _service.Verify(x => x.SendToAllAsync(It.Is<RequestContent>(c => AssertContentData(c, "41/ns,{\"close\":true}")),
                ContentType.TextPlain,
                It.IsAny<IList<string>>(),
                It.Is<string>(f => f == "'0~L25z~c29ja2V0MQ' in groups or '0~L25z~c29ja2V0Mg' in groups"),
                It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [TestCase('\uFFFD', false)]
        [TestCase('\uD800', false)]
        [TestCase('\uDC00', false)]
        [TestCase('\uFFFD', true)]
        [TestCase('\uD800', true)]
        public void RemoveSocketFromRoomRejectsInvalidRoom(char character, bool cached)
        {
            if (cached)
            {
                _socketLifetimeStore.AddSocket("socket1", "/ns", "conn1");
            }
            var action = SocketIOAction.CreateRemoveSocketFromRoomAction("socket1", "rm" + character, "/ns");

            var exception = Assert.ThrowsAsync<ArgumentException>(() => _collector.AddAsync(action));

            Assert.AreEqual("Room", exception.ParamName);
            _service.VerifyNoOtherCalls();
        }

        [TestCase('\uFFFD', false)]
        [TestCase('\uD800', false)]
        [TestCase('\uFFFD', true)]
        [TestCase('\uD800', true)]
        public void RemoveSocketFromRoomRejectsInvalidNamespaceAndSocketId(char character, bool cached)
        {
            if (cached)
            {
                _socketLifetimeStore.AddSocket("socket1", "/ns", "conn1");
                _socketLifetimeStore.AddSocket("socket" + character, "/ns", "conn2");
            }

            var exception = Assert.ThrowsAsync<ArgumentException>(() =>
                _collector.AddAsync(SocketIOAction.CreateRemoveSocketFromRoomAction("socket1", "rm1", "/ns" + character)));
            Assert.AreEqual("Namespace", exception.ParamName);

            exception = Assert.ThrowsAsync<ArgumentException>(() =>
                _collector.AddAsync(SocketIOAction.CreateRemoveSocketFromRoomAction("socket" + character, "rm1", "/ns")));
            Assert.AreEqual("SocketId", exception.ParamName);

            _service.VerifyNoOtherCalls();
        }

        [TestCase('\uFFFD')]
        [TestCase('\uD800')]
        public void RemoveSocketFromRoomRejectsInvalidCachedNamespace(char character)
        {
            _socketLifetimeStore.AddSocket("socket1", "/" + character, "conn1");
            var action = SocketIOAction.CreateRemoveSocketFromRoomAction("socket1", "rm1", "/ns");

            var exception = Assert.ThrowsAsync<InvalidOperationException>(() => _collector.AddAsync(action));

            StringAssert.Contains("cached namespace", exception.Message);
            _service.VerifyNoOtherCalls();
        }

        [TestCase('\uFFFD')]
        [TestCase('\uD800')]
        [TestCase('\uDC00')]
        public void DisconnectSocketsRejectsInvalidRoomsAndNamespace(char character)
        {
            var exception = Assert.ThrowsAsync<ArgumentException>(() =>
                _collector.AddAsync(SocketIOAction.CreateDisconnectSocketsAction(new[] { "socket1", "socket" + character }, false, @namespace: "/ns")));
            Assert.AreEqual("Rooms", exception.ParamName);

            exception = Assert.ThrowsAsync<ArgumentException>(() =>
                _collector.AddAsync(SocketIOAction.CreateDisconnectSocketsAction(null, true, @namespace: "/ns" + character)));
            Assert.AreEqual("Namespace", exception.ParamName);

            _service.VerifyNoOtherCalls();
        }

        [Test]
        public async Task DisconnectSocketsWithValidUnicodeRoomTest()
        {
            await _collector.AddAsync(SocketIOAction.CreateDisconnectSocketsAction(new[] { "房间\U0001F600" }, false, @namespace: "/ns"));
            _service.Verify(x => x.SendToAllAsync(It.Is<RequestContent>(c => AssertContentData(c, "41/ns,")),
                ContentType.TextPlain,
                It.IsAny<IList<string>>(),
                "'0~L25z~5oi_6Ze08J-YgA' in groups",
                It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [TestCase('\uFFFD')]
        [TestCase('\uD800')]
        [TestCase('\uDC00')]
        public void SendToNamespaceRejectsInvalidNamespaceAndExceptRooms(char character)
        {
            var exception = Assert.ThrowsAsync<ArgumentException>(() =>
                _collector.AddAsync(SocketIOAction.CreateSendToNamespaceAction("event", null, @namespace: "/ns" + character)));
            Assert.AreEqual("Namespace", exception.ParamName);

            exception = Assert.ThrowsAsync<ArgumentException>(() =>
                _collector.AddAsync(SocketIOAction.CreateSendToNamespaceAction("event", null, new[] { "ex1", "ex" + character }, @namespace: "/ns")));
            Assert.AreEqual("ExceptRooms", exception.ParamName);

            _service.VerifyNoOtherCalls();
        }

        [Test]
        public async Task SendToNamespaceWithValidUnicodeExceptRoomTest()
        {
            await _collector.AddAsync(SocketIOAction.CreateSendToNamespaceAction("event", null, new[] { "房间\U0001F600" }, @namespace: "/ns"));
            _service.Verify(x => x.SendToGroupAsync("0~L25z~", It.IsAny<RequestContent>(),
                ContentType.TextPlain, It.IsAny<IList<string>>(), "not ('0~L25z~5oi_6Ze08J-YgA' in groups)", It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [TestCase('\uFFFD')]
        [TestCase('\uD800')]
        [TestCase('\uDC00')]
        public void SendToRoomsRejectsInvalidRooms(char character)
        {
            var invalid = "rm" + character;

            // Single room uses SendToGroup, multiple rooms use a filter.
            var exception = Assert.ThrowsAsync<ArgumentException>(() =>
                _collector.AddAsync(SocketIOAction.CreateSendToRoomsAction(new[] { invalid }, "event", null, @namespace: "/ns")));
            Assert.AreEqual("Rooms", exception.ParamName);

            exception = Assert.ThrowsAsync<ArgumentException>(() =>
                _collector.AddAsync(SocketIOAction.CreateSendToRoomsAction(new[] { "rm1", invalid }, "event", null, @namespace: "/ns")));
            Assert.AreEqual("Rooms", exception.ParamName);

            exception = Assert.ThrowsAsync<ArgumentException>(() =>
                _collector.AddAsync(SocketIOAction.CreateSendToRoomsAction(new[] { "rm1" }, "event", null, new[] { invalid }, @namespace: "/ns")));
            Assert.AreEqual("ExceptRooms", exception.ParamName);

            exception = Assert.ThrowsAsync<ArgumentException>(() =>
                _collector.AddAsync(SocketIOAction.CreateSendToRoomsAction(new[] { "rm1", "rm2" }, "event", null, new[] { invalid }, @namespace: "/ns")));
            Assert.AreEqual("ExceptRooms", exception.ParamName);

            exception = Assert.ThrowsAsync<ArgumentException>(() =>
                _collector.AddAsync(SocketIOAction.CreateSendToRoomsAction(new[] { "rm1" }, "event", null, @namespace: "/ns" + character)));
            Assert.AreEqual("Namespace", exception.ParamName);

            _service.VerifyNoOtherCalls();
        }

        [Test]
        public async Task SendToRoomsWithValidUnicodeRoomsTest()
        {
            await _collector.AddAsync(SocketIOAction.CreateSendToRoomsAction(new[] { "rm1", "房间\U0001F600" }, "ev", null, new[] { "\U0001F600" }, @namespace: "/ns"));
            _service.Verify(x => x.SendToAllAsync(It.IsAny<RequestContent>(),
                ContentType.TextPlain, It.IsAny<IList<string>>(),
                "('0~L25z~cm0x' in groups or '0~L25z~5oi_6Ze08J-YgA' in groups) and not ('0~L25z~8J-YgA' in groups)",
                It.Is<RequestContext>(x => x.CancellationToken == default)), Times.Once);
        }

        [TestCase('\uFFFD', false)]
        [TestCase('\uD800', false)]
        [TestCase('\uDC00', false)]
        [TestCase('\uFFFD', true)]
        [TestCase('\uD800', true)]
        public void SendToSocketRejectsInvalidSocketIdAndNamespace(char character, bool cached)
        {
            if (cached)
            {
                _socketLifetimeStore.AddSocket("socket1", "/ns", "conn1");
                _socketLifetimeStore.AddSocket("socket" + character, "/ns", "conn2");
            }

            var exception = Assert.ThrowsAsync<ArgumentException>(() =>
                _collector.AddAsync(SocketIOAction.CreateSendToSocketAction("socket" + character, "event", null, @namespace: "/ns")));
            Assert.AreEqual("SocketId", exception.ParamName);

            exception = Assert.ThrowsAsync<ArgumentException>(() =>
                _collector.AddAsync(SocketIOAction.CreateSendToSocketAction("socket1", "event", null, @namespace: "/ns" + character)));
            Assert.AreEqual("Namespace", exception.ParamName);

            _service.VerifyNoOtherCalls();
        }

        // Output bindings from non-.NET functions arrive as JSON.
        [TestCase(@"{ actionName: ""removeSocketFromRoom"", socketId: ""socket1"", room: ""\ud800"" }", "Room")]
        [TestCase(@"{ actionName: ""removeSocketFromRoom"", socketId: ""socket1"", room: ""\ufffd"" }", "Room")]
        [TestCase(@"{ actionName: ""sendToRooms"", rooms: [""\ud800""], eventName: ""ev"" }", "Rooms")]
        [TestCase(@"{ actionName: ""sendToRooms"", rooms: [""rm1"", ""rm2""], exceptRooms: [""\ud800""], eventName: ""ev"" }", "ExceptRooms")]
        [TestCase(@"{ actionName: ""sendToNamespace"", namespace: ""/\ud800"", eventName: ""ev"" }", "Namespace")]
        [TestCase(@"{ actionName: ""sendToSocket"", socketId: ""\ud800"", eventName: ""ev"" }", "SocketId")]
        [TestCase(@"{ actionName: ""disconnectSockets"", rooms: [""\ud800""] }", "Rooms")]
        public void JsonActionsRejectInvalidIdentifiers(string json, string parameterName)
        {
            var action = WebPubSubForSocketIOConfigProvider.ConvertToSocketIOAction(JObject.Parse(json));

            var exception = Assert.ThrowsAsync<ArgumentException>(() => _collector.AddAsync(action));

            Assert.AreEqual(parameterName, exception.ParamName);
            _service.VerifyNoOtherCalls();
        }

        private bool AssertContentData(RequestContent content, string expected)
        {
            using var ms = new MemoryStream();
            content.WriteTo(ms, default);
            return expected == Encoding.UTF8.GetString(ms.ToArray());
        }
    }
}
