// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Generator.Snippets;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Input.Extensions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Providers
{
    /// <summary>
    /// Builds the internal <see cref="Operation"/> or <see cref="Operation{T}"/> subclass that a protocol method returns when its
    /// long-running operation selects an operation ID with <c>@lroOperationId</c>. The generated type is nested in the client,
    /// in its <c>&lt;ClientName&gt;.Operations.cs</c> file, delegates to the wrapped protocol operation and overrides
    /// <see cref="Operation.Id"/> to read the selected status-monitor property or polling URI path parameter, so generated
    /// method signatures are unchanged.
    /// </summary>
    public class LroOperationProvider : TypeProvider
    {
        private readonly InputLongRunningServiceMethod _method;
        private readonly ClientProvider _client;
        private readonly FieldProvider _operation;
        private readonly FieldProvider _getResponse;

        /// <summary>
        /// Initializes a new instance of the <see cref="LroOperationProvider"/> class.
        /// </summary>
        /// <param name="method">The long-running service method that selects an operation ID.</param>
        /// <param name="client">The client that contains the method's protocol methods.</param>
        public LroOperationProvider(InputLongRunningServiceMethod method, ClientProvider client)
        {
            _method = method;
            _client = client;
            ResultType = method.Response.Type is null ? null : new CSharpType(typeof(BinaryData));
            _operation = new FieldProvider(FieldModifiers.Private | FieldModifiers.ReadOnly,
                ResultType is null ? typeof(Operation) : new CSharpType(typeof(Operation<>), ResultType),
                "_operation", this);
            _getResponse = new FieldProvider(FieldModifiers.Private | FieldModifiers.ReadOnly,
                typeof(Func<Response>), "_getStatusMonitorResponse", this);
        }

        internal CSharpType? ResultType { get; }

        /// <summary>
        /// Uses <c>{Method}Operation</c>, nested in the client like its paging helpers. A name already used by a member of the
        /// client, or by a namespace type that the nested type would hide inside the client, gets a numeric suffix. Suffixes are
        /// allocated in input method order.
        /// </summary>
        protected override string BuildName()
        {
            var input = AzureClientGenerator.Instance.InputLibrary.InputNamespace;
            var inputClient = FindInputClient(input.Clients, _method);
            var methods = inputClient?.Methods.Where(HasOperationId).ToList() ?? [];
            if (!methods.Contains(_method))
            {
                methods.Add(_method);
            }

            var name = GetName(_method);
            var reservedNames = GetReservedNames(input, inputClient);
            var candidate = name;
            var suffix = 2;
            foreach (var method in methods)
            {
                if (GetName(method) != name)
                {
                    continue;
                }
                while (!reservedNames.Add(candidate) || IsCustomizationType(candidate))
                {
                    candidate = $"{name}{suffix++}";
                }
                if (method == _method)
                {
                    return candidate;
                }
            }
            return name;
        }

        private static string GetName(InputServiceMethod method) => $"{method.Name.ToIdentifierName()}Operation";

        private static bool HasOperationId(InputServiceMethod method)
            => method is InputLongRunningServiceMethod lro && lro.LongRunningServiceMetadata.OperationIds.Count > 0;

        private HashSet<string> GetReservedNames(InputNamespace input, InputClient? inputClient)
        {
            var reservedNames = new HashSet<string>(StringComparer.Ordinal) { _client.Name };
            // Reading _client.Methods here would build the protocol methods, which create this type.
            foreach (var method in inputClient?.Methods ?? [])
            {
                var methodName = method.Name.ToIdentifierName();
                reservedNames.Add(methodName);
                reservedNames.Add($"{methodName}Async");
            }
            reservedNames.UnionWith(_client.Fields.Select(f => f.Name));
            reservedNames.UnionWith(_client.Properties.Select(p => p.Name));
            if (_client.CustomCodeView is { } customCodeView)
            {
                var customType = AzureClientGenerator.Instance.SourceInputModel.Customization?
                    .GetTypeByMetadataName(customCodeView.Type.FullyQualifiedName.TrimStart('.'));
                reservedNames.UnionWith(customType?.GetMembers().Select(m => m.Name) ?? []);
            }
            // Inside the client, including its handwritten code, a nested type hides a namespace type with the same simple name.
            reservedNames.UnionWith(input.Models.Select(m => m.Name.ToIdentifierName()));
            reservedNames.UnionWith(input.Enums.Select(e => e.Name.ToIdentifierName()));
            AddClientNames(input.Clients, reservedNames);
            return reservedNames;
        }

        private bool IsCustomizationType(string name)
            => AzureClientGenerator.Instance.SourceInputModel.FindForTypeInCurrentCompilation(_client.Type.Namespace, name) is not null;

        private static void AddClientNames(IReadOnlyList<InputClient> clients, HashSet<string> names)
        {
            foreach (var client in clients)
            {
                names.Add(client.Name.ToIdentifierName());
                AddClientNames(client.Children, names);
            }
        }

        private static InputClient? FindInputClient(IReadOnlyList<InputClient> clients, InputServiceMethod method)
        {
            foreach (var client in clients)
            {
                if (client.Methods.Contains(method))
                {
                    return client;
                }
                if (FindInputClient(client.Children, method) is { } child)
                {
                    return child;
                }
            }
            return null;
        }

        /// <inheritdoc/>
        protected override TypeProvider BuildDeclaringTypeProvider() => _client;

        /// <inheritdoc/>
        /// <remarks>Like the client's paging helpers, an operation type that nothing references is removed.</remarks>
        protected override bool IsRootedByDeclaringType => false;

        /// <inheritdoc/>
        protected override string BuildNamespace() => _client.Type.Namespace;

        /// <inheritdoc/>
        protected override string BuildRelativeFilePath() => Path.Combine("src", "Generated", $"{_client.Name}.Operations.cs");

        /// <inheritdoc/>
        protected override FormattableString BuildDescription() => $"Tracks the long-running {_method.Name} operation and exposes its selected operation ID.";

        /// <inheritdoc/>
        protected override TypeSignatureModifiers BuildDeclarationModifiers() => TypeSignatureModifiers.Internal | TypeSignatureModifiers.Partial;

        /// <inheritdoc/>
        protected override CSharpType BuildBaseType() => _operation.Type;

        /// <inheritdoc/>
        protected override FieldProvider[] BuildFields() => [_operation, _getResponse];

        /// <inheritdoc/>
        protected override ConstructorProvider[] BuildConstructors()
        {
            var operation = new ParameterProvider("operation", $"The underlying operation.", _operation.Type);
            var getResponse = new ParameterProvider("getStatusMonitorResponse", $"Gets the latest status-monitor response.", typeof(Func<Response>));
            return
            [
                new ConstructorProvider(new ConstructorSignature(Type, null, MethodSignatureModifiers.Internal, [operation, getResponse]),
                new MethodBodyStatement[]
                {
                    _operation.Assign(operation).Terminate(),
                    _getResponse.Assign(getResponse).Terminate()
                }, this)
            ];
        }

        /// <inheritdoc/>
        protected override PropertyProvider[] BuildProperties()
        {
            var modifiers = MethodSignatureModifiers.Public | MethodSignatureModifiers.Override;
            var hasCompleted = new PropertyProvider(null, modifiers, typeof(bool), nameof(Operation.HasCompleted),
                new ExpressionPropertyBody(_operation.Property(nameof(Operation.HasCompleted))), this);
            var id = new PropertyProvider($"Gets the selected server-issued operation identifier, or NOT_SET until available.",
                modifiers, typeof(string), nameof(Operation.Id), new ExpressionPropertyBody(BuildId()), this);
            if (ResultType is null)
            {
                return [hasCompleted, id];
            }
            return
            [
                hasCompleted,
                id,
                new PropertyProvider(null, modifiers, ResultType, nameof(Operation<BinaryData>.Value),
                    new ExpressionPropertyBody(_operation.Property(nameof(Operation<BinaryData>.Value))), this),
                new PropertyProvider(null, modifiers, typeof(bool), nameof(Operation<BinaryData>.HasValue),
                    new ExpressionPropertyBody(_operation.Property(nameof(Operation<BinaryData>.HasValue))), this)
            ];
        }

        private ValueExpression BuildId()
        {
            var operationIds = _method.LongRunningServiceMetadata.OperationIds;
            var property = operationIds.OfType<InputLroOperationIdPropertyMetadata>().SingleOrDefault();
            var path = operationIds.OfType<InputLroOperationIdPathMetadata>().SingleOrDefault();

            ValueExpression propertySegments = property is null
                ? Null
                : New.Array(typeof(string), [.. property.PropertySegments.Select(p => Literal(p.SerializationOptions?.Json?.Name ?? p.SerializedName))]);
            ValueExpression pollingLinkHeader = Null;
            ValueExpression pollingRoute = Null;
            ValueExpression pathParameter = Null;
            if (path is not null && TryGetPollingUriSelection(path, out var header, out var route))
            {
                pollingLinkHeader = Literal(header);
                pollingRoute = Literal(route);
                pathParameter = Literal(path.PathParameter.SerializedName);
            }
            return ProtocolOperationHelpersSnippets.GetOperationId(
                _operation, _getResponse.AsValueExpression.Invoke("Invoke"), propertySegments, pollingLinkHeader, pollingRoute, pathParameter);
        }

        /// <summary>
        /// Gets the polling link header and route from which the selected path parameter is read, or reports why it cannot be read
        /// from the URI the generated operation polls.
        /// </summary>
        private bool TryGetPollingUriSelection(InputLroOperationIdPathMetadata path, [NotNullWhen(true)] out string? pollingLinkHeader, [NotNullWhen(true)] out string? pollingRoute)
        {
            pollingRoute = null;
            if (!TryGetPollingLinkHeader(path.Source, out pollingLinkHeader))
            {
                ReportUnsupportedPathSelection("unsupported-lro-operation-id-source",
                    $"The polling link of operation '{_method.Name}' comes from '{path.Source.Location}' '{path.Source.Property.SerializedName}', which the generated operation does not poll.");
                return false;
            }
            pollingRoute = GetPollingRoute(path);
            if (pollingRoute is null)
            {
                ReportUnsupportedPathSelection("unsupported-lro-operation-id-path",
                    $"The operation ID parameter '{path.PathParameter.SerializedName}' of operation '{_method.Name}' cannot be read from the polling route '{path.PollingPath}'.");
                return false;
            }
            return true;
        }

        private void ReportUnsupportedPathSelection(string code, string message)
            => AzureClientGenerator.Instance.Emitter.ReportDiagnostic(code,
                $"{message} The operation ID is not extracted from the polling URI.", _method.CrossLanguageDefinitionId);

        /// <summary>
        /// TCGC removes RFC 6570 expansion operators from the polling route, so this restores the selected parameter's operator,
        /// for example <c>{+jobId}</c> for a reserved expansion. Returns null for a fragment expansion, which is never sent to the service.
        /// </summary>
        private static string? GetPollingRoute(InputLroOperationIdPathMetadata path)
        {
            var parameter = path.PathParameter;
            string? expansion = parameter.Style switch
            {
                InputPathParameterStyle.Label => ".",
                InputPathParameterStyle.Matrix => ";",
                InputPathParameterStyle.Path => "/",
                InputPathParameterStyle.Fragment => null,
                _ => parameter.AllowReserved ? "+" : string.Empty
            };
            var placeholder = $"{{{parameter.SerializedName}}}";
            var index = path.PollingPath.IndexOf(placeholder, StringComparison.Ordinal);
            return expansion is null || index < 0
                ? null
                : $"{path.PollingPath.Substring(0, index)}{{{expansion}{parameter.SerializedName}}}{path.PollingPath.Substring(index + placeholder.Length)}";
        }

        // Azure.Core polls the first of these headers present on the initial response. A link in the response body,
        // including a body that is itself the link (Self), is never polled.
        private static readonly string[] SupportedPollingLinkHeaders = ["Operation-Location", "Azure-AsyncOperation", "Location"];

        private static bool TryGetPollingLinkHeader(InputOperationLink source, [NotNullWhen(true)] out string? header)
        {
            header = source.Location == InputOperationLinkLocation.ResponseHeader
                ? SupportedPollingLinkHeaders.FirstOrDefault(h => string.Equals(h, source.Property.SerializedName, StringComparison.OrdinalIgnoreCase))
                : null;
            return header is not null;
        }

        private FuncExpression? _factory;

        // The (operation, monitor) => new {Name}(operation, monitor) argument of ProcessMessageWithMonitor[Async].
        internal FuncExpression Factory => _factory ??= BuildFactory();

        private FuncExpression BuildFactory()
        {
            var operation = new VariableExpression(new CSharpType(typeof(Operation<>), ResultType ?? typeof(VoidValue)), "operation");
            var monitor = new VariableExpression(typeof(Func<Response>), "monitor");
            return new FuncExpression([operation.Declaration, monitor.Declaration], New.Instance(Type, operation, monitor));
        }

        /// <inheritdoc/>
        protected override MethodProvider[] BuildMethods()
        {
            var cancellationToken = new ParameterProvider("cancellationToken", $"The cancellation token.", typeof(CancellationToken), Default);
            var pollingInterval = new ParameterProvider("pollingInterval", $"The polling interval.", typeof(TimeSpan));
            var delayStrategy = new ParameterProvider("delayStrategy", $"The polling delay strategy.", typeof(DelayStrategy));
            // Four status members plus two or four wait methods for each of the three wait overloads.
            var methods = new List<MethodProvider>(ResultType is null ? 10 : 16)
            {
                new MethodProvider(new MethodSignature("GetRawResponse", null,
                    MethodSignatureModifiers.Public | MethodSignatureModifiers.Override, typeof(Response), null, []),
                    _operation.AsValueExpression.Invoke("GetRawResponse"), this),
                new MethodProvider(new MethodSignature("GetRehydrationToken", null,
                    MethodSignatureModifiers.Public | MethodSignatureModifiers.Override, typeof(RehydrationToken?), null, []),
                    _operation.AsValueExpression.Invoke("GetRehydrationToken"), this),
                new MethodProvider(new MethodSignature("UpdateStatus", null,
                    MethodSignatureModifiers.Public | MethodSignatureModifiers.Override, typeof(Response), null, [cancellationToken]),
                    _operation.AsValueExpression.Invoke("UpdateStatus", cancellationToken), this),
                new MethodProvider(new MethodSignature("UpdateStatusAsync", null,
                    MethodSignatureModifiers.Public | MethodSignatureModifiers.Override, typeof(ValueTask<Response>), null, [cancellationToken]),
                    _operation.AsValueExpression.Invoke("UpdateStatusAsync", cancellationToken), this)
            };
            foreach (var parameters in new ParameterProvider[][] { [cancellationToken], [pollingInterval, cancellationToken], [delayStrategy, cancellationToken] })
            {
                methods.Add(DelegateWait("WaitForCompletionResponse", typeof(Response), parameters));
                methods.Add(DelegateWait("WaitForCompletionResponseAsync", typeof(ValueTask<Response>), parameters));
                if (ResultType is not null)
                {
                    var responseType = new CSharpType(typeof(Response<>), ResultType);
                    methods.Add(DelegateWait("WaitForCompletion", responseType, parameters));
                    methods.Add(DelegateWait("WaitForCompletionAsync", new CSharpType(typeof(ValueTask<>), responseType), parameters));
                }
            }
            return methods.ToArray();
        }

        private MethodProvider DelegateWait(string name, CSharpType returnType, ParameterProvider[] parameters) =>
            new(new MethodSignature(name, null, MethodSignatureModifiers.Public | MethodSignatureModifiers.Override,
                returnType, null, parameters),
                _operation.AsValueExpression.Invoke(name, parameters.Select(parameter => (ValueExpression)parameter).ToArray()), this);
    }
}
