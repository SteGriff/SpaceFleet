# Spec: Test-suite baseline

**Status:** Baseline correction and incremental coverage work.

## Current state

The original `TODO.md` note said 9 tests pass. The checked-in suite has 31 methods across the math, battle, ship, ship-organization, planet-capture, and browser-session tests; all 31 passed on 2026-11-30 using the .NET 10 SDK.

## Goal

Keep the reported test inventory accurate and establish focused automated coverage for behavior that currently has no visible tests, without turning this item into a broad test rewrite.

## Acceptance criteria

- A .NET 10 environment can run `dotnet test SpaceFleet.slnx`; record failures as failures rather than preserving an unverified "passes" claim.
- Keep test code in the existing MSTest project and follow its test class/method conventions.
- Add regression tests alongside fixes for the fleet movement/disband defect, planet capture, and ship renaming.
- Add tests around extracted I/O boundaries as part of output abstraction, so core behavior can be exercised without terminal input/output.
- Keep this baseline document synchronized with the suite; update the count only from the actual checked-in suite and distinguish method count from pass status.

## Existing coverage snapshot

- `SpaceMathsTests`: two methods.
- `SpaceBattleTests`: two methods.
- `ShipTests`: four methods.
- `ShipOrgUnitTests`: nine methods.
- `PlanetCaptureTests`: eleven methods.
- `WebGameSessionTests`: three methods.

The snapshot records test locations, not quality or behavioral completeness. Several tests use shared setup in `Mocks.vb`.

## Out of scope

- Replacing MSTest or adding a separate test framework.
- A coverage percentage target without an agreed project requirement.
- Claiming tests pass based solely on a previous TODO note.
