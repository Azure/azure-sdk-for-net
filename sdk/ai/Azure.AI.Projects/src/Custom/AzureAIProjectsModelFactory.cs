// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

// TODO: Remove this workaround once https://github.com/microsoft/typespec/issues/12854 is resolved.
global using MemoryItemKind = Azure.AI.Projects.Memory.MemoryItemKind;

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Azure.AI.Projects.Evaluation;

namespace Azure.AI.Projects
{
    [CodeGenType("ProjectsModelFactory")]
    public partial class AzureAIProjectsModelFactory
    {
        /// <summary> Represents a target specifying an Azure AI agent. </summary>
        /// <param name="name"> The unique identifier of the Azure AI agent. </param>
        /// <param name="version"> The version of the Azure AI agent. </param>
        /// <param name="toolDescriptions"> The parameters used to control the sampling behavior of the agent during text generation. </param>
        /// <returns> A new <see cref="Evaluation.AzureAIAgentTarget"/> instance for mocking. </returns>
        [Experimental("AAIP002")]
        public static AzureAIAgentTarget AzureAIAgentTarget(string name = default, string version = default, IEnumerable<ToolDescription> toolDescriptions = default)
        {
            toolDescriptions ??= new ChangeTrackingList<ToolDescription>();

            return new AzureAIAgentTarget("azure_ai_agent", additionalBinaryDataProperties: null, name, version, [.. toolDescriptions], []);
        }

        /// <summary> Rubric-based evaluator definition — stores dimensions produced by the generate API. Used for both quality and safety evaluators. </summary>
        /// <param name="initParameters"> The JSON schema (Draft 2020-12) for the evaluator's input parameters. This includes parameters like type, properties, required. </param>
        /// <param name="dataSchema"> The JSON schema (Draft 2020-12) for the evaluator's input data. This includes parameters like type, properties, required. </param>
        /// <param name="metrics"> List of output metrics produced by this evaluator. </param>
        /// <param name="dimensions"> The set of dimensions — the scoring blueprint used by the LLM judge. Quality evaluators include a non-editable residual dimension with id 'general_quality' (always_applicable: true); safety evaluators include 'general_policy_compliance'. Both use the same Dimension structure. </param>
        /// <param name="passThreshold"> Pass/fail threshold for the aggregate rubric score, on the same normalized 0.0-1.0 scale as the emitted `score`. When the runtime weighted average meets or exceeds this value, the result is `pass`. Defaults to 0.5 (equivalent to a raw 1-5 weighted average of 3.0). The 'any dimension scored 1 → fail' rule still applies regardless of this threshold. </param>
        /// <returns> A new <see cref="Evaluation.RubricBasedEvaluatorDefinition"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Experimental("AAIP001")]
        public static RubricBasedEvaluatorDefinition RubricBasedEvaluatorDefinition(BinaryData initParameters, BinaryData dataSchema, IDictionary<string, EvaluatorMetric> metrics, IEnumerable<EvaluationsDimension> dimensions, float? passThreshold)
        {
            return RubricBasedEvaluatorDefinition(initParameters: initParameters, dataSchema: dataSchema, metrics: metrics, dimensions: dimensions, passThreshold: passThreshold, scoring: default);
        }

        /// <summary> Caller-supplied inputs for an evaluator generation job. </summary>
        /// <param name="sources"> Source materials for generation — agent descriptions, prompts, traces, or datasets. Each entry is an `EvaluatorGenerationJobSource` variant discriminated by `type`. </param>
        /// <param name="model"> The LLM model to use for rubric generation (e.g., 'gpt-4o'). Required — users must provide their own model rather than relying on service-owned capacity. </param>
        /// <param name="evaluatorName"> The evaluator name (immutable identifier). 1-256 characters; allowed characters are ASCII letters, digits, underscore (`_`), period (`.`), tilde (`~`), and hyphen (`-`). The prefix `builtin.` is reserved for system-managed evaluators and is rejected by the service. If an evaluator with this name already exists in the project (and is rubric-subtype), the service creates a new version under the same name and uses the prior version's `dimensions` as context for incremental improvement (foundation of the post-//build adaptive loop). Old versions remain queryable via `get_version(name, version)`. If the existing evaluator is not a rubric-subtype evaluator (built-in, prompt-based, code-based), the request is rejected with `400 Bad Request`. </param>
        /// <param name="evaluatorDisplayName"> Optional human-friendly display name for the resulting evaluator. Surfaced as `EvaluatorVersion.display_name` on the persisted evaluator. When omitted, the service uses `evaluator_name` as the display name. The `evaluator_` prefix disambiguates this from the immutable `evaluator_name` identifier. </param>
        /// <param name="description"> Optional human-friendly description for the resulting evaluator. Surfaced as `EvaluatorVersion.description` on the persisted evaluator. Typically collected from the UI alongside `evaluator_display_name`. The `evaluator_` prefix disambiguates this from any other description fields on related models. </param>
        /// <returns> A new <see cref="Evaluation.EvaluatorGenerationInputs"/> instance for mocking. </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Experimental("AAIP001")]
        public static EvaluatorGenerationInputs EvaluatorGenerationInputs(IEnumerable<EvaluatorGenerationJobSource> sources, string model, string evaluatorName, string evaluatorDisplayName, string description)
        {
            return EvaluatorGenerationInputs(sources: sources, category: default, model: model, evaluatorName: evaluatorName, evaluatorDisplayName: evaluatorDisplayName, description: description, scoring: default, passThreshold: default, dimensions: default);
        }
    }
}
