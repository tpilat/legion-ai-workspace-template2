---
applyTo: "**/*Tests*/**/*.cs"
---

# Test instructions for Legion

- Use NUnit.
- Use FluentAssertions for assertions.
- Prefer deterministic tests.
- Keep tests readable and scenario-focused.
- Cover happy path, edge path, and failure path.
- Name tests clearly.
- Avoid mocking unless there is a strong reason; no mocking framework is part of the default template.
- Prefer real small collaborators, fakes, builders, or test helpers over brittle mocks.
- Verify public behavior, not implementation trivia.
- For regression tests, explain what bug is being prevented.
