// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Models;
using Microsoft.TypeSpec.Generator.Input;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Azure.Generator.Management.Tests.Common
{
    internal static class InputResourceData
    {
        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithResource(bool includeCheckExistence = false, string resourceName = "ResponseType", bool includeZonesList = false, bool isInputModel = false, bool isTagsReadOnly = false, bool includeGetQueryParameter = false, bool isDynamicModel = false, IReadOnlyList<InputModelProperty>? additionalProperties = null, InputModelType? baseModel = null, bool? resourceNameIsExplicit = null, string? singletonResourceName = null, bool includeCheckExistenceQueryParameter = false, bool headResourceGroupIsGuid = false, bool headResourceGroupSkipEncoding = false, bool headNameSkipEncoding = false, bool headIsInternal = false, string resourceModelName = "ResponseType", bool includeListByResourceGroup = false, bool includeListBySubscription = false)
        {
            const string TestClientName = "TestClient";
            List<InputModelProperty> properties =
            [
                InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: isTagsReadOnly),
            ];
            if (includeZonesList)
            {
                properties.Add(InputFactory.Property("zones", InputFactory.Array(InputPrimitiveType.String), isReadOnly: false));
            }
            if (additionalProperties is not null)
            {
                properties.AddRange(additionalProperties);
            }

            var usage = InputModelTypeUsage.Output | InputModelTypeUsage.Json;
            if (isInputModel)
            {
                usage |= InputModelTypeUsage.Input;
            }

            var responseModel = InputFactory.Model(resourceModelName,
                        usage: usage,
                        properties: properties,
                        baseModel: baseModel,
                        decorators: [],
                        isDynamicModel: isDynamicModel);
            var responseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: responseModel);
            var noContentResponseType = InputFactory.OperationResponse(statusCodes: [204], bodytype: null);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");
            // the http operation parameters
            var subsIdOpParameter = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var rgOpParameter = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var testNameOpParameter = InputFactory.PathParameter("testName", InputPrimitiveType.String, isRequired: true);
            var dataOpParameter = InputFactory.BodyParameter("data", responseModel, isRequired: true);
            // an optional query parameter used to exercise back-compat overload generation for methods that gained a new optional parameter.
            var expandOpParameter = InputFactory.QueryParameter("expand", InputPrimitiveType.String, serializedName: "$expand");
            List<InputParameter> getOperationParameters = [subsIdOpParameter, rgOpParameter, testNameOpParameter];
            if (includeGetQueryParameter)
            {
                getOperationParameters.Add(expandOpParameter);
            }
            var getOperation = InputFactory.Operation(name: "get", responses: [responseType], parameters: [.. getOperationParameters], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            var createOperation = InputFactory.Operation(name: "createTest", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}", httpMethod: "PUT");
            var updateOperation = InputFactory.Operation(name: "update", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}", httpMethod: "PATCH");
            var headQueryOpParameter = InputFactory.QueryParameter("headToken", InputPrimitiveType.String, isRequired: true);
            var headResourceGroupOpParameter = headResourceGroupIsGuid || headResourceGroupSkipEncoding
                ? InputFactory.PathParameter("resourceGroupName", headResourceGroupIsGuid ? uuidType : InputPrimitiveType.String, isRequired: true, skipUrlEncoding: headResourceGroupSkipEncoding)
                : rgOpParameter;
            var headNameOpParameter = headNameSkipEncoding
                ? InputFactory.PathParameter("testName", InputPrimitiveType.String, isRequired: true, skipUrlEncoding: true)
                : testNameOpParameter;
            List<InputParameter> headOperationParameters = [subsIdOpParameter, headResourceGroupOpParameter, headNameOpParameter];
            if (includeCheckExistenceQueryParameter)
            {
                headOperationParameters.Add(headQueryOpParameter);
            }
            var checkExistenceOperation = InputFactory.Operation(name: "checkExistence", responses: [noContentResponseType], parameters: [.. headOperationParameters], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}", httpMethod: "HEAD");
            // the method parameters
            var subscriptionIdParameter = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupParameter = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var testNameParameter = InputFactory.MethodParameter("testName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var dataParameter = InputFactory.MethodParameter("data", responseModel, location: InputRequestLocation.Body, isRequired: true);
            var expandParameter = InputFactory.MethodParameter("expand", InputPrimitiveType.String, location: InputRequestLocation.Query, serializedName: "$expand");
            List<InputMethodParameter> getMethodParameters = [testNameParameter, subscriptionIdParameter, resourceGroupParameter];
            if (includeGetQueryParameter)
            {
                getMethodParameters.Add(expandParameter);
            }
            var getMethod = InputFactory.BasicServiceMethod("get", getOperation, parameters: [.. getMethodParameters], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var createMethod = InputFactory.BasicServiceMethod("createTest", createOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, dataParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var updateMethod = InputFactory.BasicServiceMethod("update", updateOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, dataParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var headResourceGroupParameter = headResourceGroupIsGuid ? InputFactory.MethodParameter("resourceGroupName", uuidType, location: InputRequestLocation.Path) : resourceGroupParameter;
            List<InputMethodParameter> headMethodParameters = [testNameParameter, subscriptionIdParameter, headResourceGroupParameter];
            if (includeCheckExistenceQueryParameter)
            {
                headMethodParameters.Add(InputFactory.MethodParameter("headToken", InputPrimitiveType.String, location: InputRequestLocation.Query, isRequired: true));
            }
            var checkExistenceMethod = InputFactory.BasicServiceMethod("checkExistence", checkExistenceOperation, access: headIsInternal ? "internal" : "public", parameters: [.. headMethodParameters], crossLanguageDefinitionId: Guid.NewGuid().ToString());

            var resourceIdPattern = new RequestPathPattern("/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            var resourceMethods = new List<ResourceMethod>
            {
                new ResourceMethod(ResourceOperationKind.Read, getMethod, new RequestPathPattern(getMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Create, createMethod, new RequestPathPattern(createMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Update, updateMethod, new RequestPathPattern(updateMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!)
            };
            var clientMethods = new List<InputServiceMethod> { getMethod, createMethod, updateMethod };
            var models = new List<InputModelType> { responseModel };
            if (baseModel is not null)
            {
                models.Add(baseModel);
            }
            if (includeCheckExistence)
            {
                resourceMethods.Add(new ResourceMethod(ResourceOperationKind.CheckExistence, checkExistenceMethod, new RequestPathPattern(checkExistenceMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!));
                clientMethods.Add(checkExistenceMethod);
            }
            InputModelType? listResultModel = null;
            if (includeListByResourceGroup || includeListBySubscription)
            {
                listResultModel = InputFactory.Model(
                    $"{resourceModelName}ListResult",
                    usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                    properties:
                    [
                        InputFactory.Property("value", InputFactory.Array(responseModel), isRequired: true),
                        InputFactory.Property("nextLink", InputPrimitiveType.Url, isRequired: false),
                    ]);
                models.Add(listResultModel);
            }
            if (includeListByResourceGroup)
            {
                var listOperation = InputFactory.Operation(
                    name: "listByResourceGroup",
                    responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: listResultModel)],
                    parameters: [subsIdOpParameter, rgOpParameter],
                    path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests");
                var listMethod = InputFactory.PagingServiceMethod(
                    "listByResourceGroup",
                    listOperation,
                    parameters: [subscriptionIdParameter, resourceGroupParameter],
                    pagingMetadata: InputFactory.NextLinkPagingMetadata("value", "nextLink", InputResponseLocation.Body));
                var rgScopePattern = new RequestPathPattern("/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}");
                resourceMethods.Add(new ResourceMethod(ResourceOperationKind.List, listMethod, new RequestPathPattern(listMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, rgScopePattern, null), null!));
                clientMethods.Add(listMethod);
            }
            if (includeListBySubscription)
            {
                var listBySubOperation = InputFactory.Operation(
                    name: "listBySubscription",
                    responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: listResultModel)],
                    parameters: [subsIdOpParameter],
                    path: "/subscriptions/{subscriptionId}/providers/Microsoft.Tests/tests");
                var listBySubMethod = InputFactory.PagingServiceMethod(
                    "listBySubscription",
                    listBySubOperation,
                    parameters: [subscriptionIdParameter],
                    pagingMetadata: InputFactory.NextLinkPagingMetadata("value", "nextLink", InputResponseLocation.Body));
                var subScopePattern = new RequestPathPattern("/subscriptions/{subscriptionId}");
                resourceMethods.Add(new ResourceMethod(ResourceOperationKind.List, listBySubMethod, new RequestPathPattern(listBySubMethod.Operation.Path), new ArmScopeInfo(ResourceScope.Subscription, subScopePattern, null), null!));
                clientMethods.Add(listBySubMethod);
            }

            var armProviderDecorator = BuildArmProviderSchema(responseModel, resourceMethods, resourceIdPattern, "Microsoft.Tests/tests", singletonResourceName, ResourceScope.ResourceGroup, resourceName, resourceNameIsExplicit);

            var client = InputFactory.Client(
                TestClientName,
                methods: clientMethods,
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{TestClientName}");

            return (client, models);
        }

        /// <summary>
        /// Creates a client with a resource where the Get method is a long-running operation (LRO).
        /// This tests that Exists/GetIfExists still produce correct non-LRO return types.
        /// </summary>
        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithResourceLroGet()
        {
            const string TestClientName = "TestClient";
            const string ResourceModelName = "ResponseType";
            var responseModel = InputFactory.Model(ResourceModelName,
                        usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: false),
                        ],
                        decorators: []);
            var responseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: responseModel);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");
            // the http operation parameters
            var subsIdOpParameter = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var rgOpParameter = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var testNameOpParameter = InputFactory.PathParameter("testName", InputPrimitiveType.String, isRequired: true);
            var dataOpParameter = InputFactory.BodyParameter("data", responseModel, isRequired: true);
            var getOperation = InputFactory.Operation(name: "get", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            var createOperation = InputFactory.Operation(name: "createTest", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}", httpMethod: "PUT");
            var updateOperation = InputFactory.Operation(name: "update", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}", httpMethod: "PATCH");
            // the method parameters
            var subscriptionIdParameter = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupParameter = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var testNameParameter = InputFactory.MethodParameter("testName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var dataParameter = InputFactory.MethodParameter("data", responseModel, location: InputRequestLocation.Body, isRequired: true);
            // Get method is an LRO
            var lroMetadata = InputFactory.LongRunningServiceMetadata(1, InputFactory.OperationResponse([200], responseModel), null);
            var getMethod = InputFactory.LongRunningServiceMethod("get", getOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], longRunningServiceMetadata: lroMetadata, crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var createMethod = InputFactory.BasicServiceMethod("createTest", createOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, dataParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var updateMethod = InputFactory.BasicServiceMethod("update", updateOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, dataParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());

            var resourceIdPattern = new RequestPathPattern("/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            var armProviderDecorator = BuildArmProviderSchema(responseModel, [
                new ResourceMethod(ResourceOperationKind.Read, getMethod, new RequestPathPattern(getMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Create, createMethod, new RequestPathPattern(createMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Update, updateMethod, new RequestPathPattern(updateMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!)
            ], resourceIdPattern, "Microsoft.Tests/tests", null, ResourceScope.ResourceGroup, "ResponseType");

            var client = InputFactory.Client(
                TestClientName,
                methods: [getMethod, createMethod, updateMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{TestClientName}");

            return (client, [responseModel]);
        }

        /// <summary>
        /// Creates a client with a resource CRUD delete operation modeled as an LRO with a final result body.
        /// Public delete methods should still surface ArmOperation (non-generic).
        /// </summary>
        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithResourceLroDeleteWithBody()
        {
            const string TestClientName = "TestClient";
            const string ResourceModelName = "ResponseType";
            var responseModel = InputFactory.Model(ResourceModelName,
                        usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: false),
                        ],
                        decorators: []);
            var responseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: responseModel);
            var noContentResponseType = InputFactory.OperationResponse(statusCodes: [204], bodytype: null);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");

            var subsIdOpParameter = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var rgOpParameter = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var testNameOpParameter = InputFactory.PathParameter("testName", InputPrimitiveType.String, isRequired: true);
            var dataOpParameter = InputFactory.BodyParameter("data", responseModel, isRequired: true);

            var resourcePath = "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}";
            var getOperation = InputFactory.Operation(name: "get", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: resourcePath);
            var createOperation = InputFactory.Operation(name: "createTest", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: resourcePath, httpMethod: "PUT");
            var deleteOperation = InputFactory.Operation(name: "delete", responses: [responseType, noContentResponseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: resourcePath, httpMethod: "DELETE");

            var subscriptionIdParameter = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupParameter = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var testNameParameter = InputFactory.MethodParameter("testName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var dataParameter = InputFactory.MethodParameter("data", responseModel, location: InputRequestLocation.Body, isRequired: true);

            var getMethod = InputFactory.BasicServiceMethod("get", getOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var createMethod = InputFactory.BasicServiceMethod("createTest", createOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, dataParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());

            var deleteLroMetadata = InputFactory.LongRunningServiceMetadata(1, responseType, null);
            var deleteMethod = InputFactory.LongRunningServiceMethod("delete", deleteOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], longRunningServiceMetadata: deleteLroMetadata, crossLanguageDefinitionId: Guid.NewGuid().ToString());

            var resourceIdPattern = new RequestPathPattern(resourcePath);
            var armProviderDecorator = BuildArmProviderSchema(responseModel, [
                new ResourceMethod(ResourceOperationKind.Read, getMethod, new RequestPathPattern(getMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Create, createMethod, new RequestPathPattern(createMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Delete, deleteMethod, new RequestPathPattern(deleteMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!)
            ], resourceIdPattern, "Microsoft.Tests/tests", null, ResourceScope.ResourceGroup, "ResponseType");

            var client = InputFactory.Client(
                TestClientName,
                methods: [getMethod, createMethod, deleteMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{TestClientName}");

            return (client, [responseModel]);
        }

        /// <summary>
        /// Creates a client with a resource that has a long-running action whose response is an array
        /// of a non-resource model (modeled without @list). The generated action should be surfaced as
        /// ArmOperation&lt;IReadOnlyList&lt;T&gt;&gt; rather than a pageable.
        /// </summary>
        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithResourceLroArrayAction()
        {
            const string TestClientName = "TestClient";
            const string ResourceModelName = "ResponseType";
            const string DependencyModelName = "DependencyType";

            var responseModel = InputFactory.Model(ResourceModelName,
                        usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                        ],
                        decorators: []);
            var dependencyModel = InputFactory.Model(DependencyModelName,
                        usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                        ],
                        decorators: []);
            var responseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: responseModel);
            var dependencyArrayType = InputFactory.Array(dependencyModel);
            var arrayResponseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: dependencyArrayType);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");

            var resourcePath = "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}";
            var actionPath = resourcePath + "/splitDependencies";

            // the http operation parameters
            var subsIdOpParameter = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var rgOpParameter = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var testNameOpParameter = InputFactory.PathParameter("testName", InputPrimitiveType.String, isRequired: true);
            var dataOpParameter = InputFactory.BodyParameter("data", responseModel, isRequired: true);
            var getOperation = InputFactory.Operation(name: "get", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: resourcePath);
            var createOperation = InputFactory.Operation(name: "createTest", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: resourcePath, httpMethod: "PUT");
            var actionOperation = InputFactory.Operation(name: "splitDependencies", responses: [arrayResponseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: actionPath, httpMethod: "POST");

            // the method parameters
            var subscriptionIdParameter = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupParameter = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var testNameParameter = InputFactory.MethodParameter("testName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var dataParameter = InputFactory.MethodParameter("data", responseModel, location: InputRequestLocation.Body, isRequired: true);

            var getMethod = InputFactory.BasicServiceMethod("get", getOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var createMethod = InputFactory.BasicServiceMethod("createTest", createOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, dataParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            // The action is a long-running operation whose final result is an array of DependencyType.
            var actionLroMetadata = InputFactory.LongRunningServiceMetadata(1, arrayResponseType, null);
            var actionMethod = InputFactory.LongRunningServiceMethod("splitDependencies", actionOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], longRunningServiceMetadata: actionLroMetadata, crossLanguageDefinitionId: Guid.NewGuid().ToString());

            var resourceIdPattern = new RequestPathPattern(resourcePath);
            var armProviderDecorator = BuildArmProviderSchema(responseModel, [
                new ResourceMethod(ResourceOperationKind.Read, getMethod, new RequestPathPattern(getMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Create, createMethod, new RequestPathPattern(createMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Action, actionMethod, new RequestPathPattern(actionMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!)
            ], resourceIdPattern, "Microsoft.Tests/tests", null, ResourceScope.ResourceGroup, "ResponseType");

            var client = InputFactory.Client(
                TestClientName,
                methods: [getMethod, createMethod, actionMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{TestClientName}");

            return (client, [responseModel, dependencyModel]);
        }

        /// <summary>
        /// Creates a client with a resource where PUT/PATCH body parameters are marked as optional in the spec.
        /// This tests that the generator still emits them as required.
        /// </summary>
        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithResourceOptionalBody()
        {
            const string TestClientName = "TestClient";
            const string ResourceModelName = "ResponseType";
            var responseModel = InputFactory.Model(ResourceModelName,
                        usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: false),
                        ],
                        decorators: []);
            var responseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: responseModel);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");
            var subsIdOpParameter = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var rgOpParameter = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var testNameOpParameter = InputFactory.PathParameter("testName", InputPrimitiveType.String, isRequired: true);
            // Body parameter is optional in the spec
            var dataOpParameter = InputFactory.BodyParameter("data", responseModel, isRequired: false);
            var getOperation = InputFactory.Operation(name: "get", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            var createOperation = InputFactory.Operation(name: "createTest", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}", httpMethod: "PUT");
            var updateOperation = InputFactory.Operation(name: "update", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}", httpMethod: "PATCH");
            var subscriptionIdParameter = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupParameter = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var testNameParameter = InputFactory.MethodParameter("testName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            // Method parameter is also optional
            var dataParameter = InputFactory.MethodParameter("data", responseModel, location: InputRequestLocation.Body, isRequired: false);
            var getMethod = InputFactory.BasicServiceMethod("get", getOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var createMethod = InputFactory.BasicServiceMethod("createTest", createOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, dataParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var updateMethod = InputFactory.BasicServiceMethod("update", updateOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, dataParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());

            var resourceIdPattern = new RequestPathPattern("/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            var armProviderDecorator = BuildArmProviderSchema(responseModel, [
                new ResourceMethod(ResourceOperationKind.Read, getMethod, new RequestPathPattern(getMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Create, createMethod, new RequestPathPattern(createMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Update, updateMethod, new RequestPathPattern(updateMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!)
            ], resourceIdPattern, "Microsoft.Tests/tests", null, ResourceScope.ResourceGroup, "ResponseType");

            var client = InputFactory.Client(
                TestClientName,
                methods: [getMethod, createMethod, updateMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{TestClientName}");

            return (client, [responseModel]);
        }

        /// <summary>
        /// Creates a client with a resource where the PATCH operation has no request body and no PUT operation exists.
        /// Tag methods should NOT be generated because the bodyless PATCH cannot carry tag changes
        /// and there is no PUT to fall back to.
        /// </summary>
        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithResourceBodylessPatch()
        {
            const string TestClientName = "TestClient";
            const string ResourceModelName = "ResponseType";
            var responseModel = InputFactory.Model(ResourceModelName,
                        usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: false),
                        ],
                        decorators: []);
            var responseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: responseModel);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");
            var subsIdOpParameter = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var rgOpParameter = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var testNameOpParameter = InputFactory.PathParameter("testName", InputPrimitiveType.String, isRequired: true);
            var getOperation = InputFactory.Operation(name: "get", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            // PATCH operation with NO body parameter
            var updateOperation = InputFactory.Operation(name: "update", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}", httpMethod: "PATCH");
            var subscriptionIdParameter = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupParameter = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var testNameParameter = InputFactory.MethodParameter("testName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var getMethod = InputFactory.BasicServiceMethod("get", getOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            // Update method has no body parameter
            var updateMethod = InputFactory.BasicServiceMethod("update", updateOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());

            var resourceIdPattern = new RequestPathPattern("/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            var armProviderDecorator = BuildArmProviderSchema(responseModel, [
                new ResourceMethod(ResourceOperationKind.Read, getMethod, new RequestPathPattern(getMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Update, updateMethod, new RequestPathPattern(updateMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!)
            ], resourceIdPattern, "Microsoft.Tests/tests", null, ResourceScope.ResourceGroup, "ResponseType");

            var client = InputFactory.Client(
                TestClientName,
                methods: [getMethod, updateMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{TestClientName}");

            return (client, [responseModel]);
        }

        /// <summary>
        /// Creates a non-singleton resource with only GET and PUT (no PATCH at all).
        /// Since there is no Update method, the Create (PUT) method gets added to the resource's methods
        /// by the categorization fallback, and tag methods SHOULD be generated using PUT.
        /// This mirrors real SDK resources like CosmosDB CassandraKeyspaceResource.
        /// </summary>
        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithResourceNoPatchOnlyPut(bool useSeparatePutBody = false, bool isPutBodyRequired = true)
        {
            const string TestClientName = "TestClient";
            const string ResourceModelName = "ResponseType";
            var responseModel = InputFactory.Model(ResourceModelName,
                        usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: false),
                        ],
                        decorators: []);
            var putBodyModel = useSeparatePutBody
                ? InputFactory.Model("CreateUpdateParameters",
                    usage: InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                    properties:
                    [
                        InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: false),
                    ],
                    decorators: [])
                : responseModel;
            var responseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: responseModel);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");
            var subsIdOpParameter = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var rgOpParameter = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var testNameOpParameter = InputFactory.PathParameter("testName", InputPrimitiveType.String, isRequired: true);
            var dataOpParameter = InputFactory.BodyParameter("data", putBodyModel, isRequired: isPutBodyRequired);
            var getOperation = InputFactory.Operation(name: "get", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            // PUT operation WITH body parameter — no PATCH at all
            var createOperation = InputFactory.Operation(name: "createTest", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}", httpMethod: "PUT");
            var subscriptionIdParameter = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupParameter = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var testNameParameter = InputFactory.MethodParameter("testName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var dataParameter = InputFactory.MethodParameter("data", putBodyModel, location: InputRequestLocation.Body, isRequired: isPutBodyRequired);
            var getMethod = InputFactory.BasicServiceMethod("get", getOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var createMethod = InputFactory.BasicServiceMethod("createTest", createOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, dataParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());

            var resourceIdPattern = new RequestPathPattern("/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            var armProviderDecorator = BuildArmProviderSchema(responseModel, [
                new ResourceMethod(ResourceOperationKind.Read, getMethod, new RequestPathPattern(getMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Create, createMethod, new RequestPathPattern(createMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!)
            ], resourceIdPattern, "Microsoft.Tests/tests", null, ResourceScope.ResourceGroup, "ResponseType");

            var client = InputFactory.Client(
                TestClientName,
                methods: [getMethod, createMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{TestClientName}");

            return (client, useSeparatePutBody ? [responseModel, putBodyModel] : [responseModel]);
        }

        /// <summary>
        /// Creates a client with a resource where the PATCH operation has no request body but a PUT operation exists.
        /// Tag methods should still be generated using the PUT operation as fallback.
        /// </summary>
        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithResourceBodylessPatchAndPut()
        {
            const string TestClientName = "TestClient";
            const string ResourceModelName = "ResponseType";
            var responseModel = InputFactory.Model(ResourceModelName,
                        usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: false),
                        ],
                        decorators: []);
            var responseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: responseModel);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");
            var subsIdOpParameter = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var rgOpParameter = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var testNameOpParameter = InputFactory.PathParameter("testName", InputPrimitiveType.String, isRequired: true);
            var dataOpParameter = InputFactory.BodyParameter("data", responseModel, isRequired: true);
            var getOperation = InputFactory.Operation(name: "get", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            // PUT operation WITH body parameter
            var createOperation = InputFactory.Operation(name: "createTest", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}", httpMethod: "PUT");
            // PATCH operation with NO body parameter
            var updateOperation = InputFactory.Operation(name: "update", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}", httpMethod: "PATCH");
            var subscriptionIdParameter = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupParameter = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var testNameParameter = InputFactory.MethodParameter("testName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var dataParameter = InputFactory.MethodParameter("data", responseModel, location: InputRequestLocation.Body, isRequired: true);
            var getMethod = InputFactory.BasicServiceMethod("get", getOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var createMethod = InputFactory.BasicServiceMethod("createTest", createOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, dataParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            // Update method has no body parameter
            var updateMethod = InputFactory.BasicServiceMethod("update", updateOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());

            var resourceIdPattern = new RequestPathPattern("/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            var armProviderDecorator = BuildArmProviderSchema(responseModel, [
                new ResourceMethod(ResourceOperationKind.Read, getMethod, new RequestPathPattern(getMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Create, createMethod, new RequestPathPattern(createMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Update, updateMethod, new RequestPathPattern(updateMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!)
            ], resourceIdPattern, "Microsoft.Tests/tests", null, ResourceScope.ResourceGroup, "ResponseType");

            var client = InputFactory.Client(
                TestClientName,
                methods: [getMethod, createMethod, updateMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{TestClientName}");

            return (client, [responseModel]);
        }

        /// <summary>
        /// Creates a singleton resource where the PATCH operation has no request body but a PUT operation exists.
        /// For singleton resources, the Create (PUT) method is categorized into the resource (not the collection),
        /// so tag methods SHOULD be generated using the PUT fallback.
        /// </summary>
        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithSingletonResourceBodylessPatchAndPut()
        {
            const string TestClientName = "TestClient";
            const string ResourceModelName = "ResponseType";
            var responseModel = InputFactory.Model(ResourceModelName,
                        usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: false),
                        ],
                        decorators: []);
            var responseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: responseModel);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");
            var subsIdOpParameter = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var rgOpParameter = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var testNameOpParameter = InputFactory.PathParameter("testName", InputPrimitiveType.String, isRequired: true);
            var dataOpParameter = InputFactory.BodyParameter("data", responseModel, isRequired: true);
            // Singleton resource path - ends with a fixed name "default"
            var singletonPath = "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}/policies/default";
            var getOperation = InputFactory.Operation(name: "get", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: singletonPath);
            // PUT operation WITH body parameter
            var createOperation = InputFactory.Operation(name: "createTest", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: singletonPath, httpMethod: "PUT");
            // PATCH operation with NO body parameter
            var updateOperation = InputFactory.Operation(name: "update", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: singletonPath, httpMethod: "PATCH");
            var subscriptionIdParameter = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupParameter = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var testNameParameter = InputFactory.MethodParameter("testName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var dataParameter = InputFactory.MethodParameter("data", responseModel, location: InputRequestLocation.Body, isRequired: true);
            var getMethod = InputFactory.BasicServiceMethod("get", getOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var createMethod = InputFactory.BasicServiceMethod("createTest", createOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, dataParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            // Update method has no body parameter
            var updateMethod = InputFactory.BasicServiceMethod("update", updateOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());

            var resourceIdPattern = new RequestPathPattern(singletonPath);
            var armProviderDecorator = BuildArmProviderSchema(responseModel, [
                new ResourceMethod(ResourceOperationKind.Read, getMethod, new RequestPathPattern(getMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Create, createMethod, new RequestPathPattern(createMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Update, updateMethod, new RequestPathPattern(updateMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!)
            ], resourceIdPattern, "Microsoft.Tests/tests/policies", "default", ResourceScope.ResourceGroup, "ResponseType");

            var client = InputFactory.Client(
                TestClientName,
                methods: [getMethod, createMethod, updateMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{TestClientName}");

            return (client, [responseModel]);
        }

        /// <summary>
        /// Creates a client with a resource where the PATCH operation has a body parameter whose model
        /// does NOT include a tags property. Tag methods should NOT be generated because the PATCH body
        /// cannot carry tag changes.
        /// </summary>
        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithResourcePatchBodyWithoutTags(
            string resourceName = "ResponseType", bool sharedBody = false, bool resourceNameIsExplicit = false, bool clientNameOverride = false)
        {
            const string TestClientName = "TestClient";
            const string ResourceModelName = "ResponseType";
            const string PatchModelName = "PatchType";
            var responseModel = InputFactory.Model(ResourceModelName,
                        usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: false),
                        ],
                        decorators: []);
            // Patch model WITHOUT tags property
            var patchModel = InputFactory.Model(PatchModelName,
                        usage: InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("description", InputPrimitiveType.String, isReadOnly: false),
                        ],
                        decorators: clientNameOverride
                            ? [new InputDecoratorInfo("Azure.ResourceManager.@hasClientNameOverride", new Dictionary<string, BinaryData>())]
                            : []);
            var responseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: responseModel);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");
            var subsIdOpParameter = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var rgOpParameter = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var testNameOpParameter = InputFactory.PathParameter("testName", InputPrimitiveType.String, isRequired: true);
            var dataOpParameter = InputFactory.BodyParameter("data", sharedBody ? patchModel : responseModel, isRequired: true);
            var patchOpParameter = InputFactory.BodyParameter("patch", patchModel, isRequired: true);
            var getOperation = InputFactory.Operation(name: "get", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            var createOperation = InputFactory.Operation(name: "createTest", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}", httpMethod: "PUT");
            // PATCH operation with body parameter that has NO tags
            var updateOperation = InputFactory.Operation(name: "update", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, patchOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}", httpMethod: "PATCH");
            var subscriptionIdParameter = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupParameter = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var testNameParameter = InputFactory.MethodParameter("testName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var dataParameter = InputFactory.MethodParameter("data", sharedBody ? patchModel : responseModel, location: InputRequestLocation.Body, isRequired: true);
            var patchParameter = InputFactory.MethodParameter("patch", patchModel, location: InputRequestLocation.Body, isRequired: true);
            var getMethod = InputFactory.BasicServiceMethod("get", getOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var createMethod = InputFactory.BasicServiceMethod("createTest", createOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, dataParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var updateMethod = InputFactory.BasicServiceMethod("update", updateOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, patchParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());

            var resourceIdPattern = new RequestPathPattern("/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            var armProviderDecorator = BuildArmProviderSchema(responseModel, [
                new ResourceMethod(ResourceOperationKind.Read, getMethod, new RequestPathPattern(getMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Create, createMethod, new RequestPathPattern(createMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Update, updateMethod, new RequestPathPattern(updateMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!)
            ], resourceIdPattern, "Microsoft.Tests/tests", null, ResourceScope.ResourceGroup, resourceName, resourceNameIsExplicit);

            var client = InputFactory.Client(
                TestClientName,
                methods: [getMethod, createMethod, updateMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{TestClientName}");

            return (client, [responseModel, patchModel]);
        }

        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithResourcePatchBodyAfterNonContextualPathParameters(bool includeQueryInUpdatePath = false)
        {
            const string TestClientName = "TestClient";
            const string ResourceModelName = "ResponseType";
            const string PatchModelName = "PatchType";
            var responseModel = InputFactory.Model(ResourceModelName,
                        usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: false),
                        ],
                        decorators: []);
            var patchModel = InputFactory.Model(PatchModelName,
                        usage: InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: false),
                        ],
                        decorators: []);
            var responseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: responseModel);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");
            var subsIdOpParameter = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var rgOpParameter = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var testNameOpParameter = InputFactory.PathParameter("testName", InputPrimitiveType.String, isRequired: true);
            var dataOpParameter = InputFactory.BodyParameter("data", responseModel, isRequired: true);
            var patchOpParameter = InputFactory.BodyParameter("patch", patchModel, isRequired: true);
            var operationPath = "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}";
            var updatePath = includeQueryInUpdatePath ? operationPath + "?disambiguation_dummy" : operationPath;
            var getOperation = InputFactory.Operation(name: "get", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: operationPath);
            var createOperation = InputFactory.Operation(name: "createTest", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: operationPath, httpMethod: "PUT");
            var updateOperation = InputFactory.Operation(name: "update", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, patchOpParameter], path: updatePath, httpMethod: "PATCH");
            var subscriptionIdParameter = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupParameter = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var testNameParameter = InputFactory.MethodParameter("testName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var dataParameter = InputFactory.MethodParameter("data", responseModel, location: InputRequestLocation.Body, isRequired: true);
            var patchParameter = InputFactory.MethodParameter("patch", patchModel, location: InputRequestLocation.Body, isRequired: true);
            var getMethod = InputFactory.BasicServiceMethod("get", getOperation, parameters: [resourceGroupParameter, testNameParameter, subscriptionIdParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var createMethod = InputFactory.BasicServiceMethod("createTest", createOperation, parameters: [resourceGroupParameter, testNameParameter, dataParameter, subscriptionIdParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var updateMethod = InputFactory.BasicServiceMethod("update", updateOperation, parameters: [resourceGroupParameter, testNameParameter, patchParameter, subscriptionIdParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());

            // Deliberately model a subscription-scoped resource context while the operation path
            // contains a resourceGroup segment. This leaves resourceGroupName before the body in
            // the generated Update signature, reproducing the Solutions crash shape.
            var resourceIdPattern = new RequestPathPattern("/subscriptions/{subscriptionId}/providers/Microsoft.Tests/tests/{testName}");
            var armProviderDecorator = BuildArmProviderSchema(responseModel, [
                new ResourceMethod(ResourceOperationKind.Read, getMethod, new RequestPathPattern(getMethod.Operation.Path), new ArmScopeInfo(ResourceScope.Subscription, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Create, createMethod, new RequestPathPattern(createMethod.Operation.Path), new ArmScopeInfo(ResourceScope.Subscription, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Update, updateMethod, new RequestPathPattern(updateMethod.Operation.Path), new ArmScopeInfo(ResourceScope.Subscription, resourceIdPattern, null), null!)
            ], resourceIdPattern, "Microsoft.Tests/tests", null, ResourceScope.Subscription, "ResponseType");

            var client = InputFactory.Client(
                TestClientName,
                methods: [getMethod, createMethod, updateMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{TestClientName}");

            return (client, [responseModel, patchModel]);
        }

        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels, InputModelType PatchModel) ClientWithResourcePatchBodyEquivalentModelInstance()
        {
            const string TestClientName = "TestClient";
            const string ResourceModelName = "ResponseType";
            const string PatchModelName = "OperationSpecificUpdateShape";
            var clientNameOverrideMarker = new InputDecoratorInfo("Azure.ResourceManager.@hasClientNameOverride", new Dictionary<string, BinaryData>());
            var resourceBaseModel = InputFactory.Model("Resource",
                        usage: InputModelTypeUsage.Input | InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                        ],
                        decorators: []);
            typeof(InputModelType).GetProperty(nameof(InputModelType.CrossLanguageDefinitionId))!
                .GetSetMethod(true)!
                .Invoke(resourceBaseModel, ["Azure.ResourceManager.CommonTypes.Resource"]);
            var responseModel = InputFactory.Model(ResourceModelName,
                        usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                        ],
                        decorators: []);
            var patchModelFromOperation = InputFactory.Model(PatchModelName,
                        usage: InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: false),
                        ],
                        baseModel: resourceBaseModel,
                        decorators: [clientNameOverrideMarker]);
            var patchModelToVisit = InputFactory.Model(PatchModelName,
                        usage: InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: false),
                        ],
                        baseModel: resourceBaseModel,
                        decorators: [clientNameOverrideMarker]);
            var responseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: responseModel);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");
            var subsIdOpParameter = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var rgOpParameter = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var testNameOpParameter = InputFactory.PathParameter("testName", InputPrimitiveType.String, isRequired: true);
            var dataOpParameter = InputFactory.BodyParameter("data", responseModel, isRequired: true);
            var patchOpParameter = InputFactory.BodyParameter("patch", patchModelFromOperation, isRequired: true);
            var getOperation = InputFactory.Operation(name: "get", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            var createOperation = InputFactory.Operation(name: "createTest", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}", httpMethod: "PUT");
            var updateOperation = InputFactory.Operation(name: "update", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, patchOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}", httpMethod: "PATCH");
            var subscriptionIdParameter = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupParameter = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var testNameParameter = InputFactory.MethodParameter("testName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var dataParameter = InputFactory.MethodParameter("data", responseModel, location: InputRequestLocation.Body, isRequired: true);
            var patchParameter = InputFactory.MethodParameter("patch", patchModelFromOperation, location: InputRequestLocation.Body, isRequired: true);
            var getMethod = InputFactory.BasicServiceMethod("get", getOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var createMethod = InputFactory.BasicServiceMethod("createTest", createOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, dataParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var updateMethod = InputFactory.BasicServiceMethod("update", updateOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, patchParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());

            var resourceIdPattern = new RequestPathPattern("/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            var armProviderDecorator = BuildArmProviderSchema(responseModel, [
                new ResourceMethod(ResourceOperationKind.Read, getMethod, new RequestPathPattern(getMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Create, createMethod, new RequestPathPattern(createMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Update, updateMethod, new RequestPathPattern(updateMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!)
            ], resourceIdPattern, "Microsoft.Tests/tests", null, ResourceScope.ResourceGroup, ResourceModelName);

            var client = InputFactory.Client(
                TestClientName,
                methods: [getMethod, createMethod, updateMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{TestClientName}");

            return (client, [resourceBaseModel, responseModel, patchModelToVisit], patchModelToVisit);
        }

        /// <summary>
        /// Creates a client with a resource where the PATCH operation has a body with tags but
        /// returns no content (e.g., 204 No Content). Tag methods should NOT be generated because
        /// the tag update result cannot be obtained from the response.
        /// </summary>
        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithResourcePatchNoContent()
        {
            const string TestClientName = "TestClient";
            const string ResourceModelName = "ResponseType";
            var responseModel = InputFactory.Model(ResourceModelName,
                        usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                        properties:
                        [
                            InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                            InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: false),
                        ],
                        decorators: []);
            var responseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: responseModel);
            // No-content response for PATCH (no body type)
            var noContentResponseType = InputFactory.OperationResponse(statusCodes: [204], bodytype: null);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");
            var subsIdOpParameter = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var rgOpParameter = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var testNameOpParameter = InputFactory.PathParameter("testName", InputPrimitiveType.String, isRequired: true);
            var dataOpParameter = InputFactory.BodyParameter("data", responseModel, isRequired: true);
            var getOperation = InputFactory.Operation(name: "get", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            var createOperation = InputFactory.Operation(name: "createTest", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}", httpMethod: "PUT");
            // PATCH operation returns no content
            var updateOperation = InputFactory.Operation(name: "update", responses: [noContentResponseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}", httpMethod: "PATCH");
            var subscriptionIdParameter = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupParameter = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var testNameParameter = InputFactory.MethodParameter("testName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var dataParameter = InputFactory.MethodParameter("data", responseModel, location: InputRequestLocation.Body, isRequired: true);
            var getMethod = InputFactory.BasicServiceMethod("get", getOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var createMethod = InputFactory.BasicServiceMethod("createTest", createOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, dataParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var updateMethod = InputFactory.BasicServiceMethod("update", updateOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, dataParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());

            var resourceIdPattern = new RequestPathPattern("/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}");
            var armProviderDecorator = BuildArmProviderSchema(responseModel, [
                new ResourceMethod(ResourceOperationKind.Read, getMethod, new RequestPathPattern(getMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Create, createMethod, new RequestPathPattern(createMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Update, updateMethod, new RequestPathPattern(updateMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!)
            ], resourceIdPattern, "Microsoft.Tests/tests", null, ResourceScope.ResourceGroup, "ResponseType");

            var client = InputFactory.Client(
                TestClientName,
                methods: [getMethod, createMethod, updateMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{TestClientName}");

            return (client, [responseModel]);
        }

        /// <summary>
        /// Creates a parent resource with a nested child resource that has an extra path parameter.
        /// This tests that BuildGetChildResourceMethods correctly forwards path parameters
        /// to the child collection constructor and Get methods.
        /// Parent: /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/parents/{parentName}
        /// Child:  .../parents/{parentName}/nestedTypes/{nestedTypeName}/children/{childName}
        /// The child has one extra path parameter (nestedTypeName) between parent and child.
        /// </summary>
        public static (InputClient ParentClient, InputClient ChildClient, IReadOnlyList<InputModelType> InputModels) ClientWithNestedChildResource(
            string pathParameterName = "nestedTypeName",
            string? clientParameterName = null,
            bool isExactName = false,
            bool childHasParent = true,
            string childResourceName = "ChildType",
            bool? resourceNameIsExplicit = null)
        {
            const string ParentClientName = "ParentClient";
            const string ChildClientName = "ChildClient";

            // Parent resource model
            var parentModel = InputFactory.Model("ParentType",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: false),
                ],
                decorators: []);

            // Child resource model
            var childModel = InputFactory.Model("ChildType",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                ],
                decorators: []);

            var parentResponseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: parentModel);
            var childResponseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: childModel);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");

            // Parent operation parameters
            var subsIdOpParam = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var rgOpParam = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var parentNameOpParam = InputFactory.PathParameter("parentName", InputPrimitiveType.String, isRequired: true);
            var parentDataOpParam = InputFactory.BodyParameter("data", parentModel, isRequired: true);

            // Child operation parameters (includes nestedTypeName as extra path param)
            var nestedTypeNameOpParam = InputFactory.PathParameter(pathParameterName, InputPrimitiveType.String, isRequired: true);
            var childNameOpParam = InputFactory.PathParameter("childName", InputPrimitiveType.String, isRequired: true);

            var parentIdPattern = "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/parents/{parentName}";
            var childIdPattern = parentIdPattern + $"/nestedTypes/{{{pathParameterName}}}/children/{{childName}}";

            // Parent operations
            var parentGetOp = InputFactory.Operation(name: "get", responses: [parentResponseType], parameters: [subsIdOpParam, rgOpParam, parentNameOpParam], path: parentIdPattern);
            var parentCreateOp = InputFactory.Operation(name: "createParent", responses: [parentResponseType], parameters: [subsIdOpParam, rgOpParam, parentNameOpParam, parentDataOpParam], path: parentIdPattern, httpMethod: "PUT");

            // Child operations
            var childGetOp = InputFactory.Operation(name: "get", responses: [childResponseType], parameters: [subsIdOpParam, rgOpParam, parentNameOpParam, nestedTypeNameOpParam, childNameOpParam], path: childIdPattern);
            var childDataOpParam = InputFactory.BodyParameter("data", childModel, isRequired: true);
            var childCreateOp = InputFactory.Operation(name: "createChild", responses: [childResponseType], parameters: [subsIdOpParam, rgOpParam, parentNameOpParam, nestedTypeNameOpParam, childNameOpParam, childDataOpParam], path: childIdPattern, httpMethod: "PUT");

            // List operation for the child (needed so the collection detects path parameters)
            var childListPath = parentIdPattern + $"/nestedTypes/{{{pathParameterName}}}/children";
            var childPageModel = InputFactory.Model("ChildListResult",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("value", InputFactory.Array(childModel)),
                    InputFactory.Property("nextLink", InputPrimitiveType.Url),
                ]);
            var childListOp = InputFactory.Operation(name: "listByParent", responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: childPageModel)], parameters: [subsIdOpParam, rgOpParam, parentNameOpParam, nestedTypeNameOpParam], path: childListPath);

            // Parent method parameters
            var subscriptionIdParam = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupParam = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var parentNameParam = InputFactory.MethodParameter("parentName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var parentDataParam = InputFactory.MethodParameter("data", parentModel, location: InputRequestLocation.Body, isRequired: true);

            // Child method parameters
            var nestedTypeNameParam = InputFactory.MethodParameter(clientParameterName ?? pathParameterName, InputPrimitiveType.String,
                serializedName: pathParameterName, location: InputRequestLocation.Path, isRequired: true);
            typeof(InputMethodParameter).GetProperty(nameof(InputMethodParameter.IsExactName))!.SetValue(nestedTypeNameParam, isExactName);
            var childNameParam = InputFactory.MethodParameter("childName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var childDataParam = InputFactory.MethodParameter("data", childModel, location: InputRequestLocation.Body, isRequired: true);

            // Parent service methods
            var parentGetMethod = InputFactory.BasicServiceMethod("get", parentGetOp, parameters: [parentNameParam, subscriptionIdParam, resourceGroupParam], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var parentCreateMethod = InputFactory.BasicServiceMethod("createParent", parentCreateOp, parameters: [parentNameParam, subscriptionIdParam, resourceGroupParam, parentDataParam], crossLanguageDefinitionId: Guid.NewGuid().ToString());

            // Child service methods
            var childGetMethod = InputFactory.BasicServiceMethod("get", childGetOp, parameters: [childNameParam, nestedTypeNameParam, parentNameParam, subscriptionIdParam, resourceGroupParam], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var childCreateMethod = InputFactory.BasicServiceMethod("createChild", childCreateOp, parameters: [childNameParam, nestedTypeNameParam, parentNameParam, subscriptionIdParam, resourceGroupParam, childDataParam], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var childListPagingMetadata = InputFactory.NextLinkPagingMetadata("value", "nextLink", InputResponseLocation.Body);
            var childListMethod = InputFactory.PagingServiceMethod("listByParent", childListOp, parameters: [nestedTypeNameParam, parentNameParam, subscriptionIdParam, resourceGroupParam], pagingMetadata: childListPagingMetadata);

            // Build multi-resource schema
            var armProviderDecorator = BuildArmProviderSchemaMultiResource([
                new ResourceSchemaInput(parentModel, [
                    new ResourceMethod(ResourceOperationKind.Read, parentGetMethod, new RequestPathPattern(parentGetOp.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, new RequestPathPattern(parentIdPattern), null), null!),
                    new ResourceMethod(ResourceOperationKind.Create, parentCreateMethod, new RequestPathPattern(parentCreateOp.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, new RequestPathPattern(parentIdPattern), null), null!)
                ], parentIdPattern, "Microsoft.Tests/parents", null, ResourceScope.ResourceGroup, "ParentType", null, GetDefaultScopeIdPattern(ResourceScope.ResourceGroup)),
                new ResourceSchemaInput(childModel, [
                    new ResourceMethod(ResourceOperationKind.Read, childGetMethod, new RequestPathPattern(childGetOp.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, new RequestPathPattern(childIdPattern), null), null!),
                    new ResourceMethod(ResourceOperationKind.Create, childCreateMethod, new RequestPathPattern(childCreateOp.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, new RequestPathPattern(childIdPattern), null), null!),
                    new ResourceMethod(ResourceOperationKind.List, childListMethod, new RequestPathPattern(childListPath), new ArmScopeInfo(ResourceScope.ResourceGroup, new RequestPathPattern(parentIdPattern), null), null!)
                ], childIdPattern, "Microsoft.Tests/parents/nestedTypes/children", null, ResourceScope.ResourceGroup, childResourceName, childHasParent ? parentIdPattern : null, GetDefaultScopeIdPattern(ResourceScope.ResourceGroup), ResourceNameIsExplicit: resourceNameIsExplicit)
            ]);

            var parentClient = InputFactory.Client(
                ParentClientName,
                methods: [parentGetMethod, parentCreateMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{ParentClientName}");

            var childClient = InputFactory.Client(
                ChildClientName,
                methods: [childGetMethod, childCreateMethod, childListMethod],
                decorators: [],
                crossLanguageDefinitionId: $"Test.{ChildClientName}");

            return (parentClient, childClient, [parentModel, childModel, childPageModel]);
        }

        public static (InputClient ParentClient, InputClient ChildClient, IReadOnlyList<InputModelType> InputModels) ClientWithFixedChildResourceType()
        {
            const string ParentClientName = "ProfilesClient";
            const string ChildClientName = "EndpointsClient";

            var parentModel = InputFactory.Model("Profile",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                ],
                decorators: []);
            var childModel = InputFactory.Model("AzureEndpoint",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                ],
                decorators: []);

            var parentResponseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: parentModel);
            var childResponseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: childModel);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");

            var subscriptionIdOpParam = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var resourceGroupNameOpParam = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var profileNameOpParam = InputFactory.PathParameter("profileName", InputPrimitiveType.String, isRequired: true);
            var endpointTypeOpParam = InputFactory.PathParameter("endpointType", InputPrimitiveType.String, isRequired: true);
            var endpointNameOpParam = InputFactory.PathParameter("endpointName", InputPrimitiveType.String, isRequired: true);
            var childDataOpParam = InputFactory.BodyParameter("data", childModel, isRequired: true);

            var parentIdPattern = "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Network/trafficmanagerprofiles/{profileName}";
            var childIdPattern = parentIdPattern + "/AzureEndpoints/{endpointName}";
            var childOperationPath = parentIdPattern + "/{endpointType}/{endpointName}";

            var parentGetOp = InputFactory.Operation(name: "getProfile", responses: [parentResponseType], parameters: [subscriptionIdOpParam, resourceGroupNameOpParam, profileNameOpParam], path: parentIdPattern);
            var childGetOp = InputFactory.Operation(name: "getEndpoint", responses: [childResponseType], parameters: [subscriptionIdOpParam, resourceGroupNameOpParam, profileNameOpParam, endpointTypeOpParam, endpointNameOpParam], path: childOperationPath);
            var childCreateOp = InputFactory.Operation(name: "createEndpoint", responses: [childResponseType], parameters: [subscriptionIdOpParam, resourceGroupNameOpParam, profileNameOpParam, endpointTypeOpParam, endpointNameOpParam, childDataOpParam], path: childOperationPath, httpMethod: "PUT");

            var subscriptionIdParam = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupNameParam = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var profileNameParam = InputFactory.MethodParameter("profileName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var endpointTypeParam = InputFactory.MethodParameter("endpointType", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var endpointNameParam = InputFactory.MethodParameter("endpointName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var childDataParam = InputFactory.MethodParameter("data", childModel, location: InputRequestLocation.Body, isRequired: true);

            var parentGetMethod = InputFactory.BasicServiceMethod("getProfile", parentGetOp, parameters: [profileNameParam, subscriptionIdParam, resourceGroupNameParam], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var childGetMethod = InputFactory.BasicServiceMethod("getEndpoint", childGetOp, parameters: [endpointTypeParam, endpointNameParam, profileNameParam, subscriptionIdParam, resourceGroupNameParam], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var childCreateMethod = InputFactory.BasicServiceMethod("createEndpoint", childCreateOp, parameters: [endpointTypeParam, endpointNameParam, profileNameParam, subscriptionIdParam, resourceGroupNameParam, childDataParam], crossLanguageDefinitionId: Guid.NewGuid().ToString());

            var armProviderDecorator = BuildArmProviderSchemaMultiResource([
                new ResourceSchemaInput(parentModel, [
                    new ResourceMethod(ResourceOperationKind.Read, parentGetMethod, new RequestPathPattern(parentGetOp.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, new RequestPathPattern(parentIdPattern), null), null!)
                ], parentIdPattern, "Microsoft.Network/trafficmanagerprofiles", null, ResourceScope.ResourceGroup, "Profile", null, GetDefaultScopeIdPattern(ResourceScope.ResourceGroup)),
                new ResourceSchemaInput(childModel, [
                    new ResourceMethod(ResourceOperationKind.Read, childGetMethod, new RequestPathPattern(childGetOp.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, new RequestPathPattern(childIdPattern), null), null!),
                    new ResourceMethod(ResourceOperationKind.Create, childCreateMethod, new RequestPathPattern(childCreateOp.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, new RequestPathPattern(childIdPattern), null), null!)
                ], childIdPattern, "Microsoft.Network/trafficmanagerprofiles/AzureEndpoints", null, ResourceScope.ResourceGroup, "AzureEndpoint", parentIdPattern, GetDefaultScopeIdPattern(ResourceScope.ResourceGroup))
            ]);

            var parentClient = InputFactory.Client(
                ParentClientName,
                methods: [parentGetMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{ParentClientName}");
            var childClient = InputFactory.Client(
                ChildClientName,
                methods: [childGetMethod, childCreateMethod],
                decorators: [],
                crossLanguageDefinitionId: $"Test.{ChildClientName}");

            return (parentClient, childClient, [parentModel, childModel]);
        }

        public static (InputClient ParentClient, InputClient ChildClient, IReadOnlyList<InputModelType> InputModels) ClientWithNestedExtensionChildResource(string parentResourceName = "Watchlist", bool? resourceNameIsExplicit = null)
        {
            const string ParentClientName = "WatchlistsClient";
            const string ChildClientName = "WatchlistItemsClient";

            var parentModel = InputFactory.Model("Watchlist",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                ],
                decorators: []);

            var childModel = InputFactory.Model("WatchlistItem",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                ],
                decorators: []);

            var parentResponseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: parentModel);
            var childResponseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: childModel);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");

            var subscriptionIdOpParam = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var resourceGroupNameOpParam = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var workspaceNameOpParam = InputFactory.PathParameter("workspaceName", InputPrimitiveType.String, isRequired: true);
            var watchlistAliasOpParam = InputFactory.PathParameter("watchlistAlias", InputPrimitiveType.String, isRequired: true);
            var watchlistItemIdOpParam = InputFactory.PathParameter("watchlistItemId", InputPrimitiveType.String, isRequired: true);

            var scopeIdPattern = "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.OperationalInsights/workspaces/{workspaceName}";
            var parentIdPattern = scopeIdPattern + "/providers/Microsoft.SecurityInsights/watchlists/{watchlistAlias}";
            var childIdPattern = parentIdPattern + "/watchlistItems/{watchlistItemId}";
            var childListPath = parentIdPattern + "/watchlistItems";

            var parentGetOp = InputFactory.Operation(name: "getWatchlist", responses: [parentResponseType], parameters: [subscriptionIdOpParam, resourceGroupNameOpParam, workspaceNameOpParam, watchlistAliasOpParam], path: parentIdPattern);
            var childGetOp = InputFactory.Operation(name: "getWatchlistItem", responses: [childResponseType], parameters: [subscriptionIdOpParam, resourceGroupNameOpParam, workspaceNameOpParam, watchlistAliasOpParam, watchlistItemIdOpParam], path: childIdPattern);
            var childPageModel = InputFactory.Model("WatchlistItemListResult",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("value", InputFactory.Array(childModel)),
                    InputFactory.Property("nextLink", InputPrimitiveType.Url),
                ]);
            var childListOp = InputFactory.Operation(name: "listByWatchlist", responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: childPageModel)], parameters: [subscriptionIdOpParam, resourceGroupNameOpParam, workspaceNameOpParam, watchlistAliasOpParam], path: childListPath);

            var subscriptionIdParam = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupNameParam = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var workspaceNameParam = InputFactory.MethodParameter("workspaceName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var watchlistAliasParam = InputFactory.MethodParameter("watchlistAlias", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var watchlistItemIdParam = InputFactory.MethodParameter("watchlistItemId", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);

            var parentGetMethod = InputFactory.BasicServiceMethod("getWatchlist", parentGetOp, parameters: [watchlistAliasParam, workspaceNameParam, subscriptionIdParam, resourceGroupNameParam], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var childGetMethod = InputFactory.BasicServiceMethod("getWatchlistItem", childGetOp, parameters: [watchlistItemIdParam, watchlistAliasParam, workspaceNameParam, subscriptionIdParam, resourceGroupNameParam], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var childListMethod = InputFactory.PagingServiceMethod("listByWatchlist", childListOp, parameters: [watchlistAliasParam, workspaceNameParam, subscriptionIdParam, resourceGroupNameParam], pagingMetadata: InputFactory.NextLinkPagingMetadata("value", "nextLink", InputResponseLocation.Body));

            var armProviderDecorator = BuildArmProviderSchemaMultiResource([
                new ResourceSchemaInput(parentModel, [
                    new ResourceMethod(ResourceOperationKind.Read, parentGetMethod, new RequestPathPattern(parentGetOp.Path), new ArmScopeInfo(ResourceScope.Extension, new RequestPathPattern(parentIdPattern), "Microsoft.OperationalInsights/workspaces"), null!)
                ], parentIdPattern, "Microsoft.SecurityInsights/watchlists", null, ResourceScope.Extension, parentResourceName, null, scopeIdPattern, "Microsoft.OperationalInsights/workspaces", ResourceNameIsExplicit: resourceNameIsExplicit),
                new ResourceSchemaInput(childModel, [
                    new ResourceMethod(ResourceOperationKind.Read, childGetMethod, new RequestPathPattern(childGetOp.Path), new ArmScopeInfo(ResourceScope.Extension, new RequestPathPattern(childIdPattern), "Microsoft.OperationalInsights/workspaces"), null!),
                    new ResourceMethod(ResourceOperationKind.List, childListMethod, new RequestPathPattern(childListPath), new ArmScopeInfo(ResourceScope.Extension, new RequestPathPattern(parentIdPattern), "Microsoft.OperationalInsights/workspaces"), null!)
                ], childIdPattern, "Microsoft.SecurityInsights/watchlists/watchlistItems", null, ResourceScope.Extension, "WatchlistItem", parentIdPattern, scopeIdPattern, "Microsoft.OperationalInsights/workspaces")
            ]);

            var parentClient = InputFactory.Client(
                ParentClientName,
                methods: [parentGetMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{ParentClientName}");

            var childClient = InputFactory.Client(
                ChildClientName,
                methods: [childGetMethod, childListMethod],
                decorators: [],
                crossLanguageDefinitionId: $"Test.{ChildClientName}");

            return (parentClient, childClient, [parentModel, childModel, childPageModel]);
        }

        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithExtensionScopedResourceList(string listMethodName = "getEventsBySingleResource", bool hasClientNameOverride = false, string resourceType = "Microsoft.Tests/events", string resourceName = "Event", bool? resourceNameIsExplicit = null)
        {
            const string TestClientName = "TestClient";
            var eventModel = InputFactory.Model("EventData",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                ],
                decorators: []);
            var pageModel = InputFactory.Model("EventListResult",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("value", InputFactory.Array(eventModel)),
                    InputFactory.Property("nextLink", InputPrimitiveType.Url),
                ]);

            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");
            var subscriptionIdOpParam = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var eventNameOpParam = InputFactory.PathParameter("eventName", InputPrimitiveType.String, isRequired: true);
            var resourceUriOpParam = InputFactory.PathParameter("resourceUri", InputPrimitiveType.String, isRequired: true);
            var filterOpParam = InputFactory.QueryParameter("filter", InputPrimitiveType.String, serializedName: "$filter");

            var resourceTypeSegments = resourceType.Split('/');
            var parentNames = Enumerable.Range(1, resourceTypeSegments.Length - 2).Select(i => $"parent{i}Name").ToArray();
            var parentOpParams = parentNames.Select(name => InputFactory.PathParameter(name, InputPrimitiveType.String, isRequired: true)).ToArray();
            var providerPath = string.Join("/", resourceTypeSegments.Select((segment, i) =>
                i > 0 && i < resourceTypeSegments.Length - 1 ? $"{segment}/{{{parentNames[i - 1]}}}" : segment));
            var eventResourceId = $"/subscriptions/{{subscriptionId}}/providers/{providerPath}/{{eventName}}";
            var getEventOp = InputFactory.Operation("getEvent", parameters: [subscriptionIdOpParam, eventNameOpParam, .. parentOpParams], responses: [InputFactory.OperationResponse([200], eventModel)], path: eventResourceId);
            var listBySingleResourcePath = $"/{{resourceUri}}/providers/{providerPath}";
            IReadOnlyList<InputDecoratorInfo>? listDecorators = hasClientNameOverride
                ? [new InputDecoratorInfo("Azure.ResourceManager.@hasClientNameOverride", new Dictionary<string, BinaryData>())]
                : null;
            var operationName = hasClientNameOverride ? listMethodName : "listBySingleResource";
            var listBySingleResourceOp = InputFactory.Operation(operationName, parameters: [resourceUriOpParam, filterOpParam, .. parentOpParams], responses: [InputFactory.OperationResponse([200], pageModel)], path: listBySingleResourcePath, decorators: listDecorators);
            if (hasClientNameOverride)
            {
                listBySingleResourceOp.GetType().GetProperty("OriginalName")!.GetSetMethod(true)!.Invoke(listBySingleResourceOp, [listMethodName]);
            }

            var subscriptionIdParam = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var eventNameParam = InputFactory.MethodParameter("eventName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var resourceUriParam = InputFactory.MethodParameter("resourceUri", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var filterParam = InputFactory.MethodParameter("filter", InputPrimitiveType.String, location: InputRequestLocation.Query, serializedName: "$filter");

            var parentParams = parentNames.Select(name => InputFactory.MethodParameter(name, InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true)).ToArray();
            var getEventMethod = InputFactory.BasicServiceMethod("getEvent", getEventOp, parameters: [eventNameParam, subscriptionIdParam, .. parentParams], crossLanguageDefinitionId: "Microsoft.Tests.Events.get");
            var listBySingleResourceMethod = InputFactory.PagingServiceMethod(
                listMethodName,
                listBySingleResourceOp,
                parameters: [resourceUriParam, filterParam, .. parentParams],
                pagingMetadata: InputFactory.NextLinkPagingMetadata("value", "nextLink", InputResponseLocation.Body));

            var armProviderDecorator = BuildArmProviderSchema(
                eventModel,
                [
                    new ResourceMethod(ResourceOperationKind.Read, getEventMethod, new RequestPathPattern(getEventOp.Path), new ArmScopeInfo(ResourceScope.Subscription, new RequestPathPattern(eventResourceId), "Microsoft.Resources/subscriptions"), null!),
                    new ResourceMethod(ResourceOperationKind.List, listBySingleResourceMethod, new RequestPathPattern(listBySingleResourcePath), new ArmScopeInfo(ResourceScope.Extension, new RequestPathPattern("/{resourceUri}"), null), null!),
                ],
                new RequestPathPattern(eventResourceId),
                resourceType,
                null,
                ResourceScope.Subscription,
                resourceName,
                resourceNameIsExplicit);

            var client = InputFactory.Client(
                TestClientName,
                methods: [getEventMethod, listBySingleResourceMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{TestClientName}");

            return (client, [eventModel, pageModel]);
        }

        /// <summary>
        /// Two-client fixture used to reproduce https://github.com/Azure/azure-sdk-for-net/issues/59242.
        /// MainClient contains the CRUD methods that go on the collection (Read/Create) and the
        /// resource (Read). ActionClient contains a single Action method that only goes on the
        /// resource. The bug being guarded against is that the collection would otherwise emit a
        /// private REST client field for ActionClient even though no method on the collection uses
        /// it.
        /// </summary>
        public static (InputClient MainClient, InputClient ActionClient, IReadOnlyList<InputModelType> InputModels) ClientWithResourceActionInDifferentClient()
        {
            const string MainClientName = "MainClient";
            const string ActionClientName = "ActionClient";
            const string ResourceModelName = "ResponseType";

            var responseModel = InputFactory.Model(ResourceModelName,
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: false),
                ],
                decorators: []);
            var responseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: responseModel);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");

            // CRUD operation parameters
            var subsIdOpParameter = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var rgOpParameter = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var testNameOpParameter = InputFactory.PathParameter("testName", InputPrimitiveType.String, isRequired: true);
            var dataOpParameter = InputFactory.BodyParameter("data", responseModel, isRequired: true);

            var resourcePath = "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}";
            var actionPath = resourcePath + "/doAction";

            var getOperation = InputFactory.Operation(name: "get", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: resourcePath);
            var createOperation = InputFactory.Operation(name: "createTest", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: resourcePath, httpMethod: "PUT");
            // The action lives at a sub-path on the resource and belongs to a separate InputClient.
            var actionOperation = InputFactory.Operation(name: "doAction", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: actionPath, httpMethod: "POST");

            var subscriptionIdParameter = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupParameter = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var testNameParameter = InputFactory.MethodParameter("testName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var dataParameter = InputFactory.MethodParameter("data", responseModel, location: InputRequestLocation.Body, isRequired: true);

            var getMethod = InputFactory.BasicServiceMethod("get", getOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var createMethod = InputFactory.BasicServiceMethod("createTest", createOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, dataParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var actionMethod = InputFactory.BasicServiceMethod("doAction", actionOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());

            var resourceIdPattern = new RequestPathPattern(resourcePath);
            var armProviderDecorator = BuildArmProviderSchema(responseModel, [
                new ResourceMethod(ResourceOperationKind.Read, getMethod, new RequestPathPattern(getMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Create, createMethod, new RequestPathPattern(createMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Action, actionMethod, new RequestPathPattern(actionMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!)
            ], resourceIdPattern, "Microsoft.Tests/tests", null, ResourceScope.ResourceGroup, "ResponseType");

            var mainClient = InputFactory.Client(
                MainClientName,
                methods: [getMethod, createMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{MainClientName}");

            var actionClient = InputFactory.Client(
                ActionClientName,
                methods: [actionMethod],
                decorators: [],
                crossLanguageDefinitionId: $"Test.{ActionClientName}");

            return (mainClient, actionClient, [responseModel]);
        }

        /// <summary>
        /// Two-client fixture where ActionClient contains a collection action. Unlike
        /// ClientWithResourceActionInDifferentClient, the action is expected to emit on the
        /// collection and therefore the collection must include ActionClient fields.
        /// </summary>
        public static (InputClient MainClient, InputClient ActionClient, IReadOnlyList<InputModelType> InputModels) ClientWithResourceCollectionActionInDifferentClient()
        {
            const string MainClientName = "MainClient";
            const string ActionClientName = "ActionClient";
            const string ResourceModelName = "ResponseType";

            var responseModel = InputFactory.Model(ResourceModelName,
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("tags", new InputDictionaryType("dict", InputPrimitiveType.String, InputPrimitiveType.String), isReadOnly: false),
                ],
                decorators: []);
            var responseType = InputFactory.OperationResponse(statusCodes: [200], bodytype: responseModel);
            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");

            var subsIdOpParameter = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var rgOpParameter = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var testNameOpParameter = InputFactory.PathParameter("testName", InputPrimitiveType.String, isRequired: true);
            var dataOpParameter = InputFactory.BodyParameter("data", responseModel, isRequired: true);

            var resourcePath = "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/tests/{testName}";
            var actionPath = resourcePath + "/doAction";

            var getOperation = InputFactory.Operation(name: "get", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: resourcePath);
            var createOperation = InputFactory.Operation(name: "createTest", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter, dataOpParameter], path: resourcePath, httpMethod: "PUT");
            var actionOperation = InputFactory.Operation(name: "doAction", responses: [responseType], parameters: [subsIdOpParameter, rgOpParameter, testNameOpParameter], path: actionPath, httpMethod: "POST");

            var subscriptionIdParameter = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path);
            var resourceGroupParameter = InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, location: InputRequestLocation.Path);
            var testNameParameter = InputFactory.MethodParameter("testName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var dataParameter = InputFactory.MethodParameter("data", responseModel, location: InputRequestLocation.Body, isRequired: true);

            var getMethod = InputFactory.BasicServiceMethod("get", getOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var createMethod = InputFactory.BasicServiceMethod("createTest", createOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter, dataParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var actionMethod = InputFactory.BasicServiceMethod("doAction", actionOperation, parameters: [testNameParameter, subscriptionIdParameter, resourceGroupParameter], crossLanguageDefinitionId: Guid.NewGuid().ToString());

            var resourceIdPattern = new RequestPathPattern(resourcePath);
            var armProviderDecorator = BuildArmProviderSchema(responseModel, [
                new ResourceMethod(ResourceOperationKind.Read, getMethod, new RequestPathPattern(getMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.Create, createMethod, new RequestPathPattern(createMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!),
                new ResourceMethod(ResourceOperationKind.CollectionAction, actionMethod, new RequestPathPattern(actionMethod.Operation.Path), new ArmScopeInfo(ResourceScope.ResourceGroup, resourceIdPattern, null), null!)
            ], resourceIdPattern, "Microsoft.Tests/tests", null, ResourceScope.ResourceGroup, "ResponseType");

            var mainClient = InputFactory.Client(
                MainClientName,
                methods: [getMethod, createMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{MainClientName}");

            var actionClient = InputFactory.Client(
                ActionClientName,
                methods: [actionMethod],
                decorators: [],
                crossLanguageDefinitionId: $"Test.{ActionClientName}");

            return (mainClient, actionClient, [responseModel]);
        }

        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithDynamicResourceTypes()
        {
            var model = InputFactory.Model("DynamicResource", usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true)], decorators: []);
            const string path = "/providers/Microsoft.Tests/{kind}/{name}";
            var operation = InputFactory.Operation("get", path: path, parameters:
            [
                InputFactory.PathParameter("kind", InputPrimitiveType.String, isRequired: true),
                InputFactory.PathParameter("name", InputPrimitiveType.String, isRequired: true),
            ], responses: [InputFactory.OperationResponse(bodytype: model)]);
            var method = InputFactory.BasicServiceMethod("get", operation, parameters:
            [
                InputFactory.MethodParameter("kind", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true),
                InputFactory.MethodParameter("name", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true),
            ]);
            var resources = new[] { "first", "second" }.Select(kind => new ResourceSchemaInput(
                model,
                [new ResourceMethod(ResourceOperationKind.Read, method, new RequestPathPattern(path),
                    new ArmScopeInfo(ResourceScope.Tenant, new RequestPathPattern("/"), null), null!)],
                $"/providers/Microsoft.Tests/{kind}/{{name}}", $"Microsoft.Tests/{kind}", null, ResourceScope.Tenant,
                kind, null, "/")).ToArray();
            var client = InputFactory.Client("DynamicClient", methods: [method], decorators: [BuildArmProviderSchemaMultiResource(resources)]);
            return (client, [model]);
        }

        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithDynamicResourcePaging(string mode, string kindName = "kind", bool enumKind = false, bool reinjectScope = false)
        {
            var (originalClient, models) = ClientWithDynamicResourceTypes();
            var read = originalClient.Methods.Single();
            InputType kindType = enumKind ? InputFactory.StringEnum("DynamicKind", [("First", "first"), ("Second", "second")]) : InputPrimitiveType.String;
            var kind = InputFactory.PathParameter(kindName, kindType, serializedName: "kind", isRequired: true);
            var filter = InputFactory.QueryParameter("filter", InputPrimitiveType.String, serializedName: "$filter");
            var pageSize = InputFactory.QueryParameter("maxPageSize", InputPrimitiveType.Int32);
            var version = InputFactory.QueryParameter("apiVersion", InputPrimitiveType.String, isRequired: true, isApiVersion: true,
                defaultValue: new InputConstant("opaque-page", InputPrimitiveType.String), serializedName: "api-version", scope: InputParameterScope.Client);
            var page = InputFactory.Model("DynamicPage", usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json, properties:
            [
                InputFactory.Property("value", InputFactory.Array(models[0])),
                InputFactory.Property("nextLink", InputPrimitiveType.Url)
            ]);
            var scope = InputFactory.PathParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true);
            var scopePrefix = reinjectScope ? "/resourceGroups/{resourceGroupName}" : string.Empty;
            if (reinjectScope)
            {
                read.Operation.Update(path: scopePrefix + read.Operation.Path, parameters: [scope, .. read.Operation.Parameters]);
                read.Update(parameters: [InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true, location: InputRequestLocation.Path), .. read.Parameters]);
            }
            var path = scopePrefix + "/providers/Microsoft.Tests/{kind}";
            var operation = InputFactory.Operation("GetAll", path: path, parameters: [.. reinjectScope ? new[] { scope } : [], kind, filter, pageSize, version],
                responses: [InputFactory.OperationResponse(bodytype: page)]);
            var paging = new InputPagingServiceMetadata(["value"],
                new InputNextLink(null, ["nextLink"], InputResponseLocation.Body,
                    reinjectScope ? [scope, .. mode is "filter" or "both" ? new[] { filter } : []] : mode is "filter" or "both" ? [filter] : null),
                null, mode is "page-size" or "both" ? ["maxPageSize"] : []);
            var list = InputFactory.PagingServiceMethod("GetAll", operation, pagingMetadata: paging, parameters:
            [
                .. reinjectScope ? new[] { InputFactory.MethodParameter("resourceGroupName", InputPrimitiveType.String, isRequired: true, location: InputRequestLocation.Path) } : [],
                InputFactory.MethodParameter(kindName, kindType, serializedName: "kind", isRequired: true, location: InputRequestLocation.Path),
                InputFactory.MethodParameter("filter", InputPrimitiveType.String, serializedName: "$filter", location: InputRequestLocation.Query),
                InputFactory.MethodParameter("maxPageSize", InputPrimitiveType.Int32, location: InputRequestLocation.Query)
            ]);
            var resources = new[] { "first", "second" }.Select(resourceKind => new ResourceSchemaInput(models[0],
            [
                new ResourceMethod(ResourceOperationKind.Read, read, new RequestPathPattern(read.Operation.Path), new ArmScopeInfo(ResourceScope.Tenant, new RequestPathPattern("/"), null), null!),
                new ResourceMethod(ResourceOperationKind.List, list, new RequestPathPattern(path), new ArmScopeInfo(ResourceScope.Tenant, new RequestPathPattern("/"), null), null!)
            ], $"{scopePrefix}/providers/Microsoft.Tests/{resourceKind}/{{name}}", $"Microsoft.Tests/{resourceKind}", null, ResourceScope.Tenant, resourceKind, null, "/")).ToArray();
            var client = InputFactory.Client("DynamicPaging", methods: [read, list], decorators: [BuildArmProviderSchemaMultiResource(resources)]);
            return (client, [.. models, page]);
        }

        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithSharedMockableOperations(bool includeSecondResource = false, bool includeNonResource = false, bool includeAction = false)
        {
            const string scopePath = "/subscriptions/{subscriptionId}";
            var scope = new ArmScopeInfo(ResourceScope.Subscription, new RequestPathPattern(scopePath), "Microsoft.Resources/subscriptions");
            var methods = new List<InputServiceMethod>();
            var models = new List<InputModelType>();
            var resources = new List<ResourceSchemaInput>();
            foreach (var resourceName in includeSecondResource ? new[] { "First", "Second" } : ["First"])
            {
                var resourceType = $"Microsoft.Tests/{resourceName.ToLowerInvariant()}";
                var resourcePath = $"{scopePath}/providers/{resourceType}/{{resourceName}}";
                var model = InputFactory.Model($"{resourceName}Data", usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                    properties:
                    [
                        InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                        InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                        InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true)
                    ]);
                var page = InputFactory.Model($"{resourceName}ListResult", usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                    properties: [InputFactory.Property("value", InputFactory.Array(model)), InputFactory.Property("nextLink", InputPrimitiveType.Url)]);
                models.AddRange([model, page]);
                var readOperation = CreateOperation($"Read{resourceName}", resourcePath, model, hasName: true);
                var read = InputFactory.BasicServiceMethod($"Read{resourceName}", readOperation,
                    parameters: CreateParameters(hasName: true), crossLanguageDefinitionId: $"Test.{resourceName}.Read");
                var listPath = $"/{{resourceUri}}/providers/{resourceType}";
                var listOperation = CreateOperation($"List{resourceName}", listPath, page, hasName: false, extensionScope: true);
                var list = InputFactory.PagingServiceMethod($"List{resourceName}", listOperation,
                    parameters: CreateParameters(hasName: false, extensionScope: true),
                    pagingMetadata: InputFactory.NextLinkPagingMetadata("value", "nextLink", InputResponseLocation.Body));
                methods.AddRange([read, list]);
                var resourceMethods = new List<ResourceMethod>
                {
                    new(ResourceOperationKind.Read, read, new RequestPathPattern(resourcePath), scope, null!),
                    new(ResourceOperationKind.List, list, new RequestPathPattern(listPath), new ArmScopeInfo(ResourceScope.Extension, new RequestPathPattern("/{resourceUri}"), null), null!)
                };
                if (includeAction)
                {
                    var actionPath = resourcePath + "/restart";
                    var actionOperation = CreateOperation($"Restart{resourceName}", actionPath, model, hasName: true, httpMethod: "POST");
                    var action = InputFactory.BasicServiceMethod($"Restart{resourceName}", actionOperation,
                        parameters: CreateParameters(hasName: true), crossLanguageDefinitionId: $"Test.{resourceName}.Restart");
                    methods.Add(action);
                    resourceMethods.Add(new(ResourceOperationKind.Action, action, new RequestPathPattern(actionPath), scope, null!));
                }
                resources.Add(new ResourceSchemaInput(model, resourceMethods, resourcePath, resourceType, null,
                    ResourceScope.Subscription, resourceName, null, scopePath, scope.ScopeResourceType));
            }

            var decorator = BuildArmProviderSchemaMultiResource(resources);
            if (includeNonResource)
            {
                var operation = CreateOperation("CheckNameAvailability", "/{resourceUri}/checkNameAvailability", InputPrimitiveType.String, hasName: false, httpMethod: "POST", extensionScope: true);
                var method = InputFactory.BasicServiceMethod("CheckNameAvailability", operation,
                    parameters: CreateParameters(hasName: false, extensionScope: true), crossLanguageDefinitionId: "Test.CheckNameAvailability");
                methods.Add(method);
                var arguments = new Dictionary<string, BinaryData>(decorator.Arguments!)
                {
                    ["nonResourceMethods"] = BinaryData.FromObjectAsJson(new[]
                    {
                        new { methodId = method.CrossLanguageDefinitionId, scope = new { kind = "Extension", scopeIdPattern = "/{resourceUri}", scopeResourceType = (string?)null } }
                    })
                };
                decorator = new InputDecoratorInfo("Azure.ClientGenerator.Core.@armProviderSchema", arguments);
            }
            var client = InputFactory.Client("SharedClient", methods: methods, decorators: [decorator]);
            return (client, models);

            static InputOperation CreateOperation(string name, string path, InputType response, bool hasName, string httpMethod = "GET", bool extensionScope = false)
                => InputFactory.Operation(name, path: path, httpMethod: httpMethod, responses: [InputFactory.OperationResponse([200], response)],
                    parameters:
                    [
                        InputFactory.PathParameter(extensionScope ? "resourceUri" : "subscriptionId", InputPrimitiveType.String, isRequired: true),
                        .. hasName ? new[] { InputFactory.PathParameter("resourceName", InputPrimitiveType.String, isRequired: true) } : [],
                        InputFactory.QueryParameter("apiVersion", InputPrimitiveType.String, isRequired: true, isApiVersion: true,
                            defaultValue: new InputConstant("2023-01-01", InputPrimitiveType.String),
                            serializedName: "api-version", scope: InputParameterScope.Client)
                    ]);

            static InputMethodParameter[] CreateParameters(bool hasName, bool extensionScope = false)
                => [InputFactory.MethodParameter(extensionScope ? "resourceUri" : "subscriptionId", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true),
                    .. hasName ? new[] { InputFactory.MethodParameter("resourceName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true) } : []];
        }

        private static InputDecoratorInfo BuildArmProviderSchema(InputModelType resourceModel, IReadOnlyList<ResourceMethod> methods, RequestPathPattern resourceIdPattern, string resourceType, string? singletonResourceName, ResourceScope resourceScope, string? resourceName, bool? resourceNameIsExplicit = null)
        {
            return BuildArmProviderSchemaMultiResource([
                new ResourceSchemaInput(resourceModel, methods, resourceIdPattern.SerializedPath, resourceType, singletonResourceName, resourceScope, resourceName, null, GetDefaultScopeIdPattern(resourceScope), ResourceNameIsExplicit: resourceNameIsExplicit)
            ]);
        }

        private static InputDecoratorInfo BuildArmProviderSchemaMultiResource(IReadOnlyList<ResourceSchemaInput> resources)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
            };

            var resourceSchemas = resources.Select(r =>
            {
                var schema = new Dictionary<string, object?>
                {
                    ["resourceModelId"] = r.ResourceModel.CrossLanguageDefinitionId,
                    ["resourceIdPattern"] = r.ResourceIdPattern,
                    ["resourceType"] = r.ResourceType,
                    ["scope"] = new Dictionary<string, string?>
                    {
                        ["kind"] = r.ResourceScope.ToString(),
                        ["scopeIdPattern"] = r.ScopeIdPattern,
                        ["scopeResourceType"] = r.ScopeResourceType
                    },
                    ["methods"] = r.Methods.Select(SerializeResourceMethod).ToList(),
                    ["singletonResourceName"] = r.SingletonResourceName,
                    ["resourceName"] = r.ResourceName,
                };
                if (r.ParentResourceId is not null)
                {
                    schema["parentResourceId"] = r.ParentResourceId;
                }
                if (r.ResourceNameIsExplicit is not null)
                {
                    schema["resourceNameIsExplicit"] = r.ResourceNameIsExplicit;
                }
                return schema;
            }).ToArray();

            var arguments = new Dictionary<string, BinaryData>
            {
                ["resources"] = BinaryData.FromObjectAsJson(resourceSchemas, options),
                ["nonResourceMethods"] = BinaryData.FromObjectAsJson(Array.Empty<object>(), options)
            };

            return new InputDecoratorInfo("Azure.ClientGenerator.Core.@armProviderSchema", arguments);

            static Dictionary<string, object> SerializeResourceMethod(ResourceMethod m)
            {
                var result = new Dictionary<string, object>
                {
                    ["methodId"] = m.InputMethod.CrossLanguageDefinitionId,
                    ["kind"] = m.Kind.ToString(),
                    ["operationPath"] = (string)m.OperationPath,
                    ["scope"] = new Dictionary<string, string?>
                    {
                        ["kind"] = m.Scope.Kind.ToString(),
                        ["scopeIdPattern"] = (string)m.Scope.ScopeIdPattern,
                        ["scopeResourceType"] = m.Scope.ScopeResourceType
                    }
                };
                return result;
            }
        }

        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithMultiScopeExtensionSingletonList()
        {
            const string TestClientName = "Labs";
            var labModel = InputFactory.Model("EducationLabData",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                ],
                decorators: []);
            var pageModel = InputFactory.Model("EducationLabListResult",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("value", InputFactory.Array(labModel)),
                    InputFactory.Property("nextLink", InputPrimitiveType.Url),
                ]);

            const string billingProfileScope = "/providers/Microsoft.Billing/billingAccounts/{billingAccountName}/billingProfiles/{billingProfileName}";
            const string invoiceSectionScope = billingProfileScope + "/invoiceSections/{invoiceSectionName}";
            const string resourcePath = invoiceSectionScope + "/providers/Microsoft.Education/labs/default";
            const string listAtInvoiceSectionPath = invoiceSectionScope + "/providers/Microsoft.Education/labs";
            const string listAtBillingProfilePath = billingProfileScope + "/providers/Microsoft.Education/labs";

            var billingAccountOpParam = InputFactory.PathParameter("billingAccountName", InputPrimitiveType.String, isRequired: true);
            var billingProfileOpParam = InputFactory.PathParameter("billingProfileName", InputPrimitiveType.String, isRequired: true);
            var invoiceSectionOpParam = InputFactory.PathParameter("invoiceSectionName", InputPrimitiveType.String, isRequired: true);
            var includeBudgetOpParam = InputFactory.QueryParameter("includeBudget", InputPrimitiveType.Boolean);
            var includeDeletedOpParam = InputFactory.QueryParameter("includeDeleted", InputPrimitiveType.Boolean);

            var getOp = InputFactory.Operation(
                name: "get",
                responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: labModel)],
                parameters: [billingAccountOpParam, billingProfileOpParam, invoiceSectionOpParam],
                path: resourcePath);
            var listOp = InputFactory.Operation(
                name: "list",
                responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: pageModel)],
                parameters: [billingAccountOpParam, billingProfileOpParam, invoiceSectionOpParam, includeBudgetOpParam],
                path: listAtInvoiceSectionPath);
            var listAllOp = InputFactory.Operation(
                name: "listAll",
                responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: pageModel)],
                parameters: [billingAccountOpParam, billingProfileOpParam, includeBudgetOpParam, includeDeletedOpParam],
                path: listAtBillingProfilePath);

            var billingAccountParam = InputFactory.MethodParameter("billingAccountName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var billingProfileParam = InputFactory.MethodParameter("billingProfileName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var invoiceSectionParam = InputFactory.MethodParameter("invoiceSectionName", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);
            var includeBudgetParam = InputFactory.MethodParameter("includeBudget", InputPrimitiveType.Boolean, location: InputRequestLocation.Query);
            var includeDeletedParam = InputFactory.MethodParameter("includeDeleted", InputPrimitiveType.Boolean, location: InputRequestLocation.Query);

            var getMethod = InputFactory.BasicServiceMethod("get", getOp, parameters: [billingAccountParam, billingProfileParam, invoiceSectionParam], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var listMethod = InputFactory.PagingServiceMethod("list", listOp, parameters: [billingAccountParam, billingProfileParam, invoiceSectionParam, includeBudgetParam], pagingMetadata: InputFactory.NextLinkPagingMetadata("value", "nextLink", InputResponseLocation.Body));
            var listAllMethod = InputFactory.PagingServiceMethod("listAll", listAllOp, parameters: [billingAccountParam, billingProfileParam, includeBudgetParam, includeDeletedParam], pagingMetadata: InputFactory.NextLinkPagingMetadata("value", "nextLink", InputResponseLocation.Body));

            var armProviderDecorator = BuildArmProviderSchemaMultiResource([
                new ResourceSchemaInput(
                    labModel,
                    [
                        new ResourceMethod(ResourceOperationKind.Read, getMethod, new RequestPathPattern(getOp.Path), new ArmScopeInfo(ResourceScope.Extension, new RequestPathPattern(invoiceSectionScope), "Microsoft.Billing/billingAccounts/billingProfiles/invoiceSections"), null!),
                        new ResourceMethod(ResourceOperationKind.List, listMethod, new RequestPathPattern(listOp.Path), new ArmScopeInfo(ResourceScope.Extension, new RequestPathPattern(invoiceSectionScope), "Microsoft.Billing/billingAccounts/billingProfiles/invoiceSections"), null!),
                        new ResourceMethod(ResourceOperationKind.List, listAllMethod, new RequestPathPattern(listAllOp.Path), new ArmScopeInfo(ResourceScope.Extension, new RequestPathPattern("/{billingProfileScope}"), "Microsoft.Billing/billingAccounts/billingProfiles"), null!),
                    ],
                    resourcePath,
                    "Microsoft.Education/labs",
                    SingletonResourceName: "default",
                    ResourceScope: ResourceScope.Extension,
                    ResourceName: "EducationLab",
                    ParentResourceId: null,
                    ScopeIdPattern: invoiceSectionScope,
                    ScopeResourceType: "Microsoft.Billing/billingAccounts/billingProfiles/invoiceSections")
            ]);

            var client = InputFactory.Client(
                TestClientName,
                methods: [getMethod, listMethod, listAllMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{TestClientName}");

            return (client, [labModel, pageModel]);
        }

        public static (InputClient InputClient, IReadOnlyList<InputModelType> InputModels) ClientWithSameScopeMultiPathSingletonList()
        {
            const string TestClientName = "Widgets";
            var widgetModel = InputFactory.Model("WidgetData",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("id", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("type", InputPrimitiveType.String, isReadOnly: true),
                    InputFactory.Property("name", InputPrimitiveType.String, isReadOnly: true),
                ],
                decorators: []);
            var pageModel = InputFactory.Model("WidgetListResult",
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json,
                properties:
                [
                    InputFactory.Property("value", InputFactory.Array(widgetModel)),
                    InputFactory.Property("nextLink", InputPrimitiveType.Url),
                ]);

            const string subscriptionScope = "/subscriptions/{subscriptionId}";
            const string resourcePath = subscriptionScope + "/providers/Microsoft.Tests/widgets/default";
            const string listPath = subscriptionScope + "/providers/Microsoft.Tests/widgets";
            const string listByLocationPath = subscriptionScope + "/providers/Microsoft.Tests/locations/{location}/widgets";

            var uuidType = new InputPrimitiveType(InputPrimitiveTypeKind.String, "uuid", "Azure.Core.uuid");
            var subscriptionIdOpParam = InputFactory.PathParameter("subscriptionId", uuidType, isRequired: true);
            var locationOpParam = InputFactory.PathParameter("location", InputPrimitiveType.String, isRequired: true);

            var getOp = InputFactory.Operation(
                name: "get",
                responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: widgetModel)],
                parameters: [subscriptionIdOpParam],
                path: resourcePath);
            var listOp = InputFactory.Operation(
                name: "list",
                responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: pageModel)],
                parameters: [subscriptionIdOpParam],
                path: listPath);
            var listByLocationOp = InputFactory.Operation(
                name: "listByLocation",
                responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: pageModel)],
                parameters: [subscriptionIdOpParam, locationOpParam],
                path: listByLocationPath);

            var subscriptionIdParam = InputFactory.MethodParameter("subscriptionId", uuidType, location: InputRequestLocation.Path, isRequired: true);
            var locationParam = InputFactory.MethodParameter("location", InputPrimitiveType.String, location: InputRequestLocation.Path, isRequired: true);

            var getMethod = InputFactory.BasicServiceMethod("get", getOp, parameters: [subscriptionIdParam], crossLanguageDefinitionId: Guid.NewGuid().ToString());
            var listMethod = InputFactory.PagingServiceMethod("list", listOp, parameters: [subscriptionIdParam], pagingMetadata: InputFactory.NextLinkPagingMetadata("value", "nextLink", InputResponseLocation.Body));
            var listByLocationMethod = InputFactory.PagingServiceMethod("listByLocation", listByLocationOp, parameters: [subscriptionIdParam, locationParam], pagingMetadata: InputFactory.NextLinkPagingMetadata("value", "nextLink", InputResponseLocation.Body));

            var armProviderDecorator = BuildArmProviderSchemaMultiResource([
                new ResourceSchemaInput(
                    widgetModel,
                    [
                        new ResourceMethod(ResourceOperationKind.Read, getMethod, new RequestPathPattern(getOp.Path), new ArmScopeInfo(ResourceScope.Subscription, new RequestPathPattern(subscriptionScope), null), null!),
                        new ResourceMethod(ResourceOperationKind.List, listMethod, new RequestPathPattern(listOp.Path), new ArmScopeInfo(ResourceScope.Subscription, new RequestPathPattern(subscriptionScope), null), null!),
                        new ResourceMethod(ResourceOperationKind.List, listByLocationMethod, new RequestPathPattern(listByLocationOp.Path), new ArmScopeInfo(ResourceScope.Subscription, new RequestPathPattern(subscriptionScope), null), null!),
                    ],
                    resourcePath,
                    "Microsoft.Tests/widgets",
                    SingletonResourceName: "default",
                    ResourceScope: ResourceScope.Subscription,
                    ResourceName: "Widget",
                    ParentResourceId: null,
                    ScopeIdPattern: subscriptionScope)
            ]);

            var client = InputFactory.Client(
                TestClientName,
                methods: [getMethod, listMethod, listByLocationMethod],
                decorators: [armProviderDecorator],
                crossLanguageDefinitionId: $"Test.{TestClientName}");

            return (client, [widgetModel, pageModel]);
        }

        private static string GetDefaultScopeIdPattern(ResourceScope scope) => scope switch
        {
            ResourceScope.ResourceGroup => "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}",
            ResourceScope.Subscription => "/subscriptions/{subscriptionId}",
            ResourceScope.Tenant => "",
            ResourceScope.ManagementGroup => "/providers/Microsoft.Management/managementGroups/{managementGroupId}",
            ResourceScope.Extension => "",
            _ => ""
        };

        private record ResourceSchemaInput(
            InputModelType ResourceModel,
            IReadOnlyList<ResourceMethod> Methods,
            string ResourceIdPattern,
            string ResourceType,
            string? SingletonResourceName,
            ResourceScope ResourceScope,
            string? ResourceName,
            string? ParentResourceId,
            string ScopeIdPattern,
            string? ScopeResourceType = null,
            bool? ResourceNameIsExplicit = null);
    }
}
