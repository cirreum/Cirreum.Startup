# Cirreum.Startup v1 → v2 Migration

## Why v2

v2 is the package's move to .NET 11. Nothing else changes.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net10.0` | `net11.0`. A `net10.0` application stays on 1.x. |

## Migration Walkthrough

Target `net11.0` and use the .NET 11 SDK. No code changes are needed.

Coming from a version before 1.0.129, also check for startup services that were skipped until now: 1.0.129 finds them in
more assemblies. See the [changelog](CHANGELOG.md).

## What Didn't Change

- `ISystemInitializer`, `IAutoInitialize` and `IStartupTask`, and the order they run in.
- How services are found and registered.

## Downstream Package Impact

Every package and application that references `Cirreum.Startup` moves to `net11.0` with its own major.
