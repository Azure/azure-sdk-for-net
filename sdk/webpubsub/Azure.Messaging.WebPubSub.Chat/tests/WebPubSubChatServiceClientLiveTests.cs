// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Messaging.WebPubSub.Chat.Tests
{
    public partial class WebPubSubChatServiceClientLiveTests : RecordedTestBase<WebPubSubChatTestEnvironment>
    {
        private WebPubSubChatServiceClient _client;
        private WebPubSubChatServiceClient _accessKeyClient;

        public WebPubSubChatServiceClientLiveTests(bool isAsync) : base(isAsync)
        {
            ReplacementHost = "sanitized.webpubsub.azure.com";
        }

        [SetUp]
        public void SetUp()
        {
            WebPubSubChatServiceClientOptions options = InstrumentClientOptions(
                new WebPubSubChatServiceClientOptions());
            _client = InstrumentClient(new WebPubSubChatServiceClient(
                new Uri(TestEnvironment.Endpoint),
                "test_hub",
                TestEnvironment.Credential,
                options));
            if (!TestEnvironment.DisableLocalAuth)
            {
                _accessKeyClient = InstrumentClient(new WebPubSubChatServiceClient(TestEnvironment.ConnectionString, "test_hub", options));
            }
        }

        [RecordedTest]
        public async Task AccessKeyClientCanListRoles()
        {
            RequireLocalAuth();

            await foreach (WebPubSubChatRole role in _accessKeyClient.GetRolesAsync(maxPageSize: 1))
            {
                Assert.That(role, Is.Not.Null);
                break;
            }
        }

        #region Roles

        [RecordedTest]
        public async Task CreateGetDeleteRole()
        {
            const string roleName = "user.e2e_create_get_delete";
            try
            {
                // Create
                WebPubSubChatRole created = await _client.CreateOrReplaceRoleAsync(roleName,
                    new WebPubSubChatRole(new[] { WebPubSubChatPermission.UserCreateRoom }));
                Assert.That(created.Name, Is.EqualTo(roleName));

                // Get
                WebPubSubChatRole fetched = await _client.GetRoleAsync(roleName);
                Assert.That(fetched.Name, Is.EqualTo(roleName));
                Assert.That(fetched.Permissions, Contains.Item(WebPubSubChatPermission.UserCreateRoom));
            }
            finally
            {
                await _client.DeleteRoleAsync(roleName);
            }
        }

        [RecordedTest]
        public async Task ListRoles()
        {
            const string userRoleName = "user.e2e_list_test";
            const string roomRoleName = "room.e2e_list_test";

            await _client.CreateOrReplaceRoleAsync(userRoleName,
                new WebPubSubChatRole(new[] { WebPubSubChatPermission.UserCreateRoom }));
            await _client.CreateOrReplaceRoleAsync(roomRoleName,
                new WebPubSubChatRole(new[] { WebPubSubChatPermission.RoomPublishMessage }));

            try
            {
                var roles = new List<string>();
                await foreach (WebPubSubChatRole role in _client.GetRolesAsync())
                {
                    roles.Add(role.Name);
                }

                Assert.That(roles, Does.Contain(userRoleName));
                Assert.That(roles, Does.Contain(roomRoleName));
            }
            finally
            {
                await _client.DeleteRoleAsync(userRoleName);
                await _client.DeleteRoleAsync(roomRoleName);
            }
        }

        [RecordedTest]
        public async Task ListRolesWithPagination()
        {
            // Ensure at least 2 roles exist
            const string role1 = "user.e2e_page1";
            const string role2 = "user.e2e_page2";

            await _client.CreateOrReplaceRoleAsync(role1, new WebPubSubChatRole(new[] { WebPubSubChatPermission.UserCreateRoom }));
            await _client.CreateOrReplaceRoleAsync(role2, new WebPubSubChatRole(new[] { WebPubSubChatPermission.UserCreateRoom }));

            try
            {
                var firstPage = new List<WebPubSubChatRole>();
                await foreach (WebPubSubChatRole role in _client.GetRolesAsync(maxPageSize: 1))
                {
                    firstPage.Add(role);
                    break; // Only take the first item
                }

                Assert.That(firstPage, Has.Count.EqualTo(1));
            }
            finally
            {
                await _client.DeleteRoleAsync(role1);
                await _client.DeleteRoleAsync(role2);
            }
        }

        #endregion

        #region Rooms

        [RecordedTest]
        public async Task CreateGetDeleteRoom()
        {
            const string roomId = "e2e-test-room";
            try
            {
                WebPubSubChatRoom created = await _client.CreateOrReplaceRoomAsync(roomId,
                    new WebPubSubChatRoom("Test Room"));
                Assert.That(created.Id, Is.EqualTo(roomId));
                Assert.That(created.Title, Is.EqualTo("Test Room"));

                WebPubSubChatRoom fetched = await _client.GetRoomAsync(roomId);
                Assert.That(fetched.Id, Is.EqualTo(roomId));
            }
            finally
            {
                await _client.DeleteRoomAsync(roomId);
            }
        }

        [RecordedTest]
        public async Task GetRoomConversationAndListMessages()
        {
            const string roomId = "e2e-conversation-room";
            try
            {
                WebPubSubChatRoom room = await _client.CreateOrReplaceRoomAsync(roomId,
                    new WebPubSubChatRoom("Conversation Test Room"));

                WebPubSubChatConversation conversation = await _client.GetConversationAsync(room.DefaultConversationId);
                Assert.That(conversation.Id, Is.EqualTo(room.DefaultConversationId));
                Assert.That(conversation.RoomId, Is.EqualTo(roomId));

                var messages = new List<WebPubSubChatMessage>();
                await foreach (WebPubSubChatMessage message in _client.GetMessagesAsync(room.DefaultConversationId))
                {
                    messages.Add(message);
                }
                Assert.That(messages, Is.Not.Null);
            }
            finally
            {
                await _client.DeleteRoomAsync(roomId);
            }
        }

        [RecordedTest]
        public async Task NewRoomReturnsEmptyMessageAndMemberPages()
        {
            string roomId = $"e2e-empty-page-room-{Recording.GenerateId()}";
            try
            {
                WebPubSubChatRoom room = await _client.CreateOrReplaceRoomAsync(roomId,
                    new WebPubSubChatRoom("Empty Page Test Room"));

                var messages = new List<WebPubSubChatMessage>();
                await foreach (WebPubSubChatMessage message in _client.GetMessagesAsync(room.DefaultConversationId))
                {
                    messages.Add(message);
                }
                Assert.That(messages, Is.Empty);

                var members = new List<WebPubSubChatRoomMember>();
                await foreach (WebPubSubChatRoomMember member in _client.GetRoomMembersAsync(roomId))
                {
                    members.Add(member);
                }
                Assert.That(members, Is.Empty);
            }
            finally
            {
                try
                { await _client.DeleteRoomAsync(roomId); }
                catch { }
            }
        }

        [RecordedTest]
        public async Task ListUpdateAndDeleteMessages()
        {
            string suffix = Recording.GenerateId();
            string userId = $"e2e-message-user-{suffix}";
            string roomId = $"e2e-message-room-{suffix}";
            string messageText = $"Live test message {suffix}";
            string conversationId = null;
            string messageId = null;

            try
            {
                await _client.CreateOrReplaceUserAsync(userId,
                    new WebPubSubHumanChatUser("Message Test User", BuiltInChatRoles.UserNormal));
                WebPubSubChatRoom room = await _client.CreateOrReplaceRoomAsync(roomId,
                    new WebPubSubChatRoom("Message Test Room"));
                conversationId = room.DefaultConversationId;
                await _client.CreateOrReplaceRoomMemberAsync(roomId, userId,
                    new WebPubSubChatRoomMember(BuiltInChatRoles.RoomMember));

                Uri clientAccessUri = await _client.GetClientAccessUriAsync(
                    new ClientAccessUriOptions { UserId = userId });
                if (Mode != RecordedTestMode.Playback)
                {
                    await ChatMessageSeeder.SendTextMessageAsync(clientAccessUri, conversationId, messageText);
                }

                WebPubSubChatMessage createdMessage = null;
                await foreach (WebPubSubChatMessage message in _client.GetMessagesAsync(conversationId))
                {
                    if (message.Content.Text == messageText)
                    {
                        createdMessage = message;
                        break;
                    }
                }

                Assert.That(createdMessage, Is.Not.Null, "The seeded chat message was not found.");
                messageId = createdMessage.Id;

                string updatedText = $"{messageText} updated";
                var updatedMessage = new UpdateMessageOptions
                {
                    Content = WebPubSubChatMessageContent.FromText(updatedText)
                };
                WebPubSubChatMessage updated = await _client.UpdateMessageAsync(conversationId, messageId, updatedMessage);
                Assert.That(updated.Content.Text, Is.EqualTo(updatedText));
                Assert.That(updated.CreatedBy, Is.EqualTo(createdMessage.CreatedBy));

                WebPubSubChatMessage fetchedMessage = null;
                await foreach (WebPubSubChatMessage message in _client.GetMessagesAsync(conversationId))
                {
                    if (message.Id == messageId)
                    {
                        fetchedMessage = message;
                        break;
                    }
                }

                Assert.That(fetchedMessage, Is.Not.Null);
                Assert.That(fetchedMessage.Content.Text, Is.EqualTo(updatedText));
                Assert.That(fetchedMessage.CreatedBy, Is.EqualTo(createdMessage.CreatedBy));

                await _client.DeleteMessageAsync(conversationId, messageId);
                messageId = null;
            }
            finally
            {
                if (conversationId != null && messageId != null)
                {
                    try
                    { await _client.DeleteMessageAsync(conversationId, messageId); }
                    catch { }
                }
                try
                { await _client.DeleteRoomMemberAsync(roomId, userId); }
                catch { }
                try
                { await _client.DeleteRoomAsync(roomId); }
                catch { }
                try
                { await _client.DeleteUserAsync(userId); }
                catch { }
            }
        }

        #endregion

        #region Room Members

        [RecordedTest]
        public async Task CreateListDeleteRoomMember()
        {
            const string roomId = "e2e-member-room";
            const string userId = "e2e-member-user";
            const string userRoleName = "user.e2e_member_role";
            const string roomRoleName = "room.e2e_member_role";

            try
            {
                await _client.CreateOrReplaceRoleAsync(userRoleName,
                    new WebPubSubChatRole(new[] { WebPubSubChatPermission.UserCreateRoom }));
                await _client.CreateOrReplaceRoleAsync(roomRoleName,
                    new WebPubSubChatRole(new[] { WebPubSubChatPermission.RoomPublishMessage }));
                await _client.CreateOrReplaceUserAsync(userId,
                    new WebPubSubHumanChatUser("TestMemberUser", userRoleName));
                await _client.CreateOrReplaceRoomAsync(roomId, new WebPubSubChatRoom("Member Test Room"));

                WebPubSubChatRoomMember created = await _client.CreateOrReplaceRoomMemberAsync(roomId, userId,
                    new WebPubSubChatRoomMember(roomRoleName));
                Assert.That(created.UserId, Is.EqualTo(userId));
                Assert.That(created.RoleName, Is.EqualTo(roomRoleName));

                var members = new List<WebPubSubChatRoomMember>();
                await foreach (WebPubSubChatRoomMember member in _client.GetRoomMembersAsync(roomId))
                {
                    members.Add(member);
                }
                Assert.That(members.Any(m => m.UserId == userId && m.RoleName == roomRoleName), Is.True);

                await _client.DeleteRoomMemberAsync(roomId, userId);
            }
            finally
            {
                try
                { await _client.DeleteRoomAsync(roomId); }
                catch { }
                try
                { await _client.DeleteUserAsync(userId); }
                catch { }
                try
                { await _client.DeleteRoleAsync(userRoleName); }
                catch { }
                try
                { await _client.DeleteRoleAsync(roomRoleName); }
                catch { }
            }
        }

        #endregion

        #region Users

        [RecordedTest]
        public async Task CreateGetDeleteUser()
        {
            const string userId = "e2e-test-user";
            const string roleName = "user.e2e_user_role";

            await _client.CreateOrReplaceRoleAsync(roleName,
                new WebPubSubChatRole(new[] { WebPubSubChatPermission.UserCreateRoom }));

            try
            {
                WebPubSubChatUser created = await _client.CreateOrReplaceUserAsync(userId,
                    new WebPubSubHumanChatUser("TestUser", roleName));
                Assert.That(created.Id, Is.EqualTo(userId));
                Assert.That(created, Is.InstanceOf<WebPubSubHumanChatUser>());

                WebPubSubChatUser fetched = await _client.GetUserAsync(userId);
                Assert.That(fetched.Id, Is.EqualTo(userId));
            }
            finally
            {
                try
                { await _client.DeleteUserAsync(userId); }
                catch { }
                try
                { await _client.DeleteRoleAsync(roleName); }
                catch { }
            }
        }

        #endregion

        #region Client Access

        [RecordedTest]
        public async Task AccessKeyClientCanGetClientAccessUri()
        {
            RequireLocalAuth();

            const string userId = "e2e-access-user";
            const string roleName = "user.e2e_access_role";

            await _client.CreateOrReplaceRoleAsync(roleName,
                new WebPubSubChatRole(new[] { WebPubSubChatPermission.UserCreateRoom }));
            await _client.CreateOrReplaceUserAsync(userId,
                new WebPubSubHumanChatUser("AccessUser", roleName));

            try
            {
                Uri uri = await _accessKeyClient.GetClientAccessUriAsync(
                    new ClientAccessUriOptions { UserId = userId });

                Assert.That(uri, Is.Not.Null);
                Assert.That(uri.ToString(), Does.Contain("access_token="));
            }
            finally
            {
                try
                { await _client.DeleteUserAsync(userId); }
                catch { }
                try
                { await _client.DeleteRoleAsync(roleName); }
                catch { }
            }
        }

        private void RequireLocalAuth()
        {
            if (TestEnvironment.DisableLocalAuth)
            {
                Assert.Ignore("This test requires a resource with local authentication enabled.");
            }
        }

        #endregion
    }
}
