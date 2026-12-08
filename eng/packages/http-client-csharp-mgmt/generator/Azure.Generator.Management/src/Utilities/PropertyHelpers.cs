// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Primitives;
using Humanizer;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;
using System;
using System.Collections.Generic;
using System.Linq;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Management.Utilities
{
    internal class PropertyHelpers
    {
        public static IReadOnlyList<PropertyProvider> GetAllProperties(ModelProvider propertyModelProvider)
        {
            var result = new List<PropertyProvider>();
            var baseType = propertyModelProvider.BaseModelProvider;
            var baseTypes = new Stack<ModelProvider>();

            // Recursively get properties from base types
            while (baseType is not null)
            {
                baseTypes.Push(baseType);
                baseType = baseType.BaseModelProvider;
            }
            while (baseTypes.TryPop(out var item))
            {
                result.AddRange(item.CanonicalView.Properties);
            }
            result.AddRange(propertyModelProvider.CanonicalView.Properties);
            return result;
        }

        public static (bool IsReadOnly, bool? IncludeGetterNullCheck, bool IncludeSetterNullCheck) GetFlags(PropertyProvider property, PropertyProvider innerProperty)
        {
            var isInnerPropertyReadOnly = !innerProperty.Body.HasSetter;
            var isPropertyReadOnly = !property.Body.HasSetter;
            if (!isPropertyReadOnly && isInnerPropertyReadOnly)
            {
                if (HasDefaultPublicCtor(innerProperty.EnclosingType as ModelProvider))
                {
                    if (innerProperty.Type.Arguments.Count > 0)
                        return (true, true, false);
                    else
                        return (true, false, false);
                }
                else
                {
                    return (false, false, false);
                }
            }
            else if (!isPropertyReadOnly && !isInnerPropertyReadOnly)
            {
                if (HasDefaultPublicCtor(innerProperty.EnclosingType as ModelProvider))
                    return (false, false, true);
                else
                    return (false, false, false);
            }

            return (true, null, false);
        }

        private static bool HasDefaultPublicCtor(ModelProvider? innerModel)
        {
            if (innerModel is null)
                return false;

            foreach (var ctor in innerModel.Constructors)
            {
                if (ctor.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Public) && !ctor.Signature.Parameters.Any())
                    return true;
            }

            return false;
        }

        public static MethodBodyStatement BuildGetter(bool? includeGetterNullCheck, PropertyProvider internalProperty, TypeProvider innerModel, PropertyProvider innerProperty, CSharpType publicPropertyType)
        {
            var checkNullExpression = new MemberExpression(null, internalProperty.Name).Is(Null);
            ValueExpression value = new MemberExpression(internalProperty, innerProperty.Name);
            if (publicPropertyType is { IsValueType: true, IsNullable: false } && innerProperty.Type.IsNullable)
            {
                // Keep the wire value optional without changing the shipped non-nullable API.
                value = value.Invoke(nameof(Nullable<int>.GetValueOrDefault));
            }
            var guardedDefault = publicPropertyType.IsNullable && innerProperty.Type.IsValueType && !innerProperty.Type.IsNullable
                ? Default.CastTo(innerProperty.Type.WithNullable(true))
                : Default;
            var shouldNullGuard = internalProperty.Type.IsNullable || internalProperty.WireInfo?.IsRequired == false || innerModel.Type.IsNullable;
            // For collection types, we initialize the internal property if it's null and return the inner property.
            if (innerProperty.Type.IsCollection && internalProperty.WireInfo?.IsRequired == true)
            {
                if (!internalProperty.Body.HasSetter)
                {
                    return Return(new TernaryConditionalExpression(checkNullExpression, guardedDefault, value));
                }

                return new List<MethodBodyStatement> {
                    new IfStatement(checkNullExpression)
                    {
                        internalProperty.Assign(New.Instance(innerModel.Type)).Terminate()
                    },
                    Return(value)
                };
            }

            if (includeGetterNullCheck == true)
            {
                return new List<MethodBodyStatement> {
                    new IfStatement(checkNullExpression)
                    {
                        internalProperty.Assign(New.Instance(innerModel.Type)).Terminate()
                    },
                    Return(value)
                };
            }
            else if (includeGetterNullCheck == false)
            {
                // For collection types with a settable internal property, initialize the internal property
                // to avoid returning null, which would cause NullReferenceException during serialization.
                if (innerProperty.Type.IsCollection && internalProperty.Body.HasSetter)
                {
                    return new List<MethodBodyStatement> {
                        new IfStatement(checkNullExpression)
                        {
                            internalProperty.Assign(New.Instance(innerModel.Type)).Terminate()
                        },
                        Return(value)
                    };
                }
                return Return(new TernaryConditionalExpression(checkNullExpression, guardedDefault, value));
            }
            else
            {
                if (shouldNullGuard)
                {
                    return Return(new TernaryConditionalExpression(checkNullExpression, guardedDefault, value));
                }
                return Return(value);
            }
        }

        public static MethodBodyStatement? BuildSetterForPropertyFlatten(ModelProvider innerModel, PropertyProvider internalProperty, PropertyProvider innerProperty, bool isPropertyLiftedToNullable, out bool skipsWrapperCreationOnNull, bool allowCollectionSetter = false)
        {
            skipsWrapperCreationOnNull = false;
            if (innerProperty.Type.IsCollection && !allowCollectionSetter)
            {
                return null;
            }

            // Use the shared "lazy-create wrapper, then assign leaf" pattern. When the
            // public setter receives Nullable<T> for a non-nullable value-type inner, the
            // helper guards on HasValue so a null assignment is a no-op rather than
            // silently erasing the inner leaf to default(T). Setting a leaf to null does
            // NOT clear sibling leaves on the same parent. For already-nullable inners
            // and reference types the public type matches the inner type and the value
            // is passed through directly.
            // A forwarding setter only skips creating an absent wrapper for null when the
            // property it forwards to actually behaves that way.
            skipsWrapperCreationOnNull = ForwardsSkipOnNull(innerProperty);
            return BuildLazyCreateAndAssignSetter(innerModel, internalProperty, innerProperty, isPropertyLiftedToNullable, skipsWrapperCreationOnNull);
        }

        public static MethodBodyStatement? BuildSetterForSafeFlatten(bool includeSetterCheck, ModelProvider innerModel, PropertyProvider internalProperty, PropertyProvider innerProperty, bool isPropertyLiftedToNullable, out bool skipsWrapperCreationOnNull)
        {
            skipsWrapperCreationOnNull = false;
            // To not introduce breaking change, for collection types, we keep the setter for collection-type properties during safe flatten.
            if (includeSetterCheck)
            {
                // Same shape as property flatten: lazy-create the wrapper and assign the
                // leaf, with a HasValue guard around the body when the public type was
                // lifted to Nullable<T> over a non-nullable value-type inner.
                skipsWrapperCreationOnNull = ForwardsSkipOnNull(innerProperty);
                return BuildLazyCreateAndAssignSetter(innerModel, internalProperty, innerProperty, isPropertyLiftedToNullable, skipsWrapperCreationOnNull);
            }

            var setter = new List<MethodBodyStatement>();
            var internalPropertyExpression = new MemberExpression(null, internalProperty.Name);
            var needsUnwrap = isPropertyLiftedToNullable && innerProperty.Type.IsValueType && !innerProperty.Type.IsNullable;
            if (needsUnwrap)
            {
                // Inner model has no parameterless ctor — the single required ctor arg IS the
                // lifted leaf, so the parent's only meaningful state is that one value. In this
                // safe-flatten case, assigning null is interpreted as "erase the parent": we
                // wrap a non-null value in a new parent, and set the parent to null otherwise.
                var hasValueGuard = Value.Property(nameof(Nullable<int>.HasValue));
                var unwrappedValue = Value.Property(nameof(Nullable<int>.Value));
                setter.Add(internalPropertyExpression.Assign(new TernaryConditionalExpression(hasValueGuard, New.Instance(innerModel.Type!, unwrappedValue), Default)).Terminate());
            }
            else
            {
                // When the inner property is itself a flattened property (chained safe-flatten across
                // 3+ levels of single-property models), `new innerModel(value)` is invalid because the
                // value's type does not match any constructor parameter on innerModel. In that case we
                // fall back to the safe pattern of constructing innerModel via its parameterless
                // (internal) constructor and delegating the assignment through innerProperty's own
                // flattened setter. See https://github.com/microsoft/typespec/issues/7380.
                if (innerProperty is FlattenedPropertyProvider)
                {
                    skipsWrapperCreationOnNull = ForwardsSkipOnNull(innerProperty);
                    return BuildLazyCreateAndAssignSetter(innerModel, internalProperty, innerProperty, isPropertyLiftedToNullable, skipsWrapperCreationOnNull);
                }
                else if (internalProperty.WireInfo?.IsRequired == false && innerProperty.WireInfo?.IsRequired == true && !innerProperty.Type.IsNullable && !innerProperty.Type.IsValueType && !innerProperty.Type.IsCollection)
                {
                    // Safe-flatten has only one public leaf, so an absent reference value
                    // represents an absent optional wrapper. Avoid constructing a required non-nullable leaf
                    // wrapper with null, which would fail its constructor validation. This is the only
                    // setter shape that originates the "skips wrapper creation on null" semantics.
                    skipsWrapperCreationOnNull = true;
                    setter.Add(internalPropertyExpression.Assign(
                        new TernaryConditionalExpression(
                            Value.Is(Null),
                            Default,
                            New.Instance(innerModel.Type!, Value))).Terminate());
                }
                else
                {
                    setter.Add(internalPropertyExpression.Assign(New.Instance(innerModel.Type, Value)).Terminate());
                }
            }
            return setter;
        }

        // A forwarding setter propagates the "skip wrapper creation on null" semantics only from a
        // flattened property whose own generated setter recorded it (see
        // FlattenedPropertyProvider.SkipsWrapperCreationOnNull). Value types are excluded because
        // null has a different meaning for Nullable<T> forwarding.
        private static bool ForwardsSkipOnNull(PropertyProvider innerProperty)
            => innerProperty is FlattenedPropertyProvider { SkipsWrapperCreationOnNull: true }
                && !innerProperty.Type.IsValueType;

        // Emits the canonical "lazy-create wrapper, then assign leaf" setter body. When
        // the public property is lifted to Nullable<T> over a non-nullable value-type
        // inner the body is wrapped in `if (value.HasValue) { ... }` so a null
        // assignment is a no-op (the only safe choice — there's no original value to
        // preserve and assigning default(T) would silently corrupt the inner leaf).
        private static MethodBodyStatement BuildLazyCreateAndAssignSetter(ModelProvider innerModel, PropertyProvider internalProperty, PropertyProvider innerProperty, bool isPropertyLiftedToNullable, bool skipWrapperCreationOnNull = false)
        {
            var internalPropertyExpression = new MemberExpression(null, internalProperty.Name);
            var needsUnwrap = isPropertyLiftedToNullable && innerProperty.Type.IsValueType && !innerProperty.Type.IsNullable;
            var createWrapper = new List<MethodBodyStatement>();
            if (skipWrapperCreationOnNull)
            {
                createWrapper.Add(new IfStatement(Value.Is(Null)) { Return() });
            }
            createWrapper.Add(internalPropertyExpression.Assign(New.Instance(innerModel.Type!)).Terminate());
            var lazyCreateAndAssign = new List<MethodBodyStatement>
            {
                new IfStatement(internalPropertyExpression.Is(Null))
                {
                    createWrapper
                },
                internalPropertyExpression.Property(innerProperty.Name).Assign(needsUnwrap ? Value.Property(nameof(Nullable<int>.Value)) : Value).Terminate()
            };

            if (needsUnwrap)
            {
                return new IfStatement(Value.Property(nameof(Nullable<int>.HasValue)))
                {
                    lazyCreateAndAssign
                };
            }

            return lazyCreateAndAssign;
        }

        public static string GetCombinedPropertyName(PropertyProvider innerProperty, PropertyProvider immediateParentProperty, string? innerPropertyName = null)
        {
            var immediateParentPropertyName = GetPropertyName(immediateParentProperty);
            var name = innerPropertyName ?? innerProperty.Name;

            if (innerProperty.Type.Equals(typeof(bool)) || innerProperty.Type.Equals(typeof(bool?)))
            {
                return name.Equals("Enabled", StringComparison.Ordinal) ? $"{immediateParentPropertyName}{name}" : name;
            }

            if (name.Equals("Id", StringComparison.Ordinal))
                return $"{immediateParentPropertyName}{name}";

            if (immediateParentPropertyName.EndsWith(name, StringComparison.Ordinal))
                return immediateParentPropertyName;

            var parentWords = immediateParentPropertyName.SplitByCamelCase();
            bool suffixStripped = false;
            if (immediateParentPropertyName.EndsWith("Profile", StringComparison.Ordinal) ||
                immediateParentPropertyName.EndsWith("Policy", StringComparison.Ordinal) ||
                immediateParentPropertyName.EndsWith("Configuration", StringComparison.Ordinal) ||
                immediateParentPropertyName.EndsWith("Properties", StringComparison.Ordinal) ||
                immediateParentPropertyName.EndsWith("Settings", StringComparison.Ordinal))
            {
                parentWords = parentWords.Take(parentWords.Count() - 1);
                suffixStripped = true;
            }

            var parentWordArray = parentWords.ToArray();
            var parentWordsHash = new HashSet<string>(parentWordArray);
            var nameWords = name.SplitByCamelCase().ToArray();
            var lastWord = string.Empty;
            for (int i = 0; i < nameWords.Length; i++)
            {
                var word = nameWords[i];
                lastWord = word;
                if (parentWordsHash.Contains(word))
                {
                    if (i == nameWords.Length - 2 && parentWordArray.Length >= 2 && word.Equals(parentWordArray[parentWordArray.Length - 2], StringComparison.Ordinal))
                    {
                        parentWords = parentWords.Take(parentWords.Count() - 2);
                        break;
                    }
                    {
                        return name;
                    }
                }

                //need to pluralize or singularize the last word and check
                if (i == nameWords.Length - 1 && (parentWordsHash.Contains(lastWord.Pluralize()) || (suffixStripped && parentWordsHash.Contains(lastWord.Singularize()))))
                    return name;
            }

            immediateParentPropertyName = string.Join("", parentWords);

            return $"{immediateParentPropertyName}{name}";
        }

        private static string GetPropertyName(PropertyProvider property)
        {
            const string properties = "Properties";
            if (property.Name.Equals(properties, StringComparison.Ordinal))
            {
                string typeName = property.Type.Name;
                int index = typeName.IndexOf(properties);
                if (index > -1 && index + properties.Length == typeName.Length)
                    return typeName.Substring(0, index);

                return typeName;
            }
            return property.Name;
        }
    }
}
