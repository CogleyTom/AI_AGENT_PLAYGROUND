# 01.ChatAgent

Build a basic conversational console application. **First milestone implemented:**
the program connects to Copilot, selects the first model returned for the signed-in
account, sends one fixed prompt, prints its response, and exits. No tools are available.

## Run

From the repository root:

```powershell
dotnet run --project .\src\01.ChatAgent\ChatAgent.csproj
```

You need the [supported GitHub sign-in flow](https://github.com/microsoft/copilot-sdk/blob/v2.0.10/docs/auth/authenticate.md#github-signed-in-user)
and an account permitted to use Copilot. Restore/build downloads the matching SDK
runtime bundle. A run sends a real model request and can consume account quota.
See [Setup](../../docs/Setup.md) for authentication prerequisites.

The fixed prompt is "Explain what a C# interface is in two sentences."
The model ID is printed so the selection is visible; response wording will vary.
This first step does not read console input or maintain a multi-turn conversation.
The client uses `CodingAgent` mode and explicitly enables the signed-in user so it
can access the CLI's normal profile and system credential store. SDK 2.0.10's
`Empty` mode disables that store and cannot reuse this sign-in flow. The application
does not override the runtime home. Configuration discovery, repository hooks,
host Git operations, and skills are disabled; the tool allowlist remains empty and
all permission requests are rejected.
Copilot request failures print an error and sign-in/access hint, then exit with
code 1. Broader startup/network error handling is a later milestone.
The SDK marks explicit permission decisions as experimental. A line-scoped
`MCPSDK001` suppression permits the deny-only handler without disabling diagnostics
for the rest of the project.

## Learning objectives

- Understand the Copilot client and session lifetimes.
- Send prompts, receive responses, and maintain conversation context.
- Configure system instructions and select an available model.
- Use asynchronous operations, cancellation, and asynchronous disposal.

## Implementation TODOs

- [x] Add `Microsoft.Copilot.SDK` 2.0.10 centrally, referenced only by ChatAgent.
- [x] Use the v2 `Microsoft.Copilot` API, not legacy `GitHub.Copilot` examples.
- [x] Use the signed-in-user profile, disable configuration discovery, and expose no tools.
- [x] Select an available model, await one response, and asynchronously dispose resources.
- [ ] Authenticate using the supported signed-in-user mechanism; never embed tokens.
- [ ] Create one session, configure its system instructions, and reuse it across prompts.
- [ ] Add a console input loop with `/exit`, empty-input handling, and Ctrl+C cancellation.
- [ ] Await complete responses, handle authentication/model/network errors, and dispose resources.

## Example user interaction (future behavior)

```text
You: My favorite language is C#.
Agent: I'll keep that in mind during this conversation.
You: Which language did I mention?
Agent: C#.
You: /exit
```

## Completion criteria

Two related prompts retain context within one session; a new session starts fresh.
System instructions influence responses, `/exit` and Ctrl+C close cleanly, and common
service failures produce useful messages. No shell, filesystem, or other tools are available.
