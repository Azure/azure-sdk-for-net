import { createDefaultExecutorRegistry } from "@microsoft/vally";
import { createLiveExecutor } from "./lib/live-executor.js";

export function registerExecutors(registry) {
  const credentials = { GITHUB_PERSONAL_ACCESS_TOKEN: process.env.GITHUB_PERSONAL_ACCESS_TOKEN };
  // Vally loads this plugin before creating judges or preparing local trial workspaces.
  for (const key of Object.keys(process.env)) {
    if (credentials.GITHUB_PERSONAL_ACCESS_TOKEN
      && process.env[key] === credentials.GITHUB_PERSONAL_ACCESS_TOKEN) {
      delete process.env[key];
    }
  }
  registry.register(createLiveExecutor(createDefaultExecutorRegistry().get("copilot-sdk"), credentials));
}
