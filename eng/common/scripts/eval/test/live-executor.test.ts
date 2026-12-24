import assert from "node:assert/strict";
import { describe, it } from "node:test";
import { createLiveExecutor } from "../lib/live-executor.js";

const token = "dummy-installation-credential-1234567890";
const stimulus = { name: "test", prompt: "test" };
const options = () => ({
  workDir: process.cwd(),
  timeout: 1000,
  mcpServers: {
    "azure-sdk-mcp": {
      type: "stdio",
      command: "dotnet",
      args: ["azsdk.dll", "start"],
      env: { AZSDKTOOLS_AGENT_TESTING: "true" },
    },
    unrelated: { type: "stdio", command: "unrelated" },
  },
});

describe("live MCP executor authentication", () => {
  it("injects only into the test MCP and preserves options, lifecycle, and caller configuration", async () => {
    const input = options();
    input.env = {
      GITHUB_TOKEN: token,
      GITHUB_PERSONAL_ACCESS_TOKEN: token,
      GH_TOKEN: token,
      SDK_TOKEN_ALIAS: token,
      COPILOT_GITHUB_TOKEN: "dummy-copilot-credential",
      GITHUB_COPILOT_API_TOKEN: "dummy-judge-credential",
      KEEP: "preserved",
    };
    const original = structuredClone(input);
    const result = { events: [], metadata: { model: "test" } };
    let shutDown = false;
    let tracing;
    const delegate = {
      name: "copilot-sdk",
      supportsMultiTurn: true,
      configureTracing(value) { tracing = value; },
      async execute(actualStimulus, actual) {
        assert.equal(actualStimulus, stimulus);
        assert.equal(actual.workDir, input.workDir);
        assert.equal(actual.timeout, input.timeout);
        assert.equal(actual.mcpServers["azure-sdk-mcp"].env.GITHUB_TOKEN, token);
        assert.equal(actual.mcpServers["azure-sdk-mcp"].env.AZSDKTOOLS_AGENT_TESTING, "true");
        assert.deepEqual(actual.mcpServers.unrelated, input.mcpServers.unrelated);
        assert.deepEqual(actual.env, {
          COPILOT_GITHUB_TOKEN: "dummy-copilot-credential",
          GITHUB_COPILOT_API_TOKEN: "dummy-judge-credential",
          KEEP: "preserved",
          GITHUB_TOKEN: "",
          GITHUB_PERSONAL_ACCESS_TOKEN: "",
        });
        return result;
      },
      async shutdown() { shutDown = true; },
    };
    const executor = createLiveExecutor(delegate, { GITHUB_PERSONAL_ACCESS_TOKEN: token });
    executor.configureTracing({ spansDir: "test" });
    assert.deepEqual(await executor.execute(stimulus, input), result);
    await executor.shutdown();
    assert.deepEqual(input, original);
    assert.deepEqual(tracing, { spansDir: "test" });
    assert.equal(shutDown, true);
  });

  it("fails before delegation when credentials are missing or the server is not test-mode stdio", async () => {
    const delegate = () => ({
      name: "copilot-sdk",
      async execute() { assert.fail("must not execute"); },
      async shutdown() {},
    });
    await assert.rejects(createLiveExecutor(delegate(), {}).execute(stimulus, options()),
      /requires GITHUB_PERSONAL_ACCESS_TOKEN/);
    for (const server of [undefined, { type: "http", url: "https://example.com" },
      { type: "stdio", command: "dotnet", env: { AZSDKTOOLS_AGENT_TESTING: "false" } }]) {
      const input = options();
      input.mcpServers["azure-sdk-mcp"] = server;
      await assert.rejects(createLiveExecutor(delegate(), { GITHUB_PERSONAL_ACCESS_TOKEN: token })
        .execute(stimulus, input), /requires the test-mode/);
    }
  });

  it("redacts credentials from saved trajectory and raw events without mutating delegate output", async () => {
    const raw = { type: "tool_result", data: { content: `echo ${token}` } };
    const trajectory = { events: [raw], metadata: {} };
    const captured = [];
    const executor = createLiveExecutor({
      name: "copilot-sdk",
      async execute(_stimulus, actual) {
        actual.onRawEvent(raw);
        return trajectory;
      },
      async shutdown() {},
    }, { GITHUB_PERSONAL_ACCESS_TOKEN: token });
    const result = await executor.execute(stimulus, {
      ...options(),
      onRawEvent: event => captured.push(event),
    });
    const saved = JSON.stringify({ result, captured });
    assert.ok(!saved.includes(token));
    assert.ok(saved.includes("[REDACTED]"));
    assert.equal(raw.data.content, `echo ${token}`);
  });

  it("redacts thrown startup errors, causes, and metadata without mutating the original", async () => {
    const original = new TypeError(`startup ${token}`, {
      cause: new AggregateError([new Error(`nested ${token}`)], `cause ${token}`),
    });
    original.code = "STARTUP_FAILED";
    original.details = { stderr: `echo ${token}` };
    const executor = createLiveExecutor({
      name: "copilot-sdk",
      async execute() { throw original; },
    }, { GITHUB_PERSONAL_ACCESS_TOKEN: token });
    await assert.rejects(executor.execute(stimulus, options()), error => {
      assert.ok(error instanceof TypeError);
      assert.equal(error.code, "STARTUP_FAILED");
      assert.equal(error.message, "startup [REDACTED]");
      assert.ok(!error.stack.includes(token));
      assert.ok(error.cause instanceof AggregateError);
      assert.equal(error.cause.message, "cause [REDACTED]");
      assert.equal(error.cause.errors[0].message, "nested [REDACTED]");
      assert.equal(error.details.stderr, "echo [REDACTED]");
      return true;
    });
    assert.equal(original.message, `startup ${token}`);
    assert.equal(original.cause.errors[0].message, `nested ${token}`);
  });

  it("preserves the DOMException brand when redacting an aborted request", async () => {
    const controller = new AbortController();
    controller.abort(new DOMException(`cancelled ${token}`, "AbortError"));
    const executor = createLiveExecutor({
      name: "copilot-sdk",
      async execute() { controller.signal.throwIfAborted(); },
    }, { GITHUB_PERSONAL_ACCESS_TOKEN: token });
    await assert.rejects(executor.execute(stimulus, options()), error => {
      assert.ok(error instanceof DOMException);
      assert.equal(error.name, "AbortError");
      assert.equal(error.message, "cancelled [REDACTED]");
      assert.equal(error.code, DOMException.ABORT_ERR);
      assert.ok(!error.stack.includes(token));
      return true;
    });
    assert.equal(controller.signal.reason.message, `cancelled ${token}`);
  });
});
