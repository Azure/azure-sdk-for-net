// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Messaging.WebPubSub.Chat
{
    // WebPubSubChatServiceClientSettings is marked internal because the generated settings-based
    // constructor does not yet bind the required Hub property.
    [CodeGenType("WebPubSubChatServiceClientSettings")]
    internal partial class WebPubSubChatServiceClientSettings
    {
    }
}
