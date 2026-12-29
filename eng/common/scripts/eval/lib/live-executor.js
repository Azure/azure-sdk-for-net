function redact(value, secret) {
  if (typeof value === "string") {
    return value.split(secret).join("[REDACTED]");
  }
  if (Array.isArray(value)) {
    return value.map(item => redact(item, secret));
  }
  if (value instanceof Error) {
    const result = value instanceof DOMException
      ? new DOMException(redact(value.message, secret), redact(value.name, secret))
      : Object.create(Object.getPrototypeOf(value));
    for (const key of Object.getOwnPropertyNames(value)) {
      const descriptor = Object.getOwnPropertyDescriptor(value, key);
      // Materialize V8's lazy stack accessor before cloning the error.
      Object.defineProperty(result, key, {
        value: redact(value[key], secret),
        writable: descriptor.writable ?? true,
        enumerable: descriptor.enumerable,
        configurable: descriptor.configurable,
      });
    }
    return result;
  }
  if (value && typeof value === "object") {
    return Object.fromEntries(Object.entries(value).map(([key, item]) =>
      [key, redact(item, secret)]));
  }
  return value;
}

export function createLiveExecutor(executor, env = process.env) {
  const execute = executor.execute.bind(executor);
  executor.name = "azsdk-live";
  executor.execute = async (stimulus, options) => {
    const token = env.GITHUB_PERSONAL_ACCESS_TOKEN;
    if (!token) {
      throw new Error("The live executor requires GITHUB_PERSONAL_ACCESS_TOKEN.");
    }
    const server = options.mcpServers?.["azure-sdk-mcp"];
    if (server?.type !== "stdio" || server.env?.AZSDKTOOLS_AGENT_TESTING !== "true") {
      throw new Error("The live executor requires the test-mode azure-sdk-mcp stdio server.");
    }
    try {
      const trajectory = await execute(stimulus, {
        ...options,
        mcpServers: {
          ...options.mcpServers,
          "azure-sdk-mcp": { ...server, env: { ...server.env, GITHUB_TOKEN: token } },
        },
        // Empty overrides mask inherited repository credentials in the Copilot runtime.
        env: {
          ...Object.fromEntries(Object.entries(options.env ?? {}).filter(([, value]) => value !== token)),
          GITHUB_TOKEN: "", GITHUB_PERSONAL_ACCESS_TOKEN: "",
        },
        ...(options.onRawEvent && {
          onRawEvent: event => options.onRawEvent(redact(event, token)),
        }),
      });
      return redact(trajectory, token);
    } catch (error) {
      throw redact(error, token);
    }
  };
  return executor;
}
