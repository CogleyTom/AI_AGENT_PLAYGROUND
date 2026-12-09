# 01.ChatAgent

Build a basic conversational console application. **Not implemented:** the current
program prints a placeholder notice and exits without authentication or network access.

## Run

From the repository root:

```powershell
dotnet run --project .\src\01.ChatAgent\ChatAgent.csproj
```

## Learning objectives

- Understand the Copilot client and session lifetimes.
- Send prompts, receive responses, and maintain conversation context.
- Configure system instructions and select an available model.
- Use asynchronous operations, cancellation, and asynchronous disposal.

## Implementation TODOs

- [ ] Follow [Setup](../../docs/Setup.md) and add the current Copilot SDK centrally.
- [ ] Use the v2 `Microsoft.Copilot` API, not legacy `GitHub.Copilot` examples.
- [ ] Start with `CopilotClientMode.Empty`, disable configuration discovery, and expose no tools.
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
