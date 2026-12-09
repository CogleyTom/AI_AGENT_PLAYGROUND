# AI Agent Playground

A hands-on C#/.NET 10 learning environment for developing AI agents with the
Copilot SDK, Microsoft.Extensions.AI, and Model Context Protocol (MCP).
Progress from conversations to local function calling, application state,
restricted external data access, and a modular agent backed by independent servers.

**Current progress:** ChatAgent sends one fixed prompt to Copilot and prints the
response using the signed-in account. The other seven applications remain
placeholders. No tools, MCP transports, or interactive conversation loops are
implemented. Multi-turn example interactions describe future behavior.

## Technology overview

| Technology | Intended role |
|---|---|
| C# and .NET 10 | Independently runnable console applications |
| Copilot SDK | Client/session management, model interaction, and agent execution |
| Microsoft.Extensions.AI | Typed function tools and common AI abstractions |
| Microsoft.Extensions.Hosting | Application lifetime and service composition when needed |
| Microsoft.Extensions.DependencyInjection | Stateful services when an exercise needs them |
| Microsoft.Extensions.Logging / Configuration | Diagnostics and explicit runtime settings |
| Official ModelContextProtocol C# SDK | Independent MCP capability providers |
| xUnit | Future deterministic unit tests |

Only ChatAgent references **Microsoft.Copilot.SDK 2.0.10**, with its version
centrally managed. The seven placeholders have no NuGet dependencies.
The old **GitHub.Copilot.SDK** package is deprecated; do not combine its examples
with v2 APIs. See [verified package guidance](docs/Setup.md#verified-package-guidance).

## Repository structure

```text
AI.Agent.Playground/
|-- src/
|   |-- 01.ChatAgent/
|   |-- 02.CalculatorAgent/
|   |-- 03.TaskManagerAgent/
|   |-- 04.FileAssistantAgent/
|   |-- 05.SystemStatusAgent/
|   |-- 06.ModularAgent/
|   `-- McpServers/
|       |-- Calculator.McpServer/
|       `-- TaskManager.McpServer/
|-- tests/
|   `-- README.md
|-- docs/
|   |-- LearningRoadmap.md
|   |-- CopilotSdkOverview.md
|   |-- McpOverview.md
|   `-- Setup.md
|-- .editorconfig
|-- .gitignore
|-- global.json
|-- Directory.Build.props
|-- Directory.Packages.props
|-- NuGet.Config
|-- AI.Agent.Playground.slnx
`-- README.md
```

Each application directory contains its own `.csproj`, minimal `Program.cs`, and
exercise README. `tests` is reserved for meaningful tests introduced with behavior.

## Projects and recommended order

| Order | Project | Future capability |
|---|---|---|
| 1 | [01.ChatAgent](src/01.ChatAgent/README.md) | Conversations, context, and system instructions |
| 2 | [02.CalculatorAgent](src/02.CalculatorAgent/README.md) | Add, subtract, multiply, and divide through C# tools |
| 3 | [03.TaskManagerAgent](src/03.TaskManagerAgent/README.md) | Add, list, complete, and remove in-memory tasks |
| 4 | [04.FileAssistantAgent](src/04.FileAssistantAgent/README.md) | Read-only access inside a designated sandbox |
| 5 | [05.SystemStatusAgent](src/05.SystemStatusAgent/README.md) | Limited, structured, read-only machine information |
| 6a | [Calculator.McpServer](src/McpServers/Calculator.McpServer/README.md) | Independent calculator tools over MCP |
| 6b | [TaskManager.McpServer](src/McpServers/TaskManager.McpServer/README.md) | Independent task tools over MCP |
| 7 | [06.ModularAgent](src/06.ModularAgent/README.md) | Configuration-driven access to both MCP providers |

The server exercises can also follow their matching local-tool exercises.
See [LearningRoadmap](docs/LearningRoadmap.md) for milestones and completion criteria.

## Prerequisites and quick start

Install the **.NET 10 SDK**, not just the runtime. Building ChatAgent restores the
SDK and downloads its matching runtime. Running ChatAgent requires approved
GitHub sign-in and Copilot model access; the other seven projects need neither.
An editor and Git are useful but not required for `dotnet build`.

From the repository root in PowerShell:

```powershell
dotnet --version
dotnet build .\AI.Agent.Playground.slnx
dotnet run --project .\src\01.ChatAgent\ChatAgent.csproj
```

`global.json` selects a stable .NET 10 SDK, allowing newer .NET 10 feature bands
without silently switching to .NET 11. Nullable reference types and implicit usings
are enabled centrally. Projects have no dependencies on each other.

Each project README has an independent launch command. MCP placeholders print to
stderr; they do not wait for a client or implement protocol traffic.
See [Setup](docs/Setup.md) for installation, all launch commands, authentication,
and package-management instructions.

## Authentication and security

ChatAgent uses the SDK's supported signed-in GitHub user flow and an account
permitted to use Copilot; its fixed prompt makes a real model request.
No application exposes filesystem or system-information tools.
Keep credentials in the supported
credential store, not source files, command examples, or committed configuration.

ChatAgent uses the normal signed-in profile because SDK 2.0.10's `Empty` mode
disables the system credential store. It disables configuration discovery, hooks,
host Git operations, and skills, exposes no tools, and denies permission requests.
For future exercises, expose only approved tools and deny everything else. Do not copy
blanket permission approval from broad coding-agent quickstarts. System instructions
are not an authorization boundary: enforce restrictions in tool implementations.
Never enable unrestricted shell execution or filesystem access.

Sandbox file access must reject traversal and link escapes. System tools must be
read-only and avoid sensitive data. Treat prompts, files, tool results, and MCP
descriptions as untrusted input. MCP configuration can launch executables, so accept
only trusted configuration and approved commands. Keep stdio server logs on stderr.

The two MCP servers require neither Copilot credentials nor a model: they only
execute explicitly exposed business functions. They must never reference the
Copilot SDK or an agent project.

## Guides and official references

- [Copilot SDK overview](docs/CopilotSdkOverview.md)
- [MCP overview](docs/McpOverview.md)
- [.NET 10](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10/overview)
- [Copilot SDK v2.0.10 .NET reference](https://github.com/microsoft/copilot-sdk/blob/v2.0.10/dotnet/README.md)
- [Copilot SDK authentication](https://github.com/microsoft/copilot-sdk/blob/v2.0.10/docs/auth/authenticate.md)
- [Microsoft.Extensions.AI](https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai)
- [MCP specification](https://modelcontextprotocol.io/specification/)
- [Official MCP C# SDK](https://github.com/modelcontextprotocol/csharp-sdk)
- [Central package management](https://learn.microsoft.com/nuget/consume-packages/central-package-management)
- [xUnit](https://xunit.net/)
