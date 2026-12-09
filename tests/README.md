# Future tests

No test project or test packages are installed yet: the scaffold has no business
behavior to test. Add focused xUnit projects here as each exercise gains logic,
and include them in `AI.Agent.Playground.slnx`.

Use the official [xUnit getting-started guide](https://xunit.net/docs/getting-started/v3/getting-started)
and verify the chosen runner's .NET 10 instructions. Put all package versions in
`Directory.Packages.props` and versionless references in the test project.

Start with calculator arithmetic and division by zero, then task lifecycle,
sandbox boundary enforcement, and system-response error handling. Use isolated
temporary files and deterministic data. Unit tests must not need Copilot
credentials, call a paid model, or change the real machine's state.

Add MCP integration checks when servers become operational. Keep live-model
experiments opt-in and separate from deterministic unit tests.
