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
        private const string WriteXmlThroughProxiesMethodName = "WriteXmlThroughProxies";
        private const string ToXmlOptionsMethodName = "ToXmlOptions";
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
            MethodBodyStatement writeXml = xmlSerializableVar.Invoke(IXmlSerializableWriteMethodName, [writerParam, nameHintParam]).Terminate();
            MethodProvider? writeXmlThroughProxiesMethod = null;
            var optionsParam = writeObjectValueMethod.Signature.Parameters.FirstOrDefault(p => p.Type.WithNullable(false).Equals(ModelReaderWriterOptionsType));
            if (ModelProxyHelpers.SupportsModelProxies && optionsParam is not null && writeObjectValueMethod.Signature.GenericArguments is [var tType])
            {
                // Options that can't carry model proxies keep the IXmlSerializable serialization models have always used.
                // Options the client created from its registered proxies write the model through ModelReaderWriter instead,
                // so the proxies apply to it and to the models nested in it:
                // if (options != null && options != WireOptions && options != ModelReaderWriterOptions.Json && options != ModelReaderWriterOptions.Xml && value is IPersistableModel<T> xmlModel)
                // {
                //     writer.WriteXmlThroughProxies(xmlModel, options, nameHint);
                // }
                // else
                // {
                //     xmlSerializable.Write(writer, nameHint);
                // }
                writeXmlThroughProxiesMethod = BuildWriteXmlThroughProxiesMethod(type, tType);
                var options = optionsParam.As<ModelReaderWriterOptions>();
                var valueParam = writeObjectValueMethod.Signature.Parameters[1];
                var mayCarryProxies = options.NotEqual(Null)
                    .And(options.NotEqual(ModelProxyHelpers.WireOptions))
                    .And(options.NotEqual(Static<ModelReaderWriterOptions>().Property(nameof(ModelReaderWriterOptions.Json))))
                    .And(options.NotEqual(Static<ModelReaderWriterOptions>().Property(nameof(ModelReaderWriterOptions.Xml))))
                    .And(valueParam.Is(new DeclarationExpression(new CSharpType(typeof(IPersistableModel<>), tType), "xmlModel", out var xmlModel)));
                writeXml = new IfElseStatement(
                    mayCarryProxies,
                    writerParam.Invoke(WriteXmlThroughProxiesMethodName, [xmlModel, optionsParam, nameHintParam]).Terminate(),
                    writeXml);
            }

            var caseBody = new MethodBodyStatements(
            [
                writeXml,
                Break
            ]);
            var ixmlSerializableCase = new SwitchCaseStatement(
                caseMatch,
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
                    newCases.AddRange(switchStatement.Cases);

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
                if (writeXmlThroughProxiesMethod is not null)
                {
                    type.Update(methods: [.. type.Methods, writeXmlThroughProxiesMethod]);
                }
            }
        }

        // Writes an XML model through ModelReaderWriter, so the proxies the options carry apply, and copies its XML into the
        // writer. A model that also supports JSON resolves the wire format to JSON, so it's written with the XML copy of the
        // options. Unlike the IPersistableModel fallback, the copy handles models written as an empty element.
        private static MethodProvider BuildWriteXmlThroughProxiesMethod(TypeProvider enclosingType, CSharpType tType)
        {
            var writerParameter = new ParameterProvider("writer", $"", typeof(XmlWriter));
            var modelParameter = new ParameterProvider("model", $"", new CSharpType(typeof(IPersistableModel<>), tType));
            var optionsParameter = new ParameterProvider("options", $"", ModelReaderWriterOptionsType);
            var nameHintParameter = new ParameterProvider(NameHintParameterName, $"", typeof(string));
            var signature = new MethodSignature(
                Name: WriteXmlThroughProxiesMethodName,
                Description: null,
                Modifiers: MethodSignatureModifiers.Public | MethodSignatureModifiers.Static | MethodSignatureModifiers.Extension,
                ReturnType: null,
                ReturnDescription: null,
                Parameters: [writerParameter, modelParameter, optionsParameter, nameHintParameter],
                GenericArguments: [tType]);

            var writer = writerParameter.As<XmlWriter>();
            var hasNameHint = nameHintParameter.NotEqual(Null);
            MethodBodyStatement[] body =
            [
                // ModelReaderWriterOptions xmlOptions = model.GetFormatFromOptions(options) == "X" ? options : options.ToXmlOptions();
                Declare(
                    "xmlOptions",
                    ModelReaderWriterOptionsType,
                    new TernaryConditionalExpression(
                        modelParameter.Invoke(nameof(IPersistableModel<object>.GetFormatFromOptions), optionsParameter).Equal(Literal("X")),
                        optionsParameter,
                        optionsParameter.Invoke(ToXmlOptionsMethodName)),
                    out var xmlOptions),
                Declare(
                    "data",
                    typeof(BinaryData),
                    Static(typeof(ModelReaderWriter)).Invoke(nameof(ModelReaderWriter.Write), [modelParameter, xmlOptions, ModelReaderWriterContextSnippets.Default]),
                    out var data),
                UsingDeclare("stream", typeof(Stream), data.Invoke(nameof(BinaryData.ToStream)), out var stream),
                UsingDeclare(
                    "reader",
                    typeof(XmlReader),
                    Static(typeof(XmlReader)).Invoke(nameof(XmlReader.Create), [stream, Static<ModelSerializationExtensionsDefinition>().Property(XmlReaderSettingsFieldName)]),
                    out var reader),
                reader.Invoke(nameof(XmlReader.MoveToContent)).Terminate(),
                Declare("isEmptyElement", typeof(bool), reader.Property(nameof(XmlReader.IsEmptyElement)), out var isEmptyElement),
                new IfStatement(hasNameHint)
                {
                    writer.Invoke(nameof(XmlWriter.WriteStartElement), nameHintParameter).Terminate()
                },
                writer.Invoke(nameof(XmlWriter.WriteAttributes), [reader, True]).Terminate(),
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
            ];

            return new MethodProvider(signature, body, enclosingType, XmlDocProvider.Empty);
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
            // if (options.Format == "X") { <XML content> }
            // return RequestContent.Create(this, options);
            var body = new MethodBodyStatements(
            [
                new IfStatement(optionsParameter.As<ModelReaderWriterOptions>().Property(nameof(ModelReaderWriterOptions.Format)).Equal(Literal("X")))
                {
                    writeXmlContent
                },
                .. RequestContentProvider.Create(This, optionsParameter)
            ]);

            toRequestContentMethod.Update(bodyStatements: body);
        }
    }
}