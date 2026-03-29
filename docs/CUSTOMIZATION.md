# What to customize for Legion

## 1. Repository URL and packaging metadata

Open `Directory.Build.props` and update:

- `RepositoryUrl`
- `PackageTags`
- `Authors`
- `Company`
- `PackageProjectUrl`
- `PackageLicenseExpression`

## 2. Public API baseline strategy

The template enables `Microsoft.CodeAnalysis.PublicApiAnalyzers` for non-test projects.

For libraries with public surface area, add baseline files such as:

```text
PublicAPI.Shipped.txt
PublicAPI.Unshipped.txt
```

Place them in each relevant project directory.

Start with the most important public packages first:

- `src/Legion`
- `src/Legion.AspNetCore`
- `src/Legion.EntityFrameworkCore`
- `src/Legion.Workflows`
- ADF packages that are already publicly consumed

## 3. Analyzer strictness

Open `.editorconfig` and adjust:

- StyleCop severity
- CA rule severities
- naming rules
- documentation requirements

The default template is intentionally strict but not maximalist.

## 4. SonarQube Community Build

If you have a self-hosted SonarQube Community Build instance:

1. Set `ENABLE_SONARQUBE=true`.
2. Add `SONAR_HOST_URL` and `SONAR_TOKEN`.
3. Review `.github/workflows/sonarqube-community.yml`.
4. Update the `sonar.projectKey` and `sonar.projectName` if needed.

Default values are set to `Legion`.

## 5. CodeQL

The provided workflow is **public-repo only** and off by default.

If your repository is public and you want it enabled:

1. Set `ENABLE_CODEQL_PUBLIC=true`.
2. Review `.github/workflows/codeql-public-only.yml`.

If your repository is private on GitHub and you want GitHub-hosted CodeQL code scanning, that requires GitHub Advanced Security and is intentionally excluded from this free-only template.

## 6. Benchmark scope

Open `src/Legion.Benchmarks/Benchmarks/StringBuilders/ScopeContextBenchmark.cs` and replace the sample benchmark with real Legion scenarios, for example:

- logging context creation
- scope propagation
- serialization hot paths
- expression serialization
- workflow state handling
- HTTP pipeline helpers

Keep benchmark inputs stable and benchmark only one concern at a time.

## 7. Test conventions

The test guidance assumes:

- NUnit
- FluentAssertions
- no mocking framework by default

If later you choose a mocking framework, update:

- `.github/instructions/tests.instructions.md`
- `.github/skills/dotnet-test/SKILL.md`
- `Directory.Packages.props`

## 8. Windows-specific projects

Your repository includes Windows-specific code (`Legion.SystemServiceController.Windows`). The default CI runs on Windows to avoid unnecessary incompatibilities.

If you later want multi-OS CI, split jobs by project capability.

## 9. ADF modules

The ADF folders in `src/ADF/*` are framework-level modules. Keep the same standards there:

- stable public contracts
- analyzers enabled
- package audits enabled
- tests required
- benchmarking for hot-path code

## 10. Copilot instructions

You can further refine behavior by editing:

- `.github/copilot-instructions.md`
- `.github/instructions/*.instructions.md`
- `.github/agents/*.agent.md`
- `AGENTS.md`

Recommended first edits:

- add your exact package/versioning rules
- add your exact exception taxonomy
- add your exact logging abstractions and required patterns
- add your exact binary-compatibility policy for majors/minors/patches
