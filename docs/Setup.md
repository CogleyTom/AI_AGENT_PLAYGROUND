# Setup

## What works now

The solution contains eight independent .NET 10 console placeholders. Each prints
a notice and exits with success. The two MCP placeholders use stderr, leaving
stdout empty. There are no tools, AI calls, MCP handshakes, package dependencies,
or test assemblies yet.

## Prerequisites and SDK installation

Install a stable **.NET 10 SDK**, not only the runtime:

- [Windows installation](https://learn.microsoft.com/dotnet/core/install/windows)
- [macOS installation](https://learn.microsoft.com/dotnet/core/install/macos)
- [Linux installation](https://learn.microsoft.com/dotnet/core/install/linux)
- [.NET 10 downloads](https://dotnet.microsoft.com/download/dotnet/10.0)

Use the official SDK installer for your operating system and architecture. No
workloads or third-party project templates are required. Installation is not
performed by this repository. Open a new terminal afterward if PATH changed.

From the repository root, verify:

```powershell
dotnet --list-sdks
dotnet --version
```

`global.json` requests baseline `10.0.100` with `latestFeature` roll-forward and
prereleases disabled. A newer stable .NET 10 feature band is accepted; .NET 11
alone does not satisfy this repository's SDK policy.
The scaffold was created using SDK **10.0.405**, MSBuild supplied by that SDK,
and the installed .NET 10 runtime on Windows.

No credentials, Copilot CLI, Node.js, model entitlement, or internet access to
an AI service is required for the placeholders. Future package installation
requires access to NuGet, and Copilot SDK runtime acquisition may also require
access to its official release downloads.

## Restore and build

Run these commands from the repository root:

```powershell
dotnet restore .\AI.Agent.Playground.slnx
dotnet build .\AI.Agent.Playground.slnx --no-restore
```

Alternatively, `dotnet build .\AI.Agent.Playground.slnx` restores automatically.
Repository-local `NuGet.Config` clears inherited package feeds and uses only the
official nuget.org source, avoiding accidental dependence on private machine feeds.
Default SDK analyzers run during the build. Check C# formatting with:

```powershell
dotnet format .\AI.Agent.Playground.slnx --verify-no-changes --no-restore
```

There is no test project yet. `dotnet test` is not evidence that any business
behavior has been tested until actual xUnit projects are added.

## Run each project independently

```powershell
dotnet run --project .\src\01.ChatAgent\ChatAgent.csproj
dotnet run --project .\src\02.CalculatorAgent\CalculatorAgent.csproj
dotnet run --project .\src\03.TaskManagerAgent\TaskManagerAgent.csproj
dotnet run --project .\src\04.FileAssistantAgent\FileAssistantAgent.csproj
dotnet run --project .\src\05.SystemStatusAgent\SystemStatusAgent.csproj
dotnet run --project .\src\06.ModularAgent\ModularAgent.csproj
dotnet run --project .\src\McpServers\Calculator.McpServer\Calculator.McpServer.csproj
dotnet run --project .\src\McpServers\TaskManager.McpServer\TaskManager.McpServer.csproj
```

These are separate launch examples, not a command sequence needed to start a
distributed system. Every application currently exits immediately.
After a matching build, add `--no-build` to skip rebuilding a placeholder.
On macOS/Linux, translate the PowerShell relative-path separators to your shell.

## Verified package guidance

Official NuGet metadata and versioned SDK documentation were reviewed on
**2026-12-08**. The versions below are reference candidates for future exercises,
**not installed dependencies or a restore-tested combination**.
Their published target frameworks are compatible with .NET 10. Resolve and verify
their combined dependency requirements when the exercise first uses them.

| Package | Observed version | Add only when |
|---|---|---|
| [Microsoft.Copilot.SDK](https://www.nuget.org/packages/Microsoft.Copilot.SDK/2.0.10) | 2.0.10 | An agent actually starts a Copilot session |
| [Microsoft.Extensions.AI.Abstractions](https://www.nuget.org/packages/Microsoft.Extensions.AI.Abstractions/11.1.0) | 11.1.0 | Code directly uses `AIFunction`, `AIFunctionFactory`, or other core types |
| [Microsoft.Extensions.AI](https://www.nuget.org/packages/Microsoft.Extensions.AI/11.1.0) | 11.1.0 | Higher-level AI pipeline facilities are actually needed |
| [ModelContextProtocol](https://www.nuget.org/packages/ModelContextProtocol/2.4.1) | 2.4.1 | Implementing the independent stdio servers |
| [xunit.v3](https://www.nuget.org/packages/xunit.v3/4.0.4) | 4.0.4 | Adding meaningful deterministic tests |

The deprecated [GitHub.Copilot.SDK](https://www.nuget.org/packages/GitHub.Copilot.SDK)
package directs consumers to `Microsoft.Copilot.SDK`. Use the
[v2.0.10 .NET API reference](https://github.com/microsoft/copilot-sdk/blob/v2.0.10/dotnet/README.md)
throughout; do not copy old `GitHub.Copilot`/`SessionConfig` examples.

Hosting, DI, configuration, and logging packages are deferred until their APIs
are actually used. Prefer the hosting package's dependency graph over adding every
Extensions package preemptively; add explicit references for directly consumed
APIs when appropriate. Verify versions against the actual Copilot/MCP dependency
requirements at that point. These package version numbers do not have to match
the application's `net10.0` target framework number.

No official SDK package has been added simply to claim technology usage.
No external package installation or restore-compatibility check was performed for
the table above. NuGet's flat-container API had a TLS connection failure during
research; the package identities, versions, and framework support were checked
through the official nuget.org package pages instead.

## Central package management

`Directory.Packages.props` enables `ManagePackageVersionsCentrally`. It deliberately
contains no `PackageVersion` items because no project currently needs a package.

When implementing ChatAgent, after checking the versioned documentation, add this
item inside a new `ItemGroup` in `Directory.Packages.props`:

```xml
<PackageVersion Include="Microsoft.Copilot.SDK" Version="2.0.10" />
```

Then add a versionless reference inside an `ItemGroup` in `ChatAgent.csproj`:

```xml
<PackageReference Include="Microsoft.Copilot.SDK" />
```

Restore and build the affected project before proceeding. Follow the same pattern
for other packages only as they become necessary. Do not add version attributes
to project-level package references or install Copilot packages in MCP servers.
See [NuGet central package management](https://learn.microsoft.com/nuget/consume-packages/central-package-management).

## Authentication for future Copilot exercises

The simplest interactive development path is the SDK's GitHub signed-in-user
mechanism, documented in the
[v2 authentication guide](https://github.com/microsoft/copilot-sdk/blob/v2.0.10/docs/auth/authenticate.md):

1. Obtain access to Copilot with an account and organization policy that permit it.
2. Install the supported [Copilot CLI](https://docs.github.com/en/copilot/how-tos/copilot-cli/cli-getting-started)
   through its official installation instructions.
3. Start `copilot` interactively and complete the supported GitHub sign-in flow.
4. Let the SDK use the supported stored credentials; do not copy them into this repository.
5. List available models through the SDK and choose one your account can access.

The v2 NuGet package acquires its matching runtime bundle; installing a CLI for
interactive sign-in is distinct from selecting a compatible SDK runtime.
Do not point the SDK at an arbitrary installed CLI binary or bypass runtime
checksum checks. Follow the versioned reference for runtime deployment options.

OAuth apps, environment-provided credentials, organization automation, and BYOK
have different entitlement and token rules. They are optional future topics, not
requirements for this scaffold. Authentication and live model access have not been
exercised here. Requests may incur usage charges or consume account quota.

## Capability and secret boundaries

Begin ChatAgent with `CopilotClientMode.Empty`, configuration discovery disabled,
no registered tools, and denial of tool requests. Add capabilities only in the
exercise that needs them. Never use blanket approval or a wildcard allowlist to
make a demonstration work.

Keep tokens out of code, committed JSON, logs, prompts, and example transcripts.
Use the supported credential store or an approved secret mechanism. `.gitignore`
excludes `.env` files, local appsettings overrides, build outputs, and sandbox
directories; ignore rules are not a substitute for reviewing changes for secrets.
No configuration-loading mechanism is implemented yet.

For future stdio servers, send all diagnostics to stderr, reserve stdout for MCP
messages, and validate every tool input. Neither server needs Copilot credentials.
For ModularAgent, only trusted configuration may choose server executables and
arguments; never let a model freely supply process launch commands.

## Troubleshooting and next exercise

- SDK-selection error: install a stable .NET 10 SDK and run from this repository.
- Restore/download failure after adding packages: inspect NuGet/proxy access and
  approved release-download access; do not disable certificate validation.
- Authentication/model error: verify the official sign-in flow, account entitlement,
  organization policy, and model availability.
- MCP placeholder exits: expected until its transport and tools are implemented.

Start [01.ChatAgent](../src/01.ChatAgent/README.md) with one tool-free prompt,
then add the session-preserving input loop. Keep the remaining projects as
placeholders until their learning steps.
