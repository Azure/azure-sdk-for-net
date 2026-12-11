// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Messaging.WebPubSub.Chat
{
    // PATCH uses UpdateTopicOptions, so topic construction must still require a title.
    [CodeGenSuppress("WebPubSubChatTopic")]
    [CodeGenSuppress("WebPubSubChatTopic", typeof(string), typeof(WebPubSubChatTopicState))]
    public partial class WebPubSubChatTopic
    {
        // ModelReaderWriter needs a non-public parameterless constructor for deserialization.
        internal WebPubSubChatTopic()
        {
        }

        /// <summary> Initializes a new instance of <see cref="WebPubSubChatTopic"/>. </summary>
        /// <param name="title"> Topic title. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="title"/> is null. </exception>
        public WebPubSubChatTopic(string title)
        {
            Argument.AssertNotNull(title, nameof(title));

            Title = title;
        }

        // Default State to Normal so callers constructing a topic for CreateOrReplaceTopic do not have to pass it.
        /// <summary>
        /// Gets or sets the current lifecycle state of the topic. Defaults to <see cref="WebPubSubChatTopicState.Normal"/>.
        /// On <see cref="WebPubSubChatServiceClient.CreateOrReplaceTopic(string, string, WebPubSubChatTopic, MatchConditions, System.Threading.CancellationToken)"/> (PUT),
        /// <see cref="State"/> defaults to <see cref="WebPubSubChatTopicState.Normal"/> and the service resets the topic state to <see cref="WebPubSubChatTopicState.Normal"/>
        /// unless <see cref="State"/> is explicitly set (for example, to <see cref="WebPubSubChatTopicState.Archived"/>).
        /// </summary>
        public WebPubSubChatTopicState State { get; set; } = WebPubSubChatTopicState.Normal;
    }
}
