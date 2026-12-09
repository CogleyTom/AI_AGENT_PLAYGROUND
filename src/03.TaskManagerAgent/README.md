# 03.TaskManagerAgent

Manage an in-memory collection through several tools. **Not implemented:** the
current program only prints a notice and exits.

## Run

```powershell
dotnet run --project .\src\03.TaskManagerAgent\TaskManagerAgent.csproj
```

Run from the repository root. No other learning project is required at runtime.

## Learning objectives

- Separate conversation history from application-owned state.
- Register multiple tools backed by the same collection.
- Introduce hosting and dependency injection only where they simplify state lifetime.
- Support multi-step interactions with stable task identifiers.

## Implementation TODOs

- [ ] Add the Copilot SDK and appropriate Extensions packages centrally when needed.
- [ ] Use `Host.CreateApplicationBuilder` and register one in-memory task store.
- [ ] Implement `AddTask`, `ListTasks`, `CompleteTask`, and `RemoveTask`.
- [ ] Validate titles and identifiers; return useful not-found results.
- [ ] Keep state changes explicit and safe if tool calls overlap.
- [ ] Restrict the session to task tools; do not enable shell or file tools.
- [ ] Add xUnit cases for task lifecycle, missing IDs, and state reset.

## Example user interactions (future behavior)

```text
You: Add a task called "Read the MCP overview".
Agent: Added task 1.
You: Complete task 1 and show my tasks.
Agent: Task 1: Read the MCP overview [completed].
You: Remove task 1.
Agent: Removed task 1.
```

## Completion criteria

All four tools operate on the same collection during a run. Tasks have stable IDs,
invalid IDs and empty titles are handled, and restarting clears state. Tool tests
run without an AI model, and no persistence or shared library is introduced.
