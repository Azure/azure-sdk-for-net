// Copyright (c) .NET Foundation. All rights reserved.
// Licensed under the MIT License. See License.txt in the project root for license information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Azure.WebPubSub.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

using SystemJson = System.Text.Json;

namespace Microsoft.Azure.WebJobs.Extensions.WebPubSubForSocketIO.Tests
{
    public class JObjectTests
    {
        public JObjectTests()
        {
            WebPubSubForSocketIOConfigProvider.RegisterJsonConverter();
        }

        [TestCase(nameof(SendToNamespaceAction))]
        [TestCase(nameof(SendToRoomsAction))]
        [TestCase(nameof(SendToSocketAction))]
        [TestCase(nameof(AddSocketToRoomAction))]
        [TestCase(nameof(RemoveSocketFromRoomAction))]
        [TestCase(nameof(DisconnectSocketsAction))]
        public void TestOutputConvert(string actionName)
        {
            var input = @"{ ""actionName"":""{0}"",""namespace"":""ns"", ""data"":[""test""]}";

            var replacedInput = input.Replace("{0}", actionName.Substring(0, actionName.IndexOf("Action")));

            var jObject = JObject.Parse(replacedInput);

            var converted = WebPubSubForSocketIOConfigProvider.ConvertToSocketIOAction(jObject);

            Assert.AreEqual(actionName, converted.ActionName.ToString());
        }

        [TestCase("SocketIOAction")]
        [TestCase("unknown")]
        public void TestInvalidSocketIOActionConvert(string actionName)
        {
            var input = @"{ ""actionName"":""{0}"",""userId"":""user"", ""group"":""group1"",""connectionId"":""connection"",""data"":""test"",""dataType"":""text"", ""reason"":""close"", ""excluded"":[""aa"",""bb""]}";

            var replacedInput = input.Replace("{0}", actionName);

            var jObject = JObject.Parse(replacedInput);

            // Throws excpetion of not able to de-serialize to abstract class.
            var ex = Assert.Throws<ArgumentException>(() => WebPubSubForSocketIOConfigProvider.ConvertToSocketIOAction(jObject));
            Assert.AreEqual($"Not supported SocketIOAction: {actionName}.", ex.Message);
        }

        [TestCase]
        public void TestSendToNamespace_Valid()
        {
            var input = @"{ actionName : ""sendToNamespace"", eventName: ""event"", parameters: [""data1"", ""data2""]}";
            var converted = (SendToNamespaceAction)WebPubSubForSocketIOConfigProvider.ConvertToSocketIOAction(JObject.Parse(input));

            Assert.AreEqual("event", converted.EventName);
            Assert.AreEqual("data1", converted.Parameters[0]);
            Assert.AreEqual("data2", converted.Parameters[1]);
        }

        [TestCase]
        public void TestSendToNamespace_ValidComplexData()
        {
            var input = @"{ actionName : ""sendToNamespace"",  eventName: ""event"", parameters: [1, ""2"", {""a"":true}]}";
            var converted = (SendToNamespaceAction)WebPubSubForSocketIOConfigProvider.ConvertToSocketIOAction(JObject.Parse(input));

            Assert.AreEqual("event", converted.EventName);
            Assert.AreEqual(1, converted.Parameters[0]);
            Assert.AreEqual("2", converted.Parameters[1]);
            Assert.AreEqual(true, (bool)((JObject)converted.Parameters[2])["a"]);
        }

        [TestCase]
        public void TestSendToNamespace_InvalidData()
        {
            var input = @"{ actionName : ""sendToNamespace"",  eventName: ""event"", parameters: 2}";
            var jObject = JObject.Parse(input);

            Assert.Throws<ArgumentException>(() => WebPubSubForSocketIOConfigProvider.ConvertToSocketIOAction(jObject));
        }

        [TestCase]
        public void TestSendToRooms_Valid()
        {
            var input = @"{ actionName : ""sendToRooms"", rooms: [""rma"", ""rmb""], eventName: ""event"", parameters: [1, ""2"", {""a"":true}]}";
            var converted = (SendToRoomsAction)WebPubSubForSocketIOConfigProvider.ConvertToSocketIOAction(JObject.Parse(input));

            Assert.AreEqual("event", converted.EventName);
            Assert.AreEqual("rma", converted.Rooms[0]);
            Assert.AreEqual("rmb", converted.Rooms[1]);
            Assert.AreEqual(1, converted.Parameters[0]);
            Assert.AreEqual("2", converted.Parameters[1]);
            Assert.AreEqual(true, (bool)((JObject)converted.Parameters[2])["a"]);
        }

        [TestCase]
        public void TestSendToRooms_InvalidRoom()
        {
            var input = @"{ actionName : ""sendToRooms"", rooms: ""abc"", eventName: ""event"", parameters: [""data1"", ""data2""]}";
            var jObject = JObject.Parse(input);
            Assert.Throws<ArgumentException>(() => WebPubSubForSocketIOConfigProvider.ConvertToSocketIOAction(jObject));
        }

        [TestCase]
        public void TestSendToSocket_Valid()
        {
            var input = @"{ actionName : ""sendToSocket"", socketId: ""sid"", eventName: ""event"", parameters: [""data1"", ""data2""]}";
            var converted = (SendToSocketAction)WebPubSubForSocketIOConfigProvider.ConvertToSocketIOAction(JObject.Parse(input));

            Assert.AreEqual("event", converted.EventName);
            Assert.AreEqual("sid", converted.SocketId);
            Assert.AreEqual("data1", converted.Parameters[0]);
            Assert.AreEqual("data2", converted.Parameters[1]);
        }

        [TestCase]
        public void AddSocketToRoom_Valid()
        {
            var input = @"{ actionName : ""addSocketToRoom"", socketId: ""sid"", room: ""rm1"", namespace: ""ns""}";
            var converted = (AddSocketToRoomAction)WebPubSubForSocketIOConfigProvider.ConvertToSocketIOAction(JObject.Parse(input));

            Assert.AreEqual("sid", converted.SocketId);
            Assert.AreEqual("rm1", converted.Room);
            Assert.AreEqual("ns", converted.Namespace);
        }

        [TestCase("room", "Room")]
        [TestCase("namespace", "Namespace")]
        [TestCase("socketId", "SocketId")]
        public void AddSocketToRoom_RejectsInvalidJsonIdentifier(string propertyName, string parameterName)
        {
            var input = JObject.Parse(@"{ actionName: ""addSocketToRoom"", socketId: ""sid"", room: ""rm1"" }");
            input[propertyName] = JToken.Parse(@"""\ud800""");
            Assert.AreEqual("\uFFFD", (string)input[propertyName]);

            var exception = Assert.Throws<ArgumentException>(() => WebPubSubForSocketIOConfigProvider.ConvertToSocketIOAction(input));

            Assert.AreEqual(parameterName, exception.ParamName);
        }

        [Test]
        public void AddSocketToRoomArray_RejectsInvalidSecondAction()
        {
            var input = JArray.Parse(@"[
                { actionName: ""addSocketToRoom"", socketId: ""sid"", room: ""rm1"" },
                { actionName: ""addSocketToRoom"", socketId: ""sid"", room: ""\ud800"" }
            ]");

            var exception = Assert.Throws<ArgumentException>(() => WebPubSubForSocketIOConfigProvider.ConvertToSocketIOActionArray(input));

            Assert.AreEqual("Room", exception.ParamName);
        }

        [TestCase("rm1")]
        [TestCase("\uFFFD")]
        public void RemoveSocketFromRoom_Valid(string room)
        {
            var input = @"{ actionName : ""removeSocketFromRoom"", socketId: ""sid"", room: ""rm1"", namespace: ""ns""}";
            var jObject = JObject.Parse(input);
            jObject["room"] = room;
            var converted = (RemoveSocketFromRoomAction)WebPubSubForSocketIOConfigProvider.ConvertToSocketIOAction(jObject);

            Assert.AreEqual("sid", converted.SocketId);
            Assert.AreEqual(room, converted.Room);
            Assert.AreEqual("ns", converted.Namespace);
        }

        [TestCase]
        public void DisconnectSocket_Valid()
        {
            var input = @"{ actionName : ""disconnectSockets"", rooms: [ ""rm1"", ""rm2""], namespace: ""ns""}";
            var converted = (DisconnectSocketsAction)WebPubSubForSocketIOConfigProvider.ConvertToSocketIOAction(JObject.Parse(input));

            Assert.AreEqual("ns", converted.Namespace);
            Assert.AreEqual("rm1", converted.Rooms[0]);
            Assert.AreEqual("rm2", converted.Rooms[1]);
        }
    }
}
