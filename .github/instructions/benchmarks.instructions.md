---
applyTo: "src/Legion.Benchmarks/**/*.cs"
---

# Benchmark instructions for Legion

- Use BenchmarkDotNet.
- Never use top-level statements.
- Benchmark one concern at a time.
- Keep inputs deterministic and repeatable.
- Prefer realistic Legion scenarios over synthetic microbenchmarks when possible.
- Do not benchmark code with hidden I/O or environment variability unless the benchmark explicitly targets that.
- Explain why the benchmark exists and what decision it informs.
- When comparing implementations, clearly label baseline and candidate.
- Do not move benchmark helper code into production projects.
