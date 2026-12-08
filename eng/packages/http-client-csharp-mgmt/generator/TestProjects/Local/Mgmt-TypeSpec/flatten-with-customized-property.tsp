import "@azure-tools/typespec-azure-core";
import "@azure-tools/typespec-client-generator-core";
import "@typespec/http-client-csharp";
import "./foo.tsp";

using TypeSpec.Http;
using TypeSpec.Rest;
using Azure.ResourceManager;
using Azure.ClientGenerator.Core;
using Azure.Core;

namespace MgmtTypeSpec;

/**
 * Test case for multi-layer flatten with @flattenProperty where a [CodeGenMember]
 * customization reorders a property, causing constructor parameter mismatch.
 * Reproduces issue https://github.com/Azure/azure-sdk-for-net/issues/55110
 */

/** Single-property model that triggers safe-flatten. */
model SafeFlattenInner {
  @visibility(Lifecycle.Create, Lifecycle.Read)
  selectionType: string;
}

/** A public wire property plus independent internal state supplied by customization. */
model IndependentInternalPropertyModel {
  /** Public value that must remain nested when the model has independent internal state. */
  value?: string;
}

/** Extensible enum type whose property will be overridden via [CodeGenMember]. */
union FlattenChannel {
  string,
  Rapid: "Rapid",
  Stable: "Stable",
}

/**
 * Middle wrapper of a multi-level forwarding chain. It has a required sibling, so it is never
 * valid when created empty, and a safe-flattened single-property child.
 */
model DeepFlattenMiddle {
  /** Required plain reference leaf; explicit flatten keeps lazy-create-and-assign semantics (control). */
  mode: string;

  /** Safe-flattened child (single required reference property). */
  deepInner?: SafeFlattenInner;

  /** Optional sibling that must survive clearing the deep leaf. */
  deepNote?: string;
}

/** Single-property wrapper over a safe-flattened wrapper. */
model DeepFlattenWrapper {
  inner?: SafeFlattenInner;
}

/** Second single-property level, so propagation is forwarded from an already forwarded setter. */
model DeepFlattenChain {
  middle?: DeepFlattenWrapper;
}

/** Required but nullable leaf; null is a legitimate value. */
model NullableLeafWrapper {
  value: string | null;
}

/**
 * Properties model with a safe-flattened sub-model and a customized property.
 * Also marked with @useSystemTextJsonConverter so the generated JsonConverter.Read
 * is verified to call the dynamic-model deserialization overload that takes the raw payload.
 */
@dynamicModel("csharp")
@useSystemTextJsonConverter("csharp")
model MultiFlattenProperties {
  /** Required property that will be customized via [CodeGenMember] to change its position. */
  channel: FlattenChannel;

  /** Property whose type has a single public property, triggering safe-flatten. */
  inner?: SafeFlattenInner;

  /** Additional property after inner to verify it is not skipped. */
  disabled?: boolean;

  /** Must not safe-flatten because its model also has an independent internal property. */
  independentInternal?: IndependentInternalPropertyModel;

  /** Explicitly flattened wrapper: its safe-flattened child is forwarded through two levels, its plain `mode` leaf is the explicit-flatten control. */
  deepMiddle?: DeepFlattenMiddle;

  /** Safe-over-safe forwarding chain. */
  chain?: DeepFlattenChain;

  /** Required nullable leaf behind an optional wrapper. */
  nullableLeaf?: NullableLeafWrapper;

}

@resource("multiFlatten")
@parentResource(Foo)
model MultiFlattenTest is ProxyResource<MultiFlattenProperties> {
  ...ResourceNameParameter<MultiFlattenTest, SegmentName = "multiFlatten">;
}

@armResourceOperations
interface MultiFlattenOps {
  get is ArmResourceRead<MultiFlattenTest>;
  createOrUpdate is ArmResourceCreateOrUpdateAsync<MultiFlattenTest>;
}
