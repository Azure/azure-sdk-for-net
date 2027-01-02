// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Azure.Generator.Management.Utilities;
using Azure.Generator.Management.Visitors;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Snippets;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Xml;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;
using TernaryConditionalExpression = Microsoft.TypeSpec.Generator.Expressions.TernaryConditionalExpression;

namespace Azure.Generator.Management.Models;

/// <summary>
/// Represents a registry that maps parameter names to their contextual information for a given operation.
/// <para>
/// The <see cref="ParameterContextRegistry"/> is used to associate operation parameters with their corresponding
/// <see cref="ContextualParameter"/> (if available), which describes how a parameter value can be derived from the
/// resource identifier (Id) of the enclosing resource or resource collection. This mapping enables the generator
/// to determine which parameters are contextually available and which are pass-through (must be supplied by the caller).
/// </para>
/// <para>
/// The registry provides lookup and enumeration capabilities for parameter mappings, and supports argument population
/// for method invocations by resolving contextual values or falling back to method parameters as needed.
/// </para>
/// </summary>
internal class ParameterContextRegistry : IReadOnlyDictionary<string, ParameterContextMapping>
{
    private readonly IReadOnlyDictionary<string, ParameterContextMapping> _parameters;
    public ParameterContextRegistry(IReadOnlyList<ParameterContextMapping> parameters)
    {
        _parameters = parameters.ToDictionary(p => p.ParameterName);
    }

    public ParameterContextMapping this[string key] => _parameters[key];

    public IEnumerable<string> Keys => _parameters.Keys;

    public IEnumerable<ParameterContextMapping> Values => _parameters.Values;

    public int Count => _parameters.Count;

    public bool ContainsKey(string key)
    {
        return _parameters.ContainsKey(key);
    }

    public IEnumerator<KeyValuePair<string, ParameterContextMapping>> GetEnumerator()
    {
        return _parameters.GetEnumerator();
    }

    public bool TryGetValue(string key, [MaybeNullWhen(false)] out ParameterContextMapping value)
    {
        return _parameters.TryGetValue(key, out value);
    }

    public ParameterContextRegistry WithContextualParameterOverrides(IReadOnlyList<ParameterContextMapping> parameterOverrides)
    {
        if (parameterOverrides.Count == 0)
        {
            return this;
        }

        var merged = _parameters.ToDictionary(p => p.Key, p => p.Value);
        var changed = false;
        foreach (var parameterOverride in parameterOverrides)
        {
            if (parameterOverride.ContextualParameter is null)
            {
                continue;
            }

            if (merged.TryGetValue(parameterOverride.ParameterName, out var existing) &&
                existing.ContextualParameter is null)
            {
                merged[parameterOverride.ParameterName] = parameterOverride;
                changed = true;
            }
        }

        return changed ? new ParameterContextRegistry([.. merged.Values]) : this;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public IReadOnlyList<ValueExpression> PopulateArguments(
        ScopedApi<ResourceIdentifier> idProperty,
        IReadOnlyList<ParameterProvider> requestParameters,
        VariableExpression requestContext,
        IReadOnlyList<ParameterProvider> methodParameters)
    {
        var arguments = new List<ValueExpression>();
        // here we always assume that the parameter name matches the parameter name in the request path.
        foreach (var parameter in requestParameters)
        {
            // find the corresponding parameter in the parameter mapping
            if (TryGetValue(parameter.WireInfo.SerializedName, out var mapping))
            {
                // check if this is a contextual parameter
                if (mapping.ContextualParameter is not null)
                {
                    arguments.Add(Convert(mapping.ContextualParameter.BuildValueExpression(idProperty), mapping.ContextualParameter.ValueType, parameter.Type, parameter.WireInfo.SerializationFormat));
                }
                else
                {
                    // contextual is null then this is a pass through parameter
                    arguments.Add(FindParameter(methodParameters, parameter));
                }
            }
            else if (parameter.Type.Equals(typeof(RequestContent)))
            {
                // find the body parameter
                var bodyParameter = methodParameters.SingleOrDefault(p => p.Location == ParameterLocation.Body);
                if (bodyParameter is not null)
                {
                    if (bodyParameter.Type.CanCreateRequestContent())
                    {
                        // For primitive types (string, BinaryData, Stream, byte[]) that have a direct
                        // RequestContent.Create overload, use it instead of ToRequestContent.
                        var createContent = Static(typeof(RequestContent)).Invoke(
                            nameof(RequestContent.Create),
                            [bodyParameter]);
                        if (bodyParameter.Type.IsNullable)
                        {
                            arguments.Add(new TernaryConditionalExpression(bodyParameter.NotEqual(Null), createContent, Null));
                        }
                        else
                        {
                            arguments.Add(createContent);
                        }
                    }
                    else if (bodyParameter.Type.IsEnum)
                    {
                        // Enum/union body parameters do not have a generated ToRequestContent helper
                        // (that helper is only synthesized on MRW model types by SerializationVisitor).
                        // Serialize the enum value to its string form and route through RequestContent.Create.
                        ValueExpression bodyExpr = bodyParameter;
                        ValueExpression stringForm = bodyParameter.Type.IsStruct
                            // Extensible enum (readonly struct): use ToString().
                            ? (bodyParameter.Type.IsNullable
                                ? bodyExpr.NullConditional().InvokeToString()
                                : bodyExpr.InvokeToString())
                            // Fixed enum: use generated ToSerialString() extension.
                            : (bodyParameter.Type.IsNullable
                                ? bodyExpr.NullConditional().Invoke("ToSerialString")
                                : bodyExpr.Invoke("ToSerialString"));
                        var createContent = Static(typeof(RequestContent)).Invoke(
                            nameof(RequestContent.Create),
                            [stringForm]);
                        if (bodyParameter.Type.IsNullable)
                        {
                            arguments.Add(new TernaryConditionalExpression(bodyParameter.NotEqual(Null), createContent, Null));
                        }
                        else
                        {
                            arguments.Add(createContent);
                        }
                    }
                    else if (bodyParameter.Type.IsList)
                    {
                        var createContent = Static<BinaryContentHelperDefinition>().Invoke("FromEnumerable", [bodyParameter]);
                        if (bodyParameter.Type.IsNullable)
                        {
                            arguments.Add(new TernaryConditionalExpression(bodyParameter.NotEqual(Null), createContent, Null));
                        }
                        else
                        {
                            arguments.Add(createContent);
                        }
                    }
                    else if (bodyParameter.Type.IsDictionary)
                    {
                        var createContent = Static<BinaryContentHelperDefinition>().Invoke("FromDictionary", [bodyParameter]);
                        if (bodyParameter.Type.IsNullable)
                        {
                            arguments.Add(new TernaryConditionalExpression(bodyParameter.NotEqual(Null), createContent, Null));
                        }
                        else
                        {
                            arguments.Add(createContent);
                        }
                    }
                    else
                    {
                        arguments.Add(Static(bodyParameter.Type).Invoke(SerializationVisitor.ToRequestContentMethodName, [bodyParameter]));
                    }
                }
                else
                {
                    arguments.Add(Null);
                }
            }
            else if (parameter.Type.Equals(typeof(RequestContext)))
            {
                arguments.Add(requestContext);
            }
            else if (IsMatchConditionType(parameter.Type))
            {
                // Find the corresponding MatchConditions/RequestConditions parameter in the method parameters.
                // This handles the case where the MatchConditionsHeadersVisitor has merged separate
                // conditional header parameters into a single MatchConditions/RequestConditions parameter.
                var matchConditionsParam = methodParameters.FirstOrDefault(p => IsMatchConditionType(p.Type));
                arguments.Add(matchConditionsParam ?? (ValueExpression)Default);
            }
            else
            {
                // we did not find it and this parameter does not fall into any known conversion case, so we just pass it through.
                arguments.Add(FindParameter(methodParameters, parameter));
            }
        }

        return arguments;

        static ValueExpression FindParameter(IReadOnlyList<ParameterProvider> parameters, ParameterProvider parameterToFind)
        {
            var methodParam = parameters.SingleOrDefault(p => p.WireInfo.SerializedName == parameterToFind.WireInfo.SerializedName);
            if (methodParam != null)
            {
                return Convert(methodParam, methodParam.Type, parameterToFind.Type, parameterToFind.WireInfo.SerializationFormat);
            }

            return Default;
        }

        static ValueExpression Convert(ValueExpression expression, CSharpType fromType, CSharpType toType, SerializationFormat serializationFormat = SerializationFormat.Default)
        {
            if (fromType.Equals(toType))
            {
                return expression; // No conversion needed
            }

            if (toType.IsFrameworkType && toType.FrameworkType == typeof(Guid))
            {
                return Static<Guid>().Invoke(nameof(Guid.Parse), expression);
            }

            if (fromType.Equals(typeof(string)) && toType.IsFrameworkType)
            {
                var targetType = toType.FrameworkType;
                if (targetType == typeof(bool))
                {
                    return Static<bool>().Invoke(nameof(bool.Parse), expression);
                }

                if (IsNumericType(targetType))
                {
                    return Static(toType.WithNullable(false)).Invoke("Parse", expression, Static<CultureInfo>().Property(nameof(CultureInfo.InvariantCulture)));
                }

                if (targetType == typeof(DateTimeOffset))
                {
                    return ParseDateTimeOffset(expression, serializationFormat);
                }

                if (targetType == typeof(TimeSpan))
                {
                    return ParseTimeSpan(expression, serializationFormat);
                }

                if (targetType == typeof(Uri) || targetType == typeof(ResourceIdentifier))
                {
                    return New.Instance(toType.WithNullable(false), expression);
                }
            }

            if (fromType.IsEnum && toType.IsFrameworkType && (toType.FrameworkType == typeof(string) || IsNumericType(toType.FrameworkType)))
            {
                return SerializeEnum(expression, fromType, toType);
            }

            // Convert ResourceIdentifier to string by calling ToString()
            if (fromType.Equals(typeof(ResourceIdentifier)) && toType.IsFrameworkType && toType.FrameworkType == typeof(string))
            {
                return fromType.IsNullable ? expression.NullConditional().InvokeToString() : expression.InvokeToString();
            }

            // other unhandled cases, we will add when we need them in the future.
            return expression;
        }
    }

    private static ValueExpression ParseDateTimeOffset(ValueExpression expression, SerializationFormat serializationFormat)
    {
        var invariantCulture = Static<CultureInfo>().Property(nameof(CultureInfo.InvariantCulture));
        if (serializationFormat == SerializationFormat.DateTime_Unix)
        {
            return Static<DateTimeOffset>().Invoke(
                nameof(DateTimeOffset.FromUnixTimeSeconds),
                Static<long>().Invoke(nameof(long.Parse), expression, invariantCulture));
        }

        return Static<DateTimeOffset>().Invoke(
            nameof(DateTimeOffset.Parse),
            [expression, invariantCulture, Static<DateTimeStyles>().Property(nameof(DateTimeStyles.AssumeUniversal))]);
    }

    private static ValueExpression ParseTimeSpan(ValueExpression expression, SerializationFormat serializationFormat)
    {
        var invariantCulture = Static<CultureInfo>().Property(nameof(CultureInfo.InvariantCulture));
        return serializationFormat switch
        {
            SerializationFormat.Duration_Seconds or SerializationFormat.Duration_Seconds_Int64 =>
                Static<TimeSpan>().Invoke(nameof(TimeSpan.FromSeconds), Static<long>().Invoke(nameof(long.Parse), expression, invariantCulture)),
            SerializationFormat.Duration_Seconds_Float or SerializationFormat.Duration_Seconds_Double =>
                Static<TimeSpan>().Invoke(nameof(TimeSpan.FromSeconds), Static<double>().Invoke(nameof(double.Parse), expression, invariantCulture)),
            SerializationFormat.Duration_Milliseconds or SerializationFormat.Duration_Milliseconds_Int64 =>
                Static<TimeSpan>().Invoke(nameof(TimeSpan.FromMilliseconds), Static<long>().Invoke(nameof(long.Parse), expression, invariantCulture)),
            SerializationFormat.Duration_Milliseconds_Float or SerializationFormat.Duration_Milliseconds_Double =>
                Static<TimeSpan>().Invoke(nameof(TimeSpan.FromMilliseconds), Static<double>().Invoke(nameof(double.Parse), expression, invariantCulture)),
            SerializationFormat.Duration_Constant =>
                Static<TimeSpan>().Invoke(nameof(TimeSpan.ParseExact), [expression, Literal("c"), invariantCulture]),
            _ => Static<XmlConvert>().Invoke(nameof(XmlConvert.ToTimeSpan), expression)
        };
    }

    internal static ValueExpression SerializeEnum(ValueExpression expression, CSharpType enumType, CSharpType targetType)
    {
        if (targetType.FrameworkType == typeof(string))
        {
            if (!enumType.IsStruct)
            {
                // Fixed enums (IsStruct=false) have a ToSerialString() extension method
                return enumType.IsNullable ? expression.NullConditional().Invoke("ToSerialString") : expression.Invoke("ToSerialString");
            }
            // Extensible enums (IsStruct=true, readonly structs) use ToString()
            return enumType.IsNullable ? expression.NullConditional().InvokeToString() : expression.InvokeToString();
        }

        if (!enumType.IsStruct)
        {
            string? serialMethodName = targetType.FrameworkType switch
            {
                var t when t == typeof(float) => "ToSerialSingle",
                var t when t == typeof(double) => "ToSerialDouble",
                var t when t == typeof(decimal) => "ToSerialDecimal",
                _ => null
            };
            if (serialMethodName is not null)
            {
                return enumType.IsNullable ? expression.NullConditional().Invoke(serialMethodName) : expression.Invoke(serialMethodName);
            }
            return expression.CastTo(targetType);
        }

        return enumType.IsNullable
            ? expression.NullConditional().Invoke($"ToSerial{targetType.FrameworkType.Name}")
            : enumType.ToSerial(expression);
    }

    internal static bool IsNumericType(Type type)
    {
        return type == typeof(sbyte)
            || type == typeof(byte)
            || type == typeof(short)
            || type == typeof(ushort)
            || type == typeof(int)
            || type == typeof(uint)
            || type == typeof(long)
            || type == typeof(ulong)
            || type == typeof(float)
            || type == typeof(double)
            || type == typeof(decimal);
    }

    private static bool IsMatchConditionType(CSharpType type)
    {
        return type.Equals(typeof(MatchConditions)) || type.Equals(typeof(RequestConditions));
    }
}