// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Azure.Generator.Providers;
using Azure.Generator.Snippets;
using Azure.Generator.Utilities;
using Microsoft.TypeSpec.Generator.ClientModel;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.ClientModel.Snippets;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;
using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Visitors
{
    /// <summary>
    /// Visitor that adds <see cref="IXmlSerializable"/> interface implementation to models that support XML serialization.
    /// </summary>
    /// <remarks>
    /// This visitor performs the following modifications:
    /// <list type="number">
    ///   <item>
    ///     <description>
    ///       For models with <see cref="InputModelTypeUsage.Xml"/> usage, adds the <see cref="IXmlSerializable"/> interface
    ///       and implements the explicit <c>void IXmlSerializable.Write(XmlWriter writer, string nameHint)</c> method.
    ///     </description>
    ///   </item>
    ///   <item>
    ///     <description>
    ///       Updates the <c>WriteObjectValue</c> extension method in <see cref="ModelSerializationExtensionsDefinition"/>
    ///       to add a case for <see cref="IXmlSerializable"/> in the switch statement.
    ///     </description>
    ///   </item>
    ///   <item>
    ///     <description>
    ///       For models that ONLY support XML serialization (not JSON), updates the implicit <c>RequestContent</c> operator
    ///       to use <see cref="XmlWriterContent"/>.
    ///     </description>
    ///   </item>
    /// </list>
    /// </remarks>
    internal class XmlSerializableVisitor : ScmLibraryVisitor
    {
        private const string IXmlSerializableWriteMethodName = nameof(IXmlSerializable.Write);
        private const string WriteMethodName = "WriteXml";
        private const string WriteObjectValueMethodName = ModelSerializationExtensionsSnippets.WriteObjectValueMethodName;
        private const string ToRequestContentMethodName = "ToRequestContent";
        private const string NameHintParameterName = "nameHint";
        private const string FromEnumerableMethodName = "FromEnumerable";
        private static readonly CSharpType IXmlSerializableType = typeof(IXmlSerializable);
        private static readonly CSharpType RequestContentType = typeof(RequestContent);
        private static readonly CSharpType ModelReaderWriterOptionsType = typeof(ModelReaderWriterOptions);
        private readonly Dictionary<TypeProvider, InputModelType> _xmlSerializationProviders = [];

        protected override ModelProvider? PreVisitModel(InputModelType model, ModelProvider? type)
        {
            if (model.Usage.HasFlag(InputModelTypeUsage.Xml) && type is not null)
            {
                foreach (var serializationProvider in type.SerializationProviders)
                {
                    _xmlSerializationProviders.TryAdd(serializationProvider, model);
                }
            }

            return type;
        }

        protected override TypeProvider? VisitType(TypeProvider type)
        {
            if (type is MrwSerializationTypeDefinition serializationProvider)
            {
                if (_xmlSerializationProviders.TryGetValue(serializationProvider, out var inputModel))
                {
                    bool supportsJson = inputModel.Usage.HasFlag(InputModelTypeUsage.Json);
                    AddIXmlSerializableImplementation(serializationProvider, supportsJson);

                    string? xmlElementName = inputModel.SerializationOptions?.Xml?.Name;
                    if (supportsJson)
                    {
                        UpdateImplicitRequestContentOperatorForJsonAndXml(serializationProvider);
                        if (xmlElementName is not null)
                        {
                            UpdateToRequestContentMethod(serializationProvider, xmlElementName);
                            UpdateToRequestContentWithOptionsMethod(serializationProvider, xmlElementName, supportsJson: true);
                        }
                    }
                    else if (xmlElementName is not null)
                    {
                        UpdateImplicitRequestContentOperatorForXmlOnly(serializationProvider, xmlElementName);
                        UpdateToRequestContentWithOptionsMethod(serializationProvider, xmlElementName, supportsJson: false);
                    }
                }
            }
            else if (type is ModelSerializationExtensionsDefinition modelSerializationExtensions)
            {
                UpdateWriteObjectValueMethod(modelSerializationExtensions);
            }
            else if (type is BinaryContentHelperDefinition)
            {
                UpdateFromEnumerableMethod(type);
            }

            return type;
        }

        private static void AddIXmlSerializableImplementation(TypeProvider serializationProvider, bool supportsJson)
        {
            var writerParameter = new ParameterProvider("writer", $"The XML writer.", typeof(XmlWriter));
            var nameHintParameter = new ParameterProvider("nameHint", $"An optional name hint.", new CSharpType(typeof(string)));

            var methodSignature = new MethodSignature(
                IXmlSerializableWriteMethodName,
                null,
                MethodSignatureModifiers.None,
                null,
                null,
                [writerParameter, nameHintParameter],
                ExplicitInterface: IXmlSerializableType);

            // A model that also supports JSON resolves the wire options to JSON, so it writes its XML with the XML options.
            ValueExpression writeOptions = supportsJson
                ? ModelReaderWriterOptionsSnippets.Xml
                : ModelSerializationExtensionsSnippets.Wire;
            var bodyExpression = This.Invoke(
                WriteMethodName,
                [writerParameter, writeOptions, nameHintParameter]);

            var ixmlSerializableWriteMethod = new MethodProvider(methodSignature, bodyExpression, serializationProvider);

            // Update the serialization provider with the new interface and method
            var updatedImplements = new List<CSharpType>(serializationProvider.Implements) { IXmlSerializableType };
            serializationProvider.Update(
                implements: updatedImplements,
                methods: [.. serializationProvider.Methods, ixmlSerializableWriteMethod]);
        }

        private static void UpdateWriteObjectValueMethod(ModelSerializationExtensionsDefinition type)
        {
            var writeObjectValueMethod = type.Methods
                .FirstOrDefault(m => m.Signature.Name == WriteObjectValueMethodName &&
                                    m.Signature.Parameters.Count >= 2 &&
                                    m.Signature.Parameters[0].Type.Equals(typeof(XmlWriter)));

            if (writeObjectValueMethod is null)
            {
                return;
            }

            var existingBody = writeObjectValueMethod.BodyStatements;
            if (existingBody is null)
            {
                return;
            }

            ParameterProvider? nameHintParam = writeObjectValueMethod.Signature.Parameters.FirstOrDefault(p => p.Name == NameHintParameterName);
            if (nameHintParam is null)
            {
                return;
            }

            var writerParam = writeObjectValueMethod.Signature.Parameters[0];
            var caseMatch = new DeclarationExpression(IXmlSerializableType, "xmlSerializable", out var xmlSerializableVar);
            var caseBody = new MethodBodyStatements(
            [
                xmlSerializableVar.Invoke(IXmlSerializableWriteMethodName, [writerParam, nameHintParam]).Terminate(),
                Break
            ]);
            var optionsParam = writeObjectValueMethod.Signature.Parameters.FirstOrDefault(p => p.Type.WithNullable(false).Equals(ModelReaderWriterOptionsType));
            bool writesThroughProxies = AzureClientGenerator.Instance.TypeFactory.ClientPipelineApi.ClientPipelineOptionsSupportsModelProxies && optionsParam is not null;
            ValueExpression ixmlSerializableMatch = caseMatch;
            if (writesThroughProxies)
            {
                ixmlSerializableMatch = new SwitchCaseWhenExpression(caseMatch, Not(optionsParam!.As<ModelReaderWriterOptions>().ShouldWriteThroughProxy()));
            }
            var ixmlSerializableCase = new SwitchCaseStatement(
                ixmlSerializableMatch,
                caseBody);

            // Callers can omit the options; like ShouldReadThroughProxy, ShouldWriteThroughProxy takes the options to use:
            // options ??= ModelSerializationExtensions.WireOptions;
            List<MethodBodyStatement> newBodyStatements = writesThroughProxies
                ? [optionsParam!.Assign(ModelSerializationExtensionsSnippets.Wire, nullCoalesce: true).Terminate()]
                : [];
            bool caseAdded = false;

            // Handle different body statement structures
            IEnumerable<MethodBodyStatement> statements = existingBody switch
            {
                MethodBodyStatements methodBodyStatements => methodBodyStatements.Statements,
                _ => [existingBody]
            };

            foreach (var statement in statements)
            {
                if (statement is SwitchStatement switchStatement && !caseAdded)
                {
                    var newCases = new List<SwitchCaseStatement> { ixmlSerializableCase };
                    newCases.AddRange(writesThroughProxies
                        ? switchStatement.Cases.Select(c => UpdatePersistableModelCase(c, writerParam, optionsParam!, nameHintParam))
                        : switchStatement.Cases);

                    var newSwitchStatement = new SwitchStatement(switchStatement.MatchExpression, [.. newCases]);
                    newBodyStatements.Add(newSwitchStatement);
                    caseAdded = true;
                }
                else
                {
                    newBodyStatements.Add(statement);
                }
            }

            if (caseAdded)
            {
                writeObjectValueMethod.Update(bodyStatements: newBodyStatements);
                if (writesThroughProxies)
                {
                    AddShouldWriteThroughProxyMethod(type);
                }
            }
        }

        // Like ShouldReadThroughProxy, tells whether options may carry model proxies. System.ClientModel doesn't expose whether
        // options have proxies. Proxies can't be added to the shared Json and Xml options, and clients only use WireOptions when
        // no proxies were added, so writes with those options keep the IXmlSerializable serialization. Unlike reads, writes
        // don't need the context to build the model, since ModelReaderWriter writes the instance:
        // public static bool ShouldWriteThroughProxy(this ModelReaderWriterOptions options)
        // {
        //     return options != WireOptions && options != ModelReaderWriterOptions.Json && options != ModelReaderWriterOptions.Xml;
        // }
        private static void AddShouldWriteThroughProxyMethod(ModelSerializationExtensionsDefinition type)
        {
            var optionsParameter = new ParameterProvider("options", $"", ModelReaderWriterOptionsType);
            var signature = new MethodSignature(
                ModelSerializationExtensionsSnippets.ShouldWriteThroughProxyMethodName,
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static | MethodSignatureModifiers.Extension,
                typeof(bool),
                null,
                [optionsParameter]);
            var options = optionsParameter.As<ModelReaderWriterOptions>();
            var mayHaveProxies = options.NotEqual(ModelSerializationExtensionsSnippets.Wire)
                .And(options.NotEqual(ModelReaderWriterOptionsSnippets.Json))
                .And(options.NotEqual(ModelReaderWriterOptionsSnippets.Xml));
            var shouldWriteThroughProxy = new MethodProvider(signature, Return(mayHaveProxies), type, XmlDocProvider.Empty);

            // Place it next to ShouldReadThroughProxy.
            var methods = new List<MethodProvider>(type.Methods.Count + 1);
            bool added = false;
            foreach (var method in type.Methods)
            {
                if (method.Signature.Name == ModelSerializationExtensionsSnippets.ShouldWriteThroughProxyMethodName)
                {
                    return;
                }

                methods.Add(method);
                if (!added && method.Signature.Name == ModelSerializationExtensionsSnippets.ShouldReadThroughProxyMethodName)
                {
                    methods.Add(shouldWriteThroughProxy);
                    added = true;
                }
            }
            if (!added)
            {
                methods.Add(shouldWriteThroughProxy);
            }
            type.Update(methods: methods);
        }

        // Rewrites the body of `case IPersistableModel<T> persistableModel:`, which writes a model through ModelReaderWriter and
        // copies its XML into the writer, so that models written with options that carry proxies serialize correctly:
        // - A model that writes XML with the options uses them as they are, so proxies registered on options a caller created
        //   apply. A model that also supports JSON resolves the wire format to JSON, so it uses the options' XML copy instead.
        // - A model written as an empty element, such as <Model id="1" />, is copied without reading past the end of its XML.
        // - A model written with a name hint keeps the prefix and namespace of its root element.
        // - The root's namespace declarations are copied unless the writer already declares them or they only declare the
        //   root's own namespace, so namespaces used only in attribute values, such as xsi:type="t:Type", keep their meaning.
        // Other cases are returned unchanged.
        private static SwitchCaseStatement UpdatePersistableModelCase(
            SwitchCaseStatement switchCase,
            ParameterProvider writerParam,
            ParameterProvider optionsParam,
            ParameterProvider nameHintParam)
        {
            if (switchCase.Matches is not [DeclarationExpression { Variable: { } persistableModel }] ||
                !persistableModel.Type.IsGenericType ||
                !persistableModel.Type.GetGenericTypeDefinition().Equals(typeof(IPersistableModel<>)))
            {
                return switchCase;
            }

            var writer = writerParam.As<XmlWriter>();
            var options = optionsParam.As<ModelReaderWriterOptions>();
            var hasNameHint = nameHintParam.NotEqual(Null);
            // BinaryData data = ModelReaderWriter.Write(persistableModel, persistableModel.GetFormatFromOptions(options) == "X" ? options : options.ToXmlOptions(), Context.Default);
            var xmlOptions = new TernaryConditionalExpression(
                persistableModel.GetFormatFromOptions(options).Equal(Literal("X")),
                options,
                options.ToXmlOptions());
            var dataDeclaration = Declare("data", ModelReaderWriterSnippets.Write(persistableModel, xmlOptions), out var data);

            var streamScope = new UsingScopeStatement(typeof(Stream), "stream", data.ToStream(), out var stream);
            var readerScope = new UsingScopeStatement(
                typeof(XmlReader),
                "reader",
                XmlReaderSnippets.Create(stream, ModelSerializationExtensionsSnippets.XmlReaderSettings),
                out var readerVariable);
            var reader = readerVariable.As<XmlReader>();
            readerScope.AddRange(
            [
                reader.MoveToContent(),
                Declare("isEmptyElement", reader.IsEmptyElement(), out var isEmptyElement),
                Declare("rootPrefix", reader.Prefix(), out var rootPrefix),
                Declare("rootNamespace", reader.NamespaceURI(), out var rootNamespace),
                new IfStatement(hasNameHint)
                {
                    writer.WriteStartElement(rootPrefix, nameHintParam, rootNamespace)
                },
                new WhileStatement(reader.MoveToNextAttribute())
                {
                    new IfStatement(reader.NamespaceURI().Equal(XNamespaceSnippets.Xmlns.NamespaceName()))
                    {
                        // string prefix = reader.Prefix == "xmlns" ? reader.LocalName : string.Empty;
                        Declare(
                            "prefix",
                            new TernaryConditionalExpression(
                                reader.Prefix().Equal(Literal("xmlns")),
                                reader.LocalName(),
                                Static<string>().Property(nameof(string.Empty))).As<string>(),
                            out var prefix),
                        new IfStatement(prefix.Equal(rootPrefix).And(reader.Value().Equal(rootNamespace))
                            .Or(writer.LookupPrefix(reader.Value()).Equal(prefix)))
                        {
                            Continue
                        }
                    },
                    writer.WriteAttributeString(reader.Prefix(), reader.LocalName(), reader.NamespaceURI(), reader.Value())
                },
                reader.MoveToElement(),
                new IfStatement(Not(isEmptyElement))
                {
                    reader.ReadStartElement(),
                    new WhileStatement(reader.NodeType().NotEqual(FrameworkEnumValue(XmlNodeType.EndElement)))
                    {
                        writer.WriteNode(reader, True)
                    }
                },
                new IfStatement(hasNameHint)
                {
                    writer.WriteEndElement()
                }
            ]);
            streamScope.Add(readerScope);

            return new SwitchCaseStatement(
                switchCase.Matches,
                new MethodBodyStatements([dataDeclaration, streamScope, Return()]));
        }

        private static void UpdateFromEnumerableMethod(TypeProvider type)
        {
            // When the client options carry model proxies, the method also takes an optional ModelReaderWriterOptions
            // parameter that clients pass their options through.
            MethodProvider? fromEnumerableMethod = null;
            ParameterProvider? enumerableParameter = null, rootNameHintParameter = null, childNameHintParameter = null, optionsParameter = null;
            foreach (var method in type.Methods)
            {
                if (method.Signature.Name != FromEnumerableMethodName || method.Signature.GenericArguments?.Count != 1)
                {
                    continue;
                }

                enumerableParameter = rootNameHintParameter = childNameHintParameter = optionsParameter = null;
                foreach (var parameter in method.Signature.Parameters)
                {
                    switch (parameter.Name)
                    {
                        case "enumerable":
                            enumerableParameter = parameter;
                            break;
                        case "rootNameHint":
                            rootNameHintParameter = parameter;
                            break;
                        case "childNameHint":
                            childNameHintParameter = parameter;
                            break;
                        default:
                            if (parameter.Type.WithNullable(false).Equals(ModelReaderWriterOptionsType))
                            {
                                optionsParameter = parameter;
                            }
                            break;
                    }
                }

                if (enumerableParameter != null && rootNameHintParameter != null && childNameHintParameter != null)
                {
                    fromEnumerableMethod = method;
                    break;
                }
            }

            if (fromEnumerableMethod is null)
            {
                return;
            }

            ValueExpression writeOptions = optionsParameter != null ? optionsParameter : ModelSerializationExtensionsSnippets.Wire;

            var body = new MethodBodyStatements(
            [
                // options ??= ModelSerializationExtensions.WireOptions;
                optionsParameter != null
                    ? optionsParameter.Assign(ModelSerializationExtensionsSnippets.Wire, nullCoalesce: true).Terminate()
                    : MethodBodyStatement.Empty,
                Declare("content", typeof(XmlWriterContent), New.Instance(typeof(XmlWriterContent)), out var content),
                content.As<XmlWriterContent>().XmlWriter().WriteStartElement(rootNameHintParameter!),
                new ForEachStatement("item", enumerableParameter!.As(enumerableParameter!.Type), out var itemVariable)
                {
                    content.As<XmlWriterContent>().XmlWriter().WriteObjectValue(itemVariable, writeOptions, childNameHintParameter!)
                },
                content.As<XmlWriterContent>().XmlWriter().WriteEndElement(),
                Return(content)
            ]);

            fromEnumerableMethod.Update(bodyStatements: body);
        }

        private static void UpdateImplicitRequestContentOperatorForXmlOnly(TypeProvider serializationProvider, string xmlElementName)
        {
            var implicitOperator = serializationProvider.Methods
                .FirstOrDefault(m => m.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Implicit) &&
                                    m.Signature.ReturnType?.Equals(RequestContentType) == true &&
                                    m.Signature.Parameters.Count == 1);

            if (implicitOperator is null)
            {
                return;
            }

            var modelParameter = implicitOperator.Signature.Parameters[0];

            // Build new method body:
            // if (model == null) { return null; }
            // var content = new XmlWriterContent();
            // content.XmlWriter.WriteObjectValue(model, ModelSerializationExtensions.WireOptions, "XmlElementName");
            // return content;
            var newBody = new MethodBodyStatements(
            [
                new IfStatement(modelParameter.Equal(Null))
                {
                    Return(Null)
                },
                .. RequestContentProvider.CreateXml(modelParameter, Static<ModelSerializationExtensionsDefinition>().Property("WireOptions"), xmlElementName)
            ]);

            implicitOperator.Update(bodyStatements: newBody);
        }

        private static void UpdateImplicitRequestContentOperatorForJsonAndXml(TypeProvider serializationProvider)
        {
            // Find the implicit operator RequestContent method
            var implicitOperator = serializationProvider.Methods
                .FirstOrDefault(m => m.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Implicit) &&
                                    m.Signature.ReturnType?.Equals(RequestContentType) == true &&
                                    m.Signature.Parameters.Count == 1);

            if (implicitOperator is null)
            {
                return;
            }

            var modelParameter = implicitOperator.Signature.Parameters[0];
            var modelSerializationExtensions = Static<ModelSerializationExtensionsDefinition>();

            var newBody = new MethodBodyStatements(
            [
                new IfStatement(modelParameter.Equal(Null))
                {
                    Return(Null)
                },
                Return(Static(RequestContentType).Invoke(nameof(RequestContent.Create), [modelParameter, modelSerializationExtensions.Property("WireOptions")]))
            ]);

            implicitOperator.Update(bodyStatements: newBody);
        }

        private static void UpdateToRequestContentMethod(TypeProvider serializationProvider, string xmlElementName)
        {
            // Find the ToRequestContent(string format) method
            var toRequestContentMethod = serializationProvider.Methods
                .FirstOrDefault(m => m.Signature.Name == ToRequestContentMethodName &&
                                    m.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Internal) &&
                                    m.Signature.ReturnType?.Equals(RequestContentType) == true &&
                                    m.Signature.Parameters.Count == 1 &&
                                    m.Signature.Parameters[0].Type.Equals(typeof(string)));

            if (toRequestContentMethod is null)
            {
                return;
            }

            var formatParameter = toRequestContentMethod.Signature.Parameters[0];
            var newBody = new MethodBodyStatements(
            [
                Declare("options", ModelReaderWriterOptionsType, New.Instance(ModelReaderWriterOptionsType, formatParameter), out var optionsVar),
                new SwitchStatement(formatParameter,
                [
                    // case "X":
                    new SwitchCaseStatement(Literal("X"), new MethodBodyStatements(RequestContentProvider.CreateXml(This, optionsVar, xmlElementName))),
                    // case "J":
                    new SwitchCaseStatement(Literal("J"), new MethodBodyStatements(RequestContentProvider.Create(This, optionsVar))),
                    // default:
                    SwitchCaseStatement.Default(new MethodBodyStatements(
                    [
                        Return(Static(RequestContentType).Invoke(nameof(RequestContent.Create), [This, optionsVar]))
                    ]))
                ])
            ]);

            toRequestContentMethod.Update(bodyStatements: newBody);
        }

        // When the client options carry model proxies, clients pass their options to ToRequestContent(ModelReaderWriterOptions),
        // which the base generator writes through ModelReaderWriter. XML bodies keep the XmlWriterContent serialization Azure
        // clients have always sent; WriteObjectValue applies the proxies only when the client options carry them.
        private static void UpdateToRequestContentWithOptionsMethod(TypeProvider serializationProvider, string xmlElementName, bool supportsJson)
        {
            var toRequestContentMethod = serializationProvider.Methods
                .FirstOrDefault(m => m.Signature.Name == ToRequestContentMethodName &&
                                    m.Signature.ReturnType?.Equals(RequestContentType) == true &&
                                    m.Signature.Parameters.Count == 1 &&
                                    m.Signature.Parameters[0].Type.Equals(ModelReaderWriterOptionsType));

            if (toRequestContentMethod is null)
            {
                return;
            }

            // XmlWriterContent content = new XmlWriterContent();
            // content.XmlWriter.WriteObjectValue(this, options, "XmlElementName");
            // return content;
            var optionsParameter = toRequestContentMethod.Signature.Parameters[0];
            var writeXmlContent = RequestContentProvider.CreateXml(This, optionsParameter, xmlElementName);
            if (!supportsJson)
            {
                toRequestContentMethod.Update(bodyStatements: new MethodBodyStatements(writeXmlContent));
                return;
            }

            // Clients pass the XML options for XML bodies of a model that also supports JSON:
            // switch (options.Format)
            // {
            //     case "X": <XML content>
            //     case "J": return RequestContent.Create(this, options);
            //     default: return RequestContent.Create(this, options);
            // }
            var body = new MethodBodyStatements(
            [
                new SwitchStatement(optionsParameter.As<ModelReaderWriterOptions>().Format(),
                [
                    new SwitchCaseStatement(Literal("X"), new MethodBodyStatements(writeXmlContent)),
                    new SwitchCaseStatement(Literal("J"), new MethodBodyStatements(RequestContentProvider.Create(This, optionsParameter))),
                    SwitchCaseStatement.Default(new MethodBodyStatements(RequestContentProvider.Create(This, optionsParameter)))
                ])
            ]);

            toRequestContentMethod.Update(bodyStatements: body);
        }
    }
}