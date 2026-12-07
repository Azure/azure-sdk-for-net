import "@azure-tools/typespec-azure-core";
import "@azure-tools/typespec-client-generator-core";
import "./foo.tsp";
import "./flatten-with-customized-property.tsp";

using TypeSpec.Http;
using TypeSpec.Rest;
using Azure.ResourceManager;

namespace MgmtTypeSpec;

/**
 * Dedicated fixtures for null assignment through flattened forwarding chains (#63548 / #63609).
 * They are independent of the historical fixtures (TestSubResource, IssueTestNestedConfig, ...), whose
 * optional/required contracts are intentionally left untouched. The only shared type is
 * SafeFlattenInner, reused unchanged as the safe-flattened required reference leaf.
 *
 *   DeepFlattenNullTest (explicit flatten of `properties`)
 *     DeepFlattenNullProperties            required sibling `label`
 *       chain?  -> ChainOuter -> ChainMiddle -> SafeFlattenInner.selectionType   (safe flatten over safe flatten)
 *       middle? -> DeepFlattenNullMiddle   (explicit flatten): required `mode`, optional `note`,
 *                                          and `inner?` -> SafeFlattenInner.selectionType (safe leaf behind explicit)
 *       nullableLeaf? -> NullableLeafWrapper.value (required but nullable leaf: behavior must not change)
 */

/** Single-property wrapper whose only property is a safe-flattened wrapper (safe over safe). */
model DeepFlattenNullChainMiddle {
  /** Safe-flattened required reference leaf holder. */
  inner?: SafeFlattenInner;
}

/** Outer single-property wrapper of the safe-over-safe chain. */
model DeepFlattenNullChainOuter {
  /** Next level of the chain. */
  middle?: DeepFlattenNullChainMiddle;
}

/** Explicitly flattened middle wrapper that has its own siblings. */
model DeepFlattenNullMiddle {
  /** Required plain leaf; its explicit-flatten setter must keep lazy-create-and-assign semantics (control). */
  mode: string;

  /** Optional sibling that must survive clearing the deep leaf. */
  note?: string;

  /** Safe-flattened child (single required reference property). */
  inner?: SafeFlattenInner;
}

/** Single-property wrapper whose leaf is required but nullable; null is a legitimate value here. */
model NullableLeafWrapper {
  value: string | null;
}

/** Properties of the dedicated resource. */
model DeepFlattenNullProperties {
  /** Required sibling of the optional wrappers; an absent wrapper must never be materialized without it. */
  label: string;

  /** Safe-over-safe forwarding chain. */
  chain?: DeepFlattenNullChainOuter;

  /** Explicit flatten wrapper with siblings and a safe-flattened child. */
  middle?: DeepFlattenNullMiddle;

  /** Required nullable reference leaf wrapper. */
  nullableLeaf?: NullableLeafWrapper;
}

@resource("deepFlattenNull")
@parentResource(Foo)
model DeepFlattenNullTest is ProxyResource<DeepFlattenNullProperties> {
  ...ResourceNameParameter<DeepFlattenNullTest, SegmentName = "deepFlattenNull">;
}

@armResourceOperations
interface DeepFlattenNullOps {
  get is ArmResourceRead<DeepFlattenNullTest>;
  createOrUpdate is ArmResourceCreateOrUpdateAsync<DeepFlattenNullTest>;
}

#suppress "deprecated"
@@Azure.ClientGenerator.Core.Legacy.flattenProperty(DeepFlattenNullTest.properties);
#suppress "deprecated"
@@Azure.ClientGenerator.Core.Legacy.flattenProperty(DeepFlattenNullProperties.middle);
