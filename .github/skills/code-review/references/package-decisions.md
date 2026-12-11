# Package Decisions

<!-- § anchors are shared permalinks: never rename or reuse one, and give each new rule a unique name using its section's prefix. -->

Decisions that bind later reviews of one library: commitments a service team made in an earlier
review, approved exceptions to a general rule, and API shapes agreed for a package family. Rules
that apply to every library belong in [repository-rules.md](repository-rules.md) or
[naming-rules.md](naming-rules.md).

## Applying Package Decisions

- <a name="decisions-apply" href="#decisions-apply">§</a> **Apply the owning library's entries to every change in that library, and cite the entry's
  anchor in each finding it produces.** An entry is a repository rule for that one library: it wins
  over the general repository rules and derived conventions, but never relaxes the
  [hard rules](review-quality.md#hard-rules).
- <a name="decisions-settled" href="#decisions-settled">§</a> **An entry settles its point.** Do not re-raise what an entry approves, and treat a change that
  reverses an entry's commitment as a finding even when the pull request never mentions the
  decision.

## Azure.ResourceManager.Compute.BulkActions

- <a name="decisions-bulkactions-compute-vm-types" href="#decisions-bulkactions-compute-vm-types">§</a> **Bulk-create VM models reuse `Azure.ResourceManager.Compute` types instead of copying
  them.** The service team agreed during the 1.0.0 review
  ([#59749](https://github.com/Azure/azure-sdk-for-net/pull/59749)) to keep bulk create in preview
  until its copies of Compute's VM models were replaced, and the 1.2.0 GA review asked for the same
  ([#65536](https://github.com/Azure/azure-sdk-for-net/pull/65536#discussion_r4865476589)). A copy
  here is a public type duplicating a model that `Azure.ResourceManager.Compute.Models` already
  ships, such as `ImageReference`, `StorageAccountType`, or `StorageProfile` (Compute's
  `VirtualMachineStorageProfile`). Flag a change that makes the package's `<Version>` stable while
  copies that no stable release has shipped remain, or that adds, renames, or regenerates a copy
  while the version is stable 🟡. The fix is a C#-scoped `@@alternateType` in `client.tsp` that maps
  the copy to its Compute equivalent, plus a package reference to `Azure.ResourceManager.Compute`,
  when the two are wire-compatible: they read and write the same JSON, and the Compute type keeps
  every unknown value the copy keeps. A copy without a wire-compatible equivalent, such as
  `CachingType`, whose Compute counterpart is a closed `enum` that throws on unknown values, stays
  in this package under a package prefix so its name doesn't collide. Renaming or prefixing a copy
  that has a wire-compatible equivalent does not satisfy this entry; if the generator can't map to
  another package's types, the alternative needs a revised entry. Models Compute does not expose
  publicly, such as `BulkActionVMProperties`, stay in this package. Remove this entry when every
  copy is mapped or prefixed. If a stable release ships the copies first, replacing them becomes a
  breaking change, so revise this entry instead of flagging them.

## Azure.ResourceManager.ComputeSchedule

- <a name="decisions-computeschedule-compute-vm-types" href="#decisions-computeschedule-compute-vm-types">§</a> **VM models reuse `Azure.ResourceManager.Compute` types instead of copying them.** The
  copies of Compute's VM models added in
  [#58666](https://github.com/Azure/azure-sdk-for-net/pull/58666) were
  [accepted for the 1.2.0 betas](https://github.com/Azure/azure-sdk-for-net/pull/58666#pullrequestreview-4223108475)
  so the beta could ship, which deferred a dependency on `Azure.ResourceManager.Compute` to GA.
  [Reuse is required](https://github.com/Azure/azure-sdk-for-net/pull/65539#discussion_r4880818091)
  wherever a copy has a wire-compatible Compute equivalent, so customers can use both packages
  without duplicate types. A copy here is a public type duplicating a model that
  `Azure.ResourceManager.Compute.Models` already ships. Flag a change that makes the package's
  `<Version>` stable while copies that no stable release has shipped remain, or that adds, renames,
  or regenerates a copy while the version is stable 🟡. The fix is a C#-scoped `@@alternateType` in
  `client.tsp` that maps the copy to its Compute equivalent, plus a package reference to
  `Azure.ResourceManager.Compute`, when the two are wire-compatible: they read and write the same
  JSON, and the Compute type keeps every unknown value the copy keeps. A copy without a
  wire-compatible equivalent stays in this package under a package prefix so its name doesn't
  collide. Remove this entry when every copy is mapped or prefixed.
