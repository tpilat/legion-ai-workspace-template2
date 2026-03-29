# Legion dependency-audit skill

Use this skill when you need to audit NuGet dependencies for vulnerabilities or outdated packages.

## Recommended commands

### Restore with audit enabled

```bash
dotnet restore Legion.sln -p:NuGetAudit=true -p:NuGetAuditMode=all
```

### List vulnerable packages

```bash
dotnet package list Legion.sln --vulnerable --include-transitive
```

### List outdated packages

```bash
dotnet package list Legion.sln --outdated --include-transitive
```

## Rules

- Prefer fixing high and critical vulnerabilities first.
- Check whether a vulnerable package is direct or transitive.
- Consider central package management impact in `Directory.Packages.props`.
- Mention package downgrade or compatibility risk before changing shared versions.
