// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License. See License.txt in the project root for license information.

import type {
  SdkHttpOperation,
  SdkMethod,
  SdkModelType,
  SdkPathParameter
} from "@azure-tools/typespec-client-generator-core";
import {
  getMaxLength,
  getMaxValueAsNumeric,
  getMaxValueExclusiveAsNumeric,
  getMinLength,
  getMinValueAsNumeric,
  getMinValueExclusiveAsNumeric,
  getPattern,
  isNumericType,
  isStringType,
  type Model,
  type Numeric,
  type Program,
  type Scalar,
  type Type
} from "@typespec/compiler";
import {
  getParentResource,
  getResourceTypeKey,
  getSegment
} from "@typespec/rest";
import type { CSharpEmitterContext } from "./code-model-types.js";
import { isProviderPollingOperation } from "./polling-operations.js";
import {
  getVariableSegmentName,
  isResourceInstancePath,
  isVariableSegment,
  RequestPath,
  resolveFixedEnumNameSegments
} from "./resource-metadata.js";
import {
  armResourceInternal,
  armResourceWithParameter,
  customAzureResource
} from "./sdk-context-options.js";

interface PathEvidence {
  path: RequestPath;
  method: SdkMethod<SdkHttpOperation>;
}

function getPathParameter(
  method: SdkMethod<SdkHttpOperation>,
  segment: string
): SdkPathParameter | undefined {
  return method.operation.parameters.find(
    (parameter): parameter is SdkPathParameter =>
      parameter.kind === "path" &&
      parameter.serializedName === getVariableSegmentName(segment)
  );
}

function hasNoStringConstraints(program: Program, target: Type): boolean {
  return (
    getPattern(program, target) === undefined &&
    getMinLength(program, target) === undefined &&
    getMaxLength(program, target) === undefined
  );
}

function isUnconstrainedStringScalar(
  program: Program,
  scalar: Scalar
): boolean {
  let current: Scalar | undefined = scalar;
  let root = scalar;
  while (current) {
    if (!hasNoStringConstraints(program, current)) return false;
    root = current;
    current = current.baseScalar;
  }
  return root.name === "string" && root.namespace?.name === "TypeSpec";
}

function isUnconstrainedString(
  parameter: SdkPathParameter | undefined,
  program: Program
): boolean {
  if (
    !parameter ||
    parameter.type.kind !== "string" ||
    !parameter.__raw ||
    !hasNoStringConstraints(program, parameter.__raw)
  )
    return false;
  const type = parameter.__raw.type;
  return type.kind === "Scalar" && isUnconstrainedStringScalar(program, type);
}

function isUnconstrainedStringUnion(
  parameter: SdkPathParameter,
  program: Program
): boolean {
  if (!parameter.__raw || !hasNoStringConstraints(program, parameter.__raw))
    return false;
  const type = parameter.__raw.type;
  return (
    type.kind === "Union" &&
    [...type.variants.values()].some(
      (variant) =>
        variant.type.kind === "Scalar" &&
        isUnconstrainedStringScalar(program, variant.type)
    )
  );
}

function isStringOnlyType(
  program: Program,
  type: Type,
  visited = new Set<Type>()
): boolean {
  if (type.kind === "String") return true;
  if (type.kind === "Scalar") return isStringType(program, type);
  if (type.kind !== "Union" || visited.has(type)) return false;
  visited.add(type);
  const result = [...type.variants.values()].every((variant) =>
    isStringOnlyType(program, variant.type, visited)
  );
  visited.delete(type);
  return result;
}

function sameNumeric(
  left: Numeric | undefined,
  right: Numeric | undefined
): boolean {
  return left === undefined
    ? right === undefined
    : right !== undefined && !left.lt(right) && !left.gt(right);
}

function haveSameNumericBounds(
  program: Program,
  left: Type,
  right: Type
): boolean {
  return (
    sameNumeric(
      getMinValueAsNumeric(program, left),
      getMinValueAsNumeric(program, right)
    ) &&
    sameNumeric(
      getMaxValueAsNumeric(program, left),
      getMaxValueAsNumeric(program, right)
    ) &&
    sameNumeric(
      getMinValueExclusiveAsNumeric(program, left),
      getMinValueExclusiveAsNumeric(program, right)
    ) &&
    sameNumeric(
      getMaxValueExclusiveAsNumeric(program, left),
      getMaxValueExclusiveAsNumeric(program, right)
    )
  );
}

function areVariableDomainsCompatible(
  candidate: SdkPathParameter | undefined,
  evidence: SdkPathParameter | undefined,
  program: Program
): boolean {
  if (!candidate || !evidence) return false;
  const candidateType = candidate.type;
  const evidenceType = evidence.type;
  // Union domains containing numeric or unknown variants cannot establish the
  // agreed same-type numeric boundary from string evidence.
  if (
    candidateType.kind === "union" &&
    (!candidate.__raw || !isStringOnlyType(program, candidate.__raw.type))
  )
    return false;
  const numericCandidate =
    (candidate.__raw && isNumericType(program, candidate.__raw.type)) ||
    (candidateType.kind === "enum" &&
      candidateType.values.some((value) => typeof value.value === "number"));
  if (numericCandidate) {
    if (
      !candidate.__raw ||
      !evidence.__raw ||
      candidateType.kind !== evidenceType.kind ||
      !("crossLanguageDefinitionId" in candidateType) ||
      !("crossLanguageDefinitionId" in evidenceType) ||
      candidateType.crossLanguageDefinitionId !==
        evidenceType.crossLanguageDefinitionId
    )
      return false;
    if (
      candidateType.kind === "enum" &&
      evidenceType.kind === "enum" &&
      candidateType.isFixed
    ) {
      if (!evidenceType.isFixed) return false;
      const values = new Set(evidenceType.values.map((value) => value.value));
      if (!candidateType.values.every((value) => values.has(value.value)))
        return false;
    }
    return haveSameNumericBounds(program, candidate.__raw, evidence.__raw);
  }
  if (candidateType.kind === "enum" && candidateType.isFixed) {
    if (evidenceType.kind === "enum" && evidenceType.isFixed) {
      const values = new Set(evidenceType.values.map((value) => value.value));
      return candidateType.values.every((value) => values.has(value.value));
    }
    if (evidenceType.kind === "string")
      return isUnconstrainedString(evidence, program);
    if (
      evidenceType.kind === "union" ||
      (evidenceType.kind === "enum" && !evidenceType.isFixed)
    )
      return isUnconstrainedStringUnion(evidence, program);
    return false;
  }
  if (evidenceType.kind === "enum" && evidenceType.isFixed) return false;
  if (
    (candidateType.kind === "string" || candidateType.kind === "union") &&
    (evidenceType.kind === "union" ||
      (evidenceType.kind === "enum" && !evidenceType.isFixed))
  )
    return isUnconstrainedStringUnion(evidence, program);
  if (isUnconstrainedString(evidence, program)) return true;
  if (
    !candidate.__raw ||
    !evidence.__raw ||
    !("crossLanguageDefinitionId" in candidateType) ||
    !("crossLanguageDefinitionId" in evidenceType)
  )
    return false;
  return (
    candidateType.crossLanguageDefinitionId ===
      evidenceType.crossLanguageDefinitionId &&
    getPattern(program, candidate.__raw) ===
      getPattern(program, evidence.__raw) &&
    getMinLength(program, candidate.__raw) ===
      getMinLength(program, evidence.__raw) &&
    getMaxLength(program, candidate.__raw) ===
      getMaxLength(program, evidence.__raw) &&
    haveSameNumericBounds(program, candidate.__raw, evidence.__raw)
  );
}

/** Return a fixed query from a route, or an empty string when there is none. */
function getFixedQuery(path: string): string {
  const queryIndex = path.indexOf("?");
  return queryIndex < 0 ? "" : path.slice(queryIndex + 1);
}

/** Match a candidate path only when each variable domain is covered by the evidence. */
function isCompatiblePrefix(
  candidateRaw: RequestPath,
  candidate: RequestPath,
  candidateMethod: SdkMethod<SdkHttpOperation>,
  evidence: PathEvidence,
  program: Program
): boolean {
  if (
    candidate.length > evidence.path.length ||
    getFixedQuery(candidateMethod.operation.path) !==
      getFixedQuery(evidence.method.operation.path)
  )
    return false;
  for (let i = 0; i < candidate.length; i++) {
    const left = candidate.segments[i];
    const right = evidence.path.segments[i];
    if (isVariableSegment(left) && isVariableSegment(right)) {
      if (
        !areVariableDomainsCompatible(
          getPathParameter(candidateMethod, left),
          getPathParameter(evidence.method, right),
          program
        )
      )
        return false;
      continue;
    }
    if (left.toLowerCase() === right.toLowerCase()) continue;
    if (
      !isVariableSegment(candidateRaw.segments[i]) ||
      isVariableSegment(left) ||
      !isVariableSegment(right)
    )
      return false;
    if (
      !areVariableDomainsCompatible(
        getPathParameter(candidateMethod, candidateRaw.segments[i]),
        getPathParameter(evidence.method, right),
        program
      )
    )
      return false;
  }
  return true;
}

interface ResourceModelLike {
  crossLanguageDefinitionId: string;
  decorators?: readonly { name: string }[];
  baseModel?: ResourceModelLike;
}

/** Collect resource model IDs using the same annotations for SDK and input models. */
export function collectResourceModelIds(
  models: readonly ResourceModelLike[]
): Set<string> {
  const ids = new Set<string>();
  for (const model of models) {
    if (
      model.decorators?.some(
        (d) =>
          d.name === armResourceInternal || d.name === armResourceWithParameter
      )
    ) {
      ids.add(model.crossLanguageDefinitionId);
      continue;
    }
    let current: ResourceModelLike | undefined = model;
    while (current) {
      if (current.decorators?.some((d) => d.name === customAzureResource)) {
        ids.add(model.crossLanguageDefinitionId);
        break;
      }
      current = current.baseModel;
    }
  }
  return ids;
}

/** Return the direct response model of a non-paging method. */
export function getDirectResponseModelId(
  method: SdkMethod<SdkHttpOperation>
): string | undefined {
  if (method.kind === "paging" || method.kind === "lropaging") return undefined;
  const type = method.response?.type;
  return type?.kind === "model" ? type.crossLanguageDefinitionId : undefined;
}

/** Build one polling predicate shared by both resource-detection modes. */
export function createPollingOperationClassifier(
  sdkContext: CSharpEmitterContext,
  serviceMethods: ReadonlyMap<string, SdkMethod<SdkHttpOperation>>,
  resourceModelIds: ReadonlySet<string>
): (method: SdkMethod<SdkHttpOperation> | undefined) => boolean {
  const program = sdkContext.program;
  const models = new Map<string, SdkModelType>(
    sdkContext.sdkPackage.models.map((model) => [
      model.crossLanguageDefinitionId,
      model
    ])
  );
  const resourceIdByRawModel = new Map<Model, string>();
  for (const id of resourceModelIds) {
    const raw = models.get(id)?.__raw;
    if (raw?.kind === "Model") resourceIdByRawModel.set(raw, id);
  }

  // A polling GET may return a resource model. Independent path and resource
  // metadata are needed before treating such a GET as a resource read.
  const childReadPathsByParent = new Map<string, PathEvidence[]>();
  const resourceReadPaths: PathEvidence[] = [];
  const lifecycleEvidencePaths: PathEvidence[] = [];
  for (const method of serviceMethods.values()) {
    const operation = method.operation;
    if (!operation || operation.kind !== "http") continue;
    const rawPath = new RequestPath(operation.path.split("?", 1)[0]);
    const path = resolveFixedEnumNameSegments(method, rawPath);
    const evidence = { path, method };
    if (["put", "patch", "delete", "head"].includes(operation.verb)) {
      lifecycleEvidencePaths.push(evidence);
    }
    if (operation.verb !== "get") continue;
    const childId = getDirectResponseModelId(method);
    if (!childId || !resourceModelIds.has(childId)) continue;
    const child = models.get(childId)?.__raw;
    if (
      !child ||
      child.kind !== "Model" ||
      !isResourceInstancePath(method, rawPath)
    )
      continue;
    resourceReadPaths.push(evidence);
    const parent = getParentResource(program, child);
    const parentId = parent && resourceIdByRawModel.get(parent);
    if (!parentId) continue;
    const paths = childReadPathsByParent.get(parentId) ?? [];
    paths.push(evidence);
    childReadPathsByParent.set(parentId, paths);
  }

  return (method) => {
    if (!isProviderPollingOperation(method, program)) return false;
    const modelId = method && getDirectResponseModelId(method);
    const rawModel =
      modelId && resourceModelIds.has(modelId)
        ? models.get(modelId)?.__raw
        : undefined;
    if (!rawModel || rawModel.kind !== "Model") return true;

    const candidateRaw = new RequestPath(
      method!.operation.path.split("?", 1)[0]
    );
    const candidatePath = resolveFixedEnumNameSegments(method!, candidateRaw);
    const key = getResourceTypeKey(program, rawModel);
    const segment = key && getSegment(program, key.keyProperty);
    const matchesResourceSegment =
      segment !== undefined &&
      segment.toLowerCase() ===
        candidatePath.segments[candidatePath.length - 2]?.toLowerCase();
    const hasLifecycleEvidence = lifecycleEvidencePaths.some(
      (evidence) =>
        evidence.path.length === candidatePath.length &&
        isCompatiblePrefix(
          candidateRaw,
          candidatePath,
          method!,
          evidence,
          program
        )
    );
    const hasChild =
      modelId &&
      childReadPathsByParent
        .get(modelId)
        ?.some(
          (evidence) =>
            evidence.path.length > candidatePath.length &&
            isCompatiblePrefix(
              candidateRaw,
              candidatePath,
              method!,
              evidence,
              program
            )
        );
    // The path-driven detector can infer parentage without @parentResource.
    // Only structurally valid resource-instance GETs can support that inference.
    const hasInferredChild = resourceReadPaths.some(
      (evidence) =>
        evidence.path.length > candidatePath.length &&
        isCompatiblePrefix(
          candidateRaw,
          candidatePath,
          method!,
          evidence,
          program
        )
    );
    return (
      !matchesResourceSegment &&
      !hasLifecycleEvidence &&
      !hasChild &&
      !hasInferredChild
    );
  };
}
