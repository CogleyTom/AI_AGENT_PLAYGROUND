# Calculator.McpServer

An independent calculator capability provider. **Not an operational MCP server
yet:** the placeholder writes a notice to stderr and exits successfully, leaving
stdout empty.

## Run

```powershell
dotnet run --project .\src\McpServers\Calculator.McpServer\Calculator.McpServer.csproj
```

Run from the repository root. No AI model, Copilot login, or other project is required.

## Learning objectives

- Host an MCP stdio server with the official C# SDK.
- Describe typed tools and expose them for discovery.
- Keep protocol traffic separate from diagnostic logs.
- Separate calculator behavior from AI orchestration.

## Implementation TODOs

- [ ] Complete `02.CalculatorAgent` first, then implement this optional extraction exercise.
- [ ] Add `ModelContextProtocol` and `Microsoft.Extensions.Hosting` centrally when used.
- [ ] Configure `AddMcpServer`, `WithStdioServerTransport`, and explicit tool registration.
- [ ] Expose `Add`, `Subtract`, `Multiply`, and `Divide` using MCP tool attributes.
- [ ] Return useful errors for invalid inputs and division by zero.
- [ ] Configure console logging with `LogToStandardErrorThreshold = LogLevel.Trace`.
- [ ] Keep stdout protocol-only, and support cancellation and graceful host shutdown.
- [ ] Test discovery and execution with a non-AI MCP client.

## Example client interactions (future behavior)

```text
MCP client: tools/list
Server: [Add, Subtract, Multiply, Divide with schemas]
MCP client: tools/call Add with { "a": 2, "b": 3 }
Server: 5
```

These are conceptual exchanges, not raw messages to paste into stdin.

## Completion criteria

A non-AI MCP client discovers and calls all four tools over stdio. Arithmetic
tests pass without credentials, stdout contains only protocol messages, and the
project has no Copilot SDK, model provider, or reference to an agent project.
