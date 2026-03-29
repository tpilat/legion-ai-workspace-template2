# Legion CodeQL public-only skill

Use this skill only when the repository is **public** and you want to enable GitHub-hosted CodeQL scanning.

## Important limitation

This workspace is free-only. GitHub-hosted code scanning / CodeQL for private repositories on GitHub requires GitHub Advanced Security, so the included workflow is intentionally public-repo only.

## Enablement

Set repository variable:

```text
ENABLE_CODEQL_PUBLIC=true
```

## Workflow

```text
.github/workflows/codeql-public-only.yml
```

## When not to use

Do not rely on this workflow for a private repository if you want to stay free-only.
