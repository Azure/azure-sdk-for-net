// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Messaging.WebPubSub.Chat.Tests
{
    public class WebPubSubChatServiceClientOperationsTests : ClientTestBase
    {
        private const string Endpoint = "https://contoso.webpubsub.azure.com";
        private const string ApiVersion = "2026-11-01";
        private const string RoomJson = """{"id":"room1","title":"General","defaultConversation":"c.room1.default","etag":"room-etag"}""";
        private const string UserJson = """{"kind":"Human","id":"alice","nickname":"Alice","roleName":"user.normal","etag":"user-etag"}""";
        private const string TopicJson = """{"id":"topic1","title":"Planning","createdAt":"2026-08-01T12:00:00Z","createdBy":"alice","state":"Normal","conversationId":"c.room1.topic1","etag":"topic-etag"}""";

        public WebPubSubChatServiceClientOperationsTests(bool isAsync) : base(isAsync)
        {
        }

        [Test]
        public async Task ConversationRoomIdPreservesParentRoomWireProperty()
        {
            const string json = """{"id":"c.room1.default","parentRoom":"room1","etag":"conversation-etag","futureProperty":42}""";
            var transport = new MockTransport(JsonResponse(200, json));

            WebPubSubChatConversation conversation = await CreateClient(transport).GetConversationAsync("c.room1.default");

            Assert.That(conversation.RoomId, Is.EqualTo("room1"));
            Assert.That(conversation.Id, Is.EqualTo("c.room1.default"));
            Assert.That(conversation.ETag, Is.EqualTo(new ETag("conversation-etag")));
            using JsonDocument body = JsonDocument.Parse(ModelReaderWriter.Write(conversation));
            Assert.That(body.RootElement.GetProperty("parentRoom").GetString(), Is.EqualTo("room1"));
            Assert.That(body.RootElement.TryGetProperty("roomId", out _), Is.False);
            WebPubSubChatConversation persisted = ModelReaderWriter.Read<WebPubSubChatConversation>(BinaryData.FromString(json));
            using JsonDocument persistedBody = JsonDocument.Parse(ModelReaderWriter.Write(persisted));
            Assert.That(persistedBody.RootElement.GetProperty("parentRoom").GetString(), Is.EqualTo("room1"));
            Assert.That(persistedBody.RootElement.TryGetProperty("roomId", out _), Is.False);
            Assert.That(persistedBody.RootElement.GetProperty("futureProperty").GetInt32(), Is.EqualTo(42));
            Assert.That(WebPubSubChatModelFactory.WebPubSubChatConversation(roomId: "room2").RoomId, Is.EqualTo("room2"));
            Assert.That(typeof(WebPubSubChatConversation).GetProperty("ParentRoom"), Is.Null);
        }

        [TestCase("CreateOrReplaceRole", typeof(WebPubSubChatRole), "role")]
        [TestCase("CreateOrReplaceRoom", typeof(WebPubSubChatRoom), "room")]
        [TestCase("CreateOrReplaceRoomMember", typeof(WebPubSubChatRoomMember), "member")]
        [TestCase("CreateOrReplaceUser", typeof(WebPubSubChatUser), "user")]
        [TestCase("CreateOrReplaceTopic", typeof(WebPubSubChatTopic), "topic")]
        [TestCase("UpdateMessage", typeof(UpdateMessageOptions), "options")]
        [TestCase("UpdateTopic", typeof(UpdateTopicOptions), "options")]
        public void TypedRequestParametersPreserveDotNetModels(string methodName, Type requestType, string parameterName)
        {
            foreach (string name in new[] { methodName, methodName + "Async" })
            {
                var method = typeof(WebPubSubChatServiceClient).GetMethods().Single(
                    m => m.Name == name && m.GetParameters().Any(p => p.ParameterType == requestType));
                Assert.That(method.GetParameters().Single(p => p.ParameterType == requestType).Name, Is.EqualTo(parameterName));
                var protocolMethod = typeof(WebPubSubChatServiceClient).GetMethods().Single(
                    m => m.Name == name && m.GetParameters().Any(p => p.ParameterType == typeof(RequestContent)));
                Assert.That(protocolMethod.GetParameters().Single(p => p.ParameterType == typeof(RequestContent)).Name, Is.EqualTo("content"));
            }
        }

        [Test]
        public async Task MessagesFollowMessageIdNextLinkAndResumeFromSavedToken()
        {
            const string messageJson = """{"id":"123","createdBy":"alice","content":{"text":"Hello"}}""";
            string nextLink = $"{Endpoint}/api/hubs/hub/chat/conversations/c.room1.default/messages?api-version={ApiVersion}&latestMessageId=123%2Bcursor&maxpagesize=1";
            var transport = new MockTransport(
                JsonResponse(200, $"{{\"value\":[{messageJson}],\"nextLink\":\"{nextLink}\"}}"),
                JsonResponse(200, """{"value":[]}"""));
            var pages = new List<Page<WebPubSubChatMessage>>();
            await foreach (Page<WebPubSubChatMessage> page in CreateClient(transport).GetMessagesAsync(
                "c.room1.default", new MessageQueryOptions { LatestMessageId = "200", EarliestMessageId = "100", MaxPageSize = 1 }).AsPages())
            {
                pages.Add(page);
            }

            Assert.That(pages, Has.Count.EqualTo(2));
            Assert.That(pages[0].Values.Single().Id, Is.EqualTo("123"));
            Assert.That(pages[0].Values.Single().Content.Text, Is.EqualTo("Hello"));
            Assert.That(pages[0].ContinuationToken, Is.EqualTo(nextLink));
            Assert.That(pages[1].ContinuationToken, Is.Null);
            Assert.That(transport.Requests, Has.Count.EqualTo(2));
            Assert.That(transport.Requests[0].Uri.Query, Does.Contain("latestMessageId=200"));
            Assert.That(transport.Requests[0].Uri.Query, Does.Contain("earliestMessageId=100"));
            Assert.That(transport.Requests[0].Uri.Query, Does.Contain("maxpagesize=1"));
            Assert.That(transport.Requests[1].Uri.ToUri().AbsoluteUri, Is.EqualTo(nextLink));

            var resumeTransport = new MockTransport(JsonResponse(200, $"{{\"value\":[{messageJson}]}}"));
            var resumedPages = new List<Page<WebPubSubChatMessage>>();
            await foreach (Page<WebPubSubChatMessage> page in CreateClient(resumeTransport)
                .GetMessagesAsync("c.room1.default").AsPages(pages[0].ContinuationToken))
            {
                resumedPages.Add(page);
            }
            Assert.That(resumedPages, Has.Count.EqualTo(1));
            Assert.That(resumedPages[0].Values.Single().Id, Is.EqualTo("123"));
            Assert.That(resumeTransport.SingleRequest.Uri.ToUri().AbsoluteUri, Is.EqualTo(nextLink));
        }

        [Test]
        public async Task GetRoomsDeserializesRooms()
        {
            var transport = CreatePagedTransport("rooms", RoomJson);
            var client = CreateClient(transport);
            var rooms = new List<WebPubSubChatRoom>();
            await foreach (WebPubSubChatRoom room in client.GetRoomsAsync(maxPageSize: 1))
            {
                rooms.Add(room);
            }

            Assert.That(rooms, Has.Count.EqualTo(2));
            Assert.That(rooms[0].Id, Is.EqualTo("room1"));
            Assert.That(rooms[0].Title, Is.EqualTo("General"));
            Assert.That(rooms[0].DefaultConversationId, Is.EqualTo("c.room1.default"));
            Assert.That(rooms[0].ETag, Is.EqualTo(new ETag("room-etag")));
            AssertPagingRequests(transport, "rooms");
        }

        [Test]
        public async Task GetUsersDeserializesHumanUsers()
        {
            var transport = CreatePagedTransport("users", UserJson);
            var client = CreateClient(transport);
            var users = new List<WebPubSubChatUser>();
            await foreach (WebPubSubChatUser user in client.GetUsersAsync(maxPageSize: 1))
            {
                users.Add(user);
            }

            Assert.That(users, Has.Count.EqualTo(2));
            Assert.That(users[0], Is.TypeOf<WebPubSubHumanChatUser>());
            Assert.That(users[0].Id, Is.EqualTo("alice"));
            Assert.That(users[0].Nickname, Is.EqualTo("Alice"));
            Assert.That(((WebPubSubHumanChatUser)users[0]).RoleName, Is.EqualTo("user.normal"));
            AssertPagingRequests(transport, "users");
        }

        [Test]
        public async Task GetTopicsDeserializesTopics()
        {
            var transport = CreatePagedTransport("rooms/room1/topics", TopicJson);
            var client = CreateClient(transport);
            var topics = new List<WebPubSubChatTopic>();
            await foreach (WebPubSubChatTopic topic in client.GetTopicsAsync("room1", maxPageSize: 1))
            {
                topics.Add(topic);
            }

            Assert.That(topics, Has.Count.EqualTo(2));
            AssertTopic(topics[0]);
            AssertPagingRequests(transport, "rooms/room1/topics");
        }

        [Test]
        public async Task GetRoomsForUserDeserializesRoomsAndEscapesUserId()
        {
            var transport = CreatePagedTransport("users/alice%20smith/rooms", RoomJson);
            var client = CreateClient(transport);
            var rooms = new List<WebPubSubChatRoom>();
            await foreach (WebPubSubChatRoom room in client.GetRoomsForUserAsync("alice smith", maxPageSize: 1))
            {
                rooms.Add(room);
            }

            Assert.That(rooms, Has.Count.EqualTo(2));
            Assert.That(rooms[0].Id, Is.EqualTo("room1"));
            Assert.That(rooms[0].Title, Is.EqualTo("General"));
            Assert.That(rooms[0].DefaultConversationId, Is.EqualTo("c.room1.default"));
            Assert.That(rooms[0].ETag, Is.EqualTo(new ETag("room-etag")));
            AssertPagingRequests(transport, "users/alice%20smith/rooms");
        }

        [TestCase("GetRoles")]
        [TestCase("GetRoomMembers")]
        [TestCase("GetRooms")]
        [TestCase("GetUsers")]
        [TestCase("GetTopics")]
        [TestCase("GetRoomsForUser")]
        public void NextLinkListsDoNotExposeRequestContinuationTokens(string methodName)
        {
            foreach (string name in new[] { methodName, methodName + "Async" })
            {
                var methods = typeof(WebPubSubChatServiceClient).GetMethods().Where(m => m.Name == name).ToArray();
                Assert.That(methods, Has.Length.EqualTo(2));
                foreach (var method in methods)
                {
                    Assert.That(method.GetParameters().Select(p => p.Name), Does.Not.Contain("continuationToken"));
                }
            }
        }

        [TestCase("roles")]
        [TestCase("rooms/room1/members")]
        [TestCase("rooms")]
        [TestCase("users")]
        [TestCase("rooms/room1/topics")]
        [TestCase("users/alice/rooms")]
        [TestCase("conversations/c.room1.default/messages")]
        public async Task ProtocolListsResumeFromContinuationLink(string path)
        {
            var transport = new MockTransport(JsonResponse(200, """{"value":[]}"""));
            var client = CreateClient(transport);
            AsyncPageable<BinaryData> results = path switch
            {
                "roles" => client.GetRolesAsync(null, new RequestContext()),
                "rooms/room1/members" => client.GetRoomMembersAsync("room1", null, new RequestContext()),
                "rooms" => client.GetRoomsAsync(null, new RequestContext()),
                "users" => client.GetUsersAsync(null, new RequestContext()),
                "rooms/room1/topics" => client.GetTopicsAsync("room1", null, new RequestContext()),
                "users/alice/rooms" => client.GetRoomsForUserAsync("alice", null, new RequestContext()),
                "conversations/c.room1.default/messages" => client.GetMessagesAsync("c.room1.default", null, null, null, new RequestContext()),
                _ => throw new ArgumentOutOfRangeException(nameof(path))
            };
            string cursor = path.EndsWith("/messages", StringComparison.Ordinal) ? "latestMessageId=123%2Bcursor" : "continuationToken=next%2Bpage";
            string nextLink = $"{Endpoint}/api/hubs/hub/chat/{path}?api-version={ApiVersion}&{cursor}";
            var pages = new List<Page<BinaryData>>();
            await foreach (Page<BinaryData> page in results.AsPages(nextLink))
            {
                pages.Add(page);
            }

            Assert.That(pages, Has.Count.EqualTo(1));
            Assert.That(pages[0].Values, Is.Empty);
            Assert.That(pages[0].ContinuationToken, Is.Null);
            Assert.That(transport.SingleRequest.Uri.ToUri().AbsoluteUri, Is.EqualTo(nextLink));
        }

        [TestCase("roles")]
        [TestCase("members")]
        [TestCase("rooms")]
        [TestCase("users")]
        [TestCase("topics")]
        [TestCase("userRooms")]
        public async Task ListsSendPageSizeHintWithoutInitialContinuationToken(string collection)
        {
            var transport = new MockTransport(JsonResponse(200, """{"value":[]}"""));
            var client = CreateClient(transport);
            AsyncPageable<BinaryData> results = collection switch
            {
                "roles" => client.GetRolesAsync(10, new RequestContext()),
                "members" => client.GetRoomMembersAsync("room1", 10, new RequestContext()),
                "rooms" => client.GetRoomsAsync(10, new RequestContext()),
                "users" => client.GetUsersAsync(10, new RequestContext()),
                "topics" => client.GetTopicsAsync("room1", 10, new RequestContext()),
                "userRooms" => client.GetRoomsForUserAsync("alice", 10, new RequestContext()),
                _ => throw new ArgumentOutOfRangeException(nameof(collection))
            };
            await foreach (Page<BinaryData> page in results.AsPages(pageSizeHint: 2))
            {
                Assert.That(page.Values, Is.Empty);
            }

            Assert.That(transport.SingleRequest.Uri.Query, Does.Contain("maxpagesize=2"));
            Assert.That(transport.SingleRequest.Uri.Query, Does.Not.Contain("continuationToken="));
        }

        [TestCase(200)]
        [TestCase(201)]
        public async Task CreateOrReplaceTopicSendsResourceAndConditions(int status)
        {
            var transport = new MockTransport(JsonResponse(status, TopicJson));
            var client = CreateClient(transport);
            WebPubSubChatTopic topic = await client.CreateOrReplaceTopicAsync(
                "room1", "topic1", new WebPubSubChatTopic("Planning") { State = WebPubSubChatTopicState.Normal },
                new MatchConditions { IfNoneMatch = ETag.All });

            AssertTopic(topic);
            AssertTopicRequest(transport.SingleRequest, RequestMethod.Put);
            AssertHeader(transport.SingleRequest, "If-None-Match", "*");
            AssertHeader(transport.SingleRequest, "Content-Type", "application/json");
            using JsonDocument body = await ReadBodyAsync(transport.SingleRequest);
            Assert.That(body.RootElement.GetProperty("title").GetString(), Is.EqualTo("Planning"));
            Assert.That(body.RootElement.TryGetProperty("id", out _), Is.False);
            Assert.That(body.RootElement.TryGetProperty("createdAt", out _), Is.False);
            Assert.That(body.RootElement.TryGetProperty("createdBy", out _), Is.False);
            Assert.That(body.RootElement.TryGetProperty("conversationId", out _), Is.False);
            Assert.That(body.RootElement.TryGetProperty("etag", out _), Is.False);
        }

        [TestCase(200)]
        [TestCase(201)]
        public async Task CreateOrReplaceTopicDefaultsToNormalState(int status)
        {
            var transport = new MockTransport(JsonResponse(status, TopicJson));
            var topic = new WebPubSubChatTopic("Announcements");
            Assert.That(topic.State, Is.EqualTo(WebPubSubChatTopicState.Normal));
            Assert.That(typeof(WebPubSubChatTopic).GetProperty(nameof(WebPubSubChatTopic.State)).PropertyType, Is.EqualTo(typeof(WebPubSubChatTopicState)));

            WebPubSubChatTopic result = await CreateClient(transport).CreateOrReplaceTopicAsync("room1", "topic1", topic);

            AssertTopic(result);
            AssertTopicRequest(transport.SingleRequest, RequestMethod.Put);
            using JsonDocument body = await ReadBodyAsync(transport.SingleRequest);
            Assert.That(body.RootElement.EnumerateObject().Select(p => p.Name), Is.EqualTo(new[] { "title", "state" }));
            Assert.That(body.RootElement.GetProperty("title").GetString(), Is.EqualTo("Announcements"));
            Assert.That(body.RootElement.GetProperty("state").GetString(), Is.EqualTo("Normal"));
        }

        [TestCase("Normal")]
        [TestCase("Archived")]
        [TestCase("FutureState")]
        public async Task CreateOrReplaceTopicSendsExplicitState(string state)
        {
            var transport = new MockTransport(JsonResponse(200, TopicJson));
            var topic = new WebPubSubChatTopic("Announcements") { State = new WebPubSubChatTopicState(state) };

            await CreateClient(transport).CreateOrReplaceTopicAsync("room1", "topic1", topic);

            using JsonDocument body = await ReadBodyAsync(transport.SingleRequest);
            Assert.That(body.RootElement.EnumerateObject().Select(p => p.Name), Is.EqualTo(new[] { "title", "state" }));
            Assert.That(body.RootElement.GetProperty("state").GetString(), Is.EqualTo(state));
        }

        [Test]
        public void TopicTitleIsRequired()
        {
            Assert.Throws<ArgumentNullException>(() => new WebPubSubChatTopic(null));
            Assert.That(typeof(WebPubSubChatTopic).GetConstructor(Type.EmptyTypes), Is.Null);
        }

        [Test]
        public void MessageIsOutputOnlyWithReadOnlyCreatorAndContent()
        {
            var content = WebPubSubChatMessageContent.FromText("Hello");
            var message = WebPubSubChatModelFactory.WebPubSubChatMessage(createdBy: "alice", content: content);

            Assert.That(message.CreatedBy, Is.EqualTo("alice"));
            Assert.That(message.Content, Is.SameAs(content));
            Assert.That(typeof(WebPubSubChatMessage).GetConstructors(), Is.Empty);
            Assert.That(typeof(WebPubSubChatMessage).GetProperty(nameof(WebPubSubChatMessage.CreatedBy)).CanWrite, Is.False);
            Assert.That(typeof(WebPubSubChatMessage).GetProperty(nameof(WebPubSubChatMessage.Content)).CanWrite, Is.False);

            WebPubSubChatMessage restored = ModelReaderWriter.Read<WebPubSubChatMessage>(ModelReaderWriter.Write(message));
            Assert.That(restored.CreatedBy, Is.EqualTo("alice"));
            Assert.That(restored.Content.Text, Is.EqualTo("Hello"));
        }

        [Test]
        public void TopicPersistencePreservesResponseAndUnknownProperties()
        {
            string json = TopicJson.Replace("\"Normal\"", "\"FutureState\"").Replace(
                "\"etag\":\"topic-etag\"", "\"etag\":\"topic-etag\",\"futureProperty\":{\"value\":42}");
            WebPubSubChatTopic topic = ModelReaderWriter.Read<WebPubSubChatTopic>(BinaryData.FromString(json));

            using JsonDocument body = JsonDocument.Parse(ModelReaderWriter.Write(topic));
            Assert.That(body.RootElement.GetProperty("id").GetString(), Is.EqualTo("topic1"));
            Assert.That(body.RootElement.GetProperty("createdAt").GetDateTimeOffset(),
                Is.EqualTo(DateTimeOffset.Parse("2026-08-01T12:00:00Z")));
            Assert.That(body.RootElement.GetProperty("createdBy").GetString(), Is.EqualTo("alice"));
            Assert.That(body.RootElement.GetProperty("conversationId").GetString(), Is.EqualTo("c.room1.topic1"));
            Assert.That(body.RootElement.GetProperty("etag").GetString(), Is.EqualTo("topic-etag"));
            Assert.That(body.RootElement.GetProperty("state").GetString(), Is.EqualTo("FutureState"));
            Assert.That(body.RootElement.GetProperty("futureProperty").GetProperty("value").GetInt32(), Is.EqualTo(42));
        }

        [TestCase("Normal")]
        [TestCase("Archived")]
        [TestCase("SoftDeleted")]
        [TestCase("FutureState")]
        public async Task GetTopicPreservesExtensibleState(string state)
        {
            var transport = new MockTransport(JsonResponse(200, TopicJson.Replace("\"Normal\"", $"\"{state}\"")));
            WebPubSubChatTopic topic = await CreateClient(transport).GetTopicAsync("room1", "topic1");
            Assert.That(topic.State, Is.EqualTo(new WebPubSubChatTopicState(state)));
            AssertTopicRequest(transport.SingleRequest, RequestMethod.Get);
        }

        [Test]
        public async Task UpdateTopicSendsOnlyPatchFieldsAndConditions()
        {
            var transport = new MockTransport(JsonResponse(200, TopicJson.Replace("\"Normal\"", "\"Archived\"")));
            var client = CreateClient(transport);
            using RequestContent patch = RequestContent.Create(new { state = "Archived" });
            Response response = await client.UpdateTopicAsync(
                "room1", "topic1", patch, new MatchConditions { IfMatch = new ETag("topic-etag") });

            Assert.That(((WebPubSubChatTopic)response).State, Is.EqualTo(WebPubSubChatTopicState.Archived));
            AssertTopicRequest(transport.SingleRequest, RequestMethod.Patch);
            AssertHeader(transport.SingleRequest, "If-Match", "\"topic-etag\"");
            AssertHeader(transport.SingleRequest, "Content-Type", "application/merge-patch+json");
            using JsonDocument body = await ReadBodyAsync(transport.SingleRequest);
            Assert.That(body.RootElement.EnumerateObject().Select(p => p.Name), Is.EqualTo(new[] { "state" }));
            Assert.That(body.RootElement.GetProperty("state").GetString(), Is.EqualTo("Archived"));
        }

        [TestCase("title", """{"title":"Renamed"}""")]
        [TestCase("state", """{"state":"Archived"}""")]
        [TestCase("futureState", """{"state":"FutureState"}""")]
        [TestCase("both", """{"title":"Renamed","state":"Archived"}""")]
        [TestCase("empty", "{}")]
        public async Task TypedUpdateTopicSendsOnlySuppliedProperties(string fields, string expected)
        {
            var transport = CreatePatchTransport(TopicJson, expected);
            var options = new UpdateTopicOptions
            {
                Title = fields == "title" || fields == "both" ? "Renamed" : null,
                State = fields == "state" || fields == "both" ? WebPubSubChatTopicState.Archived :
                    fields == "futureState" ? new WebPubSubChatTopicState("FutureState") : (WebPubSubChatTopicState?)null
            };

            WebPubSubChatTopic topic = await CreateClient(transport).UpdateTopicAsync(
                "room1", "topic1", options, new MatchConditions { IfMatch = new ETag("topic-etag") });

            AssertTopic(topic);
            AssertTopicRequest(transport.SingleRequest, RequestMethod.Patch);
            AssertHeader(transport.SingleRequest, "If-Match", "\"topic-etag\"");
            AssertHeader(transport.SingleRequest, "Content-Type", "application/merge-patch+json");
        }

        [Test]
        public async Task ProtocolUpdateMessagePreservesExplicitNulls()
        {
            const string expected = """{"createdBy":null,"content":null}""";
            const string messageJson = """{"id":"123","createdBy":"","content":{"text":""},"etag":"message-etag"}""";
            var transport = CreatePatchTransport(messageJson, expected);
            using RequestContent patch = RequestContent.Create(BinaryData.FromString(expected));

            Response response = await CreateClient(transport).UpdateMessageAsync(
                "c.room1.default", "123", patch, new MatchConditions { IfMatch = ETag.All });

            Assert.That(response.Status, Is.EqualTo(200));
            Assert.That(((WebPubSubChatMessage)response).Content.Text, Is.Empty);
            Assert.That(transport.SingleRequest.Method, Is.EqualTo(RequestMethod.Patch));
            AssertHeader(transport.SingleRequest, "If-Match", "*");
            AssertHeader(transport.SingleRequest, "Content-Type", "application/merge-patch+json");
        }

        [TestCase("")]
        [TestCase("Hello")]
        [TestCase("\u4f60\u597d\n\"Chat\"")]
        public void MessageContentFromTextPreservesOnlyText(string text)
        {
            WebPubSubChatMessageContent content = WebPubSubChatMessageContent.FromText(text);

            Assert.That(content.Text, Is.EqualTo(text));
            Assert.That(content.Binary, Is.Null);
            using JsonDocument body = JsonDocument.Parse(ModelReaderWriter.Write(content));
            Assert.That(body.RootElement.EnumerateObject().Select(p => p.Name), Is.EqualTo(new[] { "text" }));
            Assert.That(body.RootElement.GetProperty("text").GetString(), Is.EqualTo(text));
            WebPubSubChatMessageContent restored = ModelReaderWriter.Read<WebPubSubChatMessageContent>(ModelReaderWriter.Write(content));
            Assert.That(restored.Text, Is.EqualTo(text));
            Assert.That(restored.Binary, Is.Null);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void MessageContentFromBinaryPreservesOnlyBinary(bool empty)
        {
            byte[] bytes = empty ? Array.Empty<byte>() : new byte[] { 0, 1, 2, 255 };
            WebPubSubChatMessageContent content = WebPubSubChatMessageContent.FromBinary(BinaryData.FromBytes(bytes));

            Assert.That(content.Text, Is.Null);
            Assert.That(content.Binary.ToArray(), Is.EqualTo(bytes));
            using JsonDocument body = JsonDocument.Parse(ModelReaderWriter.Write(content));
            Assert.That(body.RootElement.EnumerateObject().Select(p => p.Name), Is.EqualTo(new[] { "binary" }));
            Assert.That(body.RootElement.GetProperty("binary").GetString(), Is.EqualTo(Convert.ToBase64String(bytes)));
            WebPubSubChatMessageContent restored = ModelReaderWriter.Read<WebPubSubChatMessageContent>(ModelReaderWriter.Write(content));
            Assert.That(restored.Text, Is.Null);
            Assert.That(restored.Binary.ToArray(), Is.EqualTo(bytes));
        }

        [Test]
        public void MessageContentFactoriesRequireNonNullContent()
        {
            Assert.Throws<ArgumentNullException>(() => WebPubSubChatMessageContent.FromText(null));
            Assert.Throws<ArgumentNullException>(() => WebPubSubChatMessageContent.FromBinary(null));
        }

        [Test]
        public void MessageContentHasNoPublicConstructorOrSetters()
        {
            Assert.That(typeof(WebPubSubChatMessageContent).GetConstructors(), Is.Empty);
            Assert.That(typeof(WebPubSubChatMessageContent).GetProperty(nameof(WebPubSubChatMessageContent.Text)).CanWrite, Is.False);
            Assert.That(typeof(WebPubSubChatMessageContent).GetProperty(nameof(WebPubSubChatMessageContent.Binary)).CanWrite, Is.False);
        }

        [Test]
        public void MessageContentPersistencePreservesUnknownProperties()
        {
            const string json = """{"text":"Hello","futureProperty":{"value":42}}""";
            WebPubSubChatMessageContent content = ModelReaderWriter.Read<WebPubSubChatMessageContent>(BinaryData.FromString(json));

            using JsonDocument body = JsonDocument.Parse(ModelReaderWriter.Write(content));
            Assert.That(body.RootElement.GetProperty("text").GetString(), Is.EqualTo("Hello"));
            Assert.That(body.RootElement.GetProperty("futureProperty").GetProperty("value").GetInt32(), Is.EqualTo(42));
        }

        [TestCase("content", """{"content":{"text":"Edited"}}""")]
        [TestCase("creator", """{"createdBy":"bob"}""")]
        [TestCase("both", """{"createdBy":"bob","content":{"text":"Edited"}}""")]
        [TestCase("binary", """{"content":{"binary":"AQID"}}""")]
        [TestCase("clearCreator", """{"createdBy":null}""")]
        [TestCase("clearContent", """{"content":null}""")]
        [TestCase("clearBoth", """{"createdBy":null,"content":null}""")]
        [TestCase("emptyText", """{"content":{"text":""}}""")]
        [TestCase("emptyBinary", """{"content":{"binary":""}}""")]
        [TestCase("empty", "{}")]
        public async Task TypedUpdateMessageSendsOnlySuppliedProperties(string fields, string expected)
        {
            const string messageJson = """{"id":"123","createdBy":"alice","content":{"text":"Edited"},"createdAt":"2026-08-01T12:00:00Z","etag":"message-etag"}""";
            var transport = CreatePatchTransport(messageJson, expected);
            var options = new UpdateMessageOptions();
            Assert.That(options.CreatedBy, Is.Null);
            Assert.That(options.Content, Is.Null);
            if (fields == "creator" || fields == "both")
            {
                options.CreatedBy = "bob";
            }
            if (fields == "content" || fields == "both")
            {
                options.Content = WebPubSubChatMessageContent.FromText("Edited");
            }
            if (fields == "binary" || fields == "emptyBinary")
            {
                options.Content = WebPubSubChatMessageContent.FromBinary(
                    BinaryData.FromBytes(fields == "binary" ? new byte[] { 1, 2, 3 } : Array.Empty<byte>()));
            }
            if (fields == "emptyText")
            {
                options.Content = WebPubSubChatMessageContent.FromText(string.Empty);
            }
            if (fields == "clearCreator" || fields == "clearBoth")
            {
                options.CreatedBy = "bob";
                options.CreatedBy = null;
            }
            if (fields == "clearContent" || fields == "clearBoth")
            {
                options.Content = WebPubSubChatMessageContent.FromText("Edited");
                options.Content = null;
            }

            WebPubSubChatMessage message = await CreateClient(transport).UpdateMessageAsync(
                "c.room1.default", "123", options, new MatchConditions { IfMatch = new ETag("message-etag") });

            Assert.That(message.Id, Is.EqualTo("123"));
            Assert.That(message.CreatedBy, Is.EqualTo("alice"));
            Assert.That(message.Content.Text, Is.EqualTo("Edited"));
            Assert.That(message.CreatedOn, Is.EqualTo(new DateTimeOffset(2026, 8, 1, 12, 0, 0, TimeSpan.Zero)));
            Assert.That(message.ETag, Is.EqualTo(new ETag("message-etag")));
            Assert.That(transport.SingleRequest.Method, Is.EqualTo(RequestMethod.Patch));
            Assert.That(transport.SingleRequest.Uri.ToUri().AbsoluteUri,
                Is.EqualTo($"{Endpoint}/api/hubs/hub/chat/conversations/c.room1.default/messages/123?api-version={ApiVersion}"));
            AssertHeader(transport.SingleRequest, "If-Match", "\"message-etag\"");
            AssertHeader(transport.SingleRequest, "Content-Type", "application/merge-patch+json");
        }

        [TestCase(true)]
        [TestCase(false)]
        public void TypedUpdatesRequireOptions(bool topic)
        {
            var transport = new MockTransport();
            var client = CreateClient(transport);
            Assert.ThrowsAsync<ArgumentNullException>(async () =>
            {
                if (topic)
                {
                    await client.UpdateTopicAsync("room1", "topic1", (UpdateTopicOptions)null);
                }
                else
                {
                    await client.UpdateMessageAsync("c.room1.default", "123", (UpdateMessageOptions)null);
                }
            });
            Assert.That(transport.Requests, Is.Empty);
        }

        [TestCase(true, 404)]
        [TestCase(true, 412)]
        [TestCase(false, 404)]
        [TestCase(false, 412)]
        public void TypedUpdatesSurfaceServiceErrors(bool topic, int status)
        {
            var transport = new MockTransport(JsonResponse(status, """{"error":{"code":"UpdateError","message":"Update failed."}}"""));
            var client = CreateClient(transport);
            RequestFailedException exception = Assert.ThrowsAsync<RequestFailedException>(async () =>
            {
                if (topic)
                {
                    await client.UpdateTopicAsync("room1", "topic1", new UpdateTopicOptions { State = WebPubSubChatTopicState.Archived });
                }
                else
                {
                    await client.UpdateMessageAsync("c.room1.default", "123",
                        new UpdateMessageOptions { Content = WebPubSubChatMessageContent.FromText("Edited") });
                }
            });
            Assert.That(exception.Status, Is.EqualTo(status));
            Assert.That(exception.ErrorCode, Is.EqualTo("UpdateError"));
        }

        [Test]
        public async Task DeleteTopicSendsConditionalDelete()
        {
            var transport = new MockTransport(new MockResponse(204));
            Response response = await CreateClient(transport).DeleteTopicAsync(
                "room1", "topic1", new MatchConditions { IfMatch = new ETag("topic-etag") });
            Assert.That(response.Status, Is.EqualTo(204));
            AssertTopicRequest(transport.SingleRequest, RequestMethod.Delete);
            AssertHeader(transport.SingleRequest, "If-Match", "\"topic-etag\"");
        }

        [TestCase(404)]
        [TestCase(412)]
        public void TopicServiceErrorsAreSurfaced(int status)
        {
            var transport = new MockTransport(JsonResponse(status, """{"error":{"code":"TopicError","message":"Topic operation failed."}}"""));
            var client = CreateClient(transport);
            RequestFailedException exception = Assert.ThrowsAsync<RequestFailedException>(
                async () => await client.DeleteTopicAsync("room1", "topic1"));
            Assert.That(exception.Status, Is.EqualTo(status));
            Assert.That(exception.ErrorCode, Is.EqualTo("TopicError"));
        }

        [TestCase(null, "topic1")]
        [TestCase("", "topic1")]
        [TestCase("room1", null)]
        [TestCase("room1", "")]
        public void TopicIdentifiersAreRequired(string roomId, string topicId)
        {
            var transport = new MockTransport();
            var client = CreateClient(transport);
            Assert.That(async () => await client.GetTopicAsync(roomId, topicId),
                Throws.InstanceOf<ArgumentException>());
            Assert.That(transport.Requests, Is.Empty);
        }

        private WebPubSubChatServiceClient CreateClient(MockTransport transport)
        {
            var options = new WebPubSubChatServiceClientOptions { Transport = transport };
            options.Retry.MaxRetries = 0;
            options.AddPolicy(new SyncAsyncValidatingPolicy(IsAsync), HttpPipelinePosition.PerCall);
            return InstrumentClient(new WebPubSubChatServiceClient(
                new Uri(Endpoint), "hub", new AzureKeyCredential("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789ABCDEFGH"), options));
        }

        private static MockTransport CreatePatchTransport(string responseJson, string expectedBody)
        {
            return new MockTransport(request =>
            {
                // Inspect the body before the convenience method disposes its request content.
                using var stream = new MemoryStream();
                request.Content.WriteTo(stream, CancellationToken.None);
                using JsonDocument body = JsonDocument.Parse(stream.ToArray());
                Assert.That(body.RootElement.GetRawText(), Is.EqualTo(expectedBody));
                return JsonResponse(200, responseJson);
            });
        }

        private sealed class SyncAsyncValidatingPolicy : HttpPipelinePolicy
        {
            private readonly bool _isAsync;

            public SyncAsyncValidatingPolicy(bool isAsync)
            {
                _isAsync = isAsync;
            }

            public override void Process(HttpMessage message, ReadOnlyMemory<HttpPipelinePolicy> pipeline)
            {
                Assert.That(_isAsync, Is.False, "The async fixture must use the asynchronous pipeline.");
                ProcessNext(message, pipeline);
            }

            public override ValueTask ProcessAsync(HttpMessage message, ReadOnlyMemory<HttpPipelinePolicy> pipeline)
            {
                Assert.That(_isAsync, Is.True, "The sync fixture must use the synchronous pipeline.");
                return ProcessNextAsync(message, pipeline);
            }
        }

        private static MockResponse JsonResponse(int status, string json)
        {
            var response = new MockResponse(status);
            response.SetContent(json);
            response.AddHeader("Content-Type", "application/json");
            return response;
        }

        private static MockTransport CreatePagedTransport(string path, string item)
        {
            string nextLink = $"{Endpoint}/api/hubs/hub/chat/{path}?api-version={ApiVersion}&continuationToken=next%2Bpage";
            return new MockTransport(
                JsonResponse(200, $"{{\"value\":[{item}],\"nextLink\":\"{nextLink}\"}}"),
                JsonResponse(200, $"{{\"value\":[{item}]}}"));
        }

        private static void AssertPagingRequests(MockTransport transport, string path, bool hasPageSize = true)
        {
            Assert.That(transport.Requests, Has.Count.EqualTo(2));
            foreach (Request request in transport.Requests)
            {
                Assert.That(request.Method, Is.EqualTo(RequestMethod.Get));
                Assert.That(request.Uri.ToUri().AbsolutePath, Is.EqualTo($"/api/hubs/hub/chat/{path}"));
                Assert.That(request.Uri.Query, Does.Contain($"api-version={ApiVersion}"));
                if (hasPageSize)
                {
                    Assert.That(request.Uri.Query, Does.Contain("maxpagesize=1"));
                }
            }
            Assert.That(transport.Requests[1].Uri.Query, Does.Contain("continuationToken=next%2Bpage"));
        }

        private static void AssertTopic(WebPubSubChatTopic topic)
        {
            Assert.That(topic.Id, Is.EqualTo("topic1"));
            Assert.That(topic.Title, Is.EqualTo("Planning"));
            Assert.That(topic.CreatedOn, Is.EqualTo(new DateTimeOffset(2026, 8, 1, 12, 0, 0, TimeSpan.Zero)));
            Assert.That(topic.CreatedBy, Is.EqualTo("alice"));
            Assert.That(topic.State, Is.EqualTo(WebPubSubChatTopicState.Normal));
            Assert.That(topic.ConversationId, Is.EqualTo("c.room1.topic1"));
            Assert.That(topic.ETag, Is.EqualTo(new ETag("topic-etag")));
        }

        private static void AssertTopicRequest(Request request, RequestMethod method)
        {
            Assert.That(request.Method, Is.EqualTo(method));
            Assert.That(request.Uri.ToUri().AbsoluteUri,
                Is.EqualTo($"{Endpoint}/api/hubs/hub/chat/rooms/room1/topics/topic1?api-version={ApiVersion}"));
        }

        private static void AssertHeader(Request request, string name, string expected)
        {
            Assert.That(request.Headers.TryGetValue(name, out string actual), Is.True);
            Assert.That(actual, Is.EqualTo(expected));
        }

        private static async Task<JsonDocument> ReadBodyAsync(Request request)
        {
            using var stream = new MemoryStream();
            await request.Content.WriteToAsync(stream, CancellationToken.None);
            return JsonDocument.Parse(stream.ToArray());
        }
    }
}
