# Cirreum.Startup 2.0.0-preview.1 — the move to .NET 11

The first preview of Cirreum.Startup 2.0.0.

## What's in this preview

**Targets `net11.0`.** `net10.0` applications stay on 1.x, which continues to be serviced.

**The API is the same.** Existing initializers, auto-initialized services and startup tasks work without changes.

**One dependency less.** `Microsoft.Extensions.Logging.Abstractions` is part of .NET 11.

## Compatibility

Breaking only in the target framework: see [MIGRATION-v2.md](MIGRATION-v2.md). This is a prerelease; the 2.0.0 surface may
still change before GA.

## See also

- [MIGRATION-v2.md](MIGRATION-v2.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 2.0.0 change across the previews.
