---
applyTo: "src/**/*.cs"
---

# C# instructions for Legion

## General coding style

- Never use top-level statements.
- Prefer explicit, readable C# over clever code.
- Keep methods focused and small where practical.
- Use clear type and member names.
- Avoid unexplained abbreviations.
- Prefer early return when it improves readability.
- Avoid hidden side effects.

## API design

- Design public APIs conservatively.
- Prefer additive changes over breaking changes.
- Avoid leaking internal implementation details through public contracts.
- Consider nullability, cancellation, disposal, and versioning for every public API.

## Exceptions

- Throw the most specific exception type that matches the failure.
- Preserve `InnerException`.
- Do not swallow exceptions silently.
- Do not use exceptions for routine branching.

## Logging

- Prefer structured logging.
- Preserve contextual information.
- Avoid expensive message construction on cold and hot paths when unnecessary.
- Reuse canonical logging abstractions and snapshots instead of creating overlapping ad-hoc models.

## Async

- Prefer async end-to-end.
- Do not block on tasks.
- Avoid fire-and-forget unless the lifetime model is explicit and safe.
- Propagate `CancellationToken` where appropriate.

## Performance

- Avoid unnecessary allocations in hot paths.
- Be careful with repeated LINQ in loops and repeated string concatenation.
- Measure before making intrusive optimizations.
- If a code path is performance-sensitive, suggest a benchmark.
