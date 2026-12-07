import "@azure-tools/typespec-client-generator-core";
import "@azure-tools/typespec-liftr-base";
import "@azure-tools/typespec-azure-core";
import "@typespec/http-client-csharp";

using TypeSpec.Http;
using TypeSpec.Rest;
using TypeSpec.Versioning;
using Azure.ResourceManager;
using Azure.ClientGenerator.Core;
using Azure.Core;
using LiftrBase;

namespace MgmtTypeSpec;

@dynamicModel("csharp")
@resource("foos")
model Foo is TrackedResource<FooProperties, false> {
  ...ResourceNameParameter<Foo, SegmentName = "foos">;

  ...ExtendedLocationProperty;

  #suppress "@azure-tools/typespec-azure-core/no-legacy-usage" "Existing usage of legacy type"
  ...Azure.ResourceManager.Legacy.ManagedServiceIdentityV4Property;

  ...ResourcePlanProperty;
}

@useSystemTextJsonConverter("csharp")
model FooProperties {
  /** the service url */
  serviceUrl?: url;

  /** something */
  something: string;

  /** boolean value */
  boolValue?: boolean;

  /** float value */
  floatValue?: float32;

  /** double value */
  doubleValue?: float64;

  prop1: string[];
  prop2?: int32[];

  nestedProperty: NestedFooModel;

  optionalProperty?: SafeFlattenModel;

  /** Test ApplicationProfile flattening scenario */
  vmProfile?: VmProfile;

  /** ETag property for testing etag parameter name generation */
  etag?: Azure.Core.eTag;

  /** WritableSubResource property for testing WritableSubResource type replacement */
  writableSubResourceProp?: WritableSubResourceProp;

  /** Test case for multi-layer safe flatten */
  computeFleetVmProfile?: ComputeFleetVmProfile;
}

model WritableSubResourceProp {
}

model NestedFooModel {
  properties: FooProperties;
}

model SafeFlattenModel {
  flattenedProperty?: string[];
}

// Test case for ApplicationProfile -> GalleryApplications flattening
// This tests that when a suffix (Profile) is stripped, singular/plural matching works correctly
model ApplicationProfile {
  /** Specifies the gallery applications that should be made available */
  galleryApplications?: string[];
}

model VmProfile {
  /** Application profile */
  applicationProfile?: ApplicationProfile;
}

// Test case for multi-layer safe flatten with internal properties
// This should flatten CapacityReservationGroupId all the way up to ComputeFleetVmProfile
// `id` is required so the optional capacityReservationGroup wrapper is a safe-flattened required reference leaf;
// DeepFlattenNullAssignmentTests relies on this for null assignment through the forwarding chain (#63548).
model TestSubResource {
  id: armResourceIdentifier;
}

model CapacityReservationProfile {
  capacityReservationGroup?: TestSubResource;
}

model ComputeFleetVmProfile {
  capacityReservation?: CapacityReservationProfile;
}

/** Provisioning state of the Foo resource. */
union FooProvisioningState {
  string,

  /** The resource is being provisioned. */
  Provisioning: "Provisioning",

  /** The resource has been provisioned successfully. */
  Succeeded: "Succeeded",

  /** The resource provisioning has failed. */
  Failed: "Failed",

  /** The resource provisioning has been canceled. */
  Canceled: "Canceled",
}

@armResourceOperations
interface Foos {
  createOrUpdate is ArmResourceCreateOrUpdateAsync<Foo>;

  get is ArmResourceRead<Foo>;

  delete is ArmResourceDeleteWithoutOkAsync<Foo>;

  list is ArmResourceListByParent<Foo>;

  listBySubscription is ArmListBySubscription<Foo>;

  @action("exportDependencies")
  fooAction is ArmResourceActionAsync<
    Foo,
    FooActionRequest,
    FooActionResult,
    LroHeaders = ArmAsyncOperationHeader<FinalResult = FooActionResult> &
      ArmLroLocationHeader<FinalResult = FooActionResult> &
      Azure.Core.Foundations.RetryAfterHeader
  >;

  @get
  @action("listDependencies")
  listDependencies is ArmResourceActionSync<
    Foo,
    void,
    ArmResponse<FooDependency[]>
  >;

  @action("splitDependencies")
  splitDependencies is ArmResourceActionAsync<
    Foo,
    void,
    FooDependency[]
  >;

  /** Get the provisioning state of a Foo resource. */
  @get
  @action("getProvisioningState")
  getProvisioningState is ArmResourceActionSync<
    Foo,
    void,
    ArmResponse<FooProvisioningState>
  >;

  /** Check whether the named configuration exists. */
  @head
  @action("checkConfiguration")
  @responseAsBool("csharp")
  checkConfiguration is ArmResourceActionSync<
    Foo,
    void,
    OkResponse | NotFoundResponse
  >;

  /** Get raw metadata (Record<unknown>) for a Foo resource. */
  @get
  @action("getMetadata")
  getMetadata is ArmResourceActionSync<
    Foo,
    void,
    ArmResponse<Record<unknown>>
  >;
}

model FooActionRequest {
  id: string;
}

model FooActionResult {
  msg: string;
  error?: Azure.ResourceManager.Foundations.ErrorDetail;
}

model FooDependency {
  dependencyName: string;
  version?: string;
}

@added(Versions.v2024_05_01)
@singleton
model FooSettings is ProxyResource<FooSettingsProperties> {
  @doc("The default Foo settings.")
  @segment("FooSettings")
  @key
  @visibility(Lifecycle.Read)
  @path
  @pattern("^[a-zA-Z0-9-]{3,24}$")
  name: string;
}

@added(Versions.v2024_05_01)
@armResourceOperations
interface FooSettingsOperations {
  get is ArmResourceRead<FooSettings>;
  createOrUpdate is ArmResourceCreateOrReplaceSync<FooSettings>;
  update is ArmCustomPatchSync<
    FooSettings,
    Azure.ResourceManager.Foundations.ResourceUpdateModel<
      FooSettings,
      FooSettingsProperties
    >
  >;
  delete is ArmResourceDeleteSync<FooSettings>;
}

model FooSettingsProperties is BaseResourceProperties {
  accessControlEnabled?: boolean;

  @visibility(Lifecycle.Read)
  metaData?: FooSettingsPropertiesMetaData;
}

model FooSettingsPropertiesMetaData {
  metaDatas?: string[];
}

#suppress "@azure-tools/typespec-client-generator-core/client-option" "RBAC roles for provisioning"
@@clientOption(Foo, "resource-rbac-roles", #{
  FooContributor: "00000000-0000-0000-0000-000000000001",
  FooReader: "00000000-0000-0000-0000-000000000002",
  FooDataOperator: "00000000-0000-0000-0000-000000000003",
}, "csharp");

// Rename the FooSettings SDK class to FooConfiguration. For an ordinary
// (non-expandable) resource, the "resource-name" value is a plain string.
#suppress "@azure-tools/typespec-client-generator-core/client-option" "Customize resource name"
#suppress "@azure-tools/typespec-client-generator-core/client-option-requires-scope" "Customize resource name"
@@clientOption(FooSettingsOperations.get,
  "resource-name",
  "FooConfiguration",
  "csharp"
);
