import { beforeEach, describe, it } from "vitest";
import {
  createCSharpSdkContext,
  createEmitterContext,
  createEmitterTestHost,
  typeSpecCompile,
  normalizeSchemaForComparison
} from "./test-util.js";
import { TestHost } from "@typespec/compiler/testing";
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

    it(`preserves polling results returning resource models (${detection})`, async () => {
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
      ok(allMethodIds.some((id) => id.endsWith(".getPollingResult")));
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
    it(`keeps an explicitly declared polling-shaped parent and child (${detection})`, async () => {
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
      ids.some((id) => id.endsWith(".getPoll")),
      "resource-returning polling path must remain available"
    );
    const resolved = resolveArmResources(program, sdkContext);
    const resolvedIds = [
      ...resolved.nonResourceMethods.map((method) => method.methodId),
      ...resolved.resources.flatMap((resource) =>
        resource.metadata.methods.map((method) => method.methodId)
      )
    ];
    ok(resolvedIds.some((id) => id.endsWith(".OperationStatuses.get")));
    ok(resolvedIds.some((id) => id.endsWith(".getPoll")));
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

  it("preserves a resource-returning result and its nested details operation", async () => {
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
      ids.some((id) => id.endsWith(".getPoll")),
      "resource-returning result must remain available"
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
    ok(resolvedIds.some((id) => id.endsWith(".getPoll")));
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
