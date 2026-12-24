import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join, relative, resolve } from "node:path";
import { it } from "node:test";
import { fileURLToPath, pathToFileURL } from "node:url";
import { createLiveExecutor } from "../lib/live-executor.js";

const configPath = new URL("../../../../../evals/.vally.yaml", import.meta.url);
const specPath = new URL("../../../../../evals/workflows/live/release-planner.eval.yaml", import.meta.url);
const pipelinePath = new URL("../../../pipelines/live-eval.yml", import.meta.url);
const present = existsSync(configPath) && existsSync(specPath) && existsSync(pipelinePath);

it("loads the configured plugin and resolves the live scenario executor without replacing the default",
  { skip: !present }, async () => {
  const { createDefaultExecutorRegistry, loadExecutorPlugin, resolveExecutorName } = await import("@microsoft/vally");
  const { parse } = await import("yaml");
  const config = parse(readFileSync(configPath, "utf8"));
  const spec = parse(readFileSync(specPath, "utf8"));
  const pipeline = parse(readFileSync(pipelinePath, "utf8"));
  const registry = createDefaultExecutorRegistry();
  const defaultExecutor = registry.get("copilot-sdk");
  const credentials = {
    GITHUB_PERSONAL_ACCESS_TOKEN: "dummy-installation-credential-1234567890",
    GITHUB_TOKEN: "dummy-installation-credential-1234567890",
    GH_TOKEN: "dummy-installation-credential-1234567890",
    SDK_TOKEN_ALIAS: "dummy-installation-credential-1234567890",
    COPILOT_GITHUB_TOKEN: "dummy-copilot-credential",
    GITHUB_COPILOT_API_TOKEN: "dummy-judge-credential",
  };
  const saved = Object.fromEntries(Object.keys(credentials).map(key => [key, process.env[key]]));
  try {
    Object.assign(process.env, credentials);
    assert.deepEqual(config.plugins?.executor ?? [], []);
    const [option, plugin] = pipeline.extends.parameters.vallyArguments;
    assert.equal(option, "--executor-plugin");
    const pluginPath = resolve(fileURLToPath(new URL("../../../../../evals/", import.meta.url)), plugin);
    await loadExecutorPlugin(pluginPath, registry);
    for (const key of ["GITHUB_PERSONAL_ACCESS_TOKEN", "GITHUB_TOKEN", "GH_TOKEN", "SDK_TOKEN_ALIAS"]) {
      assert.equal(process.env[key], undefined);
    }
    assert.equal(process.env.COPILOT_GITHUB_TOKEN, credentials.COPILOT_GITHUB_TOKEN);
    assert.equal(process.env.GITHUB_COPILOT_API_TOKEN, credentials.GITHUB_COPILOT_API_TOKEN);
    const child = spawnSync(process.execPath, [
      "-e", "process.stdout.write(String('GITHUB_PERSONAL_ACCESS_TOKEN' in process.env))",
    ], { encoding: "utf8" });
    assert.equal(child.status, 0);
    assert.equal(child.stdout, "false");
    await assert.rejects(registry.get("azsdk-live").execute(
      { name: "test", prompt: "test" }, { workDir: process.cwd(), timeout: 1000 }),
      /requires the test-mode/);
    assert.equal(resolveExecutorName(spec.defaults.executor), "azsdk-live");
    assert.ok(registry.get("azsdk-live")?.supportsMultiTurn);
    assert.equal(registry.get("copilot-sdk"), defaultExecutor);
    assert.equal(defaultExecutor?.name, "copilot-sdk");
  } finally {
    for (const [key, value] of Object.entries(saved)) {
      if (value === undefined) delete process.env[key];
      else process.env[key] = value;
    }
  }
});

it("masks inherited repository credentials in the actual Vally runtime environment",
  { skip: !present }, async () => {
  const { CopilotSdkExecutor } = await import("@microsoft/vally/executor");
  const token = "dummy-installation-credential-1234567890";
  const saved = {
    GITHUB_TOKEN: process.env.GITHUB_TOKEN,
    GITHUB_PERSONAL_ACCESS_TOKEN: process.env.GITHUB_PERSONAL_ACCESS_TOKEN,
  };
  let created = false;
  const executor = createLiveExecutor(new CopilotSdkExecutor({
    createEnvClient(env) {
      created = true;
      assert.equal(env.GITHUB_TOKEN, "");
      assert.equal(env.GITHUB_PERSONAL_ACCESS_TOKEN, "");
      assert.equal(env.KEEP, "preserved");
      throw new Error(`startup ${token}`);
    },
  }), { GITHUB_PERSONAL_ACCESS_TOKEN: token });
  try {
    process.env.GITHUB_TOKEN = token;
    process.env.GITHUB_PERSONAL_ACCESS_TOKEN = token;
    await assert.rejects(executor.execute({ name: "startup", prompt: "test" }, {
      workDir: process.cwd(),
      timeout: 1000,
      env: { KEEP: "preserved" },
      mcpServers: {
        "azure-sdk-mcp": {
          type: "stdio",
          command: "unused",
          env: { AZSDKTOOLS_AGENT_TESTING: "true" },
        },
      },
    }), { message: "startup [REDACTED]" });
    assert.ok(created);
  } finally {
    for (const [key, value] of Object.entries(saved)) {
      if (value === undefined) delete process.env[key];
      else process.env[key] = value;
    }
    await executor.shutdown();
  }
});

it("loads the plugin for nested evals before actual Vally worker setup commands run",
  { skip: !present }, () => {
  const root = mkdtempSync(join(tmpdir(), "live-credential-order-"));
  try {
    const marker = join(root, "setup-checked.txt");
    const nested = join(root, "nested", "deeper");
    mkdirSync(nested, { recursive: true });
    const spec = join(nested, "credential-order.eval.yaml");
    mkdirSync(join(root, "skills"));
    writeFileSync(join(root, ".vally.yaml"), JSON.stringify({
      plugins: {},
    }));
    writeFileSync(spec, JSON.stringify({
      name: "live-credential-order",
      defaults: { executor: "mock", runs: 1, timeout: "10s" },
      scoring: { threshold: 1 },
      stimuli: ["first", "second"].map(name => ({
        name, prompt: "Check credential isolation.",
        environment: {
          commands: [
            "node -e \"for (const key of ['GITHUB_PERSONAL_ACCESS_TOKEN','GITHUB_TOKEN','GH_TOKEN','SDK_TOKEN_ALIAS']) "
            + "require('node:assert/strict').equal(process.env[key], undefined); "
            + "require('node:assert/strict').equal(process.env.COPILOT_GITHUB_TOKEN, 'dummy-copilot-credential'); "
            + "require('node:assert/strict').equal(process.env.GITHUB_COPILOT_API_TOKEN, 'dummy-judge-credential'); "
            + `require('node:fs').appendFileSync(new URL('${pathToFileURL(marker).href}'),'checked')\"`,
          ],
        },
        graders: [{ type: "output-contains", config: { substring: "Check credential isolation." } }],
      })),
    }));
    const result = spawnSync(process.execPath, [
      "--experimental-strip-types", fileURLToPath(new URL("../invoke-eval-shard.ts", import.meta.url)),
      "--eval-args", `-e ${relative(root, spec)}`, "--shard-name", "credential-order",
      "--output-dir", join(root, "results"),
    ], {
      cwd: root,
      env: {
        ...process.env,
        GITHUB_PERSONAL_ACCESS_TOKEN: "dummy-installation-credential-1234567890",
        GITHUB_TOKEN: "dummy-installation-credential-1234567890",
        GH_TOKEN: "dummy-installation-credential-1234567890",
        SDK_TOKEN_ALIAS: "dummy-installation-credential-1234567890",
        COPILOT_GITHUB_TOKEN: "dummy-copilot-credential",
        GITHUB_COPILOT_API_TOKEN: "dummy-judge-credential",
        VALLY_TELEMETRY_OPTOUT: "1",
        VALLY_ARGUMENTS_JSON: JSON.stringify([
          "--skill-dir", join(root, "skills"), "--workers", "2",
          "--executor-plugin", relative(root, fileURLToPath(new URL("../live-executor.js", import.meta.url))),
        ]),
      },
      encoding: "utf8",
      timeout: 30000,
    });
    assert.equal(result.status, 0, `${result.stdout}\n${result.stderr}`);
    assert.equal(readFileSync(marker, "utf8"), "checkedchecked");

    const mockSpec = JSON.parse(readFileSync(spec, "utf8"));
    for (const stimulus of mockSpec.stimuli) {
      stimulus.environment.commands = [
        "node -e \"require('node:assert/strict').equal(process.env.GITHUB_PERSONAL_ACCESS_TOKEN, "
        + "'dummy-shared-copilot-credential'); require('node:assert/strict').equal("
        + "process.env.COPILOT_GITHUB_TOKEN, process.env.GITHUB_PERSONAL_ACCESS_TOKEN)\"",
      ];
    }
    writeFileSync(spec, JSON.stringify(mockSpec));
    const mock = spawnSync(process.execPath, [
      fileURLToPath(new URL("../node_modules/@microsoft/vally-cli/dist/index.js", import.meta.url)),
      "eval", "-e", spec, "--skill-dir", join(root, "skills"),
      "--workers", "2", "--output-dir", join(root, "mock-results"), "--require-pass",
    ], {
      cwd: root,
      env: {
        ...process.env,
        GITHUB_PERSONAL_ACCESS_TOKEN: "dummy-shared-copilot-credential",
        COPILOT_GITHUB_TOKEN: "dummy-shared-copilot-credential",
        VALLY_TELEMETRY_OPTOUT: "1",
      },
      encoding: "utf8",
      timeout: 30000,
    });
    assert.equal(mock.status, 0, `${mock.stdout}\n${mock.stderr}`);
  } finally {
    rmSync(root, { recursive: true, force: true });
  }
});
