# TaskManager.McpServer

An independent provider of in-memory task tools. **Not an operational MCP server
yet:** the placeholder writes a notice to stderr and exits successfully, leaving
stdout empty.

## Run

```powershell
dotnet run --project .\src\McpServers\TaskManager.McpServer\TaskManager.McpServer.csproj
```

Run from the repository root. No AI model, Copilot login, or other project is required.

## Learning objectives

- Host stateful business capabilities behind the MCP protocol.
- Share one application-owned collection across tool invocations.
- Register services with dependency injection and control process lifetime.
- Verify tools without involving an AI model.

## Implementation TODOs

- [ ] Complete `03.TaskManagerAgent` first, then implement this optional extraction exercise.
- [ ] Add `ModelContextProtocol` and `Microsoft.Extensions.Hosting` centrally when used.
- [ ] Configure a stdio host, explicit tool registration, and one in-memory task store.
- [ ] Expose `AddTask`, `ListTasks`, `CompleteTask`, and `RemoveTask`.
- [ ] Validate task titles and IDs; define overlapping-call behavior.
- [ ] Send console logging to stderr with `LogToStandardErrorThreshold = LogLevel.Trace`.
- [ ] Support graceful shutdown and document that state is lost when the process exits.
- [ ] Test task lifecycle and MCP discovery using a non-AI client.

## Example client interactions (future behavior)

```text
MCP client: tools/call AddTask with { "title": "Learn MCP" }
Server: { "id": 1, "title": "Learn MCP", "completed": false }
MCP client: tools/call CompleteTask with { "id": 1 }
Server: { "id": 1, "title": "Learn MCP", "completed": true }
```

These are conceptual exchanges, not raw messages to paste into stdin.

## Completion criteria

A non-AI MCP client can discover and execute the full task lifecycle in one
server process. Restarting clears state; invalid IDs are handled. stdout is
protocol-only, and no Copilot SDK, AI authentication, persistence, or agent-project
dependency is introduced.
