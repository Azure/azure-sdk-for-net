// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Samples;

namespace Samples.Models
{
    public partial class WirePathCustomization
    {
        [WirePath("settings.value")]
        public string Value { get; set; }
    }
}
