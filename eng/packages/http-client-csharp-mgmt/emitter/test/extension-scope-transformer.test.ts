// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

import { describe, expect, it } from "vitest";
import { collapseExtensionScopeParameters } from "../src/extension-scope-transformer.js";
import type { CodeModel } from "../src/code-model-types.js";
import {
  ArmProviderSchema,
  RequestPath,
  ResourceOperationKind,
  ResourceScopeKind
} from "../src/resource-metadata.js";

function makePathParam(name: string) {
  const methodParam = {
    kind: "method",
    name,
    serializedName: name,
    type: { kind: "string", name: "string" },
    location: "Path",
    isApiVersion: false,
    optional: false,
    scope: "Method",
    crossLanguageDefinitionId: `Test.Op.${name}`,
    readOnly: false,
    access: "public",
    decorators: []
  };
  const opParam = {
    kind: "path",
    name,
    serializedName: name,
    type: { kind: "string", name: "string" },
    isApiVersion: false,
    explode: false,
    style: "simple",
    allowReserved: false,
    skipUrlEncoding: false,
    optional: false,
    scope: "Method",
    decorators: [],
    readOnly: false,
    crossLanguageDefinitionId: `Test.Op.${name}`,
    methodParameterSegments: [methodParam]
  };
  return { opParam, methodParam };
}

function makeQueryParam(name: string, serializedName = name) {
  const methodParam = {
    kind: "method",
    name,
    serializedName,
    type: { kind: "string", name: "string" },
    location: "Query",
    isApiVersion: false,
    optional: true,
    scope: "Method",
    crossLanguageDefinitionId: `Test.Op.${name}`,
    readOnly: false,
    access: "public",
    decorators: []
  };
  const opParam = {
    kind: "query",
    name,
    serializedName,
    type: { kind: "string", name: "string" },
    isApiVersion: false,
    optional: true,
    scope: "Method",
    decorators: [],
    readOnly: false,
    crossLanguageDefinitionId: `Test.Op.${name}`,
    methodParameterSegments: [methodParam]
  };
  return { opParam, methodParam };
}

describe("collapseExtensionScopeParameters", () => {
  it("collapses RG-scoped parentResourcePath non-resource extension operation to /{scope} and keeps non-scope params", () => {
    const scopeVars = [
      "subscriptionId",
      "resourceGroupName",
      "resourceProviderNamespace",
      "parentResourcePath",
      "resourceType",
      "resourceName"
    ].map(makePathParam);
    const trailingParam = makePathParam("permissionName");
    const filterParam = makeQueryParam("filter", "$filter");

    const rawPath =
      "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{parentResourcePath}/{resourceType}/{resourceName}/providers/Microsoft.Authorization/permissions/{permissionName}";
    const scopePath =
      "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{parentResourcePath}/{resourceType}/{resourceName}";

    const method = {
      crossLanguageDefinitionId:
        "Microsoft.Authorization.Permissions.listForResource",
      operation: {
        path: rawPath,
        crossLanguageDefinitionId:
          "Microsoft.Authorization.Permissions.listForResource",
        parameters: [
          ...scopeVars.map((p) => p.opParam),
          trailingParam.opParam,
          filterParam.opParam
        ]
      },
      parameters: [
        ...scopeVars.map((p) => p.methodParam),
        trailingParam.methodParam,
        filterParam.methodParam
      ]
    };

    const codeModel = {
      clients: [{ methods: [method], children: [] }]
    } as unknown as CodeModel;

    const schema: ArmProviderSchema = {
      resources: [],
      nonResourceMethods: [
        {
          methodId: method.crossLanguageDefinitionId,
          operationPath: new RequestPath(rawPath),
          scope: {
            kind: ResourceScopeKind.Extension,
            scopeIdPattern: new RequestPath(scopePath),
            scopeResourceType: undefined
          }
        }
      ]
    };

    collapseExtensionScopeParameters(codeModel, schema);

    expect(method.operation.path).toBe(
      "/{scope}/providers/Microsoft.Authorization/permissions/{permissionName}"
    );
    expect(method.operation.parameters.map((p) => p.serializedName)).toEqual([
      "scope",
      "permissionName",
      "$filter"
    ]);
    expect(method.operation.parameters[0].allowReserved).toBe(true);
    expect(method.operation.parameters[0].skipUrlEncoding).toBe(true);
    expect(method.parameters.map((p) => p.serializedName)).toEqual([
      "scope",
      "permissionName",
      "$filter"
    ]);
    expect(method.operation.parameters[0].methodParameterSegments).toEqual([
      method.parameters[0]
    ]);
    expect(schema.nonResourceMethods[0].operationPath.path).toBe(
      "/{scope}/providers/Microsoft.Authorization/permissions/{permissionName}"
    );
    expect(schema.nonResourceMethods[0].scope.scopeIdPattern.path).toBe(
      "/{scope}"
    );
  });

  it("collapses resource extension method with parentResourcePath (e.g., DenyAssignments_ListForResource)", () => {
    const scopeVars = [
      "subscriptionId",
      "resourceGroupName",
      "resourceProviderNamespace",
      "parentResourcePath",
      "resourceType",
      "resourceName"
    ].map(makePathParam);
    const filterParam = makeQueryParam("filter", "$filter");

    const rawPath =
      "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{parentResourcePath}/{resourceType}/{resourceName}/providers/Microsoft.Authorization/denyAssignments";
    const scopePath =
      "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{parentResourcePath}/{resourceType}/{resourceName}";

    const method = {
      crossLanguageDefinitionId:
        "Microsoft.Authorization.DenyAssignments.listForResource",
      operation: {
        path: rawPath,
        crossLanguageDefinitionId:
          "Microsoft.Authorization.DenyAssignments.listForResource",
        parameters: [...scopeVars.map((p) => p.opParam), filterParam.opParam]
      },
      parameters: [
        ...scopeVars.map((p) => p.methodParam),
        filterParam.methodParam
      ]
    };

    const codeModel = {
      clients: [{ methods: [method], children: [] }]
    } as unknown as CodeModel;

    const schema: ArmProviderSchema = {
      resources: [
        {
          resourceModelId: "Microsoft.Authorization.DenyAssignment",
          metadata: {
            resourceIdPattern: new RequestPath(
              "/{scope}/providers/Microsoft.Authorization/denyAssignments/{denyAssignmentId}"
            ),
            resourceType: "Microsoft.Authorization/denyAssignments",
            methods: [
              {
                methodId: method.crossLanguageDefinitionId,
                kind: ResourceOperationKind.List,
                operationPath: new RequestPath(rawPath),
                scope: {
                  kind: ResourceScopeKind.Extension,
                  scopeIdPattern: new RequestPath(scopePath),
                  scopeResourceType: undefined
                }
              }
            ],
            scope: {
              kind: ResourceScopeKind.Extension,
              scopeIdPattern: new RequestPath("/{scope}"),
              scopeResourceType: undefined
            },
            resourceName: "DenyAssignment"
          }
        }
      ],
      nonResourceMethods: []
    };

    collapseExtensionScopeParameters(codeModel, schema);

    expect(method.operation.path).toBe(
      "/{scope}/providers/Microsoft.Authorization/denyAssignments"
    );
    expect(method.parameters.map((p) => p.name)).toEqual(["scope", "filter"]);
    expect(
      schema.resources[0].metadata.methods[0].scope.scopeIdPattern.path
    ).toBe("/{scope}");
  });

  it("avoids name collision when a non-scope query parameter is already named scope", () => {
    const scopeVars = [
      "resourceProviderNamespace",
      "parentResourcePath",
      "resourceType",
      "resourceName"
    ].map(makePathParam);
    const scopeQuery = makeQueryParam("scope", "scope");

    const rawPath =
      "/providers/{resourceProviderNamespace}/{parentResourcePath}/{resourceType}/{resourceName}/providers/Microsoft.Authorization/permissions";
    const scopePath =
      "/providers/{resourceProviderNamespace}/{parentResourcePath}/{resourceType}/{resourceName}";

    const method = {
      crossLanguageDefinitionId: "Test.listWithScopeQuery",
      operation: {
        path: rawPath,
        crossLanguageDefinitionId: "Test.listWithScopeQuery",
        parameters: [...scopeVars.map((p) => p.opParam), scopeQuery.opParam]
      },
      parameters: [
        ...scopeVars.map((p) => p.methodParam),
        scopeQuery.methodParam
      ]
    };

    const codeModel = {
      clients: [{ methods: [method], children: [] }]
    } as unknown as CodeModel;

    const schema: ArmProviderSchema = {
      resources: [],
      nonResourceMethods: [
        {
          methodId: method.crossLanguageDefinitionId,
          operationPath: new RequestPath(rawPath),
          scope: {
            kind: ResourceScopeKind.Extension,
            scopeIdPattern: new RequestPath(scopePath),
            scopeResourceType: undefined
          }
        }
      ]
    };

    collapseExtensionScopeParameters(codeModel, schema);

    expect(method.operation.path).toBe(
      "/{resourceScope}/providers/Microsoft.Authorization/permissions"
    );
    expect(method.parameters.map((p) => p.name)).toEqual([
      "resourceScope",
      "scope"
    ]);
    expect(schema.nonResourceMethods[0].scope.scopeIdPattern.path).toBe(
      "/{resourceScope}"
    );
  });

  it("leaves already-collapsed /{scope} and concrete extension scopes untouched", () => {
    const vmName = makePathParam("vmName");
    const subId = makePathParam("subscriptionId");
    const rgName = makePathParam("resourceGroupName");
    const rawPath =
      "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Compute/virtualMachines/{vmName}/providers/Microsoft.Authorization/permissions";
    const scopePath =
      "/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Compute/virtualMachines/{vmName}";

    const method = {
      crossLanguageDefinitionId: "Test.concreteExtension",
      operation: {
        path: rawPath,
        crossLanguageDefinitionId: "Test.concreteExtension",
        parameters: [subId.opParam, rgName.opParam, vmName.opParam]
      },
      parameters: [subId.methodParam, rgName.methodParam, vmName.methodParam]
    };

    const codeModel = {
      clients: [{ methods: [method], children: [] }]
    } as unknown as CodeModel;

    const schema: ArmProviderSchema = {
      resources: [],
      nonResourceMethods: [
        {
          methodId: method.crossLanguageDefinitionId,
          operationPath: new RequestPath(rawPath),
          scope: {
            kind: ResourceScopeKind.Extension,
            scopeIdPattern: new RequestPath(scopePath),
            scopeResourceType: "Microsoft.Compute/virtualMachines"
          }
        }
      ]
    };

    collapseExtensionScopeParameters(codeModel, schema);

    expect(method.operation.path).toBe(rawPath);
    expect(method.parameters.map((p) => p.name)).toEqual([
      "subscriptionId",
      "resourceGroupName",
      "vmName"
    ]);
    expect(schema.nonResourceMethods[0].scope.scopeIdPattern.path).toBe(
      scopePath
    );
  });
});
