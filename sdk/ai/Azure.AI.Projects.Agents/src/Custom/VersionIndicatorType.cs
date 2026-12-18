// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.AI.Projects.Agents;

public readonly partial struct VersionIndicatorType
{
    // CUSTOM: Rename the generated VersionRef member to VersionReference to expand the abbreviation and
    // match VersionReferenceIndicator. The wire value remains "version_ref".
    /// <summary> Direct reference to a specific agent version. </summary>
    [CodeGenMember("VersionRef")]
    public static VersionIndicatorType VersionReference { get; } = new VersionIndicatorType(VersionReferenceValue);
}
