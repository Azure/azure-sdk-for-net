// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Samples
{
    public static class DefaultEnumDiscriminatorConsumers
    {
        public static object[] Create()
            => [SamplesModelFactory.DiscriminatorModel(), SamplesModelFactory.DiscriminatorModel(null), SamplesModelFactory.DiscriminatorModel("Known"),
                new Models.UnknownDiscriminatorModel(default, null)];
    }
}