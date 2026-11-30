# Codebase gap assessment

**Prepared:** 2026-11-30

**Scope:** Repository structure, `TODO.md`, project instructions, current application/model boundaries, and checked-in tests. This is a source review, not a full runtime audit. On 2026-11-30, the solution built with three warnings and all 11 tests passed using the installed .NET 10 SDK.

## Executive summary

The repository is a small, understandable .NET 10 Visual Basic console game with a solution, working build/test instructions, and some useful deterministic seams. It is not yet well-positioned for autonomous feature work: the TODO mixes bugs, open product questions, and a stale test claim; feature rules are underspecified; state updates span mutable lists; and console APIs are embedded across game and presentation code. The most direct next steps are to reproduce and fix the disband/movement bug, clarify planet capture rules, and add targeted regression tests before larger architectural changes.

## Prioritized gaps and risks

### High: fleet membership and registry consistency

The TODO reports an incorrect one-ship fleet after disbanded members move. `DisbandFleet` creates new org units, while movement can merge them and `Absorb`/`RemoveShip` update several collections. `Absorb` currently removes the absorbed unit from `AllShips` but does not remove it from `Owner.ShipOrgs` or repoint its ships' `OrgUnit` references to the receiving unit. This is a concrete stale-state risk in addition to the reported bug. Existing `DisbandFleetTest` only checks an unmoving two-ship fleet immediately after disband, so it does not cover the reported movement sequence.

**Evidence:** `SpaceFleet\Ships\ShipOrgUnit.vb` (`DisbandFleet`, `Associate`, `Absorb`, `RemoveShip`, movement interaction methods); `SpaceFleetTests\Ships\ShipOrgUnitTests.vb`.

### High: planet capture behavior is not specified or fully modeled

The TODO asks whether an uninhabited planet is captured instantly. Current arrival handling calls `PlanetLanding.Land`, whose conquest path always reports success and calls `Planet.Claim`; there is no duration, interruption, or contest rule. `Planet.Claim` adds the planet to the new owner's list but does not remove it from an old owner's list, which risks stale ownership rosters when capturing an inhabited planet.

**Evidence:** `SpaceFleet\SpaceFleet.vb` (`ProcessMovement`); `SpaceFleet\Space\PlanetLanding.vb`; `SpaceFleet\Space\Planet.vb` (`Claim`, `ClaimableBy`).

### High: non-interactive testing is obstructed by static console access

Many user-facing operations use `Console` directly, including clear/color/cursor behavior, rendering, prompts, and reads. Existing seams (for example a wait action for reports and a read delegate for battle) are local and inconsistent. This makes tests vulnerable to blocking input and global console state, and complicates any non-terminal output target.

**Evidence:** direct console calls in `SpaceFleet\SpaceFleet.vb`, `SpaceFleet\Combat\SpaceBattle.vb`, `SpaceFleet\Space\PlanetLanding.vb`, `SpaceFleet\Ships\ShipOrgUnit.vb`, `SpaceFleet\Ships\Ship.vb`, `SpaceFleet\Space\Planet.vb`, and `SpaceFleet\Players\Race.vb`.

### Medium: weekly ship renaming has identity/design ambiguity

The requirement correctly distinguishes a ship's designation from `DesignName`, but the completion flow references `ShipJustBuilt` and the current `CurrentlyBuilding` design. Before implementation, establish how to retain the built ship instance and verify that changing its name cannot mutate a shared design or sibling ships.

**Evidence:** `SpaceFleet\SpaceFleet.vb` (`TryBuildShip` call and `WeeklyReport`); `SpaceFleet\Ships\Ship.vb`; `SpaceFleet\Players\Player.vb`.

### Medium: test inventory and confidence are unclear

The checked-in suite has 11 MSTest methods: two math, two battle, four ship, and three ship-organization tests. The original `TODO.md` claimed 9 passing tests; all 11 passed on 2026-11-30. Visible tests do not cover planet ownership transfer, capture eligibility, the disband movement regression, weekly renaming, or the broader turn loop.

**Evidence:** `SpaceFleetTests\SpaceMathsTests.vb`, `SpaceFleetTests\SpaceBattleTests.vb`, `SpaceFleetTests\Ships\ShipTests.vb`, `SpaceFleetTests\Ships\ShipOrgUnitTests.vb`.

### Medium: mutable state and hidden dependencies raise change risk

Key game entities expose mutable fields and collections, and movement/combat mutate the global unit list during iteration. These patterns can make invariants implicit and behavior order-dependent. Planet population also uses `Rnd` in `Planet.PopulateSparsely`, while generation is documented as receiving a shared `Random`; deterministic randomness should be consistent if this method is part of tested capture behavior.

**Evidence:** public mutable members in `SpaceFleet\Space\Planet.vb` and `SpaceFleet\Ships\ShipOrgUnit.vb`; collection-changing movement paths in `ShipOrgUnit.vb`; `Planet.PopulateSparsely`.

### Low: existing documentation needs ongoing synchronization

README and `.github\copilot-instructions.md` explain architecture and build commands, but TODO details and current behavior were not connected to individual specifications before this change. There is no separate lint command. The new docs provide links and a source-grounded assessment; keep them current as decisions and implementation change.

### Medium: build reports incomplete return paths

The 2026-11-30 build produced three warnings: `ResearchBonus` and `ProductionBonus` in `Planet.vb`, and `ShipFromDesign` in `ShipFactory.vb`, do not return a value on every code path. Investigate the possible inputs and define explicit behavior for unsupported values rather than assuming these paths are unreachable.

## Existing strengths to preserve

- Small solution with explicit .NET 10 target and straightforward root-level build/test/run commands.
- MSTest project already exists and has focused helpers in `SpaceFleetTests\Mocks.vb`.
- Some interactive behavior uses delegates, demonstrating a path toward isolated tests without requiring a redesign.
- The game already separates ship designs, ships, organizational units, players, planets, and turn orchestration into recognizable source areas.
- `TODO.md` exposes the unresolved capture question rather than hiding it; preserve that clarity in specs.

## Recommended implementation order

1. Reproduce the disband/movement defect; add a regression test before applying a focused fix.
2. Decide the open capture rules, then test arrival, eligibility, ownership transfer, and interruption boundaries.
3. Implement weekly rename with a test proving the design and sibling ships remain unchanged.
4. Introduce output abstraction incrementally through one vertical path and use it to eliminate interactive blocking from focused tests.
5. Reassess broader state encapsulation and random-number injection based on failures or new feature needs rather than undertaking an unbounded refactor.

## Validation baseline

Run from the repository root in an environment with the .NET 10 SDK:

```powershell
dotnet build SpaceFleet.slnx
dotnet test SpaceFleet.slnx
```

On 2026-11-30, the build succeeded with the three warnings noted above, and all 11 tests passed. The SDK was installed at `C:\Program Files\dotnet\dotnet.exe` but was not on `PATH` in that environment. Re-run these commands after changes.
