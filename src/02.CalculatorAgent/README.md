# 02.CalculatorAgent

Explore function calling with a small set of C# calculator functions.
**Not implemented:** the current program only prints a notice and exits.

## Run

```powershell
dotnet run --project .\src\02.CalculatorAgent\CalculatorAgent.csproj
```

Run from the repository root. This project will remain independent of `01.ChatAgent`.

## Learning objectives

- Understand Microsoft.Extensions.AI, `AIFunction`, and `AIFunctionFactory`.
- Describe tool parameters and return values clearly.
- Distinguish model-generated tool requests from actual C# execution.
- Register only explicitly permitted functions.

## Implementation TODOs

- [ ] Create a fresh, restricted chat session using the v2 SDK.
- [ ] Implement `Add`, `Subtract`, `Multiply`, and `Divide`.
- [ ] Define numeric inputs, division-by-zero behavior, and useful error results.
- [ ] Explore `AIFunctionFactory.Create` and the v2 `CopilotTool.DefineTool` bridge.
- [ ] Register calculator definitions through `CreateSessionOptions.Tools.Definitions`.
- [ ] Allow only the four calculator tools; do not enable built-in shell or file tools.
- [ ] Add focused xUnit tests for arithmetic and division by zero.

Add AI packages only when implementing this exercise; see the verified package
guidance in [Setup](../../docs/Setup.md).

## Example user interactions (future behavior)

```text
You: What is (12 + 8) divided by 4?
Agent: 5.
You: Divide 10 by zero.
Agent: Division by zero is not supported.
```

## Completion criteria

All four registered functions can be invoked through natural-language requests.
Observed tool calls prove C# performed the calculation; multi-step requests work,
invalid input is handled, and arithmetic tests pass without AI credentials.
