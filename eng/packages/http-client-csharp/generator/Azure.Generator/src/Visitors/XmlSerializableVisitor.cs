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
        private const string WriteObjectValueMethodName = "WriteObjectValue";
        private const string ToRequestContentMethodName = "ToRequestContent";
        private const string NameHintParameterName = "nameHint";
        private const string FromEnumerableMethodName = "FromEnumerable";
        private const string ToXmlOptionsMethodName = "ToXmlOptions";
        private const string ShouldReadThroughProxyMethodName = "ShouldReadThroughProxy";
        private const string ShouldWriteThroughProxyMethodName = "ShouldWriteThroughProxy";
        private const string XmlnsNamespaceUri = "http://www.w3.org/2000/xmlns/";
        private const string XmlReaderSettingsFieldName = "XmlReaderSettings";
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
                ? Static<ModelReaderWriterOptions>().Property(nameof(ModelReaderWriterOptions.Xml))
                : Static<ModelSerializationExtensionsDefinition>().Property("WireOptions");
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
            bool writesThroughProxies = ModelProxyHelpers.SupportsModelProxies && optionsParam is not null;
            ValueExpression ixmlSerializableMatch = caseMatch;
            if (writesThroughProxies)
            {
                // Options that can't carry model proxies keep the IXmlSerializable serialization models have always used.
                // Options the client created from its registered proxies fall through to the IPersistableModel case, which writes
                // the model through ModelReaderWriter so the proxies apply to it and to the models nested in it:
                // case IXmlSerializable xmlSerializable when !options.ShouldWriteThroughProxy():
                ixmlSerializableMatch = new SwitchCaseWhenExpression(caseMatch, Not(optionsParam!.Invoke(ShouldWriteThroughProxyMethodName).As<bool>()));
            }
            var ixmlSerializableCase = new SwitchCaseStatement(
                ixmlSerializableMatch,
                caseBody);

            List<MethodBodyStatement> newBodyStatements = [];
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
        // no proxies were added, so writes with those options, or with no options, keep the IXmlSerializable serialization:
        // public static bool ShouldWriteThroughProxy(this ModelReaderWriterOptions options)
        // {
        //     return options != null && options != WireOptions && options != ModelReaderWriterOptions.Json && options != ModelReaderWriterOptions.Xml;
        // }
        private static void AddShouldWriteThroughProxyMethod(ModelSerializationExtensionsDefinition type)
        {
            if (type.Methods.Any(m => m.Signature.Name == ShouldWriteThroughProxyMethodName))
            {
                return;
            }

            var optionsParameter = new ParameterProvider("options", $"", ModelReaderWriterOptionsType);
            var signature = new MethodSignature(
                ShouldWriteThroughProxyMethodName,
                null,
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Static | MethodSignatureModifiers.Extension,
                typeof(bool),
                null,
                [optionsParameter]);
            var options = optionsParameter.As<ModelReaderWriterOptions>();
            var mayHaveProxies = options.NotEqual(Null)
                .And(options.NotEqual(ModelProxyHelpers.WireOptions))
                .And(options.NotEqual(Static<ModelReaderWriterOptions>().Property(nameof(ModelReaderWriterOptions.Json))))
                .And(options.NotEqual(Static<ModelReaderWriterOptions>().Property(nameof(ModelReaderWriterOptions.Xml))));
            var method = new MethodProvider(signature, Return(mayHaveProxies), type, XmlDocProvider.Empty);

            // Place it next to ShouldReadThroughProxy.
            var methods = type.Methods.ToList();
            var shouldReadThroughProxyIndex = methods.FindIndex(m => m.Signature.Name == ShouldReadThroughProxyMethodName);
            methods.Insert(shouldReadThroughProxyIndex >= 0 ? shouldReadThroughProxyIndex + 1 : methods.Count, method);
            type.Update(methods: methods);
        }

        // Rewrites the body of `case IPersistableModel<T> persistableModel:`, which writes a model through ModelReaderWriter and
        // copies its XML into the writer, so that models written with options that carry proxies serialize correctly:
        // - The model is written with the XML copy of the options, which keeps the proxies; a model that also supports JSON
        //   would otherwise resolve the wire format to JSON.
        // - A model written as an empty element, such as <Model id="1" />, is copied without reading past the end of its XML.
        // - A model written with a name hint keeps the prefix and namespace of its root element.
        // - A model written without a name hint doesn't add its root's namespace declarations to the element it's written into.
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
            var hasNameHint = nameHintParam.NotEqual(Null);
            // BinaryData data = ModelReaderWriter.Write(persistableModel, (options ?? WireOptions).ToXmlOptions(), Context.Default);
            var dataDeclaration = Declare(
                "data",
                typeof(BinaryData),
                Static(typeof(ModelReaderWriter)).Invoke(
                    nameof(ModelReaderWriter.Write),
                    [
                        persistableModel,
                        optionsParam.NullCoalesce(ModelProxyHelpers.WireOptions).Invoke(ToXmlOptionsMethodName),
                        ModelReaderWriterContextSnippets.Default
                    ]),
                out var data);

            var streamScope = new UsingScopeStatement(typeof(Stream), "stream", data.Invoke(nameof(BinaryData.ToStream)), out var stream);
            var readerScope = new UsingScopeStatement(
                typeof(XmlReader),
                "reader",
                Static(typeof(XmlReader)).Invoke(nameof(XmlReader.Create), [stream, Static<ModelSerializationExtensionsDefinition>().Property(XmlReaderSettingsFieldName)]),
                out var reader);
            readerScope.AddRange(
            [
                reader.Invoke(nameof(XmlReader.MoveToContent)).Terminate(),
                Declare("isEmptyElement", typeof(bool), reader.Property(nameof(XmlReader.IsEmptyElement)), out var isEmptyElement),
                new IfStatement(hasNameHint)
                {
                    writer.Invoke(nameof(XmlWriter.WriteStartElement), [reader.Property(nameof(XmlReader.Prefix)), nameHintParam, reader.Property(nameof(XmlReader.NamespaceURI))]).Terminate()
                },
                // Copy the root's attributes but not its namespace declarations, which belong to the root element; like the
                // IXmlSerializable serialization, the writer declares the namespaces the copied XML uses where it needs them.
                new WhileStatement(reader.Invoke(nameof(XmlReader.MoveToNextAttribute)))
                {
                    new IfStatement(reader.Property(nameof(XmlReader.NamespaceURI)).NotEqual(Literal(XmlnsNamespaceUri)))
                    {
                        writer.Invoke(
                            nameof(XmlWriter.WriteAttributeString),
                            [
                                reader.Property(nameof(XmlReader.Prefix)),
                                reader.Property(nameof(XmlReader.LocalName)),
                                reader.Property(nameof(XmlReader.NamespaceURI)),
                                reader.Property(nameof(XmlReader.Value))
                            ]).Terminate()
                    }
                },
                reader.Invoke(nameof(XmlReader.MoveToElement)).Terminate(),
                new IfStatement(Not(isEmptyElement.As<bool>()))
                {
                    reader.Invoke(nameof(XmlReader.ReadStartElement)).Terminate(),
                    new WhileStatement(reader.Property(nameof(XmlReader.NodeType)).NotEqual(FrameworkEnumValue(XmlNodeType.EndElement)))
                    {
                        writer.Invoke(nameof(XmlWriter.WriteNode), [reader, True]).Terminate()
                    }
                },
                new IfStatement(hasNameHint)
                {
                    writer.Invoke(nameof(XmlWriter.WriteEndElement)).Terminate()
                }
            ]);
            streamScope.Add(readerScope);

            return new SwitchCaseStatement(
                switchCase.Matches,
                new MethodBodyStatements([dataDeclaration, streamScope, Return()]));
        }

        private static void UpdateFromEnumerableMethod(TypeProvider type)
        {
            // When the client options carry model proxies, the method takes a trailing optional
            // ModelReaderWriterOptions parameter that clients pass their options through.
            var fromEnumerableMethod = type.Methods
                .FirstOrDefault(m => m.Signature.Name == FromEnumerableMethodName &&
                                    m.Signature.GenericArguments?.Count == 1 &&
                                    m.Signature.Parameters.Count is 3 or 4 &&
                                    m.Signature.Parameters[0].Name == "enumerable" &&
                                    m.Signature.Parameters[1].Name == "rootNameHint" &&
                                    m.Signature.Parameters[2].Name == "childNameHint" &&
                                    (m.Signature.Parameters.Count == 3 || m.Signature.Parameters[3].Type.WithNullable(false).Equals(ModelReaderWriterOptionsType)));

            if (fromEnumerableMethod is null)
            {
                return;
            }

            var enumerableParameter = fromEnumerableMethod.Signature.Parameters[0];
            var rootNameHintParameter = fromEnumerableMethod.Signature.Parameters[1];
            var childNameHintParameter = fromEnumerableMethod.Signature.Parameters[2];
            var optionsParameter = fromEnumerableMethod.Signature.Parameters.Count == 4
                ? fromEnumerableMethod.Signature.Parameters[3]
                : null;
            ValueExpression writeOptions = optionsParameter != null ? optionsParameter : ModelProxyHelpers.WireOptions;

            var body = new MethodBodyStatements(
            [
                // options ??= ModelSerializationExtensions.WireOptions;
                optionsParameter != null
                    ? optionsParameter.Assign(ModelProxyHelpers.WireOptions, nullCoalesce: true).Terminate()
                    : MethodBodyStatement.Empty,
                Declare("content", typeof(XmlWriterContent), New.Instance(typeof(XmlWriterContent)), out var content),
                content.As<XmlWriterContent>().XmlWriter().Invoke(nameof(XmlWriter.WriteStartElement), [rootNameHintParameter]).Terminate(),
                new ForEachStatement("item", enumerableParameter.As(enumerableParameter.Type), out var itemVariable)
                {
                    content.As<XmlWriterContent>().XmlWriter().Invoke(WriteObjectValueMethodName, [itemVariable, writeOptions, childNameHintParameter]).Terminate()
                },
                content.As<XmlWriterContent>().XmlWriter().Invoke(nameof(XmlWriter.WriteEndElement), []).Terminate(),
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
                new SwitchStatement(optionsParameter.As<ModelReaderWriterOptions>().Property(nameof(ModelReaderWriterOptions.Format)),
                [
                    new SwitchCaseStatement(Literal("X"), new MethodBodyStatements(writeXmlContent)),
                    new SwitchCaseStatement(Literal("J"), new MethodBodyStatements(RequestContentProvider.Create(This, optionsParameter))),
                    SwitchCaseStatement.Default(new MethodBodyStatements(
                    [
                        Return(Static(RequestContentType).Invoke(nameof(RequestContent.Create), [This, optionsParameter]))
                    ]))
                ])
            ]);

            toRequestContentMethod.Update(bodyStatements: body);
        }
    }
}