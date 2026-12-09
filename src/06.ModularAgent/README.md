# 06.ModularAgent

Connect one general-purpose conversational agent to multiple independent MCP
servers. **Not implemented:** no configuration is loaded or processes started.

## Run

```powershell
dotnet run --project .\src\06.ModularAgent\ModularAgent.csproj
```

Run from the repository root. Build both MCP server exercises before integrating them.

## Learning objectives

- Configure independent providers without embedding their business logic.
- Understand dynamic discovery and execution of MCP tools.
- Separate model orchestration from capability implementation.
- Handle provider lifetimes, failures, and explicit capability allowlists.

## Implementation TODOs

- [ ] Add Copilot, hosting, and configuration packages only when used.
- [ ] Define configuration entries for approved server names, absolute executable paths,
      arguments, working directories, and explicit per-server tool allowlists.
- [ ] Validate configuration before launching anything; configuration is trusted executable input.
- [ ] Translate approved entries into v2 `CreateSessionOptions.Mcp.Servers` settings.
- [ ] Let the Copilot runtime perform MCP discovery and invocation; do not build a duplicate client loop.
- [ ] Expose only approved discovered tools and deny unlisted capabilities.
- [ ] Handle missing servers, startup timeouts, name collisions, and individual provider failures.
- [ ] Dispose the session and all owned server processes cleanly.
- [ ] Demonstrate adding/removing a provider through configuration without changing agent logic.

## Example user interaction (future behavior)

```text
You: Calculate 18 times 7, then add a task to review the result.
Agent: 18 times 7 is 126. Added a task to review the result.
You: List my tasks.
Agent: [Tasks returned by TaskManager.McpServer.]
```

## Completion criteria

Both servers participate in a multi-tool conversation with explicit allowlists.
Neither server references this project or an AI SDK. Disabling one provider in
configuration removes its tools; a provider failure is reported without silently
granting other capabilities. No wildcard permissions or unrestricted shell access exist.
