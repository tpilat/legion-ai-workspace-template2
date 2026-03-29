---
applyTo: "src/**/*.cs"
---

# Public API and compatibility instructions for Legion

- Assume every public type or public member in package projects may already be consumed externally.
- Prefer additive changes.
- Avoid changing method signatures, generic constraints, base classes, or serialization shape without explicit approval.
- When introducing obsolescence, prefer staged migration.
- For public packages, consider `PublicAPI.Shipped.txt` and `PublicAPI.Unshipped.txt` baselines.
- Mention binary compatibility impact in every significant review.
