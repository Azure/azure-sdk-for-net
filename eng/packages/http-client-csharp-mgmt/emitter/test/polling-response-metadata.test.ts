// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License. See License.txt in the project root for license information.

import { describe, expect, it } from "vitest";
import type {
  SdkHttpOperation,
  SdkMethod
} from "@azure-tools/typespec-client-generator-core";
import type { CSharpEmitterContext } from "../src/code-model-types.js";
import { createPollingOperationClassifier } from "../src/resource-polling-classifier.js";

describe("polling response metadata", () => {
  const context = { program: {} } as CSharpEmitterContext;
  const classify = createPollingOperationClassifier(context, new Set());
  const rawScalar = { kind: "Scalar", name: "string" };
  const rawLro = {
    logicalResult: rawScalar,
    envelopeResult: rawScalar,
    finalResult: rawScalar,
    finalEnvelopeResult: rawScalar
  };
  const method = (responses: unknown) =>
    ({
      kind: "basic",
      response: {},
      operation: {
        kind: "http",
        verb: "get",
        path: "/providers/Microsoft.Foo/operationStatuses/{operationId}",
        responses
      }
    }) as unknown as SdkMethod<SdkHttpOperation>;

  it.each([
    ["missing responses", undefined],
    ["no responses", []],
    ["missing status", [{ kind: "http" }]],
    [
      "missing 200 response body metadata",
      [{ kind: "http", statusCodes: 200 }]
    ],
    [
      "an unrepresented 200 response body",
      [
        {
          kind: "http",
          statusCodes: 200,
          __raw: { responses: [{ body: { type: { kind: "Model" } } }] }
        }
      ]
    ]
  ])("retains operations with %s", (_name, responses) => {
    expect(classify(method(responses))).toBe(false);
  });

  it("filters a known bodyless success", () => {
    expect(classify(method([{ kind: "http", statusCodes: 204 }]))).toBe(true);
    expect(
      classify(
        method([{ kind: "http", statusCodes: 200, __raw: { responses: [{}] } }])
      )
    ).toBe(true);
  });

  it("retains a stream whose item type is missing", () => {
    const stream = method([
      {
        kind: "http",
        statusCodes: 200,
        type: { kind: "bytes" },
        __raw: {
          responses: [{ body: { type: { kind: "Scalar", name: "string" } } }]
        },
        streamMetadata: {}
      }
    ]);
    expect(classify(stream)).toBe(false);
  });

  it("retains resource-valued stream items even if the response type is bytes", () => {
    const resource = {
      kind: "model",
      crossLanguageDefinitionId: "Test.Widget"
    };
    const stream = method([
      {
        kind: "http",
        statusCodes: 200,
        type: { kind: "bytes" },
        __raw: {
          responses: [{ body: { type: { kind: "Scalar", name: "string" } } }]
        },
        streamMetadata: { streamType: resource }
      }
    ]);
    const classifyResource = createPollingOperationClassifier(
      context,
      new Set(["Test.Widget"])
    );
    expect(classifyResource(stream)).toBe(false);
  });

  it("retains resource-valued paging items even if the SDK response type is missing", () => {
    const resource = {
      kind: "model",
      crossLanguageDefinitionId: "Test.Widget"
    };
    const paging = {
      ...method([
        {
          kind: "http",
          statusCodes: 200,
          type: { kind: "string" },
          __raw: {
            responses: [{ body: { type: { kind: "Scalar", name: "string" } } }]
          }
        }
      ]),
      kind: "paging",
      pagingMetadata: {
        pageItemsSegments: [
          {
            __raw: {
              kind: "ModelProperty",
              type: { kind: "Scalar", name: "string" }
            },
            type: { kind: "array", valueType: resource }
          }
        ]
      }
    } as unknown as SdkMethod<SdkHttpOperation>;
    const classifyResource = createPollingOperationClassifier(
      context,
      new Set(["Test.Widget"])
    );
    expect(classifyResource(paging)).toBe(false);
    const nonResourcePaging = {
      ...paging,
      pagingMetadata: {
        pageItemsSegments: [
          {
            __raw: {
              kind: "ModelProperty",
              type: { kind: "Scalar", name: "string" }
            },
            type: { kind: "array", valueType: { kind: "string" } }
          }
        ]
      }
    } as unknown as SdkMethod<SdkHttpOperation>;
    expect(classifyResource(nonResourcePaging)).toBe(true);
  });

  it("retains an LRO whose original final result is unknown", () => {
    const lro = {
      ...method([
        { kind: "http", statusCodes: 202, __raw: { responses: [{}] } }
      ]),
      kind: "lro",
      response: { type: { kind: "string" } },
      lroMetadata: {
        __raw: {
          ...rawLro,
          finalResult: { kind: "Intrinsic", name: "unknown" }
        },
        finalResult: { kind: "string" },
        finalResponse: {
          result: { kind: "string" },
          envelopeResult: { kind: "string" }
        }
      }
    } as unknown as SdkMethod<SdkHttpOperation>;
    expect(classify(lro)).toBe(false);
  });

  it("retains an LRO with incomplete final response metadata", () => {
    const lro = {
      ...method([
        { kind: "http", statusCodes: 202, __raw: { responses: [{}] } }
      ]),
      kind: "lro",
      response: { type: { kind: "string" } },
      lroMetadata: {
        __raw: rawLro,
        finalResult: { kind: "string" },
        finalResponse: {}
      }
    } as unknown as SdkMethod<SdkHttpOperation>;
    expect(classify(lro)).toBe(false);
  });

  it("retains an LRO with a resource-valued final envelope", () => {
    const resource = {
      kind: "model",
      crossLanguageDefinitionId: "Test.Widget"
    };
    const lro = {
      ...method([
        { kind: "http", statusCodes: 202, __raw: { responses: [{}] } }
      ]),
      kind: "lro",
      response: { type: { kind: "string" } },
      lroMetadata: {
        __raw: rawLro,
        finalResult: { kind: "string" },
        finalResponse: { result: { kind: "string" }, envelopeResult: resource }
      }
    } as unknown as SdkMethod<SdkHttpOperation>;
    const classifyResource = createPollingOperationClassifier(
      context,
      new Set(["Test.Widget"])
    );
    expect(classifyResource(lro)).toBe(false);
    const nonResourceLro = {
      ...lro,
      lroMetadata: {
        __raw: rawLro,
        finalResult: { kind: "string" },
        finalResponse: {
          result: { kind: "string" },
          envelopeResult: { kind: "string" }
        }
      }
    } as unknown as SdkMethod<SdkHttpOperation>;
    expect(classifyResource(nonResourceLro)).toBe(true);
  });
});
