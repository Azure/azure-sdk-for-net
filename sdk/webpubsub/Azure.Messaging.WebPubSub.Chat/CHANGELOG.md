# Release History

## 1.0.0 (Unreleased)

### Features Added

- First stable release of the Azure Web PubSub Chat client library for .NET, targeting service API version `2026-11-01` by default.
- Exposed `WebPubSubChatUser.Kind` and its `WebPubSubChatUserKind` discriminator type.

### Breaking Changes

- Removed preview service API versions `ServiceVersion.V2026_02_01_Preview` and `ServiceVersion.V2026_08_01_Preview` from `WebPubSubChatServiceClientOptions.ServiceVersion` in favor of `ServiceVersion.V2026_11_01`.
- Renamed `ChatTopic` to `WebPubSubChatTopic`, `ChatTopicState` to `WebPubSubChatTopicState`, and `ChatPermission` to `WebPubSubChatPermission`.
- Replaced `ChatUserRoom` with `WebPubSubChatRoom` as the item type returned by `GetRoomsForUser` and `GetRoomsForUserAsync`.
- Renamed `WebPubSubChatRoom.DefaultConversation` to `DefaultConversationId`.
- Renamed `Etag` to `ETag` across all models.
- Made `WebPubSubChatMessage` output-only by removing its public constructor and property setters; use `UpdateMessageOptions` to update messages.

### Bugs Fixed

- Fixed authentication in the settings-based client constructor, which did not authenticate requests in `1.0.0-beta.2`. Clients registered with `AddWebPubSubChatServiceClient` now authenticate correctly.

## 1.0.0-beta.2 (2026-11-25)

### Features Added

- Regenerated the client from service API version `2026-08-01-preview`, now the default.
- Added pageable listing of rooms, users, topics, and rooms associated with a user.
- Added topic creation, retrieval, merge-patch updates, and conditional soft deletion, with topic lifecycle states and conversation metadata.
- Added `UpdateTopicOptions` and typed topic update methods returning the updated topic.
- Added `UpdateMessageOptions` for partial message updates, including explicit null assignments to clear the creator or content.

### Breaking Changes

- Renamed `WebPubSubChatConversation.ParentRoom` to `RoomId`, including the model factory parameter; the wire property remains `parentRoom`.
- Renamed typed create-or-replace request parameters from `resource` to `role`, `room`, `member`, `user`, and `topic`.
- The typed `UpdateMessage` and `UpdateMessageAsync` overloads now accept `UpdateMessageOptions` instead of `WebPubSubChatMessage`. The `RequestContent` overloads are unchanged.
- Create message content with `WebPubSubChatMessageContent.FromText` or `FromBinary` instead of a parameterless constructor and writable properties.
- Removed the initial `continuationToken` parameter from next-link pageable list methods. Resume paging with `AsPages(page.ContinuationToken)` instead.

## 1.0.0-beta.1 (2026-09-21)

### Features Added

- Initial beta release of the Azure Web PubSub Chat client library for .NET.
- Added `WebPubSubChatServiceClient` with support for connection string, `AzureKeyCredential`, and Microsoft Entra ID (`TokenCredential`) authentication.
- Added management of chat rooms, room members, users, and roles.
- Added reading of message history from a conversation, and updating and deleting messages.
- Added `GetClientAccessUri` to generate a client access URI for connecting to the service.
- Added generated extensible chat permissions (`ChatPermission`) and built-in roles (`BuiltInChatRoles`).
