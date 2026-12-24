# iCueConnect v2 PC App Build Guide

Dec 15, 2026 · @Daniel Ksel

## How to use this plan

Build the new PC app in 8 phases (0 to 7), in order, one at a time. Each phase has a **Goal**, numbered **Steps**, and a **Done when** checklist. Do not start the next phase until every Done when item is ticked. Each phase ends with a pull request (see How we work).

The Python app is replaced completely. Nothing from it is reused except the icon.

The Android app lives in a separate repo and has its own [Android App Build Guide](https://claude.ai/artifact/X1UutsEkAs9AS2M5js1Ko3). This plan covers the PC app and the protocol contract that both apps follow (Q10).

**Assumed:** you can open a terminal, run the commands shown, and commit and push with Git. Nothing else is assumed. Run commands from the repo's root folder unless a step says otherwise.

**Each phase starts with:** Before you start (what must exist first), Packages (NuGet packages to add), You will create (the files the phase adds) and You do (the work that is yours, not Claude’s). Paths are relative to the repo root. A class goes in the named project, in a folder named after its area, with a matching namespace: for example `src/IcueConnect.Core/Lighting/EffectRunner.cs`, namespace `IcueConnect.Core.Lighting`. Add a package with `dotnet add <project folder> package <name>`; its version goes into `Directory.Packages.props` automatically (Phase 0).

**Each phase, in this order:**

1. Create the phase branch off `v2` (How we work).
2. Do the work listed under **You do** in the phase yourself. It needs a window, a device or an account.
3. In VS Code, open the Claude panel, switch to plan mode, and send the prompt below. Claude reads the phase from `docs/plans/pc-app-build-guide.md` in the repo.
4. Read Claude’s plan and approve it.
5. Review each change Claude makes. Undo a bad change with its checkpoint.
6. Build and run the tests (Test Explorer, or `dotnet test -c Release`).
7. Tick every Done when item.
8. Commit and push the phase branch.
9. Open the pull request into `v2`.
10. Run `/code-review` in the Claude panel on the phase branch.
11. Fix or answer each finding.
12. Squash-merge once CI is green (How we work, Review).

```
Read CLAUDE.md. We are doing Phase <N> of docs/plans/pc-app-build-guide.md.
Do every step except the work listed under "You do". Ask me if anything is unclear.
Make a plan first and wait for my OK.
```

**Terms used**

| Term | Meaning |
| --- | --- |
| Terminal | A command window. On Windows use PowerShell: in File Explorer, right-click the repo folder and choose Open in Terminal. |
| Repo, branch, pull request (PR), tag | The Git repository on GitHub; a separate line of work in it; a request to merge one branch into another, where CI runs and you review the change; a named point in history (for example `v2.0.0`) that starts a release. |
| CI | Continuous integration: GitHub Actions builds and tests the code when a PR targets `master` or `v2`, and again when it merges. |
| Solution | The top-level file that groups all projects (`IcueConnect.slnx`). Open it in Visual Studio. |
| Project | One buildable unit (a library, the app, or a test suite). |
| NuGet package | A third-party library, added with `dotnet add package`. |
| Interface | A contract (method list) with no code. Other code depends on it, not on the real class. |
| Dependency injection (DI) | The app creates objects and hands each one the interfaces it needs. Set up once, at startup. |
| Composition root | The one place where real classes are created and connected: `App.xaml.cs`. |
| Generic Host | .NET's standard startup object. It holds DI, settings, logging and background services. |
| Hosted service | A class the Generic Host starts and stops with the app, such as the WebSocket server. |
| Kestrel | The web server built into .NET. Here it only serves the WebSocket. |
| WebSocket | A two-way connection that stays open. The phone and PC exchange messages over it. Here always `wss://` (encrypted). |
| Spike | A short throwaway experiment that answers a question before the real code is written. |
| Protocol, envelope, fixture | The message rules both apps follow; the JSON wrapper every message uses; a sample JSON file both apps test against. |
| AsyncAPI, JSON Schema | AsyncAPI is the standard format for describing message-based APIs such as WebSockets (OpenAPI/Swagger's counterpart). JSON Schema describes what a JSON value must contain. The protocol contract uses both, so tools and tests can check it. |
| Record | A C# type that only holds data. |
| Token | A random secret the PC gives a phone when it pairs. The phone sends it on every connection. |
| Certificate, fp | The PC's self-made encryption certificate. fp is a hash of its public key; the phone only trusts a PC whose fp matches the QR code. |
| base64url | A way to write bytes as letters, digits, `-` and `_`, safe inside links. |
| DPAPI | Windows encryption tied to the user's login. Protects the certificate file. |
| mDNS | How the phone finds the PC on the home network without typing an IP address. |
| iCUE SDK | Corsair's library that lets other apps control the lights. Its file is `iCUESDK.x64_2019.dll`. |
| P/Invoke, LibraryImport | How C# calls functions inside a native DLL such as the iCUE SDK. |
| MVVM, ViewModel | A window only shows what its ViewModel holds; the logic lives in the ViewModel, so it can be tested. |
| Velopack | The installer and auto-updater. |
| Code signing | A digital stamp that proves an app came from you. We are not doing it (Q4). |
| SmartScreen / Smart App Control | Windows features that warn about, or block, apps from unknown publishers. Unsigned apps trigger them (Q4). |
| Dependabot | A GitHub bot that opens PRs when a package or action has an update or a security fix. |

**Decisions.** All questions are answered.

- [x] Q1. v1 features: same as today only, with one change: where the notification color comes from (Q9). *Decided.*
- [x] Q2. One phone at a time. Pairing a new phone replaces the old one. *Decided.*
- [x] Q3. Rewrite inside the existing repo, Python kept on a `legacy-python` tag. *Decided.*
- [x] Q4. Code signing: none. The app and installer ship unsigned and will not be signed later. Windows shows "Windows protected your PC" (SmartScreen) on first install, so users click "More info" then "Run anyway", as they do today. On Windows 11 PCs with Smart App Control turned on, Windows blocks unsigned apps with no "Run anyway" button, so those users must turn Smart App Control off first. The README explains both (Phase 7). *Decided.*
- [x] Q5. Installer. Instead of users copying an exe into a folder by hand (today's README steps), they run one setup file. It installs for the current user without admin rights, adds a Start menu entry, and later updates itself when you publish a new GitHub release. *Decided: yes, using Velopack.*
- [x] Q6. Visual Studio 2026 Community, plus VS Code. *Decided.*
- [x] Q7. Encrypt traffic on the home network (secure WebSocket with a certificate the phone trusts through the QR code). *Decided: yes. About 2 days across both apps; the PC part is in Phase 4.*
- [x] Q8. After a pulse, the lights return to the color set before it (or to iCUE if no color was set). *Decided.*
- [x] Q9. Android takes the color from the notification itself (icon or accent color) instead of looking up other apps. This is the one deliberate change to "same as today". *Decided.*
- [x] Q10. Android app: separate repo. This plan covers the PC app only; the protocol contract (`protocol/`) lives in this repo. *Decided.*
- [x] Q11. Ship Corsair's SDK DLL (`iCUESDK.x64_2019.dll`) inside the installer without asking Corsair first. Corsair's licence grants use of the SDK but does not mention redistribution, so this is an accepted risk. *Decided.*

## Progress

Where the work stopped. Update this table when a step is finished.

| Phase | Status |
| --- | --- |
| 0 | Done |
| 1 | In progress: steps 1 to 31 done, and step 32 checked locally. Next: you review the contract, open the PR and confirm step 32's test PR fails, then tag `protocol-1.0` after the merge (step 33). |
| 2 to 7 | Not started |

Last updated: Dec 21, 2026.

## Tools and Claude

Work in two editors open on the same repo folder. Visual Studio has no official Claude extension, so Visual Studio does what needs a window, and VS Code with Anthropic’s Claude Code extension does the writing.

| Tool | Use it for |
| --- | --- |
| Visual Studio 2026 | Creating the projects (Phase 0), designing WPF windows, running and debugging the app, Test Explorer |
| VS Code + Claude Code extension | Asking Claude to write code, config files and tests, then reviewing each change before you keep it |
| Terminal (built into both) | `dotnet build`, `dotnet test`, `git` |
## What we are building

A Windows tray app, written in C#, that lets the iCueConnect Android app control Corsair lighting over the home network. No accounts, no cloud, no keys to type.

**v1 features** (same as today, see Q1)

- Set a solid color on all devices or one device.
- Pulse a color (used for phone notifications), then return to the previous color (Q8).
- Revert control back to iCUE.
- Test: run a light sequence and message the phone.
- New: pair one phone by QR code (a new phone replaces the old one), unpair it, start with Windows, auto-update.

**Time estimate:** about 11.5 to 17 working days for the PC app (the sum of the phase estimates below, including the encryption work from Q7).

**Tech stack**

| Area | Choice | Why |
| --- | --- | --- |
| Language and runtime | C# 14 on .NET 10 (LTS, supported to Nov 2028) | Current long-term release. |
| UI | WPF with the built-in Fluent theme | Decided. Native Windows look, follows light/dark mode. `ThemeMode` is still an experimental API, so one build warning must be switched off (Phase 6). |
| Tray icon | `H.NotifyIcon.Wpf` | Maintained WPF tray library. |
| UI pattern | MVVM with `CommunityToolkit.Mvvm` | Keeps logic out of windows, so it can be tested. |
| Startup, DI, config, logging | .NET Generic Host (`Microsoft.Extensions.Hosting`) | One standard place to wire everything. |
| Network server | ASP.NET Core Kestrel WebSockets, run by a hosted service inside the app | Built into .NET, fast, well documented. |
| JSON | `System.Text.Json` with source generation | Built in, fast, no reflection. |
| Lighting | iCUE SDK v4 (official native DLL) called with `LibraryImport` | Current SDK. Old app used v3. |
| Discovery | Windows built-in DNS-SD (`DnsServiceRegister`), fallback `Makaretu.Dns.Multicast.New` | Phone finds the PC automatically. The built-in API needs Windows 10 version 1903 or later and no third-party library. The fallback has had no release since Nov 2024. The Phase 0 spike picks one. |
| QR code | `QRCoder` | Renders the pairing QR. |
| Log files | Serilog file sink | Rolling log files for troubleshooting. |
| Protocol contract | AsyncAPI 3.1 with JSON Schema payloads, checked by the AsyncAPI CLI and `JsonSchema.Net` | The OpenAPI equivalent for WebSocket messages. CI in both repos tests the apps against it. |
| Tests | xUnit v3 + NSubstitute | Current test framework and fakes. On the .NET 10 SDK, `dotnet test` needs a `global.json` (Phase 0). |
| Installer and updates | Velopack | Per-user install, updates from GitHub releases. |
| Code signing | None | Decided (Q4). The README explains the Windows warnings. |
| CI | GitHub Actions (Windows runner) | Builds and tests PRs into `master` and `v2`, and each merge into them, from Phase 0. |
| Code rules | Nullable on, warnings as errors, `.editorconfig`, central package versions, `global.json` | Catches bugs at build time. |

**Projects in the solution**

| Project | Contains | May reference |
| --- | --- | --- |
| `IcueConnect.Protocol` | Message types and JSON. No network code. | Nothing |
| `IcueConnect.Core` | Interfaces, effects, message handlers, pairing rules. No Windows or UI code. | Protocol |
| `IcueConnect.Infrastructure` | Real implementations: iCUE SDK, files, WebSocket server, mDNS. | Core, Protocol |
| `IcueConnect.App` | WPF tray app. Wires everything together at startup. | All of the above |
| `IcueConnect.*.Tests` | Unit and integration tests (one project each for Protocol, Core, Infrastructure and App). | The project under test |
| `tools/IcueConnect.DevClient` | Console client that pairs and sends every message (Phase 4). Not shipped. | Protocol |

The rule: references only point down this table. `Core` never knows about iCUE, files or WPF. It only knows interfaces.

**How SOLID applies**

| Principle | Rule in this codebase |
| --- | --- |
| Single responsibility | One class, one job. Example: `IcueSession` only manages the SDK connection; `EffectRunner` only runs effects. |
| Open/closed | New message type = a new payload record, a new handler class and one registry line. The dispatcher is never edited. Same for new effects. |
| Liskov substitution | Any `ILightingController` (real iCUE or a test fake) must behave the same way. Tests run against both where possible. |
| Interface segregation | Small interfaces. Listing devices (`IDeviceCatalog`) is separate from setting colors (`ILightingController`). |
| Dependency inversion | `Core` defines interfaces; `Infrastructure` implements them; `App` connects them with DI. No `new` of services outside startup. |

## How we work

The same rules apply in the API and Android repos.

| Area | Rule |
| --- | --- |
| Branches | `master` is the released app and changes only at release (Phase 7). All new work goes on `v2`. Each phase gets its own branch off `v2` (such as `phase-2-lighting`) and is squash-merged back by PR once its Done when list is ticked and its code review is done. Phase 0 commits to `v2` directly. |
| Branch protection | `master` and `v2` only change through a PR with green CI. Set up in Phase 0 steps 43 and 44. |
| Commits and PRs | Use [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/): `<type>: <summary>`, lowercase and imperative, such as `feat: add pulse effect`. Types: `feat`, `fix`, `refactor`, `test`, `docs`, `ci`, `build`, `chore`. Keep commits small. The PR title becomes the squashed commit and a line in the release notes, so name what the phase delivers. |
| Versions | Semantic versioning. Both apps start at 2.0.0, then version separately. The Git tag `vX.Y.Z` sets the release version. The protocol has its own version (`v` in every message), raised only for breaking changes. |
| Protocol changes | Change `protocol/` (contract, schemas, fixtures) first, in its own PR. CI flags breaking changes, which must raise `v`. After merging, tag it `protocol-X.Y` and sync the Android repo to that tag (Phase 1). |
| Dependencies | Dependabot opens weekly update PRs for NuGet packages and GitHub Actions. Security alerts and secret scanning are on (Phase 0 step 45). |
| Errors | Never swallow an exception. Expected failures (iCUE closed, port in use, bad message) become a status or an error code. Unexpected ones are logged with their stack trace, and the app keeps running. |
| Logging | Information: state changes (iCUE connected, phone paired or connected). Warning: recoverable problems. Error: exceptions. Never log tokens or pairing codes. |
| Tests | Each phase tests its own logic. CI runs the tests on PRs into `master` or `v2` and on each merge into them. Tests that need iCUE and real Corsair devices are marked `Category=Hardware`; CI skips them, so run them on your PC before merging a phase PR. |
| Review | Required for every phase PR that changes code: run `/code-review` in the Claude panel on the phase branch before merging, then fix or answer each finding. A PR that only changes docs can skip it. |

## Phase 0: Tools, repo setup and iCUE spike (about 1 day)

**Goal:** an empty solution that builds with code rules and CI switched on, and proof that the iCUE SDK v4 works from .NET.

**Before you start:** a Windows 10 (version 1903 or later) or Windows 11 PC with iCUE installed and at least one Corsair RGB device connected; a GitHub account that can push to iCueConnect-API.

**Packages:** none yet (the test templates add their own).

**You will create:**

```
iCueConnect-API/
├── .claude/
│   ├── agent-memory/
│   ├── agents/
│   ├── commands/
│   ├── hooks/
│   ├── output-styles/
│   ├── rules/
│   ├── skills/
│   ├── workflows/
│   └── settings.json
├── .github/
│   ├── workflows/
│   │   └── ci.yml
│   └── dependabot.yml
├── docs/
│   ├── plans/
│   │   ├── README.md
│   │   └── pc-app-build-guide.md
│   └── spike-notes.md
├── src/
│   ├── IcueConnect.Protocol/
│   ├── IcueConnect.Core/
│   ├── IcueConnect.Infrastructure/
│   └── IcueConnect.App/
├── tests/
│   ├── IcueConnect.Protocol.Tests/
│   ├── IcueConnect.Core.Tests/
│   ├── IcueConnect.Infrastructure.Tests/
│   ├── IcueConnect.App.Tests/
│   └── Directory.Build.props
├── .editorconfig
├── .gitignore
├── CLAUDE.md
├── Directory.Build.props
├── Directory.Packages.props
├── global.json
└── IcueConnect.slnx
```

**You do:** the installs, the Git tag and branch, creating the solution, projects and references in Visual Studio, setting up both editors, running the iCUE spike on your PC and writing down what you see, and the GitHub settings in the last four steps. Claude writes the config files, CLAUDE.md, CI files and the spike code.

**Steps**

1. Install the .NET 10 SDK from dot.net.
2. Install Visual Studio 2026 Community with the workloads **.NET desktop development** and **ASP.NET and web development**.
3. Install VS Code with three extensions: Claude Code (publisher Anthropic), C# Dev Kit, and AsyncAPI Preview (publisher AsyncAPI, shows the protocol contract as a readable page from Phase 1 on). See Tools and Claude for how the two editors split the work.
4. Install Git.
5. Install iCUE and turn on **iCUE SDK** in iCUE settings (the other switch, Game SDK, is not needed).
6. Tag the old Python code so it stays reachable (Q3): on `master`, run `git tag legacy-python` then `git push origin legacy-python`.
7. Create a branch `v2`.
8. Delete everything except `LICENSE`, `icon.ico`, `icon.png` and `.git`. That includes the old `.gitignore`: it ignores `*.json`, which would hide `global.json` and the protocol fixtures from Git.
9. Add `docs/plans/README.md` with links to the four plan pages.
10. Add this guide as `docs/plans/pc-app-build-guide.md`. The guide file in the repo is the source of truth; its page is a copy.
11. Add `.claude/` with a `settings.json` and the folders Claude Code reads (`agents/`, `agent-memory/`, `commands/`, `hooks/`, `output-styles/`, `rules/`, `skills/`, `workflows/`), each holding a `.gitkeep` so Git keeps it while empty.
12. Add `global.json` in the repo root. Use the newest 10.0 version that `dotnet --list-sdks` shows if it is newer than 10.0.100. Do not use `dotnet --version`: with a newer SDK installed (such as .NET 11), it prints that one instead:

    ```json
    {
      "sdk": {
        "version": "10.0.100",
        "rollForward": "latestFeature"
      },
      "test": {
        "runner": "Microsoft.Testing.Platform"
      }
    }
    ```

    Without the `test` block, `dotnet test` stops with an error on the .NET 10 SDK with current xUnit v3.
13. In a terminal in the repo folder, run `dotnet new install xunit.v3.templates`. It adds the xUnit v3 test template to Visual Studio.
14. Run `dotnet new sln -n IcueConnect`. This puts `IcueConnect.slnx` in the repo root; Visual Studio’s own Blank Solution would put it one folder too deep. `.slnx` is the new solution format, and Visual Studio 2026 opens it. Do not point anything at a `.sln` file, CI included.
15. Open `IcueConnect.slnx` in Visual Studio. In Solution Explorer, right-click the solution > Add > New Solution Folder, twice: `src` and `tests`.
16. Add the three class libraries: right-click `src` > Add > New Project > **Class Library** (C#), framework **.NET 10**, location `<repo>\src`. Do this for `IcueConnect.Protocol`, `IcueConnect.Core` and `IcueConnect.Infrastructure`. Check the Location box every time: Visual Studio fills in the repo root, not the solution folder you right-clicked.
17. Add the app: right-click `src` > Add > New Project > **WPF Application** named `IcueConnect.App`, location `<repo>\src`.
18. Add the four test projects: right-click `tests` > Add > New Project, search “xunit”, pick **xUnit.net v3 Test Project** (C#; not the plain “xUnit Test Project”, which is xUnit v2), location `<repo>\tests`. On the next page choose **Microsoft.Testing.Platform v2** as the test runner (it matches `global.json`) and **Microsoft.Testing.Platform command line** for `dotnet run`, and leave **Build for native AOT** unticked (NSubstitute and WPF do not support it). Do this for `IcueConnect.Protocol.Tests`, `IcueConnect.Core.Tests`, `IcueConnect.Infrastructure.Tests` and `IcueConnect.App.Tests`. If the xUnit v3 template is missing from the list, restart Visual Studio.
19. Delete every `Class1.cs` and the template’s sample test file. On disk, each project must sit one level down: `src\<name>` or `tests\<name>`.
20. In the terminal, run `dotnet new gitignore`. Then add `.claude/settings.local.json` and `CLAUDE.local.md` at the end of `.gitignore`: they hold each person's own Claude settings and notes, which can contain secrets (environment values, or approved commands saved with their arguments).
21. Run `dotnet new editorconfig`.
22. Open the repo folder in VS Code (File > Open Folder). Click the Claude icon at the top right of any open file and sign in. See Tools and Claude for how the two editors split the work.
23. In Visual Studio, open Tools > Options > All Settings > Environment > Documents and turn on automatic reload of files changed outside Visual Studio. Claude’s edits then appear without a prompt. From now on, save everything in Visual Studio (Ctrl+Shift+S) before you ask Claude to change files: if both editors change the same file, the last save wins.
24. Add the project references in Visual Studio (they follow the "May reference" column above). For each project, right-click its Dependencies node > Add Project Reference, tick the projects below, then OK:
    - `IcueConnect.Core`: Protocol
    - `IcueConnect.Infrastructure`: Core, Protocol
    - `IcueConnect.App`: Infrastructure, Core, Protocol
    - Each test project: the project it tests (for example `IcueConnect.Core.Tests`: Core)
25. Add `Directory.Build.props` in the repo root. It applies to every project:

    ```xml
    <Project>
      <PropertyGroup>
        <Nullable>enable</Nullable>
        <ImplicitUsings>enable</ImplicitUsings>
        <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
        <WarningsNotAsErrors>$(WarningsNotAsErrors);NU1901;NU1902;NU1903;NU1904</WarningsNotAsErrors>
        <AnalysisLevel>latest-recommended</AnalysisLevel>
        <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
      </PropertyGroup>
    </Project>
    ```

    The `NU190x` line keeps NuGet security-advisory warnings visible but stops them from failing the build on the day a new advisory is published. Read them and update the package.
26. Add `tests/Directory.Build.props`. It applies only to the test projects, and lets `dotnet test` pass while a test project has no tests yet (otherwise it fails with exit code 8, “Zero tests ran”):

    ```xml
    <Project>
      <Import Project="$([MSBuild]::GetPathOfFileAbove('Directory.Build.props', '$(MSBuildThisFileDirectory)../'))" />
      <PropertyGroup>
        <TestingPlatformCommandLineArguments>$(TestingPlatformCommandLineArguments) --ignore-exit-code 8</TestingPlatformCommandLineArguments>
      </PropertyGroup>
    </Project>
    ```
27. Add `Directory.Packages.props` in the repo root. All package versions then live in this one file:

    ```
    <Project>
      <PropertyGroup>
        <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
      </PropertyGroup>
      <ItemGroup>
        <!-- One line per package, for example: -->
        <!-- <PackageVersion Include="QRCoder" Version="1.6.0" /> -->
      </ItemGroup>
    </Project>
    ```
28. Move the test projects' package versions into `Directory.Packages.props`. The templates put a `Version` on each package in their `.csproj` file: add each one to `Directory.Packages.props` as a `PackageVersion` line and delete the `Version` attribute, otherwise NuGet reports error NU1008.
29. Set the target framework in each project file's \<TargetFramework> line: `net10.0` for Protocol, Core and their tests; `net10.0-windows` for Infrastructure, App and their tests (including `App.Tests`).
30. Add `CLAUDE.md` in the repo root. Claude reads it at the start of every conversation, so the project rules never need repeating:

    ```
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
    ```
31. Add `.github/workflows/ci.yml`. It runs on pull requests into `master` or `v2` and on pushes to those branches (merges, and this phase's direct commits to `v2`). CI has no iCUE, so tests that need iCUE or real hardware carry \[Trait("Category", "Hardware")\] and CI skips them. Run them locally before merging each phase PR.

    ```
    # .github/workflows/ci.yml
    name: CI
    on:
      push:
        branches: [master, v2]
      pull_request:
        branches: [master, v2]
    jobs:
      build:
        runs-on: windows-latest
        steps:
          - uses: actions/checkout@v7
          - uses: actions/setup-dotnet@v6
            with:
              global-json-file: global.json
          - run: dotnet build -c Release
          - run: dotnet test -c Release --no-build --filter-not-trait "Category=Hardware"
    ```
32. Add `.github/dependabot.yml`. It keeps packages and actions up to date:

    ```
    # .github/dependabot.yml
    version: 2
    updates:
      - package-ecosystem: nuget
        directory: /
        schedule:
          interval: weekly
        commit-message:
          prefix: build
          include: scope
      - package-ecosystem: github-actions
        directory: /
        schedule:
          interval: weekly
        commit-message:
          prefix: ci
          include: scope
    ```

    The `commit-message` lines make Dependabot's PR titles follow Conventional Commits too (`build(deps): bump QRCoder from 1.6.0 to 1.7.0`). Dependabot reads this file only from `master`, so its update PRs start after Phase 7 merges `v2` into `master`.
33. **iCUE spike.** Download iCUE SDK v4 from the [CorsairOfficial/cue-sdk releases](https://github.com/CorsairOfficial/cue-sdk/releases).
34. Create a throwaway console app outside the solution: `dotnet new console -o ..\icue-spike` creates one next to the repo folder.
35. Spike **(a)**: call `CorsairConnect`, `CorsairGetDevices`, `CorsairGetLedPositions` and `CorsairSetLedColors`. Confirm your own devices light up, and note which fields the SDK gives for each device (id, name, type, LED count). If this fails, switch to the `RGB.NET.Devices.Corsair` package (it wraps SDK v4 but expects the same DLL to be shipped with your app) and keep the rest of this plan the same.
36. Spike **(b)**: request exclusive control, set a color, then release control. Note whether the color clears. Then turn **iCUE SDK** off in iCUE settings and note the error (iCUE 5 has no separate exclusive-control setting).
37. Spike **(c)**: note what the session-state callback reports with iCUE closed, and with the SDK switched off in iCUE.
38. Spike **(d)**: close and reopen iCUE while connected. Note whether the SDK reconnects by itself and whether the devices are listed again.
39. Spike **(e)**: from a net10 console app, advertise `_icueconnect._tcp` with Windows' built-in `DnsServiceRegister` (in `dnsapi.dll`, called with `LibraryImport`), and confirm an mDNS browser app on your phone sees it, including the text fields. If that fails, try `Makaretu.Dns.Multicast.New`. If both fail, find another mDNS library before going on.
40. Write the answers to (a) to (e) in `docs/spike-notes.md`.
41. Commit and push the `v2` branch.
42. Wait until CI finishes (the Actions tab on GitHub). GitHub can only require a check that has already run once.
43. **Protect `master`.** On GitHub, open Settings > Branches > Add classic branch protection rule and enter `master` as the branch name pattern. Tick **Require a pull request before merging**, then untick **Require approvals**: you can't approve your own pull request, so leaving it ticked blocks every merge. Tick **Require status checks to pass before merging** and add the check named `build`. Tick **Do not allow bypassing the above settings**, or the rule doesn't apply to you as the repo owner. Save.
44. **Protect `v2`.** Add the same rule with `v2` as the branch name pattern.
45. **Turn on security alerts.** Open Settings > Advanced Security and turn on Dependabot alerts, and Push protection if it is listed. Public repos get secret scanning automatically, so it may have no switch.
46. **Delete merged branches.** Open Settings > General, scroll to Pull Requests and tick **Automatically delete head branches**, so each branch is deleted when its PR merges.

**Done when**

- [x] `dotnet build` succeeds with 0 warnings.
- [x] `dotnet test` succeeds (there are no tests yet).
- [x] Running the App project opens an empty window.
- [x] CI is green on the `v2` branch.
- [x] `master` and `v2` only accept changes through a pull request with green CI.
- [x] `docs/spike-notes.md` answers (a) to (e).

## Phase 1: Protocol contract (about 1 to 1.5 days)

**Goal:** a message contract that tools and tests can check (AsyncAPI with JSON Schemas), matching C# types, and CI that enforces both. It uses what the spike found. The Android app follows the same contract.

**Before you start:** Phase 0 done, and `docs/spike-notes.md` lists the device fields and SDK errors. Node.js LTS installed (it runs the AsyncAPI CLI through `npx`).

**Packages:** `JsonSchema.Net` in `tests/IcueConnect.Protocol.Tests` (System.Text.Json is built in).

**You will create:**

```
iCueConnect-API/
├── .github/
│   ├── actions/protocol-contract/
│   │   ├── action.yml              (the contract checks, and how the contract flows to Android)
│   │   └── diff-overrides.json     (a version bump alone is not breaking)
│   └── workflows/
│       └── ci.yml                  (runs the contract checks)
├── protocol/
│   ├── fixtures/
│   │   └── <message>[.<case>].json  (one per message, plus extra cases)
│   ├── schemas/
│   │   ├── envelope.json
│   │   ├── reply.json
│   │   └── payloads/
│   │       ├── requests/<type>.json   (phone to PC, one per request)
│   │       ├── replies/<type>.json    (payload of a successful reply)
│   │       ├── events/<type>.json     (PC to phone, unprompted)
│   │       └── types/<name>.json      (parts used inside payloads)
│   └── asyncapi.yaml
├── src/IcueConnect.Protocol/
│   ├── Constants/
│   │   ├── CloseCodes.cs
│   │   ├── ErrorCodes.cs
│   │   └── SecretLengths.cs
│   ├── Converters/                 (JSON converters, such as Rgb as [r, g, b])
│   ├── Payloads/                   (one record per payload, same folders as schemas/payloads/)
│   ├── Base64UrlText.cs            (checks the pairing code and token)
│   ├── Envelope.cs
│   ├── MessageRegistry.cs
│   ├── MessageSerializer.cs        (the two-step parse, and writing messages)
│   ├── ParseResult.cs
│   ├── ProtocolJsonContext.cs
│   ├── ReplyError.cs
│   ├── ReplyMessage.cs
│   └── WholeNumber.cs              (reads whole numbers, such as 2000 or 2000.0)
└── tests/IcueConnect.Protocol.Tests/
    ├── Helpers/                        (code the tests use; no tests here)
    │   ├── ContractCompatibility.cs    (breaking-change rules for payloads)
    │   ├── ContractSchemas.cs          (each message's schema, built as asyncapi.yaml builds it)
    │   ├── FixtureRoundTrip.cs
    │   └── ProtocolFiles.cs
    ├── ContractCompatibilityTests.cs
    ├── FixtureTests.cs
    └── SchemaTests.cs
```

**You do:** read the finished contract and check it matches what the app should do (open `asyncapi.yaml` in VS Code and run **AsyncAPI: Preview Document** from the Command Palette to read it as a page). After the PR merges, push the tag `protocol-1.0` (step 33). Claude writes the contract, schemas, fixtures, types, tests and CI steps.

**Steps**

1. Create `protocol/asyncapi.yaml`, a YAML file that starts with `asyncapi: 3.1.0` (the version of the AsyncAPI format it follows; no command creates it). Give it one server (the PC, protocol `wss`) and one channel (`/control`).
2. Write the envelope schema, `protocol/schemas/envelope.json`. Every message uses this one envelope:

   ```json
   { "v": 1, "id": "<uuid>", "type": "setColor", "payload": { } }
   ```

   All schemas are JSON Schema draft-07: AsyncAPI's default schema format builds on draft-07, so both apps can check JSON with ordinary JSON Schema libraries.
3. Write the reply schema, `protocol/schemas/reply.json`. Every request gets exactly one reply with the same `id`:

   ```json
   { "v": 1, "id": "<same uuid>", "type": "reply", "ok": true, "error": null, "payload": { } }
   ```

   On failure, `ok` is `false` and `error` is `{ "code": "<error code>", "message": "<short text>" }`, plus `supportedVersions` for `unsupportedVersion` (step 17).
4. Write one payload schema per message in `protocol/schemas/payloads/`, in a folder for its role, named after the message's `type`: `requests/` (phone to PC), `replies/` (the payload of a successful `reply`, only for requests whose reply carries fields), `events/` (PC to phone, unprompted) and `types/` (parts used inside payloads, never a whole payload, such as a device or an `rgb` color). For these messages:

   | Type | Sent by | Payload | Reply payload |
   | --- | --- | --- | --- |
   | `pair` | Phone, first time only | `code`, `phoneName` | `token` |
   | `authenticate` | Phone, every connection | `token`, `phoneName`, `appVersion` | `pcName`, `protocolVersion` |
   | `listDevices` | Phone | none | `devices`: list of `{ id, name, type, ledCount }` |
   | `setColor` | Phone | `target` (`"all"` or a device `id`), `rgb` `[r,g,b]` | none |
   | `pulse` | Phone | `rgb`, `durationMs` | none |
   | `reset` | Phone | none | none |
   | `test` | Phone | none | none |
   | `devicesChanged` | PC, unprompted | `devices`: same list as the `listDevices` reply | no reply |
   | `testNotice` | PC, unprompted | `message` | no reply |

   The tray **Test** item runs the light sequence and sends `testNotice`, which the phone shows as a message. A `test` from the phone runs the same sequence. The phone only connects while its app is open or while it sends a notification pulse (Android plan, A11). If no phone is connected, the PC drops the `testNotice` and the tray says so (Phase 6).
5. Add one message per type to `asyncapi.yaml`. A message's `payload` is the whole JSON sent, so each message joins its wrapper and its payload schema with `allOf`: `envelope.json` (or `reply.json` for a reply), `type` fixed to the message's name, and `payload` as a `$ref` to its file in `schemas/payloads/`. Name them `<type>Request` and `<type>Event`. The replies to `pair`, `authenticate` and `listDevices` are `<type>Reply`, whose payload is checked only when `ok` is true; `setColor`, `pulse`, `reset` and `test` share one plain `reply` message.
6. Add one operation per message. Each phone request is an operation with a `reply` that points at its reply message (AsyncAPI's request/reply pattern). Messages the PC sends unprompted (`devicesChanged`, `testNotice`) get a new `id` and need no reply.
7. Add the limits to the schemas (`minimum`, `maximum`; proposed, adjust after trying it): each `rgb` value is 0 to 255, and `durationMs` is 100 to 10 000. `durationMs` is the whole pulse, fading up then down; the phone sends 2000 for notifications, like the old app (1 second up, 1 second down). Anything outside gets `badRequest`.
8. Add the encodings to the schemas (`minLength`, `pattern`): the pairing code is 16 random bytes and the token 32 random bytes, both written as base64url without padding (22 and 43 characters), the same encoding as fp (Phase 4). `rgb` is an array of three integers.
9. Describe the envelope, the versioning and the compatibility rules in `info.description` (descriptions take markdown). Unknown fields are ignored, so no schema sets `additionalProperties: false`. Adding an optional field keeps `v` at 1. Removing or renaming a field means `v` 2.
10. Describe the reply timing on the `setColor`, `pulse`, `reset` and `test` messages: a reply means the PC accepted the effect, not that it finished. A newer effect replaces the running one, and the replaced request still gets `ok: true`.
11. Describe what happens after a pulse, on the `pulse` message: the lights return to the color set before it (Q8). If no color was set, control goes back to iCUE.
12. Describe device ids on the `listDevices` message: `id` is the iCUE device ID string. Never use list positions (the old "index 0 = all devices" scheme is gone).
13. List the WebSocket close codes the PC uses in `info.description`, so the phone can tell why it was disconnected:

    | Code | Name | Phone should |
    | --- | --- | --- |
    | 4001 | `unauthorized` | Delete its token and ask to pair again. |
    | 4002 | `unpaired` | Delete its token and ask to pair again (the PC unpaired it, or a new phone paired). |
    | 4003 | `replaced` | Keep its token. A newer connection from the same phone took over. |
    | 4004 | `handshakeTimeout` | Reconnect. The first message did not arrive in time. |

    For any other close code, or when the connection drops without one, the phone keeps its token and reconnects. It waits a little longer after each failed try, so that a short drop, such as a Wi-Fi blip, is over in a second or two, and a PC that stays off or asleep for hours does not drain the phone's battery with attempts every second.
14. Describe refused and failed connections in `info.description`: a throttled address (Phase 4) is refused with HTTP 429 before the WebSocket opens, and the phone treats it as a failed connection. Errors and close codes during a pair attempt only end that attempt: the phone keeps any PC it already has paired.
15. Add the notes for the Android repo to `info.description`: keep the token in Android Keystore-backed storage, and pin the certificate's public-key hash from the QR code (Phase 4). The Android plan follows this contract; change both plans together.
16. List the error codes in `reply.json` as options of `code` (an `anyOf`): one `const` per code, each described, plus a last option that accepts any other string. An older phone then still reads a reply with a code added by a newer PC, and treats that code as a generic failure, so adding a code is not a breaking change. Because the schema accepts any string, `SchemaTests` (step 28) checks that `ErrorCodes` matches the listed codes. The codes: `unauthorized`, `badRequest`, `unknownType`, `deviceNotFound`, `icueUnavailable` (iCUE not running), `icueSdkDisabled` (iCUE running but its SDK switch is off), `exclusiveControlDenied` (exclusive control refused), `unsupportedVersion` (the PC does not support the message's `v`), `internalError` (an unexpected error on the PC; it is logged and the connection stays open).
17. Add `supportedVersions` to the error for `unsupportedVersion`, for example `[1]`, so the phone can tell the user which app to update.
18. Check `icueUnavailable`, `icueSdkDisabled` and `exclusiveControlDenied` against `docs/spike-notes.md`, and adjust or remove them to match what the SDK really reports.
19. Run `npx @asyncapi/cli@<AsyncAPI CLI version> validate protocol/asyncapi.yaml` and fix every error.
20. Write one golden JSON file per message in `protocol/fixtures/`, named after its AsyncAPI message (`pairRequest.json`, `reply.json`). Another case of the same message adds a name after a dot, such as `reply.error.json` and `reply.unsupportedVersion.json`. A test finds a fixture's message from the part of its name before the first dot. Both repos run their tests against the same files.
21. In `IcueConnect.Protocol`, create one C# `record` per payload in `Payloads/`, in the same folders as the schemas (`Requests/`, `Replies/`, `Events/`, `Types/`). Keep this project free of network code; that keeps the messages reusable over a future remote relay.
22. Write `Envelope` and `ReplyMessage`, with `ReplyError` for a failed reply's `error`.
23. Write `ErrorCodes` and `CloseCodes` in `Constants/`, as constants matching the contract.
24. Write `MessageRegistry`, which maps each `type` to its payload record (requests and events), each request to its reply's payload record when that reply has fields, and each payload record back to its `type`.
25. Write the two-step parse in `MessageSerializer`, returning a `ParseResult`: first read `v`, `id` and `type`, so any error can echo the `id`; then read `payload` into the record the registry gives for `type`. Do not use `[JsonPolymorphic]`: an unknown `type` would fail before the `id` is known. Check `v` before the `id`'s format, so a newer version with another id format still gets `unsupportedVersion`, and turn invalid text (bad UTF-8, an unpaired surrogate) into `badRequest` instead of an exception. Limits that JSON reading does not check (`durationMs`, the pairing code and token formats) are checked in the records' constructors, so an invalid record cannot exist; the parse turns those errors into `badRequest`.
26. Add `ProtocolJsonContext`, a `JsonSerializerContext` for source generation: camelCase names, `RespectRequiredConstructorParameters` and `RespectNullableAnnotations` on, so a missing field or a null in a non-null field is an error, plus `WholeNumberJsonConverter`, so a whole number written as `2000.0` reads as JSON Schema's `integer` allows. Do not use the Web defaults: they accept numbers written as strings. Override `ToString` in the records that hold the token or pairing code, and in `Envelope` and `ReplyMessage`, so logging one never writes a secret.
27. Write `FixtureTests` in `IcueConnect.Protocol.Tests`: every fixture reads and writes back identically; an unknown `type` gives `unknownType` with the request's `id`; a missing field gives `badRequest`; out-of-range values give `badRequest`; an unsupported `v` gives `unsupportedVersion` with `supportedVersions`.
28. Write `SchemaTests` with `JsonSchema.Net`: every fixture passes its schema, every record written from a fixture passes it too, and `ErrorCodes` matches the codes listed in `reply.json` (step 16). Also check that every message in `asyncapi.yaml` has a fixture, that `MessageRegistry` has every `type` in the contract, and that `CloseCodes` matches the close code table. The C# types then cannot drift from the contract.
29. Find the AsyncAPI CLI version to pin: run `npm view @asyncapi/cli version` (6.3.1 on Dec 21, 2026).
30. Put the contract checks in a composite action, `.github/actions/protocol-contract/action.yml`, and run it from `ci.yml` as a named step after the tests: `uses: ./.github/actions/protocol-contract`. As a step of the `build` job it reuses that build and stays part of the required `build` check; a separate workflow would run as its own job, under a check name branch protection does not require. Give every step in both files a name, so the Actions log says which part failed. Start the action with a comment that explains how the contract reaches the Android app (this repo owns it, a `protocol-x.y` tag releases it, the Android repo copies it from the newest tag). Its first steps pin the CLI version once, for the steps after it, restore the installed CLI from earlier runs with `actions/cache` (installing it takes about 5 minutes; the cache key includes the CLI and Node.js versions), turn off the CLI's analytics (it sends anonymous usage data by default), and validate the contract, which fails the job when it is invalid:

    ```
        - name: Pin the AsyncAPI CLI version
          shell: bash
          run: echo "ASYNCAPI_CLI=@asyncapi/cli@<AsyncAPI CLI version>" >> "$GITHUB_ENV"

        - name: Find npm's cache folder
          id: npm
          shell: bash
          run: |
            echo "cache=$(npm config get cache)" >> "$GITHUB_OUTPUT"
            echo "node=$(node --version)" >> "$GITHUB_OUTPUT"

        - name: Restore the AsyncAPI CLI
          uses: actions/cache@v6
          with:
            path: ${{ steps.npm.outputs.cache }}/_npx
            key: npx-${{ runner.os }}-node-${{ steps.npm.outputs.node }}-${{ env.ASYNCAPI_CLI }}

        - name: Turn off AsyncAPI CLI analytics
          shell: bash
          run: npx --yes "$ASYNCAPI_CLI" config analytics --disable

        - name: Validate the contract
          shell: bash
          run: npx --yes "$ASYNCAPI_CLI" validate protocol/asyncapi.yaml
    ```
31. Add the breaking-change steps after them, for pull requests only; a breaking change must raise `v`. The first gets the target branch's contract and tells the other two whether it has one, so they skip on the first protocol pull request, and whether this change raises the major version. `diff` fails the job (exit 17) on breaking changes AsyncAPI classifies, such as a changed channel address. It also counts any edit of `info.version` as breaking, so it runs with `diff-overrides.json`, which marks a version edit non-breaking, and it is skipped when the major version goes up. It leaves every change inside a payload schema unclassified, so a renamed field passes it. The last step therefore bundles both contracts and runs `ContractCompatibilityTests`, which compares the payloads. Either app may be the older one, so any change to what a message accepts is breaking, tightening or loosening: a removed or renamed field, a field made required or optional, a changed type, `const`, limit, pattern or `enum`. Adding a message, an optional field, or an error code next to the catch-all is not. A removed message or operation is breaking too. Breaking changes pass only when the major version went up:

    ```
        - name: Get the target branch's contract
          id: base
          if: github.event_name == 'pull_request'
          shell: bash
          env:
            BASE_REF: ${{ github.base_ref }}
          run: |
            git fetch --depth=1 origin "$BASE_REF"
            git worktree add ../base FETCH_HEAD
            if [ -f ../base/protocol/asyncapi.yaml ]; then
              echo "has-contract=true" >> "$GITHUB_OUTPUT"
              major() { sed -nE 's/^  version: *([0-9]+)\..*/\1/p' "$1" | head -n 1; }
              if [ "$(major protocol/asyncapi.yaml)" -gt "$(major ../base/protocol/asyncapi.yaml)" ]; then
                echo "major-raised=true" >> "$GITHUB_OUTPUT"
              fi
            fi

        - name: Check for breaking changes (AsyncAPI)
          if: steps.base.outputs.has-contract == 'true' && steps.base.outputs.major-raised != 'true'
          shell: bash
          run: |
            npx --yes "$ASYNCAPI_CLI" diff ../base/protocol/asyncapi.yaml protocol/asyncapi.yaml --type breaking \
              --overrides "$GITHUB_ACTION_PATH/diff-overrides.json"

        - name: Check for breaking payload changes
          if: steps.base.outputs.has-contract == 'true'
          shell: bash
          run: |
            npx --yes "$ASYNCAPI_CLI" bundle ../base/protocol/asyncapi.yaml -o "$RUNNER_TEMP/contract-base.json"
            npx --yes "$ASYNCAPI_CLI" bundle protocol/asyncapi.yaml -o "$RUNNER_TEMP/contract-head.json"
            CONTRACT_BASE_BUNDLE="$RUNNER_TEMP/contract-base.json" CONTRACT_HEAD_BUNDLE="$RUNNER_TEMP/contract-head.json" \
              dotnet test -c Release --no-build --project tests/IcueConnect.Protocol.Tests --filter-class "*ContractCompatibilityTests"
    ```
32. Check the breaking-change steps fail: in a test PR, rename a field. (Checked locally on Dec 22, 2026: renaming `target` in `setColor` fails with the field named; a 1.1.0 bump with an optional field or a new error code passes; a changed channel address fails; the same changes pass once `info.version` is 2.0.0, because the AsyncAPI step is then skipped.)
33. After the PR merges into `v2`, tag the merge commit `protocol-1.0` and push the tag. The Android repo copies `protocol/` from that tag with its sync script (Android plan, Phase 1). Each later contract change gets a new tag: raise the second number for a compatible change (`protocol-1.1`) and the first together with `v` (`protocol-2.0`). These tags do not start with `v`, so they never start a release (Phase 7). The Android repo's weekly check fails when a newer tag exists, as a reminder to sync.

**Done when**

- [ ] `protocol/asyncapi.yaml` passes `asyncapi validate`, and you have reviewed it.
- [x] Every message in the table has a record, a schema, a fixture, and passing fixture and schema tests.
- [ ] CI runs both contract steps, and the breaking-change step fails on a renamed field.
- [ ] The tag `protocol-1.0` is pushed.

## Phase 2: iCUE lighting core (about 1.5 to 2.5 days)

**Goal:** list devices and change colors through interfaces, using one long-lived iCUE connection.

**Before you start:** Phase 1 done; iCUE running with **iCUE SDK** turned on.

**Packages:** `NSubstitute` in `tests/IcueConnect.Core.Tests`; `Microsoft.Extensions.Hosting` in `src/IcueConnect.App`.

**You will create:**

```
iCueConnect-API/
├── src/
│   ├── IcueConnect.Core/Lighting/
│   │   ├── Effects/
│   │   │   ├── PulseEffect.cs
│   │   │   ├── SolidColorEffect.cs
│   │   │   └── TestEffect.cs
│   │   ├── EffectRunner.cs
│   │   ├── IDeviceCatalog.cs
│   │   ├── IEffect.cs
│   │   ├── ILightingController.cs
│   │   └── LightingState.cs
│   ├── IcueConnect.Infrastructure/
│   │   ├── Icue/
│   │   │   ├── IcueLightingController.cs
│   │   │   ├── IcueNative.cs
│   │   │   └── IcueSession.cs
│   │   └── native/
│   │       ├── iCUESDK.x64_2019.dll
│   │       └── <Corsair licence file>
│   └── IcueConnect.App/
│       └── App.xaml.cs             (first version of the host)
└── tests/IcueConnect.Core.Tests/Lighting/
```

**You do:** run the app from Visual Studio with iCUE open, check solid, pulse, test and reset on your devices, close and reopen iCUE, and run the Hardware tests locally. Claude writes the code and unit tests.

**Steps**

1. Read `docs/spike-notes.md` and the spike code. The classes below turn that code into the real app.
2. In `Core`, define `IDeviceCatalog`: get the device list, and raise an event when it changes.
3. Define `ILightingController`: set colors for all or one device, and request and release control.
4. Define `IEffect`: one method, `RunAsync(ILightingController, CancellationToken)`.
5. Write `SolidColorEffect`. It sets one color.
6. Write `PulseEffect`. It keeps the old app's curve: brightness = 1 − (t − 1)², with t going from 0 to 2 over `durationMs`, one frame every 25 ms.
7. Write `TestEffect`. It repeats the old tray Test: a 600 ms white pulse, all LEDs off, the LEDs turn red one by one (10 ms apart), another white pulse, then off.
8. Write `LightingState`. It remembers the last solid color per device: `setColor` for "all" replaces every entry, and `reset` clears it.
9. Write `EffectRunner`. It holds a queue (`System.Threading.Channels`) with room for one item (the latest wins) and one worker. A new effect cancels the running one, so fast color-picker drags never pile up.
10. Make `EffectRunner` restore the lights after a pulse or the test sequence: it re-applies `LightingState`, or, if there is none, releases control to iCUE (Q8).
11. In `Infrastructure`, add `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>` to the project file.
12. Write `IcueNative`: only the `[LibraryImport]` declarations for the SDK functions, as `partial` methods. Receive the session-state callback in a static method marked `[UnmanagedCallersOnly]`.
13. Write `IcueSession`. It connects once at startup and watches the session state. The SDK retries by itself (spike notes (c) and (d)).
14. Make `IcueSession` recover when the state returns to connected: list the devices again, ask for control again, and re-apply `LightingState`. Devices come back as connect events a few seconds after the state change (spike notes (d)), so keep the list up to date from those events.
15. Make `IcueSession` report "iCUE not running" and "SDK disabled in iCUE" as separate statuses.
16. Write `IcueLightingController`. It implements `IDeviceCatalog` and `ILightingController` using the session, and maps SDK errors to the protocol error codes.
17. Copy `iCUESDK.x64_2019.dll` into `Infrastructure/native/` and set it to copy to the output folder.
18. Put Corsair's licence text next to the DLL (Q11). The installer ships the DLL unmodified with that text. If Corsair ever objects, remove the DLL from the installer and tell users in the README where to download it and where to place it.
19. Start the composition root in `src/IcueConnect.App/App.xaml.cs`: override `OnStartup` to build a Generic Host (`Host.CreateApplicationBuilder()`) and start it, and stop it in `OnExit`. Each later phase registers its new services here; Phase 6 finishes this file.
20. Register `IcueSession`, `IcueLightingController` (as both `IDeviceCatalog` and `ILightingController`) and `EffectRunner` as singletons.
21. Register `EffectRunner` as a hosted service too. It runs the worker loop.
22. Add temporary buttons to `MainWindow` (Red, Pulse, Test, Reset) that queue those effects, so you can try them on real hardware. Phase 6 deletes `MainWindow`.
23. Write the tests in `Core.Tests` with a fake controller (NSubstitute): the pulse brightness curve is correct, a new effect cancels the old one, the queue keeps only the latest request, a pulse restores the previous colors, and reset clears `LightingState` and releases control.
24. Delete the throwaway spike app (`..\icue-spike`).

**Done when**

- [ ] Solid, pulse, test and reset work on your hardware (a temporary debug button or console call is fine).
- [ ] Closing and reopening iCUE reconnects without restarting the app, and the last color is applied again.
- [ ] "iCUE not running" and "SDK disabled in iCUE" show as different statuses.
- [ ] No class outside `Infrastructure` references the SDK.
- [ ] Unit tests pass.

## Phase 3: Settings and paired phones (about 1 day)

**Goal:** settings and paired phones survive a restart, and no secret is stored in plain text.

**Before you start:** Phase 2 done.

**Packages:** none.

**You will create:**

```
iCueConnect-API/
├── src/
│   ├── IcueConnect.Core/
│   │   ├── Pairing/
│   │   │   ├── IPairingStore.cs
│   │   │   └── PairedPhone.cs
│   │   └── Settings/
│   │       ├── AppSettings.cs
│   │       └── ISettingsStore.cs
│   └── IcueConnect.Infrastructure/Storage/
│       ├── AtomicFile.cs
│       ├── JsonPairingStore.cs
│       └── JsonSettingsStore.cs
└── tests/IcueConnect.Infrastructure.Tests/Storage/
```

**You do:** restart the app and check settings and pairings are still there. Claude writes the code and tests.

**Steps**

1. In `Core`, write the `AppSettings` record: `Port` (default 48231), `PcName` (default: Windows computer name), `StartWithWindows`.
2. Define `ISettingsStore`: load and save `AppSettings`.
3. Write the `PairedPhone` record: the token's SHA-256 hash, phone name and pairing date.
4. Define `IPairingStore`: save, get or remove the one paired phone, and check a token. Saving a new phone replaces the old one.
5. In `Infrastructure`, write `AtomicFile`: write to a temp file, then replace the real file, so a crash never leaves a half-written file. Use one lock around file access.
6. Write `JsonSettingsStore`. It saves `settings.json` in `%LocalAppData%\IcueConnect\`, never next to the exe as the old app did. The file starts with a `version` number so the format can change later. The installer (Phase 7) uses the same folder name, and uninstalling deletes that whole folder, so keep everything the app writes in this one folder, outside `current\`.
7. Write `JsonPairingStore`. It saves `pairings.json` in the same folder, also starting with a `version` number. It stores only the token's SHA-256 hash, never the token, and checks tokens with `CryptographicOperations.FixedTimeEquals`. Because uninstalling deletes the folder, a reinstalled app needs a new pairing.
8. Handle unreadable files in both stores: rename the file to `.bad`, log a warning, and start with defaults (for `pairings.json` that means unpaired).
9. Register both stores in the host.
10. Write the tests in `Infrastructure.Tests` using a temp folder: save then load returns the same data; a wrong token fails; a removed phone fails; pairing a second phone makes the first phone's token fail; a corrupt file is renamed and the defaults load.

**Done when**

- [ ] Settings and pairings are still there after restarting the app.
- [ ] `pairings.json` contains no raw token.
- [ ] A corrupt `settings.json` does not stop the app from starting.
- [ ] Tests pass.

## Phase 4: WebSocket server (about 3 to 4 days)

**Goal:** a paired phone (or a test client) can send every message and get a reply over the home network.

**Before you start:** Phases 1 to 3 done.

**Packages:** none for the server (Kestrel comes from the framework reference in step 1); `NSubstitute` in `tests/IcueConnect.Infrastructure.Tests`.

**You will create:**

```
iCueConnect-API/
├── protocol/fixtures/
│   └── fp-sample.json
├── src/
│   ├── IcueConnect.Core/Messaging/
│   │   ├── Handlers/               (one class per message; pair comes in Phase 5)
│   │   ├── IClientNotifier.cs
│   │   ├── IConnectionContext.cs
│   │   ├── IMessageHandler.cs
│   │   └── MessageDispatcher.cs
│   └── IcueConnect.Infrastructure/Server/
│       ├── CertificateProvider.cs
│       ├── ClientNotifier.cs
│       ├── ConnectionThrottle.cs
│       ├── LightingServer.cs
│       └── PhoneConnection.cs      (one connection's read loop and outgoing queue)
├── tests/IcueConnect.Infrastructure.Tests/Server/
└── tools/IcueConnect.DevClient/
```

**You do:** run the app, allow it through Windows Firewall when asked, check the “Port in use” message, and send messages with DevClient. Claude writes the server, handlers, DevClient and tests.

**Steps**

1. In `Infrastructure`, add `<FrameworkReference Include="Microsoft.AspNetCore.App" />` to the project file. This gives you Kestrel without a separate web project.
2. Write `CertificateProvider` (Q7). On first run it creates a self-signed certificate (ECDSA P-256, valid 10 years) with `CertificateRequest`.
3. Make `CertificateProvider` keep the certificate in `%LocalAppData%\IcueConnect\` as a PFX protected with Windows DPAPI (`ProtectedData`, current user), so uninstalling removes it with everything else.
4. Make `CertificateProvider` compute `fp`: SHA-256 over the certificate's SubjectPublicKeyInfo bytes, written as base64url without padding (43 characters), so it goes into a URL and a TXT record unchanged. The phone pins this public-key hash, not the whole certificate: it then trusts only this PC, and renewing the certificate with the same key needs no re-pairing. `fp` goes in the QR code and the mDNS text (Phase 5).
5. Add the `fp` definition to the contract's `info.description`.
6. Add the fixture `protocol/fixtures/fp-sample.json` with a sample key and its `fp`, so both apps test the same calculation.
7. Write `LightingServer`, a hosted service registered in the host from Phase 2. It builds a small Kestrel web app with `WebApplication.CreateSlimBuilder()`, listens on all network interfaces at the configured port, turns on WebSockets, and maps one endpoint, `/control`. Handlers come from the main DI container, so there is still one container.
8. Serve `wss://` with the certificate from `CertificateProvider`. Check on the first run that Kestrel accepts it: on Windows a certificate whose private key exists only in memory can be rejected, so load it back from the PFX if needed (a known pitfall, not tested here).
9. If the port is already in use, show "Port in use" as a status instead of crashing.
10. When the port changes in Settings, stop and restart only this web app.
11. Accept connections only from private network addresses (10.x, 172.16 to 172.31.x, 192.168.x, 169.254.x, IPv6 link-local and unique-local) and refuse others with HTTP 403. A second guard in case the firewall is opened to every network.
12. Write `ConnectionThrottle`: after 5 failed `authenticate` or `pair` attempts from one address in a minute, refuse that address for a minute with HTTP 429, before the WebSocket opens (proposed).
13. Set `KeepAliveInterval` and `KeepAliveTimeout` to 15 seconds when accepting the WebSocket (`WebSocketAcceptContext`), so a phone that vanished is dropped within about 30 seconds. Without the timeout, ASP.NET Core never closes a silent connection.
14. Write `PhoneConnection`: one read loop and one outgoing queue per connection, so two replies never write at the same time.
15. Limit incoming messages to 4 KB.
16. Close the connection with code 4004 if the first message is not `authenticate` or `pair` within 5 seconds.
17. Allow only one phone connection at a time, counting authenticated connections only. A new authenticated connection from the paired phone replaces the old one, which closes with code 4003.
18. Allow at most 4 unauthenticated sockets at once (proposed). They do not count towards the one phone connection.
19. Define `IConnectionContext` in `Core`: phone name, whether the connection is authenticated, and a way to close it with a code. The `pair` and `authenticate` handlers use it.
20. Define `IMessageHandler<TRequest>` in `Core`. Each handler receives its request and an `IConnectionContext`.
21. Write `MessageDispatcher` in `Core`. It reads the envelope, finds the payload type in the registry, and gets the `IMessageHandler<TRequest>` for it from DI.
22. Make the dispatcher reply `unsupportedVersion` with `supportedVersions` when it does not support the message's `v`.
23. Make the dispatcher catch handler exceptions: log the exception and reply `internalError`. The connection stays open.
24. Register the handlers by scanning the assembly. Adding a message then means a payload record, a handler class and one registry line; the dispatcher is never edited.
25. Write `AuthenticateHandler`. An unknown token gets `unauthorized`, then the connection closes with code 4001.
26. Write one handler for each remaining phone message: `ListDevicesHandler`, `SetColorHandler`, `PulseHandler`, `ResetHandler` and `TestHandler`. `PairHandler` comes in Phase 5, because it needs `PairingService`.
27. Write `IClientNotifier` in `Core` and `ClientNotifier` in `Infrastructure`, so the PC can push `devicesChanged` and `testNotice` to the connected phone.
28. Check that no log line contains a token or a pairing code.
29. Add `tools/IcueConnect.DevClient`: a console app that references `Protocol` only, added to the solution, not shipped. It takes the QR text, pairs, lets you send `setColor`, `pulse`, `reset` and `test`, and prints replies and pushed messages. You first use it against the real app at the end of Phase 5, once pairing exists. The Android developer can use it to see what a correct phone does.
30. Write the integration tests in `Infrastructure.Tests`: start the server on a random port, connect with `ClientWebSocket` (checking the public-key hash the way the phone will), and check each message, a bad token, a timeout, an oversized message, a replaced connection, the failed-attempt throttle, and that unauthenticated sockets do not block the real phone. Use a fake `ILightingController`.
31. Run the app and allow it through Windows Firewall on **Private networks** when Windows asks. If you click Cancel, Windows creates block rules and the phone silently cannot connect; if the home network is set to Public, allowing Private does not help either. The README covers both fixes (Phase 7).

**Done when**

- [ ] Integration tests pass.
- [ ] Running the app starts the server on the configured port, and shows "Port in use" when another program holds that port.
- [ ] An unknown token is rejected with close code 4001 (integration test, using a pairing store seeded with a known token).
- [ ] A second connection with the same token replaces the first, which closes with 4003 (integration test).

## Phase 5: Discovery and QR pairing (about 1 to 2 days)

**Goal:** the phone finds the PC by itself, and pairs once by scanning a QR code.

**Before you start:** Phase 4 done; an mDNS browser app on your phone where you type the service type, such as "mDNS Discovery – bonsoir&avahi" (apps that list every service never show this one; spike notes (e)); a second computer with the .NET 10 SDK for the DevClient check.

**Packages:** `QRCoder` in `src/IcueConnect.App`; `Makaretu.Dns.Multicast.New` in Infrastructure only if the spike chose it.

**You will create:**

```
iCueConnect-API/
├── src/
│   ├── IcueConnect.Core/
│   │   ├── Messaging/Handlers/
│   │   │   └── PairHandler.cs
│   │   └── Pairing/
│   │       ├── IAddressProvider.cs
│   │       ├── PairingQrPayload.cs
│   │       └── PairingService.cs
│   ├── IcueConnect.Infrastructure/Discovery/
│   │   ├── MdnsAdvertiser.cs
│   │   └── NetworkAddressProvider.cs
│   └── IcueConnect.App/Pairing/
│       └── QrRenderer.cs
└── tests/IcueConnect.Core.Tests/Pairing/
```

**You do:** check the PC shows up in an mDNS browser app on your phone (also after sleep), and pair DevClient from another computer. Claude writes the code and tests.

**Steps**

1. Write `MdnsAdvertiser` in `Infrastructure` using the option the spike picked (`DnsServiceRegister` through `LibraryImport`, or `Makaretu.Dns.Multicast.New`). Advertise service type `_icueconnect._tcp` on the server port, with text fields `v=1`, `name=<PcName>`, `fp=<public-key hash>`. Use `Dns.GetHostName() + ".local"` as the host, so it matches Windows' own address record (spike notes (e)).
2. Use one fixed instance name, and deregister it once at startup before registering. If a copy left behind by a crash still holds the name, Windows renames the new one and the old one stays advertised (spike notes (e)).
3. Deregister on exit.
4. Advertise again after a network address change and after the PC wakes from sleep (`NetworkChange.NetworkAddressChanged` and `SystemEvents.PowerModeChanged`).
5. Write `PairingService` in `Core`. It creates a one-time pairing code (random, 16 bytes), kept in memory only, that expires after 5 minutes or after one use.
6. Make `PairingService` handle a valid `pair` message: create the token, save its hash (Phase 3, replacing any previous phone), close the old phone's connection with code 4002 `unpaired`, and return the token.
7. Write `PairHandler`. A `pair` message when no pairing window is open gets `unauthorized`. After a successful pair the connection is still unauthenticated: the phone then sends `authenticate` with the new token on the same connection.
8. Write the pairing flow in the contract's `info.description`: `pair`, then `authenticate` on the same connection.
9. Define `IAddressProvider` in `Core`.
10. Write `NetworkAddressProvider` in `Infrastructure`. It picks the PC's local IPv4 address: the address of the adapter that has the default gateway, in a private range, skipping VPN, WSL, Hyper-V and Docker adapters.
11. Write `PairingQrPayload` in `Core`. It builds the QR content, including the PC's local IPv4 address so pairing still works if mDNS is blocked:

    ```
    icueconnect://pair?h=<IPv4>&p=<port>&c=<code>&fp=<public-key hash>&n=<PcName, percent-encoded>
    ```
12. Describe the reconnect order in the contract: the phone stores the PC name, the public-key hash and the last known IP. To reconnect it tries the last known IP first (fast, and safe because the key pin refuses any other machine), then mDNS. If the PC's IP changes often, the README's troubleshooting section suggests a DHCP reservation in the router.
13. Write `QrRenderer` in `App`. It renders the QR as an image with `QRCoder` (used in Phase 6).
14. Print the QR text with `Debug.WriteLine` in Debug builds, until Phase 6 shows the QR window. It appears in Visual Studio's Output window, never in the log file.
15. Write the tests in `Core.Tests`: a code works once; an expired code fails; the QR string is built correctly, including a `PcName` with spaces; the address provider picks the right adapter from a fake list.

**Done when**

- [ ] An mDNS browser app on your phone shows `_icueconnect._tcp` with the right port, also after the PC wakes from sleep.
- [ ] A test client pairs using the QR values, and the same code fails a second time.
- [ ] DevClient on another computer on your network pairs from the QR text, sends setColor, and your lights change.
- [ ] Tests pass.

## Phase 6: WPF tray app (about 2 to 3 days)

**Goal:** the finished tray app, with every service wired together.

**Before you start:** Phases 2 to 5 done.

**Packages:** `H.NotifyIcon.Wpf`, `CommunityToolkit.Mvvm`, `Serilog.Extensions.Hosting` and `Serilog.Sinks.File` in `src/IcueConnect.App`; `NSubstitute` in `tests/IcueConnect.App.Tests`.

**You will create:**

```
iCueConnect-API/
├── src/
│   ├── IcueConnect.Core/Startup/
│   │   └── IStartupRegistrar.cs
│   ├── IcueConnect.Infrastructure/Startup/
│   │   └── StartupRegistrar.cs
│   └── IcueConnect.App/
│       ├── Tray/
│       │   └── TrayIcon.xaml
│       ├── ViewModels/             (one per window, plus TrayViewModel.cs)
│       ├── Views/
│       │   ├── PairedPhoneWindow.xaml
│       │   ├── PairingWindow.xaml
│       │   └── SettingsWindow.xaml
│       └── App.xaml.cs             (finished)
└── tests/IcueConnect.App.Tests/ViewModels/
```

**You do:** look at each window in Visual Studio’s XAML designer and adjust the layout there, then run the tray app and click every menu item, in light and dark mode, and reboot to test Start with Windows. Claude writes the windows, view models, wiring and tests.

**Steps**

1. Finish the Generic Host in `App.xaml.cs` (started in Phase 2): register every interface with its real class, plus the tray and window ViewModels. This stays the only place services are created (the composition root).
2. Set `ShutdownMode="OnExplicitShutdown"` in `App.xaml`.
3. Delete `MainWindow.xaml` and remove it as the startup window.
4. Allow only one running copy, with a named `Mutex`.
5. In the App project file, set `<AssemblyName>IcueConnect</AssemblyName>` and `<Product>iCueConnect</Product>`. The exe is then IcueConnect.exe, and the firewall prompt, Task Manager and the README show the same name.
6. Set \<ApplicationIcon>..\\..\\icon.ico\</ApplicationIcon> in the App project file, so the exe shows the iCueConnect icon.
7. Set `ThemeMode="System"` in `App.xaml` for the Fluent look with light and dark mode.
8. Add `<NoWarn>$(NoWarn);WPF0001</NoWarn>` to the App project only. `ThemeMode` is an experimental API in .NET 9 and 10 (warning WPF0001), and warnings are errors.
9. Add the tray icon with `H.NotifyIcon.Wpf`, with these menu items:
   - Status line (iCUE connected, iCUE not running, or SDK disabled in iCUE with a hint to turn on **iCUE SDK**; port in use; phone connected or not)
   - Pair a phone…
   - Paired phone…
   - Test (runs the light sequence and sends `testNotice` to the phone); with no phone connected, a tray notification says "Test ran. Open the app on your phone to see test messages."
   - Revert control
   - Settings…
   - Phone can't connect? (opens the README troubleshooting section)
   - Open log folder
   - Quit
10. Build the **Pairing** window and its ViewModel: QR code, a 5-minute countdown, closes when the phone pairs, and warns first if a phone is already paired. Each ViewModel uses `CommunityToolkit.Mvvm` (`[ObservableProperty]`, `[RelayCommand]`), with no logic in code-behind files.
11. Build the **Paired phone** window and its ViewModel: the phone's name, pairing date, and an Unpair button.
12. Build the **Settings** window and its ViewModel: port, PC name, Start with Windows.
13. Define `IStartupRegistrar` in `Core`, and write `StartupRegistrar` in `Infrastructure`: it writes or removes a value under `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`. The value is `Environment.ProcessPath`, which sits in Velopack's current folder and stays the same across updates.
14. At every startup, make the registry value match the `StartWithWindows` setting.
15. Show a tray notification when iCUE disconnects or a phone pairs.
16. Add logging: Serilog rolling files in `%LocalAppData%\IcueConnect\logs`, kept 7 days. Never log tokens or pairing codes.
17. Catch unhandled exceptions (`DispatcherUnhandledException`, `AppDomain.CurrentDomain.UnhandledException` and `TaskScheduler.UnobservedTaskException`), log them, and show a short message.
18. Write the ViewModel tests in `IcueConnect.App.Tests` with fake services (for example, Unpair calls `IPairingStore.Remove`).
19. Check the tray menu and every window in light and dark mode. Fluent styling is still in progress in .NET 10.

**Done when**

- [ ] Every menu item works.
- [ ] A second launch does not start a second copy.
- [ ] Start with Windows survives a reboot.
- [ ] Windows and menu look right in light and dark mode.
- [ ] ViewModel tests pass.

## Phase 7: Installer and release (about 1 to 2 days)

**Goal:** pushing a version tag produces an installer on GitHub Releases, and installed apps update themselves.

**Before you start:** Phase 6 done; a clean Windows PC or virtual machine for the install test (Windows Sandbox works on Windows Pro); the Android plan's Phase 7 ready to ship the same day.

**Packages:** `Velopack` in `src/IcueConnect.App`.

**You will create:**

```
iCueConnect-API/
├── .github/workflows/
│   └── release.yml
├── src/IcueConnect.App/
│   └── Program.cs                  (the new Main method)
└── README.md                       (rewritten)
```

**You do:** push the version tags, install from GitHub Releases on a clean Windows PC following the README, check the update and the uninstall. Claude writes the release workflow, the Velopack setup and the README.

**Steps**

1. Check that `ci.yml` (from Phase 0) is green on `v2`.
2. Add the `Velopack` package to `App` (Q5).
3. Change the build action of `App.xaml` from `ApplicationDefinition` to `Page`, so `App` can have its own `Main` method.
4. Add `Program.cs` with the `Main` method. It calls `VelopackApp.Build().Run()` first, then starts the WPF app.
5. Register `WithBeforeUninstallFastCallback` on `VelopackApp`, and remove the Start with Windows registry value there (`IStartupRegistrar`). Velopack's uninstall removes the install folder and shortcuts but not that value, which would otherwise point at a deleted file (not tested yet).
6. On startup, check for updates with `UpdateManager` and a `GithubSource` pointing at this repo. Ask before restarting.
7. Add `.github/workflows/release.yml`. A tag like `v2.0.0` triggers it. It reads the version from the tag, runs the tests (skipping `Category=Hardware`), publishes a self-contained win-x64 build, packs it with Velopack's `vpk` under the pack id `IcueConnect` (matching the data folder in Phase 3), and uploads it as a published GitHub release. `vpk download github` fetches the previous release so update packages stay small; the old Python releases have no Velopack files, so for v2.0.0 it finds nothing, and `continue-on-error` lets that one release go on. Without `--publish` the release would stay a draft. Replace `<Velopack version>` with the version in `Directory.Packages.props`. Add no code-signing steps (Q4).

   ```
   name: Release
   on:
     push:
       tags: ["v*"]
   permissions:
     contents: write
   jobs:
     release:
       runs-on: windows-latest
       steps:
         - uses: actions/checkout@v7
         - uses: actions/setup-dotnet@v6
           with:
             global-json-file: global.json
         - name: Version from tag
           shell: bash
           run: echo "VERSION=${GITHUB_REF_NAME#v}" >> "$GITHUB_ENV"
         - run: dotnet test -c Release --filter-not-trait "Category=Hardware"
         - run: dotnet publish src/IcueConnect.App -c Release -r win-x64 --self-contained -p:Version=${{ env.VERSION }} -o publish
         - run: dotnet tool install -g vpk --version <Velopack version>
         - run: vpk download github --repoUrl https://github.com/${{ github.repository }}
           continue-on-error: true # only for v2.0.0; delete this line after it
         - run: vpk pack -u IcueConnect -v ${{ env.VERSION }} -p publish -e IcueConnect.exe -i icon.ico
         - run: vpk upload github --repoUrl https://github.com/${{ github.repository }} --publish --tag ${{ github.ref_name }} --releaseName "iCueConnect ${{ env.VERSION }}" --token ${{ secrets.GITHUB_TOKEN }}
   ```
8. Rewrite `README.md` with these sections: requirements (iCUE with its SDK switch on), install, pairing, troubleshooting, and the log folder location.
9. Add the **Windows warnings** section near the top: on first install Windows may show "Windows protected your PC": click "More info" then "Run anyway". If Windows blocks the app with no "Run anyway" button, Smart App Control is on: open Windows Security, then App & browser control, then Smart App Control, and turn it off. You can turn it back on there later. Only do this if you trust the download.
10. Add the **Firewall** section: allow the firewall prompt on **Private networks**. If you clicked Cancel, Windows blocked the app: open Windows Security, then Firewall & network protection, then Allow an app through firewall, and tick IcueConnect for Private. If it still fails, delete the IcueConnect block rules under Inbound Rules in Windows Defender Firewall with Advanced Security.
11. Add the **Network type** section: your home network must be set to Private: Settings, then Network & internet, then your Wi-Fi or Ethernet connection, then Network profile type, then Private. On a Public network the phone cannot connect, even after allowing the firewall prompt.
12. Add the **Moving from the old app** section: the old Android app (`com.example.icuepyphone`) does not work with v2, so uninstall it and install the new Android app, released the same day as v2.0.0 (link to its repo). On the PC, quit the old app, then delete its folder (`%AppData%\iCueConnect-API`, which holds `data.json` with your Pusher keys) and its shortcut. The Pusher account is no longer needed.
13. Merge `v2` into `master`.
14. Tag `v2.0.0` and push the tag.
15. Publish the Android release in its own repo the same day.

**Done when**

- [ ] CI is green on `master`.
- [ ] Tag `v2.0.0` creates a GitHub release with the installer.
- [ ] On a clean Windows PC: install following the README (including the Windows warning steps), pair the phone, change colors.
- [ ] Tag `v2.0.1` and the installed app updates itself.
- [ ] Cancelling the firewall prompt, then following the README, gets the phone connected.
- [ ] Uninstalling leaves no Start with Windows entry behind.

## Risks

- **iCUE SDK v4 behaves differently than expected.** Mitigated by the Phase 0 spike and the RGB.NET fallback.
- **iCUE SDK licence (accepted, Q11).** Corsair's licence grants use of the SDK but does not mention redistributing the DLL, and we ship it without asking. Apps built on RGB.NET ship the same DLL, but that is common practice, not permission. If Corsair objects, the release could be taken down. Fallback: remove the DLL from the installer and have users download it themselves (README steps).
- **Unsigned installer (accepted, Q4).** Every user sees the SmartScreen warning, and users with Smart App Control on are blocked until they turn it off. Mitigated only by the README steps.
- **Router blocks mDNS, or the PC's IP changes.** Some networks block mDNS. The IP address in the QR code and the phone's last known IP are the fallback; a DHCP reservation fixes IP changes.
- **mDNS support.** The built-in Windows API needs Windows 10 version 1903 or later. The fallback library has had no release since Nov 2024. The Phase 0 spike checks both.
- **Firewall or network type blocks the phone.** A cancelled firewall prompt or a Public network profile stops connections with no error on the phone. Likely the most common support issue. Mitigated by README steps and the tray's troubleshooting link.
- **Fluent theme is experimental in WPF.** Some controls may look unfinished. Check every window in Phase 6.
- **AsyncAPI diff is lightly maintained.** The diff library behind `asyncapi diff` has had no release since Dec 2024. If it misses or misreports a change, the schema tests and PR review still catch drift; replace the step if it becomes unreliable.
- **No phone app to test with yet.** The Android app cannot connect until this app's Phases 4 and 5 exist (Android plan, "When to start each phase"). `DevClient` and the shared fixtures cover the gap until it exists.

## Sources

- [iCUE SDK releases](https://github.com/CorsairOfficial/cue-sdk/releases) and [docs](https://corsairofficial.github.io/cue-sdk)
- [RGB.NET.Devices.Corsair](https://www.nuget.org/packages/RGB.NET.Devices.Corsair) (fallback)
- [H.NotifyIcon.Wpf](https://www.nuget.org/packages/H.NotifyIcon.Wpf)
- [Makaretu.Dns.Multicast.New](https://www.nuget.org/packages/Makaretu.Dns.Multicast.New/)
- [AsyncAPI 3.1 specification](https://www.asyncapi.com/docs/reference/specification/v3.1.0), [request/reply over WebSocket](https://www.asyncapi.com/docs/tutorials/websocket/websocket-request-reply), [AsyncAPI CLI usage](https://www.asyncapi.com/docs/tools/cli/usage) and [diff releases](https://github.com/asyncapi/diff/releases)
- [JsonSchema.Net](https://www.nuget.org/packages/JsonSchema.Net)
- [AsyncAPI Preview for VS Code](https://github.com/asyncapi/vs-asyncapi-preview)
- [Velopack docs](https://docs.velopack.io/) and [what Velopack removes on uninstall](https://docs.velopack.io/integrating/uninstalling)
- [xUnit v3 with the .NET 10 SDK (global.json)](https://xunit.net/releases/v3/3.2.0-pre.10)
- [WPF ThemeMode (experimental)](https://learn.microsoft.com/dotnet/api/system.windows.window.thememode)
- [`dotnet new sln` creates .slnx in .NET 10](https://learn.microsoft.com/en-us/dotnet/core/compatibility/sdk/10.0/dotnet-new-sln-slnx-default)
- [Smart App Control FAQ](https://support.microsoft.com/kb/5008908)
- [DnsServiceRegister (Windows DNS-SD)](https://learn.microsoft.com/en-us/windows/win32/api/Windns/nf-windns-dnsserviceregister)
- [Windows Firewall rules and prompts](https://learn.microsoft.com/windows/security/operating-system-security/network-security/windows-firewall/rules)
- [NuGet audit warnings with TreatWarningsAsErrors](https://learn.microsoft.com/nuget/reference/errors-and-warnings/nu1901-nu1904)
- [SmartScreen reputation](https://learn.microsoft.com/windows/apps/package-and-deploy/smartscreen-reputation)
- [iCueConnect v2 Android App Build Guide](https://claude.ai/artifact/X1UutsEkAs9AS2M5js1Ko3), [iCueConnect v2 Architecture](https://claude.ai/artifact/ULqUKvUDkzxzw5wEFCCyeM) and [iCueConnect v2 Google Developer Signup](https://claude.ai/artifact/PTfywu6HW6nbpuUTK1Tb9o) (`linked from docs/plans/README.md`)
- [Claude Code extension for VS Code](https://code.claude.com/docs/en/vs-code)
- [Visual Studio: add project references](https://learn.microsoft.com/visualstudio/ide/how-to-add-or-remove-references-by-using-the-reference-manager?view=visualstudio#add-a-reference)
