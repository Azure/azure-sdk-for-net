// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License. See License.txt in the project root for license information.

import type {
  SdkHttpOperation,
  SdkMethod,
  SdkModelType,
  SdkPathParameter,
  SdkQueryParameter,
  SdkType
} from "@azure-tools/typespec-client-generator-core";
import {
  getEncode,
  getMaxItemsAsNumeric,
  getMaxLengthAsNumeric,
  getMaxValueAsNumeric,
  getMaxValueExclusiveAsNumeric,
  getMaxValueExclusiveForScalar,
  getMaxValueForScalar,
  getMinItemsAsNumeric,
  getMinLengthAsNumeric,
  getMinValueAsNumeric,
  getMinValueExclusiveAsNumeric,
  getMinValueExclusiveForScalar,
  getMinValueForScalar,
  getPattern,
  isNumericType,
  isStringType,
  Numeric,
  type Model,
  type ModelProperty,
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

interface PathSerialization {
  parameter: SdkPathParameter;
  operator: string;
  modifier: string;
}

/** Resolve an unambiguous single-variable URI-template expression for a path parameter. */
function getPathSerialization(
  method: SdkMethod<SdkHttpOperation>,
  segment: string
): PathSerialization | undefined {
  const parameter = getPathParameter(method, segment);
  if (!parameter || !method.operation.uriTemplate) return undefined;
  let found: PathSerialization | undefined;
  const pathTemplate = method.operation.uriTemplate.split("?", 1)[0];
  for (const match of pathTemplate.matchAll(/\{([^{}]+)\}/g)) {
    const expression = match[1];
    const operator = "+#./;?&".includes(expression[0]) ? expression[0] : "";
    if (operator === "?" || operator === "&") continue;
    const variables = expression.slice(operator.length).split(",");
    for (const variable of variables) {
      const modifierIndex = variable.search(/[:*]/);
      const name =
        modifierIndex < 0 ? variable : variable.slice(0, modifierIndex);
      if (name !== parameter.serializedName) continue;
      const modifier = modifierIndex < 0 ? "" : variable.slice(modifierIndex);
      if (
        found ||
        variables.length !== 1 ||
        (modifier !== "" && modifier !== "*" && !/^:\d+$/.test(modifier))
      )
        return undefined;
      found = { parameter, operator, modifier };
    }
  }
  return found;
}

function isSimpleFixedLiteral(
  serialization: PathSerialization,
  segment: string
): boolean {
  return (
    serialization.parameter.style === "simple" &&
    !serialization.parameter.explode &&
    !serialization.parameter.allowReserved &&
    serialization.operator === "" &&
    serialization.modifier === "" &&
    !isVariableSegment(segment) &&
    /^[A-Za-z0-9._~-]+$/.test(segment)
  );
}

/** Compare the raw template serialization before fixed-enum paths become literals. */
function hasCompatiblePathSerialization(
  candidateMethod: SdkMethod<SdkHttpOperation>,
  candidateRaw: string,
  candidateResolved: string,
  evidenceMethod: SdkMethod<SdkHttpOperation>,
  evidenceRaw: string,
  evidenceResolved: string
): boolean {
  const candidateVariable = isVariableSegment(candidateRaw);
  const evidenceVariable = isVariableSegment(evidenceRaw);
  if (!candidateVariable && !evidenceVariable) return true;
  const candidate = candidateVariable
    ? getPathSerialization(candidateMethod, candidateRaw)
    : undefined;
  const evidence = evidenceVariable
    ? getPathSerialization(evidenceMethod, evidenceRaw)
    : undefined;
  if ((candidateVariable && !candidate) || (evidenceVariable && !evidence))
    return false;
  if (candidate && evidence) {
    // Matrix expansion includes the parameter name in the wire path.
    return (
      candidate.parameter.style === evidence.parameter.style &&
      candidate.parameter.explode === evidence.parameter.explode &&
      candidate.parameter.allowReserved === evidence.parameter.allowReserved &&
      candidate.operator === evidence.operator &&
      candidate.modifier === evidence.modifier &&
      (candidate.operator !== ";" ||
        candidate.parameter.serializedName ===
          evidence.parameter.serializedName)
    );
  }
  return candidate
    ? isSimpleFixedLiteral(candidate, candidateResolved)
    : evidence
      ? isSimpleFixedLiteral(evidence, evidenceResolved)
      : false;
}

function hasNoStringConstraints(program: Program, target: Type): boolean {
  return (
    getPattern(program, target) === undefined &&
    getMinLengthAsNumeric(program, target) === undefined &&
    getMaxLengthAsNumeric(program, target) === undefined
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

/** Recover a numeric literal exactly when its source token is available. */
function getExactNumericLiteral(
  raw: ModelProperty | undefined,
  value: number
): Numeric | undefined {
  const node = raw?.node;
  const source =
    node &&
    "value" in node &&
    node.value &&
    typeof node.value === "object" &&
    "valueAsString" in node.value
      ? node.value.valueAsString
      : undefined;
  if (typeof source === "string") {
    try {
      return Numeric(source);
    } catch {
      return undefined;
    }
  }
  return Number.isSafeInteger(value) ? Numeric(String(value)) : undefined;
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
      candidateType.values.some((value) => typeof value.value === "number")) ||
    ((candidateType.kind === "constant" ||
      candidateType.kind === "enumvalue") &&
      typeof candidateType.value === "number");
  if (numericCandidate) {
    if (candidateType.kind === "constant" && evidenceType.kind === "constant") {
      const candidateValue =
        typeof candidateType.value === "number"
          ? getExactNumericLiteral(candidate.__raw, candidateType.value)
          : undefined;
      const evidenceValue =
        typeof evidenceType.value === "number"
          ? getExactNumericLiteral(evidence.__raw, evidenceType.value)
          : undefined;
      return (
        !!candidate.__raw &&
        !!evidence.__raw &&
        !!candidateValue &&
        !!evidenceValue &&
        candidateType.valueType.kind === evidenceType.valueType.kind &&
        candidateType.valueType.crossLanguageDefinitionId ===
          evidenceType.valueType.crossLanguageDefinitionId &&
        sameNumeric(candidateValue, evidenceValue) &&
        haveSameNumericBounds(program, candidate.__raw, evidence.__raw)
      );
    }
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
    sameNumeric(
      getMinLengthAsNumeric(program, candidate.__raw),
      getMinLengthAsNumeric(program, evidence.__raw)
    ) &&
    sameNumeric(
      getMaxLengthAsNumeric(program, candidate.__raw),
      getMaxLengthAsNumeric(program, evidence.__raw)
    ) &&
    haveSameNumericBounds(program, candidate.__raw, evidence.__raw)
  );
}

/** Return a fixed query from a route, or an empty string when there is none. */
function getFixedQuery(path: string): string {
  const queryIndex = path.indexOf("?");
  return queryIndex < 0 ? "" : path.slice(queryIndex + 1);
}

/** Collect fixed query parameters for conservative evidence comparison. */
function getFixedQueryParameters(
  method: SdkMethod<SdkHttpOperation>
): string[] | undefined {
  const result: string[] = [];
  for (const parameter of method.operation.parameters) {
    if (parameter.kind !== "query") continue;
    const type = parameter.type;
    if (type.kind === "constant") {
      let value: string | number | boolean = type.value;
      if (typeof value === "number") {
        const exactValue = getExactNumericLiteral(parameter.__raw, value);
        if (!exactValue) return undefined;
        value = exactValue.toString();
      }
      result.push(
        JSON.stringify([
          parameter.serializedName,
          parameter.optional,
          type.kind,
          type.valueType.kind,
          value
        ])
      );
    } else if (type.kind === "enumvalue") {
      if (typeof type.value === "number" && !Number.isSafeInteger(type.value))
        return undefined;
      result.push(
        JSON.stringify([
          parameter.serializedName,
          parameter.optional,
          type.kind,
          type.value,
          type.serializationOptions ?? null
        ])
      );
    } else if (type.kind === "enum" && type.isFixed) {
      if (
        type.values.some(
          (value) =>
            typeof value.value === "number" &&
            !Number.isSafeInteger(value.value)
        )
      )
        return undefined;
      const values = type.values
        .map((value) =>
          JSON.stringify([value.value, value.serializationOptions ?? null])
        )
        .sort();
      result.push(
        JSON.stringify([
          parameter.serializedName,
          parameter.optional,
          type.kind,
          type.valueType.kind,
          values
        ])
      );
    }
  }
  return result.sort();
}

/** Return a finite array-element domain, or null when it cannot be compared safely. */
function getFiniteQueryArrayDomain(
  parameter: SdkQueryParameter
): string | null | undefined {
  if (parameter.type.kind !== "array") return undefined;
  const element = parameter.type.valueType;
  if (element.kind === "constant") {
    if (
      typeof element.value === "number" &&
      !Number.isSafeInteger(element.value)
    )
      return null;
    return JSON.stringify([
      element.kind,
      element.valueType.kind,
      element.value
    ]);
  }
  if (element.kind === "enumvalue") {
    if (
      typeof element.value === "number" &&
      !Number.isSafeInteger(element.value)
    )
      return null;
    return JSON.stringify([
      element.kind,
      element.value,
      element.serializationOptions ?? null
    ]);
  }
  if (element.kind === "enum" && element.isFixed) {
    if (
      element.values.some(
        (value) =>
          typeof value.value === "number" && !Number.isSafeInteger(value.value)
      )
    )
      return null;
    const values = element.values
      .map((value) =>
        JSON.stringify([value.value, value.serializationOptions ?? null])
      )
      .sort();
    return JSON.stringify([element.kind, element.valueType.kind, values]);
  }
  return undefined;
}

/** Compare finite array domains only when both operations declare the same wire name. */
function haveCompatibleFiniteQueryArrays(
  candidate: SdkMethod<SdkHttpOperation>,
  evidence: SdkMethod<SdkHttpOperation>
): boolean {
  const evidenceQueries = new Map(
    evidence.operation.parameters
      .filter(
        (parameter): parameter is SdkQueryParameter =>
          parameter.kind === "query"
      )
      .map((parameter) => [parameter.serializedName, parameter])
  );
  for (const parameter of candidate.operation.parameters) {
    if (parameter.kind !== "query") continue;
    const other = evidenceQueries.get(parameter.serializedName);
    if (!other) continue;
    const candidateDomain = getFiniteQueryArrayDomain(parameter);
    const evidenceDomain = getFiniteQueryArrayDomain(other);
    if (candidateDomain === undefined && evidenceDomain === undefined) continue;
    if (
      candidateDomain == null ||
      evidenceDomain == null ||
      candidateDomain !== evidenceDomain ||
      parameter.optional !== other.optional ||
      parameter.collectionFormat !== other.collectionFormat ||
      parameter.explode !== other.explode ||
      parameter.encode !== other.encode
    )
      return false;
  }
  return true;
}

type QueryConstraintValues = (string | null)[];

/** Read exact string and numeric constraints without losing numeric precision. */
function getQueryConstraintValues(
  program: Program,
  target: Type
): QueryConstraintValues | undefined {
  // Date/time and other non-numeric bounds are not compared as numeric evidence.
  if (
    getMinValueForScalar(program, target) ||
    getMaxValueForScalar(program, target) ||
    getMinValueExclusiveForScalar(program, target) ||
    getMaxValueExclusiveForScalar(program, target)
  )
    return undefined;
  return [
    getPattern(program, target) ?? null,
    getMinItemsAsNumeric(program, target)?.toString() ?? null,
    getMaxItemsAsNumeric(program, target)?.toString() ?? null,
    getMinLengthAsNumeric(program, target)?.toString() ?? null,
    getMaxLengthAsNumeric(program, target)?.toString() ?? null,
    getMinValueAsNumeric(program, target)?.toString() ?? null,
    getMaxValueAsNumeric(program, target)?.toString() ?? null,
    getMinValueExclusiveAsNumeric(program, target)?.toString() ?? null,
    getMaxValueExclusiveAsNumeric(program, target)?.toString() ?? null
  ];
}

/** Collect constraints from a query scalar and its base scalars. */
function getQueryScalarConstraints(
  program: Program,
  scalar: Scalar
): QueryConstraintValues[] | undefined {
  const result: QueryConstraintValues[] = [];
  let current: Scalar | undefined = scalar;
  while (current) {
    const values = getQueryConstraintValues(program, current);
    if (!values) return undefined;
    result.push(values);
    current = current.baseScalar;
  }
  return result;
}

function hasScalarEncoding(program: Program, scalar: Scalar): boolean {
  let current: Scalar | undefined = scalar;
  while (current) {
    if (getEncode(program, current)) return true;
    current = current.baseScalar;
  }
  return false;
}

/** Whether a query union contains constraints or variants this check cannot compare. */
function hasUnsupportedQueryUnion(
  program: Program,
  type: Type,
  visited = new Set<Type>()
): boolean {
  if (type.kind === "Scalar") {
    const constraints = getQueryScalarConstraints(program, type);
    return (
      !constraints ||
      constraints.some((values) => values.some((value) => value !== null))
    );
  }
  if (
    type.kind === "String" ||
    type.kind === "Number" ||
    type.kind === "Boolean" ||
    type.kind === "EnumMember"
  )
    return false;
  if (type.kind === "Enum") {
    const constraints = getQueryConstraintValues(program, type);
    return (
      !constraints ||
      constraints.some((value) => value !== null) ||
      [...type.members.values()].some((member) => {
        const memberConstraints = getQueryConstraintValues(program, member);
        return (
          !memberConstraints ||
          memberConstraints.some((value) => value !== null)
        );
      })
    );
  }
  if (type.kind !== "Union" || visited.has(type)) return true;
  visited.add(type);
  const own = getQueryConstraintValues(program, type);
  const unsupported =
    !own ||
    own.some((value) => value !== null) ||
    [...type.variants.values()].some((variant) => {
      const variantConstraints = getQueryConstraintValues(program, variant);
      return (
        !variantConstraints ||
        variantConstraints.some((value) => value !== null) ||
        hasUnsupportedQueryUnion(program, variant.type, visited)
      );
    });
  visited.delete(type);
  return unsupported;
}

/**
 * Compare supported constrained query parameters exactly. Unknown metadata and
 * constrained union variants cannot safely provide resource evidence.
 */
function getConstrainedQueryParameters(
  method: SdkMethod<SdkHttpOperation>,
  program: Program
): string[] | undefined {
  const result: string[] = [];
  const seen = new Set<string>();
  for (const parameter of method.operation.parameters) {
    if (parameter.kind !== "query") continue;
    if (seen.has(parameter.serializedName)) return undefined;
    seen.add(parameter.serializedName);
    const type = parameter.type;
    // Fixed values have their own comparison above.
    if (
      type.kind === "constant" ||
      type.kind === "enumvalue" ||
      (type.kind === "enum" && type.isFixed)
    )
      continue;
    const raw = parameter.__raw;
    if (!raw) return undefined;
    const propertyConstraints = getQueryConstraintValues(program, raw);
    if (!propertyConstraints) return undefined;
    const propertyConstrained = propertyConstraints.some(
      (value) => value !== null
    );
    let typeConstraints: QueryConstraintValues[] = [];
    let scalarHasEncoding = false;
    let arrayValueType: SdkType | undefined;
    if (raw.type.kind === "Scalar") {
      const constraints = getQueryScalarConstraints(program, raw.type);
      if (!constraints) return undefined;
      typeConstraints = constraints;
      scalarHasEncoding = hasScalarEncoding(program, raw.type);
    } else if (
      type.kind === "array" &&
      raw.type.kind === "Model" &&
      raw.type.indexer
    ) {
      const arrayConstraints = getQueryConstraintValues(program, raw.type);
      if (!arrayConstraints) return undefined;
      const element = raw.type.indexer.value;
      if (element.kind === "Scalar") {
        const elementConstraints = getQueryScalarConstraints(program, element);
        if (!elementConstraints) return undefined;
        typeConstraints = [arrayConstraints, ...elementConstraints];
        scalarHasEncoding = hasScalarEncoding(program, element);
      } else if (element.kind === "Union") {
        if (hasUnsupportedQueryUnion(program, element)) return undefined;
        typeConstraints = [arrayConstraints];
      } else if (
        element.kind === "Enum" ||
        element.kind === "String" ||
        element.kind === "Number" ||
        element.kind === "Boolean" ||
        element.kind === "EnumMember"
      ) {
        const elementConstraints = getQueryConstraintValues(program, element);
        if (!elementConstraints) return undefined;
        typeConstraints = [arrayConstraints, elementConstraints];
      } else {
        return undefined;
      }
      arrayValueType = type.valueType;
    } else if (raw.type.kind === "Union") {
      // Constrained or unknown union branches require domain analysis beyond this check.
      if (hasUnsupportedQueryUnion(program, raw.type)) return undefined;
    } else if (propertyConstrained) {
      return undefined;
    }
    if (
      !propertyConstrained &&
      !typeConstraints.some((values) => values.some((value) => value !== null))
    )
      continue;
    if (
      getEncode(program, raw) ||
      scalarHasEncoding ||
      !("crossLanguageDefinitionId" in type)
    )
      return undefined;
    let arrayElementIdentity: unknown = null;
    if (arrayValueType) {
      if (!("crossLanguageDefinitionId" in arrayValueType)) return undefined;
      arrayElementIdentity = [
        arrayValueType.kind,
        arrayValueType.crossLanguageDefinitionId
      ];
    }
    result.push(
      JSON.stringify([
        parameter.serializedName,
        parameter.optional,
        type.kind,
        type.crossLanguageDefinitionId,
        parameter.collectionFormat ?? null,
        parameter.explode,
        parameter.encode ?? null,
        propertyConstraints,
        typeConstraints,
        arrayElementIdentity
      ])
    );
  }
  return result.sort();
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
  const candidateQuery = getFixedQueryParameters(candidateMethod);
  const evidenceQuery = getFixedQueryParameters(evidence.method);
  if (
    !candidateQuery ||
    !evidenceQuery ||
    candidateQuery.length !== evidenceQuery.length ||
    candidateQuery.some((value, index) => value !== evidenceQuery[index])
  )
    return false;
  if (!haveCompatibleFiniteQueryArrays(candidateMethod, evidence.method))
    return false;
  const candidateConstraints = getConstrainedQueryParameters(
    candidateMethod,
    program
  );
  const evidenceConstraints = getConstrainedQueryParameters(
    evidence.method,
    program
  );
  if (
    !candidateConstraints ||
    !evidenceConstraints ||
    candidateConstraints.length !== evidenceConstraints.length ||
    candidateConstraints.some(
      (value, index) => value !== evidenceConstraints[index]
    )
  )
    return false;
  const evidenceRaw = new RequestPath(
    evidence.method.operation.path.split("?", 1)[0]
  );
  // Fixed enum values containing slashes can change or obscure segment
  // boundaries when the canonical RequestPath is rebuilt. Such paths are
  // not safe to compare as corresponding URI-template segments.
  if (
    candidateRaw.length !== candidate.length ||
    evidenceRaw.length !== evidence.path.length ||
    candidate.path !== `/${candidate.segments.join("/")}` ||
    evidence.path.path !== `/${evidence.path.segments.join("/")}`
  )
    return false;
  for (let i = 0; i < candidate.length; i++) {
    const left = candidate.segments[i];
    const right = evidence.path.segments[i];
    if (
      !hasCompatiblePathSerialization(
        candidateMethod,
        candidateRaw.segments[i],
        left,
        evidence.method,
        evidenceRaw.segments[i],
        right
      )
    )
      return false;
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
