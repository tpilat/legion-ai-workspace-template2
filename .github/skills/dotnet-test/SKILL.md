# Legion dotnet-test skill

Use this skill when you need to build or run NUnit tests in the Legion repository.

## Default commands

### Restore

```bash
dotnet restore Legion.sln
```

### Build

```bash
dotnet build Legion.sln -c Release --no-restore
```

### Test

```bash
dotnet test Legion.sln -c Release --no-build
```

### Test with code coverage on Windows

```bash
dotnet test Legion.sln -c Release --no-build --collect "Code Coverage"
```

## Test-stack rules

- NUnit
- FluentAssertions
- no default mocking framework
- prefer deterministic tests
- cover success, edge, and failure scenarios

## When writing tests

- add tests near the impacted project
- keep tests behavior-oriented
- do not introduce a mocking framework unless requested
- use clear names
- explain regression intent when fixing a bug
