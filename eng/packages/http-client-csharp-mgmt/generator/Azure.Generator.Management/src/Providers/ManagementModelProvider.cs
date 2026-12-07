// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Utilities;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Providers;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Azure.Generator.Management.Providers
{
    /// <summary>
    /// ModelProvider used for non-resource management-plane models.
    /// </summary>
    internal class ManagementModelProvider : ScmModelProvider
    {
        public ManagementModelProvider(InputModelType inputModel)
            : base(inputModel)
        {
        }

        internal string NormalizeRequestModelName(string name) => NormalizeTypeNameForNewContract(name);

        // Preserve the existing management metadata contract through upstream's
        // per-wrapper eligibility hook, without running the retired flatten visitor.
        protected override bool SupportsSafePropertyFlattening(InputModelType model) =>
            base.SupportsSafePropertyFlattening(model) &&
            !ManagementClientGenerator.Instance.InputLibrary.SafeFlattenDisabledModels.Contains(model);

        protected override bool SupportsReadOnlyPropertyFlattening => true;

        protected override IReadOnlyList<ConstructorProvider> BuildConstructorsForBackCompatibility(IEnumerable<ConstructorProvider> originalConstructors)
        {
            var original = originalConstructors.ToArray();
            return ConstructorProviderHelpers.RestoreValueTypeNullabilityOverloads(
                this, original, base.BuildConstructorsForBackCompatibility(original));
        }

        // Non-resource management-plane models are emitted under .Models. Build their
        // Type there up front so references cached before namespace visitors run do not
        // keep a stale root namespace.
        protected override string BuildNamespace()
            => $"{ManagementClientGenerator.Instance.TypeFactory.PrimaryNamespace}.Models";

        protected override string BuildRelativeFilePath()
            => Path.Combine("src", "Generated", "Models", $"{Type.Name}.cs");
    }
}
