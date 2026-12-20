# CLAUDE.md: iCueConnect PC app

Windows tray app in C# on .NET 10 with WPF. The iCueConnect Android app
uses it to change Corsair lighting over the home network.

## Layout
- IcueConnect.slnx in the root. Code in src/, tests in tests/ (one test project per project).
- Protocol: message types and JSON. References nothing.
- Core: interfaces, effects, message handlers, pairing rules. References Protocol only.
  Never WPF, Windows APIs or iCUE.
- Infrastructure: iCUE SDK, files, WebSocket server, mDNS. Implements Core interfaces.
- App: WPF tray app. The only place that wires concrete classes together.
- tools/IcueConnect.DevClient: test console client. Not shipped.
- Namespace = project name + folder, for example IcueConnect.Core.Pairing.

## Rules
- SOLID: small interfaces in Core, constructor injection, one class per file.
- Warnings are errors and nullable is on. Fix warnings, never suppress them.
- Package versions live only in Directory.Packages.props. Ask before adding a package.
- The message contract is protocol/asyncapi.yaml, with JSON Schemas in protocol/schemas/
  and fixtures in protocol/fixtures/. Change the contract first, then the code.
  The Android app follows the same contract. Never set additionalProperties: false.
- Tests use xUnit v3. Tests that need iCUE or real hardware get [Trait("Category", "Hardware")].
- Never commit secrets, certificates or private keys.

## Commands
- Build: dotnet build -c Release
- Test: dotnet test -c Release --filter-not-trait "Category=Hardware"

## How we work
- One branch and one pull request per plan phase. Every phase PR that changes code
  gets a /code-review before it merges.
- Commit messages and PR titles follow Conventional Commits: "<type>: <summary>",
  types feat, fix, refactor, test, docs, ci, build, chore. Example: "feat: add pulse effect".
- Do only the steps you are given. Never do the work listed under "You do".
