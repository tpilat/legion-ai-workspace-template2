# Legion AI Workspace Template

This package is a **free-only** starter workspace for the `Legion` solution and related `ADF` projects.

It is designed for:

- VS Code + GitHub Copilot custom instructions, agents, and skills
- .NET 10 SDK
- enterprise-style C# development
- NUnit + FluentAssertions
- BenchmarkDotNet
- Dependabot
- SonarQube Community Build
- NuGet package vulnerability auditing
- public-API review and binary-compatibility discipline
- **no top-level statements**

## What is included

- `.github/copilot-instructions.md`
- `.github/instructions/*.instructions.md`
- `.github/agents/*.agent.md`
- `.github/skills/*/SKILL.md`
- `.github/workflows/*`
- `.github/dependabot.yml`
- `.vscode/*`
- `Directory.Build.props`
- `Directory.Build.targets`
- `Directory.Packages.props`
- `NuGet.config`
- `global.json`
- `src/Legion.Benchmarks`

## Intended copy target

Copy the contents of this package into the **root of your Legion repository**, next to `Legion.sln` and `src/`.

## First-run checklist

1. Copy files to the repository root.
2. Review `docs/INSTALL.md`.
3. Review `docs/CUSTOMIZATION.md`.
4. Open the repo in VS Code.
5. Run `/agents` and verify the agents are discovered.
6. Run `/skills` and verify the skills are discovered.
7. Run the VS Code tasks:
   - `Legion: Restore`
   - `Legion: Build`
   - `Legion: Test`
   - `Legion: Pack`
   - `Legion: Audit packages`
8. Set repository variables and secrets only for the workflows you want to enable.

## Important free-only notes

- Dependabot is included.
- SonarQube is configured for **SonarQube Community Build** only.
- CodeQL workflow is intentionally **public-repo only** and disabled by default, because GitHub Code Scanning / CodeQL for private repositories on GitHub requires GitHub Advanced Security.
- The package does **not** include Snyk, SonarCloud, or any paid-only integration.

See `docs/FREE-TOOLS-NOTES.md` for details.
