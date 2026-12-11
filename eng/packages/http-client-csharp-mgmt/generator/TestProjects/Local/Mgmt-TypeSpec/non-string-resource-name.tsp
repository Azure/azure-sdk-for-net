import "@typespec/http";
import "@typespec/rest";
import "@azure-tools/typespec-azure-resource-manager";

using TypeSpec.Http;
using TypeSpec.Rest;
using Azure.ResourceManager;

namespace MgmtTypeSpec;

@doc("A parent job resource with a string name.")
model NumericJob is TrackedResource<NumericJobProperties> {
  ...ResourceNameParameter<
    Resource = NumericJob,
    KeyName = "jobName",
    SegmentName = "numericJobs",
    NamePattern = ""
  >;
}

@doc("Properties of NumericJob.")
model NumericJobProperties {
  @doc("The description of the job.")
  description?: string;
}

@doc("A child resource whose path key parameter is int32 rather than string.")
@parentResource(NumericJob)
model NumericJobVersion is ProxyResource<never> {
  ...ResourceNameParameter<
    Resource = NumericJobVersion,
    KeyName = "jobVersion",
    SegmentName = "versions",
    NamePattern = ""
  >;
}

@doc("A grandchild resource under a resource with an int32 name.")
@parentResource(NumericJobVersion)
model NumericJobVersionStep is ProxyResource<NumericJobVersionStepProperties> {
  ...ResourceNameParameter<
    Resource = NumericJobVersionStep,
    KeyName = "stepName",
    SegmentName = "steps",
    NamePattern = ""
  >;
}

@doc("Properties of NumericJobVersionStep.")
model NumericJobVersionStepProperties {
  @doc("The step id.")
  stepId?: int32;
}

@armResourceOperations
interface NumericJobs {
  get is ArmResourceRead<NumericJob>;
  createOrUpdate is ArmResourceCreateOrReplaceSync<NumericJob>;
  listByResourceGroup is ArmResourceListByParent<NumericJob>;
}

alias NumericJobVersionOps = Azure.ResourceManager.Legacy.LegacyOperations<
  {
    ...ApiVersionParameter;
    ...SubscriptionIdParameter;
    ...ResourceGroupParameter;
    ...Azure.ResourceManager.Legacy.Provider;

    @doc("The name of the job.")
    @path
    @segment("numericJobs")
    @key
    jobName: string;
  },
  {
    @doc("The version of the job to get.")
    @path
    @segment("versions")
    @key
    jobVersion: int32;
  }
>;

@armResourceOperations
interface NumericJobVersions {
  @doc("Gets a job version.")
  get is NumericJobVersionOps.Read<NumericJobVersion>;

  @doc("Gets all versions of a job.")
  listByJob is ArmResourceListByParent<NumericJobVersion>;
}

alias NumericJobVersionStepOps = Azure.ResourceManager.Legacy.LegacyOperations<
  {
    ...ApiVersionParameter;
    ...SubscriptionIdParameter;
    ...ResourceGroupParameter;
    ...Azure.ResourceManager.Legacy.Provider;

    @doc("The name of the job.")
    @path
    @segment("numericJobs")
    @key
    jobName: string;

    @doc("The version of the job.")
    @path
    @segment("versions")
    @key
    jobVersion: int32;
  },
  {
    @doc("The name of the step.")
    @path
    @segment("steps")
    @key
    stepName: string;
  }
>;

@armResourceOperations
interface NumericJobVersionSteps {
  @doc("Gets the specified version of a job step.")
  get is NumericJobVersionStepOps.Read<NumericJobVersionStep>;

  @doc("Gets all steps of a job version.")
  listByVersion is NumericJobVersionStepOps.List<NumericJobVersionStep>;
}

@doc("A fixed integer enum used as a resource name.")
enum NumericJobSlotKind {
  primary: 1,
  secondary: 2,
}

@doc("A child resource whose path key parameter is a fixed integer enum.")
@parentResource(NumericJob)
model NumericJobSlot is ProxyResource<never> {
  ...ResourceNameParameter<
    Resource = NumericJobSlot,
    KeyName = "slotKind",
    SegmentName = "slots",
    NamePattern = ""
  >;
}

alias NumericJobSlotOps = Azure.ResourceManager.Legacy.LegacyOperations<
  {
    ...ApiVersionParameter;
    ...SubscriptionIdParameter;
    ...ResourceGroupParameter;
    ...Azure.ResourceManager.Legacy.Provider;

    @doc("The name of the job.")
    @path
    @segment("numericJobs")
    @key
    jobName: string;
  },
  {
    @doc("The slot kind.")
    @path
    @segment("slots")
    @key
    slotKind: NumericJobSlotKind;
  }
>;

@armResourceOperations
interface NumericJobSlots {
  @doc("Gets a job slot.")
  get is NumericJobSlotOps.Read<NumericJobSlot>;
}
