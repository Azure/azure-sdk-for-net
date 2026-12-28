// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Azure.AI.Projects.Evaluation;

[CodeGenType("AgentClusterInsightRequest")] public partial class AgentClusterInsightRequest { }
[CodeGenType("AgentClusterInsightResult")] public partial class AgentClusterInsightResult { }
[CodeGenType("AgentTaxonomyInput")] public partial class AgentTaxonomyInput { }
[CodeGenType("AttackStrategy")] public readonly partial struct AttackStrategy { }
[CodeGenType("AzureAIModelTarget")] public partial class AzureAIModelTarget { }
[CodeGenType("AzureOpenAIModelConfiguration")] public partial class AzureOpenAIModelConfiguration { }
[CodeGenType("ChartCoordinate")] public partial class ChartCoordinate { }
[CodeGenType("ChatCompletionResponseFormat")] public partial class ChatCompletionResponseFormat { }
[CodeGenType("ChatCompletionResponseFormatType")] public readonly partial struct ChatCompletionResponseFormatType { }
[CodeGenType("ChatCompletionTool")] public partial class ChatCompletionTool { }
[CodeGenType("ClusterInsightResult")] public partial class ClusterInsightResult { }
[CodeGenType("ClusterTokenUsage")] public partial class ClusterTokenUsage { }
[CodeGenType("CompletionsEvalRunDataSource")] public partial class CompletionsEvalRunDataSource { }
[CodeGenType("CompletionsEvalRunInputMessagesItemReference")] public partial class CompletionsEvalRunInputMessagesItemReference { }
[CodeGenType("CompletionsEvalRunInputMessagesTemplate")] public partial class CompletionsEvalRunInputMessagesTemplate { }
[CodeGenType("CompletionsEvalRunSamplingParameters")] public partial class CompletionsEvalRunSamplingParameters { }
[CodeGenType("ContinuousEvaluationRuleAction")] public partial class ContinuousEvaluationRuleAction { }
[CodeGenType("CreateEvalResponsesRunDataSourceInputMessagesTemplateTemplateRole")] public partial struct EvalMessageRole { }
[CodeGenType("CronTrigger")] public partial class CronTrigger { }
[CodeGenType("DailyRecurrenceSchedule")]
public partial class DailyRecurrenceSchedule
{
    /// <summary> Initializes a daily schedule with explicit recurrence hours. </summary>
    /// <param name="hours"> Hours for the recurrence schedule. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="hours"/> is null. </exception>
    public DailyRecurrenceSchedule(IEnumerable<int> hours)
        : this(RecurrenceType.Daily, new Dictionary<string, BinaryData>(), hours?.ToList() ?? throw new ArgumentNullException(nameof(hours)))
    {
    }
}

[CodeGenType("EndpointBasedEvaluatorDefinition")] public partial class EndpointBasedEvaluatorDefinition { }
[CodeGenType("EvalMessage")] public partial class EvalMessage { }
[CodeGenType("EvalResult")] public partial class EvalResult { }
[CodeGenType("EvalRunResultCompareItem")] public partial class EvalRunResultCompareItem { }
[CodeGenType("EvalRunResultComparison")] public partial class EvalRunResultComparison { }
[CodeGenType("EvalRunResultSummary")] public partial class EvalRunResultSummary { }
[CodeGenType("EvaluationComparisonInsightRequest")] public partial class EvaluationComparisonInsightRequest { }
[CodeGenType("EvaluationComparisonInsightResult")] public partial class EvaluationComparisonInsightResult { }
[CodeGenType("EvaluatorCredentialRequest")] public partial class EvaluationCredentialContent { }
[CodeGenType("EvaluationResultSample")] public partial class EvaluationResultSample { }
[CodeGenType("EvaluationRuleAction")] public abstract partial class EvaluationRuleAction { }
[CodeGenType("EvaluationRuleEventType")] public readonly partial struct EvaluationRuleEventType { }
[CodeGenType("EvaluationRuleFilter")] public partial class EvaluationRuleFilter { }
[CodeGenType("EvaluationRules")] public partial class EvaluationRules { }
[CodeGenType("EvaluationRunClusterInsightRequest")] public partial class EvaluationRunClusterInsightRequest { }
[CodeGenType("EvaluationRunClusterInsightResult")] public partial class EvaluationRunClusterInsightResult { }
[CodeGenType("EvaluationScheduleTask")] public partial class EvaluationScheduleTask { }
[CodeGenType("Dimension")]
public partial class EvaluationsDimension
{
    /// <summary> Initializes a rubric dimension with an explicit weight. </summary>
    /// <param name="id"> The dimension identifier. </param>
    /// <param name="description"> What this dimension measures. </param>
    /// <param name="weight"> The configured dimension weight. </param>
    public EvaluationsDimension(string id, string description, int? weight)
        : this(id, description, null, weight, null, null, new Dictionary<string, BinaryData>())
    {
    }
}
[CodeGenType("EvaluationTarget")] public abstract partial class EvaluationTarget { }
[CodeGenType("EvaluationTaxonomies")] public partial class EvaluationTaxonomies { }
[CodeGenType("EvaluationTaxonomy")] public partial class EvaluationTaxonomy { }
[CodeGenType("EvaluationTaxonomyInput")] public abstract partial class EvaluationTaxonomyInput { }
[CodeGenType("EvaluationTaxonomyInputType")] internal readonly partial struct EvaluationTaxonomyInputType { }
[CodeGenType("EvaluatorCategory")] public readonly partial struct EvaluatorCategory { }
[CodeGenType("EvaluatorDefinitionType")] public readonly partial struct EvaluatorDefinitionType { }
[CodeGenType("EvaluatorGenerationArtifacts")] public partial class EvaluatorGenerationArtifacts { }
[CodeGenType("EvaluatorGenerationInputs")]
public partial class EvaluatorGenerationInputs
{
    /// <summary> Initializes evaluator generation inputs with a caller-provided quality model. </summary>
    /// <param name="sources"> The source materials for evaluator generation. </param>
    /// <param name="model"> The model used to generate the quality evaluator. </param>
    /// <param name="evaluatorName"> The evaluator name. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="sources"/>, <paramref name="model"/>, or <paramref name="evaluatorName"/> is null. </exception>
#pragma warning disable AAIP001
    public EvaluatorGenerationInputs(IEnumerable<EvaluatorGenerationJobSource> sources, string model, string evaluatorName)
        : this(
            sources?.ToList() ?? throw new ArgumentNullException(nameof(sources)),
            null,
            ValidateRequired(model, nameof(model)),
            ValidateRequired(evaluatorName, nameof(evaluatorName)),
            null,
            null,
            null,
            null,
            new ChangeTrackingList<EvaluationsDimension>(),
            new Dictionary<string, BinaryData>())
    {
    }
#pragma warning restore AAIP001

    private static string ValidateRequired(string value, string parameterName)
    {
        Argument.AssertNotNull(value, parameterName);
        return value;
    }
}
[CodeGenType("EvaluatorGenerationJobSource")] public partial class EvaluatorGenerationJobSource { }
[CodeGenType("EvaluatorGenerationTokenUsage")] public partial class EvaluatorGenerationTokenUsage { }
[CodeGenType("EvaluatorMetric")] public partial class EvaluatorMetric { }
[CodeGenType("EvaluatorMetricDirection")] public readonly partial struct EvaluatorMetricDirection { }
[CodeGenType("EvaluatorMetricType")] public readonly partial struct EvaluatorMetricType { }
[CodeGenType("EvaluatorVersion")] public partial class EvaluatorVersion { }
[CodeGenType("FunctionDefinition")] public partial class FunctionDefinition { }
[CodeGenType("FunctionParameters")] public partial class FunctionParameters { }
[CodeGenType("HourlyRecurrenceSchedule")] public partial class HourlyRecurrenceSchedule { }
[CodeGenType("HumanEvaluationPreviewRuleAction")] public partial class HumanEvaluationPreviewRuleAction { }
[CodeGenType("InsightCluster")] public partial class InsightCluster { }
[CodeGenType("InsightModelConfiguration")] public partial class InsightModelConfiguration { }
[CodeGenType("InsightRequest")] public abstract partial class InsightRequest { }
[CodeGenType("InsightResult")] public abstract partial class InsightResult { }
[CodeGenType("InsightSample")] public abstract partial class InsightSample { }
[CodeGenType("InsightScheduleTask")] public partial class InsightScheduleTask { }
[CodeGenType("InsightsMetadata")] public partial class InsightsMetadata { }
[CodeGenType("InsightSummary")] public partial class InsightSummary { }
[CodeGenType("InsightType")][Experimental("AAIP001")] public readonly partial struct InsightType { }
[CodeGenType("JsonlEvalRunDataSource")] public partial class JsonlEvalRunDataSource { }
[CodeGenType("JsonObjectResponseFormat")] public partial class JsonObjectResponseFormat { }
[CodeGenType("JsonSchemaDefinition")] public partial class JsonSchemaDefinition { }
[CodeGenType("JsonSchemaResponseFormat")] public partial class JsonSchemaResponseFormat { }
[CodeGenType("ListVersionsRequestType")] public readonly partial struct ListVersionsRequestType { }
[CodeGenType("MonthlyRecurrenceSchedule")] public partial class MonthlyRecurrenceSchedule { }
[CodeGenType("OneTimeTrigger")] public partial class OneTimeTrigger { }
[CodeGenType("OperationStatus")] public readonly partial struct OperationStatus { }
[CodeGenType("PagedEvaluationRule")] internal partial class PagedEvaluationRule { }
[CodeGenType("PagedEvaluationTaxonomy")] internal partial class PagedEvaluationTaxonomy { }
[CodeGenType("PagedEvaluatorVersion")] internal partial class PagedEvaluatorVersion { }
[CodeGenType("PagedRedTeam")] internal partial class PagedRedTeam { }
[CodeGenType("PagedSchedule")] internal partial class PagedSchedule { }
[CodeGenType("PagedProjectsSchedule")] internal partial class PagedProjectsSchedule { }
[CodeGenType("PagedScheduleRun")] internal partial class PagedScheduleRun { }
/// <summary> An error reported by Microsoft Foundry. </summary>
[CodeGenType("Error")] public partial class ProjectsError { }
/// <summary> Represents an insight produced by a project insight run. </summary>
[CodeGenType("ProjectInsight")] public partial class ProjectInsight { }
[CodeGenType("EvaluationLevel")] public readonly partial struct ProjectsEvaluationLevel { }
/// <summary> Represents an insight produced by a project insight run. </summary>
[CodeGenType("ProjectsInsight")] public partial class ProjectsInsight { }
[CodeGenType("Metadata")] public partial class ProjectsMetadata { }
[CodeGenType("ReasoningEffort")] public readonly partial struct ReasoningEffort { }
[CodeGenType("RecurrenceSchedule")] public abstract partial class RecurrenceSchedule { }
[CodeGenType("RecurrenceTrigger")] public partial class RecurrenceTrigger { }
[CodeGenType("RecurrenceType")] internal readonly partial struct RecurrenceType { }
[CodeGenType("RedTeam")] public partial class RedTeam { }
[CodeGenType("RiskCategory")] public readonly partial struct RiskCategory { }
[CodeGenType("RubricBasedEvaluatorDefinition")] public partial class RubricBasedEvaluatorDefinition { }
[CodeGenType("SampleType")] internal readonly partial struct SampleType { }
[CodeGenType("ScheduleProvisioningStatus")] public readonly partial struct ScheduleProvisioningStatus { }
[CodeGenType("ScheduleRun")] public partial class ScheduleRun { }
[CodeGenType("ScheduleTaskType")] public readonly partial struct ScheduleTaskType { }
[CodeGenType("RedTeamTargetConfig")] public abstract partial class TargetConfig { }
[CodeGenType("TaxonomyCategory")] public partial class TaxonomyCategory { }
[CodeGenType("TaxonomySubCategory")] public partial class TaxonomySubCategory { }
[CodeGenType("TextResponseFormat")] public partial class TextResponseFormat { }
[CodeGenType("TracesEvaluatorGenerationJobSource")] public partial class TracesEvaluatorGenerationJobSource { }
[CodeGenType("TriggerType")] internal readonly partial struct TriggerType { }
[CodeGenType("UnknownEvaluationRuleAction")] internal partial class UnknownEvaluationRuleAction { }
[CodeGenType("UnknownEvaluationTarget")] internal partial class UnknownEvaluationTarget { }
[CodeGenType("UnknownEvaluationTaxonomyInput")] internal partial class UnknownEvaluationTaxonomyInput { }
[CodeGenType("UnknownEvaluatorDefinition")] internal partial class UnknownEvaluatorDefinition { }
[CodeGenType("UnknownInsightRequest")] internal partial class UnknownInsightRequest { }
[CodeGenType("UnknownInsightResult")] internal partial class UnknownInsightResult { }
[CodeGenType("UnknownInsightSample")] internal partial class UnknownInsightSample { }
[CodeGenType("UnknownRecurrenceSchedule")] internal partial class UnknownRecurrenceSchedule { }
[CodeGenType("UnknownScheduleTask")] internal partial class UnknownScheduleTask { }
[CodeGenType("UnknownRedTeamTargetConfig")][Experimental("AAIP001")] internal partial class UnknownTargetConfig { }
[CodeGenType("UnknownTrigger")] internal partial class UnknownTrigger { }
[CodeGenType("VersionedDatasetReference")] public partial class VersionedDatasetReference { }
