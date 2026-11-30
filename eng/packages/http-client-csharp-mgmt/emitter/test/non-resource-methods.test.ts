import { beforeEach, describe, it } from "vitest";
import {
  createCSharpSdkContext,
  createEmitterContext,
  createEmitterTestHost,
  typeSpecCompile,
  normalizeSchemaForComparison
} from "./test-util.js";
import { TestHost } from "@typespec/compiler/testing";
import { getPattern } from "@typespec/compiler";
import { createModel } from "@typespec/http-client-csharp";
import { buildArmProviderSchema } from "../src/resource-detection.js";
import { resolveArmResources } from "../src/resolve-arm-resources-converter.js";
import { resolveArmResources as resolveArmResourcesFromLibrary } from "@azure-tools/typespec-azure-resource-manager";
import { getAllSdkClients } from "../src/sdk-client-utils.js";
import { collectResourceModelIds } from "../src/resource-polling-classifier.js";
import {
  armResourceInternal,
  armResourceWithParameter
} from "../src/sdk-context-options.js";
import { getResourceTypeKey, getSegment } from "@typespec/rest";
import { ok, strictEqual, deepStrictEqual } from "assert";
import {
  ResourceScopeKind,
  ResourceOperationKind
} from "../src/resource-metadata.js";

describe("Non-Resource Methods Detection", () => {
  let runner: TestHost;
  beforeEach(async () => {
    runner = await createEmitterTestHost();
  });

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    it(`excludes custom LRO polling endpoints (${detection})`, async () => {
      const program = await typeSpecCompile(
        `
interface CustomOperations {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{operationId}")
  getSubscriptionStatus(...ApiVersionParameter, ...SubscriptionIdParameter, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<Azure.ResourceManager.CommonTypes.OperationStatusResult> | ErrorResponse;

  @get
  @route("/providers/Microsoft.ContosoProviderHub/operationStatuses/{operationId}")
  getTenantStatus(...ApiVersionParameter, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<Azure.ResourceManager.CommonTypes.OperationStatusResult> | ErrorResponse;

  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getOperationResult(...ApiVersionParameter, ...SubscriptionIdParameter, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<string> | ErrorResponse;

  @get
  @route("/providers/Microsoft.ContosoProviderHub/operationStatuses/{operationId}/details")
  getStatusDetails(...ApiVersionParameter, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<string> | ErrorResponse;

  @post
  @route("/providers/Microsoft.ContosoProviderHub/operationStatuses/{operationId}")
  updateStatus(...ApiVersionParameter, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<string> | ErrorResponse;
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
      const inputIds = getAllSdkClients(sdkContext).flatMap((client) =>
        client.methods.map((method) => method.crossLanguageDefinitionId)
      );
      for (const name of [
        "getSubscriptionStatus",
        "getTenantStatus",
        "getOperationResult",
        "getStatusDetails",
        "updateStatus"
      ]) {
        ok(
          inputIds.some((id) => id.endsWith(`.${name}`)),
          `${name} must exist in the input`
        );
      }
      const [root] = createModel(sdkContext);
      const schema =
        detection === "path-driven"
          ? buildArmProviderSchema(sdkContext, root)
          : resolveArmResources(program, sdkContext);
      ok(schema);
      const methodIds = [
        ...schema.nonResourceMethods.map((method) => method.methodId),
        ...schema.resources.flatMap((resource) =>
          resource.metadata.methods.map((method) => method.methodId)
        )
      ];
      ok(!methodIds.some((id) => id.endsWith(".getSubscriptionStatus")));
      ok(!methodIds.some((id) => id.endsWith(".getTenantStatus")));
      ok(!methodIds.some((id) => id.endsWith(".getOperationResult")));
      ok(methodIds.some((id) => id.endsWith(".getStatusDetails")));
      ok(methodIds.some((id) => id.endsWith(".updateStatus")));
    });
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    it(`excludes regional polling with a differently named ID (${detection})`, async () => {
      const program = await typeSpecCompile(
        `
interface PollingStatuses {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/locations/{location}/operationStatuses/{asyncOperationId}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path location: string, @path asyncOperationId: string): ArmResponse<Azure.ResourceManager.CommonTypes.OperationStatusResult> | ErrorResponse;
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
      ok(
        getAllSdkClients(sdkContext)
          .flatMap((client) => client.methods)
          .some((method) =>
            method.crossLanguageDefinitionId.endsWith(".getStatus")
          )
      );
      const [root] = createModel(sdkContext);
      const schema =
        detection === "path-driven"
          ? buildArmProviderSchema(sdkContext, root)
          : resolveArmResources(program, sdkContext);
      const allMethodIds = [
        ...schema.nonResourceMethods.map((method) => method.methodId),
        ...schema.resources.flatMap((resource) =>
          resource.metadata.methods.map((method) => method.methodId)
        )
      ];
      ok(!allMethodIds.some((id) => id.endsWith(".getStatus")));
    });

    it(`excludes polling results returning resource models (${detection})`, async () => {
      const program = await typeSpecCompile(
        `
model Widget is TrackedResource<WidgetProperties> {
  ...ResourceNameParameter<Widget>;
}
model WidgetProperties { value?: string; }
@armResourceOperations
interface Widgets { get is ArmResourceRead<Widget>; }
interface PollingResults {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getPollingResult(...ApiVersionParameter, ...SubscriptionIdParameter, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<Widget> | ErrorResponse;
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
      const inputIds = getAllSdkClients(sdkContext).flatMap((client) =>
        client.methods.map((method) => method.crossLanguageDefinitionId)
      );
      ok(inputIds.some((id) => id.endsWith(".getPollingResult")));
      const [root] = createModel(sdkContext);
      const schema =
        detection === "path-driven"
          ? buildArmProviderSchema(sdkContext, root)
          : resolveArmResources(program, sdkContext);
      const allMethodIds = [
        ...schema.nonResourceMethods.map((method) => method.methodId),
        ...schema.resources.flatMap((resource) =>
          resource.metadata.methods.map((method) => method.methodId)
        )
      ];
      ok(allMethodIds.some((id) => id.endsWith(".Widgets.get")));
      ok(!allMethodIds.some((id) => id.endsWith(".getPollingResult")));
    });
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    it(`excludes polling under an existing location resource (${detection})`, async () => {
      const program = await typeSpecCompile(
        `
@subscriptionResource
model Location is ProxyResource<LocationProperties> {
  ...ResourceNameParameter<Location>;
}
model LocationProperties { description?: string; }
@armResourceOperations
interface Locations { get is ArmResourceRead<Location>; }
interface PollingResults {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/locations/{location}/operationResults/{operationId}")
  getPollingResult(...ApiVersionParameter, ...SubscriptionIdParameter, @path location: string, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<string> | ErrorResponse;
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
      const location = schema.resources.find(
        (resource) =>
          resource.metadata.resourceType ===
          "Microsoft.ContosoProviderHub/locations"
      );
      ok(location, "location resource must exist");
      ok(
        location.metadata.methods.some((method) =>
          method.methodId.endsWith(".Locations.get")
        )
      );
      ok(
        !location.metadata.methods.some((method) =>
          method.methodId.endsWith(".getPollingResult")
        )
      );
      ok(
        !schema.nonResourceMethods.some((method) =>
          method.methodId.endsWith(".getPollingResult")
        )
      );
    });

    it(`excludes polling variants and fixed-query routes (${detection})`, async () => {
      const program = await typeSpecCompile(
        `
interface PollingRoutes {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/locations/{location}/operationResults/{operationId}?operationResultResponseType=Location")
  getResult(...ApiVersionParameter, ...SubscriptionIdParameter, @path location: string, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<string> | ErrorResponse;
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/locations/{location}/neuroShieldOperationStatuses/{operationId}")
  getNeuroShieldStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path location: string, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<string> | ErrorResponse;
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/locations/{location}/scheduledActionsOperationStatuses/{operationId}")
  getScheduledActionsStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path location: string, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<string> | ErrorResponse;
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
      const inputs = getAllSdkClients(sdkContext).flatMap(
        (client) => client.methods
      );
      const queryMethod = inputs.find((method) =>
        method.crossLanguageDefinitionId.endsWith(".getResult")
      );
      ok(
        queryMethod?.operation?.path.includes(
          "?operationResultResponseType=Location"
        )
      );
      for (const name of [
        "getResult",
        "getNeuroShieldStatus",
        "getScheduledActionsStatus"
      ]) {
        ok(
          inputs.some((method) =>
            method.crossLanguageDefinitionId.endsWith(`.${name}`)
          )
        );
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
      for (const name of [
        "getResult",
        "getNeuroShieldStatus",
        "getScheduledActionsStatus"
      ]) {
        ok(
          !ids.some((id) => id.endsWith(`.${name}`)),
          `${name} must not be public`
        );
      }
    });
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    it(`excludes operationsStatus polling (${detection})`, async () => {
      const program = await typeSpecCompile(
        `
interface PollingStatus {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/locations/{location}/operationsStatus/{operationId}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path location: string, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<string> | ErrorResponse;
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
      ok(
        getAllSdkClients(sdkContext)
          .flatMap((client) => client.methods)
          .some((method) =>
            method.crossLanguageDefinitionId.endsWith(".getStatus")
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
      ok(!ids.some((id) => id.endsWith(".getStatus")));
    });
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    it(`excludes service-prefixed operation results (${detection})`, async () => {
      const program = await typeSpecCompile(
        `
interface PollingResults {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/locations/{location}/staticSitesOperationResults/{operationId}")
  getResult(...ApiVersionParameter, ...SubscriptionIdParameter, @path location: string, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<string> | ErrorResponse;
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
      ok(
        getAllSdkClients(sdkContext)
          .flatMap((client) => client.methods)
          .some((method) =>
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
      ok(!ids.some((id) => id.endsWith(".getResult")));
    });
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    it(`excludes explicitly associated polling lists (${detection})`, async () => {
      const program = await typeSpecCompile(
        `
model Widget is TrackedResource<WidgetProperties> {
  ...ResourceNameParameter<Widget>;
}
model WidgetProperties { value?: string; }
@armResourceOperations
interface Widgets { get is ArmResourceRead<Widget>; }
interface PollingResults {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{operationId}")
  @armResourceList(Widget, "Widget")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<Azure.ResourceManager.CommonTypes.OperationStatusResult> | ErrorResponse;
}
`,
        runner
      );
      ok(
        !program.diagnostics.some(
          (diagnostic) => diagnostic.severity === "error"
        )
      );
      const provider = resolveArmResourcesFromLibrary(program);
      ok(
        provider.resources?.some((resource) =>
          resource.operations.lists?.some(
            (operation) => operation.operation.name === "getStatus"
          )
        ),
        "polling operation must be associated as a list"
      );
      const sdkContext = await createCSharpSdkContext(
        createEmitterContext(program)
      );
      ok(
        getAllSdkClients(sdkContext)
          .flatMap((client) => client.methods)
          .some((method) =>
            method.crossLanguageDefinitionId.endsWith(".getStatus")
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
      ok(ids.some((id) => id.endsWith(".Widgets.get")));
      ok(!ids.some((id) => id.endsWith(".getStatus")));
    });
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    it(`does not leave an orphaned child when a polling-shaped parent is filtered (${detection})`, async () => {
      const program = await typeSpecCompile(
        `
@subscriptionResource
model OperationStatus is ProxyResource<StatusProperties> {
  ...ResourceNameParameter<OperationStatus, SegmentName = "operationStatuses">;
}
model StatusProperties { value?: string; }
@parentResource(OperationStatus)
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
@armResourceOperations interface OperationStatuses { get is ArmResourceRead<OperationStatus>; }
@armResourceOperations interface Widgets { get is ArmResourceRead<Widget>; }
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
      const paths = new Set(
        schema.resources.map(
          (resource) => resource.metadata.resourceIdPattern.path
        )
      );
      const child = schema.resources.find((resource) =>
        resource.metadata.resourceType.endsWith("/widgets")
      );
      ok(child, "child resource must remain available");
      const parent = child.metadata.parentResourceId?.path;
      ok(!parent || paths.has(parent), `parent ${parent} must exist`);
      const status = schema.resources.find((resource) =>
        resource.metadata.resourceType.endsWith("/operationStatuses")
      );
      ok(status, "explicitly declared resource must remain available");
      ok(
        status.metadata.methods.some((method) =>
          method.methodId.endsWith(".OperationStatuses.get")
        )
      );
      strictEqual(parent, status.metadata.resourceIdPattern.path);
    });
  }

  it("preserves a polling-shaped parent with a plain routed resource read", async () => {
    const program = await typeSpecCompile(
      `
@subscriptionResource
model OperationStatus is ProxyResource<StatusProperties> {
  ...ResourceNameParameter<OperationStatus, SegmentName = "operationStatuses">;
}
model StatusProperties { value?: string; }
@parentResource(OperationStatus)
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
interface OperationStatuses {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{operationStatusName}")
  get(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationStatusName: string): ArmResponse<OperationStatus> | ErrorResponse;
}
@armResourceOperations interface Widgets { get is ArmResourceRead<Widget>; }
interface PollingResults {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getPoll(...ApiVersionParameter, ...SubscriptionIdParameter, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<OperationStatus> | ErrorResponse;
}
`,
      runner
    );
    ok(
      !program.diagnostics.some((diagnostic) => diagnostic.severity === "error")
    );
    const sdkContext = await createCSharpSdkContext(
      createEmitterContext(program)
    );
    ok(
      getAllSdkClients(sdkContext)
        .flatMap((client) => client.methods)
        .some((method) => method.crossLanguageDefinitionId.endsWith(".getPoll"))
    );
    const [root] = createModel(sdkContext);
    const schema = buildArmProviderSchema(sdkContext, root);
    const parent = schema.resources.find((resource) =>
      resource.metadata.resourceType.endsWith("/operationStatuses")
    );
    const child = schema.resources.find((resource) =>
      resource.metadata.resourceType.endsWith("/operationStatuses/widgets")
    );
    ok(parent, "parent resource must remain available");
    ok(child, "child resource must remain available");
    strictEqual(
      child.metadata.parentResourceId?.path,
      parent.metadata.resourceIdPattern.path
    );
    const ids = [
      ...schema.nonResourceMethods.map((method) => method.methodId),
      ...schema.resources.flatMap((resource) =>
        resource.metadata.methods.map((method) => method.methodId)
      )
    ];
    ok(
      !ids.some((id) => id.endsWith(".getPoll")),
      "unrelated polling path must remain excluded"
    );
    const resolved = resolveArmResources(program, sdkContext);
    const resolvedIds = [
      ...resolved.nonResourceMethods.map((method) => method.methodId),
      ...resolved.resources.flatMap((resource) =>
        resource.metadata.methods.map((method) => method.methodId)
      )
    ];
    ok(resolvedIds.some((id) => id.endsWith(".OperationStatuses.get")));
    ok(!resolvedIds.some((id) => id.endsWith(".getPoll")));
  });

  for (const withChild of [false, true]) {
    it(`preserves a plain routed resource without parent annotations (child: ${withChild})`, async () => {
      const program = await typeSpecCompile(
        `
@subscriptionResource
model OperationStatus is ProxyResource<StatusProperties> {
  ...ResourceNameParameter<OperationStatus, SegmentName = "operationStatuses">;
}
model StatusProperties { value?: string; }
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: string): ArmResponse<OperationStatus> | ErrorResponse;
  ${
    withChild
      ? `@get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}/widgets/{widgetName}")
  getWidget(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: string, @path widgetName: string): ArmResponse<Widget> | ErrorResponse;`
      : ""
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
      const model = sdkContext.sdkPackage.models.find(
        (m) => m.name === "OperationStatus"
      )?.__raw;
      ok(model && model.kind === "Model");
      const key = getResourceTypeKey(program, model);
      ok(key);
      strictEqual(getSegment(program, key.keyProperty), "operationStatuses");
      const [root] = createModel(sdkContext);
      const schema = buildArmProviderSchema(sdkContext, root);
      const parent = schema.resources.find((resource) =>
        resource.metadata.resourceType.endsWith("/operationStatuses")
      );
      ok(parent, "parent resource must remain available");
      if (withChild) {
        const child = schema.resources.find((resource) =>
          resource.metadata.resourceType.endsWith("/operationStatuses/widgets")
        );
        ok(child, "child resource must remain available");
        strictEqual(
          child.metadata.parentResourceId?.path,
          parent.metadata.resourceIdPattern.path
        );
      }
    });
  }

  it("preserves a plain resource read in resolve-arm-resources mode", async () => {
    const program = await typeSpecCompile(
      `
@subscriptionResource
model OperationStatus is ProxyResource<StatusProperties> {
  ...ResourceNameParameter<OperationStatus, SegmentName = "operationStatuses">;
}
model StatusProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: string): ArmResponse<OperationStatus> | ErrorResponse;
}
`,
      runner
    );
    ok(
      !program.diagnostics.some((diagnostic) => diagnostic.severity === "error")
    );
    const sdkContext = await createCSharpSdkContext(
      createEmitterContext(program)
    );
    const model = sdkContext.sdkPackage.models.find(
      (m) => m.name === "OperationStatus"
    );
    ok(
      model?.decorators.some(
        (d) =>
          d.name === armResourceInternal || d.name === armResourceWithParameter
      ),
      "SDK model must retain the ARM resource annotation"
    );
    const [root] = createModel(sdkContext);
    deepStrictEqual(
      [...collectResourceModelIds(sdkContext.sdkPackage.models)].sort(),
      [...collectResourceModelIds(root.models)].sort()
    );
    const schema = resolveArmResources(program, sdkContext);
    const ids = [
      ...schema.nonResourceMethods.map((method) => method.methodId),
      ...schema.resources.flatMap((resource) =>
        resource.metadata.methods.map((method) => method.methodId)
      )
    ];
    ok(
      ids.some((id) => id.endsWith(".getStatus")),
      "plain resource read must remain public"
    );
  });

  it("preserves a differently named parent inferred from a nested child path", async () => {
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
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: string): ArmResponse<Widget> | ErrorResponse;
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}/widgetDetails/{detailName}")
  getDetail(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: string, @path detailName: string): ArmResponse<WidgetDetail> | ErrorResponse;
}
`,
      runner
    );
    ok(
      !program.diagnostics.some((diagnostic) => diagnostic.severity === "error")
    );
    const sdkContext = await createCSharpSdkContext(
      createEmitterContext(program)
    );
    const [root] = createModel(sdkContext);
    const schema = buildArmProviderSchema(sdkContext, root);
    const parent = schema.resources.find((r) =>
      r.metadata.resourceType.endsWith("/operationStatuses")
    );
    const child = schema.resources.find((r) =>
      r.metadata.resourceType.endsWith("/operationStatuses/widgetDetails")
    );
    ok(parent, "parent resource must remain available");
    ok(child, "child resource must remain available");
    strictEqual(
      child.metadata.parentResourceId?.path,
      parent.metadata.resourceIdPattern.path
    );
    const resolved = resolveArmResources(program, sdkContext);
    const ids = [
      ...resolved.nonResourceMethods.map((method) => method.methodId),
      ...resolved.resources.flatMap((resource) =>
        resource.metadata.methods.map((method) => method.methodId)
      )
    ];
    ok(ids.some((id) => id.endsWith(".getStatus")));
  });

  for (const evidence of ["write", "child"] as const) {
    it(`preserves fixed-enum resource paths matched to literal ${evidence} paths`, async () => {
      const program = await typeSpecCompile(
        `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
@subscriptionResource
model WidgetDetail is ProxyResource<WidgetDetailProperties> { ...ResourceNameParameter<WidgetDetail>; }
model WidgetDetailProperties { value?: string; }
enum StatusName { default: "default" }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  ${
    evidence === "write"
      ? `@put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/default")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;`
      : `@get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/default/widgetDetails/{detailName}")
  getDetail(...ApiVersionParameter, ...SubscriptionIdParameter, @path detailName: string): ArmResponse<WidgetDetail> | ErrorResponse;`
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
      const [root] = createModel(sdkContext);
      const schema = buildArmProviderSchema(sdkContext, root);
      const resource = schema.resources.find((r) =>
        r.metadata.resourceType.endsWith("/operationStatuses")
      );
      ok(resource, "resource must remain available");
      ok(
        resource.metadata.methods.some((method) =>
          method.methodId.endsWith(".getStatus")
        )
      );
      const resolved = resolveArmResources(program, sdkContext);
      const ids = [
        ...resolved.nonResourceMethods.map((method) => method.methodId),
        ...resolved.resources.flatMap((r) =>
          r.metadata.methods.map((method) => method.methodId)
        )
      ];
      ok(ids.some((id) => id.endsWith(".getStatus")));
    });
  }

  it("preserves a fixed-enum resource read with a string-parameter write", async () => {
    const program = await typeSpecCompile(
      `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
enum StatusName { default: "default" }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: string, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
}
`,
      runner
    );
    ok(
      !program.diagnostics.some((diagnostic) => diagnostic.severity === "error")
    );
    const sdkContext = await createCSharpSdkContext(
      createEmitterContext(program)
    );
    const [root] = createModel(sdkContext);
    const schema = buildArmProviderSchema(sdkContext, root);
    const resource = schema.resources.find((r) =>
      r.metadata.resourceType.endsWith("/operationStatuses")
    );
    ok(resource, "resource must remain available");
    ok(
      resource.metadata.methods.some((method) =>
        method.methodId.endsWith(".getStatus")
      )
    );
    const resolved = resolveArmResources(program, sdkContext);
    ok(
      resolved.nonResourceMethods.some((method) =>
        method.methodId.endsWith(".getStatus")
      )
    );
  });

  it("preserves a fixed-enum resource read with a string-parameter child", async () => {
    const program = await typeSpecCompile(
      `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
@subscriptionResource
model WidgetDetail is ProxyResource<WidgetDetailProperties> { ...ResourceNameParameter<WidgetDetail>; }
model WidgetDetailProperties { value?: string; }
enum StatusName { default: "default" }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}/widgetDetails/{detailName}")
  getDetail(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: string, @path detailName: string): ArmResponse<WidgetDetail> | ErrorResponse;
}
`,
      runner
    );
    ok(
      !program.diagnostics.some((diagnostic) => diagnostic.severity === "error")
    );
    const sdkContext = await createCSharpSdkContext(
      createEmitterContext(program)
    );
    const [root] = createModel(sdkContext);
    const schema = buildArmProviderSchema(sdkContext, root);
    const resource = schema.resources.find((r) =>
      r.metadata.resourceType.endsWith("/operationStatuses")
    );
    ok(resource, "resource must remain available");
    ok(
      resource.metadata.methods.some((method) =>
        method.methodId.endsWith(".getStatus")
      )
    );
    const resolved = resolveArmResources(program, sdkContext);
    ok(
      resolved.nonResourceMethods.some((method) =>
        method.methodId.endsWith(".getStatus")
      )
    );
  });

  it("does not infer resource evidence from disjoint fixed-enum write paths", async () => {
    const program = await typeSpecCompile(
      `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
enum StatusName { default: "default" }
enum OtherName { other: "other" }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getPoll(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putOther(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: OtherName, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
}
`,
      runner
    );
    ok(
      !program.diagnostics.some((diagnostic) => diagnostic.severity === "error")
    );
    const sdkContext = await createCSharpSdkContext(
      createEmitterContext(program)
    );
    const [root] = createModel(sdkContext);
    const schema = buildArmProviderSchema(sdkContext, root);
    const ids = [
      ...schema.nonResourceMethods.map((method) => method.methodId),
      ...schema.resources.flatMap((r) =>
        r.metadata.methods.map((method) => method.methodId)
      )
    ];
    ok(
      !ids.some((id) => id.endsWith(".getPoll")),
      "disjoint write must not preserve polling GET"
    );
    const resolved = resolveArmResources(program, sdkContext);
    ok(
      !resolved.nonResourceMethods.some((method) =>
        method.methodId.endsWith(".getPoll")
      )
    );
    ok(
      !resolved.resources.some((resource) =>
        resource.metadata.methods.some((method) =>
          method.methodId.endsWith(".getPoll")
        )
      )
    );
  });

  it("does not infer resource evidence from disjoint multi-value enums", async () => {
    const program = await typeSpecCompile(
      `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
enum StatusName { a: "a", b: "b" }
enum OtherName { c: "c", d: "d" }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getPoll(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putOther(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: OtherName, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
}
`,
      runner
    );
    ok(
      !program.diagnostics.some((diagnostic) => diagnostic.severity === "error")
    );
    const sdkContext = await createCSharpSdkContext(
      createEmitterContext(program)
    );
    const [root] = createModel(sdkContext);
    for (const schema of [
      buildArmProviderSchema(sdkContext, root),
      resolveArmResources(program, sdkContext)
    ]) {
      const ids = [
        ...schema.nonResourceMethods.map((method) => method.methodId),
        ...schema.resources.flatMap((r) =>
          r.metadata.methods.map((method) => method.methodId)
        )
      ];
      ok(
        !ids.some((id) => id.endsWith(".getPoll")),
        "disjoint multi-value enum must not preserve polling GET"
      );
    }
  });

  for (const coversCandidate of [false, true]) {
    it(`uses multi-value enum write evidence only when it covers the GET domain (${coversCandidate})`, async () => {
      const program = await typeSpecCompile(
        `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
enum StatusName { a: "a", b: "b" }
enum OtherName { ${coversCandidate ? 'a: "a", b: "b", c: "c"' : 'b: "b", c: "c"'} }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: OtherName, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
      for (const schema of [
        buildArmProviderSchema(sdkContext, root),
        resolveArmResources(program, sdkContext)
      ]) {
        const ids = [
          ...schema.nonResourceMethods.map((method) => method.methodId),
          ...schema.resources.flatMap((r) =>
            r.metadata.methods.map((method) => method.methodId)
          )
        ];
        strictEqual(
          ids.some((id) => id.endsWith(".getStatus")),
          coversCandidate
        );
      }
    });
  }

  it("does not infer resource evidence from constrained string write paths", async () => {
    const program = await typeSpecCompile(
      `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
enum StatusName { default: "default" }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getPoll(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putOther(...ApiVersionParameter, ...SubscriptionIdParameter, @pattern("^other$") @path statusName: string, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
}
`,
      runner
    );
    ok(
      !program.diagnostics.some((diagnostic) => diagnostic.severity === "error")
    );
    const sdkContext = await createCSharpSdkContext(
      createEmitterContext(program)
    );
    const write = getAllSdkClients(sdkContext)
      .flatMap((client) => client.methods)
      .find((method) => method.crossLanguageDefinitionId.endsWith(".putOther"));
    const pathParameter = write?.operation.parameters.find(
      (parameter) =>
        parameter.kind === "path" && parameter.serializedName === "statusName"
    );
    ok(pathParameter?.__raw);
    strictEqual(getPattern(program, pathParameter.__raw), "^other$");
    const [root] = createModel(sdkContext);
    const schema = buildArmProviderSchema(sdkContext, root);
    const ids = [
      ...schema.nonResourceMethods.map((method) => method.methodId),
      ...schema.resources.flatMap((r) =>
        r.metadata.methods.map((method) => method.methodId)
      )
    ];
    ok(
      !ids.some((id) => id.endsWith(".getPoll")),
      "constrained write must not preserve polling GET"
    );
    const resolved = resolveArmResources(program, sdkContext);
    ok(
      !resolved.nonResourceMethods.some((method) =>
        method.methodId.endsWith(".getPoll")
      )
    );
    ok(
      !resolved.resources.some((resource) =>
        resource.metadata.methods.some((method) =>
          method.methodId.endsWith(".getPoll")
        )
      )
    );
  });

  it("preserves a resource read with a matching HEAD while excluding non-resource polling", async () => {
    const program = await typeSpecCompile(
      `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: string): ArmResponse<Widget> | ErrorResponse;
  @head
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  headStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: string): ArmResponse<void> | ErrorResponse;
  @get
  @route("/providers/Microsoft.ContosoProviderHub/operationStatuses/{operationId}")
  getPoll(...ApiVersionParameter, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<Azure.ResourceManager.CommonTypes.OperationStatusResult> | ErrorResponse;
  @head
  @route("/providers/Microsoft.ContosoProviderHub/operationStatuses/{operationId}")
  headPoll(...ApiVersionParameter, ...Azure.ResourceManager.CommonTypes.OperationIdParameter): ArmResponse<void> | ErrorResponse;
}
`,
      runner
    );
    ok(
      !program.diagnostics.some((diagnostic) => diagnostic.severity === "error")
    );
    const sdkContext = await createCSharpSdkContext(
      createEmitterContext(program)
    );
    const [root] = createModel(sdkContext);
    for (const schema of [
      buildArmProviderSchema(sdkContext, root),
      resolveArmResources(program, sdkContext)
    ]) {
      const ids = [
        ...schema.nonResourceMethods.map((method) => method.methodId),
        ...schema.resources.flatMap((r) =>
          r.metadata.methods.map((method) => method.methodId)
        )
      ];
      ok(
        ids.some((id) => id.endsWith(".getStatus")),
        "resource read must remain available"
      );
      ok(
        ids.some((id) => id.endsWith(".headStatus")),
        "resource HEAD must remain available"
      );
      ok(
        !ids.some((id) => id.endsWith(".getPoll")),
        "non-resource polling GET must remain excluded"
      );
      ok(
        ids.some((id) => id.endsWith(".headPoll")),
        "non-GET must remain available"
      );
    }
  });

  for (const evidenceKind of ["write", "child"] as const) {
    for (const coversCandidate of [false, true]) {
      it(`checks a single-value GET against ${evidenceKind} multi-value enum evidence (${coversCandidate})`, async () => {
        const program = await typeSpecCompile(
          `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
@subscriptionResource
model WidgetDetail is ProxyResource<WidgetDetailProperties> { ...ResourceNameParameter<WidgetDetail>; }
model WidgetDetailProperties { value?: string; }
enum StatusName { default: "default" }
enum OtherName { ${coversCandidate ? 'default: "default", other: "other"' : 'other: "other", another: "another"'} }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  ${
    evidenceKind === "write"
      ? `@put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: OtherName, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;`
      : `@get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}/widgetDetails/{detailName}")
  getDetail(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: OtherName, @path detailName: string): ArmResponse<WidgetDetail> | ErrorResponse;`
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
        const [root] = createModel(sdkContext);
        for (const schema of [
          buildArmProviderSchema(sdkContext, root),
          resolveArmResources(program, sdkContext)
        ]) {
          const ids = [
            ...schema.nonResourceMethods.map((method) => method.methodId),
            ...schema.resources.flatMap((r) =>
              r.metadata.methods.map((method) => method.methodId)
            )
          ];
          strictEqual(
            ids.some((id) => id.endsWith(".getStatus")),
            coversCandidate
          );
        }
      });
    }
  }

  for (const constrained of [false, true]) {
    it(`checks derived-string write evidence with constraints (${constrained})`, async () => {
      const program = await typeSpecCompile(
        `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
enum StatusName { default: "default" }
${constrained ? '@pattern("^other$")' : ""}
scalar ParentName extends string;
scalar OtherName extends ParentName;
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: OtherName, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
      for (const schema of [
        buildArmProviderSchema(sdkContext, root),
        resolveArmResources(program, sdkContext)
      ]) {
        const ids = [
          ...schema.nonResourceMethods.map((method) => method.methodId),
          ...schema.resources.flatMap((r) =>
            r.metadata.methods.map((method) => method.methodId)
          )
        ];
        strictEqual(
          ids.some((id) => id.endsWith(".getStatus")),
          !constrained
        );
      }
    });
  }

  for (const constrained of [false, true]) {
    it(`checks extensible-enum write evidence with constraints (${constrained})`, async () => {
      const program = await typeSpecCompile(
        `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
enum StatusName { default: "default" }
union OtherName { string, other: "other" }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, ${constrained ? '@pattern("^other$")' : ""} @path statusName: OtherName, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
      for (const schema of [
        buildArmProviderSchema(sdkContext, root),
        resolveArmResources(program, sdkContext)
      ]) {
        const ids = [
          ...schema.nonResourceMethods.map((method) => method.methodId),
          ...schema.resources.flatMap((r) =>
            r.metadata.methods.map((method) => method.methodId)
          )
        ];
        strictEqual(
          ids.some((id) => id.endsWith(".getStatus")),
          !constrained
        );
      }
    });
  }

  for (const constrained of [false, true]) {
    it(`checks extensible-enum scalar branch constraints (${constrained})`, async () => {
      const program = await typeSpecCompile(
        `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
enum StatusName { default: "default" }
${constrained ? '@pattern("^other$")' : ""}
scalar OpenName extends string;
union OtherName { OpenName, other: "other" }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: OtherName, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
      for (const schema of [
        buildArmProviderSchema(sdkContext, root),
        resolveArmResources(program, sdkContext)
      ]) {
        const ids = [
          ...schema.nonResourceMethods.map((method) => method.methodId),
          ...schema.resources.flatMap((r) =>
            r.metadata.methods.map((method) => method.methodId)
          )
        ];
        strictEqual(
          ids.some((id) => id.endsWith(".getStatus")),
          !constrained
        );
      }
    });
  }

  for (const constrained of [false, true]) {
    it(`checks extensible-enum evidence against a string GET (${constrained})`, async () => {
      const program = await typeSpecCompile(
        `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
union OtherName { string, other: "other" }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: string): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, ${constrained ? '@pattern("^other$")' : ""} @path statusName: OtherName, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
      for (const schema of [
        buildArmProviderSchema(sdkContext, root),
        resolveArmResources(program, sdkContext)
      ]) {
        const ids = [
          ...schema.nonResourceMethods.map((method) => method.methodId),
          ...schema.resources.flatMap((r) =>
            r.metadata.methods.map((method) => method.methodId)
          )
        ];
        strictEqual(
          ids.some((id) => id.endsWith(".getStatus")),
          !constrained
        );
      }
    });
  }

  it("does not infer resource evidence from disjoint numeric ranges", async () => {
    const program = await typeSpecCompile(
      `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getPoll(...ApiVersionParameter, ...SubscriptionIdParameter, @minValue(1) @maxValue(5) @path statusName: int32): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putOther(...ApiVersionParameter, ...SubscriptionIdParameter, @minValue(20) @maxValue(30) @path statusName: int32, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
}
`,
      runner
    );
    ok(
      !program.diagnostics.some((diagnostic) => diagnostic.severity === "error")
    );
    const sdkContext = await createCSharpSdkContext(
      createEmitterContext(program)
    );
    const [root] = createModel(sdkContext);
    for (const schema of [
      buildArmProviderSchema(sdkContext, root),
      resolveArmResources(program, sdkContext)
    ]) {
      const ids = [
        ...schema.nonResourceMethods.map((method) => method.methodId),
        ...schema.resources.flatMap((r) =>
          r.metadata.methods.map((method) => method.methodId)
        )
      ];
      ok(
        !ids.some((id) => id.endsWith(".getPoll")),
        "disjoint numeric evidence must not preserve polling GET"
      );
    }
  });

  for (const sameBounds of [false, true]) {
    it(`uses numeric evidence only with identical bounds (${sameBounds})`, async () => {
      const program = await typeSpecCompile(
        `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @minValue(1) @maxValue(5) @path statusName: int32): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, ${sameBounds ? "@minValue(1) @maxValue(5)" : "@minValue(0) @maxValue(10)"} @path statusName: int32, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
      for (const schema of [
        buildArmProviderSchema(sdkContext, root),
        resolveArmResources(program, sdkContext)
      ]) {
        const ids = [
          ...schema.nonResourceMethods.map((method) => method.methodId),
          ...schema.resources.flatMap((r) =>
            r.metadata.methods.map((method) => method.methodId)
          )
        ];
        strictEqual(
          ids.some((id) => id.endsWith(".getStatus")),
          sameBounds
        );
      }
    });
  }

  for (const evidenceConstraint of ["@minValue(-1)", "@minValueExclusive(1)"]) {
    it(`does not treat different numeric lower bounds as identical (${evidenceConstraint})`, async () => {
      const program = await typeSpecCompile(
        `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getPoll(...ApiVersionParameter, ...SubscriptionIdParameter, @minValue(1) @path statusName: int32): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putOther(...ApiVersionParameter, ...SubscriptionIdParameter, ${evidenceConstraint} @path statusName: int32, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
      for (const schema of [
        buildArmProviderSchema(sdkContext, root),
        resolveArmResources(program, sdkContext)
      ]) {
        const ids = [
          ...schema.nonResourceMethods.map((method) => method.methodId),
          ...schema.resources.flatMap((r) =>
            r.metadata.methods.map((method) => method.methodId)
          )
        ];
        ok(
          !ids.some((id) => id.endsWith(".getPoll")),
          "different numeric bounds must not preserve polling GET"
        );
      }
    });
  }

  for (const sameQuery of [false, true]) {
    it(`uses lifecycle evidence only for matching fixed queries (${sameQuery})`, async () => {
      const program = await typeSpecCompile(
        `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}?kind=poll")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}?kind=${sameQuery ? "poll" : "resource"}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
        methods
          .find((method) =>
            method.crossLanguageDefinitionId.endsWith(".getStatus")
          )
          ?.operation.path.includes("?kind=poll")
      );
      ok(
        methods
          .find((method) =>
            method.crossLanguageDefinitionId.endsWith(".putStatus")
          )
          ?.operation.path.includes(`?kind=${sameQuery ? "poll" : "resource"}`)
      );
      const [root] = createModel(sdkContext);
      for (const schema of [
        buildArmProviderSchema(sdkContext, root),
        resolveArmResources(program, sdkContext)
      ]) {
        const ids = [
          ...schema.nonResourceMethods.map((method) => method.methodId),
          ...schema.resources.flatMap((r) =>
            r.metadata.methods.map((method) => method.methodId)
          )
        ];
        strictEqual(
          ids.some((id) => id.endsWith(".getStatus")),
          sameQuery
        );
      }
    });
  }

  it("does not use string evidence for a numeric polling path", async () => {
    const program = await typeSpecCompile(
      `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getPoll(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: int32): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putOther(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: string, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
}
`,
      runner
    );
    ok(
      !program.diagnostics.some((diagnostic) => diagnostic.severity === "error")
    );
    const sdkContext = await createCSharpSdkContext(
      createEmitterContext(program)
    );
    const [root] = createModel(sdkContext);
    for (const schema of [
      buildArmProviderSchema(sdkContext, root),
      resolveArmResources(program, sdkContext)
    ]) {
      const ids = [
        ...schema.nonResourceMethods.map((method) => method.methodId),
        ...schema.resources.flatMap((r) =>
          r.metadata.methods.map((method) => method.methodId)
        )
      ];
      ok(
        !ids.some((id) => id.endsWith(".getPoll")),
        "string evidence must not preserve a numeric polling GET"
      );
    }
  });

  it("does not use string evidence for a numeric enum polling path", async () => {
    const program = await typeSpecCompile(
      `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
enum StatusName { a: 1, b: 2 }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getPoll(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putOther(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: string, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
}
`,
      runner
    );
    ok(
      !program.diagnostics.some((diagnostic) => diagnostic.severity === "error")
    );
    const sdkContext = await createCSharpSdkContext(
      createEmitterContext(program)
    );
    const [root] = createModel(sdkContext);
    for (const schema of [
      buildArmProviderSchema(sdkContext, root),
      resolveArmResources(program, sdkContext)
    ]) {
      const ids = [
        ...schema.nonResourceMethods.map((method) => method.methodId),
        ...schema.resources.flatMap((r) =>
          r.metadata.methods.map((method) => method.methodId)
        )
      ];
      ok(
        !ids.some((id) => id.endsWith(".getPoll")),
        "string evidence must not preserve a numeric enum polling GET"
      );
    }
  });

  it("does not use string evidence for a numeric union polling path", async () => {
    const program = await typeSpecCompile(
      `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
union StatusName { int32, float64 }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getPoll(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putOther(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: string, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
}
`,
      runner
    );
    ok(
      !program.diagnostics.some((diagnostic) => diagnostic.severity === "error")
    );
    const sdkContext = await createCSharpSdkContext(
      createEmitterContext(program)
    );
    const get = getAllSdkClients(sdkContext)
      .flatMap((client) => client.methods)
      .find((method) => method.crossLanguageDefinitionId.endsWith(".getPoll"));
    const param = get?.operation.parameters.find(
      (p) => p.kind === "path" && p.serializedName === "statusName"
    );
    strictEqual(param?.type.kind, "union");
    const [root] = createModel(sdkContext);
    for (const schema of [
      buildArmProviderSchema(sdkContext, root),
      resolveArmResources(program, sdkContext)
    ]) {
      const ids = [
        ...schema.nonResourceMethods.map((method) => method.methodId),
        ...schema.resources.flatMap((r) =>
          r.metadata.methods.map((method) => method.methodId)
        )
      ];
      ok(
        !ids.some((id) => id.endsWith(".getPoll")),
        "string evidence must not preserve a numeric union polling GET"
      );
    }
  });

  for (const numeric of [false, true]) {
    it(`uses string evidence for union candidates only when the domain is string-only (${numeric})`, async () => {
      const program = await typeSpecCompile(
        `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
scalar OpenName extends string;
union StatusName { OpenName, ${numeric ? "int32" : 'other: "other"'} }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: string, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
      const get = getAllSdkClients(sdkContext)
        .flatMap((client) => client.methods)
        .find((method) =>
          method.crossLanguageDefinitionId.endsWith(".getStatus")
        );
      const param = get?.operation.parameters.find(
        (p) => p.kind === "path" && p.serializedName === "statusName"
      );
      strictEqual(param?.type.kind, "union");
      const [root] = createModel(sdkContext);
      for (const schema of [
        buildArmProviderSchema(sdkContext, root),
        resolveArmResources(program, sdkContext)
      ]) {
        const ids = [
          ...schema.nonResourceMethods.map((method) => method.methodId),
          ...schema.resources.flatMap((r) =>
            r.metadata.methods.map((method) => method.methodId)
          )
        ];
        strictEqual(
          ids.some((id) => id.endsWith(".getStatus")),
          !numeric
        );
      }
    });
  }

  for (const constrained of [false, true]) {
    it(`checks open union evidence against a string-only union GET (${constrained})`, async () => {
      const program = await typeSpecCompile(
        `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
scalar OpenName extends string;
union StatusName { OpenName, other: "other" }
union OtherName { string, other: "other" }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, ${constrained ? '@pattern("^other$")' : ""} @path statusName: OtherName, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
      for (const schema of [
        buildArmProviderSchema(sdkContext, root),
        resolveArmResources(program, sdkContext)
      ]) {
        const ids = [
          ...schema.nonResourceMethods.map((method) => method.methodId),
          ...schema.resources.flatMap((r) =>
            r.metadata.methods.map((method) => method.methodId)
          )
        ];
        strictEqual(
          ids.some((id) => id.endsWith(".getStatus")),
          !constrained
        );
      }
    });
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    for (const sameQuery of [false, true]) {
      it(`checks fixed query parameter evidence (${detection}, matching: ${sameQuery})`, async () => {
        const program = await typeSpecCompile(
          `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @query kind: "poll"): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @query kind: "${sameQuery ? "poll" : "resource"}", @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
        for (const [name, expected] of [
          ["getStatus", "poll"],
          ["putStatus", sameQuery ? "poll" : "resource"]
        ] as const) {
          const method = methods.find((item) =>
            item.crossLanguageDefinitionId.endsWith(`.${name}`)
          );
          ok(method);
          const query = method.operation.parameters.find(
            (parameter) =>
              parameter.kind === "query" && parameter.serializedName === "kind"
          );
          ok(query && query.type.kind === "constant");
          strictEqual(query.type.value, expected);
        }
        const [root] = createModel(sdkContext);
        const schema =
          detection === "path-driven"
            ? buildArmProviderSchema(sdkContext, root)
            : resolveArmResources(program, sdkContext);
        const ids = [
          ...schema.nonResourceMethods.map((method) => method.methodId),
          ...schema.resources.flatMap((r) =>
            r.metadata.methods.map((method) => method.methodId)
          )
        ];
        strictEqual(
          ids.some((id) => id.endsWith(".getStatus")),
          sameQuery
        );
      });
    }
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    for (const sameQuery of [false, true]) {
      it(`checks fixed enum query parameter evidence (${detection}, matching: ${sameQuery})`, async () => {
        const program = await typeSpecCompile(
          `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
enum QueryKind { poll: "poll", resource: "resource" }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @query kind: QueryKind.poll): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @query kind: QueryKind.${sameQuery ? "poll" : "resource"}, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
        for (const [name, expected] of [
          ["getStatus", "poll"],
          ["putStatus", sameQuery ? "poll" : "resource"]
        ] as const) {
          const method = methods.find((item) =>
            item.crossLanguageDefinitionId.endsWith(`.${name}`)
          );
          ok(method);
          const query = method.operation.parameters.find(
            (parameter) =>
              parameter.kind === "query" && parameter.serializedName === "kind"
          );
          ok(
            query &&
              (query.type.kind === "constant" ||
                query.type.kind === "enumvalue")
          );
          strictEqual(query.type.value, expected);
        }
        const [root] = createModel(sdkContext);
        const schema =
          detection === "path-driven"
            ? buildArmProviderSchema(sdkContext, root)
            : resolveArmResources(program, sdkContext);
        const ids = [
          ...schema.nonResourceMethods.map((method) => method.methodId),
          ...schema.resources.flatMap((r) =>
            r.metadata.methods.map((method) => method.methodId)
          )
        ];
        strictEqual(
          ids.some((id) => id.endsWith(".getStatus")),
          sameQuery
        );
      });
    }
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    for (const sameQuery of [false, true]) {
      it(`checks single-value enum query evidence (${detection}, matching: ${sameQuery})`, async () => {
        const program = await typeSpecCompile(
          `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
enum PollKind { poll: "poll" }
enum ResourceKind { resource: "resource" }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @query kind: PollKind): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @query kind: ${sameQuery ? "PollKind" : "ResourceKind"}, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
        for (const [name, expected] of [
          ["getStatus", "poll"],
          ["putStatus", sameQuery ? "poll" : "resource"]
        ] as const) {
          const method = methods.find((item) =>
            item.crossLanguageDefinitionId.endsWith(`.${name}`)
          );
          ok(method);
          const query = method.operation.parameters.find(
            (parameter) =>
              parameter.kind === "query" && parameter.serializedName === "kind"
          );
          ok(
            query &&
              query.type.kind === "enum" &&
              query.type.isFixed &&
              query.type.values.length === 1
          );
          strictEqual(query.type.values[0].value, expected);
        }
        const [root] = createModel(sdkContext);
        const schema =
          detection === "path-driven"
            ? buildArmProviderSchema(sdkContext, root)
            : resolveArmResources(program, sdkContext);
        const ids = [
          ...schema.nonResourceMethods.map((method) => method.methodId),
          ...schema.resources.flatMap((r) =>
            r.metadata.methods.map((method) => method.methodId)
          )
        ];
        strictEqual(
          ids.some((id) => id.endsWith(".getStatus")),
          sameQuery
        );
      });
    }
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    for (const kind of [
      "numeric literal",
      "numeric enum member",
      "string literal"
    ] as const) {
      it(`checks ${kind} against string evidence (${detection})`, async () => {
        const candidateType =
          kind === "numeric literal"
            ? "1"
            : kind === "numeric enum member"
              ? "StatusName.one"
              : '"one"';
        const program = await typeSpecCompile(
          `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
enum StatusName { one: 1, two: 2 }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: ${candidateType}): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: string, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
        const method = getAllSdkClients(sdkContext)
          .flatMap((client) => client.methods)
          .find((item) =>
            item.crossLanguageDefinitionId.endsWith(".getStatus")
          );
        ok(method);
        const parameter = method.operation.parameters.find(
          (item) => item.kind === "path" && item.serializedName === "statusName"
        );
        ok(parameter);
        strictEqual(
          parameter.type.kind,
          kind === "numeric enum member" ? "enumvalue" : "constant"
        );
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
          ids.some((id) => id.endsWith(".getStatus")),
          kind === "string literal"
        );
      });
    }
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    for (const evidenceKind of ["write", "child"] as const) {
      for (const matching of [false, true]) {
        it(`checks numeric literal ${evidenceKind} evidence (${detection}, matching: ${matching})`, async () => {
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
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: 1): ArmResponse<Widget> | ErrorResponse;
  ${
    evidenceKind === "write"
      ? `@put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: ${matching ? 1 : 2}, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;`
      : `@get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}/widgetDetails/{detailName}")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: ${matching ? 1 : 2}, @path detailName: string): ArmResponse<WidgetDetail> | ErrorResponse;`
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
          for (const [name, expected] of [
            ["getStatus", 1],
            ["evidence", matching ? 1 : 2]
          ] as const) {
            const method = methods.find((item) =>
              item.crossLanguageDefinitionId.endsWith(`.${name}`)
            );
            ok(method);
            const parameter = method.operation.parameters.find(
              (item) =>
                item.kind === "path" && item.serializedName === "statusName"
            );
            ok(parameter && parameter.type.kind === "constant");
            strictEqual(parameter.type.value, expected);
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
          strictEqual(
            ids.some((id) => id.endsWith(".getStatus")),
            matching
          );
        });
      }
    }
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    for (const sameQuery of [false, true]) {
      it(`checks multi-value enum query evidence (${detection}, matching: ${sameQuery})`, async () => {
        const program = await typeSpecCompile(
          `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
enum PollKind { a: "pollA", b: "pollB" }
enum ResourceKind { a: "resourceA", b: "resourceB" }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @query kind: PollKind): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @query kind: ${sameQuery ? "PollKind" : "ResourceKind"}, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
        for (const name of ["getStatus", "putStatus"]) {
          const method = methods.find((item) =>
            item.crossLanguageDefinitionId.endsWith(`.${name}`)
          );
          ok(method);
          const query = method.operation.parameters.find(
            (parameter) =>
              parameter.kind === "query" && parameter.serializedName === "kind"
          );
          ok(
            query &&
              query.type.kind === "enum" &&
              query.type.isFixed &&
              query.type.values.length === 2
          );
        }
        const [root] = createModel(sdkContext);
        const schema =
          detection === "path-driven"
            ? buildArmProviderSchema(sdkContext, root)
            : resolveArmResources(program, sdkContext);
        const ids = [
          ...schema.nonResourceMethods.map((method) => method.methodId),
          ...schema.resources.flatMap((r) =>
            r.metadata.methods.map((method) => method.methodId)
          )
        ];
        strictEqual(
          ids.some((id) => id.endsWith(".getStatus")),
          sameQuery
        );
      });
    }
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    for (const evidenceKind of [
      "matching",
      "conflicting",
      "missing"
    ] as const) {
      it(`checks constrained query evidence (${detection}, ${evidenceKind})`, async () => {
        const program = await typeSpecCompile(
          `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @pattern("^poll$") @query kind: string): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, ${evidenceKind === "missing" ? "" : `@pattern("^${evidenceKind === "matching" ? "poll" : "resource"}$") @query kind: string,`} @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
        const get = methods.find((item) =>
          item.crossLanguageDefinitionId.endsWith(".getStatus")
        );
        ok(get);
        const query = get.operation.parameters.find(
          (parameter) =>
            parameter.kind === "query" && parameter.serializedName === "kind"
        );
        ok(query?.__raw);
        strictEqual(getPattern(program, query.__raw), "^poll$");
        const [root] = createModel(sdkContext);
        const schema =
          detection === "path-driven"
            ? buildArmProviderSchema(sdkContext, root)
            : resolveArmResources(program, sdkContext);
        const ids = [
          ...schema.nonResourceMethods.map((method) => method.methodId),
          ...schema.resources.flatMap((r) =>
            r.metadata.methods.map((method) => method.methodId)
          )
        ];
        strictEqual(
          ids.some((id) => id.endsWith(".getStatus")),
          evidenceKind === "matching"
        );
      });
    }
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    for (const kind of ["inherited string", "numeric"] as const) {
      for (const matching of [false, true]) {
        it(`checks ${kind} query constraints (${detection}, matching: ${matching})`, async () => {
          const program = await typeSpecCompile(
            `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
@pattern("^poll$") scalar PollKind extends string;
@pattern("^resource$") scalar ResourceKind extends string;
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, ${kind === "numeric" ? "@minValue(1) @maxValue(5) @query kind: int32" : "@query kind: PollKind"}): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, ${kind === "numeric" ? `${matching ? "@minValue(1) @maxValue(5)" : "@minValue(20) @maxValue(30)"} @query kind: int32` : `@query kind: ${matching ? "PollKind" : "ResourceKind"}`}, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
            ...schema.resources.flatMap((r) =>
              r.metadata.methods.map((method) => method.methodId)
            )
          ];
          strictEqual(
            ids.some((id) => id.endsWith(".getStatus")),
            matching
          );
        });
      }
    }
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    for (const matching of [false, true]) {
      it(`checks large fixed numeric query values (${detection}, matching: ${matching})`, async () => {
        const program = await typeSpecCompile(
          `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @query kind: 9007199254740992): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @query kind: ${matching ? "9007199254740992" : "9007199254740993"}, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
        for (const name of ["getStatus", "putStatus"]) {
          const method = methods.find((item) =>
            item.crossLanguageDefinitionId.endsWith(`.${name}`)
          );
          ok(method);
          const query = method.operation.parameters.find(
            (parameter) =>
              parameter.kind === "query" && parameter.serializedName === "kind"
          );
          ok(
            query &&
              query.type.kind === "constant" &&
              query.__raw?.type.kind === "Number"
          );
          const node = query.__raw.node;
          ok(
            node &&
              "value" in node &&
              node.value &&
              "valueAsString" in node.value
          );
          strictEqual(
            node.value.valueAsString,
            name === "getStatus" || matching
              ? "9007199254740992"
              : "9007199254740993"
          );
        }
        const [root] = createModel(sdkContext);
        const schema =
          detection === "path-driven"
            ? buildArmProviderSchema(sdkContext, root)
            : resolveArmResources(program, sdkContext);
        const ids = [
          ...schema.nonResourceMethods.map((method) => method.methodId),
          ...schema.resources.flatMap((r) =>
            r.metadata.methods.map((method) => method.methodId)
          )
        ];
        strictEqual(
          ids.some((id) => id.endsWith(".getStatus")),
          matching
        );
      });
    }
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    it(`rejects unsafe fixed numeric query evidence without a direct source token (${detection})`, async () => {
      const program = await typeSpecCompile(
        `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
alias Large = 9007199254740992;
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getPoll(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @query kind: Large): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string, @query kind: Large, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
      const method = getAllSdkClients(sdkContext)
        .flatMap((client) => client.methods)
        .find((item) => item.crossLanguageDefinitionId.endsWith(".getPoll"));
      ok(method);
      const query = method.operation.parameters.find(
        (parameter) =>
          parameter.kind === "query" && parameter.serializedName === "kind"
      );
      ok(
        query &&
          query.type.kind === "constant" &&
          typeof query.type.value === "number" &&
          !Number.isSafeInteger(query.type.value)
      );
      const [root] = createModel(sdkContext);
      const schema =
        detection === "path-driven"
          ? buildArmProviderSchema(sdkContext, root)
          : resolveArmResources(program, sdkContext);
      const ids = [
        ...schema.nonResourceMethods.map((method) => method.methodId),
        ...schema.resources.flatMap((r) =>
          r.metadata.methods.map((method) => method.methodId)
        )
      ];
      ok(!ids.some((id) => id.endsWith(".getPoll")));
    });
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    for (const evidenceKind of ["write", "child"] as const) {
      for (const matching of [false, true]) {
        it(`checks large numeric literal ${evidenceKind} paths (${detection}, matching: ${matching})`, async () => {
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
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: 9007199254740992): ArmResponse<Widget> | ErrorResponse;
  ${
    evidenceKind === "write"
      ? `@put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: ${matching ? "9007199254740992" : "9007199254740993"}, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;`
      : `@get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}/widgetDetails/{detailName}")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: ${matching ? "9007199254740992" : "9007199254740993"}, @path detailName: string): ArmResponse<WidgetDetail> | ErrorResponse;`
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
          for (const [name, expected] of [
            ["getStatus", "9007199254740992"],
            ["evidence", matching ? "9007199254740992" : "9007199254740993"]
          ] as const) {
            const method = methods.find((item) =>
              item.crossLanguageDefinitionId.endsWith(`.${name}`)
            );
            ok(method);
            const parameter = method.operation.parameters.find(
              (item) =>
                item.kind === "path" && item.serializedName === "statusName"
            );
            ok(
              parameter &&
                parameter.type.kind === "constant" &&
                parameter.__raw?.node
            );
            const node = parameter.__raw.node;
            ok("value" in node && node.value && "valueAsString" in node.value);
            strictEqual(node.value.valueAsString, expected);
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
          strictEqual(
            ids.some((id) => id.endsWith(".getStatus")),
            matching
          );
        });
      }
    }
  }

  for (const detection of ["path-driven", "resolve-arm-resources"] as const) {
    it(`does not use an unrepresentably large string length as unrestricted evidence (${detection})`, async () => {
      const program = await typeSpecCompile(
        `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
enum StatusName { default: "default" }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getPoll(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: StatusName): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  evidence(...ApiVersionParameter, ...SubscriptionIdParameter, @minLength(9007199254740993) @path statusName: string, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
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
        "constrained evidence must not preserve a polling GET"
      );
    });
  }

  it("preserves a plain resource read with a differently named model segment and matching write", async () => {
    const program = await typeSpecCompile(
      `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  getStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: string): ArmResponse<Widget> | ErrorResponse;
  @put
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationStatuses/{statusName}")
  putStatus(...ApiVersionParameter, ...SubscriptionIdParameter, @path statusName: string, @bodyRoot body: Widget): ArmResponse<Widget> | ErrorResponse;
}
`,
      runner
    );
    ok(
      !program.diagnostics.some((diagnostic) => diagnostic.severity === "error")
    );
    const sdkContext = await createCSharpSdkContext(
      createEmitterContext(program)
    );
    const [root] = createModel(sdkContext);
    const schema = buildArmProviderSchema(sdkContext, root);
    const resource = schema.resources.find((r) =>
      r.metadata.resourceType.endsWith("/operationStatuses")
    );
    ok(resource, "resource must remain available");
    ok(
      resource.metadata.methods.some((method) =>
        method.methodId.endsWith(".getStatus")
      )
    );
    ok(
      resource.metadata.methods.some((method) =>
        method.methodId.endsWith(".putStatus")
      )
    );
    const resolved = resolveArmResources(program, sdkContext);
    const resolvedIds = [
      ...resolved.nonResourceMethods.map((method) => method.methodId),
      ...resolved.resources.flatMap((resource) =>
        resource.metadata.methods.map((method) => method.methodId)
      )
    ];
    ok(resolvedIds.some((id) => id.endsWith(".getStatus")));
    ok(resolvedIds.some((id) => id.endsWith(".putStatus")));
  });

  it("does not treat a nested details GET as a child resource read", async () => {
    const program = await typeSpecCompile(
      `
@subscriptionResource
model Widget is ProxyResource<WidgetProperties> { ...ResourceNameParameter<Widget>; }
model WidgetProperties { value?: string; }
@parentResource(Widget)
model WidgetDetail is ProxyResource<WidgetDetailProperties> { ...ResourceNameParameter<WidgetDetail>; }
model WidgetDetailProperties { value?: string; }
interface Reads {
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}")
  getPoll(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string): ArmResponse<Widget> | ErrorResponse;
  @get
  @route("/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/operationResults/{operationId}/details")
  getDetails(...ApiVersionParameter, ...SubscriptionIdParameter, @path operationId: string): ArmResponse<WidgetDetail> | ErrorResponse;
}
`,
      runner
    );
    ok(
      !program.diagnostics.some((diagnostic) => diagnostic.severity === "error")
    );
    const sdkContext = await createCSharpSdkContext(
      createEmitterContext(program)
    );
    const [root] = createModel(sdkContext);
    const schema = buildArmProviderSchema(sdkContext, root);
    const ids = [
      ...schema.nonResourceMethods.map((method) => method.methodId),
      ...schema.resources.flatMap((resource) =>
        resource.metadata.methods.map((method) => method.methodId)
      )
    ];
    ok(
      !ids.some((id) => id.endsWith(".getPoll")),
      "polling endpoint must remain excluded"
    );
    ok(
      ids.some((id) => id.endsWith(".getDetails")),
      "details operation must remain available"
    );
    const resolved = resolveArmResources(program, sdkContext);
    const resolvedIds = [
      ...resolved.nonResourceMethods.map((method) => method.methodId),
      ...resolved.resources.flatMap((resource) =>
        resource.metadata.methods.map((method) => method.methodId)
      )
    ];
    ok(!resolvedIds.some((id) => id.endsWith(".getPoll")));
    ok(resolvedIds.some((id) => id.endsWith(".getDetails")));
  });

  it("should detect non-resource methods on subscription scope", async () => {
    const program = await typeSpecCompile(
      `
/** Custom operations using ARM provider action templates */
interface SubscriptionOperations {
  /**
   * Validates configuration settings for the subscription.
   */
  @autoRoute
  validateConfiguration is ArmProviderActionSync<
    Request = ValidationRequest,
    Response = ValidationResponse,
    Scope = SubscriptionActionScope
  >;
}

/** Validation request model */
model ValidationRequest {
  /** Configuration to validate */
  configuration: string;
}

/** Validation response model */
model ValidationResponse {
  /** Whether the configuration is valid */
  isValid: boolean;
  
  /** Validation errors if any */
  errors?: string[];
}
`,
      runner
    );

    const context = createEmitterContext(program);
    const sdkContext = await createCSharpSdkContext(context);
    const [root] = createModel(sdkContext);

    // Build ARM provider schema and verify non-resource methods
    const armProviderSchemaResult = buildArmProviderSchema(sdkContext, root);
    ok(armProviderSchemaResult, "Should have ARM provider schema");
    ok(
      armProviderSchemaResult.nonResourceMethods,
      "Should have non-resource methods array"
    );

    const nonResourceMethods = armProviderSchemaResult.nonResourceMethods;
    strictEqual(
      nonResourceMethods.length,
      1,
      "Should have exactly one non-resource method"
    );

    const method = nonResourceMethods[0];
    // The path should be generated from the ARM template
    strictEqual(
      method.operationPath.path,
      "/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/validateConfiguration"
    );
    strictEqual(method.scope.kind, ResourceScopeKind.Subscription);
    ok(method.methodId, "Method should have an ID");

    // Validate using resolveArmResources API - use deep equality to ensure schemas match
    const resolvedSchema = resolveArmResources(program, sdkContext);
    ok(resolvedSchema);

    // Compare the entire schemas using deep equality
    deepStrictEqual(
      normalizeSchemaForComparison(resolvedSchema),
      normalizeSchemaForComparison(armProviderSchemaResult)
    );
  });

  it("should detect non-resource methods on tenant scope", async () => {
    const program = await typeSpecCompile(
      `
/** Tenant-level operations using ARM templates */
interface TenantOperations {
  /**
   * Gets tenant information.
   */
  @autoRoute
  getTenantInfo is ArmProviderActionSync<
    Request = void,
    Response = TenantInfo,
    Scope = TenantActionScope
  >;
  
  /**
   * Updates global settings for the tenant.
   */
  @autoRoute
  updateGlobalSettings is ArmProviderActionSync<
    Request = GlobalSettings,
    Response = GlobalSettings,
    Scope = TenantActionScope
  >;
}

/** Tenant information model */
model TenantInfo {
  /** Tenant ID */
  tenantId: string;
  
  /** Tenant name */
  name: string;
  
  /** Tenant domain */
  domain: string;
}

/** Global settings model */
model GlobalSettings {
  /** Whether feature is enabled globally */
  featureEnabled: boolean;
  
  /** Global configuration */
  configuration: Record<string>;
}
`,
      runner
    );

    const context = createEmitterContext(program);
    const sdkContext = await createCSharpSdkContext(context);
    const [root] = createModel(sdkContext);
    const armProviderSchemaResult = buildArmProviderSchema(sdkContext, root);

    ok(armProviderSchemaResult, "Should have ARM provider schema");
    ok(
      armProviderSchemaResult.nonResourceMethods,
      "Should have non-resource methods array"
    );
    const nonResourceMethods = armProviderSchemaResult.nonResourceMethods;
    strictEqual(
      nonResourceMethods.length,
      2,
      "Should have exactly two non-resource methods"
    );

    // All tenant-scope methods should have Tenant scope
    nonResourceMethods.forEach((method: any) => {
      strictEqual(
        method.scope.kind,
        ResourceScopeKind.Tenant,
        `Method ${method.operationPath.path} should have Tenant scope`
      );
    });

    // Verify specific paths
    const tenantInfoMethod = nonResourceMethods.find(
      (m: any) =>
        m.operationPath.path ===
        "/providers/Microsoft.ContosoProviderHub/getTenantInfo"
    );
    ok(tenantInfoMethod, "Should find tenantInfo method");

    const globalSettingsMethod = nonResourceMethods.find(
      (m: any) =>
        m.operationPath.path ===
        "/providers/Microsoft.ContosoProviderHub/updateGlobalSettings"
    );
    ok(globalSettingsMethod, "Should find globalSettings method");

    // Validate using resolveArmResources API - use deep equality to ensure schemas match
    const resolvedSchema = resolveArmResources(program, sdkContext);
    ok(resolvedSchema);

    // Compare the entire schemas using deep equality
    deepStrictEqual(
      normalizeSchemaForComparison(resolvedSchema),
      normalizeSchemaForComparison(armProviderSchemaResult)
    );
  });

  it("should not detect ARM resource operations as non-resource methods", async () => {
    const program = await typeSpecCompile(
      `
/** A standard ARM resource */
model Employee is TrackedResource<EmployeeProperties> {
  ...ResourceNameParameter<Employee>;
}

/** Employee properties */
model EmployeeProperties {
  /** Age of employee */
  age?: int32;
  
  /** City of employee */
  city?: string;
}

/** Standard ARM resource operations */
@armResourceOperations
interface Employees {
  get is ArmResourceRead<Employee>;
  createOrUpdate is ArmResourceCreateOrReplaceAsync<Employee>;
  update is ArmCustomPatchSync<
    Employee,
    Azure.ResourceManager.Foundations.ResourceUpdateModel<Employee, EmployeeProperties>
  >;
  delete is ArmResourceDeleteWithoutOkAsync<Employee>;
  listByResourceGroup is ArmResourceListByParent<Employee>;
  listBySubscription is ArmListBySubscription<Employee>;
}
`,
      runner
    );

    const context = createEmitterContext(program);
    const sdkContext = await createCSharpSdkContext(context);
    const [root] = createModel(sdkContext);
    const armProviderSchemaResult = buildArmProviderSchema(sdkContext, root);

    // Should not have non-resource methods since all methods are standard ARM operations
    ok(armProviderSchemaResult, "Should have ARM provider schema");
    const nonResourceMethods = armProviderSchemaResult.nonResourceMethods;
    strictEqual(
      nonResourceMethods.length,
      0,
      "Should have no non-resource methods for standard ARM operations"
    );

    // Validate using resolveArmResources API - use deep equality to ensure schemas match
    const resolvedSchema = resolveArmResources(program, sdkContext);
    ok(resolvedSchema);

    // Compare the entire schemas using deep equality
    deepStrictEqual(
      normalizeSchemaForComparison(resolvedSchema),
      normalizeSchemaForComparison(armProviderSchemaResult)
    );
  });

  it("should detect mixed resource and non-resource methods", async () => {
    const program = await typeSpecCompile(
      `
/** A standard ARM resource */
model Employee is TrackedResource<EmployeeProperties> {
  ...ResourceNameParameter<Employee>;
}

/** Employee properties */
model EmployeeProperties {
  /** Age of employee */
  age?: int32;
  
  /** City of employee */
  city?: string;
}

/** Standard ARM resource operations */
@armResourceOperations
interface Employees {
  get is ArmResourceRead<Employee>;
  createOrUpdate is ArmResourceCreateOrReplaceAsync<Employee>;
}

/** Custom non-resource operations using ARM templates */
interface CustomOperations {
  /**
   * Bulk imports employees to the subscription.
   */
  @autoRoute
  bulkImportEmployees is ArmProviderActionSync<
    Request = BulkImportRequest,
    Response = BulkImportResponse,
    Scope = SubscriptionActionScope
  >;
  
  /**
   * Migrates employees between resource groups.
   */
  @autoRoute
  migrateEmployees is ArmProviderActionSync<
    Request = MigrationRequest,
    Response = MigrationResponse,
    Scope = TenantActionScope
  >;
}

/** Bulk import request */
model BulkImportRequest {
  /** Employees to import */
  employees: Employee[];
}

/** Bulk import response */
model BulkImportResponse {
  /** Number of employees imported */
  importedCount: int32;
  
  /** Import errors */
  errors?: string[];
}

/** Migration request */
model MigrationRequest {
  /** Source resource group */
  sourceResourceGroup: string;
  
  /** Target resource group */
  targetResourceGroup: string;
}

/** Migration response */
model MigrationResponse {
  /** Migration job ID */
  jobId: string;
  
  /** Migration status */
  status: string;
}
`,
      runner
    );

    const context = createEmitterContext(program);
    const sdkContext = await createCSharpSdkContext(context);
    const [root] = createModel(sdkContext);
    const armProviderSchemaResult = buildArmProviderSchema(sdkContext, root);

    ok(armProviderSchemaResult, "Should have ARM provider schema");
    ok(
      armProviderSchemaResult.nonResourceMethods,
      "Should have non-resource methods array"
    );
    const nonResourceMethods = armProviderSchemaResult.nonResourceMethods;
    strictEqual(
      nonResourceMethods.length,
      2,
      "Should have exactly two non-resource methods"
    );

    // Check that we have the expected non-resource methods
    const bulkImportMethod = nonResourceMethods.find(
      (m: any) =>
        m.operationPath.path ===
        "/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/bulkImportEmployees"
    );
    ok(bulkImportMethod, "Should find bulk import method");
    strictEqual(bulkImportMethod.scope.kind, ResourceScopeKind.Subscription);

    const migrateMethod = nonResourceMethods.find(
      (m: any) =>
        m.operationPath.path ===
        "/providers/Microsoft.ContosoProviderHub/migrateEmployees"
    );
    ok(migrateMethod, "Should find migrate method");
    strictEqual(migrateMethod.scope.kind, ResourceScopeKind.Tenant);

    // Validate using resolveArmResources API - use deep equality to ensure schemas match
    const resolvedSchema = resolveArmResources(program, sdkContext);
    ok(resolvedSchema);

    // Compare the entire schemas using deep equality
    deepStrictEqual(
      normalizeSchemaForComparison(resolvedSchema),
      normalizeSchemaForComparison(armProviderSchemaResult)
    );
  });

  it("should handle complex operation paths correctly", async () => {
    const program = await typeSpecCompile(
      `
/** Complex custom operations using ARM templates with additional path segments */
interface ComplexOperations {
  /**
   * Validates a workspace configuration.
   */
  @autoRoute
  validateWorkspace is ArmProviderActionSync<
    Request = WorkspaceValidationRequest,
    Response = WorkspaceValidationResponse,
    Scope = SubscriptionActionScope,
    Parameters = {
      @path
      @segment("workspaces")
      workspaceName: string;
    }
  >;
}

/** Workspace validation request */
model WorkspaceValidationRequest {
  /** Validation rules */
  rules: string[];
}

/** Workspace validation response */
model WorkspaceValidationResponse {
  /** Validation passed */
  isValid: boolean;
  
  /** Validation details */
  details: string;
}
`,
      runner
    );

    const context = createEmitterContext(program);
    const sdkContext = await createCSharpSdkContext(context);
    const [root] = createModel(sdkContext);
    const armProviderSchemaResult = buildArmProviderSchema(sdkContext, root);

    ok(armProviderSchemaResult, "Should have ARM provider schema");
    ok(
      armProviderSchemaResult.nonResourceMethods,
      "Should have non-resource methods array"
    );
    const nonResourceMethods = armProviderSchemaResult.nonResourceMethods;
    strictEqual(
      nonResourceMethods.length,
      1,
      "Should have exactly one non-resource method"
    );

    const method = nonResourceMethods[0];
    // The path should be generated from the ARM template with nested segments
    strictEqual(
      method.operationPath.path,
      "/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/workspaces/{workspaceName}/validateWorkspace"
    );
    strictEqual(method.scope.kind, ResourceScopeKind.Subscription);
    ok(method.methodId, "Method should have an ID");

    // Validate using resolveArmResources API - use deep equality to ensure schemas match
    const resolvedSchema = resolveArmResources(program, sdkContext);
    ok(resolvedSchema);

    // Compare the entire schemas using deep equality
    deepStrictEqual(
      normalizeSchemaForComparison(resolvedSchema),
      normalizeSchemaForComparison(armProviderSchemaResult)
    );
  });

  it("should handle methods with query parameters correctly", async () => {
    const program = await typeSpecCompile(
      `
/** Operations with query parameters using ARM templates */
interface QueryOperations {
  /**
   * Searches for resources with query parameters.
   */
  @autoRoute
  searchResources is ArmProviderActionSync<
    Request = void,
    Response = SearchResponse,
    Scope = SubscriptionActionScope,
    Parameters = {
      @path
      @segment("search")
      action: string;
      
      @query searchTerm: string;
      @query maxResults?: int32;
      @query includeMetadata?: boolean;
    }
  >;
}

/** Search response model */
model SearchResponse {
  /** Search results */
  results: SearchResult[];
  
  /** Total count */
  totalCount: int32;
}

/** Search result model */
model SearchResult {
  /** Resource ID */
  resourceId: string;
  
  /** Resource name */
  name: string;
  
  /** Resource type */
  type: string;
}
`,
      runner
    );

    const context = createEmitterContext(program);
    const sdkContext = await createCSharpSdkContext(context);
    const [root] = createModel(sdkContext);
    const armProviderSchemaResult = buildArmProviderSchema(sdkContext, root);

    ok(armProviderSchemaResult, "Should have ARM provider schema");
    ok(
      armProviderSchemaResult.nonResourceMethods,
      "Should have non-resource methods array"
    );
    const nonResourceMethods = armProviderSchemaResult.nonResourceMethods;
    strictEqual(
      nonResourceMethods.length,
      1,
      "Should have exactly one non-resource method"
    );

    const method = nonResourceMethods[0];
    strictEqual(
      method.operationPath.path,
      "/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/search/{action}/searchResources"
    );
    strictEqual(method.scope.kind, ResourceScopeKind.Subscription);

    // Validate using resolveArmResources API - use deep equality to ensure schemas match
    const resolvedSchema = resolveArmResources(program, sdkContext);
    ok(resolvedSchema);

    // Compare the entire schemas using deep equality
    deepStrictEqual(
      normalizeSchemaForComparison(resolvedSchema),
      normalizeSchemaForComparison(armProviderSchemaResult)
    );
  });

  it("should detect ARM provider actions with location parameters", async () => {
    const program = await typeSpecCompile(
      `
/** Operations with location parameters similar to routes.tsp example */
interface LocationBasedOperations {
  /**
   * Runs input conditions against input object metadata properties and designates matched objects in response.
   */
  @autoRoute
  previewActions is ArmProviderActionSync<
    Request = FooPreviewAction,
    Response = FooPreviewAction,
    Scope = SubscriptionActionScope,
    Parameters = {
      @path
      @segment("locations")
      location: Azure.Core.azureLocation;
    }
  >;
}

/** Preview action model */
model FooPreviewAction {
  /** The action to be performed. */
  action: string;

  @visibility(Lifecycle.Read)
  result?: string;
}
`,
      runner
    );

    const context = createEmitterContext(program);
    const sdkContext = await createCSharpSdkContext(context);
    const [root] = createModel(sdkContext);
    const armProviderSchemaResult = buildArmProviderSchema(sdkContext, root);

    ok(armProviderSchemaResult, "Should have ARM provider schema");
    ok(
      armProviderSchemaResult.nonResourceMethods,
      "Should have non-resource methods array"
    );
    const nonResourceMethods = armProviderSchemaResult.nonResourceMethods;
    strictEqual(
      nonResourceMethods.length,
      1,
      "Should have exactly one non-resource method"
    );

    const method = nonResourceMethods[0];
    strictEqual(
      method.operationPath.path,
      "/subscriptions/{subscriptionId}/providers/Microsoft.ContosoProviderHub/locations/{location}/previewActions"
    );
    strictEqual(method.scope.kind, ResourceScopeKind.Subscription);

    // Validate using resolveArmResources API - use deep equality to ensure schemas match
    const resolvedSchema = resolveArmResources(program, sdkContext);
    ok(resolvedSchema);

    // Compare the entire schemas using deep equality
    deepStrictEqual(
      normalizeSchemaForComparison(resolvedSchema),
      normalizeSchemaForComparison(armProviderSchemaResult)
    );
  });

  it("should assign non-resource method to resource when operationPath has resource prefix", async () => {
    const program = await typeSpecCompile(
      `
/** A host pool resource */
model HostPool is TrackedResource<HostPoolProperties> {
  ...ResourceNameParameter<HostPool>;
}

/** Host pool properties */
model HostPoolProperties {
  /** Description */
  description?: string;
}

/** Session host provisioning status response */
model SessionHostProvisioningStatus {
  /** The provisioning status */
  status: string;
}

/** Standard ARM resource operations for HostPool */
@armResourceOperations
interface HostPools {
  get is ArmResourceRead<HostPool>;
  createOrUpdate is ArmResourceCreateOrReplaceAsync<HostPool>;
  delete is ArmResourceDeleteWithoutOkAsync<HostPool>;
  listByResourceGroup is ArmResourceListByParent<HostPool>;
}

/** Non-resource operations that sit under the HostPool path */
interface SessionHostManagementOperations {
  /**
   * Gets provisioning status under a host pool.
   */
  @autoRoute
  @doc("Gets the provisioning status")
  @armResourceAction(HostPool)
  getProvisioningStatus is ArmResourceActionSync<
    HostPool,
    {},
    SessionHostProvisioningStatus
  >;
}
`,
      runner,
      { providerNamespace: "Microsoft.DesktopVirtualization" }
    );

    const context = createEmitterContext(program);
    const sdkContext = await createCSharpSdkContext(context);
    const [root] = createModel(sdkContext);
    const armProviderSchemaResult = buildArmProviderSchema(sdkContext, root);

    ok(armProviderSchemaResult, "Should have ARM provider schema");

    // The non-resource method whose path starts with the HostPool resource path
    // should have been moved into the HostPool resource as an Action
    const hostPoolResource = armProviderSchemaResult.resources.find(
      (r) => r.metadata.resourceName === "HostPool"
    );
    ok(hostPoolResource, "Should find HostPool resource");

    // The resource should have an Action method from the non-resource operation
    const actionMethods = hostPoolResource.metadata.methods.filter(
      (m) => m.kind === ResourceOperationKind.Action
    );
    ok(
      actionMethods.length > 0,
      "HostPool resource should have at least one Action method from the non-resource operation"
    );

    // Validate using resolveArmResources API - use deep equality to ensure schemas match
    const resolvedSchema = resolveArmResources(program, sdkContext);
    ok(resolvedSchema);

    // Compare the entire schemas using deep equality
    deepStrictEqual(
      normalizeSchemaForComparison(resolvedSchema),
      normalizeSchemaForComparison(armProviderSchemaResult)
    );
  });

  it("should assign non-resource method to longest-prefix-matching resource", async () => {
    const program = await typeSpecCompile(
      `
/** A parent resource */
model ParentResource is TrackedResource<ParentResourceProperties> {
  ...ResourceNameParameter<ParentResource>;
}

/** Parent resource properties */
model ParentResourceProperties {
  /** Description */
  description?: string;
}

/** A child resource under the parent */
model ChildResource is ProxyResource<ChildResourceProperties> {
  @key("childResourceName")
  @segment("childResources")
  @path
  @doc("The name of the child resource")
  @visibility(Lifecycle.Read)
  name: string;
}

/** Child resource properties */
model ChildResourceProperties {
  /** Status */
  status?: string;
}

/** Status response */
model StatusResponse {
  /** The status */
  status: string;
}

/** Standard operations for ParentResource */
@armResourceOperations
interface ParentResources {
  get is ArmResourceRead<ParentResource>;
  createOrUpdate is ArmResourceCreateOrReplaceAsync<ParentResource>;
  delete is ArmResourceDeleteWithoutOkAsync<ParentResource>;
  listByResourceGroup is ArmResourceListByParent<ParentResource>;
}

/** Standard operations for ChildResource */
@armResourceOperations
interface ChildResources {
  get is ArmResourceRead<ChildResource>;
  createOrUpdate is ArmResourceCreateOrReplaceSync<ChildResource>;
  delete is ArmResourceDeleteSync<ChildResource>;
  listByParent is ArmResourceListByParent<ChildResource>;
  /** Gets provisioning status under a child resource. */
  @autoRoute
  getProvisioningStatus is ArmResourceActionSync<
    ChildResource,
    {},
    StatusResponse
  >;
}
`,
      runner,
      { providerNamespace: "Microsoft.TestProvider" }
    );

    const context = createEmitterContext(program);
    const sdkContext = await createCSharpSdkContext(context);
    const [root] = createModel(sdkContext);
    const armProviderSchemaResult = buildArmProviderSchema(sdkContext, root);

    ok(armProviderSchemaResult, "Should have ARM provider schema");

    // The child operation with a path that extends the child resource path
    // should be assigned to the ChildResource, not the ParentResource (longest prefix wins)
    const childResource = armProviderSchemaResult.resources.find(
      (r) => r.metadata.resourceName === "ChildResource"
    );
    ok(childResource, "Should find ChildResource");

    const childActionMethods = childResource.metadata.methods.filter(
      (m) => m.kind === ResourceOperationKind.Action
    );
    ok(
      childActionMethods.length > 0,
      "ChildResource should have an Action method"
    );

    // ParentResource should NOT have the action method
    const parentResource = armProviderSchemaResult.resources.find(
      (r) => r.metadata.resourceName === "ParentResource"
    );
    ok(parentResource, "Should find ParentResource");

    const parentActionMethods = parentResource.metadata.methods.filter(
      (m) => m.kind === ResourceOperationKind.Action
    );
    strictEqual(
      parentActionMethods.length,
      0,
      "ParentResource should NOT have the action method (child resource has longer prefix)"
    );

    // Validate using resolveArmResources API - use deep equality to ensure schemas match
    const resolvedSchema = resolveArmResources(program, sdkContext);
    ok(resolvedSchema);

    // Compare the entire schemas using deep equality
    deepStrictEqual(
      normalizeSchemaForComparison(resolvedSchema),
      normalizeSchemaForComparison(armProviderSchemaResult)
    );
  });
});
