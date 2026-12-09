# Model Context Protocol overview

## What MCP is

Model Context Protocol (MCP) is an open protocol for exposing tools and contextual
data through a consistent client/server interface. A calculator, task manager,
or document system can expose capabilities without knowing which AI application
will consume them. MCP also defines resources and prompts; these exercises start
with tools only.

MCP is not an AI model, permission to access everything on a computer, or a
requirement to put credentials in every service. Transport and tool schemas alone
do not establish trust.

## Clients, hosts, and servers

The host is the application coordinating the user experience and model. An MCP
client connects that host to a particular server. The server implements specific
capabilities, validates arguments, and returns results.

In the final exercise, the arrangement will be:

```text
User -> ModularAgent -> Copilot runtime/model
                            |
                            +-> MCP client -> Calculator.McpServer
                            |
                            +-> MCP client -> TaskManager.McpServer
```

The runtime manages the configured MCP connections. The servers do not reference
`ModularAgent`, do not call the model, and can be verified using a non-AI client.
All components in this diagram are future behavior, not an implemented workflow.

## Tool discovery

After initialization and capability negotiation, the client can request
`tools/list`. The server returns names, descriptions, and parameter schemas.
Discovery lets a host learn the server's published capabilities rather than
hardcoding every method call into its AI logic.

Discovery is not authorization. Intersect discovered tools with an explicit
allowlist before exposing them. Review tool descriptions as untrusted input, keep
server identities distinct, and handle tool-name collisions deliberately.

## Tool execution

For a selected operation, the client sends `tools/call` with the tool's name and
arguments. The server validates inputs, executes its normal business logic, and
returns a structured result or a useful error. The host gives the result to the
model so it can continue or answer the user.

A non-AI test client can make these same requests. That is how calculator and task
behavior can be checked without an AI account. Servers must enforce their own
constraints even if the caller is buggy or malicious.

## Stdio transport

Stdio is a convenient starting point for local, independently executable servers.
The client starts a server process, writes protocol messages to its standard input,
and reads protocol responses from its standard output.

**stdout must contain protocol traffic only.** Write diagnostics to stderr.
For a future hosted C# server, configure the console logger with
`LogToStandardErrorThreshold = LogLevel.Trace`; never use `Console.WriteLine`
for banners or debug messages in a working stdio server.

The current placeholders deliberately print to `Console.Error` and exit. They
are not MCP endpoints yet. Once implemented, build servers first and configure
the client to launch the built executable or `dotnet` with an absolute DLL path.
Avoid protocol pollution from `dotnet run` build output and avoid dependence on
the caller's working directory. Launching an explicitly approved server executable
is not permission to offer an unrestricted shell tool to the model.

## HTTP transport

Streamable HTTP supports separately hosted services and remote clients. It adds
deployment concerns: endpoint lifetime, authentication and authorization where
required, TLS, accepted host names, and origin validation. Legacy HTTP+SSE examples
are not interchangeable with current Streamable HTTP guidance.

These exercises start with local stdio. Add HTTP only as a later learning goal,
using the official `ModelContextProtocol.AspNetCore` package and its matching
transport/security documentation. Do not expose a placeholder server publicly.

## Integration with the Copilot SDK

The v2 SDK supports MCP server settings through
`CreateSessionOptions.Mcp.Servers`. `06.ModularAgent` will translate trusted local
configuration into those settings, including approved commands, arguments,
environment settings, and explicit tool allowlists.

The Copilot runtime connects, discovers tools, and routes requests/results. There
is no need to add the MCP client package to ModularAgent just to duplicate those
connections. Add a direct MCP dependency only if a later exercise actually calls
its APIs, such as a separate protocol verification client.

For v2 Copilot allowlists, runtime MCP tool names use `<server-key>-<tool-name>`;
the source-qualified `mcp:<server-key>-<tool-name>` form is recommended for
`Tools.AvailableTools` and `Tools.ExcludedTools`. Confirm names from the matching
SDK reference and actual discovery rather than assuming unqualified names.

## Why these servers need no AI access

The calculator computes numbers. The task server manages a collection. Neither
operation requires a language model. Only the agent needs model authentication
when it asks the model which tools to invoke.

Therefore neither server will use the Copilot SDK, Copilot credentials, or an AI
provider key. A future remote MCP service might require its own service
authentication, but that is separate from authentication to an AI model.
Optional MCP features such as sampling are outside these exercises.

## Official C# packages and references

- `ModelContextProtocol.Core`: minimal client and low-level server APIs.
- `ModelContextProtocol`: hosting/DI and stdio-server helpers; the planned server dependency.
- `ModelContextProtocol.AspNetCore`: HTTP-server integration; not needed initially.

The [2.4.1 getting-started guide](https://github.com/modelcontextprotocol/csharp-sdk/blob/v2.4.1/docs/concepts/getting-started.md)
documents `AddMcpServer`, `WithStdioServerTransport`, and tool attributes including
`McpServerToolType` and `McpServerTool`. Use explicit registration for only the
exercise's approved tools. No packages or actual tools are installed yet.

See the [protocol specification](https://modelcontextprotocol.io/specification/),
[official C# SDK](https://github.com/modelcontextprotocol/csharp-sdk), and
[Setup](Setup.md) for package-selection and implementation guidance.
