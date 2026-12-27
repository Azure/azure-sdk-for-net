// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Developer.LoadTesting
{
    // The generated name 'Frequency' is too generic for a public SDK type.
    [CodeGenType("Frequency")]
    public readonly partial struct RecurrenceFrequency
    {
    }
}
