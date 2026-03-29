# Free-only tooling notes

This template intentionally excludes paid-only integrations.

## Included free tooling

- VS Code
- GitHub Copilot custom instructions / agents / skills
- Dependabot
- NuGet package auditing
- SonarQube Community Build
- BenchmarkDotNet
- .NET analyzers
- StyleCop.Analyzers
- SonarLint

## Excluded paid tooling

The template intentionally excludes:

- Snyk
- SonarCloud
- GitHub Advanced Security paid-only private-repo features

## Important CodeQL limitation

GitHub documents that GitHub Advanced Security features such as code scanning are free for public repositories, but private or internal repositories on GitHub require the relevant GitHub Advanced Security product.

Because you explicitly requested a free-only setup, the included CodeQL workflow is:

- disabled by default
- intended only for public repositories
- gated behind `ENABLE_CODEQL_PUBLIC=true`
- skipped automatically for private repositories

## Important Copilot note

This template assumes you are using GitHub Copilot in VS Code. GitHub also offers a Copilot Free plan with limited usage, but usage limits and availability depend on your plan.

## Recommended free baseline for Legion

For a practical free setup on a private repository, use:

- Copilot custom instructions, custom agents, and skills
- CI build/test/pack workflows
- Dependabot
- NuGet audit workflow
- SonarQube Community Build
- local benchmarking with BenchmarkDotNet
- analyzers + StyleCop + PublicApiAnalyzers
