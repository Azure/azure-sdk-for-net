# Property flattening regression mapping

Tracks TypeSpec #12414 and Azure SDK #64277. The original source baseline is
`663cc60ad10ef8d5fdb26244974828b32e0e2116`, as linked by both issues.

## How to read this inventory

- `D` means the same-named integration test in this repository.
- `U` means a behavior-level test in upstream `ScmModelProviderTests.cs` under
  `packages/http-client-csharp/generator/Microsoft.TypeSpec.Generator.ClientModel/test/Providers/ScmModelProvider`.
- All original test and parameter attributes are listed below. Run every case,
  not just one invocation of each method. This source inventory is not a test-run report.
- There are **74 original test methods**: 44 visitor tests and 30 compatibility
  tests. **61 remain downstream**, with no original parameterized cases removed.
  The independent-custom-property test expands from one case to six visibility/nesting
  cases; the compatibility-exemption test retains its original nine cases and adds five.
- The 13 removed reflection-level tests exercised a downstream constructor/factory
  repair pass. Their behavior is now exercised through actual upstream factory
  construction, compilation and/or runtime value routing. This does not authorize
  rewriting arbitrary handwritten factory bodies: custom-method and unknown-evidence
  exemptions remain downstream policy.

## Original test → current integration/upstream coverage

### FlattenPropertyVisitorTests

| Original test | Original cases | Current coverage |
| --- | --- | --- |
| `TestFlattenWithNoPublicConstructorOnNestedModel` | `[Test] ()` | D: same method |
| `TestIsBackwardCompatMethod` | `[Test] ()` | D: same method |
| `TestFlattenedGetterAddsNullGuardForOptionalReadOnlyParent` | `[Test] ()` | D: same method |
| `TestFlattenedGetterReturnsNullableDefaultWhenOptionalParentIsMissing` | `[Test] ()` | D: same method |
| `TestFlattenedDateTimePropertyPreservesOuterLastContractName` | `[Test] ()` | D: same method |
| `TestChainedFlattenedDateTimePropertyPreservesOuterLastContractName` | `[Test] ()` | D: same method |
| `TestSafeFlattenPreservesPublicLastContractWrapperProperty` | `[Test] ()` | D: same method |
| `TestSafeFlattenIgnoresInternalLastContractWrapperProperty` | `[Test] ()` | D: same method |
| `TestFlattenedCollectionPreservesLastContractSetter` | `[Test] ()` | D: same method |
| `TestFlattenedCollectionSkipsDelegationSetterWhenParentCustomCodePreservesSetter` | `[Test] ()` | D: same method |
| `TestFixModelFactoryBackwardCompatOverloadsReordersArguments` | `[Test] ()` | U: `LegacyFlattenFactoryKeepsCurrentOrderAlongsideHistoricalOverload` |
| `TestBackwardCompatNewInstanceConstructsDroppedModelArgument` | `[Test] ()` | U: `LegacyHistoricalFactoryReconstructsUnflattenedModels`<br>U: `HistoricalFactoryPreservesNestedCallerValues` |
| `TestBackwardCompatNewInstanceRebuildsWhenAdditionalPropertiesParameterWasInserted` | `[Test] ()` | U: `HistoricalFactoryPreservesNestedCallerValues`<br>U: `LegacyHistoricalFactoryReconstructsUnflattenedModels` |
| `TestBackwardCompatNewInstanceUnwrapsNullableValueTypeForNestedRequiredValue` | `[Test] ()` | U: `LegacyHistoricalFactoryPreservesNullableDirectValue`<br>U: `LegacyHistoricalNestedCollectionsPreservePresence` |
| `TestBackwardCompatNewInstanceGuardsOptionalRecursiveNestedModel` | `[Test] ()` | U: `LegacyFlattenFactoryPreservesNestedPredicateOrder`<br>U: `LegacyHistoricalNestedCollectionsPreservePresence` |
| `TestBackwardCompatNewInstanceGuardsRecursiveNestedModelFromUnrelatedParentParameters` | `[Test] ()` | U: `LegacyFlattenFactoryPreservesNestedNameResolution`<br>U: `LegacyHistoricalNestedBindingsDoNotGuessDestinations` |
| `TestBackwardCompatNewInstanceSkipsNamedConstructorMismatch` | `[Test] ()` | U: `LegacyHistoricalFactoryUsesSelectedConstructorDefaults` |
| `TestBackwardCompatNewInstanceUsesCombinedNestedParameterNameBeforeResourceName` | `[Test] ()` | U: `LegacyFlattenFactoryPreservesNestedNameResolution`<br>U: `LegacyFactoryHistoricalNamesStayWithinWireBranch` |
| `TestWriterFixesSynthesizedLastContractBackwardCompatNewInstance` | `[Test] ()` | U: `LegacyHistoricalFactoryReconstructsUnflattenedModels`<br>U: `HistoricalFactoryPreservesNestedCallerValues` |
| `TestBackwardCompatDirectListArgumentIsNullCoalesced` | `[Test] ()` | U: `LegacyHistoricalFactoryPreservesOptionalCollectionPresence`<br>U: `LegacyFactoryWithoutFlatteningPreservesLegacyArguments` |
| `TestBackwardCompatNestedArgumentUsesContextualNameBeforeResourceName` | `[Test] ()` | U: `LegacyFlattenFactoryPreservesNestedNameResolution`<br>U: `LegacyFactoryHistoricalNamesStayWithinWireBranch` |
| `TestBackwardCompatNestedArgumentDoesNotUseResourceIdForNestedId` | `[Test] ()` | U: `LegacyFactoryHistoricalNamesStayWithinWireBranch`<br>U: `LegacyHistoricalFactoryDoesNotGuessNestedLeafAlias` |
| `TestBackwardCompatDictionaryArgumentUsesConcreteDictionaryForInterfaceMismatch` | `[Test] ()` | U: `LegacyHistoricalFactoryPreservesOptionalCollectionPresence`<br>U: `LegacyFactoryWithoutFlatteningPreservesLegacyArguments` |
| `TestPropertyFlattenSkipsDynamicPatchProperty` | `[Test] ()` | D: same method |
| `TestSafeFlattenIgnoresDynamicPatchProperty` | `[Test] ()` | D: same method |
| `TestSafeFlattenCountsCustomizedReplacementProperty` | `[Test] ()` | D: same method |
| `TestSafeFlattenCountsIndependentCustomPropertyWithoutWireInfo` | `[Test] ()` | D: same method (expanded cases) |
| `TestFlattenKeepsPublicConstructorWhenAllPropertiesAreOptional` | `[Test] ()` | D: same method |
| `TestFlattenConstructorIncludesOnlyRequiredProperties` | `[Test] ()` | D: same method |
| `TestSafeFlattenSkipsDiscriminatorBaseModel` | `[Test] ()` | D: same method |
| `TestFlattenSkipsObsoletePropertiesFromCustomCode` | `[Test] ()` | D: same method |
| `TestPropertyFlattenSkipsObsoleteWithMultipleProperties` | `[Test] ()` | D: same method |
| `TestSafeFlattenUpdatesDerivedClassCtorParamsAndBaseInitializer` | `[Test] ()` | D: same method |
| `TestFilterAttributesForFlattenDropsWirePath` | `[Test] ()` | D: same method |
| `TestSafeFlattenChainedThreeLevelsEmitsSafeSetter` | `[Test] ()` | D: same method |
| `TestSafeFlattenAppliedByDefaultForSinglePropertyWrapper` | `[Test] ()` | D: same method |
| `TestSafeFlattenSkippedWhenDisableSafeFlattenDecoratorIsTrue` | `[Test] ()` | D: same method |
| `TestSafeFlattenStillAppliedWhenDisableSafeFlattenDecoratorIsFalse` | `[Test] ()` | D: same method |
| `TestSafeFlattenStillAppliedWhenDisableSafeFlattenValueIsStringTrue` | `[Test] ()` | D: same method |
| `TestSafeFlattenStillAppliedForUnrelatedClientOptionDecorator` | `[Test] ()` | D: same method |
| `TestInputLibraryExposesSafeFlattenDisabledModels` | `[Test] ()` | D: same method |
| `TestSafeFlattenStillAppliedWhenDisableSafeFlattenScopeIsNotCSharp` | `[Test] ()` | D: same method |
| `TestSafeFlattenSkippedWhenDisableSafeFlattenHasNoScope` | `[Test] ()` | D: same method |
| `TestFlattenMakesRequiredValueTypeNullable` | `[Test] ()` | D: same method |

### FlattenedCompatibilityTests

| Original test | Original cases | Current coverage |
| --- | --- | --- |
| `RequiredGetterOnlyWrapperPreservesMutableFlattenedCollection` | `[Test] ()` | D: same method |
| `CollectionWrapperInitializerPreservesOptionalAndSerializationStates` | `[Test] ([Values] bool wrapperRequired)` | D: same method |
| `RequiredCollectionWrapperSupportsDirectFlattening` | `[Test] ([Values] bool safeFlatten, [Values] bool dictionary)` | D: same method |
| `CollectionWrapperJsonReaderPreservesWireState` | `[Test] ([Values] bool safeFlatten, [Values] bool dictionary, [Values] bool wrapperRequired)` | D: same method |
| `PreservesHistoricalLeafType` | `[Test] ([Values] bool safeFlatten, [Values] bool previouslyNullable, [Values] bool wrapperRequired, [Values] bool leafRequired)` | D: same method |
| `RestoredConstructorPreservesExactTypesAndValues` | `[Test] ([Values] bool previouslyNullable, [Values] bool wrapperRequired)` | D: same method |
| `SafeFlattenRestoresExactConstructor` | `[Test] ([Values] bool previouslyNullable, [Values] bool wrapperRequired)` | D: same method |
| `MixedHistoricalConstructorNullabilityPreservesAvailableSignatures` | `[Test] ([Values] bool safeFlatten, [Values] bool wrapperRequired, [Values] bool nullableFirst, [Values("none", "custom", "partial-custom", "baseline", "baseline-nullable")] string resolution)` | D: same method |
| `InternalHistoricalLeafDoesNotOverrideCurrentType` | `[Test] ([Values] bool safeFlatten)` | D: same method |
| `FlattenedEnumWithSamePublicTypeDoesNotRequireMapping` | `[Test] ()` | D: same method |
| `FlattenedGenericLeafNullabilityDistinguishesValueTypesButNotReferences` | `[Test] ([Values] bool valueType, [Values] bool nested)` | D: same method |
| `HistoricalConstructorComparesNestedReferenceAnnotationsButKeepsValueNullability` | `[Test] ([Values] bool nullableReference, [Values] bool nullableValue)` | D: same method |
| `RestoredFlattenedEnumConstructorDoesNotRequireMapping` | `[Test] ()` | D: same method |
| `FlattenedTypeChangedFromEnumToStructIsNotConsideredSamePublicType` | `[Test] ()` | D: same method |
| `IncompatibleLeafTypeDoesNotBlockGeneration` | `[Test] ([Values] bool safeFlatten, [Values] bool customized)` | D: same method |
| `LostSafeFlattenedLeafDoesNotBlockGeneration` | `[Test] ([Values(false, true)] bool customProperty, [Values(false, true)] bool acceptedRemoval)` | D: same method |
| `FactoryPreservesNestedValuesWithoutGuessingChangedShapes` | `[TestCase(false)] [TestCase(true)] (bool changedToArray)` | D: same method |
| `FactoryRetainsNonNullableValueTypeOverloadWhenFlattenedWrapperIsOptional` | `[Test] ()` | D: same method |
| `LiftedFactoryDoesNotProduceAmbiguousOptionalOverloads` | `[Test] ()` | D: same method |
| `FactoryRestorationDoesNotDuplicateExistingCSharpSignature` | `[Test] ()` | D: same method |
| `FrameworkBackedFactoryParameterMatchesContractTypeWithSameCSharpName` | `[Test] ()` | D: same method |
| `FactoryPreservesRenamedUriWithSameWireName` | `[Test] ()` | D: same method |
| `FactoryDoesNotGuessBetweenDuplicateSerializedNames` | `[Test] ()` | D: same method |
| `UnmappedFactoryParameterDoesNotBlockGeneration` | `[Test] ([Values] bool customMethod, [Values] bool acceptedRemoval)` | D: same method |
| `FactoryReportsNewlyDiscardedHistoricalValue` | `[TestCase(true, false)] [TestCase(false, false)] [TestCase(true, true)] [TestCase(false, true)] (bool historicallyConsumed, bool metadataOnly)` | D: same method |
| `SkippingUnsafeFactoryKeepsSafeHistoricalOverload` | `[Test] ()` | D: same method |
| `UnsafeFactoryWarnsOnceAndContinuesWithSubsequentOverloads` | `[Test] ()` | D: same method |
| `HistoricalFactoryValidationRespectsExemptionsAndUnknownEvidence` | `[TestCase("custom")] [TestCase("suppressed")] [TestCase("suppressed-type")] [TestCase("preview")] [TestCase("preview-selection")] [TestCase("mismatched-selection")] [TestCase("missing-selection")] [TestCase("alias")] [TestCase("unknown-expression")] (string resolution)` | D: same method (expanded cases) |
| `FactoryGuardAndNamedDefaultDoNotPreserveTheValue` | `[Test] ()` | D: same method |
| `FactoryPreservesNestedRenamedAndConvertedValues` | `[Test] ()` | D: same method |

## Generated fixtures and additional review anchors

The existing `generator/TestProjects/Local/Mgmt-TypeSpec` fixture and its handwritten
customizations remain integration coverage. In particular retain `main.tsp`,
`foo.tsp`, `bar.tsp`, `zoo.tsp`, `redisenterprise.tsp`, `propertyoverride.tsp`,
`flatten-with-customized-property.tsp`, `inherited-flatten-grandparent.tsp`, and
`basetype-cycle-proxy-resource.tsp`. Regenerate with the official unfiltered
`eng/scripts/Generate.ps1`; never hand-edit generated output or relax assertions
to obtain parity.

Recent review regressions additionally cover mapped wire fields, static/nested custom
member collisions, absent constructor inputs, explicit scalar defaults (while
rejecting unsafe collection defaults), historical getter-only leaf types, irregular
pluralization, per-inner-model resource opt-out, and real-compilation WirePath
attribute registration. Historical alias tests cover invalid/duplicate/equivalent
wire paths, converted and collection aliases, shared overload signatures and
preservation of caller-owned whole objects.

Latest-main SDK regeneration must inventory all affected libraries afresh and
record its source/package fingerprint and pinned spec commits. Passing this test
inventory or the local fixtures alone is not full SDK-regeneration acceptance.
