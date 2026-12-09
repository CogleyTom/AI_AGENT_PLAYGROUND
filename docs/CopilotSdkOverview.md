# Copilot SDK overview

The Copilot SDK lets your application converse with a model and expose selected
capabilities through the Copilot runtime. It is not a model that runs inside your
C# application. The runtime manages model requests and the tool-execution exchange.

**API baseline:** this guide uses
[Microsoft.Copilot.SDK 2.0.10](https://www.nuget.org/packages/Microsoft.Copilot.SDK/2.0.10)
and the [matching .NET reference](https://github.com/microsoft/copilot-sdk/blob/v2.0.10/dotnet/README.md).
The deprecated `GitHub.Copilot.SDK` package and its `SessionConfig` examples belong
to the older generation. Do not combine them with `Microsoft.Copilot`,
`CreateSessionOptions`, or the grouped v2 configuration APIs.
ChatAgent now references this package for its first one-prompt milestone;
the remaining projects are placeholders.

## Clients

`CopilotClient` manages a connection to the Copilot runtime. Think of it as the
application's entry point: start it, create sessions, and dispose it when finished.
The v2 constructor takes `CopilotClientOptions`, including an explicit client mode.

ChatAgent uses `CopilotClientMode.CodingAgent` with `GitHub.UseLoggedInUser = true`
to reuse the CLI's normal profile and system credential store. Despite the mode's
name, this application exposes no coding tools: its session has an explicit empty
tool allowlist, a deny-only permission handler, and configuration discovery, hooks,
host Git operations, and skills disabled.

SDK 2.0.10's `Empty` mode is intended for isolated hosts. It requires explicit
persistence and disables the shared system credential store, so ordinary CLI
sign-in cannot simply be reused in that mode. Do not use it with the signed-in-user
setup documented here or assume an isolated runtime directory shares CLI credentials.

Version 2 supports in-process and spawned runtime connections. The NuGet package
acquires a matching runtime bundle and checks its archive checksum. Follow the
versioned runtime setup instructions rather than assuming an arbitrary CLI binary
is compatible. Do not add a separate runtime transport abstraction to the exercises.

## Sessions and context

A session is one conversation with its own messages, instructions, model, and tool
settings. `CreateSessionAsync` accepts `CreateSessionOptions`. Reusing the session
lets the model refer to earlier turns; creating a new session starts a different
conversation. Application state, such as a task collection, is still owned by your
C# code rather than magically persisted in chat history.

Use asynchronous disposal for both client and session. Start with one client and
one session, not a session pool. Context windows are finite: retaining context does
not mean every message can be remembered indefinitely. Resume, persistence, and
automatic compaction are later topics, not initial requirements.

## Prompts and responses

A prompt is the user's request. Pass it in `MessageOptions.Prompt`.
`SendAsync` sends a request but is not itself proof that the full agent turn has
finished. The v2 API also offers `SendAndWaitAsync` for awaiting a completed turn.
For event-based output, distinguish assistant-message events from session-idle
events and handle error/cancellation paths so waiting cannot hang forever.

Begin with non-streaming output. Add token-by-token display only after basic
conversation and shutdown work correctly.

## System instructions

System instructions guide the assistant's role, tone, and expected behavior.
Configure them through `CreateSessionOptions.SystemMessage` and
`SystemMessageConfig`. Start with a simple instruction such as answering clearly
and explaining uncertainty.

Instructions are not security controls. Saying "never read outside the sandbox"
cannot replace path validation, restricted tool exposure, or permission checks.
Do not treat text read from a file or returned by a tool as trusted instructions.

## Tools and function calling

A tool is a capability your application deliberately exposes. The model sees its
name, description, parameter schema, and expected result, not an unrestricted
license to call arbitrary C# methods.

Microsoft.Extensions.AI represents an invocable function as `AIFunction`.
`AIFunctionFactory.Create` can derive a function's schema and invocation behavior
from a C# method or delegate. The SDK's v2 `CopilotTool.DefineTool` bridge integrates
typed handlers with that function system. Register approved definitions under
`CreateSessionOptions.Tools.Definitions`; use the corresponding allowlist and a
restrictive permission policy. Study the matching v2 tools reference when writing
the actual registration code.

Function calling means the model requests a named operation and structured
arguments, your host validates and executes it, and its result is returned to the
model. It does not mean the model itself performed the arithmetic or changed the
task collection. Validate inputs and enforce access rules inside every tool.

`Microsoft.Extensions.AI.Abstractions` contains the function types; the full
`Microsoft.Extensions.AI` package adds higher-level facilities such as chat-client
middleware. Add the smaller package when only its types are directly used.
Do not assume the Copilot client is automatically an `IChatClient`, or build a
second AI execution pipeline just to use function definitions.

## Model selection

The session's `Model` identifies the requested model. Use the SDK's available-model
listing APIs, such as `ListModelsAsync`, to find models available to the signed-in
account. Availability, tool support, quotas, and organization policy vary.

Choose an available model through local settings or an environment variable once
configuration is introduced. There is no guaranteed universal model ID. Never
silently switch to an unexpected model or provider after an access error.

## Agent execution loops

A conversation can involve several steps:

1. The application sends a prompt.
2. The model responds directly or requests an allowed tool.
3. The host validates the request and executes the tool.
4. The tool result goes back to the model.
5. The model requests another tool or produces its answer.

The SDK/runtime coordinates this exchange; your application supplies tools,
authorization, state, cancellation, and user-facing output. Do not implement
another manual loop around tool results unless a later exercise specifically
needs it. Bound execution and errors; a model can request repeated operations.

## Authentication

For local interactive exercises, use the supported GitHub signed-in-user flow.
The SDK can use credentials established by signing in through Copilot CLI; the
supported credential store handles the secret. An eligible account and Copilot
entitlement are required for this path, subject to organization policies.

OAuth applications, organization automation, and bring-your-own-provider access
have different requirements. They are not needed for this scaffold. Do not assume
every personal access token or provider key works with every authentication mode.
Follow the [versioned authentication guide](https://github.com/microsoft/copilot-sdk/blob/v2.0.10/docs/auth/authenticate.md)
instead of embedding credentials in `Program.cs` or configuration committed to Git.

No authentication or model access is required by the two independent MCP servers.
See [Setup](Setup.md) before beginning the first live conversation.
