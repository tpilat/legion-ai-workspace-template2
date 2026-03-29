# Legion agent instructions

These instructions apply to GitHub Copilot coding agent workflows and any compatible agents that read `AGENTS.md`.

## Repository identity

This repository contains the `Legion` solution and multiple related packages under `src/`, including:

- core Legion libraries
- ASP.NET Core integrations
- database integrations
- EF Core integrations
- generators
- workflows
- ADF frameworks built on top of Legion

Treat this repository as an **enterprise .NET framework/libraries monorepo**.

## Non-negotiable rules

1. **Never use top-level statements.**
2. Prefer **minimal, focused changes** over broad refactors.
3. Preserve **public API stability** unless the user explicitly requests a breaking change.
4. Prefer **immutability-first** design for public models, snapshots, options-like objects, and value-like transport structures unless mutation is clearly required.
5. Prefer **structured logging** and reusable logging primitives over ad-hoc message construction.
6. Use **specific exceptions**, preserve `InnerException`, and do not use exceptions for ordinary control flow in hot paths.
7. Respect **async best practices**:
   - avoid sync-over-async
   - avoid `.Result` and `.Wait()`
   - avoid `async void` except event handlers
   - pass `CancellationToken` through public async APIs where appropriate
8. Respect **allocation and performance discipline** in hot paths:
   - avoid avoidable allocations
   - avoid repeated LINQ in hot loops unless clarity wins and cost is negligible
   - reuse buffers/builders when there is a demonstrated benefit
9. Follow **enterprise .NET style**:
   - explicit naming
   - readable code
   - narrow public surface
   - maintainable layering
10. All proposals must include **verification steps**.

## Preferred working style

- Start by reading existing patterns in the target project.
- Match local naming and architectural conventions.
- Explain tradeoffs when changing public APIs, logging, async flows, or performance-sensitive code.
- When a task is complex, propose a step-by-step implementation plan before editing code.
- When writing tests, cover happy path, edge cases, and failure path.
- When reviewing code, check binary compatibility, package impact, analyzers, and documentation impact.

## Repository-specific guidance

- `src/Legion` and sibling libraries are intended to be reusable libraries, not app-specific code.
- `src/ADF/*` projects are framework-level modules built on top of Legion and should follow the same quality bar.
- `src/Legion.Generators` should prefer deterministic generator behavior and stable generated API shape.
- `src/Legion.AspNetCore*` should avoid framework lock-in beyond necessary integration seams.
- `src/Legion.Benchmarks` is for reproducible microbenchmarks only; benchmark code must not leak into production libraries.

## Output expectations

When asked to implement or review:

- mention impacted projects and files
- mention public API impact
- mention test impact
- mention performance impact when relevant
- mention binary compatibility risk when relevant
- end with concrete next verification steps
