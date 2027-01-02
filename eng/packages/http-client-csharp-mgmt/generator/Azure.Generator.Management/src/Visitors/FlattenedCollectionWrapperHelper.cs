// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Primitives;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Management.Visitors
{
    /// <summary>
    /// Preserves non-null flattened collections without materializing absent optional wrappers
    /// during serialization, while ensuring mutations, sibling setters, and patches promote
    /// the lazily created wrapper.
    /// </summary>
    internal static class FlattenedCollectionWrapperHelper
    {
        public static void PreserveOptionalCollectionWrapper(
            ModelProvider model,
            PropertyProvider wrapper,
            IEnumerable<PropertyProvider> flattenedProperties)
        {
            var leaves = flattenedProperties.OfType<FlattenedPropertyProvider>().ToArray();
            if (TryInitializeOutputOnlyRequiredCollectionWrapper(model, wrapper, leaves))
            {
                return;
            }

            if (wrapper.WireInfo?.IsRequired != false ||
                wrapper.Body is not AutoPropertyBody { InitializationExpression: null } autoBody ||
                !TryGetFlattenedWrapperModel(model, wrapper, out var wrapperModel))
            {
                return;
            }

            var collections = leaves.Where(leaf => IsTrackableCollection(leaf.Type)).ToArray();
            if (collections.Length == 0)
            {
                return;
            }

            var backingName = "_flattened" + wrapper.Name;
            var hasWrapperName = "_hasFlattened" + wrapper.Name;
            if (model.Fields.Any(f => f.Name == backingName || f.Name == hasWrapperName))
            {
                return;
            }

            var backing = This.Property(backingName);
            var hasWrapper = This.Property(hasWrapperName).As<bool>();
            model.Update(fields:
            [
                .. model.Fields,
                new FieldProvider(FieldModifiers.Private, wrapper.Type, backingName, model),
                new FieldProvider(FieldModifiers.Private, typeof(bool), hasWrapperName, model)
            ]);

            wrapper.Update(body: BuildOptionalWrapperPropertyBody(backing, hasWrapper, collections, autoBody));
            UpdatePropagateSetForLazyWrapper(model, wrapper, backing, hasWrapper);
            UpdateFlattenedLeavesForLazyWrapper(leaves, wrapperModel, backing, hasWrapper);
        }

        private static bool IsTrackableCollection(CSharpType type)
            => type is { IsCollection: true, IsReadOnlyMemory: false };

        private static bool TryGetModelProvider(CSharpType type, [NotNullWhen(true)] out ModelProvider? modelProvider)
        {
            if (ManagementClientGenerator.Instance.TypeFactory.CSharpTypeMap.TryGetValue(type, out var typeProvider) && typeProvider is ModelProvider model)
            {
                modelProvider = model;
                return true;
            }

            modelProvider = null;
            return false;
        }

        private static bool HasAccessibleParameterlessConstructor(ModelProvider model)
            => model.Constructors.Concat(model.SerializationProviders.SelectMany(p => p.Constructors))
                .Any(c => c.Signature.Parameters.Count == 0 &&
                    (c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public) || c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Internal)));

        private static bool TryGetFlattenedWrapperModel(ModelProvider model, PropertyProvider wrapper, [NotNullWhen(true)] out ModelProvider? wrapperModel)
        {
            if (model.Properties.Contains(wrapper) &&
                model.CustomCodeView?.Properties.Any(p => p.Name == wrapper.Name) != true &&
                TryGetModelProvider(wrapper.Type, out wrapperModel) &&
                !wrapperModel.DeclarationModifiers.HasFlag(TypeSignatureModifiers.Abstract) &&
                HasAccessibleParameterlessConstructor(wrapperModel))
            {
                return true;
            }

            wrapperModel = null;
            return false;
        }

        private static bool TryInitializeOutputOnlyRequiredCollectionWrapper(
            ModelProvider model,
            PropertyProvider wrapper,
            FlattenedPropertyProvider[] leaves)
        {
            // Output-only intermediate models have no public constructor for the existing
            // required-wrapper initialization path. Initialize their required collection
            // wrapper for default construction; the full constructor still overwrites it.
            if (wrapper.WireInfo?.IsRequired != true ||
                wrapper.Body is not AutoPropertyBody { HasSetter: false, InitializationExpression: null } requiredBody ||
                model.Constructors.Any(c => c.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public)) ||
                !leaves.Any(leaf => IsTrackableCollection(leaf.Type)) ||
                !TryGetFlattenedWrapperModel(model, wrapper, out var requiredModel))
            {
                return false;
            }

            wrapper.Update(body: requiredBody with { InitializationExpression = New.Instance(requiredModel.Type) });
            return true;
        }

        private static MethodPropertyBody BuildOptionalWrapperPropertyBody(
            ValueExpression backing,
            ScopedApi<bool> hasWrapper,
            FlattenedPropertyProvider[] collections,
            AutoPropertyBody autoBody)
        {
            var definedCollections = collections.Select(leaf =>
            {
                var collection = backing.Property(leaf.OriginalProperty.Name);
                return collection.IsNot(Null).And(Static<OptionalDefinition>().Invoke("IsCollectionDefined", [collection]).As<bool>());
            }).Aggregate((left, right) => left.Or(right));

            var isPresent = hasWrapper.Or(backing.IsNot(Null).And(definedCollections));
            return new MethodPropertyBody(
                new MethodBodyStatement[]
                {
                    new IfStatement(isPresent) { Return(backing) },
                    Return(Null)
                },
                new MethodBodyStatement[]
                {
                    backing.Assign(Value).Terminate(),
                    hasWrapper.Assign(Value.IsNot(Null)).Terminate()
                },
                autoBody.HasSetter ? autoBody.SetterModifiers : MethodSignatureModifiers.Private);
        }

        private static void UpdatePropagateSetForLazyWrapper(
            ModelProvider model,
            PropertyProvider wrapper,
            ValueExpression backing,
            ScopedApi<bool> hasWrapper)
        {
            // Patch propagation must see a lazily created wrapper that was previously returned to the
            // caller; otherwise a patch recorded on the parent can hide later collection mutations.
            foreach (var propagateSet in model.SerializationProviders.SelectMany(p => p.Methods)
                .Where(m => m.Signature.Name == "PropagateSet" && m.Signature.Parameters.Count > 0 && m.BodyStatements is not null))
            {
                var localPath = propagateSet.Signature.Parameters[0].Invoke("SliceToStartOfPropertyName");
                var matchesWrapper = localPath.Invoke("StartsWith", LiteralU8(wrapper.WireInfo!.SerializedName)).As<bool>();
                var promote = new IfStatement(Not(hasWrapper).And(backing.IsNot(Null)).And(matchesWrapper))
                {
                    hasWrapper.Assign(True).Terminate()
                };
                propagateSet.Update(bodyStatements: new MethodBodyStatement[] { promote, propagateSet.BodyStatements! });
            }
        }

        private static void UpdateFlattenedLeavesForLazyWrapper(
            FlattenedPropertyProvider[] leaves,
            ModelProvider wrapperModel,
            ValueExpression backing,
            ScopedApi<bool> hasWrapper)
        {
            foreach (var leaf in leaves)
            {
                if (IsTrackableCollection(leaf.Type) && leaf.Body is MethodPropertyBody collectionBody)
                {
                    var innerName = leaf.OriginalProperty.Name;
                    var setter = collectionBody.Setter is not null
                        ? PrependLazyWrapperPromotion(collectionBody.Setter, backing, hasWrapper, guardNullableValue: false)
                        : null;
                    leaf.Update(body: new MethodPropertyBody(new MethodBodyStatement[]
                    {
                        backing.Assign(New.Instance(wrapperModel.Type), nullCoalesce: true).Terminate(),
                        Return(backing.Property(innerName))
                    }, setter, collectionBody.SetterModifiers));
                }
                else if (leaf.Body is MethodPropertyBody { Setter: not null } body)
                {
                    var guardNullableValue = leaf.Type.IsNullable && leaf.OriginalProperty.Type.IsValueType && !leaf.OriginalProperty.Type.IsNullable;
                    leaf.Update(body: new MethodPropertyBody(
                        body.Getter,
                        PrependLazyWrapperPromotion(body.Setter, backing, hasWrapper, guardNullableValue),
                        body.SetterModifiers));
                }
            }
        }

        private static MethodBodyStatement PrependLazyWrapperPromotion(
            MethodBodyStatement setter,
            ValueExpression backing,
            ScopedApi<bool> hasWrapper,
            bool guardNullableValue)
        {
            MethodBodyStatement promote = new IfStatement(Not(hasWrapper).And(backing.IsNot(Null)))
            {
                hasWrapper.Assign(True).Terminate()
            };
            if (guardNullableValue)
            {
                promote = new IfStatement(Value.Property(nameof(Nullable<int>.HasValue))) { promote };
            }
            return new MethodBodyStatement[] { promote, setter };
        }
    }
}
