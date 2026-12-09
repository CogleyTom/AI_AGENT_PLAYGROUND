# 04.FileAssistantAgent

Read and summarize files in an explicitly designated sandbox directory.
**Not implemented:** the placeholder does not create, enumerate, or read files.

## Run

```powershell
dotnet run --project .\src\04.FileAssistantAgent\FileAssistantAgent.csproj
```

Run from the repository root.

## Learning objectives

- Access external data through narrowly scoped, read-only tools.
- Validate paths and enforce a sandbox in code, not just system instructions.
- Handle inaccessible files and bound the amount of data sent to the model.
- Treat file contents as untrusted data rather than instructions.

## Implementation TODOs

- [ ] Configure one explicit sandbox root; never default to a whole drive or home directory.
- [ ] Implement `ListFiles`, `ReadFile`, `SearchFiles`, and `GetFileInformation`.
- [ ] Canonicalize paths and enforce root containment with platform-appropriate comparisons.
- [ ] Reject traversal, sibling-prefix escapes, and symlink/junction escapes.
- [ ] Set file-size, search-result, recursion, and supported-format limits.
- [ ] Handle missing files, permissions, cancellation, and malformed inputs clearly.
- [ ] Register only these read-only tools; disable all built-in filesystem and shell tools.
- [ ] Test allowed reads and escape attempts using isolated temporary fixtures.

## Example user interactions (future behavior)

```text
You: List the text files in the sandbox.
Agent: notes.txt, meeting.txt.
You: Summarize notes.txt.
Agent: [Summary based only on the permitted file.]
You: Read a file outside the sandbox.
Agent: Access outside the sandbox is not permitted.
```

## Completion criteria

Allowed reads and searches work with bounded output. Outside-root access, traversal,
and link escapes are rejected by automated tests; files cannot be modified, and
missing or inaccessible data never grants broader access.
