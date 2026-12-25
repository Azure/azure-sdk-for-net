import "@azure-tools/typespec-azure-resource-manager";
import "@azure-tools/typespec-client-generator-core";
import "./PrivateEndpointConnection.tsp";
import "./foo.tsp";
import "./bar.tsp";
import "./baz.tsp";
import "./zoo.tsp";
import "./routes.tsp";
import "./endpoint.tsp";
import "./selfhelp.tsp";
import "./playwright.tsp";
import "./databox.tsp";
import "./hcivm.tsp";
import "./quota.tsp";
import "./networkaction.tsp";
import "./joo.tsp";
import "./workload.tsp";
import "./multiplepaths.tsp";
import "./testresourcetype.tsp";
import "./resourcedata.tsp";
import "./scheduledaction.tsp";
import "./vmgroup.tsp";
import "./chaos.tsp";
import "./redisenterprise.tsp";
import "./propertyoverride.tsp";
import "./sitemanager.tsp";
import "./trafficmanager.tsp";
import "./extensionresources.tsp";
import "./flatten-with-customized-property.tsp";
import "./extensionresourcename.tsp";
import "./delete-final-result.tsp";
import "./custom-base-type-resource.tsp";
import "./testcertificate.tsp";
import "./sharedmodel.tsp";
import "./entityresource.tsp";
import "./sharedparamrepro.tsp";
import "./discriminatedextensionresource.tsp";
import "./inherited-flatten-grandparent.tsp";
import "./basetype-cycle-proxy-resource.tsp";
import "./routedoperations.tsp";
import "./solutions.tsp";
import "./acronym-resource.tsp";
import "./acronymparameters.tsp";
import "./location-singleton.tsp";
using TypeSpec.Versioning;
using Azure.ClientGenerator.Core;
using Azure.ResourceManager;

@armProviderNamespace
@service(#{
  title: "MgmtTestClient",
})
@versioned(Versions)
@armCommonTypesVersion(Azure.ResourceManager.CommonTypes.Versions.v5)
namespace MgmtTypeSpec {

  interface Operations extends Azure.ResourceManager.Operations {}

  /** The available API versions. */
  enum Versions {
    v2024_04_01: "2024-04-01",
    v2024_05_01: "2024-05-01",
  }

  @@clientLocation(Bars.get, "Bar");
  @@clientLocation(Bars.update, "Bar");

  @@clientName(Joos.createOrUpdate::parameters.resource, "parameters");

  @@clientLocation(WorkloadNetworkVmGroups.get, "WorkloadNetworks");
  @@clientLocation(WorkloadNetworkVmGroups.delete, "WorkloadNetworks");
  @@clientLocation(WorkloadNetworkSegments.get, "WorkloadNetworks");
  @@clientLocation(WorkloadNetworkSegments.delete, "WorkloadNetworks");

  @@clientName(WorkloadNetworkVmGroups.get, "GetVmGroup");
  @@clientName(WorkloadNetworkVmGroups.update, "UpdateVmGroup");
  @@clientName(WorkloadNetworkVmGroups.delete, "DeleteVmGroup");
  @@clientName(WorkloadNetworkSegments.get, "GetSegment");
  @@clientName(WorkloadNetworkSegments.update, "UpdateSegment");
  @@clientName(WorkloadNetworkSegments.delete, "DeleteSegment");

  #suppress "deprecated"
  @@Azure.ClientGenerator.Core.Legacy.flattenProperty(BarSettingsResource.flattenedNestedProperty);
  @@Azure.ClientGenerator.Core.Legacy.flattenProperty(Foo.properties);
  #suppress "deprecated"
  @@Azure.ClientGenerator.Core.Legacy.flattenProperty(MultiFlattenTest.properties);
  @@Azure.ClientGenerator.Core.Legacy.flattenProperty(MultiFlattenProperties.deepMiddle);
  #suppress "deprecated"
  @@Azure.ClientGenerator.Core.Legacy.flattenProperty(CycleTestConnectionReference.properties);

  @@alternateType(FooProperties.something, Azure.ResourceManager.Foundations.ManagedServiceIdentity, "csharp");
  @@clientName(Employees.listByParent, "GetEmployees", "csharp");
  @@alternateType(ZooAddressListListResult.value, Azure.ResourceManager.Models.SubResource[], "csharp");
  @@alternateType(Azure.ResourceManager.CommonTypes.PrivateEndpointConnectionProperties.privateEndpoint, Azure.ResourceManager.Models.SubResource, "csharp");
  @@alternateType(FooProperties.writableSubResourceProp, Azure.ResourceManager.Models.WritableSubResource, "csharp");

  // Override client names for legacy ARM types to resolve duplicate-client-name errors
  // with their CommonTypes counterparts.
  // ExtendedLocationOptional has @friendlyName("ExtendedLocation") conflicting with CommonTypes.ExtendedLocation.
  // ManagedServiceIdentityType in Legacy conflicts with CommonTypes.ManagedServiceIdentityType.
  @@clientName(Azure.ResourceManager.Legacy.ExtendedLocationOptional, "ExtendedLocationOptionalModel", "csharp");
  @@clientName(Azure.ResourceManager.Legacy.ManagedServiceIdentityType, "ManagedServiceIdentityTypeV4", "csharp");

  // Verify that resource update model auto-rename respects user-provided @@clientName.
  // Without this decorator, JobResourceUpdateParameter would be auto-renamed to JobResourcePatch.
  @@clientName(JobResourceUpdateParameter, "JobResourceCustomUpdate", "csharp");

  // Verify that subscription-extension list method auto-rename respects user-provided @@clientName.
  // Without this decorator, Zoos.listBySubscription would be auto-renamed to GetZoosAsync/GetZoos
  // on MockableSubscriptionResource (via GetExtensionOperationMethodName).
  @@clientName(Zoos.listBySubscription, "GetZoosCustom", "csharp");
}

// We define this model here to test if the generated code would be replaced by Azure.ResourceManager.Models.SubResource and WritableSubResource via alternateType
namespace Azure.ResourceManager.Models {
  model SubResource { }
  model WritableSubResource { }
}