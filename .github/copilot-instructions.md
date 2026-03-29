# Legion repository-wide Copilot instructions

This repository contains reusable framework and infrastructure code under `src/` for the `Legion` solution and related `ADF` modules.

## Mandatory rules

- Never use top-level statements.
- Use enterprise .NET style.
- Prefer minimal changes over broad refactors.
- Match existing patterns in the touched project.
- Preserve public API compatibility unless explicitly told otherwise.
- Prefer immutable or effectively immutable models for public contracts, snapshots, and state carriers unless mutation is required.
- Avoid unnecessary allocations in hot paths.
- Avoid exceptions for normal control flow.
- Preserve inner exceptions and error context.
- Prefer structured logging and context propagation over ad-hoc strings.
- Propagate `CancellationToken` in public async APIs where appropriate.
- Avoid sync-over-async and `async void` except event handlers.
- Include verification steps after every implementation or review.

## Repository-specific expectations

- `src/Legion*` projects are library-quality packages.
- `src/ADF/*` projects must meet the same quality bar.
- `src/Legion.Generators` must keep generator output deterministic and maintainable.
- `src/Legion.AspNetCore*` projects should integrate cleanly with ASP.NET Core without leaking app-specific assumptions.
- `src/Legion.Benchmarks` is for reproducible BenchmarkDotNet scenarios only.

## Review expectations

When reviewing code, always check:

- public API changes
- binary compatibility risk
- async correctness
- exception behavior
- logging/context behavior
- allocations in hot paths
- analyzer impact
- test coverage impact
- package dependency impact

## Output style

- Be precise.
- Be step-by-step.
- Mention the affected files and projects.
- Mention risks and tradeoffs.
- End with concrete validation steps.
