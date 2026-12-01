// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License. See License.txt in the project root for license information.

import { describe, it } from "vitest";
import { ok, strictEqual } from "assert";
import { createModel } from "@typespec/http-client-csharp";
import {
  createCSharpSdkContext,
  createEmitterContext,
  createEmitterTestHost,
  typeSpecCompile
} from "./test-util.js";
import { buildArmProviderSchema } from "../src/resource-detection.js";
import { resolveArmResources } from "../src/resolve-arm-resources-converter.js";
import { getAllSdkClients } from "../src/sdk-client-utils.js";

describe("constrained query evidence", () => {
  const cases = [
    {
      name: "unconstrained extra query",
      candidate: "",
      evidence: "@query kind: string,",
      preserve: true
    },
    {
      name: "unconstrained array query",
      candidate: "",
      evidence: "@query kind: string[],",
      preserve: true
    },
    {
      name: "unconstrained enum array query",
      candidate: "",
      evidence: "@query kind: QueryKind[],",
      preserve: true
    },
    {
      name: "matching closed enum query arrays",
      candidate: "@query kind: QueryKind[],",
      evidence: "@query kind: QueryKind[],",
      preserve: true
    },
    {
      name: "disjoint closed enum query arrays",
      candidate: "@query kind: QueryKind[],",
      evidence: "@query kind: OtherQueryKind[],",
      preserve: false
    },
    {
      name: "closed enum versus open string query arrays",
      candidate: "@query kind: QueryKind[],",
      evidence: "@query kind: string[],",
      preserve: false
    },
    {
      name: "open string versus closed enum query arrays",
      candidate: "@query kind: string[],",
      evidence: "@query kind: QueryKind[],",
      preserve: false
    },
    {
      name: "unconstrained literal array query",
      candidate: "",
      evidence: '@query kind: "a"[],',
      preserve: true
    },
    {
      name: "matching literal query arrays",
      candidate: '@query kind: "a"[],',
      evidence: '@query kind: "a"[],',
      preserve: true
    },
    {
      name: "disjoint literal query arrays",
      candidate: '@query kind: "a"[],',
      evidence: '@query kind: "b"[],',
      preserve: false
    },
    {
      name: "unconstrained union with enum query",
      candidate: "",
      evidence: "@query kind: EnumOrString,",
      preserve: true
    },
    {
      name: "unconstrained union array query",
      candidate: "",
      evidence: "@query kind: OpenKind[],",
      preserve: true
    },
    {
      name: "unconstrained encoded scalar type query",
      candidate: "",
      evidence: "@query time: EncodedTime,",
      preserve: true
    },
    {
      name: "different array lengths",
      candidate: "@minItems(1) @query kind: string[],",
      evidence: "@minItems(2) @query kind: string[],",
      preserve: false
    },
    {
      name: "matching constrained array elements",
      candidate: "@query kind: PollName[],",
      evidence: "@query kind: PollName[],",
      preserve: true
    },
    {
      name: "conflicting constrained array elements",
      candidate: "@query kind: PollName[],",
      evidence: "@query kind: ResourceName[],",
      preserve: false
    },
    {
      name: "unconstrained numeric union query",
      candidate: "",
      evidence: "@query kind: NumericKind,",
      preserve: true
    },
    {
      name: "different wire names",
      candidate: '@pattern("^poll$") @query kind: string,',
      evidence: '@pattern("^poll$") @query("otherKind") kind: string,',
      preserve: false
    },
    {
      name: "different optionality",
      candidate: '@pattern("^poll$") @query kind: string,',
      evidence: '@pattern("^poll$") @query kind?: string,',
      preserve: false
    },
    {
      name: "same string lengths",
      candidate: "@minLength(1) @maxLength(4) @query kind: string,",
      evidence: "@minLength(1) @maxLength(4) @query kind: string,",
      preserve: true
    },
    {
      name: "different string lengths",
      candidate: "@minLength(1) @maxLength(4) @query kind: string,",
      evidence: "@minLength(1) @maxLength(5) @query kind: string,",
      preserve: false
    },
    {
      name: "same numeric bounds",
      candidate: "@minValue(-1) @maxValueExclusive(5) @query kind: int32,",
      evidence: "@minValue(-1) @maxValueExclusive(5) @query kind: int32,",
      preserve: true
    },
    {
      name: "different numeric bounds",
      candidate: "@minValue(-1) @maxValueExclusive(5) @query kind: int32,",
      evidence: "@minValue(1) @maxValueExclusive(5) @query kind: int32,",
      preserve: false
    },
    {
      name: "unconstrained encoded query",
      candidate: "",
      evidence: '@encode("rfc3339") @query time: utcDateTime,',
      preserve: true
    },
    {
      name: "same constrained union property",
      candidate: '@pattern("^poll$") @query kind: OpenKind,',
      evidence: '@pattern("^poll$") @query kind: OpenKind,',
      preserve: true
    },
    {
      name: "constrained union branch",
      candidate: "@query kind: RestrictedKind,",
      evidence: "@query kind: RestrictedKind,",
      preserve: false
    },
    {
      name: "matching child evidence",
      candidate: '@pattern("^poll$") @query kind: string,',
      evidence: '@pattern("^poll$") @query kind: string,',
      preserve: true,
      child: true
    },
    {
      name: "conflicting child evidence",
      candidate: '@pattern("^poll$") @query kind: string,',
      evidence: '@pattern("^resource$") @query kind: string,',
      preserve: false,
      child: true
    }
  ];

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    for (const testCase of cases) {
      it(`${testCase.name} (${detection})`, async () => {
        const runner = await createEmitterTestHost();
        const program = await typeSpecCompile(
          `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
@subscriptionResource
model WidgetDetail is ProxyResource<WidgetDetailProperties> { ...ResourceNameParameter<WidgetDetail>; }
model WidgetDetailProperties { value?: string; }
@pattern("^poll$") scalar PollName extends string;
@pattern("^resource$") scalar ResourceName extends string;
@encode("rfc3339") scalar EncodedTime extends utcDateTime;
enum QueryKind { first: "first", second: "second" }
enum OtherQueryKind { third: "third", fourth: "fourth" }
union OpenKind { string, other: "other" }
union RestrictedKind { PollName, other: "other" }
union NumericKind { int32, float64 }
union EnumOrString { QueryKind, string }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, ${testCase.candidate}): ArmResponse<Widget> | ErrorResponse;
  ${
    testCase.child
      ? `@get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}/widgetDetails/{detailName}")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @path detailName: string, ${testCase.evidence}): ArmResponse<WidgetDetail> | ErrorResponse;`
      : `@put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, ${testCase.evidence} @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;`
  }
}
`,
          runner
        );
        const sdkContext = await createCSharpSdkContext(
          createEmitterContext(program)
        );
        const methods = getAllSdkClients(sdkContext).flatMap(
          (client) => client.methods
        );
        ok(
          methods.some((method) =>
            method.crossLanguageDefinitionId.endsWith(".getStatus")
          )
        );
        ok(
          methods.some((method) =>
            method.crossLanguageDefinitionId.endsWith(".evidence")
          )
        );
        const [root] = createModel(sdkContext);
        const schema =
          detection === "path-driven"
            ? buildArmProviderSchema(sdkContext, root)
            : resolveArmResources(program, sdkContext);
        const ids = [
          ...schema.nonResourceMethods.map((method) => method.methodId),
          ...schema.resources.flatMap((resource) =>
            resource.metadata.methods.map((method) => method.methodId)
          )
        ];
        strictEqual(
          ids.some((id) => id.endsWith(".getStatus")),
          testCase.preserve
        );
      });
    }
  }
});
