// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License. See License.txt in the project root for license information.

import { describe, expect, it, vi } from "vitest";
import { createModel } from "@typespec/http-client-csharp";
import {
  emitManagementCodeModel,
  removeConstructorRequirednessOverrides
} from "../src/emitter.js";
import type { CodeModel, InputClient } from "../src/code-model-types.js";
import { traverseClient } from "../src/sdk-client-utils.js";
import {
  createCSharpSdkContext,
  createEmitterContext,
  createEmitterTestHost,
  typeSpecCompile
} from "./test-util.js";

vi.mock("@azure-typespec/http-client-csharp", async (importOriginal) => {
  const original =
    await importOriginal<typeof import("@azure-typespec/http-client-csharp")>();
  return {
    ...original,
    emitAzureCodeModel: async (
      context: Parameters<typeof original.emitAzureCodeModel>[0],
      update: Parameters<typeof original.emitAzureCodeModel>[1]
    ) => {
      const sdkContext = await createCSharpSdkContext(context);
      const [model, diagnostics] = createModel(sdkContext);
      update?.(model, sdkContext);
      return [undefined, diagnostics];
    }
  };
});

describe("Management code model", () => {
  it.each([false, true])(
    "preserves ARM template names without overriding explicit names: %s",
    async (explicitListName) => {
      const host = await createEmitterTestHost();
      const program = await typeSpecCompile(
        `
        model Widget is TrackedResource<WidgetProperties> {
          ...ResourceNameParameter<Widget>;
        }
        model WidgetProperties { value?: string; }
        @@clientName(Widget, "RenamedWidget", "csharp");
        ${explicitListName ? '@clientName("ExplicitList", "csharp") model NamedList is ResourceListResult<Widget>;' : ""}
        @armResourceOperations
        interface Widgets {
          get is ArmResourceRead<Widget>;
          createOrUpdate is ArmResourceCreateOrReplaceSync<Widget>;
          update is ArmCustomPatchSync<
            Widget,
            Azure.ResourceManager.Foundations.ResourceUpdateModel<Widget, WidgetProperties>
          >;
          ${explicitListName ? '@get @route("/explicit") listByResourceGroup(): NamedList' : "listByResourceGroup is ArmResourceListByParent<Widget>"};
        }
        `,
        host
      );
      expect(program.diagnostics.filter((d) => d.severity === "error")).toEqual(
        []
      );
      let emitted: CodeModel | undefined;
      await emitManagementCodeModel(createEmitterContext(program), (model) => {
        emitted = model;
        return model;
      });
      expect(emitted).toBeDefined();
      const names = emitted!.models.map((model) => model.name);
      expect(names).toContain("RenamedWidget");
      expect(names).toContain("WidgetUpdateProperties");
      expect(names).toContain(
        explicitListName ? "ExplicitList" : "WidgetListResult"
      );
      expect(names).not.toContain("RenamedWidgetUpdateProperties");
      expect(names).not.toContain("RenamedWidgetListResult");
    }
  );

  it("preserves model, property, and child-client operation deprecation", async () => {
    const host = await createEmitterTestHost();
    const program = await typeSpecCompile(
      `
      #deprecated "Deprecated resource."
      model Widget is ProxyResource<WidgetProperties> {
        ...ResourceNameParameter<Widget>;
      }

      #deprecated "Deprecated properties."
      model WidgetProperties {
        #deprecated "Deprecated property."
        legacy?: string;
        details?: CurrentDetails;
      }

      model CurrentDetails {
        value?: string;
      }

      interface Widgets {
        #deprecated "Deprecated operation."
        get is ArmResourceRead<Widget>;
      }
      `,
      host
    );
    expect(program.diagnostics.filter((d) => d.severity === "error")).toEqual(
      []
    );

    const context = createEmitterContext(program);
    let original:
      | Parameters<
          NonNullable<Parameters<typeof emitManagementCodeModel>[1]>
        >[0]
      | undefined;
    await emitManagementCodeModel(context, (model) => {
      original = model;
      return model;
    });
    expect(original).toBeDefined();
    if (!original) throw new Error("Management code model was not emitted");
    expect(
      original.models
        .filter((model) => model.deprecation)
        .map((model) => model.deprecation)
    ).toEqual(
      expect.arrayContaining(["Deprecated resource.", "Deprecated properties."])
    );
    expect(original.models.map((model) => model.name)).toContain(
      "CurrentDetails"
    );
    const legacyProperty = original.models
      .flatMap((model) => model.properties)
      .find((property) => property.name === "legacy");
    expect(legacyProperty?.deprecation).toBe("Deprecated property.");
    const clients: InputClient[] = [];
    for (const client of original.clients) {
      traverseClient(client, clients);
    }
    const operations = clients.flatMap((client) =>
      client.methods.map((method) => method.operation)
    );
    expect(
      operations.some(
        (operation) => operation.deprecated === "Deprecated operation."
      )
    ).toBe(true);
  });

  it("removes constructor-requiredness overrides without changing wire requiredness", async () => {
    const host = await createEmitterTestHost();
    const program = await typeSpecCompile(
      `
      model Widget is TrackedResource<WidgetProperties> {
        ...ResourceNameParameter<Widget>;
      }

      model WidgetProperties {
        @visibility(Lifecycle.Read, Lifecycle.Create)
        requiredOnCreate: string;
        alwaysRequired: string;
        optional?: string;
      }

      interface Widgets {
        createOrReplace is ArmResourceCreateOrReplaceSync<Widget>;
      }
      `,
      host
    );
    expect(program.diagnostics.filter((d) => d.severity === "error")).toEqual(
      []
    );

    const context = createEmitterContext(program);
    const sdkContext = await createCSharpSdkContext(context);
    const [original, diagnostics] = createModel(sdkContext);
    expect(diagnostics.filter((d) => d.severity === "error")).toEqual([]);
    const relaxedProperties = original.models
      .flatMap((model) => model.properties)
      .filter((property) => property.requiredInConstructor === false);
    expect(relaxedProperties.map((property) => property.name)).toEqual(
      expect.arrayContaining(["location", "requiredOnCreate"])
    );

    removeConstructorRequirednessOverrides(original);

    const properties = original.models.flatMap((model) => model.properties);
    for (const property of properties) {
      expect(property).not.toHaveProperty("requiredInConstructor");
    }
    for (const name of ["location", "requiredOnCreate", "alwaysRequired"]) {
      expect(
        properties.find((property) => property.name === name)
      ).toMatchObject({ optional: false });
    }
    expect(
      properties.find((property) => property.name === "optional")
    ).toMatchObject({ optional: true });
  });
});
