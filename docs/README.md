# Development docs

This directory is the working specification and assessment home for Space Fleet. Read this page first, then the relevant spec before changing behavior. Specs describe intended outcomes and identify unresolved product decisions; do not treat an open question as an approved behavior change.

## Specs

- [Single-ship fleet after disband](specs/single-ship-fleet-after-disband.md) — movement and roster consistency after a fleet is disbanded.
- [Test-suite baseline](specs/test-suite-baseline.md) — current test inventory and intended coverage expansion.
- [Planet capture on arrival](specs/planet-capture-on-arrival.md) — claiming a non-friendly planet when a ship arrives.
- [Rename newly built ship](specs/weekly-report-ship-rename.md) — distinguish ship designation from its design name.
- [Output device abstraction](specs/output-device-abstraction.md) — separate interactive console I/O from game rules and enable non-interactive tests.

## Current assessment

See [assessment.md](assessment.md) for observed gaps, risks, priority, and evidence. It is an initial codebase assessment, not a claim that every listed risk has a reproducing test.

## Project conventions and validation

- The application is Visual Basic targeting .NET 10. Run commands from the repository root.
- Build: `dotnet build SpaceFleet.slnx`
- Tests: `dotnet test SpaceFleet.slnx`
- Run: `dotnet run --project SpaceFleet\SpaceFleet.vbproj`
- A separate lint command is not configured.
- Add tests under `SpaceFleetTests` using MSTest. Prefer the model layer and existing input-delegate seams for deterministic tests.
- Keep orchestration and presentation in `SpaceFleet\SpaceFleet.vb`; put game rules and state changes in the corresponding model classes.
- New `.vb` files under the SDK-style project directories are included implicitly.

Before implementing a spec, inspect its current behavior and callers, keep the change narrow, and add focused regression tests for changed behavior. Update the spec or TODO link if scope or decisions change. Do not mark a behavior as implemented solely because a document or test exists.

On 2026-11-30, the solution built and all 31 tests passed using the installed .NET 10 SDK. A build reported three existing warnings. In that environment, the SDK was available at `C:\Program Files\dotnet\dotnet.exe` but was not on `PATH`. See the root README for browser development and static-site publishing.
