// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Input.Extensions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using System.IO;
using System.Linq;

namespace Azure.Generator.Management.Providers
{
    // Keep management's top-level helper contract while delegating the paging implementation
    // to Azure. Upstream's nested identity must not participate in customization lookup.
    internal sealed class ManagementCollectionResultDefinition(
        ClientProvider client,
        InputPagingServiceMethod method,
        CSharpType? itemType,
        bool isAsync,
        TypeProvider implementation) : CollectionResultDefinition(client, method, itemType, isAsync)
    {
        protected override TypeProvider BuildDeclaringTypeProvider() => null!;

        protected override string BuildName()
            => $"{Client.Name}{Operation.Name.ToIdentifierName()}{(IsAsync ? "Async" : "")}CollectionResult{(ItemModelType is null ? "" : "OfT")}";

        protected override string BuildRelativeFilePath()
            => Path.Combine("src", "Generated", "CollectionResults", $"{Name}.cs");

        protected override CSharpType[] BuildImplements() => implementation.Implements.ToArray();

        protected override FieldProvider[] BuildFields() => implementation.Fields.ToArray();

        protected override MethodProvider[] BuildMethods()
        {
            // Azure builds its documentation lazily from Name. Synchronize before materializing
            // members, including after a visitor reset or a management identity allocation.
            implementation.Update(name: Name);
            return implementation.Methods.Select(method => method.BodyStatements is { } body
                ? new MethodProvider(method.Signature, body, this, method.XmlDocs, method.Suppressions)
                : new MethodProvider(method.Signature, method.BodyExpression!, this, method.XmlDocs, method.Suppressions)).ToArray();
        }

        protected override ConstructorProvider[] BuildConstructors()
        {
            // Update invalidates the delegated constructor cache, even if its name is unchanged.
            // Do this before reading signatures: the writer can request constructors before methods,
            // and the final management rename invalidates our constructors after visitors have run.
            implementation.Update(name: Name);
            return implementation.Constructors.Select(constructor =>
            {
                var signature = constructor.Signature;
                var adapted = new ConstructorSignature(Type, signature.Description, signature.Modifiers,
                    signature.Parameters, signature.Attributes, signature.Initializer);
                return constructor.BodyStatements is { } body
                    ? new ConstructorProvider(adapted, body, this, suppressions: constructor.Suppressions)
                    : new ConstructorProvider(adapted, constructor.BodyExpression!, this, suppressions: constructor.Suppressions);
            }).ToArray();
        }

        public override void Reset()
        {
            implementation.Reset();
            base.Reset();
        }
    }
}