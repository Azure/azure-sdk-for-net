// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Azure.AI.Projects.Agents;

public partial class SkillInlineContent
{
    /// <summary> Initializes a new instance of <see cref="SkillInlineContent"/>. </summary>
    /// <param name="description"> A human-readable description of what the skill does and when to use it. </param>
    /// <param name="instructions"> The skill instructions in markdown format. This is the body content of the SKILL.md file. </param>
    /// <param name="license"> License name or reference to a bundled license file. </param>
    /// <param name="compatibility"> Environment requirements or compatibility notes for the skill. </param>
    /// <param name="metadata"> Arbitrary key-value metadata for additional properties. </param>
    /// <param name="allowedTools">List of pre-approved tools the skill may use. Experimental.</param>
    /// <param name="additionalBinaryDataProperties"> Keeps track of any properties unknown to the library. </param>
    internal SkillInlineContent(string description, string instructions, string license, string compatibility, IDictionary<string, string> metadata, IList<string> allowedTools, IDictionary<string, BinaryData> additionalBinaryDataProperties)
    {
        Description = description;
        Instructions = instructions;
        License = license;
        Compatibility = compatibility;
        Metadata = metadata;
        AllowedTools = allowedTools;
        _additionalBinaryDataProperties = additionalBinaryDataProperties;
    }
    /// <summary> List of pre-approved tools the skill may use. Please do not use this field, it ts used for compatibility only. </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public IList<string> AllowedTools { get; }
}
