// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Utilities;
using Microsoft.TypeSpec.Generator.EmitterRpc;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Azure.Generator.Management.Visitors
{
    /// <summary>
    /// Validates historical model factory overloads synthesized by MTG without mutating their bodies.
    /// </summary>
    internal static class ModelFactoryBackwardCompatHelper
    {
        /// <summary>
        /// Warns and omits a generated historical overload when it drops an argument that reached
        /// the returned model in the selected GA implementation.
        /// </summary>
        internal static void RemoveUnsafeHistoricalFactoryOverloads(ModelFactoryProvider factory)
        {
            var contract = ManagementClientGenerator.Instance.SourceInputModel?.LastContract;
            if (contract is null || !factory.Methods.Any(IsBackwardCompatMethod))
            {
                return;
            }

            var configuration = ManagementClientGenerator.Instance.Configuration;
            var selectedVersion = HistoricalFactoryUsage.SelectedVersion(configuration.OutputDirectory, configuration.PackageName);
            var historicalUsage = HistoricalFactoryUsage.Read(contract, factory.Type, selectedVersion, configuration.PackageName);
            var unsafeOverloads = new HashSet<MethodProvider>();
            foreach (var method in factory.Methods.Where(IsBackwardCompatMethod))
            {
                if (ModelFactoryVisitor.IsRemovalAcceptedInBaseline(factory, method.Signature)
                    || factory.CustomCodeView?.Methods.Any(custom =>
                        ModelFactoryVisitor.HasSameCSharpSignature(custom.Signature, method.Signature)) == true
                    || !historicalUsage.TryGetValue(HistoricalFactoryUsage.Key(method.Signature), out var preserved)
                    || !TryGetGeneratedReturnExpression(method, out var returned))
                {
                    continue;
                }

                foreach (var parameter in method.Signature.Parameters)
                {
                    if (preserved.Contains(parameter.Name) && ReferencesParameter(returned, parameter) == false)
                    {
                        unsafeOverloads.Add(method);
                        var parameters = string.Join(", ", method.Signature.Parameters.Select(p => $"{p.Type} {p.Name}"));
                        ManagementClientGenerator.Instance.Emitter.ReportDiagnostic("general-warning",
                            $"Compatibility factory '{factory.Type.FullyQualifiedName}.{method.Signature.Name}({parameters})' was not restored: " +
                            $"parameter '{parameter.Name}' reached the returned model in the previous GA implementation, " +
                            "but the generator cannot infer a lossless mapping to the current model. " +
                            "Provide an explicit compatibility customization or accept the missing overload in the ApiCompat baseline.",
                            severity: EmitterDiagnosticSeverity.Warning);
                        break;
                    }
                }
            }

            if (unsafeOverloads.Count > 0)
            {
                factory.Update(methods: factory.Methods.Where(method => !unsafeOverloads.Contains(method)));
            }
        }

        /// <summary>
        /// Returns true when a method is a hidden backward-compatibility overload.
        /// </summary>
        internal static bool IsBackwardCompatMethod(MethodProvider method)
        {
            return method.Signature.Attributes.Any(attribute =>
                attribute.Type is { IsFrameworkType: true }
                && attribute.Type.FrameworkType == typeof(EditorBrowsableAttribute));
        }

        private static bool TryGetGeneratedReturnExpression(MethodProvider method, out ValueExpression returned)
        {
            returned = null!;
            var statements = method.BodyStatements?
                .Where(statement => !ReferenceEquals(statement, MethodBodyStatement.Empty)
                    && !ReferenceEquals(statement, MethodBodyStatement.EmptyLine))
                .ToArray();
            if (statements is not { Length: > 0 }
                || statements[^1] is not ExpressionStatement
                {
                    Expression: KeywordExpression
                    {
                        Keyword: "return",
                        Expression: { } returnExpression
                    }
                }
                || returnExpression is not (NewInstanceExpression or InvokeMethodExpression))
            {
                return false;
            }

            foreach (var statement in statements[..^1])
            {
                if (statement is not ExpressionStatement
                    {
                        Expression: AssignmentExpression
                        {
                            UseNullCoalesce: true,
                            Variable: VariableExpression variable
                        }
                    }
                    || !method.Signature.Parameters.Any(parameter =>
                        string.Equals(parameter.Name, variable.Declaration.RequestedName, StringComparison.Ordinal)))
                {
                    return false;
                }
            }

            returned = returnExpression;
            return true;
        }

        // Unknown expressions cannot prove that a historical argument was discarded.
        private static bool? ReferencesParameter(ValueExpression expression, ParameterProvider parameter)
        {
            if (ReferenceEquals(expression, parameter))
            {
                return true;
            }

            return expression switch
            {
                VariableExpression variable => string.Equals(
                    variable.Declaration.RequestedName,
                    parameter.Name,
                    StringComparison.Ordinal),
                PositionalParameterReferenceExpression positional => ReferencesParameter(positional.ParameterValue, parameter),
                MemberExpression { Inner: not null } member => ReferencesParameter(member.Inner, parameter),
                ScopedApi scoped => ReferencesParameter(scoped.Original, parameter),
                CastExpression cast => ReferencesParameter(cast.Inner, parameter),
                NullConditionalExpression conditional => ReferencesParameter(conditional.Inner, parameter),
                TernaryConditionalExpression ternary => ReferencesParameter(ternary.Condition, parameter)
                    | ReferencesParameter(ternary.Consequent, parameter)
                    | ReferencesParameter(ternary.Alternative, parameter),
                InvokeMethodExpression invoke => (invoke.InstanceReference is null
                    ? false : ReferencesParameter(invoke.InstanceReference, parameter))
                    | ReferencesAny(invoke.Arguments, parameter),
                NewInstanceExpression instance => ReferencesAny(instance.Parameters, parameter)
                    | (instance.InitExpression is null ? false : ReferencesParameter(instance.InitExpression, parameter)),
                ObjectInitializerExpression initializer => ReferencesAny(initializer.Values.Values, parameter),
                BinaryOperatorExpression binary => ReferencesParameter(binary.Left, parameter)
                    | ReferencesParameter(binary.Right, parameter),
                KeywordExpression { Expression: not null } keyword => ReferencesParameter(keyword.Expression, parameter),
                LiteralExpression or TypeReferenceExpression => false,
                KeywordExpression { Keyword: "default" or "null" or "true" or "false" } => false,
                _ => null
            };
        }

        private static bool? ReferencesAny(IEnumerable<ValueExpression> expressions, ParameterProvider parameter)
        {
            bool? references = false;
            foreach (var expression in expressions)
            {
                references |= ReferencesParameter(expression, parameter);
                if (references == true)
                {
                    return true;
                }
            }
            return references;
        }
    }
}
