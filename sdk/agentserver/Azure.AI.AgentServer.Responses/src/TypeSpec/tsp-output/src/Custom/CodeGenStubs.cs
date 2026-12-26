// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.AI.AgentServer.Responses.Models;

/// <summary>
/// Customization stub that maps the generated <c>ConversationParam2</c> to <see cref="ConversationParam"/>.
/// </summary>
// Internal: no public member exposes it; OpenAI's ResponseConversationOptions is the public type.
[CodeGenType("ConversationParam2")]
internal partial class ConversationParam { }

/// <summary>
/// Customization stub that keeps the generated <see cref="ApiErrorResponse"/> (and its <c>ApiError</c>).
/// </summary>
// Only hand-written code (Internal/ApiErrorFactory.cs, ResponsesExceptionFilter.cs) uses the error
// envelope, so the generator would otherwise trim it as unreferenced.
internal partial class ApiErrorResponse { }
