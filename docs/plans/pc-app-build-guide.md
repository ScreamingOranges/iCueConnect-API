# iCueConnect v2 PC App Build Guide

Dec 15, 2026 · @Daniel Ksel

## How to use this plan

Build the new PC app in 8 phases (0 to 7), in order, one at a time. Each phase has a **Goal**, numbered **Steps**, and a **Done when** checklist. Do not start the next phase until every Done when item is ticked. Each phase ends with a pull request (see How we work).

The Python app is replaced completely. Nothing from it is reused except the icon.

The Android app lives in a separate repo and has its own [Android App Build Guide](https://claude.ai/artifact/X1UutsEkAs9AS2M5js1Ko3). This plan covers the PC app and the protocol contract that both apps follow (Q10).

**Assumed:** you can open a terminal, run the commands shown, and commit and push with Git. Nothing else is assumed. Run commands from the repo's root folder unless a step says otherwise.

**Each phase starts with:** Before you start (what must exist first), Packages (NuGet packages to add), You will create (the files the phase adds) and You do (the work that is yours, not Claude’s). Paths are relative to the repo root. A class goes in the named project, in a folder named after its area, with a matching namespace: for example `src/IcueConnect.Core/Lighting/EffectRunner.cs`, namespace `IcueConnect.Core.Lighting`. Add a package with `dotnet add <project folder> package <name>`; its version goes into `Directory.Packages.props` automatically (Phase 0).

**Each phase, in this order:**

1. Create the phase branch (How we work).
2. Do the work listed under **You do** in the phase yourself. It needs a window, a device or an account.
3. In VS Code, open the Claude panel, switch to plan mode, and send the prompt below. Claude reads the phase from `docs/plans/pc-app-build-guide.md` in the repo.
4. Read Claude’s plan, approve it, then review each change it makes. Undo a bad change with its checkpoint.
5. Build and run the tests (Test Explorer, or `dotnet test -c Release`), tick every Done when item, then commit and open the pull request.
6. Run `/code-review` in the Claude panel on the phase branch. Fix or answer each finding, then squash-merge once CI is green (How we work, Review).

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

- [x] Q1. v1 features: same as today only, with one change: where the notification colour comes from (Q9). *Decided.*
- [x] Q2. One phone at a time. Pairing a new phone replaces the old one. *Decided.*
- [x] Q3. Rewrite inside the existing repo, Python kept on a `legacy-python` tag. *Decided.*
- [x] Q4. Code signing: none. The app and installer ship unsigned and will not be signed later. Windows shows "Windows protected your PC" (SmartScreen) on first install, so users click "More info" then "Run anyway", as they do today. On Windows 11 PCs with Smart App Control turned on, Windows blocks unsigned apps with no "Run anyway" button, so those users must turn Smart App Control off first. The README explains both (Phase 7). *Decided.*
- [x] Q5. Installer. Instead of users copying an exe into a folder by hand (today's README steps), they run one setup file. It installs for the current user without admin rights, adds a Start menu entry, and later updates itself when you publish a new GitHub release. *Decided: yes, using Velopack.*
- [x] Q6. Visual Studio 2026 Community, plus VS Code. *Decided.*
- [x] Q7. Encrypt traffic on the home network (secure WebSocket with a certificate the phone trusts through the QR code). *Decided: yes. About 2 days across both apps; the PC part is in Phase 4.*
- [x] Q8. After a pulse, the lights return to the colour set before it (or to iCUE if no colour was set). *Decided.*
- [x] Q9. Android takes the colour from the notification itself (icon or accent colour) instead of looking up other apps. This is the one deliberate change to "same as today". *Decided.*
- [x] Q10. Android app: separate repo. This plan covers the PC app only; the protocol contract (`protocol/`) lives in this repo. *Decided.*
- [x] Q11. Ship Corsair's SDK DLL (`iCUESDK.x64_2019.dll`) inside the installer without asking Corsair first. Corsair's licence grants use of the SDK but does not mention redistribution, so this is an accepted risk. *Decided.*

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

- Set a solid colour on all devices or one device.
- Pulse a colour (used for phone notifications), then return to the previous colour (Q8).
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
| Protocol contract | AsyncAPI 3.0 with JSON Schema payloads, checked by the AsyncAPI CLI and `JsonSchema.Net` | The OpenAPI equivalent for WebSocket messages. CI in both repos tests the apps against it. |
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
| Interface segregation | Small interfaces. Listing devices (`IDeviceCatalog`) is separate from setting colours (`ILightingController`). |
| Dependency inversion | `Core` defines interfaces; `Infrastructure` implements them; `App` connects them with DI. No `new` of services outside startup. |

## How we work

The same rules apply in the API and Android repos.

| Area | Rule |
| --- | --- |
| Branches | `master` is the released app and changes only at release (Phase 7). All new work goes on `v2`. Each phase gets its own branch off `v2` (such as `phase-2-lighting`) and is squash-merged back by PR once its Done when list is ticked and its code review is done. Phase 0 commits to `v2` directly. |
| Branch protection | `master` and `v2` only change through a PR with green CI. Set up in Phase 0 step 14. |
| Commits and PRs | Use [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/): `<type>: <summary>`, lowercase and imperative, such as `feat: add pulse effect`. Types: `feat`, `fix`, `refactor`, `test`, `docs`, `ci`, `build`, `chore`. Keep commits small. The PR title becomes the squashed commit and a line in the release notes, so name what the phase delivers. |
| Versions | Semantic versioning. Both apps start at 2.0.0, then version separately. The Git tag `vX.Y.Z` sets the release version. The protocol has its own version (`v` in every message), raised only for breaking changes. |
| Protocol changes | Change `protocol/` (contract, schemas, fixtures) first, in its own PR. CI flags breaking changes, which must raise `v`. After merging, tag it `protocol-X.Y` and sync the Android repo to that tag (Phase 1). |
| Dependencies | Dependabot opens weekly update PRs for NuGet packages and GitHub Actions. Security alerts and secret scanning are on (Phase 0 step 14). |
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

**You do:** the installs, the Git tag and branch, creating the solution, projects and references in Visual Studio, setting up both editors, running the iCUE spike on your PC and writing down what you see, and the GitHub settings in the last step. Claude writes the config files, CLAUDE.md, CI files and the spike code.

**Steps**

1. Install on your PC:
   - .NET 10 SDK from dot.net.
   - Visual Studio 2026 Community with the workloads **.NET desktop development** and **ASP.NET and web development**.
   - VS Code with three extensions: Claude Code (publisher Anthropic), C# Dev Kit, and AsyncAPI Preview (publisher AsyncAPI, shows the protocol contract as a readable page from Phase 1 on). See Tools and Claude for how the two editors split the work. Git, and iCUE with **iCUE SDK** turned on in iCUE settings (the other switch, Game SDK, is not needed).
2. Keep the old Python code reachable: on `master`, run `git tag legacy-python` then `git push origin legacy-python` (Q3).
3. Create a branch `v2`. Delete everything except `LICENSE`, `icon.ico`, `icon.png` and `.git`. That includes the old `.gitignore`: it ignores `*.json`, which would hide `global.json` and the protocol fixtures from Git. Add `docs/plans/README.md` with links to the four plan pages, and this guide as `docs/plans/pc-app-build-guide.md`. Add `.claude/` with a `settings.json` and the folders Claude Code reads (`agents/`, `agent-memory/`, `commands/`, `hooks/`, `output-styles/`, `rules/`, `skills/`, `workflows/`), each holding a `.gitkeep` so Git keeps it while empty. The guide file in the repo is the source of truth; its page is a copy.
4. Add `global.json` in the repo root. Use the newest 10.0 version that `dotnet --list-sdks` shows if it is newer than 10.0.100. Do not use `dotnet --version`: with a newer SDK installed (such as .NET 11), it prints that one instead:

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
5. Create the solution and projects in Visual Studio:
   - In a terminal in the repo folder, run `dotnet new install xunit.v3.templates` (adds the xUnit v3 test template to Visual Studio), then `dotnet new sln -n IcueConnect`. This puts `IcueConnect.slnx` in the repo root. Visual Studio’s own Blank Solution would put it one folder too deep.
   - Open `IcueConnect.slnx` in Visual Studio. In Solution Explorer, right-click the solution > Add > New Solution Folder, twice: `src` and `tests`.
   - Right-click `src` > Add > New Project > **Class Library** (C#). Name `IcueConnect.Protocol`, location `<repo>\src`, framework **.NET 10**. Repeat for `IcueConnect.Core` and `IcueConnect.Infrastructure`. Then add a **WPF Application** named `IcueConnect.App` the same way. Check the Location box every time: Visual Studio fills in the repo root, not the solution folder you right-clicked.
   - Right-click `tests` > Add > New Project, search “xunit”, pick **xUnit.net v3 Test Project** (C#; not the plain “xUnit Test Project”, which is xUnit v2), location `<repo>\tests`. On the next page choose **Microsoft.Testing.Platform v2** as the test runner (it matches `global.json`) and **Microsoft.Testing.Platform command line** for `dotnet run`, and leave **Build for native AOT** unticked (NSubstitute and WPF do not support it). Do this four times: `IcueConnect.Protocol.Tests`, `IcueConnect.Core.Tests`, `IcueConnect.Infrastructure.Tests`, `IcueConnect.App.Tests`.
   - Delete every `Class1.cs` and the template’s sample test file. On disk, each project must sit one level down: `src\<name>` or `tests\<name>`.
   - Back in the terminal, run `dotnet new gitignore` and `dotnet new editorconfig`. Then add `.claude/settings.local.json` and `CLAUDE.local.md` at the end of `.gitignore`: they hold each person's own Claude settings and notes, which can contain secrets (environment values, or approved commands saved with their arguments).

   `.slnx` is the new solution format, and Visual Studio 2026 opens it. Do not point anything at a `.sln` file, CI included. If the xUnit v3 template is missing from the list, restart Visual Studio.
6. Set up both editors (see Tools and Claude for how they split the work):
   - Open `IcueConnect.slnx` in Visual Studio and the repo folder in VS Code (File > Open Folder). Click the Claude icon at the top right of any open file in VS Code and sign in.
   - In Visual Studio, open Tools > Options > All Settings > Environment > Documents and turn on automatic reload of files changed outside Visual Studio. Claude’s edits then appear without a prompt.
   - From now on, save everything in Visual Studio (Ctrl+Shift+S) before you ask Claude to change files. If both editors change the same file, the last save wins.
7. Add the project references in Visual Studio (they follow the "May reference" column above). For each project, right-click its Dependencies node > Add Project Reference, tick the projects below, then OK:
   - `IcueConnect.Core`: Protocol
   - `IcueConnect.Infrastructure`: Core, Protocol
   - `IcueConnect.App`: Infrastructure, Core, Protocol
   - Each test project: the project it tests (for example `IcueConnect.Core.Tests`: Core)
8. Add `Directory.Build.props` in the repo root. It applies to every project:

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

   Also add `tests/Directory.Build.props`. It applies only to the test projects, and lets `dotnet test` pass while a test project has no tests yet (otherwise it fails with exit code 8, “Zero tests ran”):

   ```xml
   <Project>
     <Import Project="$([MSBuild]::GetPathOfFileAbove('Directory.Build.props', '$(MSBuildThisFileDirectory)../'))" />
     <PropertyGroup>
       <TestingPlatformCommandLineArguments>$(TestingPlatformCommandLineArguments) --ignore-exit-code 8</TestingPlatformCommandLineArguments>
     </PropertyGroup>
   </Project>
   ```
9. Add `Directory.Packages.props` in the repo root. All package versions then live in this one file:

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

   The test project templates put a `Version` on each package in their `.csproj` file. Move each one into this file as a `PackageVersion` line and delete the `Version` attribute, otherwise NuGet reports error NU1008.
10. Set the target framework in each project file's \<TargetFramework> line: `net10.0` for Protocol, Core and their tests; `net10.0-windows` for Infrastructure, App and their tests (including `App.Tests`).
11. Add `CLAUDE.md` in the repo root. Claude reads it at the start of every conversation, so the project rules never need repeating:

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
12. Add `.github/workflows/ci.yml`: on pull requests into `master` or `v2` and on pushes to those branches (merges, and this phase's direct commits to `v2`), on `windows-latest`, run `actions/setup-dotnet` with `global-json-file: global.json`, then `dotnet build -c Release` and `dotnet test -c Release`. CI has no iCUE, so tests that need iCUE or real hardware carry the trait `Category=Hardware` and CI skips them (`dotnet test -c Release --filter-not-trait "Category=Hardware"`). Run them locally before merging each phase PR. Both files are below; dependabot.yml keeps packages and actions up to date. Mark hardware tests with \[Trait("Category", "Hardware")\].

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
13. **iCUE spike.** Download iCUE SDK v4 from the [CorsairOfficial/cue-sdk releases](https://github.com/CorsairOfficial/cue-sdk/releases). In a throwaway console app kept outside the solution (dotnet new console -o ..\\icue-spike creates one next to the repo folder), find out the following and write the answers in `docs/spike-notes.md`:
    - **a.** Call `CorsairConnect`, `CorsairGetDevices`, `CorsairGetLedPositions` and `CorsairSetLedColors`. Confirm your own devices light up, and note which fields the SDK gives for each device (id, name, type, LED count).
    - **b.** Request exclusive control, set a colour, then release control. Does the colour clear? Then turn **iCUE SDK** off in iCUE settings and note the error (iCUE 5 has no separate exclusive-control setting).
    - **c.** Note what the session-state callback reports with iCUE closed and with the SDK switched off in iCUE.
    - **d.** Close and reopen iCUE while connected. Does the SDK reconnect by itself, and are the devices listed again?
    - **e.** From a net10 console app, advertise `_icueconnect._tcp` with Windows' built-in `DnsServiceRegister` (in `dnsapi.dll`, called with `LibraryImport`) and confirm an mDNS browser app on your phone sees it, including the text fields. If that fails, try `Makaretu.Dns.Multicast.New`.

    If (a) fails, switch to the `RGB.NET.Devices.Corsair` package (it wraps SDK v4 but expects the same DLL to be shipped with your app) and keep the rest of this plan the same. If both options in (e) fail, find another mDNS library before going on.
14. Commit and push the `v2` branch. Wait until CI finishes (the Actions tab on GitHub): GitHub can only require a check that has already run once. Then, in the repo on GitHub:
    - **Protect `master` and `v2`.** Open Settings > Branches > Add classic branch protection rule and enter `master` as the branch name pattern. Tick **Require a pull request before merging**, then untick **Require approvals**: you can't approve your own pull request, so leaving it ticked blocks every merge. Tick **Require status checks to pass before merging** and add the check named `build`. Tick **Do not allow bypassing the above settings**, or the rule doesn't apply to you as the repo owner. Save, then add the same rule for `v2`.
    - **Turn on security alerts.** Open Settings > Advanced Security and turn on Dependabot alerts, and Push protection if it is listed. Public repos get secret scanning automatically, so it may have no switch.
    - **Delete merged branches.** Open Settings > General, scroll to Pull Requests and tick **Automatically delete head branches**, so each branch is deleted when its PR merges.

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
├── .github/workflows/
│   └── ci.yml                      (two new steps)
├── protocol/
│   ├── fixtures/
│   │   └── <message>.json          (one per message)
│   ├── schemas/
│   │   ├── envelope.json
│   │   ├── result.json
│   │   └── <payload>.json          (one per payload)
│   └── asyncapi.yaml
├── src/IcueConnect.Protocol/
│   ├── Payloads/                   (one record per payload)
│   ├── CloseCodes.cs
│   ├── Envelope.cs
│   ├── ErrorCodes.cs
│   ├── MessageRegistry.cs
│   ├── ProtocolJsonContext.cs
│   └── ResultMessage.cs
└── tests/IcueConnect.Protocol.Tests/
    ├── FixtureTests.cs
    └── SchemaTests.cs
```

**You do:** read the finished contract and check it matches what the app should do (open `asyncapi.yaml` in VS Code and run **AsyncAPI: Preview Document** from the Command Palette to read it as a page). After the PR merges, push the tag `protocol-1.0` (step 13). Claude writes the contract, schemas, fixtures, types, tests and CI steps.

**Steps**

1. Write the contract in `protocol/asyncapi.yaml` using AsyncAPI 3.0: one server (the PC, protocol `wss`), one channel (`/ws`), one message per type and one operation per message. Each phone request is an operation with a `reply` that points at the `result` message (AsyncAPI's request/reply pattern). Each message's payload is a `$ref` to a file in `protocol/schemas/`, written in JSON Schema draft-07: AsyncAPI's default schema format builds on draft-07, so both apps can check JSON with ordinary JSON Schema libraries. Rules a schema cannot express go in the `description` fields, which take markdown: envelope, rules, pairing flow, close codes, `fp` (Phase 4) and versioning in `info.description`, the rest on each message. Every message uses one envelope (`envelope.json`):

   ```json
   { "v": 1, "id": "<uuid>", "type": "setColor", "payload": { } }
   ```

   Every request gets exactly one reply with the same `id` (`result.json`):

   ```json
   { "v": 1, "id": "<same uuid>", "type": "result", "ok": true, "error": null, "payload": { } }
   ```

   On failure, `ok` is `false` and `error` is `{ "code": "<error code>", "message": "<short text>" }`, plus `supportedVersions` for `unsupportedVersion` (step 4). Messages the PC sends unprompted (`devicesChanged`, `testNotice`) get a new `id` and need no reply.
2. Define these messages, each with its own payload schema:

   | Type | Sent by | Payload | Reply payload |
   | --- | --- | --- | --- |
   | `pair` | Phone, first time only | `code`, `phoneName` | `token` |
   | `hello` | Phone, every connection | `token`, `phoneName`, `appVersion` | `pcName`, `protocolVersion` |
   | `listDevices` | Phone | none | `devices`: list of `{ id, name, type, ledCount }` |
   | `setColor` | Phone | `target` (`"all"` or a device `id`), `rgb` `[r,g,b]` | none |
   | `pulse` | Phone | `rgb`, `durationMs` | none |
   | `reset` | Phone | none | none |
   | `test` | Phone | none | none |
   | `devicesChanged` | PC, unprompted | `devices`: same list as the `listDevices` reply | no reply |
   | `testNotice` | PC, unprompted | `message` | no reply |

   The tray **Test** item runs the light sequence and sends `testNotice`, which the phone shows as a message. A `test` from the phone runs the same sequence. The phone only connects while its app is open or while it sends a notification pulse (Android plan, A11). If no phone is connected, the PC drops the `testNotice` and the tray says so (Phase 6).
3. Put limits and encodings in the schemas (`minimum`, `maximum`, `minLength`, `pattern`) and the other rules in descriptions:
   - **Limits (proposed, adjust after trying it):** each `rgb` value is 0 to 255; `durationMs` is 100 to 10 000. `durationMs` is the whole pulse, fading up then down; the phone sends 2000 for notifications, like the old app (1 second up, 1 second down). Anything outside gets `badRequest`.
   - Encodings: the pairing code is 16 random bytes and the token 32 random bytes, both written as base64url without padding (22 and 43 characters), the same encoding as fp (Phase 4). rgb is an array of three integers.
   - **Reply timing:** a reply to `setColor`, `pulse`, `reset` or `test` means the PC accepted the effect, not that it finished. A newer effect replaces the running one, and the replaced request still gets `ok: true`.
   - **After a pulse** the lights return to the colour set before it (Q8). If no colour was set, control goes back to iCUE.
   - **Compatibility:** unknown fields are ignored, so no schema sets `additionalProperties: false`. Adding an optional field keeps `v` at 1. Removing or renaming a field means `v` 2.
4. List the error codes as an `enum` in `result.json`, each described: `unauthorized`, `badRequest`, `unknownType`, `deviceNotFound`, `icueUnavailable` (iCUE not running), `icueSdkDisabled` (iCUE running but SDK access is switched off), `exclusiveControlDenied` (exclusive control is off in iCUE), `unsupportedVersion` (the PC does not support the message's `v`; the error then also carries `supportedVersions`, for example `[1]`, so the phone can tell the user which app to update), `internalError` (an unexpected error on the PC; it is logged and the connection stays open). Adjust `icueUnavailable`, `icueSdkDisabled` and `exclusiveControlDenied` to match the spike.
5. List the WebSocket close codes the PC uses in `info.description`, so the phone can tell why it was disconnected:

   | Code | Name | Phone should |
   | --- | --- | --- |
   | 4001 | `unauthorized` | Delete its token and ask to pair again. |
   | 4002 | `unpaired` | Delete its token and ask to pair again (the PC unpaired it, or a new phone paired). |
   | 4003 | `replaced` | Keep its token. A newer connection from the same phone took over. |
   | 4004 | `handshakeTimeout` | Reconnect. The first message did not arrive in time. |

   Any other close or a dropped connection: reconnect with a growing delay.

   A throttled address (Phase 4) is refused with HTTP 429 before the WebSocket opens; the phone treats it as a failed connection. Errors and close codes during a pair attempt only end that attempt: the phone keeps any PC it already has paired.
6. Device `id` is the iCUE device ID string. Never use list positions (the old "index 0 = all devices" scheme is gone).
7. Notes for the Android repo, in the contract's descriptions: keep the token in Android Keystore-backed storage, and pin the certificate's public-key hash from the QR code (Phase 4). The Android plan follows this contract; change both plans together.
8. In `IcueConnect.Protocol`, create one C# `record` per payload and parse in two steps: first read `v`, `id` and `type`, so any error can echo the `id`; then read `payload` into the record that a registry maps from `type`. Do not use `[JsonPolymorphic]`: an unknown `type` would fail before the `id` is known. Add a `JsonSerializerContext` for source generation.
9. Keep this project free of network code. That keeps the messages reusable over a future remote relay.
10. Write one golden JSON file per message in `protocol/fixtures/`. Both repos run their tests against the same files.
11. Tests in `IcueConnect.Protocol.Tests`:
    - `FixtureTests`: every fixture reads and writes back identically; an unknown `type` gives `unknownType` with the request's `id`; a missing field gives `badRequest`; out-of-range values give `badRequest`; an unsupported `v` gives `unsupportedVersion` with `supportedVersions`.
    - `SchemaTests` (with `JsonSchema.Net`): every fixture passes its schema, and every record written from a fixture passes it too. The C# types then cannot drift from the contract.
12. Add two steps to `.github/workflows/ci.yml`, after the build. Pin the AsyncAPI CLI to the version `npm view @asyncapi/cli version` prints:

    ```
          - run: npx --yes @asyncapi/cli@<AsyncAPI CLI version> validate protocol/asyncapi.yaml
          - name: Breaking contract changes
            if: github.event_name == 'pull_request'
            shell: bash
            run: |
              git fetch --depth=1 origin ${{ github.base_ref }}
              git worktree add ../base FETCH_HEAD
              if [ -f ../base/protocol/asyncapi.yaml ]; then
                npx --yes @asyncapi/cli@<AsyncAPI CLI version> diff ../base/protocol/asyncapi.yaml protocol/asyncapi.yaml --type breaking
              fi
    ```

    `validate` fails the job when the contract is invalid. `diff` lists changes that would break the other app; a breaking change must raise `v`. The CLI docs do not say whether `diff` fails the job on a breaking change, so check it once: in a test PR, rename a field. If the step stays green, make it fail when the breaking-change output is not empty.
13. After the PR merges into `v2`, tag the merge commit `protocol-1.0` and push the tag. The Android repo copies `protocol/` from that tag with its sync script (Android plan, Phase 1). Each later contract change gets a new tag: raise the second number for a compatible change (`protocol-1.1`) and the first together with `v` (`protocol-2.0`). These tags do not start with `v`, so they never start a release (Phase 7). The Android repo's weekly check fails when a newer tag exists, as a reminder to sync.

**Done when**

- [ ] `protocol/asyncapi.yaml` passes `asyncapi validate`, and you have reviewed it.
- [ ] Every message in the table has a record, a schema, a fixture, and passing fixture and schema tests.
- [ ] CI runs both contract steps, and the breaking-change step fails on a renamed field.
- [ ] The tag `protocol-1.0` is pushed.

## Phase 2: iCUE lighting core (about 1.5 to 2.5 days)

**Goal:** list devices and change colours through interfaces, using one long-lived iCUE connection.

**Before you start:** Phase 1 done; iCUE running with Enable SDK turned on.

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

1. Start from `docs/spike-notes.md`. Turn the spike code into the classes below, then delete the throwaway app.
2. In `Core`, define small interfaces:
   - `IDeviceCatalog`: get the device list; raise an event when it changes.
   - `ILightingController`: set colours for all or one device; request and release control.
   - `IEffect`: one method, `RunAsync(ILightingController, CancellationToken)`.
3. In Core, write the effects, each its own class. SolidColorEffect sets one colour. PulseEffect keeps the old app's curve: brightness = 1 − (t − 1)², with t going from 0 to 2 over durationMs, one frame every 25 ms. TestEffect repeats the old tray Test: a 600 ms white pulse, all LEDs off, the LEDs turn red one by one (10 ms apart), another white pulse, then off. LightingState remembers the last solid colour per device: setColor for "all" replaces every entry, and reset clears it.
4. In `Core`, write `EffectRunner`. It holds a queue (`System.Threading.Channels`) with room for one item (the latest wins) and one worker. A new effect cancels the running one, so fast colour-picker drags never pile up. When a pulse or the test sequence ends, the runner re-applies `LightingState`; if there is none, it releases control to iCUE (Q8).
5. In `Infrastructure`, split the SDK code into three classes:
   - `IcueNative`: only the `[LibraryImport]` declarations for the SDK functions. The project needs `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>`, and the methods are `partial`. Receive the session-state callback in a static method marked `[UnmanagedCallersOnly]`.
   - `IcueSession`: connects once at startup and watches the session state. The SDK retries by itself, so confirm in the spike what happens when iCUE restarts. When the state returns to connected, list the devices again, ask for control again and re-apply `LightingState`. Report "iCUE not running" and "SDK disabled in iCUE" as separate statuses.
   - `IcueLightingController`: implements `IDeviceCatalog` and `ILightingController` using the session. It maps SDK errors to the protocol error codes.
6. Copy `iCUESDK.x64_2019.dll` into `Infrastructure/native/` and set it to copy to the output folder.
7. **Licence (Q11):** ship the DLL in the installer, unmodified, with Corsair's licence text kept alongside it. If Corsair ever objects, remove the DLL from the installer and tell users in the README where to download it and where to place it.
8. Start the composition root now, so you can try the lighting on real hardware. In `src/IcueConnect.App/App.xaml.cs`, override `OnStartup` to build a Generic Host (`Host.CreateApplicationBuilder()`), register `IcueSession`, `IcueLightingController` (as both `IDeviceCatalog` and `ILightingController`) and `EffectRunner` as singletons, register `EffectRunner` as a hosted service too (it runs the worker loop), and start the host. Stop it in `OnExit`. Add temporary buttons to `MainWindow` (Red, Pulse, Test, Reset) that queue those effects. Each later phase registers its new services here; Phase 6 finishes this file and deletes `MainWindow`.
9. Tests in `Core.Tests` with a fake controller (NSubstitute): pulse brightness curve is correct, a new effect cancels the old one, the queue keeps only the latest request, a pulse restores the previous colours, reset clears LightingState and releases control.

**Done when**

- [ ] Solid, pulse, test and reset work on your hardware (a temporary debug button or console call is fine).
- [ ] Closing and reopening iCUE reconnects without restarting the app, and the last colour is applied again.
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

Register both stores in the host.

**You do:** restart the app and check settings and pairings are still there. Claude writes the code and tests.

**Steps**

1. In `Core`, define:
   - `AppSettings` record: `Port` (default 48231), `PcName` (default: Windows computer name), `StartWithWindows`.
   - `ISettingsStore`: load and save `AppSettings`.
   - `IPairingStore`: save, get or remove the one paired phone; check a token. Saving a new phone replaces the old one.
2. In `Infrastructure`, save both as JSON in `%LocalAppData%\IcueConnect\` (`settings.json`, `pairings.json`). Never next to the exe, as the old app did. Each file starts with a `version` number so the format can change later. The installer (Phase 7) uses the same folder name, and uninstalling deletes that whole folder. So settings, pairings, logs and the certificate (Phase 4) go away with the app, and a reinstalled app needs a new pairing. Keep everything the app writes in this one folder, outside `current\`.
3. Each phone gets a random 32-byte token when it pairs. Store only its SHA-256 hash, plus phone name and pairing date. Check tokens with `CryptographicOperations.FixedTimeEquals`.
4. Write files safely: write to a temp file, then replace the real file. A crash never leaves a half-written file. Use one lock around file access. If a file cannot be read, rename it to `.bad`, log a warning and start with defaults (for `pairings.json` that means unpaired).
5. Tests in `Infrastructure.Tests` using a temp folder: save then load returns the same data; a wrong token fails; a removed phone fails; pairing a second phone makes the first phone's token fail; a corrupt file is renamed and the defaults load.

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
2. Write `LightingServer`, a hosted service registered in the host from Phase 2. It builds a small Kestrel web app with `WebApplication.CreateSlimBuilder()`, listens on all network interfaces at the configured port with the certificate from the next step, turns on WebSockets, and maps one endpoint, `/ws`. Handlers come from the main DI container, so there is still one container. If the port is already in use, show "Port in use" as a status instead of crashing. Changing the port in Settings stops and restarts only this web app.
3. Encryption (Q7): on first run, create a self-signed certificate (ECDSA P-256, valid 10 years) with `CertificateRequest`. Keep it in `%LocalAppData%\IcueConnect\` as a PFX protected with Windows DPAPI (`ProtectedData`, current user), so uninstalling removes it with everything else. Serve `wss://`. Check on the first run that Kestrel accepts the certificate: on Windows a certificate whose private key exists only in memory can be rejected, so load it back from the PFX if needed (a known pitfall, not tested here). The phone pins the SHA-256 hash of the certificate's public key, not of the whole certificate. That hash is the `fp` value in the QR code and the mDNS text (Phase 5). Compute it as SHA-256 over the certificate's SubjectPublicKeyInfo bytes, written as base64url without padding (43 characters), so it goes into a URL and a TXT record unchanged. Put this definition in the contract's `info.description`, with a fixture (`fp-sample.json`) holding a sample key and its `fp`, so both apps test the same calculation. The phone then trusts only this PC, and renewing the certificate with the same key needs no re-pairing.
4. Connection rules:
   - The first message must be `hello` or `pair` within 5 seconds, or the connection closes with code 4004.
   - `hello` with an unknown token gets `unauthorized`, then the connection closes with code 4001.
   - Only one phone connection at a time, counting authenticated connections only. A new authenticated connection from the paired phone replaces the old one, which closes with code 4003. Unauthenticated sockets do not count, but allow at most 4 at once (proposed).
   - Throttle failures: after 5 failed `hello` or `pair` attempts from one address in a minute, refuse that address for a minute with HTTP 429, before the WebSocket opens (proposed).
   - Max incoming message size 4 KB. Set `KeepAliveInterval` and `KeepAliveTimeout` to 15 seconds when accepting the WebSocket (`WebSocketAcceptContext`), so a phone that vanished is dropped within about 30 seconds. Without the timeout, ASP.NET Core never closes a silent connection.
   - Accept connections only from private network addresses (10.x, 172.16 to 172.31.x, 192.168.x, 169.254.x, IPv6 link-local and unique-local) and refuse others with HTTP 403. A second guard in case the firewall is opened to every network.
   - Never write tokens or pairing codes to the log.
5. Write `MessageDispatcher` in `Core`. It reads the envelope, replies `unsupportedVersion` with `supportedVersions` if it does not support the message's `v`, finds the payload type in the registry, and gets the `IMessageHandler<TRequest>` for it from DI. Each handler also receives an `IConnectionContext` (defined in `Core`: phone name, whether the connection is authenticated, a way to close it with a code), which the `pair` and `hello` handlers use. One handler class per message (`SetColorHandler`, `PulseHandler`, and so on). PairHandler comes in Phase 5, because it needs PairingService. Handlers are registered by scanning the assembly, so adding a message means a payload record, a handler class and one registry line. The dispatcher is never edited.
6. If a handler throws, the dispatcher logs the exception and replies internalError. The connection stays open.
7. Each connection has one read loop and one outgoing queue, so two replies never write at the same time.
8. Write `IClientNotifier` so the PC can push `devicesChanged` and `testNotice` to the connected phone.
9. Windows Firewall: the first time the server starts, Windows asks to allow it. The README must tell users to allow **Private networks**. If the user clicks Cancel, Windows creates block rules and the phone silently cannot connect. If the home network is set to Public, allowing Private does not help either. The README covers both fixes (Phase 7).
10. Add `tools/IcueConnect.DevClient` (console, references `Protocol` only, added to the solution, not shipped). It takes the QR text, pairs, lets you send `setColor`, `pulse`, `reset` and `test`, and prints replies and pushed messages. You first use it against the real app at the end of Phase 5, once pairing exists. The Android developer can use it to see what a correct phone does.
11. Tests in `Infrastructure.Tests`: start the server on a random port, connect with `ClientWebSocket` (checking the public-key hash the way the phone will), and check each message, a bad token, a timeout, an oversized message, a replaced connection, the failed-attempt throttle, and that unauthenticated sockets do not block the real phone. Use a fake `ILightingController`.

**Done when**

- [ ] Integration tests pass.
- [ ] Running the app starts the server on the configured port, and shows "Port in use" when another program holds that port.
- [ ] An unknown token is rejected with close code 4001 (integration test, using a pairing store seeded with a known token).
- [ ] A second connection with the same token replaces the first, which closes with 4003 (integration test).

## Phase 5: Discovery and QR pairing (about 1 to 2 days)

**Goal:** the phone finds the PC by itself, and pairs once by scanning a QR code.

**Before you start:** Phase 4 done; a free mDNS browser app on your phone (search the Play Store for "mDNS browser"); a second computer with the .NET 10 SDK for the DevClient check.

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

1. Write `MdnsAdvertiser` in `Infrastructure` using the option the spike picked (`DnsServiceRegister` through `LibraryImport`, or `Makaretu.Dns.Multicast.New`). `DnsServiceRegister` stops advertising by itself if the app exits. Advertise service type `_icueconnect._tcp` on the server port, with text fields `v=1`, `name=<PcName>`, `fp=<public-key hash>`. Advertise again after a network address change and after the PC wakes from sleep (`NetworkChange.NetworkAddressChanged` and `SystemEvents.PowerModeChanged`).
2. Write `PairingService` in `Core`:
   - Creates a one-time pairing code (random, 16 bytes). Kept in memory only. Expires after 5 minutes or after one use.
   - On a valid `pair` message: create the token, save its hash (Phase 3, replacing any previous phone), close the old phone's connection with code 4002 `unpaired`, return the token. The connection is still unauthenticated: the phone then sends `hello` with the new token on the same connection (write this in the contract's pairing flow). A `pair` message when no pairing window is open gets `unauthorized`.
3. Build the QR content in `Core` (`PairingQrPayload`):

   ```
   icueconnect://pair?h=<IPv4>&p=<port>&c=<code>&fp=<public-key hash>&n=<PcName, percent-encoded>
   ```

   Include the PC's local IPv4 address so pairing still works if mDNS is blocked. `IAddressProvider` (an interface in `Core`, implemented in `Infrastructure`) picks it: the address of the adapter that has the default gateway, in a private range, skipping VPN, WSL, Hyper-V and Docker adapters.
4. The phone stores the PC name, the public-key hash and the last known IP. To reconnect it tries the last known IP first (fast, and safe because the key pin refuses any other machine), then mDNS. If the PC's IP changes often, the README's troubleshooting section suggests a DHCP reservation in the router.
5. Render the QR as an image with `QRCoder` in `App` (used in Phase 6).
6. Tests in `Core.Tests`: a code works once; an expired code fails; the QR string is built correctly, including a `PcName` with spaces; the address provider picks the right adapter from a fake list.

**Done when**

- [ ] An mDNS browser app on your phone shows `_icueconnect._tcp` with the right port, also after the PC wakes from sleep.
- [ ] A test client pairs using the QR values, and the same code fails a second time.
- [ ] DevClient on another computer on your network pairs from the QR text, sends setColor, and your lights change. Until Phase 6 shows the QR window, print the QR text with `Debug.WriteLine` in Debug builds: it appears in Visual Studio's Output window, never in the log file.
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

You delete `MainWindow.xaml`.

**You do:** look at each window in Visual Studio’s XAML designer and adjust the layout there, then run the tray app and click every menu item, in light and dark mode, and reboot to test Start with Windows. Claude writes the windows, view models, wiring and tests.

**Steps**

1. Finish the Generic Host in `App.xaml.cs` (started in Phase 2). This stays the only place services are created (the composition root). Register every interface with its real class, plus the tray and window ViewModels.
2. Set `ShutdownMode="OnExplicitShutdown"` and remove the main window. Allow only one running copy (named `Mutex`).
3. In the App project file set `<AssemblyName>IcueConnect</AssemblyName>` and `<Product>iCueConnect</Product>`. The exe is then IcueConnect.exe, and the firewall prompt, Task Manager and the README show the same name. Also set \<ApplicationIcon>..\\..\\icon.ico\</ApplicationIcon> so the exe shows the iCueConnect icon.
4. Set `ThemeMode="System"` in `App.xaml` for the Fluent look with light and dark mode. `ThemeMode` is an experimental API in .NET 9 and 10 (warning WPF0001), so with warnings as errors add `<NoWarn>$(NoWarn);WPF0001</NoWarn>` to the App project only. Fluent styling is still in progress in .NET 10, so check the tray menu and every window in light and dark mode.
5. Add the tray icon with `H.NotifyIcon.Wpf`. Menu items:
   - Status line (iCUE connected, iCUE not running, or SDK disabled in iCUE with a hint to turn on **Enable SDK**; port in use; phone connected or not)
   - Pair a phone…
   - Paired phone…
   - Test (runs the light sequence and sends `testNotice` to the phone); with no phone connected, a tray notification says "Test ran. Open the app on your phone to see test messages."
   - Revert control
   - Settings…
   - Phone can't connect? (opens the README troubleshooting section)
   - Open log folder
   - Quit
6. Build three windows, each with a ViewModel using `CommunityToolkit.Mvvm` (`[ObservableProperty]`, `[RelayCommand]`). No logic in code-behind files.
   - **Pairing:** QR code, a 5-minute countdown, closes when the phone pairs. Warns first if a phone is already paired.
   - **Paired phone:** its name, pairing date, and an Unpair button.
   - **Settings:** port, PC name, Start with Windows.
7. Start with Windows: `IStartupRegistrar` writes or removes a value under `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`. At every startup it makes the registry value match the `StartWithWindows` setting. The value is Environment.ProcessPath, which sits in Velopack's current folder and stays the same across updates.
8. Show a tray notification when iCUE disconnects or a phone pairs.
9. Logging: Serilog rolling files in `%LocalAppData%\IcueConnect\logs`, kept 7 days. Never log tokens or pairing codes. Catch unhandled exceptions (`DispatcherUnhandledException`, `AppDomain.CurrentDomain.UnhandledException` and `TaskScheduler.UnobservedTaskException`), log them, and show a short message.
10. Tests in `IcueConnect.App.Tests`: ViewModel tests with fake services (for example, Remove calls `IPairingStore.Remove`).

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

1. CI already exists from Phase 0. Check that `ci.yml` is green on `v2`.
2. Add Velopack (Q5):
   - Add the `Velopack` package to `App`. Give `App` its own `Main` method and call `VelopackApp.Build().Run()` first. For WPF this means changing the build action of `App.xaml` from `ApplicationDefinition` to `Page`.
   - On startup, check for updates with `UpdateManager` and a `GithubSource` pointing at this repo. Ask before restarting.
   - Use the pack id `IcueConnect`, so it matches the data folder in Phase 3.
   - Register `WithBeforeUninstallFastCallback` and remove the Start with Windows registry value there (`IStartupRegistrar`). Velopack's uninstall removes the install folder and shortcuts but not that value, which would otherwise point at a deleted file (not tested yet).
3. Add `.github/workflows/release.yml`, triggered by a tag like `v2.0.0`, with `permissions: contents: write`:
   - Read the version from the tag (`v2.0.0` gives `2.0.0`). Run `dotnet test -c Release` (skipping `Category=Hardware`), then `dotnet publish src/IcueConnect.App -c Release -r win-x64 --self-contained -p:Version=<version> -o publish`.
   - `dotnet tool install -g vpk` (same version as the Velopack package). Then `vpk download github --repoUrl <repo URL>` fetches the previous release so update packages stay small. The old Python releases have no Velopack files, so for v2.0.0 it finds nothing; if that fails the step, skip it for that one release. Then `vpk pack -u IcueConnect -v <version> -p publish -e IcueConnect.exe` and `vpk upload github --repoUrl <repo URL> --publish --tag <tag> --releaseName "iCueConnect <version>" --token ${{ secrets.GITHUB_TOKEN }}`. Without `--publish` the release stays a draft.

   The whole file (replace `<Velopack version>` with the version in `Directory.Packages.props`):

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
4. Code signing: none (Q4). Do not add signing steps.
5. Rewrite `README.md`: requirements (iCUE with SDK enabled), install, pairing, troubleshooting, log folder location. Put these near the top:
   - **Windows warnings.** On first install Windows may show "Windows protected your PC": click "More info" then "Run anyway". If Windows blocks the app with no "Run anyway" button, Smart App Control is on: open Windows Security, then App & browser control, then Smart App Control, and turn it off. You can turn it back on there later. Only do this if you trust the download.
   - **Firewall.** Allow the firewall prompt on **Private networks**. If you clicked Cancel, Windows blocked the app: open Windows Security, then Firewall & network protection, then Allow an app through firewall, and tick IcueConnect for Private. If it still fails, delete the IcueConnect block rules under Inbound Rules in Windows Defender Firewall with Advanced Security.
   - **Network type.** Your home network must be set to Private: Settings, then Network & internet, then your Wi-Fi or Ethernet connection, then Network profile type, then Private. On a Public network the phone cannot connect, even after allowing the firewall prompt.
   - **Moving from the old app.** The old Android app (`com.example.icuepyphone`) does not work with v2: uninstall it and install the new Android app, released the same day as v2.0.0 (link to its repo). On the PC, quit the old app, then delete its folder (`%AppData%\iCueConnect-API`, which holds `data.json` with your Pusher keys) and its shortcut. The Pusher account is no longer needed.
6. Merge `v2` into `master` and tag `v2.0.0`. Publish the Android release in its own repo the same day.

**Done when**

- [ ] CI is green on `master`.
- [ ] Tag `v2.0.0` creates a GitHub release with the installer.
- [ ] On a clean Windows PC: install following the README (including the Windows warning steps), pair the phone, change colours.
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
- [AsyncAPI 3.0 specification](https://www.asyncapi.com/docs/reference/specification/v3.0.0), [request/reply over WebSocket](https://www.asyncapi.com/docs/tutorials/websocket/websocket-request-reply), [AsyncAPI CLI usage](https://www.asyncapi.com/docs/tools/cli/usage) and [diff releases](https://github.com/asyncapi/diff/releases)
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
