// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License. See License.txt in the project root for license information.

import { EmitContext } from "@typespec/compiler";

import { emitAzureCodeModel } from "@azure-typespec/http-client-csharp";
import {
  azureSDKContextOptions,
  flattenPropertyDecorator,
  setHasClientNameOverride
} from "./sdk-context-options.js";
import { updateClients } from "./resource-detection.js";
import { DecoratorInfo } from "@azure-tools/typespec-client-generator-core";
import {
  AzureMgmtEmitterOptions,
  filterSuppressedDiagnostics
} from "./options.js";
import { transformSubscriptionIdParameters } from "./subscription-id-transformer.js";
import {
  deduplicateApiVersionEnums,
  fixClientApiVersions
} from "./api-version-fixer.js";
import type {
  CodeModel,
  CodeModelMutator,
  CSharpEmitterContext
} from "./code-model-types.js";
import { ArmProviderSchema } from "./resource-metadata.js";
import { removeReferenceIdsFromUnknownValues } from "./reference-metadata-sanitizer.js";
import { markApiVersionOverrides } from "./api-version-override.js";

export type ManagementCodeModelTransformer = (
  codeModel: CodeModel,
  sdkContext: CSharpEmitterContext,
  armProviderSchema: ArmProviderSchema
) => CodeModel;

export async function emitManagementCodeModel(
  context: EmitContext<AzureMgmtEmitterOptions>,
  transform?: ManagementCodeModelTransformer
) {
  context.options["generator-name"] ??= "ManagementClientGenerator";
  context.options["emitter-extension-path"] ??= import.meta.url;
  context.options["sdk-context-options"] ??= azureSDKContextOptions;
  context.options["model-namespace"] ??= true;
  // Preserve ARM template names and existing CodeGenType bindings. TCGC's
  // newer friendly-name substitution uses scoped client names by default;
  // management keeps source-based template names, not a second naming pass.
  const emitContext = {
    ...context,
    options: {
      ...context.options,
      "use-client-name-for-friendly-name-source": false
    }
  };
  const [, diagnostics] = await emitAzureCodeModel(
    emitContext,
    updateCodeModel
  );
  context.program.reportDiagnostics(filterSuppressedDiagnostics(diagnostics));

  function updateCodeModel(
    codeModel: CodeModel,
    sdkContext: CSharpEmitterContext
  ): ReturnType<CodeModelMutator> {
    // Transform subscriptionId parameters from client scope to method scope
    // This must happen before other transformations that may depend on method parameters
    transformSubscriptionIdParameters(codeModel);

    // Deduplicate ApiVersionEnum enums to work around base generator crash
    // when multiple services share the same namespace.
    // https://github.com/microsoft/typespec/issues/10055
    deduplicateApiVersionEnums(codeModel);

    // Fix clients with empty apiVersions by inferring from their methods.
    // In TCGC's hierarchical client model, parent clients don't carry apiVersions — child clients
    // inherit from parents. In mgmt SDK we flatten the hierarchy, so we infer from methods instead.
    fixClientApiVersions(codeModel, sdkContext);

    const armProviderSchema = updateClients(
      codeModel,
      sdkContext,
      context.options
    );
    markApiVersionOverrides(codeModel, sdkContext);
    setFlattenProperty(codeModel, sdkContext);
    setHasClientNameOverride(codeModel, sdkContext);
    removeReferenceIdsFromUnknownValues(codeModel);
    removeConstructorRequirednessOverrides(codeModel);
    return transform?.(codeModel, sdkContext, armProviderSchema) ?? codeModel;
  }
}

export async function $onEmit(context: EmitContext<AzureMgmtEmitterOptions>) {
  return emitManagementCodeModel(context);
}

export function removeConstructorRequirednessOverrides(
  codeModel: CodeModel
): void {
  // Temporarily disable request-aware constructor requiredness to limit management SDK breaking changes.
  // https://github.com/Azure/azure-sdk-for-net/issues/64981
  for (const model of codeModel.models) {
    for (const property of model.properties) {
      delete property.requiredInConstructor;
    }
  }
}

function setFlattenProperty(
  codeModel: CodeModel,
  sdkContext: CSharpEmitterContext
): void {
  for (const model of sdkContext.sdkPackage.models) {
    for (const property of model.properties) {
      if (property.flatten) {
        const flattenPropertyMetadataDecorator: DecoratorInfo = {
          name: flattenPropertyDecorator,
          arguments: {}
        };
        property.decorators.push(flattenPropertyMetadataDecorator);
      }
    }
  }
}
