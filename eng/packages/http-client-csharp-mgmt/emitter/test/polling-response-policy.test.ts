// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License. See License.txt in the project root for license information.

import { describe, it } from "vitest";
import { ok, strictEqual } from "assert";
import { createModel } from "@typespec/http-client-csharp";
import { StreamsTestLibrary } from "@typespec/streams/testing";
import {
  createCSharpSdkContext,
  createEmitterContext,
  createEmitterTestHost,
  typeSpecCompile
} from "./test-util.js";
import { buildArmProviderSchema } from "../src/resource-detection.js";
import { resolveArmResources } from "../src/resolve-arm-resources-converter.js";
import { getAllSdkClients } from "../src/sdk-client-utils.js";

describe("polling response policy", () => {
  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    for (const testCase of [
      {
        name: "resource plus accepted response",
        response:
          "ArmResponse<Widget> | ArmAcceptedLroResponse | ErrorResponse",
        preserve: true
      },
      {
        name: "resource collection",
        response: "ArmResponse<Widget[]> | ErrorResponse",
        preserve: true
      },
      {
        name: "non-resource collection",
        response:
          "ArmResponse<Azure.ResourceManager.CommonTypes.OperationStatusResult[]> | ErrorResponse",
        preserve: false
      },
      {
        name: "non-resource map",
        definitions:
          "model StatusMap is Record<Azure.ResourceManager.CommonTypes.OperationStatusResult>;",
        response: "ArmResponse<StatusMap> | ErrorResponse",
        preserve: false
      },
      {
        name: "named resource map",
        definitions: "model WidgetMap is Record<Widget>;",
        response: "ArmResponse<WidgetMap> | ErrorResponse",
        preserve: true
      },
      {
        name: "inherited resource map",
        definitions:
          "model WidgetMap is Record<Widget>; model DerivedMap extends WidgetMap {}",
        response: "ArmResponse<DerivedMap> | ErrorResponse",
        preserve: true
      },
      {
        name: "resource stream",
        stream: true,
        response: "TypeSpec.Http.Streams.JsonlStream<Widget> | ErrorResponse",
        preserve: true
      },
      {
        name: "non-resource stream kept conservatively",
        stream: true,
        definitions: "model StreamItem { value: string; }",
        response:
          "TypeSpec.Http.Streams.JsonlStream<StreamItem> | ErrorResponse",
        preserve: true
      },
      {
        name: "same-status resource alongside non-resource stream",
        stream: true,
        definitions: "model StreamItem { value: string; }",
        response:
          "TypeSpec.Http.Streams.JsonlStream<StreamItem> | ArmResponse<Widget> | ErrorResponse",
        preserve: true
      },
      {
        name: "resource replaced by alternate SDK type",
        definitions: `model AlternatePayload { value?: string; }
@Azure.ResourceManager.Legacy.customAzureResource
@alternateType(AlternatePayload, "csharp")
model AlternateResource { id?: string; }`,
        response: "ArmResponse<AlternateResource> | ErrorResponse",
        preserve: true
      },
      {
        name: "array of alternate-type resources",
        definitions: `model AlternatePayload { value?: string; }
@Azure.ResourceManager.Legacy.customAzureResource
@alternateType(AlternatePayload, "csharp")
model AlternateResource { id?: string; }`,
        response: "ArmResponse<AlternateResource[]> | ErrorResponse",
        preserve: true
      },
      {
        name: "map of alternate-type resources",
        definitions: `model AlternatePayload { value?: string; }
@Azure.ResourceManager.Legacy.customAzureResource
@alternateType(AlternatePayload, "csharp")
model AlternateResource { id?: string; }
model AlternateMap is Record<AlternateResource>;`,
        response: "ArmResponse<AlternateMap> | ErrorResponse",
        preserve: true
      },
      {
        name: "paged alternate-type resources",
        definitions: `model AlternatePayload { value?: string; }
@Azure.ResourceManager.Legacy.customAzureResource
@alternateType(AlternatePayload, "csharp")
model AlternateResource { id?: string; }
model AlternatePage { @pageItems value: AlternateResource[]; @nextLink nextLink?: string; }`,
        response: "ArmResponse<AlternatePage> | ErrorResponse",
        paging: true,
        preserve: true
      },
      {
        name: "polymorphic resource subtype",
        definitions: `@discriminator("kind") model BaseResult { kind: string; }
@Azure.ResourceManager.Legacy.customAzureResource
model ResourceResult extends BaseResult { kind: "resource"; id?: string; }`,
        response: "ArmResponse<BaseResult> | ErrorResponse",
        preserve: true
      },
      {
        name: "paged resource collection",
        response: "ArmResponse<WidgetPage> | ErrorResponse",
        paging: true,
        preserve: true
      },
      {
        name: "paged status collection",
        response: "ArmResponse<StatusPage> | ErrorResponse",
        paging: true,
        preserve: false
      },
      {
        name: "multiple success responses including a resource",
        response: "ArmResponse<Widget> | PartialStatusResponse | ErrorResponse",
        preserve: true
      },
      {
        name: "resource in an error response only",
        response:
          "ArmResponse<Azure.ResourceManager.CommonTypes.OperationStatusResult> | ResourceErrorResponse",
        preserve: false
      },
      {
        name: "resource in the SDK response union despite 400 status",
        response:
          "ArmResponse<Azure.ResourceManager.CommonTypes.OperationStatusResult> | ResourceNonErrorResponse",
        preserve: true
      },
      {
        name: "non-resource model",
        response:
          "ArmResponse<Azure.ResourceManager.CommonTypes.OperationStatusResult> | ErrorResponse",
        preserve: false
      },
      {
        name: "bodyless success",
        response: "{ @statusCode _: 204 } | ErrorResponse",
        preserve: false
      },
      {
        name: "void 200 success",
        response: "ArmResponse<void> | ErrorResponse",
        preserve: false
      },
      {
        name: "unknown response",
        response: "{ @statusCode _: 200; @body body: unknown } | ErrorResponse",
        preserve: true
      }
    ]) {
      it(`${testCase.name} (${detection})`, async () => {
        const runner = await createEmitterTestHost();
        if ("stream" in testCase)
          await runner.addTypeSpecLibrary(StreamsTestLibrary);
        const program = await typeSpecCompile(
          `
model Widget is TrackedResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
${"definitions" in testCase ? testCase.definitions : ""}
model WidgetPage { @pageItems value: Widget[]; @nextLink nextLink?: string; }
model StatusPage { @pageItems value: Azure.ResourceManager.CommonTypes.OperationStatusResult[]; @nextLink nextLink?: string; }
model PartialStatusResponse { @statusCode _: 206; @bodyRoot body: Azure.ResourceManager.CommonTypes.OperationStatusResult; }
@error model ResourceErrorResponse { @statusCode _: 400; @bodyRoot body: Widget; }
model ResourceNonErrorResponse { @statusCode _: 400; @bodyRoot body: Widget; }
@armResourceOperations interface Widgets { get is ArmResourceRead<Widget>; }
interface PollingResults {
  @get
  ${"paging" in testCase ? "@list" : ""}
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getResult(...ApiVersionParameter, ...SubscriptionIdParameter, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ${testCase.response};
}
`,
          runner,
          "stream" in testCase
            ? { imports: ["@typespec/http/streams"] }
            : undefined
        );
        ok(
          !program.diagnostics.some(
            (diagnostic) => diagnostic.severity === "error"
          )
        );
        const sdkContext = await createCSharpSdkContext(
          createEmitterContext(program)
        );
        const method = getAllSdkClients(sdkContext)
          .flatMap((client) => client.methods)
          .find((item) =>
            item.crossLanguageDefinitionId.endsWith(".getResult")
          );
        ok(method, "operation must exist in the SDK input");
        if ("stream" in testCase) {
          const response = method.operation.responses.find(
            (item) => item.streamMetadata
          );
          ok(response?.streamMetadata && response.type?.kind === "bytes");
          if (
            testCase.name ===
            "same-status resource alongside non-resource stream"
          ) {
            ok(response.__raw.responses.filter((item) => item.body).length > 1);
          }
        }
        if ("paging" in testCase) strictEqual(method.kind, "paging");
        if (testCase.name === "named resource map") {
          const responseType = method.operation.responses[0].type;
          ok(
            responseType?.kind === "model" &&
              responseType.additionalProperties?.kind === "model"
          );
        }
        if (testCase.name === "inherited resource map") {
          const responseType = method.operation.responses[0].type;
          ok(
            responseType?.kind === "model" &&
              !responseType.additionalProperties &&
              responseType.baseModel?.additionalProperties?.kind === "model"
          );
        }
        if (testCase.name === "resource replaced by alternate SDK type") {
          const responseType = method.operation.responses[0].type;
          ok(
            responseType?.kind === "model" &&
              responseType.crossLanguageDefinitionId.endsWith(
                ".AlternatePayload"
              )
          );
        }
        if (testCase.name === "array of alternate-type resources") {
          const responseType = method.operation.responses[0].type;
          ok(
            responseType?.kind === "array" &&
              responseType.valueType.kind === "model" &&
              responseType.valueType.crossLanguageDefinitionId.endsWith(
                ".AlternatePayload"
              )
          );
        }
        if (testCase.name === "map of alternate-type resources") {
          const responseType = method.operation.responses[0].type;
          ok(
            responseType?.kind === "model" &&
              responseType.additionalProperties?.kind === "model" &&
              responseType.additionalProperties.crossLanguageDefinitionId.endsWith(
                ".AlternatePayload"
              )
          );
        }
        if (testCase.name === "paged alternate-type resources") {
          ok(method.kind === "paging");
          const item = method.pagingMetadata.pageItemsSegments?.at(-1);
          ok(
            item?.__raw?.kind === "ModelProperty" &&
              item.type.kind === "array" &&
              item.type.valueType.kind === "model" &&
              item.type.valueType.crossLanguageDefinitionId.endsWith(
                ".AlternatePayload"
              )
          );
        }
        if (testCase.name === "polymorphic resource subtype") {
          const responseType = method.operation.responses[0].type;
          ok(
            responseType?.kind === "model" &&
              responseType.discriminatedSubtypes?.resource
          );
        }
        if (testCase.name === "resource in an error response only") {
          ok(
            method.operation.exceptions.some(
              (response) => response.statusCodes === 400
            )
          );
        }
        const [root] = createModel(sdkContext);
        const schema =
          detection === "path-driven"
            ? buildArmProviderSchema(sdkContext, root)
            : resolveArmResources(program, sdkContext);
        const ids = [
          ...schema.nonResourceMethods.map((item) => item.methodId),
          ...schema.resources.flatMap((resource) =>
            resource.metadata.methods.map((item) => item.methodId)
          )
        ];
        strictEqual(
          ids.some((id) => id.endsWith(".getResult")),
          testCase.preserve
        );
      });
    }

    it(`filters status endpoints but preserves resource results as on main (${detection})`, async () => {
      const runner = await createEmitterTestHost();
      const program = await typeSpecCompile(
        `
model Widget is TrackedResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
@armResourceOperations interface Widgets { get is ArmResourceRead<Widget>; }
interface PollingResults {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{operationId}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<Azure.ResourceManager.CommonTypes.OperationStatusResult> | ErrorResponse;
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getResult(...ApiVersionParameter, ...SubscriptionIdParameter, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<Widget> | ErrorResponse;
}
`,
        runner
      );
      ok(
        !program.diagnostics.some(
          (diagnostic) => diagnostic.severity === "error"
        )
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
          method.crossLanguageDefinitionId.endsWith(".getResult")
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
      ok(
        !ids.some((id) => id.endsWith(".getStatus")),
        "status endpoint must remain filtered"
      );
      ok(
        ids.some((id) => id.endsWith(".getResult")),
        "resource result must remain available"
      );
      if (detection === "path-driven") {
        const resultResource = schema.resources.find((resource) =>
          resource.metadata.resourceIdPattern.path.endsWith(
            "/operationResults/{operationId}"
          )
        );
        ok(
          resultResource?.metadata.methods.some((method) =>
            method.methodId.endsWith(".getResult")
          ),
          "retain main's existing resource placement"
        );
      } else {
        ok(
          schema.nonResourceMethods.some((method) =>
            method.methodId.endsWith(".getResult")
          ),
          "retain main's existing non-resource placement"
        );
      }
    });

    it(`preserves the ARM common Resource response (${detection})`, async () => {
      const runner = await createEmitterTestHost();
      const program = await typeSpecCompile(
        `
interface PollingResults {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getResult(...ApiVersionParameter, ...SubscriptionIdParameter, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<Azure.ResourceManager.CommonTypes.Resource> | ErrorResponse;
}
`,
        runner
      );
      ok(
        !program.diagnostics.some(
          (diagnostic) => diagnostic.severity === "error"
        )
      );
      const sdkContext = await createCSharpSdkContext(
        createEmitterContext(program)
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
      ok(
        ids.some((id) => id.endsWith(".getResult")),
        "common ARM resource result must remain available"
      );
    });
  }
});
