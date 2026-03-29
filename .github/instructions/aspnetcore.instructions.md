---
applyTo: "src/Legion.AspNetCore*/**/*.cs"
---

# ASP.NET Core instructions for Legion

- Keep integrations reusable and framework-quality.
- Avoid app-specific assumptions in shared middleware, handlers, or extension methods.
- Prefer additive extension methods over hidden startup magic.
- Be explicit about authentication, authorization, and scheme behavior.
- Preserve observability and error context.
- Keep request pipeline behavior deterministic and easy to reason about.
- Avoid hidden ambient state unless clearly documented and tested.
- Validate options early and fail clearly.
- Ensure cancellation flows from request to downstream operations where practical.
