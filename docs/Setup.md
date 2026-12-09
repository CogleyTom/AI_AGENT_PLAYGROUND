# Setup

## What works now

The solution contains eight independent .NET 10 console applications. ChatAgent
uses `Microsoft.Copilot.SDK` 2.0.10 to select an available model, send one fixed
prompt, print its response, and exit. Running it requires supported GitHub sign-in.
The other seven projects remain placeholders; the MCP placeholders write only to
stderr. No tools, MCP handshakes, or test assemblies are implemented yet.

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
an AI service is required for the seven placeholders. ChatAgent package installation
requires access to NuGet, and Copilot SDK runtime acquisition requires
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
It clears inherited disabled-source settings and uses NuGet's official HTTPS v2
endpoint because the v3 API endpoint fails its TLS handshake in the development
environment. Certificate validation remains enabled.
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
distributed system. ChatAgent waits for one real response before exiting;
the seven placeholders exit immediately.
After a matching build, add `--no-build` to skip rebuilding.
On macOS/Linux, translate the PowerShell relative-path separators to your shell.

## Verified package guidance

Official NuGet metadata and versioned SDK documentation were reviewed on
**2026-12-08**. `Microsoft.Copilot.SDK` 2.0.10 is installed in ChatAgent and its
dependency graph restores/builds successfully. Other rows are reference candidates,
**not a restore-tested combination for future exercises**.
Their published target frameworks are compatible with .NET 10. Resolve and verify
their combined dependency requirements when the exercise first uses them.

| Package | Observed version | Add only when |
|---|---|---|
| [Microsoft.Copilot.SDK](https://www.nuget.org/packages/Microsoft.Copilot.SDK/2.0.10) | 2.0.10 | Already referenced by ChatAgent only |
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

Other package versions remain deferred until their exercises. Package identities,
versions, and framework support were checked through official nuget.org pages.

## Central package management

`Directory.Packages.props` enables `ManagePackageVersionsCentrally` and now
contains the Copilot SDK version used by ChatAgent.

The existing item in `Directory.Packages.props` is:

```xml
<PackageVersion Include="Microsoft.Copilot.SDK" Version="2.0.10" />
```

The existing versionless reference in `ChatAgent.csproj` is:

```xml
<PackageReference Include="Microsoft.Copilot.SDK" />
```

Restore and build the affected project before proceeding. Follow the same pattern
for other packages only as they become necessary. Do not add version attributes
to project-level package references or install Copilot packages in MCP servers.
See [NuGet central package management](https://learn.microsoft.com/nuget/consume-packages/central-package-management).

## Authentication for ChatAgent

The simplest interactive development path is the SDK's GitHub signed-in-user
mechanism, documented in the
[v2 authentication guide](https://github.com/microsoft/copilot-sdk/blob/v2.0.10/docs/auth/authenticate.md):

1. Obtain access to Copilot with an account and organization policy that permit it.
2. Install the supported [Copilot CLI](https://docs.github.com/en/copilot/how-tos/copilot-cli/cli-getting-started)
   through its official installation instructions.
3. Run `copilot login` in a separate terminal and complete the supported GitHub sign-in flow.
4. Let the SDK use the supported stored credentials; do not copy them into this repository.
5. List available models through the SDK and choose one your account can access.

The v2 NuGet package acquires its matching runtime bundle; installing a CLI for
interactive sign-in is distinct from selecting a compatible SDK runtime.
Do not point the SDK at an arbitrary installed CLI binary or bypass runtime
checksum checks. Follow the versioned reference for runtime deployment options.

OAuth apps, environment-provided credentials, organization automation, and BYOK
have different entitlement and token rules. They are optional future topics, not
requirements for ChatAgent. After correcting the authentication profile, the
development test reached the service but received HTTP 403 with "not authorized to
use this Copilot feature." A live response remains unverified pending account or
organization access. Requests may incur usage charges or consume account quota.

## Capability and secret boundaries

ChatAgent uses `CopilotClientMode.CodingAgent` and `GitHub.UseLoggedInUser = true`
with the normal CLI profile. SDK 2.0.10's `Empty` mode disables the shared credential
store, which prevents this ordinary signed-in-user flow. Do not override the runtime
home with an isolated directory when expecting it to reuse CLI account settings.
Configuration discovery, repository hooks, host Git operations, and skills are
disabled. The tool allowlist is empty and every permission request is rejected.
Add capabilities only in the exercise that needs them; never use blanket approval
or a wildcard allowlist to make a demonstration work.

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
- HTTP 403 "not authorized to use this Copilot feature": sign-in alone is not
  sufficient; verify the signed-in account's Copilot access and applicable
  organization policy rather than changing tool permissions or embedding tokens.
- Runtime library not found while using an existing CLI path: check for an inherited
  `COPILOT_CLI_PATH` override. Remove it in the current terminal if it points to an
  unrelated/incomplete installation so the SDK can use its bundled runtime.
- MCP placeholder exits: expected until its transport and tools are implemented.

Start [01.ChatAgent](../src/01.ChatAgent/README.md) with one tool-free prompt,
then add the session-preserving input loop. Keep the remaining projects as
placeholders until their learning steps.
