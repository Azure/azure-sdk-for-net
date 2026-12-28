// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.AI.Projects;

public readonly partial struct CredentialType
{
    // CUSTOM: Rename the generated SAS member to Sas so the public acronym follows .NET PascalCase
    // naming guidelines. The wire value remains "SAS".
    /// <summary> Shared Access Signature (SAS) credential. </summary>
    [CodeGenMember("SAS")]
    public static CredentialType Sas { get; } = new CredentialType(SasValue);
}
