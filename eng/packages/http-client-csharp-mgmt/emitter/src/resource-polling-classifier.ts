// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License. See License.txt in the project root for license information.

import type {
  SdkHttpOperation,
  SdkMethod,
  SdkType
} from "@azure-tools/typespec-client-generator-core";
import {
  isAzureResource,
  isCustomAzureResource
} from "@azure-tools/typespec-azure-resource-manager";
import {
  getDiscriminator,
  type Model,
  type Program,
  type Type
} from "@typespec/compiler";
import type { CSharpEmitterContext } from "./code-model-types.js";
import { isProviderPollingOperation } from "./polling-operations.js";
import {
  armResourceInternal,
  armResourceWithParameter,
  customAzureResource
} from "./sdk-context-options.js";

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
        (decorator) =>
          decorator.name === armResourceInternal ||
          decorator.name === armResourceWithParameter
      )
    ) {
      ids.add(model.crossLanguageDefinitionId);
      continue;
    }
    let current: ResourceModelLike | undefined = model;
    while (current) {
      if (
        current.decorators?.some(
          (decorator) => decorator.name === customAzureResource
        )
      ) {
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

type ResponseKind = "resource" | "non-resource" | "unknown";

/** Classify a response without looking through arbitrary model properties. */
function classifyResponseType(
  type: SdkType,
  program: Program,
  resourceModelIds: ReadonlySet<string>,
  visited: Set<SdkType> = new Set()
): ResponseKind {
  if (visited.has(type)) return "unknown";
  visited.add(type);
  switch (type.kind) {
    case "model": {
      if (
        resourceModelIds.has(type.crossLanguageDefinitionId) ||
        collectResourceModelIds([type]).has(type.crossLanguageDefinitionId)
      ) {
        return "resource";
      }
      const raw = type.__raw;
      if (!raw || raw.kind !== "Model") return "unknown";
      const seen = new Set<Model>();
      let model: Model | undefined = raw;
      while (model && !seen.has(model)) {
        if (isAzureResource(program, model)) return "resource";
        seen.add(model);
        model = model.baseModel;
      }
      if (model) return "unknown";
      const variants: SdkType[] = [
        ...Object.values(type.discriminatedSubtypes ?? {})
      ];
      const seenBases = new Set<typeof type>();
      let current: typeof type | undefined = type;
      while (current && !seenBases.has(current)) {
        seenBases.add(current);
        if (current.additionalProperties)
          variants.push(current.additionalProperties);
        current = current.baseModel;
      }
      if (current) return "unknown";
      return variants.length === 0
        ? "non-resource"
        : classifyResponseTypes(variants, program, resourceModelIds, visited);
    }
    case "array":
    case "dict":
      return classifyResponseType(
        type.valueType,
        program,
        resourceModelIds,
        visited
      );
    case "nullable":
      return classifyResponseType(
        type.type,
        program,
        resourceModelIds,
        visited
      );
    case "union":
    case "tuple": {
      const variants =
        type.kind === "union" ? type.variantTypes : type.valueTypes;
      return classifyResponseTypes(
        variants,
        program,
        resourceModelIds,
        visited
      );
    }
    case "unknown":
      return "unknown";
    default:
      return "non-resource";
  }
}

function classifyResponseTypes(
  types: readonly SdkType[],
  program: Program,
  resourceModelIds: ReadonlySet<string>,
  visited: Set<SdkType>
): ResponseKind {
  if (types.length === 0) return "unknown";
  let result: ResponseKind = "non-resource";
  for (const type of types) {
    const kind = classifyResponseType(
      type,
      program,
      resourceModelIds,
      new Set(visited)
    );
    if (kind === "resource") return kind;
    if (kind === "unknown") result = kind;
  }
  return result;
}

function isKnownBodylessResponse(
  response: SdkHttpOperation["responses"][number]
): boolean {
  const alternatives = response.__raw?.responses;
  if (!Array.isArray(alternatives) || alternatives.length === 0) {
    return response.statusCodes === 204 || response.statusCodes === 205;
  }
  return alternatives.every((alternative) => {
    if (!alternative) return false;
    const body = alternative.body;
    return (
      !body ||
      (body.type?.kind === "Intrinsic" &&
        (body.type.name === "void" || body.type.name === "never"))
    );
  });
}

/** Check raw collection values before SDK alternate types can obscure them. */
function isKnownNonResourceRawType(
  type: Type,
  program: Program,
  seen: Set<Type>
): boolean {
  if (seen.has(type)) return false;
  seen.add(type);
  if (type.kind === "Model") {
    if (isAzureResource(program, type) || isCustomAzureResource(program, type))
      return false;
    if (getDiscriminator(program, type) && type.derivedModels.length > 0)
      return false;
    return (
      (!type.indexer ||
        isKnownNonResourceRawType(
          type.indexer.value,
          program,
          new Set(seen)
        )) &&
      (!type.baseModel ||
        isKnownNonResourceRawType(type.baseModel, program, new Set(seen)))
    );
  }
  if (type.kind === "Intrinsic") return type.name !== "unknown";
  return [
    "Scalar",
    "Enum",
    "EnumMember",
    "String",
    "Number",
    "Boolean",
    "StringTemplate"
  ].includes(type.kind);
}

/** Avoid filtering when SDK conversion obscures a potentially resource-valued body. */
function isResponseRepresented(
  response: SdkHttpOperation["responses"][number],
  program: Program
): boolean {
  if (!response.type) return isKnownBodylessResponse(response);
  const alternatives = response.__raw?.responses;
  if (!Array.isArray(alternatives) || alternatives.length === 0) return false;
  const bodies = alternatives
    .map((alternative) => alternative?.body)
    .filter((body) => body !== undefined);
  // SDK stream conversion may collapse multiple same-status body alternatives.
  if (bodies.length !== 1) return false;
  const raw = bodies[0].type;
  if (raw.kind === "Model" && response.type.__raw !== raw) return false;
  return isKnownNonResourceRawType(raw, program, new Set());
}

function isSuccessfulResponse(status: unknown): boolean | undefined {
  if (typeof status === "number" && Number.isInteger(status)) {
    return status >= 200 && status < 300;
  }
  if (
    status &&
    typeof status === "object" &&
    "start" in status &&
    "end" in status &&
    typeof status.start === "number" &&
    typeof status.end === "number" &&
    Number.isInteger(status.start) &&
    Number.isInteger(status.end) &&
    status.start <= status.end
  ) {
    return status.start <= 299 && status.end >= 200;
  }
  return undefined;
}

/** Build one polling predicate shared by both resource-detection modes. */
export function createPollingOperationClassifier(
  sdkContext: CSharpEmitterContext,
  resourceModelIds: ReadonlySet<string>
): (method: SdkMethod<SdkHttpOperation> | undefined) => boolean {
  return (method) => {
    if (!method || !isProviderPollingOperation(method, sdkContext.program))
      return false;

    // Missing response information is not proof that the operation is non-resource.
    const responses = method.operation.responses;
    if (!Array.isArray(responses) || responses.length === 0) return false;
    const statuses = responses.map((response) =>
      response?.kind === "http"
        ? isSuccessfulResponse(response.statusCodes)
        : undefined
    );
    if (statuses.includes(undefined)) return false;
    const successes = responses.filter((_response, index) => statuses[index]);
    if (successes.length === 0) return false;
    // A stream can wrap resource payloads not represented by its byte response type.
    if (
      method.response?.streamMetadata ||
      method.response?.sseMetadata ||
      successes.some(
        (response) => response.streamMetadata || response.sseMetadata
      )
    )
      return false;
    if (
      successes.some(
        (response) => !isResponseRepresented(response, sdkContext.program)
      )
    )
      return false;
    const responseTypes: SdkType[] = successes.flatMap((response) =>
      response.type ? [response.type] : []
    );
    if (method.response?.type) responseTypes.push(method.response.type);
    if (method.kind === "paging" || method.kind === "lropaging") {
      const items = method.pagingMetadata?.pageItemsSegments?.at(-1);
      const raw = items?.__raw;
      if (
        !items ||
        raw?.kind !== "ModelProperty" ||
        !isKnownNonResourceRawType(raw.type, sdkContext.program, new Set())
      )
        return false;
      responseTypes.push(items.type);
    }
    if (method.kind === "lro" || method.kind === "lropaging") {
      if (!method.lroMetadata) return false;
      const raw = method.lroMetadata.__raw;
      if (!raw?.logicalResult || !raw.envelopeResult) return false;
      for (const result of [
        raw.logicalResult,
        raw.envelopeResult,
        raw.finalResult,
        raw.finalEnvelopeResult
      ]) {
        if (
          result &&
          result !== "void" &&
          !isKnownNonResourceRawType(result, sdkContext.program, new Set())
        )
          return false;
      }
      const finalResult = method.lroMetadata.finalResult;
      if (finalResult && finalResult !== "void")
        responseTypes.push(finalResult);
      const envelope = method.lroMetadata.finalEnvelopeResult;
      if (envelope && envelope !== "void") responseTypes.push(envelope);
      if (method.lroMetadata.finalResponse) {
        const { result, envelopeResult } = method.lroMetadata.finalResponse;
        if (!result || !envelopeResult) return false;
        responseTypes.push(result, envelopeResult);
      }
      if (
        !finalResult &&
        !method.response?.type &&
        !method.lroMetadata.finalResponse
      )
        return false;
    }
    return responseTypes.every(
      (type) =>
        classifyResponseType(type, sdkContext.program, resourceModelIds) ===
        "non-resource"
    );
  };
}
