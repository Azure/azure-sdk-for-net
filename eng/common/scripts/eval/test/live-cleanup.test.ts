import assert from "node:assert/strict";
import fs from "node:fs";
import os from "node:os";
import path from "node:path";
import { afterEach, describe, it } from "node:test";

import { cleanupLiveEval, findProjectPlans, isGenerationPipelineMissing, requestWithContext } from "../cleanup-live-eval.ts";
import {
  discoverLiveCleanupCandidates,
  parseAzureSdkPullRequestUrl,
  requireTestReleasePlan,
  wasPullRequestCreatedDuringEval,
} from "../lib/live-cleanup.ts";

const roots = [];

function writeEvents(events) {
  const root = fs.mkdtempSync(path.join(os.tmpdir(), "live-cleanup-"));
  roots.push(root);
  const directory = path.join(root, "executor-session-logs", "trial-0");
  fs.mkdirSync(directory, { recursive: true });
  fs.writeFileSync(
    path.join(directory, "events.jsonl"),
    events.map((event) => JSON.stringify(event)).join("\n")
  );
  return root;
}

function start(toolCallId, toolName, argumentsValue) {
  return {
    type: "tool.execution_start",
    timestamp: "2026-08-18T08:00:00Z",
    data: { toolCallId, toolName, arguments: argumentsValue },
  };
}

function complete(toolCallId, content) {
  return {
    type: "tool.execution_complete",
    data: {
      toolCallId,
      success: true,
      result: { content: JSON.stringify(content) },
    },
  };
}

afterEach(() => {
  while (roots.length > 0) {
    fs.rmSync(roots.pop(), { recursive: true, force: true });
  }
});

describe("requestWithContext", () => {
  const url = "https://api.github.com/repos/Azure/azure-sdk-for-java/pulls/50170";

  it("recovers a read after a socket reset without changing the request", async () => {
    for (const code of ["UND_ERR_SOCKET", "ECONNRESET"]) {
      let attempts = 0;
      const waits = [];
      const options = { headers: { Authorization: "Bearer test-token" } };
      const response = { ok: true };
      assert.equal(await requestWithContext(url, options, async (requestedUrl, requestedOptions) => {
        assert.equal(requestedUrl, url);
        assert.equal(requestedOptions, options);
        if (++attempts === 1) throw new TypeError("fetch failed", { cause: { code } });
        return response;
      }, async (milliseconds) => { waits.push(milliseconds); }), response);
      assert.equal(attempts, 2);
      assert.deepEqual(waits, [1000]);
    }
  });

  it("fails closed after three failed reads with bounded backoff", async () => {
    let attempts = 0;
    const waits = [];
    await assert.rejects(requestWithContext(url, {}, async () => {
      attempts++;
      throw new TypeError("fetch failed", { cause: { code: "UND_ERR_SOCKET" } });
    }, async (milliseconds) => { waits.push(milliseconds); }), /UND_ERR_SOCKET/);
    assert.equal(attempts, 3);
    assert.deepEqual(waits, [1000, 2000]);
  });

  it("does not retry writes, cancellation, unknown transport errors, or HTTP denials", async () => {
    for (const options of [
      { method: "POST" },
      { method: "PATCH" },
      { signal: AbortSignal.abort() },
    ]) {
      let attempts = 0;
      await assert.rejects(requestWithContext(url, options, async () => {
        attempts++;
        throw new TypeError("fetch failed", { cause: { code: "UND_ERR_SOCKET" } });
      }, async () => assert.fail("This request must not be retried")), /UND_ERR_SOCKET/);
      assert.equal(attempts, 1);
    }
    await assert.rejects(requestWithContext(url, {}, async () => {
      throw new TypeError("fetch failed", { cause: { code: "ENOTFOUND" } });
    }, async () => assert.fail("Unknown transport failures must not be retried")), /ENOTFOUND/);
    for (const status of [401, 403, 404]) {
      const response = { ok: false, status };
      assert.equal(await requestWithContext(url, {}, async () => response,
        async () => assert.fail("HTTP denials must not be retried")), response);
    }
  });
});

describe("isGenerationPipelineMissing", () => {
  const pipelineUrl = "https://dev.azure.com/azure-sdk/internal/_build/results?buildId=123";

  it("accepts only an explicit missing-build response, not an existing build or failed request", async () => {
    for (const status of [200, 404, 401, 403, 500]) {
      const lookup = isGenerationPipelineMissing(pipelineUrl, {
        runCommand: () => ({ accessToken: "test-token" }),
        request: async (url, options) => {
          assert.equal(url, "https://dev.azure.com/azure-sdk/internal/_apis/build/builds/123?api-version=7.1");
          assert.equal(options.headers.Authorization, "Bearer test-token");
          return { ok: status === 200, status, json: async () => ({ typeKey: "BuildNotFoundException" }) };
        },
      });
      if (status === 200 || status === 404) {
        assert.equal(await lookup, status === 404);
      } else {
        await assert.rejects(lookup, new RegExp(`expiration check failed: ${status}`));
      }
    }
  });

  it("rejects project-level, unrecognized, and malformed 404 responses", async () => {
    for (const json of [
      async () => ({ typeKey: "ProjectDoesNotExistException" }),
      async () => ({}),
      async () => null,
      async () => { throw new SyntaxError("Not JSON"); },
    ]) {
      await assert.rejects(isGenerationPipelineMissing(pipelineUrl, {
        runCommand: () => ({ accessToken: "test-token" }),
        request: async () => ({ ok: false, status: 404, json }),
      }), /404 did not identify a missing build/);
    }
  });

  it("reports the failing endpoint and transport cause without request credentials", async () => {
    const failure = new TypeError("fetch failed", { cause: { code: "UND_ERR_CONNECT_TIMEOUT" } });
    await assert.rejects(isGenerationPipelineMissing(pipelineUrl, {
      runCommand: () => ({ accessToken: "test-token" }),
      request: async () => { throw failure; },
    }), (error) => {
      assert.match(error.message, /GET https:\/\/dev.azure.com\/azure-sdk\/internal\/_apis\/build\/builds\/123/);
      assert.match(error.message, /UND_ERR_CONNECT_TIMEOUT/);
      assert.equal(error.message.includes("test-token"), false);
      assert.equal(error.cause, failure);
      return true;
    });
  });

  it("rejects unrecognized pipeline URLs before obtaining credentials", async () => {
    for (const url of [
      "https://example.com/azure-sdk/internal/_build/results?buildId=123",
      "https://dev.azure.com/other-org/internal/_build/results?buildId=123",
      "https://dev.azure.com/azure-sdk/internal/_build/results?buildId=invalid",
    ]) {
      await assert.rejects(isGenerationPipelineMissing(url, {
        runCommand: () => assert.fail("Unrecognized URLs must not obtain credentials"),
      }), /unrecognized generation pipeline URL/);
    }
  });
});

describe("discoverLiveCleanupCandidates", () => {
  it("discovers a plan created during the eval", () => {
    const root = writeEvents([
      start("1", "azure-sdk-mcp-azsdk_create_release_plan", {}),
      complete("1", {
        release_plan_details: { workItemId: 36111, releasePlanId: 36111 },
      }),
    ]);

    const result = discoverLiveCleanupCandidates(root);
    assert.deepEqual(result.plans, [
      { kind: "workItemId", id: 36111, pullRequestUrls: [] },
    ]);
  });

  it("discovers a reused plan and its linked SDK pull request", () => {
    const pullRequestUrl = "https://github.com/Azure/azure-sdk-for-java/pull/50170";
    const root = writeEvents([
      start("1", "azure-sdk-mcp-azsdk_run_generate_sdk", {
        workItemId: 36111,
        language: "Java",
      }),
      start("2", "azure-sdk-mcp-azsdk_link_sdk_pull_request_to_release_plan", {
        workItemId: 36111,
        language: "Java",
        pullRequestUrl,
      }),
    ]);

    const result = discoverLiveCleanupCandidates(root);
    assert.deepEqual(result.plans, [
      { kind: "workItemId", id: 36111, pullRequestUrls: [pullRequestUrl] },
    ]);
  });

  it("ignores read-only release plan lookups", () => {
    const root = writeEvents([
      start("1", "azure-sdk-mcp-azsdk_get_release_plan", { workItemId: 12345 }),
      complete("1", { release_plan_details: { workItemId: 12345 } }),
    ]);

    assert.deepEqual(discoverLiveCleanupCandidates(root).plans, []);
  });

  it("discovers SDK detail updates using the current work-item argument", () => {
    const root = writeEvents([
      start("1", "azure-sdk-mcp-azsdk_update_sdk_details_in_release_plan", {
        releasePlanWorkItemId: 36111,
      }),
    ]);

    assert.deepEqual(discoverLiveCleanupCandidates(root).plans, [
      { kind: "workItemId", id: 36111, pullRequestUrls: [] },
    ]);
  });
});

describe("parseAzureSdkPullRequestUrl", () => {
  it("accepts Azure SDK language repository pull requests", () => {
    assert.deepEqual(
      parseAzureSdkPullRequestUrl("https://github.com/Azure/azure-sdk-for-python/pull/48616"),
      {
        owner: "Azure",
        repo: "azure-sdk-for-python",
        number: 48616,
        url: "https://github.com/Azure/azure-sdk-for-python/pull/48616",
      }
    );
  });

  it("rejects unrelated pull requests", () => {
    assert.equal(
      parseAzureSdkPullRequestUrl("https://github.com/Azure/azure-rest-api-specs/pull/45567"),
      undefined
    );
    assert.equal(
      parseAzureSdkPullRequestUrl("https://github.com/other/azure-sdk-for-java/pull/1"),
      undefined
    );
  });
});

describe("requireTestReleasePlan", () => {
  it("accepts only plans explicitly marked as test plans", () => {
    const candidate = { kind: "workItemId", id: 36111 };
    const details = { WorkItemId: 36111, IsTestReleasePlan: true };
    assert.equal(requireTestReleasePlan({ Release_Plan_Details: details }, candidate), details);
  });

  it("refuses non-test plans", () => {
    assert.throws(
      () =>
        requireTestReleasePlan(
          { release_plan_details: { workItemId: 12345, isTestReleasePlan: false } },
          { kind: "workItemId", id: 12345 }
        ),
      /Refusing to clean non-test release plan/
    );
  });

  it("refuses a response for a different plan", () => {
    assert.throws(
      () => requireTestReleasePlan(
        { release_plan_details: { workItemId: 99999, isTestReleasePlan: true } },
        { kind: "workItemId", id: 36111 }
      ),
      /does not match/
    );
  });
});

describe("cleanupLiveEval", () => {
  const project = "specification/contosowidgetmanager/Contoso.WidgetManager";
  const prUrl = "https://github.com/Azure/azure-sdk-for-java/pull/50170";

  function fixture(overrides = {}) {
    return {
      workItemId: 36111,
      releasePlanId: 1600,
      isTestReleasePlan: true,
      createdDate: "2026-01-01T00:00:00Z",
      apiSpecProjectPath: project,
      sdkInfo: [],
      ...overrides,
    };
  }

  it("pre-cleans only verified project test plans using Release Plan IDs", async () => {
    const calls = [];
    await cleanupLiveEval({
      azsdk: "azsdk.dll",
      typeSpecProject: project,
      queryPlans: (requestedProject) => {
        assert.equal(requestedProject, project);
        return [{ kind: "workItemId", id: 36111, pullRequestUrls: [] }];
      },
      runCli: (_, args) => {
        calls.push(args);
        return args[1] === "get"
          ? { release_plan_details: fixture({ sdkInfo: [{ sdkPullRequestUrl: prUrl }] }) }
          : { status: "Success", details: ["Release plan 1600 has been successfully abandoned."] };
      },
      getPullRequest: async () => ({
        state: calls.some((args) => args[1] === "abandon") ? "closed" : "open",
        created_at: "2026-01-01T00:00:00Z",
      }),
    });

    assert.deepEqual(calls.at(-1), [
      "release-plan", "abandon", "--release-plan-id", "1600",
    ]);
  });

  it("refuses non-test or wrong-project plans before any mutation", async () => {
    for (const overrides of [
      { isTestReleasePlan: false },
      { apiSpecProjectPath: "specification/another-project" },
    ]) {
      await assert.rejects(cleanupLiveEval({
        azsdk: "azsdk.dll",
        typeSpecProject: project,
        queryPlans: () => [{ kind: "workItemId", id: 36111, pullRequestUrls: [] }],
        runCli: (_, args) => {
          assert.equal(args[1], "get");
          return { release_plan_details: fixture(overrides) };
        },
      }), /Refusing to clean/);
    }
  });

  it("stops all pre-cleanup mutations when any plan is recent or its age is unknown", async () => {
    for (const createdDate of ["2026-08-18T09:00:00Z", undefined, "invalid", "2026-08-18T11:00:00Z"]) {
      await assert.rejects(cleanupLiveEval({
        azsdk: "azsdk.dll",
        typeSpecProject: project,
        now: Date.parse("2026-08-18T10:00:00Z"),
        queryPlans: () => [36111, 36112].map((id) => ({
          kind: "workItemId", id, pullRequestUrls: [],
        })),
        runCli: (_, args) => {
          assert.equal(args[1], "get");
          return {
            release_plan_details: fixture({
              workItemId: Number(args[3]),
              createdDate: args[3] === "36112" ? createdDate : "2026-08-18T08:00:00Z",
            }),
          };
        },
      }), /stopped before any mutation/);
    }
  });

  it("allows pre-cleanup at the two-hour boundary", async () => {
    let abandoned = false;
    await cleanupLiveEval({
      azsdk: "azsdk.dll",
      typeSpecProject: project,
      now: Date.parse("2026-08-18T10:00:00Z"),
      queryPlans: () => [{ kind: "workItemId", id: 36111, pullRequestUrls: [] }],
      runCli: (_, args) => {
        if (args[1] === "get") {
          return { release_plan_details: fixture({ createdDate: "2026-08-18T08:00:00Z" }) };
        }
        abandoned = true;
        return {};
      },
    });
    assert.equal(abandoned, true);
  });

  it("post-cleans a new plan and its Java PR through the abandonment CLI", async () => {
    const root = writeEvents([
      start("1", "azsdk_create_release_plan", {}),
      complete("1", { release_plan_details: fixture({ createdDate: "2026-08-18T08:00:00Z" }) }),
    ]);
    const calls = [];
    await cleanupLiveEval({
      resultsDir: root,
      azsdk: "azsdk.dll",
      now: Date.parse("2026-08-18T08:10:00Z"),
      runCli: (_, args) => {
        calls.push(args);
        return args[1] === "get"
          ? { release_plan_details: fixture({ createdDate: "2026-08-18T08:00:00Z", sdkInfo: [{ sdkPullRequestUrl: prUrl }] }) }
          : {};
      },
      getPullRequest: async () => ({
        state: calls.some((args) => args[1] === "abandon") ? "closed" : "open",
        created_at: "2026-08-18T08:05:00Z",
      }),
    });

    assert.equal(calls.at(-1)[1], "abandon");
  });

  it("rediscovers an abandoned project test plan and retries its open PR cleanup", async () => {
    let abandoned = false;
    await cleanupLiveEval({
      azsdk: "azsdk.dll",
      typeSpecProject: project,
      queryPlans: (requestedProject) => findProjectPlans(requestedProject, {
        runCommand: () => ({ accessToken: "test-token" }),
        request: async (_, options) => {
          const { query } = JSON.parse(options.body);
          return {
            ok: true,
            json: async () => ({
              workItems: query.includes("'Abandoned'") ? [] : [{ id: 36111 }],
            }),
          };
        },
      }),
      runCli: (_, args) => {
        if (args[1] === "get") {
          return {
            release_plan_details: fixture({
              status: "Abandoned",
              sdkInfo: [{ sdkPullRequestUrl: prUrl }],
            }),
          };
        }
        assert.deepEqual(args, ["release-plan", "abandon", "--release-plan-id", "1600"]);
        abandoned = true;
        return {};
      },
      getPullRequest: async () => ({ state: abandoned ? "closed" : "open" }),
    });
    assert.equal(abandoned, true);
  });

  it("skips already abandoned plans with no outstanding PR cleanup", async () => {
    for (const sdkInfo of [[], [{ sdkPullRequestUrl: prUrl }]]) {
      await cleanupLiveEval({
        azsdk: "azsdk.dll",
        typeSpecProject: project,
        queryPlans: () => [{ kind: "workItemId", id: 36111, pullRequestUrls: [] }],
        runCli: (_, args) => {
          assert.equal(args[1], "get");
          return { release_plan_details: fixture({ status: "Abandoned", sdkInfo }) };
        },
        getPullRequest: async () => ({ state: "closed" }),
      });
    }
  });

  it("skips an already abandoned plan with only closed, merged PRs without mutation", async () => {
    let generationChecks = 0;
    const pipelineUrl = "https://dev.azure.com/azure-sdk/internal/_build/results?buildId=123";
    await cleanupLiveEval({
      azsdk: "azsdk.dll",
      typeSpecProject: project,
      queryPlans: () => [{ kind: "workItemId", id: 36111, pullRequestUrls: [] }],
      runCli: (_, args) => {
        if (args[0] === "ci") {
          assert.deepEqual(args, ["ci", "status", pipelineUrl]);
          generationChecks++;
          return { result: [{ status: "completed" }] };
        }
        assert.equal(args[1], "get");
        return {
          release_plan_details: fixture({
            status: "Abandoned",
            sdkInfo: [{ sdkPullRequestUrl: prUrl, generationPipelineUrl: pipelineUrl }],
          }),
        };
      },
      getPullRequest: async () => ({ state: "closed", merged_at: "2026-01-02T00:00:00Z" }),
    });
    assert.equal(generationChecks, 1);
  });

  it("does not skip an abandoned plan while any SDK generation is pending or unverified", async () => {
    for (const merged_at of [null, "2026-01-02T00:00:00Z"]) {
      for (const generation of [
        { generationPipelineUrl: "https://dev.azure.com/azure-sdk/internal/_build/results?buildId=123" },
        { generationStatus: "Pending" },
      ]) {
        for (const builds of [[{ status: "in_progress" }], [{ status: "Not available" }], []]) {
          await assert.rejects(cleanupLiveEval({
            azsdk: "azsdk.dll",
            typeSpecProject: project,
            queryPlans: () => [{ kind: "workItemId", id: 36111, pullRequestUrls: [] }],
            runCli: (_, args) => {
              if (args[0] === "ci") return { result: builds };
              assert.equal(args[1], "get");
              return {
                release_plan_details: fixture({
                  status: "Abandoned",
                  sdkInfo: [{ sdkPullRequestUrl: prUrl }, generation],
                }),
              };
            },
            getPullRequest: async () => ({ state: "closed", merged_at }),
            isPipelineMissing: async () => false,
          }), /Generation is (not confirmed complete|still pending)/);
        }
      }
    }
  });

  it("still refuses mutation involving merged PRs when a plan or another PR needs cleanup", async () => {
    for (const status of ["In Progress", "Abandoned"]) {
      await assert.rejects(cleanupLiveEval({
        azsdk: "azsdk.dll",
        typeSpecProject: project,
        queryPlans: () => [{ kind: "workItemId", id: 36111, pullRequestUrls: [] }],
        runCli: (_, args) => {
          assert.equal(args[1], "get");
          return {
            release_plan_details: fixture({
              status,
              sdkInfo: [
                { sdkPullRequestUrl: prUrl },
                { sdkPullRequestUrl: "https://github.com/Azure/azure-sdk-for-java/pull/50171" },
              ],
            }),
          };
        },
        getPullRequest: async apiPath => apiPath.endsWith("/50170")
          ? { state: "closed", merged_at: "2026-01-02T00:00:00Z" }
          : { state: "open" },
      }), /Refusing to clean a plan with a merged SDK pull request/);
    }
  });

  it("rejects Pending before consulting a stored completed pipeline", async () => {
    for (const status of ["Abandoned", "In Progress"]) {
      await assert.rejects(cleanupLiveEval({
        azsdk: "azsdk.dll",
        typeSpecProject: project,
        queryPlans: () => [{ kind: "workItemId", id: 36111, pullRequestUrls: [] }],
        runCli: (_, args) => {
          assert.equal(args[1], "get");
          return {
            release_plan_details: fixture({
              status,
              sdkInfo: [{
                generationStatus: "Pending",
                generationPipelineUrl: "https://dev.azure.com/azure-sdk/internal/_build/results?buildId=123",
              }],
            }),
          };
        },
      }), /Generation is still pending/);
    }
  });

  it("skips already-clean plans only after confirming an unavailable pipeline has expired", async () => {
    for (const generationStatus of ["Not applicable", "Completed", "In progress"]) {
      for (const lookupThrows of [false, true]) {
        let confirmedMissing = false;
        await cleanupLiveEval({
          azsdk: "azsdk.dll",
          typeSpecProject: project,
          queryPlans: () => [{ kind: "workItemId", id: 36111, pullRequestUrls: [] }],
          runCli: (_, args) => {
            if (args[0] === "ci") {
              if (lookupThrows) throw new Error("Historical build unavailable");
              return { result: [{ status: "Not available" }] };
            }
            assert.equal(args[1], "get");
            return {
              release_plan_details: fixture({
                status: "Abandoned",
                sdkInfo: [{
                  generationStatus,
                  generationPipelineUrl: "https://dev.azure.com/azure-sdk/internal/_build/results?buildId=123",
                  sdkPullRequestUrl: prUrl,
                }],
              }),
            };
          },
          getPullRequest: async () => ({ state: "closed" }),
          isPipelineMissing: async () => { confirmedMissing = true; return true; },
        });
        assert.equal(confirmedMissing, true);
      }
    }
  });

  it("does not trust recorded completion while its pipeline is active", async () => {
    await assert.rejects(cleanupLiveEval({
      azsdk: "azsdk.dll",
      typeSpecProject: project,
      queryPlans: () => [{ kind: "workItemId", id: 36111, pullRequestUrls: [] }],
      runCli: (_, args) => args[0] === "ci" ? { result: [{ status: "in_progress" }] } : {
        release_plan_details: fixture({
          status: "Abandoned",
          sdkInfo: [{
            generationStatus: "Completed",
            generationPipelineUrl: "https://dev.azure.com/azure-sdk/internal/_build/results?buildId=123",
            sdkPullRequestUrl: prUrl,
          }],
        }),
      },
      getPullRequest: async () => ({ state: "closed" }),
      isPipelineMissing: async () => assert.fail("An existing active build cannot use expiration fallback"),
    }), /Generation is not confirmed complete/);
  });

  it("does not use recorded completion when a failed lookup is not confirmed missing", async () => {
    await assert.rejects(cleanupLiveEval({
      azsdk: "azsdk.dll",
      typeSpecProject: project,
      queryPlans: () => [{ kind: "workItemId", id: 36111, pullRequestUrls: [] }],
      runCli: (_, args) => {
        if (args[0] === "ci") throw new Error("Pipeline lookup failed");
        assert.equal(args[1], "get");
        return {
          release_plan_details: fixture({
            status: "Abandoned",
            sdkInfo: [{
              generationStatus: "Completed",
              generationPipelineUrl: "https://dev.azure.com/azure-sdk/internal/_build/results?buildId=123",
              sdkPullRequestUrl: prUrl,
            }],
          }),
        };
      },
      getPullRequest: async () => ({ state: "closed" }),
      isPipelineMissing: async () => false,
    }), /Pipeline lookup failed/);
  });

  it("does not rely on recorded completion when PR cleanup is still required", async () => {
    await assert.rejects(cleanupLiveEval({
      azsdk: "azsdk.dll",
      typeSpecProject: project,
      queryPlans: () => [{ kind: "workItemId", id: 36111, pullRequestUrls: [] }],
      runCli: (_, args) => {
        if (args[0] === "ci") return { result: [{ status: "Not available" }] };
        assert.equal(args[1], "get");
        return {
          release_plan_details: fixture({
            status: "Abandoned",
            sdkInfo: [{
              generationStatus: "Completed",
              generationPipelineUrl: "https://dev.azure.com/azure-sdk/internal/_build/results?buildId=123",
              sdkPullRequestUrl: prUrl,
            }],
          }),
        };
      },
      getPullRequest: async () => ({ state: "open" }),
    }), /Generation is not confirmed complete/);
  });

  it("reports a trajectory-only PR left open after abandonment", async () => {
    const root = writeEvents([
      start("1", "azsdk_link_sdk_pull_request_to_release_plan", {
        workItemId: 36111,
        pullRequestUrl: prUrl,
      }),
    ]);
    let abandoned = false;
    let checks = 0;
    await assert.rejects(cleanupLiveEval({
      resultsDir: root,
      azsdk: "azsdk.dll",
      runCli: (_, args) => {
        if (args[1] === "get") {
          return { release_plan_details: fixture() };
        }
        abandoned = true;
        return { status: "Success" };
      },
      getPullRequest: async () => {
        checks++;
        return { state: "open", created_at: "2026-08-18T08:05:00Z" };
      },
    }), /manual follow-up required: https:\/\/github\.com\/Azure\/azure-sdk-for-java\/pull\/50170/);
    assert.equal(abandoned, true);
    assert.equal(checks, 2);
  });

  it("does not let post-eval abandonment close a pre-existing open PR", async () => {
    const root = writeEvents([
      start("1", "azsdk_run_generate_sdk", { workItemId: 36111 }),
    ]);
    await assert.rejects(cleanupLiveEval({
      resultsDir: root,
      azsdk: "azsdk.dll",
      runCli: (_, args) => {
        assert.equal(args[1], "get");
        return { release_plan_details: fixture({ sdkInfo: [{ sdkPullRequestUrl: prUrl }] }) };
      },
      getPullRequest: async () => ({ state: "open", created_at: "2026-01-01T00:00:00Z" }),
    }), /Refusing to close pre-existing/);
  });

  it("reports active generation without abandoning it and still cleans other plans", async () => {
    const pipelineUrl = "https://dev.azure.com/azure-sdk/internal/_build/results?buildId=123";
    const abandoned = [];
    await assert.rejects(cleanupLiveEval({
      azsdk: "azsdk.dll",
      typeSpecProject: project,
      queryPlans: () => [36111, 36112].map((id) => ({
        kind: "workItemId", id, pullRequestUrls: [],
      })),
      runCli: (_, args) => {
        if (args[0] === "ci") {
          return { result: [{ status: "in_progress" }] };
        }
        if (args[1] === "get") {
          return {
            release_plan_details: fixture({
              workItemId: Number(args[3]),
              sdkInfo: args[3] === "36111" ? [{ generationPipelineUrl: pipelineUrl }] : [],
            }),
          };
        }
        abandoned.push(args);
        return {};
      },
    }), /not confirmed complete/);
    assert.equal(abandoned.length, 1);
  });

  it("reports CLI cleanup warnings instead of claiming complete cleanup", async () => {
    for (const property of ["details", "Details"]) {
      await assert.rejects(cleanupLiveEval({
        azsdk: "azsdk.dll",
        typeSpecProject: project,
        queryPlans: () => [{ kind: "workItemId", id: 36111, pullRequestUrls: [] }],
        runCli: (_, args) => args[1] === "get"
          ? { release_plan_details: fixture() }
          : {
            status: "Success",
            [property]: [
              "Release plan 1600 has been successfully abandoned.",
              "Warning: plan 1600 remains Abandoned. Could not complete PR cleanup.",
            ],
          },
      }), /cleanup needs follow-up: Warning: plan 1600 remains Abandoned\. Could not complete PR cleanup/);
    }
  });
});

describe("wasPullRequestCreatedDuringEval", () => {
  it("accepts pull requests created during the eval", () => {
    assert.equal(
      wasPullRequestCreatedDuringEval(
        { created_at: "2026-08-18T08:05:00Z" },
        "2026-08-18T08:00:00Z"
      ),
      true
    );
  });

  it("rejects pre-existing pull requests and missing timestamps", () => {
    assert.equal(
      wasPullRequestCreatedDuringEval(
        { created_at: "2026-07-01T08:00:00Z" },
        "2026-08-18T08:00:00Z"
      ),
      false
    );
    assert.equal(wasPullRequestCreatedDuringEval({}, "2026-08-18T08:00:00Z"), false);
  });
});
