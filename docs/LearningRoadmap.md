# Learning roadmap

Implement one exercise at a time. ChatAgent now contains the first one-prompt
milestone; its live response requires supported GitHub sign-in. The other projects
remain placeholders. Keep each agent independent rather than introducing a shared
framework or coupling it to an earlier application.

Read [Setup](Setup.md), [CopilotSdkOverview](CopilotSdkOverview.md), and
[McpOverview](McpOverview.md) first. Use the README beside each project as its
hands-on checklist.

## 1. ChatAgent: conversation fundamentals

**Objectives:** Copilot clients, sessions, prompts, model selection, conversation
context, system instructions, asynchronous calls, and resource lifetime.

**Milestones:** authenticate through the supported interactive flow; start a
tool-free client/session; send one prompt; add a console loop; reuse the session
for follow-ups; add system instructions, cancellation, and friendly errors.

**Complete when:** two prompts demonstrate context, a new session starts fresh,
system instructions influence the response, and exit/cancellation dispose resources.
No shell, filesystem, or other tools are available.

## 2. CalculatorAgent: function calling

**Objectives:** Microsoft.Extensions.AI, `AIFunction`, `AIFunctionFactory`, function
schemas, explicit registration, parameters, and results.

**Milestones:** implement and unit-test `Add`, `Subtract`, `Multiply`, and `Divide`;
describe their schemas; connect them with the v2 SDK's `CopilotTool.DefineTool`
bridge; register only calculator tools; observe a multi-step tool exchange.

**Complete when:** natural-language requests invoke real C# calculations, division
by zero returns a useful error, and focused xUnit tests pass without model access.

## 3. TaskManagerAgent: application state

**Objectives:** state distinct from chat history, several tools sharing one
collection, service lifetime, dependency injection, and multi-step interaction.

**Milestones:** introduce a small in-memory task store; use hosting/DI where helpful;
implement `AddTask`, `ListTasks`, `CompleteTask`, and `RemoveTask`; define stable IDs,
validation, and overlapping-call behavior; test the lifecycle.

**Complete when:** tools share consistent state across prompts, invalid inputs
are handled, and restarting clears the collection. There is no persistence layer.

## 4. FileAssistantAgent: restricted external data

**Objectives:** read-only data access, input validation, sandbox enforcement,
bounded results, error handling, and summarization.

**Milestones:** configure one root directory; implement `ListFiles`, `ReadFile`,
`SearchFiles`, and `GetFileInformation`; enforce canonical containment and link
restrictions; cap content sizes and search depth; test boundary attacks.

**Complete when:** permitted data can be summarized, missing/denied files are
handled, and automated tests reject traversal, sibling-prefix, and symlink/junction
escapes. No tools modify files or bypass the sandbox.

## 5. SystemStatusAgent: real system integration

**Objectives:** read-only system APIs, structured responses, units and timestamps,
platform differences, and combining tool outputs.

**Milestones:** implement `GetCpuInformation`, `GetMemoryUsage`, `GetDiskSpace`,
and `GetSystemInformation` with supported APIs; distinguish process and machine
metrics; configure permitted volumes; explicitly mark unavailable information.

**Complete when:** summaries reflect real, correctly labeled values from several
tools, unsupported metrics are not invented, and no shell commands or machine
modifications are possible.

## 6. MCP server exercises: independent capabilities

These can follow steps 2 and 3 respectively, or both can be done after step 5.

**Calculator.McpServer objectives:** discoverable arithmetic capabilities,
typed MCP schemas, stdio transport, and model-independent verification.

**Calculator milestones:** create a minimal hosted MCP server; expose the four
calculator tools; route all diagnostics to stderr; verify discovery and invocation
with a non-AI client.

**Calculator complete when:** all tools work without Copilot or model credentials,
division-by-zero handling is verified, and stdout contains only protocol traffic.

**TaskManager.McpServer objectives:** stateful tool providers, shared in-process
state, DI lifetime, and separation from conversation orchestration.

**TaskManager milestones:** create a stdio host; register one task store; expose
the four task tools; verify lifecycle, invalid IDs, and shutdown using a non-AI client.

**TaskManager complete when:** state survives calls within a process and resets on
restart, logs stay on stderr, and no Copilot SDK or agent-project dependency exists.

Small duplication between exercises is acceptable. Do not introduce a shared
library until there is an actual maintenance need.

## 7. ModularAgent: multiple providers

**Objectives:** configuration-driven registration, dynamic discovery, multiple tool
providers, independent application integration, and separation of AI/business logic.

**Milestones:** define trusted server configuration; validate executable paths and
explicit tool allowlists; configure the Copilot runtime's MCP integration; connect
both servers; handle missing providers, collisions, timeouts, and clean shutdown.

**Complete when:** one conversation uses both providers, a provider can be removed
through configuration alone, unavailable servers fail clearly, and no unapproved
tools or unrestricted shell/filesystem capabilities appear.

## Testing and documentation habits

Add focused xUnit tests as behavior is introduced; do not test placeholder output
just to fill `tests`. Keep deterministic tool tests separate from opt-in live-model
experiments. Add packages centrally and only to consumers that need them.
Use XML documentation for public C# members, including applicable parameters,
return/value information, and exceptions; do not add `remarks` sections.
Update each exercise README to distinguish implemented behavior from remaining work.
