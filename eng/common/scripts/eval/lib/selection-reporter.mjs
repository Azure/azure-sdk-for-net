// Vally 0.19.0 exposes tag selection in onRunStart, but not in its JSONL summary.
// Save the structured plan, never diagnostic prose, beside that invocation's results.
// The plugin loader accepts JavaScript extensions only, even on Node with type stripping.
import fs from "node:fs";
import path from "node:path";

export function registerReporters(registry, env = process.env) {
    const request = JSON.parse(env.EVAL_SELECTION_REQUEST);
    /** @type {import("@microsoft/vally").PlanRunStartContext} */
    let start;
    /** @type {import("@microsoft/vally").PlanReporter} */
    const reporter = {
        onRunStart(context) {
            start = structuredClone(context);
        },
        onTrialResult() {},
        onRunComplete(_summary, artifacts, status) {
            if (!start || !artifacts.jsonl) throw new Error("Cannot save eval selection without a plan and JSONL path.");
            const evidence = {
                schemaVersion: 1, requestId: request.id, runId: start.runId, status,
                filter: { include: start.tagFilter ?? {}, exclude: start.tagExclude ?? {} },
                evals: start.evals.map(e => ({
                    evalName: e.evalName, evalFilePath: e.evalFilePath, variant: e.variant, model: e.model,
                    inputStimulusCount: e.inputStimulusCount, plannedStimulusCount: e.plannedStimulusCount,
                    plannedStimulusNames: e.plannedStimulusNames, skippedStimulusCount: e.skippedStimulusCount,
                    skippedStimulusNames: e.skippedStimulusNames, runs: e.runs, failure: e.failure,
                })),
            };
            fs.writeFileSync(path.join(path.dirname(artifacts.jsonl), "eval-selection.json"),
                JSON.stringify(evidence) + "\n", { flag: "wx" });
        },
    };
    registry.register(reporter);
}
