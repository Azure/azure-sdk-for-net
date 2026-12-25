// Verifies complete result staging, authoritative attempts and recovery after transport failures.
import assert from "node:assert/strict";
import fs from "node:fs";
import os from "node:os";
import path from "node:path";
import { fileURLToPath, pathToFileURL } from "node:url";
import { spawnSync } from "node:child_process";
import { test } from "node:test";
import { expectedShardsFromMatrix, latestShardAttempts, readShardAttempts, selectSummaryResults, stageShardResults } from "../lib/shard-results.ts";
import { getVallyShardVerdict } from "../lib/verdict.ts";
import { registerReporters } from "../lib/selection-reporter.mjs";
import { runShard } from "../invoke-eval-shard.ts";

function setup(t) {
    const root = fs.mkdtempSync(path.join(os.tmpdir(), "eval-artifacts-"));
    t.after(() => fs.rmSync(root, { recursive: true, force: true }));
    return root;
}

function invocation(root, name, { failed = false, summary = true, malformed = false, junit = true } = {}) {
    const directory = path.join(root, name);
    fs.mkdirSync(directory, { recursive: true });
    const records = [{ type: "trial-result", status: failed ? "error" : "success", itemId: name }];
    if (summary) records.push({ type: "run-summary", evals: [{ name, stimuliRun: 1, passed: !failed }] });
    fs.writeFileSync(path.join(directory, "results.jsonl"), records.map((entry) => JSON.stringify(entry)).join("\n") + (malformed ? '\n{"type":' : "\n"));
    if (junit) fs.writeFileSync(path.join(directory, "eval-results.junit.xml"),
        `<testsuites><testsuite name="example"><testcase name="${name}" time="1">${failed ? '<failure message="evaluation failed"/>' : ""}</testcase></testsuite></testsuites>`);
    return directory;
}

function artifact(root, shard, attempt, options = {}) {
    const source = invocation(root, `source-${shard}-${attempt}`, options);
    const output = path.join(root, "download", `eval-result-${shard}-${attempt}`);
    stageShardResults({ resultsRoot: source, outputDirectory: output, shardName: shard, attempt });
    const evidence = path.join(root, "job-attempts.json");
    const timeline = fs.existsSync(evidence) ? readJson(evidence) : { schemaVersion: 1, valid: true, attempts: {} };
    if (!timeline.attempts[shard] || timeline.attempts[shard].attempt < attempt) timeline.attempts[shard] = { attempt, complete: true };
    fs.writeFileSync(evidence, JSON.stringify(timeline));
    return output;
}

function readJson(file) {
    return JSON.parse(fs.readFileSync(file, "utf8"));
}

function runCli(scriptName, args, environment = {}, cwd = undefined) {
    const script = fileURLToPath(new URL(`../${scriptName}`, import.meta.url));
    const env = { ...process.env, ...environment };
    delete env.NODE_TEST_CONTEXT;
    for (const key of Object.keys(env)) if (env[key] === undefined) delete env[key];
    const preload = [];
    if (scriptName === "build-eval-summary.ts" && args.includes("--selected-root")) {
        const root = path.dirname(args[args.indexOf("--results-root") + 1]);
        fs.mkdirSync(root, { recursive: true });
        const mock = path.join(root, "rendering-offline.mjs");
        fs.writeFileSync(mock, `globalThis.fetch = () => { throw new Error("Summary rendering cannot contact a service"); };`);
        delete env.SYSTEM_ACCESSTOKEN;
        preload.push("--import", pathToFileURL(mock).href);
        args = [...args, "--attempts-file", path.join(root, "job-attempts.json")];
    }
    const child = spawnSync(process.execPath, ["--experimental-strip-types", ...preload, script, ...args], {
        encoding: "utf8", env, cwd, timeout: 30_000, maxBuffer: 1024 * 1024,
    });
    assert.ifError(child.error);
    return child;
}

function runSummary(root, shards, options = {}) {
    const output = path.join(root, "summary", "eval-summary.md");
    const matrix = Object.hasOwn(options, "matrix") ? options.matrix :
        JSON.stringify(Object.fromEntries(shards.map((shardName) => [shardName, { shardName }])));
    const child = runCli("build-eval-summary.ts", [
        "--results-root", path.join(root, "download"), "--selected-root", path.join(root, "selected"),
        "--output-path", output,
    ], { TF_BUILD: "true", EVAL_EXPECTED_MATRIX: matrix,
        EVAL_FAIL_ON_FAILED_TESTS: "false", ...options.env });
    return {
        child, markdown: fs.readFileSync(output, "utf8"),
        result: readJson(path.join(root, "summary", "eval-summary.json")),
        index: readJson(path.join(root, "download", "shard-index.json")),
    };
}

test("expected shards come from the full Prepare matrix, not arrived artifacts or matrix keys", () => {
    const matrix = { secondJob: { shardName: "area_b", evalArgs: "-e b.eval.yaml" }, firstJob: { shardName: "area_a" } };
    assert.deepEqual(expectedShardsFromMatrix(matrix), ["area_a", "area_b"]);
    assert.deepEqual(expectedShardsFromMatrix(JSON.stringify(matrix)), ["area_a", "area_b"]);
    for (const invalid of [undefined, "not JSON", {}, [], null, true, 1, { a: null }, { a: { shardName: "../escape" } },
        { a: { shardName: "" } }, { a: { shardName: "x".repeat(201) } }, { a: { shardName: "same" }, b: { shardName: "same" } }]) {
        assert.throws(() => expectedShardsFromMatrix(invalid));
    }
});

test("Summary renders threshold verdicts, including 4/5 passes, without inferring configuration support", (t) => {
    for (const [runs, passed] of [[1, 1], [5, 4], [5, 5]]) {
        for (const gate of ["true", "false"]) {
            const root = setup(t);
            const shard = "area_runs";
            const output = artifact(root, shard, 1);
            const records = Array.from({ length: runs }, (_, index) => ({
                type: "trial-result", status: index < passed ? "success" : "error", itemId: "example",
            }));
            fs.writeFileSync(path.join(output, "results.jsonl"),
                [...records, { type: "run-summary", evals: [{ name: "example", passed: true }] }]
                    .map(record => JSON.stringify(record)).join("\n") + "\n");
            const metadata = readJson(path.join(output, "shard.json"));
            metadata.trials = runs;
            fs.writeFileSync(path.join(output, "shard.json"), JSON.stringify(metadata));
            const xml = '<testsuite><properties><property name="threshold" value="0.8"/></properties>' +
                Array.from({ length: runs }, (_, index) => `<testcase name="example (trial ${index + 1})">${
                    index < passed ? "" : '<failure message="failed trial"/>'}</testcase>`).join("") + "</testsuite>";
            const junit = path.join(output, "junit", "0.junit.xml");
            fs.writeFileSync(junit, xml);
            const result = runSummary(root, [shard], { env: { EVAL_FAIL_ON_FAILED_TESTS: gate } });
            assert.equal(result.child.status, 0, result.child.stderr);
            assert.equal(result.result.complete, true);
            assert.equal(result.result.totals.failed, 0);
            assert.equal(fs.readFileSync(junit, "utf8"), xml);
            assert.equal(fs.readFileSync(path.join(root, "selected", `eval-result-${shard}-1`, "junit", "0.junit.xml"), "utf8"), xml);
            assert.match(result.child.stdout, /variable=EvalSummaryComplete]true/);
        }
    }
});

test("Summary does not reject distinct single-run evals with the same stimulus name", (t) => {
    const root = setup(t);
    const shard = "area_same_names";
    const output = artifact(root, shard, 1);
    const evals = ["first", "second"];
    fs.writeFileSync(path.join(output, "results.jsonl"),
        [...evals.map(name => ({ type: "trial-result", status: "success", itemId: name })),
            { type: "run-summary", evals: evals.map(name => ({ name, passed: true })) }]
            .map(record => JSON.stringify(record)).join("\n") + "\n");
    const metadata = readJson(path.join(output, "shard.json"));
    metadata.trials = evals.length;
    fs.writeFileSync(path.join(output, "shard.json"), JSON.stringify(metadata));
    fs.writeFileSync(path.join(output, "junit", "0.junit.xml"),
        `<testsuites>${evals.map(name => `<testsuite name="${name}"><properties>
            <property name="evalName" value="${name}"/><property name="evalFilePath" value="${name}.eval.yaml"/>
            <property name="runs" value="1"/></properties><testcase name="smoke" classname="${name}"/>
            </testsuite>`).join("")}</testsuites>`);
    const result = runSummary(root, [shard], { env: { EVAL_FAIL_ON_FAILED_TESTS: "true" } });
    assert.equal(result.child.status, 0, result.child.stderr);
    assert.equal(result.result.complete, true);
    assert.equal(result.result.totals.failed, 0);
    assert.match(result.child.stdout, /variable=EvalSummaryComplete]true/);
});

test("single-run gating does not bypass missing-result completeness failures", (t) => {
    const root = setup(t);
    artifact(root, "area_present", 1);
    const result = runSummary(root, ["area_present", "area_missing"], { env: { EVAL_FAIL_ON_FAILED_TESTS: "true" } });
    assert.equal(result.child.status, 1);
    assert.equal(result.result.complete, false);
});

test("shard job artifact names preserve hyphenated shard identities through Summary selection", (t) => {
    const load = name => fs.readFileSync(new URL(`../../../pipelines/templates/jobs/${name}.yml`, import.meta.url), "utf8");
    const shardTemplate = load("eval-shard");
    const resultName = shardTemplate.match(/^          artifactName: '(eval-result-[^'\r\n]+)'\r?$/m);
    assert.ok(resultName);
    const root = setup(t);
    const shard = "extra-area_same";
    for (const attempt of [1, 2]) {
        const name = resultName[1].replace("$(shardName)", shard).replace("$(System.JobAttempt)", String(attempt));
        stageShardResults({ resultsRoot: invocation(root, `source-${attempt}`),
            outputDirectory: path.join(root, "download", name), shardName: shard, attempt });
    }
    fs.writeFileSync(path.join(root, "job-attempts.json"), JSON.stringify({
        schemaVersion: 1, valid: true, attempts: { [shard]: { attempt: 2, complete: true } },
    }));
    const result = runSummary(root, [shard]);
    assert.equal(result.child.status, 0, result.child.stderr);
    assert.equal(result.result.complete, true);
    assert.deepEqual(result.index.attempts, [{ shard, attempt: 2, directory: `eval-result-${shard}-2` }]);
});

test("Summary downloads only build-wide result data", () => {
    const summary = fs.readFileSync(new URL("../../../pipelines/templates/jobs/eval-summarize.yml", import.meta.url), "utf8");
    const download = summary.split(/^      - task: /m).find(section =>
        section.split(/\r?\n/, 1)[0] === "DownloadPipelineArtifact@2");
    assert.ok(download);
    const block = download.match(/^          itemPattern: \|\r?\n((?: {12}[^\r\n]+\r?\n)+)/m);
    assert.ok(block);
    const patterns = block[1].trim().split(/\r?\n/).map(line => line.trim());
    const files = ["results.jsonl", "shard.json", "eval-selection.json", "**/*.junit.xml"];
    assert.deepEqual(patterns, files.map(file => `eval-result-*/${file}`));
});

// Exercise the real framework reporter, runner, staging and latest-attempt Summary.
// The lifecycle input is synthetic Vally 0.19.0 plan metadata, not historical evidence.
function filteredInvocation(t, { failed = false, allFiltered = false, tags = ["mode=forced"], mutate = (_context, _records) => {} } = {}) {
    const root = setup(t), source = path.join(root, "source"), shard = "area_filtered";
    const evalFiles = ["first.eval.yaml", "filtered.eval.yaml"].map(file => path.resolve(file));
    const evals = evalFiles.map((evalFilePath, index) => ({
        evalName: "same name", evalFilePath, variant: "default",
        inputStimulusCount: 1, plannedStimulusCount: index === 1 || allFiltered ? 0 : 1,
        plannedStimulusNames: index === 1 || allFiltered ? [] : ["smoke"],
        skippedStimulusCount: 0, skippedStimulusNames: [], runs: 2,
    }));
    const context = { runId: "synthetic-run", evals, tagFilter: { mode: ["forced"] } };
    const records = allFiltered ? [] : [0, 1].map(trialIndex => ({
        type: "trial-result", runId: context.runId, itemId: `trial-${trialIndex}`,
        evalName: evals[0].evalName, evalFilePath: evals[0].evalFilePath, variant: "default",
        stimulus: "smoke", status: failed ? "error" : "success", trialIndex, totalTrials: 2,
    }));
    records.push({ type: "run-summary", runId: context.runId, passed: !failed, hadExecutionErrors: failed,
        evals: evals.map(e => ({
            name: e.evalName, evalFilePath: e.evalFilePath, variant: e.variant,
            passed: !failed, stimuliRun: e.plannedStimulusCount, stimuliTotal: e.inputStimulusCount,
            scoringApplied: e.plannedStimulusCount > 0, ...(e.plannedStimulusCount > 0 ? { overallScore: failed ? 0.5 : 1, threshold: 0.8 } : {}),
        })) });
    mutate(context, records);
    const exit = runShard({ evalArgs: "-e first.eval.yaml -e filtered.eval.yaml", shardName: shard,
        outputDir: source, vallyArguments: tags.flatMap(tag => ["--tag", tag]) }, {
        spawn(_command, _args, options) {
            let reporter;
            registerReporters({ register(value) { reporter = value; } }, options.env);
            reporter.onRunStart(context);
            const file = path.join(source, "results.jsonl");
            fs.writeFileSync(file, records.map(record => typeof record === "string" ? record : JSON.stringify(record)).join("\n") + "\n");
            fs.writeFileSync(path.join(source, "eval-results.junit.xml"),
                `<testsuites><testsuite><properties><property name="threshold" value="0.8"/></properties>${
                    allFiltered ? "" : [1, 2].map(n => `<testcase name="smoke (trial ${n})">${
                        failed ? '<failure message="failed"/>' : ""}</testcase>`).join("")
                }</testsuite><testsuite tests="0"/></testsuites>`);
            reporter.onRunComplete({}, { jsonl: file }, "completed");
            return { status: 0 };
        },
    });
    const output = path.join(root, "download", `eval-result-${shard}-1`);
    const metadata = stageShardResults({ resultsRoot: source, outputDirectory: output, shardName: shard, attempt: 1 });
    fs.writeFileSync(path.join(root, "job-attempts.json"), JSON.stringify({
        schemaVersion: 1, valid: true, attempts: { [shard]: { attempt: 1, complete: true } },
    }));
    return { root, source, output, metadata, exit, shard };
}

test("mixed passing and tag-filtered evals agree through reporter, gate, artifacts and Summary", (t) => {
    const run = filteredInvocation(t);
    assert.equal(run.exit, 0);
    assert.equal(run.metadata.complete, true);
    const verdict = getVallyShardVerdict({ resultsDir: run.output, request: run.metadata.request });
    assert.deepEqual(verdict.counts, { passed: 1, skipped: 1, failed: 0 });
    assert.match(verdict.lines.join("\n"), /SKIP .*filtered.eval.yaml/);
    const summary = runSummary(run.root, [run.shard]);
    assert.equal(summary.child.status, 0, summary.child.stderr);
    assert.deepEqual(summary.result.totals, { scenarios: 1, failed: 0, skipped: 0 });
    assert.deepEqual(summary.result.evalVerdicts, [{ shard: run.shard, succeeded: true, passed: 1, skipped: 1, failed: 0 }]);
    assert.match(summary.markdown, /results — PASSED/);
    assert.match(summary.markdown, /\| area_filtered \| 1 \| 1 \| 0 \|/);
    assert.deepEqual(fs.readFileSync(path.join(run.output, "junit", "0.junit.xml")),
        fs.readFileSync(path.join(run.source, "eval-results.junit.xml")));
});

test("a real failure is not hidden by a filtered eval", (t) => {
    const run = filteredInvocation(t, { failed: true });
    assert.equal(run.exit, 1);
    assert.equal(run.metadata.complete, true);
    const summary = runSummary(run.root, [run.shard]);
    assert.equal(summary.result.complete, true);
    assert.deepEqual(summary.result.evalVerdicts, [{ shard: run.shard, succeeded: false, passed: 0, skipped: 1, failed: 1 }]);
    assert.match(summary.markdown, /results — FAILED/);
});

test("all-filtered runs fail the gate and remain incomplete for publishing", (t) => {
    const run = filteredInvocation(t, { allFiltered: true });
    assert.equal(run.exit, 1);
    assert.equal(run.metadata.complete, false);
    const verdict = getVallyShardVerdict({ resultsDir: run.source, request: run.metadata.request });
    assert.deepEqual(verdict.counts, { passed: 0, skipped: 2, failed: 0 });
    assert.match(verdict.lines.join("\n"), /No matching stimuli were executed/);
    const summary = runSummary(run.root, [run.shard]);
    assert.equal(summary.child.status, 1);
    assert.equal(summary.result.complete, false);
    assert.match(summary.markdown, /No matching stimuli were executed/);
    assert.doesNotMatch(summary.markdown, /results — PASSED/);
});

test("zero execution without an explicit tag request is not a skip", (t) => {
    const run = filteredInvocation(t, { tags: [] });
    assert.equal(run.exit, 1);
    const verdict = getVallyShardVerdict({ resultsDir: run.source, request: run.metadata.request });
    assert.deepEqual(verdict.counts, { passed: 1, skipped: 0, failed: 1 });
});

test("filter evidence cannot hide missing, malformed, duplicate or uncorrelated results", (t) => {
    const mutations = [
        (_context, records) => records.pop(),
        (_context, records) => records.push('{"type":'),
        (_context, records) => records.push({}),
        (_context, records) => records.at(-1).evals.pop(),
        (context, records) => { context.evals.pop(); records.at(-1).evals.pop(); },
        (_context, records) => records.splice(0, 1),
        (_context, records) => records.unshift(records[0]),
        (_context, records) => { records[0].runId = "other-run"; },
        (_context, records) => { records.at(-1).evals[1].stimuliTotal = 2; },
        (_context, records) => { records.at(-1).evals[0].overallScore = "1"; },
        (context) => { context.evals[1].plannedStimulusCount = 1; context.evals[1].plannedStimulusNames = ["missing"]; },
    ];
    for (const mutate of mutations) {
        const run = filteredInvocation(t, { mutate });
        assert.equal(run.exit, 1);
        assert.equal(run.metadata.complete, false);
        const summary = runSummary(run.root, [run.shard]);
        assert.equal(summary.child.status, 1);
        assert.equal(summary.result.complete, false);
    }
});

test("the pinned CLI captures real tag selection with an offline mock executor when installed", (t) => {
    const cli = fileURLToPath(new URL("../node_modules/@microsoft/vally-cli/dist/index.js", import.meta.url));
    if (!fs.existsSync(cli)) return t.skip("Optional pinned CLI smoke check requires npm ci in the eval scripts directory.");
    const root = setup(t);
    for (const mode of ["mixed", "failed", "all-filtered"]) {
        const directory = path.join(root, mode);
        fs.mkdirSync(directory);
        const files = ["first", "filtered"].map((name, index) => {
            const file = path.join(directory, `${name}.eval.yaml`);
            fs.writeFileSync(file, JSON.stringify({
                name: "same name", version: "1.0", type: "capability", defaults: { executor: "mock", runs: 2 },
                stimuli: [{
                    name: "smoke", prompt: "ok", tags: { mode: index === 1 || mode === "all-filtered" ? "trigger" : "forced" },
                    graders: [{ type: "output-contains", config: { substring: mode === "failed" ? "not-present" : "ok" } }],
                }],
            }));
            return file;
        });
        const outputDir = path.join(directory, "raw");
        const exit = runShard({ evalArgs: files.map(file => `-e ${file}`).join(" "), shardName: "area_cli", outputDir,
            vallyArguments: ["--tag", "mode=forced", "--runs", 2, "--workers", 1] }, {
            spawn(command, args, options) {
                return spawnSync(command, args, { ...options, cwd: root, timeout: 30_000 });
            },
        });
        assert.equal(exit, mode === "mixed" ? 0 : 1);
        const output = path.join(directory, "download", "eval-result-area_cli-1");
        const metadata = stageShardResults({ resultsRoot: outputDir, outputDirectory: output, shardName: "area_cli", attempt: 1 });
        assert.equal(metadata.complete, mode !== "all-filtered");
        const verdict = getVallyShardVerdict({ resultsDir: outputDir, request: metadata.request });
        assert.equal(verdict.complete, true, verdict.lines.join("\n"));
        assert.equal(verdict.counts.skipped, mode === "all-filtered" ? 2 : 1);
        fs.writeFileSync(path.join(directory, "job-attempts.json"), JSON.stringify({
            schemaVersion: 1, valid: true, attempts: { area_cli: { attempt: 1, complete: true } },
        }));
        const summary = runSummary(directory, ["area_cli"]);
        assert.equal(summary.child.status, mode === "all-filtered" ? 1 : 0, summary.child.stderr);
        assert.match(summary.markdown, new RegExp(`results — ${mode === "mixed" ? "PASSED" : mode === "failed" ? "FAILED" : "INCOMPLETE"}`));
        if (mode === "mixed") {
            assert.deepEqual(summary.result.totals, { scenarios: 1, failed: 0, skipped: 0 });
            assert.deepEqual(summary.result.evalVerdicts, [{ shard: "area_cli", succeeded: true, passed: 1, skipped: 1, failed: 0 }]);
        }
    }
});

test("Summary refuses missing or stale selection evidence after staging", (t) => {
    for (const mutate of [
        output => fs.unlinkSync(path.join(output, "eval-selection.json")),
        output => {
            const file = path.join(output, "eval-selection.json"), evidence = readJson(file);
            evidence.requestId = "older-request";
            fs.writeFileSync(file, JSON.stringify(evidence));
        },
        output => {
            const file = path.join(output, "eval-selection.json"), evidence = readJson(file);
            evidence.status = "cancelled";
            fs.writeFileSync(file, JSON.stringify(evidence));
        },
        output => fs.writeFileSync(path.join(output, "eval-selection.json"), "{"),
    ]) {
        const run = filteredInvocation(t);
        mutate(run.output);
        const summary = runSummary(run.root, [run.shard]);
        assert.equal(summary.child.status, 1);
        assert.equal(summary.result.complete, false);
    }
});

test("completed failing evaluations stage exact raw bytes and all JUnit, but no unrelated files", (t) => {
    const root = setup(t);
    const source = invocation(root, "source", { failed: true });
    fs.writeFileSync(path.join(source, "debug.log"), "not bundled");
    fs.writeFileSync(path.join(source, "mcp.dll"), "not bundled");
    fs.mkdirSync(path.join(source, "nested"));
    fs.copyFileSync(path.join(source, "eval-results.junit.xml"), path.join(source, "nested", "eval-results.junit.xml"));
    const output = path.join(root, "staged");
    const result = stageShardResults({ resultsRoot: source, outputDirectory: output, shardName: "area_test", attempt: 2 });
    assert.deepEqual(result, { schemaVersion: 1, shard: "area_test", attempt: 2, complete: true, trials: 1, reason: null });
    assert.deepEqual(readJson(path.join(output, "shard.json")), result);
    assert.deepEqual(fs.readdirSync(output).sort(), ["junit", "results.jsonl", "shard.json"]);
    assert.deepEqual(fs.readdirSync(path.join(output, "junit")), ["0.junit.xml", "1.junit.xml"]);
    assert.deepEqual(fs.readFileSync(path.join(output, "results.jsonl")), fs.readFileSync(path.join(source, "results.jsonl")));
});

test("missing, interrupted and corrupt invocations publish incomplete markers", (t) => {
    const root = setup(t);
    for (const [index, options] of [{ summary: false }, { malformed: true }, { junit: false }].entries()) {
        const source = invocation(root, `source-${index}`, options);
        const output = path.join(root, `stage-${index}`);
        const result = stageShardResults({ resultsRoot: source, outputDirectory: output, shardName: "test", attempt: 1 });
        assert.equal(result.complete, false);
        assert.equal(result.trials, 1);
        assert.ok(result.reason);
        assert.deepEqual(readJson(path.join(output, "shard.json")), result);
        assert.deepEqual(fs.readFileSync(path.join(output, "results.jsonl")), fs.readFileSync(path.join(source, "results.jsonl")));
    }
    const output = path.join(root, "empty");
    const empty = stageShardResults({ resultsRoot: path.join(root, "not-created"), outputDirectory: output, shardName: "test", attempt: 1 });
    assert.equal(empty.complete, false);
    assert.equal(empty.trials, 0);
    assert.deepEqual(fs.readdirSync(output).sort(), ["junit", "shard.json"]);
});

test("non-object JSONL and empty final summaries are incomplete, and a trial invalidates an earlier summary", (t) => {
    const root = setup(t);
    const suffixes = ["null", "[]", "42", '{"type":"run-summary","evals":[]}',
        '{"type":"run-summary","evals":null}', '{"type":"trial-result","status":"success"}'];
    for (const [index, suffix] of suffixes.entries()) {
        const source = invocation(root, `source-${index}`);
        fs.appendFileSync(path.join(source, "results.jsonl"), suffix + "\n");
        const result = stageShardResults({ resultsRoot: source, outputDirectory: path.join(root, `staged-${index}`), shardName: "test", attempt: 1 });
        assert.equal(result.complete, false);
    }
});

test("untyped trial records, CRLF and blank lines retain the reference completion semantics", (t) => {
    const root = setup(t);
    const source = invocation(root, "source");
    fs.writeFileSync(path.join(source, "results.jsonl"), '\r\n{"status":"success"}\r\n \r\n{"type":"run-summary","evals":[{"name":"legacy"}]}\r\n');
    const result = stageShardResults({ resultsRoot: source, outputDirectory: path.join(root, "staged"), shardName: "test", attempt: 1 });
    assert.equal(result.complete, true);
    assert.equal(result.trials, 1);
});

test("staging selects the same newest invocation as the shard verdict", (t) => {
    const root = setup(t);
    const old = invocation(root, "runs/old");
    const latest = invocation(root, "runs/new", { failed: true });
    fs.utimesSync(path.join(old, "results.jsonl"), 1, 1);
    fs.utimesSync(path.join(latest, "results.jsonl"), 2, 2);
    const output = path.join(root, "stage");
    assert.equal(getVallyShardVerdict({ resultsDir: path.join(root, "runs") }).passed, false);
    stageShardResults({ resultsRoot: path.join(root, "runs"), outputDirectory: output, shardName: "test", attempt: 1 });
    assert.deepEqual(fs.readFileSync(path.join(output, "results.jsonl")), fs.readFileSync(path.join(latest, "results.jsonl")));
    assert.deepEqual(fs.readFileSync(path.join(output, "junit", "0.junit.xml")), fs.readFileSync(path.join(latest, "eval-results.junit.xml")));
});

test("equal-mtime invocation ties use the verdict's path order, not localeCompare", (t) => {
    const root = setup(t);
    const first = invocation(root, "runs/Z");
    const last = invocation(root, "runs/a", { failed: true });
    for (const directory of [first, last]) fs.utimesSync(path.join(directory, "results.jsonl"), 1, 1);
    const output = path.join(root, "stage");
    assert.equal(getVallyShardVerdict({ resultsDir: path.join(root, "runs") }).passed, false);
    stageShardResults({ resultsRoot: path.join(root, "runs"), outputDirectory: output, shardName: "test", attempt: 1 });
    assert.deepEqual(fs.readFileSync(path.join(output, "results.jsonl")), fs.readFileSync(path.join(last, "results.jsonl")));
});

test("a corrupt newest invocation never falls back to older complete output", (t) => {
    const root = setup(t);
    const old = invocation(root, "runs/old");
    const latest = invocation(root, "runs/new", { malformed: true });
    fs.utimesSync(path.join(old, "results.jsonl"), 1, 1);
    fs.utimesSync(path.join(latest, "results.jsonl"), 2, 2);
    const output = path.join(root, "stage");
    const result = stageShardResults({ resultsRoot: path.join(root, "runs"), outputDirectory: output, shardName: "test", attempt: 1 });
    assert.equal(result.complete, false);
    assert.deepEqual(fs.readFileSync(path.join(output, "results.jsonl")), fs.readFileSync(path.join(latest, "results.jsonl")));
});

test("staging requires an empty destination and does not delete existing contents", (t) => {
    const root = setup(t);
    const source = invocation(root, "source");
    const output = path.join(root, "staged");
    fs.mkdirSync(output);
    fs.writeFileSync(path.join(output, "keep.txt"), "keep me");
    assert.throws(() => stageShardResults({ resultsRoot: source, outputDirectory: output, shardName: "test", attempt: 1 }), /must be empty/);
    assert.deepEqual(fs.readdirSync(output), ["keep.txt"]);
    assert.equal(fs.readFileSync(path.join(output, "keep.txt"), "utf8"), "keep me");
});

test("invalid shard identities or attempts are rejected before creating an output", (t) => {
    const root = setup(t);
    const output = path.join(root, "staged");
    for (const shardName of ["", "../escape", "a/b", "a\\b", "a\n", "x".repeat(201), undefined]) {
        assert.throws(() => stageShardResults({ resultsRoot: root, outputDirectory: output, shardName, attempt: 1 }));
    }
    for (const attempt of [0, -1, 1.5, NaN, Infinity, Number.MAX_SAFE_INTEGER + 1]) {
        assert.throws(() => stageShardResults({ resultsRoot: root, outputDirectory: output, shardName: "test", attempt }));
    }
    assert.equal(fs.existsSync(output), false);
});

test("symbolic-link destinations are not treated as owned empty directories", (t) => {
    const root = setup(t);
    const source = invocation(root, "source");
    const target = path.join(root, "target");
    const output = path.join(root, "link");
    fs.mkdirSync(target);
    fs.symlinkSync(target, output, "junction");
    assert.throws(() => stageShardResults({ resultsRoot: source, outputDirectory: output, shardName: "test", attempt: 1 }), /symbolic link/);
    assert.deepEqual(fs.readdirSync(target), []);
});

test("oversized raw files are not read or copied, but JUnit and an incomplete marker survive", (t) => {
    const root = setup(t);
    const source = invocation(root, "source");
    const fd = fs.openSync(path.join(source, "results.jsonl"), "r+");
    try { fs.ftruncateSync(fd, 128 * 1024 * 1024 + 1); } finally { fs.closeSync(fd); }
    const output = path.join(root, "stage");
    const result = stageShardResults({ resultsRoot: source, outputDirectory: output, shardName: "test", attempt: 1 });
    assert.equal(result.complete, false);
    assert.match(result.reason, /oversized/);
    assert.equal(fs.existsSync(path.join(output, "results.jsonl")), false);
    assert.deepEqual(fs.readdirSync(path.join(output, "junit")), ["0.junit.xml"]);
    assert.equal(readJson(path.join(output, "shard.json")).complete, false);
});

test("summary selects latest expected attempts once; completed failures remain eligible for publication", (t) => {
    const root = setup(t);
    artifact(root, "area_a", 1, { failed: true });
    artifact(root, "area_a", 2);
    artifact(root, "area_b", 1, { failed: true });
    artifact(root, "unrequested", 9);
    const { child, markdown, result, index } = runSummary(root, ["area_b", "area_a"]);
    assert.equal(child.status, 0, child.stderr);
    assert.match(child.stdout, /##vso\[task.setvariable variable=EvalSummaryComplete\]true/);
    assert.deepEqual(result, {
        schemaVersion: 1, complete: true,
        shards: [{ shard: "area_a", attempt: 2, complete: true, reason: null }, { shard: "area_b", attempt: 1, complete: true, reason: null }],
        totals: { scenarios: 2, failed: 1, skipped: 0 },
    });
    assert.match(markdown, /results — FAILED/);
    assert.match(markdown, /\| area_a \| 2 \| Complete \|/);
    assert.deepEqual(fs.readdirSync(path.join(root, "selected")).sort(), ["eval-result-area_a-2", "eval-result-area_b-1"]);
    assert.deepEqual(index, {
        schemaVersion: 1, complete: true, expectedShards: ["area_a", "area_b"],
        attempts: [{ shard: "area_a", attempt: 2, directory: "eval-result-area_a-2" }, { shard: "area_b", attempt: 1, directory: "eval-result-area_b-1" }],
    });
});

test("a later incomplete attempt and a missing shard never fall back to complete older artifacts", (t) => {
    const root = setup(t);
    artifact(root, "area_a", 1);
    artifact(root, "area_a", 2, { junit: false });
    const { child, markdown, result, index } = runSummary(root, ["area_a", "area_missing"]);
    assert.equal(child.status, 1);
    assert.match(child.stdout, /##vso\[task.setvariable variable=EvalSummaryComplete\]false/);
    assert.equal(result.complete, false);
    assert.equal(index.complete, false);
    assert.match(markdown, /results — INCOMPLETE/);
    assert.doesNotMatch(markdown, /results — PASSED/);
    assert.equal(result.shards[0].attempt, 2);
    assert.equal(result.shards[1].attempt, null);
    assert.equal(result.totals.scenarios, 0);
    assert.deepEqual(index.expectedShards, ["area_a", "area_missing"]);
    assert.deepEqual(index.attempts, [{ shard: "area_a", attempt: 2, directory: "eval-result-area_a-2" }]);
});

test("attempt selection is numeric and includes the newest directory even when it is empty", (t) => {
    const root = setup(t);
    artifact(root, "area_a", 9);
    fs.mkdirSync(path.join(root, "download", "eval-result-area_a-10"));
    fs.writeFileSync(path.join(root, "job-attempts.json"), JSON.stringify({ schemaVersion: 1, valid: true,
        attempts: { area_a: { attempt: 10, complete: true } } }));
    const { child, result, index } = runSummary(root, ["area_a"]);
    assert.equal(child.status, 1);
    assert.equal(result.shards[0].attempt, 10);
    assert.equal(result.totals.scenarios, 0);
    assert.equal(index.attempts[0].attempt, 10);
    assert.deepEqual(fs.readdirSync(path.join(root, "selected")), ["eval-result-area_a-10"]);
});

test("zero parsed JUnit cases make that shard incomplete even when another shard has results", (t) => {
    const root = setup(t);
    const output = artifact(root, "area_a", 1);
    fs.writeFileSync(path.join(output, "junit", "0.junit.xml"), "<testsuites />");
    artifact(root, "area_b", 1);
    const { child, result, index, markdown } = runSummary(root, ["area_a", "area_b"]);
    assert.equal(child.status, 1);
    assert.equal(result.complete, false);
    assert.equal(index.complete, false);
    assert.equal(result.totals.scenarios, 1);
    assert.match(result.shards[0].reason, /no evaluation testcases/);
    assert.equal(result.shards[1].complete, true);
    assert.match(markdown, /results — INCOMPLETE/);
});

test("bad completion metadata cannot hide available diagnostic JUnit", (t) => {
    const root = setup(t);
    const base = { schemaVersion: 1, shard: "area_a", attempt: 1, complete: true, trials: 1 };
    const markers = ["not JSON", "null", JSON.stringify({}), JSON.stringify({ ...base, schemaVersion: 2 }),
        JSON.stringify({ ...base, shard: "other" }), JSON.stringify({ ...base, attempt: 2 }),
        JSON.stringify({ ...base, complete: "true" }), JSON.stringify({ ...base, trials: 0 }),
        JSON.stringify({ ...base, trials: 1.5 }), JSON.stringify({ ...base, trials: 2 }),
        JSON.stringify({ ...base, padding: " ".repeat(64 * 1024) })];
    for (const [index, marker] of markers.entries()) {
        const directory = path.join(root, `case-${index}`);
        const output = artifact(directory, "area_a", 1);
        fs.writeFileSync(path.join(output, "shard.json"), marker);
        const selection = selectSummaryResults({ resultsRoot: path.join(directory, "download"), selectedRoot: path.join(directory, "selected"),
            expectedShards: ["area_a"], jobAttempts: readJson(path.join(directory, "job-attempts.json")) });
        assert.equal(selection.complete, false);
        assert.deepEqual(fs.readdirSync(path.join(directory, "selected", "eval-result-area_a-1", "junit")), ["0.junit.xml"]);
    }
});

test("missing or corrupted raw results override a complete marker without losing diagnostic cases", (t) => {
    const root = setup(t);
    for (const corrupt of [false, true]) {
        const directory = path.join(root, String(corrupt));
        artifact(directory, "area_a", 1);
        const output = artifact(directory, "area_a", 2);
        if (corrupt) fs.appendFileSync(path.join(output, "results.jsonl"), "not JSON\n");
        else fs.unlinkSync(path.join(output, "results.jsonl"));
        const { child, result, index } = runSummary(directory, ["area_a"]);
        assert.equal(child.status, 1);
        assert.equal(result.complete, false);
        assert.equal(result.shards[0].attempt, 2);
        assert.equal(result.totals.scenarios, 1);
        assert.equal(index.complete, false);
    }
});

test("legacy-layout JUnit is diagnostic only, and never causes fallback to an older attempt", (t) => {
    const root = setup(t);
    artifact(root, "area_a", 1);
    const latest = path.join(root, "download", "eval-result-area_a-2");
    fs.mkdirSync(latest);
    fs.writeFileSync(path.join(latest, "eval-results.junit.xml"), '<testsuite><testcase name="latest"><failure /></testcase></testsuite>');
    fs.writeFileSync(path.join(root, "job-attempts.json"), JSON.stringify({ schemaVersion: 1, valid: true,
        attempts: { area_a: { attempt: 2, complete: true } } }));
    const { child, result, index, markdown } = runSummary(root, ["area_a"]);
    assert.equal(child.status, 1);
    assert.equal(result.complete, false);
    assert.deepEqual(result.totals, { scenarios: 1, failed: 1, skipped: 0 });
    assert.equal(index.attempts[0].attempt, 2);
    assert.match(markdown, /latest \(0\/1 runs passed\)/);
    assert.equal(fs.existsSync(path.join(root, "selected", "eval-result-area_a-1")), false);
});

test("failed Prepare retains incomplete summary contracts without inferring expected shards", (t) => {
    const root = setup(t);
    for (const [index, matrix] of [undefined, "", "not JSON", "{}", "[]"].entries()) {
        const directory = path.join(root, `case-${index}`);
        artifact(directory, "arrived", 1);
        const { child, markdown, result, index: shardIndex } = runSummary(directory, [], { matrix });
        assert.equal(child.status, 1);
        assert.equal(result.complete, false);
        assert.equal(result.totals.scenarios, 0);
        assert.match(markdown, /results — INCOMPLETE/);
        assert.match(markdown, /check the Prepare stage/);
        assert.deepEqual(shardIndex, { schemaVersion: 1, complete: false, expectedShards: [], attempts: [] });
        assert.deepEqual(fs.readdirSync(path.join(directory, "selected")), []);
    }
});

test("a missing artifact root reports every expected shard missing", (t) => {
    const root = setup(t);
    const { child, result, index } = runSummary(root, ["area_a", "area_b"]);
    assert.equal(child.status, 1);
    assert.equal(result.complete, false);
    assert.equal(result.totals.scenarios, 0);
    assert.ok(result.shards.every((entry) => entry.attempt === null));
    assert.deepEqual(index.expectedShards, ["area_a", "area_b"]);
    assert.deepEqual(index.attempts, []);
});

test("summary cannot publish when timeline evidence is unavailable, invalid or corrupt", (t) => {
    const root = setup(t);
    for (const mode of ["invalid", "missing", "corrupt"]) {
        const directory = path.join(root, mode);
        artifact(directory, "area_a", 1);
        const attempts = path.join(directory, "job-attempts.json");
        if (mode === "invalid") fs.writeFileSync(attempts, JSON.stringify({ valid: false }));
        if (mode === "missing") fs.unlinkSync(attempts);
        if (mode === "corrupt") fs.writeFileSync(attempts, "not JSON");
        const output = path.join(directory, "summary", "eval-summary.md");
        const child = runCli("build-eval-summary.ts", ["--results-root", path.join(directory, "download"),
            "--selected-root", path.join(directory, "selected"), "--output-path", output], {
            TF_BUILD: "true", EVAL_EXPECTED_MATRIX: JSON.stringify({ a: { shardName: "area_a" } }),
        });
        assert.equal(child.status, 1); assert.match(child.stdout, /EvalSummaryComplete\]false/);
        assert.equal(readJson(path.join(directory, "download", "shard-index.json")).complete, false);
        assert.equal(readJson(path.join(directory, "summary", "eval-summary.json")).totals.scenarios, 0);
        assert.deepEqual(fs.readdirSync(path.join(directory, "selected")), []);
        assert.deepEqual(readJson(path.join(directory, "download", "shard-index.json")).attempts, []);
        assert.match(fs.readFileSync(output, "utf8"), /timeline/);
        assert.equal(fs.existsSync(path.join(directory, "summary", "job-attempts.json")), false, "Rendering never fabricates timeline evidence");
    }
});

test("selection rejects stale destinations and never treats zero expected shards as complete", (t) => {
    const root = setup(t);
    artifact(root, "area_a", 1);
    const selectedRoot = path.join(root, "selected");
    fs.mkdirSync(selectedRoot);
    fs.writeFileSync(path.join(selectedRoot, "keep.txt"), "keep me");
    assert.throws(() => selectSummaryResults({ resultsRoot: path.join(root, "download"), selectedRoot, expectedShards: ["area_a"] }), /must be empty/);
    assert.equal(fs.readFileSync(path.join(selectedRoot, "keep.txt"), "utf8"), "keep me");
    assert.equal(fs.existsSync(path.join(root, "download", "shard-index.json")), false);
    const selection = selectSummaryResults({ resultsRoot: path.join(root, "download"), selectedRoot: path.join(root, "empty-selection"), expectedShards: [] });
    assert.equal(selection.complete, false);
    assert.equal(selection.shardInput.complete, false);
    assert.deepEqual(selection.shardInput.attempts, []);
});

test("ambiguous numeric attempt names and invalid attempts are rejected", (t) => {
    const root = setup(t);
    for (const [index, names] of [["01", "1", "2"], ["0"], ["9007199254740992"]].entries()) {
        const directory = path.join(root, `case-${index}`);
        const resultsRoot = path.join(directory, "download");
        for (const name of names) fs.mkdirSync(path.join(resultsRoot, `eval-result-area_a-${name}`), { recursive: true });
        assert.throws(() => selectSummaryResults({ resultsRoot, selectedRoot: path.join(directory, "selected"), expectedShards: ["area_a"] }), /artifact attempt/i);
    }
});

test("staging CLI logs counts and sanitized warnings, never the raw invalid record", (t) => {
    const root = setup(t);
    const source = invocation(root, "source");
    const privateText = "SYNTHETIC_RAW_RECORD_DO_NOT_LOG";
    fs.appendFileSync(path.join(source, "results.jsonl"), privateText);
    const output = path.join(root, "stage");
    const child = runCli("lib/shard-results.ts", ["--results-root", source, "--output-directory", output, "--shard-name", "area_test", "--attempt", "3"]);
    assert.equal(child.status, 0, child.stderr);
    assert.match(child.stdout, /Staged area_test attempt 3: 1 trials; incomplete/);
    assert.match(child.stdout, /##vso\[task.logissue type=warning\]/);
    assert.ok(!(child.stdout + child.stderr).includes(privateText));
    assert.equal(readJson(path.join(output, "shard.json")).complete, false);
});

test("summary CLI without selected-root preserves legacy JUnit-only behavior and default output", (t) => {
    const root = setup(t);
    const results = path.join(root, "download", "eval-result-legacy");
    fs.mkdirSync(results, { recursive: true });
    fs.writeFileSync(path.join(results, "junit.xml"), '<testsuite><testcase name="ok" /></testsuite>');
    const child = runCli("build-eval-summary.ts", ["--results-root", path.join(root, "download")],
        { TF_BUILD: "true", EVAL_EXPECTED_MATRIX: "invalid matrix is irrelevant in legacy mode" }, root);
    assert.equal(child.status, 0, child.stderr);
    assert.match(fs.readFileSync(path.join(root, "eval-summary.md"), "utf8"), /results — PASSED/);
    assert.match(child.stdout, /##vso\[task.uploadsummary\]/);
    assert.doesNotMatch(child.stdout, /EvalSummaryComplete/);
    assert.equal(fs.existsSync(path.join(root, "eval-summary.json")), false);
    assert.equal(fs.existsSync(path.join(root, "download", "shard-index.json")), false);
});

test("a selected-root flag without a value cannot silently fall back to legacy mode", (t) => {
    const root = setup(t);
    const child = runCli("build-eval-summary.ts", ["--results-root", root, "--selected-root"], { TF_BUILD: "true" }, root);
    assert.equal(child.status, 1);
    assert.match(child.stderr, /Missing value for --selected-root/);
    assert.match(child.stdout, /##vso\[task.setvariable variable=EvalSummaryComplete\]false/);
    assert.equal(fs.existsSync(path.join(root, "eval-summary.md")), false);
});

test("invalid Prepare cannot reuse a stale selected directory", (t) => {
    const root = setup(t);
    const selected = path.join(root, "selected");
    fs.mkdirSync(selected);
    fs.writeFileSync(path.join(selected, "keep.txt"), "keep me");
    const child = runCli("build-eval-summary.ts", ["--results-root", path.join(root, "download"), "--selected-root", selected],
        { TF_BUILD: "true", EVAL_EXPECTED_MATRIX: "{}" }, root);
    assert.equal(child.status, 1);
    assert.match(child.stderr, /must be empty/);
    assert.match(child.stdout, /##vso\[task.setvariable variable=EvalSummaryComplete\]false/);
    assert.deepEqual(fs.readdirSync(selected), ["keep.txt"]);
    assert.equal(fs.readFileSync(path.join(selected, "keep.txt"), "utf8"), "keep me");
});

const timelineEnv = { SYSTEM_COLLECTIONURI: "https://dev.azure.com/azure-sdk/", SYSTEM_TEAMPROJECTID: "00000000-0000-4000-8000-000000000001",
    BUILD_BUILDID: "1001", SYSTEM_ACCESSTOKEN: "fixture-token", EVAL_EXPECTED_MATRIX: '{"a":{"shardName":"a"}}' };
const timelineRecord = { type: "Job", identifier: "Eval.RunShard.a", attempt: 1, state: "completed", result: "failed" };

test("timeline uses matrix identifiers, highest attempts and completed state, rejecting ambiguous attempts", () => {
    const matrix = { a: { shardName: "a" } }, records = [timelineRecord, { ...timelineRecord, attempt: 2 },
        { ...timelineRecord, identifier: "OtherEval.RunShard.a", attempt: 3 }];
    assert.deepEqual(latestShardAttempts({ records }, matrix).attempts.a, { attempt: 2, complete: true });
    records[1].result = "canceled";
    assert.equal(latestShardAttempts({ records }, matrix).attempts.a.complete, false);
    assert.throws(() => latestShardAttempts({ records: [] }, matrix));
    assert.throws(() => latestShardAttempts({ records }, {}));
    assert.throws(() => latestShardAttempts({ records: [timelineRecord, { ...timelineRecord, result: "canceled" }] }, matrix), /Ambiguous/);
});

test("newer failed attempt with no artifact cannot adopt an older complete artifact", t => {
    const root = setup(t); artifact(root, "a", 1);
    for (const [index, jobAttempts] of [undefined, null,
        { schemaVersion: 1, valid: true, attempts: { a: { attempt: 2, complete: true } } },
        { schemaVersion: 1, valid: true, attempts: { a: { attempt: 1, complete: false } } },
        { schemaVersion: 1, valid: false, attempts: {} }].entries()) {
        const selected = selectSummaryResults({ resultsRoot: path.join(root, "download"), selectedRoot: path.join(root, `selection-${index}`), expectedShards: ["a"], jobAttempts });
        assert.equal(selected.complete, false); assert.match(selected.status[0].reason, /timeline/);
        const matchingAttempt = jobAttempts?.valid === true && jobAttempts.attempts.a?.attempt === 1;
        assert.equal(selected.shardInput.attempts.length, matchingAttempt ? 1 : 0);
        assert.equal(fs.existsSync(path.join(root, `selection-${index}`, "eval-result-a-1", "junit", "0.junit.xml")), matchingAttempt);
    }
});

test("missing latest results contribute no older JUnit to Markdown, counts or selected test files", t => {
    const root = setup(t); artifact(root, "a", 1);
    const evidence = { schemaVersion: 1, valid: true, attempts: { a: { attempt: 2, complete: true } } };
    fs.writeFileSync(path.join(root, "job-attempts.json"), JSON.stringify(evidence));
    const { child, markdown, result, index } = runSummary(root, ["a"]);
    assert.equal(child.status, 1);
    assert.match(child.stdout, /EvalSummaryComplete\]false/);
    assert.equal(result.complete, false); assert.equal(index.complete, false);
    assert.equal(result.shards[0].attempt, 2); assert.match(result.shards[0].reason, /no matching artifact/);
    assert.deepEqual(result.totals, { scenarios: 0, failed: 0, skipped: 0 });
    assert.deepEqual(index.attempts, []);
    assert.deepEqual(fs.readdirSync(path.join(root, "selected")), []);
    assert.doesNotMatch(markdown, /source-a-1|results — PASSED/);
    assert.match(markdown, /results — INCOMPLETE/);
});

test("only the timeline-matching attempt is selected, even when newer unverified artifacts exist", t => {
    const root = setup(t); artifact(root, "a", 1); artifact(root, "a", 2, { failed: true }); artifact(root, "a", 3);
    fs.writeFileSync(path.join(root, "job-attempts.json"), JSON.stringify({ schemaVersion: 1, valid: true,
        attempts: { a: { attempt: 2, complete: true } } }));
    const { child, markdown, result, index } = runSummary(root, ["a"]);
    assert.equal(child.status, 0, child.stderr);
    assert.equal(result.complete, true); assert.equal(index.complete, true);
    assert.equal(result.shards[0].attempt, 2);
    assert.deepEqual(result.totals, { scenarios: 1, failed: 1, skipped: 0 });
    assert.deepEqual(fs.readdirSync(path.join(root, "selected")), ["eval-result-a-2"]);
    assert.deepEqual(index.attempts, [{ shard: "a", attempt: 2, directory: "eval-result-a-2" }]);
    assert.match(markdown, /results — FAILED/);
    assert.doesNotMatch(markdown, /source-a-1|source-a-3/);
});

test("timeline reads retry transient failures only, with a fixed three-attempt budget", async () => {
    const waits = []; let calls = 0;
    const result = await readShardAttempts(timelineEnv, { wait: async value => waits.push(value), fetchImpl: async (url, options) => {
        calls++; assert.equal(url.href, "https://dev.azure.com/azure-sdk/00000000-0000-4000-8000-000000000001/_apis/build/builds/1001/timeline?api-version=7.1");
        assert.equal(options.headers.authorization, "Bearer fixture-token"); assert.equal(options.redirect, "error");
        if (calls === 1) throw new Error("Lost response");
        if (calls === 2) return new Response("", { status: 503 });
        return Response.json({ records: [timelineRecord] });
    } });
    assert.equal(result.valid, true); assert.equal(calls, 3); assert.deepEqual(waits, [1000, 2000]);
    waits.length = 0; calls = 0;
    await readShardAttempts(timelineEnv, { wait: async value => waits.push(value), fetchImpl: async () => ++calls === 1 ?
        new Response("", { status: 429, headers: { "retry-after": "5" } }) : Response.json({ records: [timelineRecord] }) });
    assert.equal(calls, 2); assert.deepEqual(waits, [5000]);
    calls = 0;
    await assert.rejects(readShardAttempts(timelineEnv, { wait: async () => {}, fetchImpl: async () => { calls++; throw new Error("Offline"); } }));
    assert.equal(calls, 3);
    for (const status of [302, 401, 403]) {
        calls = 0;
        await assert.rejects(readShardAttempts(timelineEnv, { wait: () => assert.fail("Permanent failures do not retry"),
            fetchImpl: async () => { calls++; return new Response("", { status }); } }));
        assert.equal(calls, 1);
    }
});

test("invalid timeline configuration cannot send the build token to another endpoint", async () => {
    for (const collection of ["https://dev.azure.com:444/azure-sdk/", "https://dev.azure.com.attacker.example/azure-sdk/",
        "http://dev.azure.com/azure-sdk/", "https://user:password@dev.azure.com/azure-sdk/", "https://dev.azure.com/azure-sdk/?extra=1"]) {
        await assert.rejects(readShardAttempts({ ...timelineEnv, SYSTEM_COLLECTIONURI: collection }, { fetchImpl: () => assert.fail("Invalid endpoint reached fetch") }));
    }
});