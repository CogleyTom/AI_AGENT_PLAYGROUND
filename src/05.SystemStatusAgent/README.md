# 05.SystemStatusAgent

Retrieve limited, read-only system information and summarize structured results.
**Not implemented:** the current program does not collect machine information.

## Run

```powershell
dotnet run --project .\src\05.SystemStatusAgent\SystemStatusAgent.csproj
```

Run from the repository root.

## Learning objectives

- Integrate with real system APIs without arbitrary command execution.
- Return structured values with units, timestamps, and availability indicators.
- Combine information from multiple tools without inventing missing metrics.
- Understand operating-system differences and read-only capability boundaries.

## Implementation TODOs

- [ ] Implement `GetCpuInformation`, `GetMemoryUsage`, `GetDiskSpace`, and `GetSystemInformation`.
- [ ] Define whether each memory metric describes the process or the whole machine.
- [ ] Prefer built-in .NET APIs; document unsupported metrics per operating system.
- [ ] Restrict disk inspection to explicitly configured volumes.
- [ ] Avoid usernames, environment variables, secrets, and unrelated machine details.
- [ ] Register only the four read-only tools; do not expose shell execution or system changes.
- [ ] Add focused tests for response shape, units, and unsupported-data handling.

## Example user interactions (future behavior)

```text
You: Summarize CPU information and free space on the configured disk.
Agent: [Summary with units and the time the data was collected.]
You: Show a metric this operating system does not support.
Agent: That metric is unavailable on this operating system.
```

## Completion criteria

Available metrics come from real APIs, are accurately labeled, and can be combined
in a response. Unsupported values are explicit rather than fabricated. No arbitrary
commands, privilege elevation, or system modifications are possible.
