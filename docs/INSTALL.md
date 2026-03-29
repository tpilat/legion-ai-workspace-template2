# Install the Legion AI workspace template

## 1. Copy files into the repository root

Copy the following items into the root of your Legion repository:

- `.github/`
- `.vscode/`
- `AGENTS.md`
- `Directory.Build.props`
- `Directory.Build.targets`
- `Directory.Packages.props`
- `NuGet.config`
- `global.json`
- `.editorconfig`
- `src/Legion.Benchmarks/`

The target layout should look like this:

```text
Legion/
├─ Legion.sln
├─ src/
├─ .github/
├─ .vscode/
├─ AGENTS.md
├─ Directory.Build.props
├─ Directory.Build.targets
├─ Directory.Packages.props
├─ NuGet.config
├─ global.json
└─ .editorconfig
```

## 2. Open the repository in VS Code

Open the **repository root**, not `src/`.

## 3. Install or enable the recommended extensions

VS Code should recommend the extensions from `.vscode/extensions.json`.

At minimum, enable:

- GitHub Copilot
- GitHub Copilot Chat
- C# / C# Dev Kit
- SonarLint
- EditorConfig
- GitHub Actions extension

## 4. Verify Copilot customizations are discovered

In VS Code:

1. Open Chat.
2. Run `/agents`.
3. Verify these agents appear:
   - Planner
   - Implementer
   - Code Reviewer
   - Security Reviewer
   - Test Writer
   - Performance Reviewer
   - Architecture Reviewer
4. Run `/skills`.
5. Verify the Legion skills appear.

If discovery does not work, review `.vscode/settings.json` and ensure the repo root is opened.

## 5. Run the initial local validation

Use the supplied VS Code tasks or run the commands manually:

```bash
dotnet restore Legion.sln
dotnet build Legion.sln -c Release --no-restore
dotnet test Legion.sln -c Release --no-build
dotnet pack Legion.sln -c Release --no-build -o ./artifacts/packages
```

## 6. Create the required GitHub variables and secrets

### Optional repository variables

Create these only if you want the related workflows enabled:

- `ENABLE_SONARQUBE=true`
- `ENABLE_CODEQL_PUBLIC=true`

### Optional repository secrets

Create these only if you are using SonarQube Community Build:

- `SONAR_HOST_URL`
- `SONAR_TOKEN`

## 7. Decide how to merge build files

If you already have `Directory.Build.props`, `Directory.Build.targets`, or `Directory.Packages.props`, **merge** the contents instead of blindly overwriting them.

Start with:

- analyzer packages
- NuGet audit settings
- package validation settings
- common build properties
- benchmark package version
- test package versions

## 8. Create or confirm the solution entry

Make sure `src/Legion.Benchmarks/Legion.Benchmarks.csproj` is added to `Legion.sln` if you want benchmark tasks to work.

Example:

```bash
dotnet sln Legion.sln add src/Legion.Benchmarks/Legion.Benchmarks.csproj
```

## 9. Validate benchmark project

Run:

```bash
dotnet run --project src/Legion.Benchmarks/Legion.Benchmarks.csproj -c Release
```

## 10. Validate workflows

Push to a branch and verify:

- `ci.yml`
- `dependency-audit.yml`

Only enable these after configuration:

- `sonarqube-community.yml`
- `codeql-public-only.yml`
