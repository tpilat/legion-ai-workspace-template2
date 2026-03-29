# Legion BenchmarkDotNet skill

Use this skill when you need to benchmark Legion code or review performance-sensitive changes.

## Benchmark project

```text
src/Legion.Benchmarks/Legion.Benchmarks.csproj
```

## Run benchmarks

```bash
dotnet run --project src/Legion.Benchmarks/Legion.Benchmarks.csproj -c Release
```

## Rules

- Never use top-level statements.
- Keep benchmark code separate from production code.
- Benchmark one concern at a time.
- Prefer realistic Legion scenarios.
- Identify the baseline clearly.
- Explain what decision the benchmark informs.

## Good benchmark candidates in Legion

- logging and context propagation
- expression serialization
- workflow orchestration hot paths
- HTTP helper internals
- provider abstractions
- allocation-sensitive utility code
