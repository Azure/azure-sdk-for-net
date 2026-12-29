// Verdict helpers for the Vally eval shard gate. Reads the `run-summary` record from
// results.jsonl (authoritative) rather than the `vally` exit code, which can be non-zero
// after a teardown flake. Every expected eval must pass or have correlated tag-selection
// evidence for SKIP, and at least one stimulus must actually execute.

import fs from "node:fs";
import path from "node:path";
import { globFiles } from "./glob.ts";

function evalIdentity(e) {
  return JSON.stringify([e.evalFilePath, e.variant, e.model ?? "", e.evalName ?? e.name]);
}

// Only the common runner's correlated request + Vally's structured plan can
// authorize skips. Older artifacts remain readable, but cannot acquire skips.
function checkSelection(summaryFile, summary, trials, request) {
  const selection = JSON.parse(fs.readFileSync(path.join(path.dirname(summaryFile), "eval-selection.json"), "utf8"));
  const require = (condition) => {
    if (!condition) throw new Error("Selection evidence or eval results are missing, malformed, incomplete, or inconsistent.");
  };
  const count = value => Number.isSafeInteger(value) && value >= 0;
  const names = value => Array.isArray(value) && value.every(n => typeof n === "string" && n.length > 0) &&
    new Set(value).size === value.length;
  const filter = value => value && typeof value === "object" && !Array.isArray(value) &&
    Object.values(value).every(values => Array.isArray(values) && values.length > 0 &&
      values.every(v => typeof v === "string" && v.length > 0));
  require(typeof request.id === "string" && request.id.length > 0 && names(request.evalFiles) && request.evalFiles.length > 0 &&
    Array.isArray(request.tags) && request.tags.every(t => typeof t === "string" && t.length > 0));
  require(selection.schemaVersion === 1 && selection.requestId === request.id && selection.status === "completed" &&
    typeof summary.runId === "string" && summary.runId.length > 0 && selection.runId === summary.runId &&
    typeof summary.passed === "boolean" && typeof summary.hadExecutionErrors === "boolean" &&
    filter(selection.filter?.include) && filter(selection.filter?.exclude) && Array.isArray(selection.evals));
  const filtered = request.tags.length > 0 &&
    Object.keys({ ...selection.filter.include, ...selection.filter.exclude }).length > 0;
  const expectedFiles = new Set(request.evalFiles);
  const plans = new Map();
  for (const e of selection.evals) {
    require(e && typeof e.evalName === "string" && typeof e.evalFilePath === "string" &&
      typeof e.variant === "string" && (e.model === undefined || typeof e.model === "string") &&
      (e.failure === undefined || typeof e.failure === "string") && expectedFiles.has(e.evalFilePath) &&
      count(e.inputStimulusCount) && count(e.plannedStimulusCount) && count(e.skippedStimulusCount) &&
      Number.isSafeInteger(e.runs) && e.runs > 0 && names(e.plannedStimulusNames) && names(e.skippedStimulusNames) &&
      e.plannedStimulusNames.length === e.plannedStimulusCount && e.skippedStimulusNames.length === e.skippedStimulusCount &&
      e.skippedStimulusNames.every(name => !e.plannedStimulusNames.includes(name)) &&
      e.plannedStimulusCount + e.skippedStimulusCount <= e.inputStimulusCount);
    const key = evalIdentity(e);
    require(!plans.has(key));
    plans.set(key, { ...e, seen: new Set(), executionError: false });
  }
  require(plans.size > 0 && [...expectedFiles].every(file => selection.evals.some(e => e.evalFilePath === file)));
  const itemIds = new Set();
  for (const trial of trials) {
    const plan = plans.get(evalIdentity(trial));
    require(plan && trial.runId === summary.runId && typeof trial.itemId === "string" && !itemIds.has(trial.itemId) &&
      ["success", "error", "skipped"].includes(trial.status));
    itemIds.add(trial.itemId);
    const skipped = trial.status === "skipped";
    require((skipped ? plan.skippedStimulusNames : plan.plannedStimulusNames).includes(trial.stimulus));
    const index = trial.trialIndex ?? 0;
    const runs = skipped ? 1 : plan.runs;
    require(count(index) && index < runs && (runs === 1 || count(trial.trialIndex)) &&
      (runs === 1 ? trial.totalTrials === undefined || trial.totalTrials === 1 : trial.totalTrials === runs));
    const key = JSON.stringify([trial.stimulus, index]);
    require(!plan.seen.has(key));
    plan.seen.add(key);
    plan.executionError ||= trial.status === "error";
  }
  require(summary.evals.length === plans.size);
  const seen = new Set(), skips = new Set(), executionErrors = new Set();
  for (const e of summary.evals) {
    const key = evalIdentity(e), plan = plans.get(key);
    require(plan && e.name === plan.evalName && !seen.has(key) && count(e.stimuliRun) && e.stimuliRun === plan.plannedStimulusCount &&
      e.stimuliTotal === plan.inputStimulusCount && (e.stimuliSkipped ?? 0) === plan.skippedStimulusCount &&
      typeof e.passed === "boolean" && typeof e.scoringApplied === "boolean" &&
      (e.error === undefined || typeof e.error === "string") &&
      (!e.scoringApplied || (Number.isFinite(e.overallScore) && e.overallScore >= 0 && e.overallScore <= 1 &&
        Number.isFinite(e.threshold) && e.threshold >= 0 && e.threshold <= 1)) &&
      (e.scoringApplied || (e.overallScore === undefined && e.threshold === undefined)) &&
      plan.seen.size === plan.plannedStimulusCount * plan.runs + plan.skippedStimulusCount);
    seen.add(key);
    if (plan.failure !== undefined) require(e.error === plan.failure && e.stimuliRun === 0);
    if (plan.executionError) executionErrors.add(key);
    // In pinned planOneEvalForModel, only tag filtering returns this shape:
    // nonempty input, no planned work, no executor skips, and no plan failure.
    if (filtered && plan.inputStimulusCount > 0 && plan.plannedStimulusCount === 0 &&
        plan.skippedStimulusCount === 0 && plan.failure === undefined && e.error === undefined &&
        !e.scoringApplied && e.overallScore === undefined && e.threshold === undefined) {
      skips.add(key);
    }
  }
  return { skips, executionErrors };
}

export function parseFailedTestsGate(value: unknown = "false") {
  if (typeof value !== "string" || !/^(true|false)$/i.test(value)) {
    throw new Error("EVAL_FAIL_ON_FAILED_TESTS must be true or false.");
  }
  return value.toLowerCase() === "true";
}

export function assertSupportedEvalGate({ runs, failOnFailedTests }) {
  if (failOnFailedTests && runs > 1) {
    throw new Error("This eval configuration is not currently supported: multiple runs cannot be combined with failOnFailedTests=true. Disable the gate or set --runs to 1.");
  }
}

// Formats a 0..1 ratio as a fixed-1-decimal percentage string (e.g. 97.1).
function pct(ratio) {
  return (ratio * 100).toFixed(1);
}

/**
 * Reads the canonical `run-summary` from the newest results.jsonl under `resultsDir` and
 * decides pass/fail. Returns a plain result object so gating is unit-testable without
 * running `vally`.
 *
 * @param {object} options
 * @param {string} options.resultsDir Directory Vally wrote results into (nested per-run folders).
 * @param {number} [options.threshold] Default pass-rate gate when an eval omits its own.
 * @param {object} [options.request] Common runner's invocation identity, eval files and explicit tags.
 * @returns {{found: boolean, passed: boolean, complete: boolean, hadExecutionErrors: boolean, counts: object, lines: string[]}}
 */
export function getVallyShardVerdict({ resultsDir, threshold = 0.8, request = undefined } = {}) {
  const result = { found: false, passed: false, complete: false, hadExecutionErrors: false,
    counts: { passed: 0, skipped: 0, failed: 0 }, lines: [] };

  if (!fs.existsSync(resultsDir)) {
    result.lines.push(`No results directory at '${resultsDir}'.`);
    return result;
  }

  // Find the newest results.jsonl beneath resultsDir (Vally nests a per-run timestamp folder).
  const candidates = globFiles(resultsDir, "**/results.jsonl");
  let summaryFile = null;
  let newest = -Infinity;
  for (const file of candidates) {
    const mtime = fs.statSync(file).mtimeMs;
    if (mtime >= newest) {
      newest = mtime;
      summaryFile = file;
    }
  }
  if (!summaryFile) {
    result.lines.push(`No results.jsonl found under '${resultsDir}'.`);
    return result;
  }

  // The last `run-summary` line is the canonical end-of-run verdict.
  let runSummary = null;
  const trials = [];
  for (const line of fs.readFileSync(summaryFile, "utf8").split(/\r?\n/)) {
    if (!line.trim()) {
      continue;
    }
    let obj;
    try {
      obj = JSON.parse(line);
    } catch {
      result.lines.push("Invalid JSONL in the newest invocation.");
      return result;
    }
    if (!obj || typeof obj !== "object" || Array.isArray(obj)) {
      result.lines.push("Invalid JSONL record in the newest invocation.");
      return result;
    }
    if (obj && obj.type === "run-summary") {
      runSummary = obj;
    } else if (obj.type === "trial-result" || (obj.type === undefined && obj.status)) {
      trials.push(obj);
      runSummary = null;
    } else if (request !== undefined && obj.type !== "log") {
      result.lines.push("Unrecognized JSONL record in the newest invocation.");
      return result;
    }
  }
  if (!runSummary) {
    result.lines.push(`No run-summary record in '${path.resolve(summaryFile)}'.`);
    return result;
  }

  result.found = true;
  result.hadExecutionErrors = Boolean(runSummary.hadExecutionErrors);

  const evals = Array.isArray(runSummary.evals) ? runSummary.evals : [];
  if (evals.length === 0) {
    result.lines.push("run-summary contains no evals.");
    return result;
  }

  let evidence = { skips: new Set(), executionErrors: new Set() };
  if (request !== undefined) {
    try {
      evidence = checkSelection(summaryFile, runSummary, trials, request);
    } catch {
      result.lines.push("Selection evidence or eval results are missing, malformed, incomplete, or inconsistent.");
      return result;
    }
  }
  result.complete = true;
  let allPassed = true;
  let stimuliRun = 0;
  for (const e of evals) {
    const name = `${e?.name ?? "(unnamed eval)"}${e?.evalFilePath ? ` (${path.basename(e.evalFilePath)})` : ""}`;
    const ran = e?.stimuliRun;
    if (Number.isSafeInteger(ran) && ran > 0) stimuliRun += ran;
    if (e && evidence.skips.has(evalIdentity(e))) {
      result.counts.skipped++;
      result.lines.push(`SKIP  ${name} — explicit tag filter selected no stimuli`);
      continue;
    }
    if (!e || !Number.isSafeInteger(ran) || ran < 1 || e.error !== undefined ||
        evidence.executionErrors.has(evalIdentity(e))) {
      result.counts.failed++;
      result.lines.push(`FAIL  ${name} — execution failed or no explained execution results`);
      allPassed = false;
      continue;
    }
    if (e.scoringApplied) {
      const score = e.overallScore;
      const thr = e.threshold ?? threshold;
      // 1e-9 epsilon so an exact boundary (0.80 >= 0.80) is not dropped by float rounding.
      const pass = Number.isFinite(score) && score >= 0 && score <= 1 &&
        Number.isFinite(thr) && thr >= 0 && thr <= 1 && score + 1e-9 >= thr;
      result.counts[pass ? "passed" : "failed"]++;
      if (pass) {
        result.lines.push(`PASS  ${name} — ${pct(score)}% >= ${pct(thr)}% (${ran} stimuli)`);
      } else {
        result.lines.push(`FAIL  ${name} — ${pct(score)}% < ${pct(thr)}% (${ran} stimuli)`);
        allPassed = false;
      }
    } else {
      const pass = e.passed === true;
      result.counts[pass ? "passed" : "failed"]++;
      if (pass) {
        result.lines.push(`PASS  ${name} — graders passed (${ran} stimuli)`);
      } else {
        result.lines.push(`FAIL  ${name} — graders failed (${ran} stimuli)`);
        allPassed = false;
      }
    }
  }

  if (stimuliRun === 0) result.lines.push("No matching stimuli were executed; an empty shard cannot pass.");
  result.passed = allPassed && stimuliRun > 0;
  return result;
}
