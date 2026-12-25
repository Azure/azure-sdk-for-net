// Runs one Vally eval shard and gates on the eval verdict (from results.jsonl), not the
// `vally` exit code, since vally can exit non-zero on a teardown flake after a pass.

import { spawnSync } from "node:child_process";
import { randomUUID } from "node:crypto";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath, pathToFileURL } from "node:url";
import { assertSupportedEvalGate, getVallyShardVerdict, parseFailedTestsGate } from "./lib/verdict.ts";

// Invoke the pinned CLI with Node directly so arguments never pass through a shell.
const SCRIPT_DIR = path.dirname(fileURLToPath(import.meta.url));
const VALLY_CLI = path.join(SCRIPT_DIR, "node_modules", "@microsoft", "vally-cli", "dist", "index.js");

export function validateVallyArguments(value, { failOnFailedTests = false } = {}) {
  if (!Array.isArray(value) || value.some((arg) =>
    (typeof arg !== "string" && typeof arg !== "number") ||
    (typeof arg === "string" && arg.includes("\0")))) {
    throw new Error("Vally arguments must be an array of strings or numeric count values without null characters.");
  }
  // These options would change matrix selection, result collection or the verdict contract.
  const reserved = new Set([
    "--eval-spec", "--suite", "--work-dir", "--eval-plugin",
    "--output-dir", "--output", "--junit", "--threshold",
    "--require-pass", "--skip-grade", "--skip-validate",
  ]);
  const args = [];
  for (let index = 0; index < value.length; index++) {
    const option = value[index];
    if (typeof option !== "string" || !/^--[a-z][a-z0-9]*(?:-[a-z0-9]+)*$/.test(option)) {
      throw new Error(`Unsupported supplementary Vally option format: ${option}. Use --option value or --switch, not aliases or --option=value.`);
    }
    if (reserved.has(option) || reserved.has(option.replace(/^--no-/, "--"))) {
      throw new Error(`Reserved Vally option: ${option}. Eval selection, output and verdict settings are framework-owned.`);
    }
    let argument = value[index + 1];
    const isCount = option === "--runs" || option === "--workers";
    if (argument === undefined || (typeof argument === "string" && argument.startsWith("-"))) {
      if (isCount) {
        throw new Error(`Missing value for ${option}`);
      }
      args.push(option);
      continue;
    }
    // Azure template expansion can serialize even format('{0}', number) as a JSON number.
    if (typeof argument === "number") {
      if (!isCount || !Number.isSafeInteger(argument) || argument < 1) {
        throw new Error("Numeric values are supported only for positive integer --runs and --workers counts.");
      }
      argument = String(argument);
    }
    if (!argument) {
      throw new Error(`Missing value for ${option}`);
    }
    if (isCount &&
      (!/^[1-9]\d*$/.test(argument) || !Number.isSafeInteger(Number(argument)))) {
      throw new Error(`${option} must be a positive integer.`);
    }
    if (option === "--runs") {
      assertSupportedEvalGate({ runs: Number(argument), failOnFailedTests });
    }
    args.push(option, argument);
    index++;
  }
  return args;
}

/**
 * Executes the shard and returns the process exit code (0 pass, 1 fail). Side effects
 * (logging + Azure Pipelines `##vso` issues) go to the console; the verdict drives the code.
 *
 * @param {object} options
 * @param {string} options.evalArgs Whitespace-separated `-e <file>` args, exactly as the matrix emits them.
 * @param {string} options.shardName Shard name (log messages + result folder).
 * @param {string} options.outputDir `--output-dir` Vally writes results into.
 * @param {number} [options.threshold] Pass-rate gate forwarded to `vally eval --threshold`.
 * @param {(string | number)[]} [options.vallyArguments] Non-reserved options and switches; numeric trial/worker counts are normalized.
 * @returns {number} 0 when the shard verdict passes, 1 otherwise.
 */
export function runShard({ evalArgs, shardName, outputDir, threshold = 0.8, vallyArguments = [] },
  { spawn = spawnSync } = {}) {
  const evalArgList = evalArgs.split(/\s+/).filter(Boolean);
  const thresholdArg = String(threshold);
  const supplementaryArgs = validateVallyArguments(vallyArguments);
  if (!evalArgList.length || evalArgList.length % 2 !== 0 ||
      evalArgList.some((arg, index) => index % 2 === 0 ? arg !== "-e" : arg.startsWith("-"))) {
    throw new Error("Shard eval arguments must be explicit -e <file> pairs.");
  }
  const request = {
    id: randomUUID(),
    evalFiles: evalArgList.filter((_, index) => index % 2 === 1).map(file => path.resolve(file)),
    tags: supplementaryArgs.flatMap((arg, index) => arg === "--tag" ? [supplementaryArgs[index + 1]] : []),
  };
  if (new Set(request.evalFiles).size !== request.evalFiles.length) throw new Error("Duplicate shard eval files.");
  fs.mkdirSync(outputDir, { recursive: true });
  fs.writeFileSync(path.join(outputDir, "eval-request.json"), JSON.stringify(request) + "\n");

  console.log(
    `Running: vally eval ${evalArgs} --junit --threshold ${thresholdArg} --output-dir "${outputDir}"`
  );

  // Do NOT abort on a non-zero exit — the verdict below is authoritative.
  // Uses spawnSync (not the vendored execFile helper) on purpose: the shard needs vally's output
  // streamed live to the log (stdio: "inherit") and must keep going on a non-zero exit, whereas
  // the exec helper captures output and rejects on failure.
  const proc = spawn(
    process.execPath,
    [
      VALLY_CLI,
      "eval",
      ...evalArgList,
      ...supplementaryArgs,
      "--reporter-plugin",
      path.join(SCRIPT_DIR, "lib", "selection-reporter.mjs"),
      "--junit",
      "--threshold",
      thresholdArg,
      "--output-dir",
      outputDir,
    ],
    { stdio: "inherit", shell: false,
      env: { ...process.env, EVAL_SELECTION_REQUEST: JSON.stringify(request) } }
  );
  if (proc.error) throw proc.error;
  const vallyExit = proc.status ?? 1;

  const verdict = getVallyShardVerdict({ resultsDir: outputDir, threshold, request });
  for (const line of verdict.lines) {
    console.log(`  ${line}`);
  }

  if (!verdict.found) {
    console.log(
      `##vso[task.logissue type=error]Shard '${shardName}' produced no usable verdict (vally exit ${vallyExit}). Treating as failure.`
    );
    return 1;
  }

  if (verdict.passed) {
    if (verdict.hadExecutionErrors) {
      // Post-run teardown noise, not a mid-eval failure — verdict already passed; just log.
      console.log(
        `Shard '${shardName}' passed the pass-rate threshold; vally flagged execution errors (post-run teardown noise, not blocking).`
      );
    }
    if (vallyExit !== 0) {
      // vally's teardown can exit non-zero after the verdict is written — log, don't fail.
      console.log(
        `vally exited ${vallyExit} during post-run shutdown; shard '${shardName}' is PASSED per results.jsonl (exit code ignored).`
      );
    }
    console.log(`##[section]Shard '${shardName}' PASSED (verdict from results.jsonl).`);
    return 0;
  }

  console.log(
    `##vso[task.logissue type=error]Shard '${shardName}' FAILED - eval failure, incomplete results, or no matching stimuli. See verdict diagnostics above.`
  );
  return 1;
}

// ----- CLI -----

export function parseArgs(argv, env = process.env) {
  const options = {
    threshold: 0.8,
    vallyArguments: validateVallyArguments(JSON.parse(env.VALLY_ARGUMENTS_JSON ?? "[]"),
      { failOnFailedTests: parseFailedTestsGate(env.EVAL_FAIL_ON_FAILED_TESTS) }),
  };
  for (let i = 0; i < argv.length; i++) {
    const next = () => argv[++i];
    switch (argv[i]) {
      case "--validate-only":
        options.validateOnly = true;
        break;
      case "--eval-args":
        options.evalArgs = next();
        break;
      case "--shard-name":
        options.shardName = next();
        break;
      case "--output-dir":
        options.outputDir = next();
        break;
      case "--threshold":
        options.threshold = Number(next());
        break;
      default:
        throw new Error(`Unknown argument: ${argv[i]}`);
    }
  }
  if (!options.validateOnly) {
    for (const required of ["evalArgs", "shardName", "outputDir"]) {
      if (!options[required]) {
        throw new Error(`Missing required argument for ${required}.`);
      }
    }
  }
  return options;
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  try {
    const options = parseArgs(process.argv.slice(2));
    if (options.validateOnly) {
      console.log("Eval run configuration is supported.");
    } else {
      process.exit(runShard(options));
    }
  } catch (error) {
    console.error(error.message);
    process.exit(1);
  }
}
