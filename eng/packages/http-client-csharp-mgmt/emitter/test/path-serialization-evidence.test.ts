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
import { RequestPath } from "../src/resource-metadata.js";

describe("path serialization evidence", () => {
  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    for (const evidenceKind of ["write", "child"] as const) {
      for (const style of [
        "simple",
        "label",
        "reserved",
        "explode",
        "prefix"
      ] as const) {
        it(`compares ${style} ${evidenceKind} paths (${detection})`, async () => {
          const runner = await createEmitterTestHost();
          const parameter =
            style === "label"
              ? "{.operationId}"
              : style === "reserved"
                ? "{+operationId}"
                : style === "explode"
                  ? "{operationId*}"
                  : style === "prefix"
                    ? "{operationId:3}"
                    : "{operationId}";
          const program = await typeSpecCompile(
            `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
@subscriptionResource
model WidgetDetail is ProxyResource<WidgetDetailProperties> { ...ResourceNameParameter<WidgetDetail>; }
model WidgetDetailProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string): ArmResponse<Widget> | ErrorResponse;
  ${
    evidenceKind === "write"
      ? `@put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/${parameter}")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;`
      : `@get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/${parameter}/widgetDetails/{detailName}")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @path detailName: string): ArmResponse<WidgetDetail> | ErrorResponse;`
  }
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
          const candidate = methods.find((method) =>
            method.crossLanguageDefinitionId.endsWith(".getStatus")
          );
          const evidence = methods.find((method) =>
            method.crossLanguageDefinitionId.endsWith(".evidence")
          );
          ok(candidate && evidence);
          const candidateParam = candidate.operation.parameters.find(
            (p) => p.kind === "path" && p.serializedName === "operationId"
          );
          const evidenceParam = evidence.operation.parameters.find(
            (p) => p.kind === "path" && p.serializedName === "operationId"
          );
          ok(candidateParam?.kind === "path" && evidenceParam?.kind === "path");
          strictEqual(candidateParam.style, "simple");
          strictEqual(
            evidenceParam.style,
            style === "label" ? "label" : "simple"
          );
          strictEqual(candidateParam.allowReserved, false);
          strictEqual(evidenceParam.allowReserved, style === "reserved");
          strictEqual(candidateParam.explode, false);
          strictEqual(evidenceParam.explode, style === "explode");
          ok(evidence.operation.uriTemplate.includes(parameter));
          ok(
            new RequestPath(candidate.operation.path).isPrefixOf(
              new RequestPath(evidence.operation.path)
            ),
            "SDK paths must normalize to the same prefix"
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
            style === "simple"
          );
        });
      }
    }
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    for (const evidenceKind of ["write", "child"] as const) {
      for (const renamed of [false, true]) {
        it(`checks matrix parameter names (${detection}, ${evidenceKind}, renamed: ${renamed})`, async () => {
          const runner = await createEmitterTestHost();
          const name = renamed ? "otherId" : "operationId";
          const program = await typeSpecCompile(
            `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
@subscriptionResource
model WidgetDetail is ProxyResource<WidgetDetailProperties> { ...ResourceNameParameter<WidgetDetail>; }
model WidgetDetailProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{;operationId}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string): ArmResponse<Widget> | ErrorResponse;
  ${
    evidenceKind === "write"
      ? `@put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{;${name}}")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @path ${name}: string, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;`
      : `@get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{;${name}}/widgetDetails/{detailName}")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @path ${name}: string, @path detailName: string): ArmResponse<WidgetDetail> | ErrorResponse;`
  }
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
          const candidate = methods.find((method) =>
            method.crossLanguageDefinitionId.endsWith(".getStatus")
          );
          const evidence = methods.find((method) =>
            method.crossLanguageDefinitionId.endsWith(".evidence")
          );
          ok(candidate && evidence);
          const candidateParam = candidate.operation.parameters.find(
            (p) => p.kind === "path" && p.serializedName === "operationId"
          );
          const evidenceParam = evidence.operation.parameters.find(
            (p) => p.kind === "path" && p.serializedName === name
          );
          ok(candidateParam?.kind === "path" && evidenceParam?.kind === "path");
          strictEqual(candidateParam.style, "matrix");
          strictEqual(evidenceParam.style, "matrix");
          ok(
            new RequestPath(candidate.operation.path).isPrefixOf(
              new RequestPath(evidence.operation.path)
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
            !renamed
          );
        });
      }

      it(`rejects slash-containing fixed enum path evidence (${detection}, ${evidenceKind})`, async () => {
        const runner = await createEmitterTestHost();
        const program = await typeSpecCompile(
          `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
@subscriptionResource
model WidgetDetail is ProxyResource<WidgetDetailProperties> { ...ResourceNameParameter<WidgetDetail>; }
model WidgetDetailProperties { value?: string; }
enum StatusName { value: "foo/bar" }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getPoll(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  ${
    evidenceKind === "write"
      ? `@put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/foo/bar")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;`
      : `@get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/foo/bar/widgetDetails/{detailName}")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @path detailName: string): ArmResponse<WidgetDetail> | ErrorResponse;`
  }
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
            method.crossLanguageDefinitionId.endsWith(".getPoll")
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
        ok(
          !ids.some((id) => id.endsWith(".getPoll")),
          "slash-containing value must not match separate literal segments"
        );
      });
    }

    for (const value of ["foo/", "/foo"]) {
      it(`does not equate boundary-slash enum value ${value} with a literal (${detection})`, async () => {
        const runner = await createEmitterTestHost();
        const program = await typeSpecCompile(
          `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
enum StatusName { value: "${value}" }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getPoll(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/foo")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
          !ids.some((id) => id.endsWith(".getPoll")),
          "encoded slash must not match an unescaped literal"
        );
      });
    }

    for (const differentStyle of [false, true]) {
      it(`checks scope parameter serialization (${detection}, different: ${differentStyle})`, async () => {
        const runner = await createEmitterTestHost();
        const location = differentStyle ? "{.location}" : "{location}";
        const program = await typeSpecCompile(
          `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/locations/{location}/operationResults/{operationId}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path location: string, @path operationId: string): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/locations/${location}/operationResults/{operationId}")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @path location: string, @path operationId: string, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
        const candidate = methods.find((method) =>
          method.crossLanguageDefinitionId.endsWith(".getStatus")
        );
        const evidence = methods.find((method) =>
          method.crossLanguageDefinitionId.endsWith(".evidence")
        );
        ok(candidate && evidence);
        strictEqual(candidate.operation.path, evidence.operation.path);
        const locationParameter = evidence.operation.parameters.find(
          (parameter) =>
            parameter.kind === "path" && parameter.serializedName === "location"
        );
        ok(locationParameter?.kind === "path");
        strictEqual(
          locationParameter.style,
          differentStyle ? "label" : "simple"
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
          !differentStyle
        );
      });
    }

    it(`accepts matching serialization with renamed parameters (${detection})`, async () => {
      const runner = await createEmitterTestHost();
      const program = await typeSpecCompile(
        `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{otherId}")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @path otherId: string, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
        ids.some((id) => id.endsWith(".getStatus")),
        "renamed parameters must still match"
      );
    });

    for (const renamed of [false, true]) {
      it(`matches percent-encoded path parameter names (${detection}, renamed: ${renamed})`, async () => {
        const runner = await createEmitterTestHost();
        const encodedName = renamed ? "other%2Did" : "operation%2Did";
        const program = await typeSpecCompile(
          `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operation%2Did}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path("operation%2Did") operationId: string): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{${encodedName}}")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @path("${encodedName}") otherId: string, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
        const candidate = methods.find((method) =>
          method.crossLanguageDefinitionId.endsWith(".getStatus")
        );
        const evidence = methods.find((method) =>
          method.crossLanguageDefinitionId.endsWith(".evidence")
        );
        ok(candidate && evidence);
        ok(
          candidate.operation.path.endsWith("{operation%2Did}"),
          candidate.operation.path
        );
        ok(
          evidence.operation.path.endsWith(`{${encodedName}}`),
          evidence.operation.path
        );
        ok(
          candidate.operation.parameters.some(
            (parameter) =>
              parameter.kind === "path" &&
              parameter.serializedName === "operation%2Did"
          )
        );
        ok(
          evidence.operation.parameters.some(
            (parameter) =>
              parameter.kind === "path" &&
              parameter.serializedName === encodedName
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
          ids.some((id) => id.endsWith(".getStatus")),
          "compatible encoded parameters must match"
        );
      });
    }

    for (const style of ["label", "reserved", "explode", "prefix"] as const) {
      it(`retains matching ${style} serialization (${detection})`, async () => {
        const runner = await createEmitterTestHost();
        const parameter =
          style === "label"
            ? "{.operationId}"
            : style === "reserved"
              ? "{+operationId}"
              : style === "explode"
                ? "{operationId*}"
                : "{operationId:3}";
        const program = await typeSpecCompile(
          `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/${parameter}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/${parameter}")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
        for (const name of ["getStatus", "evidence"]) {
          const method = methods.find((item) =>
            item.crossLanguageDefinitionId.endsWith(`.${name}`)
          );
          ok(method?.operation.uriTemplate.includes(parameter));
        }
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
          ids.some((id) => id.endsWith(".getStatus")),
          "matching serialization must remain resource evidence"
        );
      });
    }

    it(`does not equate label-style fixed enums with literals (${detection})`, async () => {
      const runner = await createEmitterTestHost();
      const program = await typeSpecCompile(
        `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
enum StatusName { default: "default" }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{.statusName}")
  getPoll(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/default")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
      const get = methods.find((method) =>
        method.crossLanguageDefinitionId.endsWith(".getPoll")
      );
      ok(get);
      const parameter = get.operation.parameters.find(
        (p) => p.kind === "path" && p.serializedName === "statusName"
      );
      ok(parameter?.kind === "path");
      strictEqual(parameter.style, "label");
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
        !ids.some((id) => id.endsWith(".getPoll")),
        "label expansion must not match an unprefixed literal"
      );
    });
  }
});
