// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

/**
 * Collapses variable-depth extension scope prefixes containing `{parentResourcePath}`
 * (e.g., `/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{parentResourcePath}/{resourceType}/{resourceName}`)
 * into a single `/{scope}` path parameter in the code model and ARM provider schema.
 *
 * This lets the management generator treat the entire extension target uniformly as
 * a single `ResourceIdentifier scope` parameter without needing runtime path parsing
 * or exposing redundant scope path parameters on `ArmClient` / `MockableArmClient`.
 */

import type { CodeModel, InputClient } from "./code-model-types.js";
import {
  ArmProviderSchema,
  ArmScopeInfo,
  RequestPath,
  ResourceScopeKind
} from "./resource-metadata.js";
import { traverseClient } from "./sdk-client-utils.js";

interface InputParameterLike {
  kind: string;
  name: string;
  serializedName: string;
  doc?: string;
  summary?: string;
  type: unknown;
  location?: string;
  isApiVersion: boolean;
  explode?: boolean;
  style?: string;
  allowReserved?: boolean;
  skipUrlEncoding?: boolean;
  optional: boolean;
  scope?: string;
  decorators: unknown[];
  readOnly: boolean;
  access?: string;
  crossLanguageDefinitionId: string;
  methodParameterSegments?: InputParameterLike[];
  isExactName?: boolean;
}

interface InputOperationLike {
  path: string;
  crossLanguageDefinitionId: string;
  parameters?: InputParameterLike[];
}

interface InputServiceMethodLike {
  crossLanguageDefinitionId: string;
  operation?: InputOperationLike;
  parameters?: InputParameterLike[];
}

interface ScopedMethodEntry {
  methodId: string;
  operationPath: RequestPath;
  scope: ArmScopeInfo;
}

function isVariableSegment(segment: string): boolean {
  return segment.startsWith("{") && segment.endsWith("}");
}

function hasParentResourcePathSuffix(scopePath: RequestPath): boolean {
  const segments = scopePath.segments;
  if (segments.length < 5) {
    return false;
  }
  return (
    segments[segments.length - 5].toLowerCase() === "providers" &&
    isVariableSegment(segments[segments.length - 3]) &&
    isVariableSegment(segments[segments.length - 1])
  );
}

function chooseScopeParameterName(
  remainingOpParams: InputParameterLike[],
  remainingMethodParams: InputParameterLike[]
): string {
  const usedNames = new Set<string>();
  for (const p of remainingOpParams) {
    usedNames.add(p.name);
    usedNames.add(p.serializedName);
  }
  for (const p of remainingMethodParams) {
    usedNames.add(p.name);
    usedNames.add(p.serializedName);
  }
  if (!usedNames.has("scope")) {
    return "scope";
  }
  if (!usedNames.has("resourceScope")) {
    return "resourceScope";
  }
  let index = 1;
  while (usedNames.has(`resourceScope${index}`)) {
    index++;
  }
  return `resourceScope${index}`;
}

export function collapseExtensionScopeParameters(
  codeModel: CodeModel,
  schema: ArmProviderSchema
): void {
  const methodsById = new Map<string, InputServiceMethodLike>();
  const allClients: InputClient[] = [];
  for (const client of codeModel.clients) {
    traverseClient(client, allClients);
  }
  for (const client of allClients) {
    for (const method of client.methods as unknown as InputServiceMethodLike[]) {
      methodsById.set(method.crossLanguageDefinitionId, method);
    }
  }

  const entries: ScopedMethodEntry[] = [...schema.nonResourceMethods];
  for (const resource of schema.resources) {
    for (const method of resource.metadata.methods) {
      entries.push(method);
    }
  }

  const rewrittenOperations = new Map<
    InputOperationLike,
    { scopeParamName: string; newPath: string }
  >();

  for (const entry of entries) {
    if (entry.scope.kind !== ResourceScopeKind.Extension) {
      continue;
    }

    const scopePath = entry.scope.scopeIdPattern;
    if (!hasParentResourcePathSuffix(scopePath)) {
      continue;
    }

    const method = methodsById.get(entry.methodId);
    const operation = method?.operation;
    if (!method || !operation?.path) {
      continue;
    }

    const existingRewrite = rewrittenOperations.get(operation);
    if (existingRewrite) {
      entry.operationPath = new RequestPath(existingRewrite.newPath);
      entry.scope = {
        kind: ResourceScopeKind.Extension,
        scopeIdPattern: new RequestPath(`/{${existingRewrite.scopeParamName}}`),
        scopeResourceType: undefined
      };
      continue;
    }

    const opPath = new RequestPath(operation.path);
    if (!scopePath.isPrefixOf(opPath)) {
      continue;
    }

    const scopeVarNames = new Set(
      scopePath.segments
        .filter(isVariableSegment)
        .map((segment) => segment.slice(1, -1))
    );

    const opParams = operation.parameters ?? [];
    const methodParams = method.parameters ?? [];

    const firstOpParamIndex = opParams.findIndex(
      (p) => p.kind === "path" && scopeVarNames.has(p.serializedName)
    );
    const firstMethodParamIndex = methodParams.findIndex(
      (p) => p.location === "Path" && scopeVarNames.has(p.serializedName)
    );

    const remainingOpParams = opParams.filter(
      (p) => !(p.kind === "path" && scopeVarNames.has(p.serializedName))
    );
    const remainingMethodParams = methodParams.filter(
      (p) => !(p.location === "Path" && scopeVarNames.has(p.serializedName))
    );

    const scopeParamName = chooseScopeParameterName(
      remainingOpParams,
      remainingMethodParams
    );

    const stringType = {
      kind: "string",
      name: "string",
      crossLanguageDefinitionId: "TypeSpec.string",
      decorators: []
    };
    const crossLanguageDefinitionId = `${operation.crossLanguageDefinitionId}.${scopeParamName}`;

    const scopeMethodParam: InputParameterLike = {
      kind: "method",
      name: scopeParamName,
      serializedName: scopeParamName,
      doc: "The fully qualified Azure Resource manager identifier of the resource.",
      type: stringType,
      location: "Path",
      isApiVersion: false,
      optional: false,
      scope: "Method",
      crossLanguageDefinitionId,
      readOnly: false,
      access: "public",
      decorators: [],
      isExactName: false
    };

    const scopeOpParam: InputParameterLike = {
      kind: "path",
      name: scopeParamName,
      serializedName: scopeParamName,
      doc: "The fully qualified Azure Resource manager identifier of the resource.",
      type: stringType,
      isApiVersion: false,
      explode: false,
      style: "simple",
      allowReserved: true,
      skipUrlEncoding: true,
      optional: false,
      scope: "Method",
      decorators: [],
      readOnly: false,
      crossLanguageDefinitionId,
      methodParameterSegments: [scopeMethodParam],
      isExactName: false
    };

    remainingOpParams.splice(
      firstOpParamIndex >= 0 ? firstOpParamIndex : 0,
      0,
      scopeOpParam
    );
    remainingMethodParams.splice(
      firstMethodParamIndex >= 0 ? firstMethodParamIndex : 0,
      0,
      scopeMethodParam
    );

    operation.parameters = remainingOpParams;
    method.parameters = remainingMethodParams;

    const suffixSegments = opPath.segments.slice(scopePath.segments.length);
    const newPath = `/${[`{${scopeParamName}}`, ...suffixSegments].join("/")}`;
    operation.path = newPath;

    rewrittenOperations.set(operation, { scopeParamName, newPath });

    entry.operationPath = new RequestPath(newPath);
    entry.scope = {
      kind: ResourceScopeKind.Extension,
      scopeIdPattern: new RequestPath(`/{${scopeParamName}}`),
      scopeResourceType: undefined
    };
  }
}
